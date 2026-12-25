using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Services;

public interface ILocationEntityService
{
    Task<PagedResult<LocationDto>> ListLocationsAsync(LocationFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<LocationDto>> GetLocationsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<LocationDto?> GetLocationAsync(Guid id, CancellationToken cancellationToken);
    Task<LocationDto> CreateLocationAsync(LocationRequest request, CancellationToken cancellationToken);
    Task<LocationDto?> UpdateLocationAsync(Guid id, LocationRequest request, CancellationToken cancellationToken);
    Task<LocationDto?> PatchLocationAsync(Guid id, LocationPatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteLocationAsync(Guid id, CancellationToken cancellationToken);
}
