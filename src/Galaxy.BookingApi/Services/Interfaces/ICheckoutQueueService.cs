namespace Galaxy.BookingApi.Services.Interfaces;

public interface ICheckoutQueueService
{
    Task PublishAsync(int bookingId, Guid messageId, CancellationToken cancellationToken);

    Task CompleteAsync(int bookingId, CancellationToken cancellationToken);
}
