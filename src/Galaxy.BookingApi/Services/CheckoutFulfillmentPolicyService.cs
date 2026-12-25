using Galaxy.BookingApi.Constants;
using Galaxy.BookingApi.Data;
using Galaxy.BookingApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.BookingApi.Services;

public sealed class CheckoutFulfillmentPolicyService(BookingDbContext db) : ICheckoutFulfillmentPolicyService
{
    public async Task<bool> IsOutboxEligibleAsync(Guid bookingId, CancellationToken cancellationToken)
    {
        var payment = await db.CheckoutPayments.AsNoTracking()
            .SingleAsync(p => p.BookingId == bookingId, cancellationToken);
        var reservation = await db.Reservations.AsNoTracking()
            .SingleAsync(r => r.BookingId == bookingId, cancellationToken);
        var booking = await db.Bookings.AsNoTracking().Include(b => b.SeatBookings)
            .SingleAsync(b => b.BookingId == bookingId, cancellationToken);
        var seats = await db.ReservationSeats.AsNoTracking()
            .Where(s => s.BookingId == bookingId).ToListAsync(cancellationToken);

        return IsAuthorized(payment.Status) &&
            CanFulfill(booking, reservation, seats, DateTime.UtcNow);
    }

    public bool CanFulfill(Booking booking, Reservation reservation,
        IReadOnlyCollection<ReservationSeat> seats, DateTime now) =>
        booking.Status == BookingStatus.Reserved && booking.ExpiresAt is { } expires && expires > now &&
        booking.ShowtimeId == reservation.ShowtimeId && reservation.SeatCount > 0 &&
        seats.Count == reservation.SeatCount && booking.SeatBookings.Count == reservation.SeatCount &&
        seats.All(expected => booking.SeatBookings.Any(actual =>
            actual.SeatId == expected.SeatId && actual.ShowtimeId == reservation.ShowtimeId &&
            actual.Status == SeatStatus.Reserved && actual.TicketCategory == expected.TicketCategory &&
            actual.PricePaid == expected.Price)) &&
        booking.TotalAmount == reservation.Amount && seats.Sum(seat => seat.Price) == reservation.Amount;

    private static bool IsAuthorized(string status) =>
        status is PaymentStatus.Authorized or PaymentStatus.CapturePending or PaymentStatus.ReadyForCapture;
}
