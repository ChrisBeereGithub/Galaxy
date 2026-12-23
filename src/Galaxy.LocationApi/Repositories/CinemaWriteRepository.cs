using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

namespace Galaxy.LocationApi.Repositories;

public sealed class CinemaWriteRepository(LocationDbContext db, IReadRepository<int, CinemaDto, CinemaFilter> reader)
    : WriteRepository<Cinema, int, CinemaDto, CinemaFilter, CinemaRequest, CinemaRequest, CinemaPatch>(db, reader)
{
    protected override Cinema ToEntity(CinemaRequest request)
    {
        var entity = new Cinema();
        ApplyUpdate(entity, request);
        return entity;
    }

    protected override void ApplyUpdate(Cinema entity, CinemaRequest request)
    {
        entity.LocationId = request.LocationId;
        entity.Name = request.Name;
        entity.AddressLine1 = request.AddressLine1;
        entity.Postcode = request.Postcode;
        entity.Latitude = request.Latitude;
        entity.Longitude = request.Longitude;
        entity.ExternalPlaceId = request.ExternalPlaceId;
    }

    protected override void ApplyPatch(Cinema entity, CinemaPatch patch)
    {
        entity.LocationId = patch.LocationId ?? entity.LocationId;
        entity.Name = patch.Name ?? entity.Name;
        entity.AddressLine1 = patch.AddressLine1 ?? entity.AddressLine1;
        entity.Postcode = patch.Postcode ?? entity.Postcode;
        entity.Latitude = patch.Latitude ?? entity.Latitude;
        entity.Longitude = patch.Longitude ?? entity.Longitude;
        entity.ExternalPlaceId = patch.ExternalPlaceId ?? entity.ExternalPlaceId;
    }
}
