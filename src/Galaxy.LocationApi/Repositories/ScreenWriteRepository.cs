using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

namespace Galaxy.LocationApi.Repositories;

public sealed class ScreenWriteRepository(LocationDbContext db, IReadRepository<int, ScreenDto, ScreenFilter> reader)
    : WriteRepository<Screen, int, ScreenDto, ScreenFilter, ScreenRequest, ScreenRequest, ScreenPatch>(db, reader)
{
    protected override Screen ToEntity(ScreenRequest request)
    {
        var entity = new Screen();
        ApplyUpdate(entity, request);
        return entity;
    }

    protected override void ApplyUpdate(Screen entity, ScreenRequest request)
    {
        entity.CinemaId = request.CinemaId;
        entity.Name = request.Name;
        entity.SeatMatrixJson = request.SeatMatrixJson;
        entity.TotalCapacity = request.TotalCapacity;
        entity.LayoutVersion = request.LayoutVersion;
        entity.UpdatedAt = DateTime.UtcNow;
    }

    protected override void ApplyPatch(Screen entity, ScreenPatch patch)
    {
        entity.CinemaId = patch.CinemaId ?? entity.CinemaId;
        entity.Name = patch.Name ?? entity.Name;
        entity.SeatMatrixJson = patch.SeatMatrixJson ?? entity.SeatMatrixJson;
        entity.TotalCapacity = patch.TotalCapacity ?? entity.TotalCapacity;
        entity.LayoutVersion = patch.LayoutVersion ?? entity.LayoutVersion;
        entity.UpdatedAt = DateTime.UtcNow;
    }
}
