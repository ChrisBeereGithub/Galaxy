using System.Data;
using Galaxy.BookingApi.Checkout.Interfaces;
using Galaxy.BookingApi.Data;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.BookingApi.Checkout;

/// <summary>Releases expired managed reservations and voids their simulated authorizations.</summary>
/// <remarks>
/// The development-only hosted service creates a scoped worker for each expiry pass. No payment
/// provider is contacted; database errors and cancellation propagate to the hosted service.
/// </remarks>
public sealed class ReservationExpiryWorker(BookingDbContext db) : IReservationExpiryWorker
{
    /// <summary>Expires a batch of managed reservations whose seat holds have elapsed.</summary>
    /// <param name="cancellationToken">A token used to cancel database operations.</param>
    /// <returns>A task that completes after the selected reservations have been checked.</returns>
    /// <remarks>
    /// Selects up to 100 expired bookings still marked <c>RESERVED</c> and associated with a
    /// checkout reservation. Each is rechecked in a serializable transaction. If still expired,
    /// the booking becomes <c>EXPIRED</c>, any authorized, legacy pending or ready payment becomes
    /// <c>VOIDED</c>, and its seat bookings are removed to release the seats.
    /// </remarks>
    public async Task ExpireReservationsAsync(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var expiredIds = await (from reservation in db.CheckoutReservations.AsNoTracking()
                                join booking in db.Bookings.AsNoTracking() on reservation.BookingId equals booking.BookingId
                                where booking.Status == "RESERVED" && booking.ExpiresAt <= now
                                orderby booking.BookingId
                                select booking.BookingId).Take(100).ToListAsync(cancellationToken);
        foreach (var id in expiredIds)
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            var reservation = await db.CheckoutReservations.SingleAsync(r => r.BookingId == id, cancellationToken);
            var payment = await db.CheckoutPayments.SingleOrDefaultAsync(p => p.BookingId == id, cancellationToken);
            var booking = await db.Bookings.Include(b => b.SeatBookings).SingleAsync(b => b.BookingId == id, cancellationToken);
            if (booking.Status == "RESERVED" && booking.ExpiresAt <= DateTime.UtcNow)
            {
                booking.Status = "EXPIRED";
                if (payment?.Status is "AUTHORIZED" or "CAPTURE_PENDING" or "READY_FOR_CAPTURE") payment.Status = "VOIDED";
                db.ShowtimeSeatBookings.RemoveRange(booking.SeatBookings);
                await db.SaveChangesAsync(cancellationToken);
            }
            await transaction.CommitAsync(cancellationToken);
            db.ChangeTracker.Clear();
        }
    }
}
