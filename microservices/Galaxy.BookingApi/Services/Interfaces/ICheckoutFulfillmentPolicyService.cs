using Galaxy.BookingApi.Data;

namespace Galaxy.BookingApi.Services.Interfaces;

public interface ICheckoutFulfillmentPolicyService
{
    Task<bool> IsOutboxEligibleAsync(Guid bookingId, CancellationToken cancellationToken);

    bool CanFulfill(Booking booking, Reservation reservation,
        IReadOnlyCollection<ReservationSeat> seats, DateTime now);
}
