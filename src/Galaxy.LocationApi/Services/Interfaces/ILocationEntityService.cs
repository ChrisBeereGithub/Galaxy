using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Services;

public interface ILocationEntityService
{
    Task<PagedResult<LocationDto>> ListLocationsAsync(LocationFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<LocationDto>> GetLocationsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);
    Task<LocationDto?> GetLocationAsync(int id, CancellationToken cancellationToken);
    Task<LocationDto> CreateLocationAsync(LocationRequest request, CancellationToken cancellationToken);
    Task<LocationDto?> UpdateLocationAsync(int id, LocationRequest request, CancellationToken cancellationToken);
    Task<LocationDto?> PatchLocationAsync(int id, LocationPatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteLocationAsync(int id, CancellationToken cancellationToken);
}
