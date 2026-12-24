using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Services;

public interface ICinemasEntityService
{
    Task<PagedResult<CinemaDto>> ListCinemasAsync(CinemaFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<CinemaDto>> GetCinemasAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);
    Task<CinemaDto?> GetCinemaAsync(int id, CancellationToken cancellationToken);
    Task<CinemaDto> CreateCinemaAsync(CinemaRequest request, CancellationToken cancellationToken);
    Task<CinemaDto?> UpdateCinemaAsync(int id, CinemaRequest request, CancellationToken cancellationToken);
    Task<CinemaDto?> PatchCinemaAsync(int id, CinemaPatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteCinemaAsync(int id, CancellationToken cancellationToken);
}
