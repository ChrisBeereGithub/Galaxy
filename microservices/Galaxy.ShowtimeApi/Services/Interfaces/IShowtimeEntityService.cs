using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;

namespace Galaxy.ShowtimeApi.Services;

public interface IShowtimeEntityService
{
    Task<PagedResult<ShowtimeResponse>> ListShowtimesAsync(ShowtimeFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<ShowtimeResponse>> GetShowtimesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<ShowtimeResponse?> GetShowtimeAsync(Guid id, CancellationToken cancellationToken);
    Task<ShowtimeResponse> CreateShowtimeAsync(ShowtimeRequest request, CancellationToken cancellationToken);
    Task<ShowtimeResponse?> UpdateShowtimeAsync(Guid id, ShowtimeRequest request, CancellationToken cancellationToken);

    Task<bool> DeleteShowtimeAsync(Guid id, CancellationToken cancellationToken);
}
