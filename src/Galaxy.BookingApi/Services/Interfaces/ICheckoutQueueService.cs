namespace Galaxy.BookingApi.Services.Interfaces;

public interface ICheckoutQueueService
{
    Task PublishAsync(Guid bookingId, Guid messageId, CancellationToken cancellationToken);

    Task CompleteAsync(Guid bookingId, CancellationToken cancellationToken);
}
