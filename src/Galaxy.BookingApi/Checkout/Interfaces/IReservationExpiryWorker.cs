namespace Galaxy.BookingApi.Checkout.Interfaces;

public interface IReservationExpiryWorker
{
    Task ExpireReservationsAsync(CancellationToken cancellationToken);
}
