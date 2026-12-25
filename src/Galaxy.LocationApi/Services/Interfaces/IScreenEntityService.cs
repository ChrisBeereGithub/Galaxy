using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Services;

public interface IScreenEntityService
{
    Task<PagedResult<ScreenDto>> ListScreensAsync(ScreenFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<ScreenDto>> GetScreensAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<ScreenDto?> GetScreenAsync(Guid id, CancellationToken cancellationToken);
    Task<ScreenDto> CreateScreenAsync(ScreenRequest request, CancellationToken cancellationToken);
    Task<ScreenDto?> UpdateScreenAsync(Guid id, ScreenRequest request, CancellationToken cancellationToken);
    Task<ScreenDto?> PatchScreenAsync(Guid id, ScreenPatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteScreenAsync(Guid id, CancellationToken cancellationToken);
}
