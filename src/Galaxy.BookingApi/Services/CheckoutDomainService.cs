using System.Data;
using System.Text.Json;
using Galaxy.BookingApi.Checkout.Interfaces;
using Galaxy.BookingApi.Constants;
using Galaxy.BookingApi.Data;
using Galaxy.BookingApi.Services.Interfaces;
using Galaxy.ServiceDefaults.Events;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.BookingApi.Services;

/// <summary>Coordinates checkout operations across the domain.</summary>
public sealed class CheckoutDomainService(
    BookingDbContext db,
    ILogger<CheckoutDomainService> logger,
    ICheckoutQueueService queue,
    ICheckoutFulfillmentPolicyService fulfillment) : ICheckoutDomainService
{
    public async Task<(CheckoutResult? Result, string? Error)> AuthorizeAsync(Guid bookingId, string outcome, CancellationToken cancellationToken)
    {
        (CheckoutResult? Result, string? Error) authorization;
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                authorization = await AuthorizeOnceAsync(bookingId, outcome, cancellationToken);
                break;
            }
            catch (Exception exception) when (attempt < 2 && IsDeadlock(exception))
            {
                logger.LogWarning(exception, "Retrying simulated checkout after a database deadlock for booking {BookingId}.", bookingId);
                db.ChangeTracker.Clear();
                await Task.Delay(TimeSpan.FromMilliseconds(50 * (attempt + 1)), cancellationToken);
            }
        }

        return authorization;
    }

    public async Task<CheckoutReadiness?> GetReadinessAsync(Guid bookingId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var reservation = await db.Reservations.AsNoTracking().SingleOrDefaultAsync(r => r.BookingId == bookingId, cancellationToken);
        var payment = await db.CheckoutPayments.AsNoTracking().SingleOrDefaultAsync(p => p.BookingId == bookingId, cancellationToken);
        if (reservation is null || payment is null) return null;

        var booking = await db.Bookings.AsNoTracking().Include(b => b.SeatBookings)
            .SingleAsync(b => b.BookingId == bookingId, cancellationToken);
        var seats = await db.ReservationSeats.AsNoTracking()
            .Where(s => s.BookingId == bookingId).ToListAsync(cancellationToken);
        var ready = IsAuthorized(payment.Status) && payment.QueuePublishedAt is not null &&
            fulfillment.CanFulfill(booking, reservation, seats, DateTime.UtcNow);
        await transaction.CommitAsync(cancellationToken);
        return new CheckoutReadiness(bookingId, payment.Status, ready, booking.ExpiresAt);
    }

    public async Task<(CheckoutResult? Result, string? Error)> ConfirmCaptureAsync(Guid bookingId, CancellationToken cancellationToken)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                var (result, error) = await ConfirmCaptureOnceAsync(bookingId, cancellationToken);
                if (result?.Status == PaymentStatus.Captured)
                {
                    db.ChangeTracker.Clear();
                    await CompleteQueueAsync(bookingId, cancellationToken);
                }
                return (result, error);
            }
            catch (Exception exception) when (attempt < 2 && IsDeadlock(exception))
            {
                logger.LogWarning(exception, "Retrying capture confirmation after a database deadlock for booking {BookingId}.", bookingId);
                db.ChangeTracker.Clear();
                await Task.Delay(TimeSpan.FromMilliseconds(50 * (attempt + 1)), cancellationToken);
            }
        }
    }

    private async Task<(CheckoutResult? Result, string? Error)> AuthorizeOnceAsync(Guid bookingId, string outcome, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var reservation = await db.Reservations.SingleOrDefaultAsync(r => r.BookingId == bookingId, cancellationToken);
        if (reservation is null) return (null, "Reservation not found.");
        var existing = await db.CheckoutPayments.SingleOrDefaultAsync(p => p.BookingId == bookingId, cancellationToken);
        if (existing is not null)
        {
            await transaction.CommitAsync(cancellationToken);
            return (ToResult(existing), null);
        }

        var booking = await db.Bookings.Include(b => b.SeatBookings)
            .SingleAsync(b => b.BookingId == bookingId, cancellationToken);
        var seats = await db.ReservationSeats.Where(s => s.BookingId == bookingId)
            .ToListAsync(cancellationToken);
        if (!fulfillment.CanFulfill(booking, reservation, seats, DateTime.UtcNow))
            return (null, "The reservation has expired or its seats are no longer available.");

        var payment = new CheckoutPayment
        {
            BookingId = bookingId,
            MessageId = Guid.NewGuid(),
            Status = outcome == "authorization_declined" ? PaymentStatus.AuthDeclined : PaymentStatus.Authorized,
            Amount = reservation.Amount
        };
        db.CheckoutPayments.Add(payment);
        if (payment.Status == PaymentStatus.Authorized)
        {
            var now = DateTime.UtcNow;
            db.CheckoutOutboxMessages.Add(new CheckoutOutboxMessage
            {
                BookingId = bookingId,
                MessageId = payment.MessageId,
                CreatedAt = now,
                NextAttemptAt = now
            });
        }
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return (ToResult(payment), null);
    }

    private async Task<(CheckoutResult? Result, string? Error)> ConfirmCaptureOnceAsync(Guid bookingId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var reservation = await db.Reservations.SingleOrDefaultAsync(r => r.BookingId == bookingId, cancellationToken);
        var payment = await db.CheckoutPayments.SingleOrDefaultAsync(p => p.BookingId == bookingId, cancellationToken);
        if (reservation is null || payment is null)
            return (null, "A checkout payment was not found.");

        if (payment.Status is not (PaymentStatus.Captured or PaymentStatus.CaptureReview))
        {
            var booking = await db.Bookings.Include(b => b.SeatBookings)
                .SingleAsync(b => b.BookingId == bookingId, cancellationToken);
            var seats = await db.ReservationSeats.Where(s => s.BookingId == bookingId)
                .ToListAsync(cancellationToken);
            if (IsAuthorized(payment.Status) && payment.QueuePublishedAt is not null &&
                fulfillment.CanFulfill(booking, reservation, seats, DateTime.UtcNow))
            {
                payment.Status = PaymentStatus.Captured;
                booking.Status = BookingStatus.Confirmed;
                foreach (var seat in booking.SeatBookings) seat.Status = SeatStatus.Confirmed;

                var now = DateTime.UtcNow;
                var draft = new CapturedBookingDraft(Guid.NewGuid(), payment.MessageId, booking.BookingId, booking.BookingReference,
                    booking.CustomerId, booking.ShowtimeId, now, DateTime.SpecifyKind(booking.CreatedAt, DateTimeKind.Utc), payment.Amount,
                    booking.SeatBookings.OrderBy(s => s.SeatId)
                        .Select(s => new PaymentCapturedSeat(s.SeatId, s.TicketCategory, s.PricePaid)).ToList());
                db.PaymentCapturedOutboxMessages.Add(new PaymentCapturedOutboxMessage
                {
                    EventId = draft.EventId,
                    BookingId = bookingId,
                    Payload = JsonSerializer.Serialize(draft),
                    CreatedAt = now,
                    NextAttemptAt = now
                });
            }
            else
            {
                payment.Status = PaymentStatus.CaptureReview;
                logger.LogWarning("Capture confirmation for booking {BookingId} requires reconciliation because checkout was not ready or the reservation cannot be fulfilled.", bookingId);
            }
            await db.SaveChangesAsync(cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
        return (ToResult(payment), null);
    }

    private async Task CompleteQueueAsync(Guid bookingId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var payment = await db.CheckoutPayments.FromSqlInterpolated(
            $"SELECT * FROM [booking].[CheckoutPayments] WITH (UPDLOCK, HOLDLOCK) WHERE [BookingId] = {bookingId}")
            .SingleAsync(cancellationToken);
        if (payment.QueuePublishedAt is not null && payment.QueueCompletedAt is null)
        {
            await queue.CompleteAsync(bookingId, cancellationToken);
            payment.QueueCompletedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
    }

    private static bool IsAuthorized(string status) =>
        status is PaymentStatus.Authorized or PaymentStatus.CapturePending or PaymentStatus.ReadyForCapture;

    private static bool IsDeadlock(Exception exception) =>
        exception is SqlException { Number: 1205 } ||
        exception is DbUpdateException { InnerException: SqlException { Number: 1205 } };

    private static CheckoutResult ToResult(CheckoutPayment payment) =>
        new(payment.BookingId, payment.Status, payment.Amount, "GBP");

}
