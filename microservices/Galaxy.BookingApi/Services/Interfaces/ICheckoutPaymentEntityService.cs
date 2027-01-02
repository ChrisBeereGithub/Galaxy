using Galaxy.BookingApi.Services;

namespace Galaxy.BookingApi.Checkout.Interfaces;

public interface ICheckoutPaymentEntityService
{
    Task<CheckoutResult?> GetAsync(Guid bookingId, CancellationToken cancellationToken);
}
