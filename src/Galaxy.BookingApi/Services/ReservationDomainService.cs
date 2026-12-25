using System.ComponentModel.DataAnnotations;
using System.Data;
using Galaxy.BookingApi.Constants;
using Galaxy.BookingApi.Contracts;
using Galaxy.BookingApi.Data;
using Galaxy.BookingApi.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.BookingApi.Services;

/// <summary>Coordinates reservation operations across the domain.</summary>
public sealed class ReservationDomainService(
    BookingDbContext db,
    ILogger<ReservationDomainService> logger) : IReservationDomainService
{
    public async Task<ReservationResponse?> CreateAsync(ReservationRequest request, CancellationToken cancellationToken)
    {
        Validator.ValidateObject(request, new ValidationContext(request), validateAllProperties: true);
        var deadlockRetries = 0;
        var referenceRetries = 0;
        for (;;)
        {
            var reference = BookingReferenceGenerator.Generate();
            try
            {
                return await CreateOnceAsync(request, reference, cancellationToken);
            }
            catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 } && referenceRetries < 4)
            {
                db.ChangeTracker.Clear();
                if (!await db.Bookings.AsNoTracking().AnyAsync(b => b.BookingReference == reference, cancellationToken))
                    throw;
                referenceRetries++;
                logger.LogWarning("Retrying simulated reservation after a booking reference collision.");
            }
            catch (Exception exception) when (IsDeadlock(exception) && deadlockRetries < 2)
            {
                deadlockRetries++;
                logger.LogWarning(exception, "Retrying simulated reservation after a database deadlock for showtime {ShowtimeId}.", request.ShowtimeId);
                db.ChangeTracker.Clear();
                await Task.Delay(TimeSpan.FromMilliseconds(50 * deadlockRetries), cancellationToken);
            }
        }
    }

    public async Task ExpireAsync(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var expiredIds = await (from reservation in db.Reservations.AsNoTracking()
                                join booking in db.Bookings.AsNoTracking() on reservation.BookingId equals booking.BookingId
                                where booking.Status == BookingStatus.Reserved && booking.ExpiresAt <= now
                                orderby booking.BookingId
                                select booking.BookingId).Take(100).ToListAsync(cancellationToken);
        foreach (var id in expiredIds)
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            var reservation = await db.Reservations.SingleAsync(r => r.BookingId == id, cancellationToken);
            var payment = await db.CheckoutPayments.SingleOrDefaultAsync(p => p.BookingId == id, cancellationToken);
            var booking = await db.Bookings.Include(b => b.SeatBookings).SingleAsync(b => b.BookingId == id, cancellationToken);
            if (booking.Status == BookingStatus.Reserved && booking.ExpiresAt <= DateTime.UtcNow)
            {
                booking.Status = BookingStatus.Expired;
                if (payment?.Status is PaymentStatus.Authorized or PaymentStatus.CapturePending or PaymentStatus.ReadyForCapture) payment.Status = PaymentStatus.Voided;
                db.ShowtimeSeatBookings.RemoveRange(booking.SeatBookings);
                await db.SaveChangesAsync(cancellationToken);
            }
            await transaction.CommitAsync(cancellationToken);
            db.ChangeTracker.Clear();
        }
    }

    private async Task<ReservationResponse?> CreateOnceAsync(ReservationRequest request, string reference, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var now = DateTime.UtcNow;
        now = new DateTime(now.Ticks - now.Ticks % TimeSpan.TicksPerSecond, DateTimeKind.Utc);
        var seats = request.Seats!.Select(s => s!).ToArray();
        var seatIds = seats.Select(s => s.SeatId!).ToArray();
        var occupied = await db.ShowtimeSeatBookings.Include(s => s.Booking)
            .Where(s => s.ShowtimeId == request.ShowtimeId && seatIds.Contains(s.SeatId))
            .ToListAsync(cancellationToken);
        if (occupied.Any(s => s.Booking.Status != BookingStatus.Reserved ||
                              !s.Booking.ExpiresAt.HasValue || s.Booking.ExpiresAt > now)) return null;

        var expiredIds = occupied.Select(s => s.BookingId).Distinct().ToArray();
        if (expiredIds.Length != 0)
        {
            var managedCount = await db.Reservations.CountAsync(r => expiredIds.Contains(r.BookingId), cancellationToken);
            if (managedCount != expiredIds.Length) return null;
            var expiredBookings = await db.Bookings.Where(b => expiredIds.Contains(b.BookingId)).ToListAsync(cancellationToken);
            var expiredSeats = await db.ShowtimeSeatBookings.Where(s => expiredIds.Contains(s.BookingId)).ToListAsync(cancellationToken);
            var payments = await db.CheckoutPayments.Where(p => expiredIds.Contains(p.BookingId) &&
                (p.Status == PaymentStatus.Authorized || p.Status == PaymentStatus.CapturePending || p.Status == PaymentStatus.ReadyForCapture)).ToListAsync(cancellationToken);
            foreach (var expiredBooking in expiredBookings) expiredBooking.Status = BookingStatus.Expired;
            foreach (var payment in payments) payment.Status = PaymentStatus.Voided;
            db.ShowtimeSeatBookings.RemoveRange(expiredSeats);
            await db.SaveChangesAsync(cancellationToken);
        }

        var booking = new Booking
        {
            BookingReference = reference,
            CustomerId = request.CustomerId,
            ShowtimeId = request.ShowtimeId,
            Status = BookingStatus.Reserved,
            TotalAmount = seats.Sum(s => s.Price!.Value),
            ExpiresAt = now.AddMinutes(5),
            SeatBookings = seats.Select(s => new ShowtimeSeatBooking
            {
                ShowtimeId = request.ShowtimeId,
                SeatId = s.SeatId!,
                TicketCategory = s.TicketCategory!,
                PricePaid = s.Price!.Value,
                Status = SeatStatus.Reserved
            }).ToList()
        };
        db.Bookings.Add(booking);
        await db.SaveChangesAsync(cancellationToken);
        db.Reservations.Add(new Reservation
        {
            BookingId = booking.BookingId,
            ShowtimeId = request.ShowtimeId,
            SeatCount = seats.Length,
            Amount = booking.TotalAmount
        });
        db.ReservationSeats.AddRange(seats.Select(s => new ReservationSeat
        {
            BookingId = booking.BookingId,
            SeatId = s.SeatId!,
            TicketCategory = s.TicketCategory!,
            Price = s.Price!.Value
        }));
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new ReservationResponse(booking.BookingId, booking.BookingReference, booking.CustomerId,
            booking.ShowtimeId, booking.Status, booking.TotalAmount, booking.ExpiresAt.Value, booking.CreatedAt,
            booking.SeatBookings.Select(s => new ReservationSeatResponse(s.SeatId, s.TicketCategory, s.PricePaid, s.Status)).ToArray());
    }

    private static bool IsDeadlock(Exception exception) =>
        exception is SqlException { Number: 1205 } ||
        exception is DbUpdateException { InnerException: SqlException { Number: 1205 } };
}
