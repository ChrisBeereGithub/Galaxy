using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

namespace Galaxy.LocationApi.Repositories;

public sealed class LocationWriteRepository(LocationDbContext db, IReadRepository<int, LocationDto, LocationFilter> reader)
    : WriteRepository<Location, int, LocationDto, LocationFilter, LocationRequest, LocationRequest, LocationPatch>(db, reader)
{
    protected override Location ToEntity(LocationRequest request) => new()
    {
        Name = request.Name,
        Region = request.Region,
        CountryCode = request.CountryCode,
        TimeZoneId = request.TimeZoneId,
    };

    protected override void ApplyUpdate(Location entity, LocationRequest request)
    {
        entity.Name = request.Name;
        entity.Region = request.Region;
        entity.CountryCode = request.CountryCode;
        entity.TimeZoneId = request.TimeZoneId;
    }

    protected override void ApplyPatch(Location entity, LocationPatch patch)
    {
        entity.Name = patch.Name ?? entity.Name;
        entity.Region = patch.Region ?? entity.Region;
        entity.CountryCode = patch.CountryCode ?? entity.CountryCode;
        entity.TimeZoneId = patch.TimeZoneId ?? entity.TimeZoneId;
    }
}
