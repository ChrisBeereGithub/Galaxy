namespace Galaxy.BookingApi.Reservations.Interfaces;

public interface IReservationService
{
    Task<ReservationResponse?> CreateAsync(ReservationRequest request, CancellationToken cancellationToken);
}
