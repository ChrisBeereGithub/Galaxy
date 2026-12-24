namespace Galaxy.BookingApi.Checkout.Interfaces;

public interface ICheckoutOutboxPublisherService
{
    Task PublishDueAsync(CancellationToken cancellationToken);

    Task PublishAsync(int bookingId, CancellationToken cancellationToken);
}
