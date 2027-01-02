using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Services;

public interface IScreenEntityService
{
    Task<PagedResult<ScreenResponse>> ListScreensAsync(ScreenFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<ScreenResponse>> GetScreensAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<ScreenResponse?> GetScreenAsync(Guid id, CancellationToken cancellationToken);
    Task<ScreenResponse> CreateScreenAsync(ScreenRequest request, CancellationToken cancellationToken);
    Task<ScreenResponse?> UpdateScreenAsync(Guid id, ScreenRequest request, CancellationToken cancellationToken);

    Task<bool> DeleteScreenAsync(Guid id, CancellationToken cancellationToken);
}
