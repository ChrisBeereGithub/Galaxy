using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.ServiceDefaults.Reads.Repository;

namespace Galaxy.LocationApi.Repositories;

public sealed class CinemaReadRepository(LocationDbContext db)
    : ReadRepository<Cinema, int, CinemaDto, CinemaFilter>(db, nameof(Cinema.CinemaId),
        e => new CinemaDto(e.CinemaId, e.LocationId, e.Name, e.AddressLine1, e.Postcode,
            e.Latitude, e.Longitude, e.ExternalPlaceId, e.CreatedAt))
{
    protected override IQueryable<Cinema> ApplyFilter(IQueryable<Cinema> query, CinemaFilter filter)
    {
        if (filter.LocationIds is { Length: > 0 } ids)
        {
            var locationIds = ids.ToList();
            query = query.Where(e => locationIds.Contains(e.LocationId));
        }

        return query;
    }
}
