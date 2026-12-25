using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;

namespace Galaxy.ShowtimeApi.Services;

public interface IShowtimeEntityService
{
    Task<PagedResult<ShowtimeDto>> ListShowtimesAsync(ShowtimeFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<ShowtimeDto>> GetShowtimesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<ShowtimeDto?> GetShowtimeAsync(Guid id, CancellationToken cancellationToken);
    Task<ShowtimeDto> CreateShowtimeAsync(ShowtimeRequest request, CancellationToken cancellationToken);
    Task<ShowtimeDto?> UpdateShowtimeAsync(Guid id, ShowtimeRequest request, CancellationToken cancellationToken);
    Task<ShowtimeDto?> PatchShowtimeAsync(Guid id, ShowtimePatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteShowtimeAsync(Guid id, CancellationToken cancellationToken);
}
