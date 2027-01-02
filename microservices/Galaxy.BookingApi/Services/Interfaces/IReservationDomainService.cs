using Galaxy.BookingApi.Contracts;

namespace Galaxy.BookingApi.Services.Interfaces;

public interface IReservationDomainService
{
    Task<ReservationResponse?> CreateAsync(ReservationRequest request, CancellationToken cancellationToken);
    Task ExpireAsync(CancellationToken cancellationToken);
}
