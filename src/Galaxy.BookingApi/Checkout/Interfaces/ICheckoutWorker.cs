namespace Galaxy.BookingApi.Checkout.Interfaces;

public interface ICheckoutWorker
{
    Task ExpireReservationsAsync(CancellationToken cancellationToken);
}
