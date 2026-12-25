using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Services;

public interface ICinemasEntityService
{
    Task<PagedResult<CinemaDto>> ListCinemasAsync(CinemaFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<CinemaDto>> GetCinemasAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<CinemaDto?> GetCinemaAsync(Guid id, CancellationToken cancellationToken);
    Task<CinemaDto> CreateCinemaAsync(CinemaRequest request, CancellationToken cancellationToken);
    Task<CinemaDto?> UpdateCinemaAsync(Guid id, CinemaRequest request, CancellationToken cancellationToken);
    Task<CinemaDto?> PatchCinemaAsync(Guid id, CinemaPatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteCinemaAsync(Guid id, CancellationToken cancellationToken);
}
