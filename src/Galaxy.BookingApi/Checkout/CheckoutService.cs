using System.Data;
using Galaxy.BookingApi.Checkout.Interfaces;
using Galaxy.BookingApi.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.BookingApi.Checkout;

public sealed record CheckoutResult(int BookingId, string Status, decimal Amount, string Currency);

public sealed record CheckoutReadiness(int BookingId, string Status, bool ReadyToCapture, DateTime? ExpiresAt);


public sealed class CheckoutService(BookingDbContext db, ILogger<CheckoutService> logger, ICheckoutQueue queue) : ICheckoutService
{
    /// <summary>Retrieves the current simulated payment status and amount for a booking.</summary>
    /// <param name="bookingId">The booking associated with the payment.</param>
    /// <param name="cancellationToken">A token used to cancel the database query.</param>
    /// <returns>The payment result in GBP, or <see langword="null"/> if no payment exists.</returns>
    public async Task<CheckoutResult?> GetAsync(int bookingId, CancellationToken cancellationToken)
    {
        var payment = await db.CheckoutPayments.AsNoTracking().SingleOrDefaultAsync(p => p.BookingId == bookingId, cancellationToken);
        return payment is null ? null : ToResult(payment);
    }

    /// <summary>Records a simulated authorization for a fulfillable reservation, or returns its existing payment.</summary>
    /// <param name="bookingId">The booking associated with the managed reservation.</param>
    /// <param name="outcome">The simulated outcome: <c>success</c> or <c>authorization_declined</c>; the HTTP controller validates this value.</param>
    /// <param name="cancellationToken">A token used to cancel database operations and retry delays.</param>
    /// <returns>A payment result, or a null result and an error if the reservation is missing or cannot be fulfilled.</returns>
    /// <remarks>
    /// Authorized payments are published directly to the checkout queue; a declined payment is not queued.
    /// If publishing fails, the authorization remains recorded and the caller must retry checkout.
    /// SQL deadlocks are retried up to twice, clearing tracked entities before each retry. A successful
    /// send followed by a database failure may produce duplicate messages on retry.
    /// </remarks>
    public async Task<(CheckoutResult? Result, string? Error)> AuthorizeAsync(int bookingId, string outcome, CancellationToken cancellationToken)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                var (result, error) = await AuthorizeOnceAsync(bookingId, outcome, cancellationToken);
                if (result is null || !IsAuthorized(result.Status)) return (result, error);
                db.ChangeTracker.Clear();
                return (await PublishOnceAsync(bookingId, cancellationToken), null);
            }
            catch (Exception exception) when (attempt < 2 &&
                (exception is SqlException { Number: 1205 } || exception is DbUpdateException { InnerException: SqlException { Number: 1205 } }))
            {
                logger.LogWarning(exception, "Retrying simulated checkout after a database deadlock for booking {BookingId}.", bookingId);
                db.ChangeTracker.Clear();
                await Task.Delay(TimeSpan.FromMilliseconds(50 * (attempt + 1)), cancellationToken);
            }
        }
    }

    /// <summary>Checks whether a queued, authorized payment and its reservation are currently eligible for capture.</summary>
    /// <param name="bookingId">The booking whose checkout readiness is requested.</param>
    /// <param name="cancellationToken">A token used to cancel database operations.</param>
    /// <returns>The payment status, readiness and reservation expiry, or <see langword="null"/> if the reservation or payment is missing.</returns>
    /// <remarks>The result is a point-in-time check, not a guarantee that the hold will remain valid during capture.</remarks>
    public async Task<CheckoutReadiness?> GetReadinessAsync(int bookingId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var reservation = await db.CheckoutReservations.AsNoTracking().SingleOrDefaultAsync(r => r.BookingId == bookingId, cancellationToken);
        var payment = await db.CheckoutPayments.AsNoTracking().SingleOrDefaultAsync(p => p.BookingId == bookingId, cancellationToken);
        if (reservation is null || payment is null) return null;

        var booking = await db.Bookings.AsNoTracking().Include(b => b.SeatBookings).SingleAsync(b => b.BookingId == bookingId, cancellationToken);
        var seats = await db.CheckoutReservationSeats.AsNoTracking().Where(s => s.BookingId == bookingId).ToListAsync(cancellationToken);
        var ready = IsAuthorized(payment.Status) && payment.QueuePublishedAt is not null &&
            CanFulfill(booking, reservation, seats, DateTime.UtcNow);
        await transaction.CommitAsync(cancellationToken);
        return new CheckoutReadiness(bookingId, payment.Status, ready, booking.ExpiresAt);
    }

    /// <summary>Records a simulated provider capture confirmation and finalizes a fulfillable booking immediately.</summary>
    /// <param name="bookingId">The booking associated with the payment.</param>
    /// <param name="cancellationToken">A token used to cancel database operations and retry delays.</param>
    /// <returns>The resulting payment, or a null result and an error if the reservation or payment is missing.</returns>
    /// <remarks>
    /// This development-only operation does not verify a provider webhook. A confirmation that cannot
    /// safely finalize the booking is recorded as <c>CAPTURE_REVIEW</c> for manual reconciliation.
    /// A captured booking's queued messages are completed after the capture is committed. A queue error
    /// can therefore occur after capture was recorded; retry the confirmation to retry settlement.
    /// Repeated confirmations return the existing captured or review result. SQL deadlocks are retried
    /// up to twice, clearing tracked entities before each retry; cancellation and other errors propagate.
    /// </remarks>
    public async Task<(CheckoutResult? Result, string? Error)> ConfirmCaptureAsync(int bookingId, CancellationToken cancellationToken)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                var (result, error) = await ConfirmCaptureOnceAsync(bookingId, cancellationToken);
                if (result?.Status == "CAPTURED")
                {
                    db.ChangeTracker.Clear();
                    await CompleteQueueOnceAsync(bookingId, cancellationToken);
                }
                return (result, error);
            }
            catch (Exception exception) when (attempt < 2 &&
                (exception is SqlException { Number: 1205 } || exception is DbUpdateException { InnerException: SqlException { Number: 1205 } }))
            {
                logger.LogWarning(exception, "Retrying capture confirmation after a database deadlock for booking {BookingId}.", bookingId);
                db.ChangeTracker.Clear();
                await Task.Delay(TimeSpan.FromMilliseconds(50 * (attempt + 1)), cancellationToken);
            }
        }
    }

    /// <summary>Performs one transactional attempt to record a simulated capture confirmation.</summary>
    /// <param name="bookingId">The booking associated with the payment.</param>
    /// <param name="cancellationToken">A token used to cancel database operations.</param>
    /// <returns>The payment result, or a null result and an error if the reservation or payment is missing.</returns>
    /// <remarks>
    /// Within a serializable transaction, a ready and still-fulfillable payment becomes <c>CAPTURED</c>
    /// and its booking and seats become <c>CONFIRMED</c>. Other non-final payments become
    /// <c>CAPTURE_REVIEW</c>; already captured or review payments are returned unchanged.
    /// </remarks>
    private async Task<(CheckoutResult? Result, string? Error)> ConfirmCaptureOnceAsync(int bookingId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var reservation = await db.CheckoutReservations.SingleOrDefaultAsync(r => r.BookingId == bookingId, cancellationToken);
        var payment = await db.CheckoutPayments.SingleOrDefaultAsync(p => p.BookingId == bookingId, cancellationToken);
        if (reservation is null || payment is null) return (null, "A checkout payment was not found.");

        if (payment.Status is not ("CAPTURED" or "CAPTURE_REVIEW"))
        {
            var booking = await db.Bookings.Include(b => b.SeatBookings).SingleAsync(b => b.BookingId == bookingId, cancellationToken);
            var seats = await db.CheckoutReservationSeats.Where(s => s.BookingId == bookingId).ToListAsync(cancellationToken);
            if (IsAuthorized(payment.Status) && payment.QueuePublishedAt is not null &&
                CanFulfill(booking, reservation, seats, DateTime.UtcNow))
            {
                payment.Status = "CAPTURED";
                booking.Status = "CONFIRMED";
                foreach (var seat in booking.SeatBookings) seat.Status = "CONFIRMED";
            }
            else
            {
                payment.Status = "CAPTURE_REVIEW";
                logger.LogWarning("Capture confirmation for booking {BookingId} requires reconciliation because checkout was not ready or the reservation cannot be fulfilled.", bookingId);
            }
            await db.SaveChangesAsync(cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
        return (ToResult(payment), null);
    }

    /// <summary>Performs one transactional attempt to create a simulated authorization.</summary>
    /// <param name="bookingId">The booking associated with the managed reservation.</param>
    /// <param name="outcome">The simulated outcome supplied by the caller.</param>
    /// <param name="cancellationToken">A token used to cancel database operations.</param>
    /// <returns>The existing or newly created payment, or a null result and an error if authorization cannot proceed.</returns>
    /// <remarks>
    /// A serializable transaction returns an existing payment without reauthorizing. Otherwise it checks
    /// the booking against the original reservation snapshot and records an authorized or declined payment.
    /// The caller is responsible for validating the outcome.
    /// </remarks>
    private async Task<(CheckoutResult? Result, string? Error)> AuthorizeOnceAsync(int bookingId, string outcome, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var reservation = await db.CheckoutReservations.SingleOrDefaultAsync(r => r.BookingId == bookingId, cancellationToken);
        if (reservation is null)
        {
            return (null, "Reservation not found.");
        }

        var existing = await db.CheckoutPayments.SingleOrDefaultAsync(p => p.BookingId == bookingId, cancellationToken);
        if (existing is not null)
        {
            await transaction.CommitAsync(cancellationToken);
            return (ToResult(existing), null);
        }

        var booking = await db.Bookings.Include(b => b.SeatBookings).SingleAsync(b => b.BookingId == bookingId, cancellationToken);
        var seats = await db.CheckoutReservationSeats.Where(s => s.BookingId == bookingId).ToListAsync(cancellationToken);
        if (!CanFulfill(booking, reservation, seats, DateTime.UtcNow))
        {
            return (null, "The reservation has expired or its seats are no longer available.");
        }

        var payment = new CheckoutPayment
        {
            BookingId = bookingId,
            MessageId = Guid.NewGuid(),
            Status = outcome == "authorization_declined" ? "AUTH_DECLINED" : "AUTHORIZED",
            Amount = reservation.Amount
        };
        db.CheckoutPayments.Add(payment);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return (ToResult(payment), null);
    }

    /// <summary>Publishes an authorized checkout once, or returns its current payment after a concurrent change.</summary>
    /// <remarks>A retry can produce duplicate messages if publication succeeds but the database commit fails.</remarks>
    private async Task<CheckoutResult> PublishOnceAsync(int bookingId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var payment = await db.CheckoutPayments.FromSqlInterpolated($"SELECT * FROM [booking].[CheckoutPayments] WITH (UPDLOCK, HOLDLOCK) WHERE [BookingId] = {bookingId}")
            .SingleAsync(cancellationToken);
        if (IsAuthorized(payment.Status) && payment.QueuePublishedAt is null)
        {
            await queue.PublishAsync(bookingId, payment.MessageId, cancellationToken);
            payment.QueuePublishedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
        return ToResult(payment);
    }

    /// <summary>Completes the booking's queued messages after capture has been committed.</summary>
    private async Task CompleteQueueOnceAsync(int bookingId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var payment = await db.CheckoutPayments.FromSqlInterpolated($"SELECT * FROM [booking].[CheckoutPayments] WITH (UPDLOCK, HOLDLOCK) WHERE [BookingId] = {bookingId}")
            .SingleAsync(cancellationToken);
        if (payment.QueuePublishedAt is not null && payment.QueueCompletedAt is null)
        {
            await queue.CompleteAsync(bookingId, cancellationToken);
            payment.QueueCompletedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
    }

    /// <summary>Identifies authorized payments, including statuses persisted by the former queue workflow.</summary>
    /// <param name="status">The stored payment status.</param>
    /// <returns>Whether the payment can be considered for capture after fulfillment is checked.</returns>
    private static bool IsAuthorized(string status) => status is "AUTHORIZED" or "CAPTURE_PENDING" or "READY_FOR_CAPTURE";

    /// <summary>Checks whether a booking still matches its unexpired reservation and original seat snapshot.</summary>
    /// <param name="booking">The booking and its current seat bookings.</param>
    /// <param name="reservation">The original managed reservation details.</param>
    /// <param name="seats">The original reserved seat, category and price snapshots.</param>
    /// <param name="now">The UTC time against which the hold expiry is checked.</param>
    /// <returns><see langword="true"/> when the booking, seat statuses, identities, showtime, categories, prices and totals match; otherwise <see langword="false"/>.</returns>
    internal static bool CanFulfill(Booking booking, CheckoutReservation reservation, IReadOnlyCollection<CheckoutReservationSeat> seats, DateTime now) =>
        booking.Status == "RESERVED" && booking.ExpiresAt is { } expires && expires > now &&
        booking.ShowtimeId == reservation.ShowtimeId && reservation.SeatCount > 0 &&
        seats.Count == reservation.SeatCount && booking.SeatBookings.Count == reservation.SeatCount &&
        seats.All(expected => booking.SeatBookings.Any(actual =>
            actual.SeatId == expected.SeatId && actual.ShowtimeId == reservation.ShowtimeId &&
            actual.Status == "RESERVED" && actual.TicketCategory == expected.TicketCategory && actual.PricePaid == expected.Price)) &&
        booking.TotalAmount == reservation.Amount && seats.Sum(seat => seat.Price) == reservation.Amount;

    /// <summary>Maps a stored simulated payment to its checkout result.</summary>
    /// <param name="payment">The payment whose booking, status and amount are returned.</param>
    /// <returns>A checkout result with the simulation's GBP currency.</returns>
    internal static CheckoutResult ToResult(CheckoutPayment payment) => new(payment.BookingId, payment.Status, payment.Amount, "GBP");
}
