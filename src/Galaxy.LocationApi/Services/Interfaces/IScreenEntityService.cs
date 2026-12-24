using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Services;

public interface IScreenEntityService
{
    Task<PagedResult<ScreenDto>> ListScreensAsync(ScreenFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<ScreenDto>> GetScreensAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);
    Task<ScreenDto?> GetScreenAsync(int id, CancellationToken cancellationToken);
    Task<ScreenDto> CreateScreenAsync(ScreenRequest request, CancellationToken cancellationToken);
    Task<ScreenDto?> UpdateScreenAsync(int id, ScreenRequest request, CancellationToken cancellationToken);
    Task<ScreenDto?> PatchScreenAsync(int id, ScreenPatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteScreenAsync(int id, CancellationToken cancellationToken);
}
