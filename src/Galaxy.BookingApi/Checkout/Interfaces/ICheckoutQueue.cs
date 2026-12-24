namespace Galaxy.BookingApi.Checkout.Interfaces;

public interface ICheckoutQueue
{
    Task PublishAsync(int bookingId, Guid messageId, CancellationToken cancellationToken);

    Task CompleteAsync(int bookingId, CancellationToken cancellationToken);
}
