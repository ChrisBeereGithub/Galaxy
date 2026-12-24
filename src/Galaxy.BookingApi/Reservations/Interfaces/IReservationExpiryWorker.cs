namespace Galaxy.BookingApi.Reservations.Interfaces;

public interface IReservationExpiryWorker
{
    Task ExpireReservationsAsync(CancellationToken cancellationToken);
}
