using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;
using Galaxy.ShowtimeApi.Contracts;
using Galaxy.ShowtimeApi.Data;

namespace Galaxy.ShowtimeApi.Repositories;

public sealed class TicketZoneWriteRepository(ShowtimeDbContext db, IReadRepository<string, TicketZoneDto, TicketZoneFilter> reader)
    : WriteRepository<TicketZone, string, TicketZoneDto, TicketZoneFilter, TicketZoneCreateRequest, TicketZoneRequest, TicketZonePatch>(db, reader)
{
    protected override TicketZone ToEntity(TicketZoneCreateRequest request) => new()
    {
        TicketZoneId = request.TicketZoneId,
        Name = request.Name,
        DisplayOrder = request.DisplayOrder,
        IsActive = request.IsActive,
    };

    protected override void ApplyUpdate(TicketZone entity, TicketZoneRequest request)
    {
        entity.Name = request.Name;
        entity.DisplayOrder = request.DisplayOrder;
        entity.IsActive = request.IsActive;
    }

    protected override void ApplyPatch(TicketZone entity, TicketZonePatch patch)
    {
        entity.Name = patch.Name ?? entity.Name;
        entity.DisplayOrder = patch.DisplayOrder ?? entity.DisplayOrder;
        entity.IsActive = patch.IsActive ?? entity.IsActive;
    }
}
