using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ShowtimeApi.Contracts;
using Galaxy.ShowtimeApi.Data;

namespace Galaxy.ShowtimeApi.Repositories;

public sealed class TicketZoneReadRepository(ShowtimeDbContext db)
    : ReadRepository<TicketZone, string, TicketZoneDto, TicketZoneFilter>(db, nameof(TicketZone.TicketZoneId),
        e => new TicketZoneDto(e.TicketZoneId, e.Name, e.DisplayOrder, e.IsActive, e.CreatedAt))
{
    protected override IQueryable<TicketZone> ApplyFilter(IQueryable<TicketZone> query, TicketZoneFilter filter)
    {
        if (filter.IsActive is { } isActive)
        {
            query = query.Where(e => e.IsActive == isActive);
        }

        return query;
    }
}
