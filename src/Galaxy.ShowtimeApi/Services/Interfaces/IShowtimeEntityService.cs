using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;

namespace Galaxy.ShowtimeApi.Services;

public interface IShowtimeEntityService
{
    Task<PagedResult<ShowtimeDto>> ListShowtimesAsync(ShowtimeFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<ShowtimeDto>> GetShowtimesAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);
    Task<ShowtimeDto?> GetShowtimeAsync(int id, CancellationToken cancellationToken);
    Task<ShowtimeDto> CreateShowtimeAsync(ShowtimeRequest request, CancellationToken cancellationToken);
    Task<ShowtimeDto?> UpdateShowtimeAsync(int id, ShowtimeRequest request, CancellationToken cancellationToken);
    Task<ShowtimeDto?> PatchShowtimeAsync(int id, ShowtimePatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteShowtimeAsync(int id, CancellationToken cancellationToken);
}
