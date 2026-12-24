namespace Galaxy.BookingApi.Services.Interfaces;

public interface IReservationExpiryWorkerService
{
    Task ExpireReservationsAsync(CancellationToken cancellationToken);
}
