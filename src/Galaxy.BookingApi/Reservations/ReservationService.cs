using System.ComponentModel.DataAnnotations;
using System.Data;
using Galaxy.BookingApi.Data;
using Galaxy.BookingApi.Reservations.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.BookingApi.Reservations;

public sealed class ReservationService(BookingDbContext db, ILogger<ReservationService> logger) : IReservationService
{
    /// <summary>
    /// Validates a simulated reservation request and attempts to hold its seats for five minutes.
    /// </summary>
    /// <param name="request">The customer, showtime, seats, ticket categories and caller-supplied prices to reserve.</param>
    /// <param name="cancellationToken">A token used to cancel database operations and retry delays.</param>
    /// <returns>The created reservation, or <see langword="null"/> if the requested seats cannot be reserved.</returns>
    /// <exception cref="ValidationException">The request does not meet the reservation validation rules.</exception>
    /// <remarks>
    /// SQL deadlocks are retried up to twice, clearing the tracked entities before each retry.
    /// Other errors and cancellation propagate to the caller. Creating a reservation does not authorize payment.
    /// </remarks>
    public async Task<ReservationResponse?> CreateAsync(ReservationRequest request, CancellationToken cancellationToken)
    {
        Validator.ValidateObject(request, new ValidationContext(request), validateAllProperties: true);

        for (var attempt = 0; ; attempt++)
        {
            try
            {
                return await CreateOnceAsync(request, cancellationToken);
            }
            catch (Exception exception) when (IsDeadlock(exception) && attempt < 2)
            {
                logger.LogWarning(exception, "Retrying simulated reservation after a database deadlock for showtime {ShowtimeId}.", request.ShowtimeId);
                db.ChangeTracker.Clear();
                await Task.Delay(TimeSpan.FromMilliseconds(50 * (attempt + 1)), cancellationToken);
            }
        }
    }

    /// <summary>
    /// Attempts one transactional reservation, reclaiming conflicting expired managed holds when possible.
    /// </summary>
    /// <param name="request">The previously validated reservation request.</param>
    /// <param name="cancellationToken">A token used to cancel database operations.</param>
    /// <returns>The committed reservation, or <see langword="null"/> if a conflicting hold cannot be reclaimed.</returns>
    /// <remarks>
    /// A serializable transaction checks seat availability, expires eligible conflicting bookings,
    /// voids their authorized or ready payments and releases their seats. It then creates the booking,
    /// five-minute seat hold and original seat and price snapshots used by checkout fulfillment checks.
    /// Payments requiring capture review are preserved. No payment is authorized or captured here.
    /// </remarks>
    private async Task<ReservationResponse?> CreateOnceAsync(ReservationRequest request, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var now = DateTime.UtcNow;
        now = new DateTime(now.Ticks - now.Ticks % TimeSpan.TicksPerSecond, DateTimeKind.Utc);
        var seats = request.Seats!.Select(s => s!).ToArray();
        var seatIds = seats.Select(s => s.SeatId!).ToArray();

        var occupied = await db.ShowtimeSeatBookings
            .Include(s => s.Booking)
            .Where(s => s.ShowtimeId == request.ShowtimeId && seatIds.Contains(s.SeatId))
            .ToListAsync(cancellationToken);

        if (occupied.Any(s => s.Booking.Status != "RESERVED" ||
                              !s.Booking.ExpiresAt.HasValue || s.Booking.ExpiresAt > now))
            return null;

        var expiredIds = occupied.Select(s => s.BookingId).Distinct().ToArray();
        if (expiredIds.Length != 0)
        {
            var managedCount = await db.CheckoutReservations.CountAsync(r => expiredIds.Contains(r.BookingId), cancellationToken);
            if (managedCount != expiredIds.Length)
                return null;

            var expiredBookings = await db.Bookings.Where(b => expiredIds.Contains(b.BookingId)).ToListAsync(cancellationToken);
            var expiredSeats = await db.ShowtimeSeatBookings.Where(s => expiredIds.Contains(s.BookingId)).ToListAsync(cancellationToken);
            var payments = await db.CheckoutPayments
                .Where(p => expiredIds.Contains(p.BookingId) && (p.Status == "AUTHORIZED" || p.Status == "CAPTURE_PENDING" || p.Status == "READY_FOR_CAPTURE"))
                .ToListAsync(cancellationToken);

            foreach (var booking in expiredBookings)
                booking.Status = "EXPIRED";
            foreach (var payment in payments)
                payment.Status = "VOIDED";
            db.ShowtimeSeatBookings.RemoveRange(expiredSeats);
            await db.SaveChangesAsync(cancellationToken);
        }

        var bookingToCreate = new Booking
        {
            BookingReference = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            CustomerId = request.CustomerId,
            ShowtimeId = request.ShowtimeId,
            Status = "RESERVED",
            TotalAmount = seats.Sum(s => s.Price!.Value),
            ExpiresAt = now.AddMinutes(5),
            SeatBookings = seats.Select(s => new ShowtimeSeatBooking
            {
                ShowtimeId = request.ShowtimeId,
                SeatId = s.SeatId!,
                TicketCategory = s.TicketCategory!,
                PricePaid = s.Price!.Value,
                Status = "RESERVED"
            }).ToList()
        };
        db.Bookings.Add(bookingToCreate);
        await db.SaveChangesAsync(cancellationToken);
        db.CheckoutReservations.Add(new CheckoutReservation
        {
            BookingId = bookingToCreate.BookingId,
            ShowtimeId = request.ShowtimeId,
            SeatCount = seats.Length,
            Amount = bookingToCreate.TotalAmount
        });
        db.CheckoutReservationSeats.AddRange(seats.Select(s => new CheckoutReservationSeat
        {
            BookingId = bookingToCreate.BookingId,
            SeatId = s.SeatId!,
            TicketCategory = s.TicketCategory!,
            Price = s.Price!.Value
        }));
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new ReservationResponse(
            bookingToCreate.BookingId, bookingToCreate.BookingReference, bookingToCreate.CustomerId,
            bookingToCreate.ShowtimeId, bookingToCreate.Status, bookingToCreate.TotalAmount,
            bookingToCreate.ExpiresAt.Value, bookingToCreate.CreatedAt,
            bookingToCreate.SeatBookings.Select(s => new ReservationSeatResponse(s.SeatId, s.TicketCategory, s.PricePaid, s.Status)).ToArray());
    }

    /// <summary>Determines whether an exception identifies a SQL Server deadlock eligible for retry.</summary>
    /// <param name="exception">The exception raised by the database operation.</param>
    /// <returns>
    /// <see langword="true"/> for SQL error 1205, either directly or as the inner exception of a
    /// <see cref="DbUpdateException"/>; otherwise, <see langword="false"/>.
    /// </returns>
    private static bool IsDeadlock(Exception exception) =>
        exception is SqlException { Number: 1205 } ||
        exception is DbUpdateException { InnerException: SqlException { Number: 1205 } };
}
