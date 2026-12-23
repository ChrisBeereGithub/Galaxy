using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.ServiceDefaults.Reads.Repository;

namespace Galaxy.LocationApi.Repositories;

public sealed class LocationReadRepository(LocationDbContext db)
    : ReadRepository<Location, int, LocationDto, LocationFilter>(db, nameof(Location.LocationId),
        e => new LocationDto(e.LocationId, e.Name, e.Region, e.CountryCode, e.TimeZoneId, e.CreatedAt))
{
    protected override IQueryable<Location> ApplyFilter(IQueryable<Location> query, LocationFilter filter)
    {
        if (filter.CountryCode is { } countryCode)
        {
            query = query.Where(e => e.CountryCode == countryCode);
        }

        return query;
    }
}
