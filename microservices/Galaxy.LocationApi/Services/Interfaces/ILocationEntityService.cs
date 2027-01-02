using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Services;

public interface ILocationEntityService
{
    Task<PagedResult<LocationResponse>> ListLocationsAsync(LocationFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<LocationResponse>> GetLocationsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<LocationResponse?> GetLocationAsync(Guid id, CancellationToken cancellationToken);
    Task<LocationResponse> CreateLocationAsync(LocationRequest request, CancellationToken cancellationToken);
    Task<LocationResponse?> UpdateLocationAsync(Guid id, LocationRequest request, CancellationToken cancellationToken);

    Task<bool> DeleteLocationAsync(Guid id, CancellationToken cancellationToken);
}
