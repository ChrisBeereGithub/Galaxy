using System.Linq.Expressions;
using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.ServiceDefaults.Reads;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.LocationApi.Services;

public sealed class LocationEntityService(LocationDbContext db) : ILocationEntityService
{
    private static readonly Expression<Func<Location, LocationDto>> Projection = e =>
        new LocationDto(e.LocationId, e.Name, e.Region, e.CountryCode, e.TimeZoneId, e.CreatedAt);

    public async Task<PagedResult<LocationDto>> ListLocationsAsync(LocationFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.Locations.AsNoTracking();
        if (filter.CountryCode is { } country) query = query.Where(e => e.CountryCode == country);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(e => e.LocationId).Skip((page - 1) * pageSize).Take(pageSize).Select(Projection).ToListAsync(cancellationToken);
        return new(items, page, pageSize, total);
    }

    public async Task<IReadOnlyList<LocationDto>> GetLocationsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.Locations.AsNoTracking().Where(e => keys.Contains(e.LocationId)).OrderBy(e => e.LocationId).Select(Projection).ToListAsync(cancellationToken);
    }

    public Task<LocationDto?> GetLocationAsync(Guid id, CancellationToken cancellationToken) =>
        db.Locations.AsNoTracking().Where(e => e.LocationId == id).Select(Projection).SingleOrDefaultAsync(cancellationToken);

    public async Task<LocationDto> CreateLocationAsync(LocationRequest request, CancellationToken cancellationToken)
    {
        var entity = new Location();
        Apply(entity, request);
        db.Locations.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetLocationAsync(entity.LocationId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }

    public async Task<LocationDto?> UpdateLocationAsync(Guid id, LocationRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Locations.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        Apply(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetLocationAsync(id, cancellationToken);
    }

    public async Task<LocationDto?> PatchLocationAsync(Guid id, LocationPatch patch, CancellationToken cancellationToken)
    {
        var entity = await db.Locations.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        entity.Name = patch.Name ?? entity.Name;
        entity.Region = patch.Region ?? entity.Region;
        entity.CountryCode = patch.CountryCode ?? entity.CountryCode;
        entity.TimeZoneId = patch.TimeZoneId ?? entity.TimeZoneId;
        await db.SaveChangesAsync(cancellationToken);
        return await GetLocationAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteLocationAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await db.Locations.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.Locations.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static void Apply(Location entity, LocationRequest request)
    {
        entity.Name = request.Name;
        entity.Region = request.Region;
        entity.CountryCode = request.CountryCode;
        entity.TimeZoneId = request.TimeZoneId;
    }
}
