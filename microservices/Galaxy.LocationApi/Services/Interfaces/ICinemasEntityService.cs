using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Services;

public interface ICinemasEntityService
{
    Task<PagedResult<CinemaResponse>> ListCinemasAsync(CinemaFilter filter, CancellationToken cancellationToken);
    Task<IReadOnlyList<CinemaResponse>> GetCinemasAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<CinemaResponse?> GetCinemaAsync(Guid id, CancellationToken cancellationToken);
    Task<CinemaResponse> CreateCinemaAsync(CinemaRequest request, CancellationToken cancellationToken);
    Task<CinemaResponse?> UpdateCinemaAsync(Guid id, CinemaRequest request, CancellationToken cancellationToken);

    Task<bool> DeleteCinemaAsync(Guid id, CancellationToken cancellationToken);
}
