namespace Galaxy.BookingApi.Checkout.Interfaces;

public interface ICheckoutOutboxPublisher
{
    Task PublishDueAsync(CancellationToken cancellationToken);

    Task PublishAsync(int bookingId, CancellationToken cancellationToken);
}
