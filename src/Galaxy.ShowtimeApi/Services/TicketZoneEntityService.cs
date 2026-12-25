using System.Linq.Expressions;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;
using Galaxy.ShowtimeApi.Data;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.ShowtimeApi.Services;

public sealed class TicketZoneEntityService(ShowtimeDbContext db) : ITicketZoneEntityService
{
    private static readonly Expression<Func<TicketZone, TicketZoneDto>> ZoneProjection = e =>
        new TicketZoneDto(e.TicketZoneId, e.Name, e.DisplayOrder, e.IsActive, e.CreatedAt);

    public async Task<PagedResult<TicketZoneDto>> ListTicketZonesAsync(TicketZoneFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.TicketZones.AsNoTracking();
        if (filter.IsActive is { } active) query = query.Where(e => e.IsActive == active);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(e => e.TicketZoneId).Skip((page - 1) * pageSize).Take(pageSize).Select(ZoneProjection).ToListAsync(cancellationToken);
        return new(items, page, pageSize, total);
    }

    public async Task<IReadOnlyList<TicketZoneDto>> GetTicketZonesAsync(IReadOnlyCollection<string> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.TicketZones.AsNoTracking().Where(e => keys.Contains(e.TicketZoneId)).OrderBy(e => e.TicketZoneId).Select(ZoneProjection).ToListAsync(cancellationToken);
    }

    public Task<TicketZoneDto?> GetTicketZoneAsync(string id, CancellationToken cancellationToken) =>
        db.TicketZones.AsNoTracking().Where(e => e.TicketZoneId == id).Select(ZoneProjection).SingleOrDefaultAsync(cancellationToken);

    public async Task<TicketZoneDto> CreateTicketZoneAsync(TicketZoneCreateRequest request, CancellationToken cancellationToken)
    {
        var entity = new TicketZone { TicketZoneId = request.TicketZoneId, Name = request.Name, DisplayOrder = request.DisplayOrder, IsActive = request.IsActive };
        db.TicketZones.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetTicketZoneAsync(entity.TicketZoneId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }

    public async Task<TicketZoneDto?> UpdateTicketZoneAsync(string id, TicketZoneRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.TicketZones.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        entity.Name = request.Name;
        entity.DisplayOrder = request.DisplayOrder;
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return await GetTicketZoneAsync(id, cancellationToken);
    }

    public async Task<TicketZoneDto?> PatchTicketZoneAsync(string id, TicketZonePatch patch, CancellationToken cancellationToken)
    {
        var entity = await db.TicketZones.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        entity.Name = patch.Name ?? entity.Name;
        entity.DisplayOrder = patch.DisplayOrder ?? entity.DisplayOrder;
        entity.IsActive = patch.IsActive ?? entity.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return await GetTicketZoneAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteTicketZoneAsync(string id, CancellationToken cancellationToken)
    {
        var entity = await db.TicketZones.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.TicketZones.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
