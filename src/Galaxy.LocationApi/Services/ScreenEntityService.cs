using System.Linq.Expressions;
using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.ServiceDefaults.Reads;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.LocationApi.Services;

public sealed class ScreenEntityService(LocationDbContext db) : IScreenEntityService
{
    private static readonly Expression<Func<Screen, ScreenDto>> Projection = e =>
        new ScreenDto(e.ScreenId, e.CinemaId, e.Name, e.TotalCapacity, e.LayoutVersion, e.SeatMatrixJson, e.UpdatedAt);

    public async Task<PagedResult<ScreenDto>> ListScreensAsync(ScreenFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.Screens.AsNoTracking();
        if (filter.CinemaIds is { Length: > 0 } ids) { var keys = ids.ToList(); query = query.Where(e => keys.Contains(e.CinemaId)); }
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(e => e.ScreenId).Skip((page - 1) * pageSize).Take(pageSize).Select(Projection).ToListAsync(cancellationToken);
        return new(items, page, pageSize, total);
    }

    public async Task<IReadOnlyList<ScreenDto>> GetScreensAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.Screens.AsNoTracking().Where(e => keys.Contains(e.ScreenId)).OrderBy(e => e.ScreenId).Select(Projection).ToListAsync(cancellationToken);
    }

    public Task<ScreenDto?> GetScreenAsync(Guid id, CancellationToken cancellationToken) =>
        db.Screens.AsNoTracking().Where(e => e.ScreenId == id).Select(Projection).SingleOrDefaultAsync(cancellationToken);

    public async Task<ScreenDto> CreateScreenAsync(ScreenRequest request, CancellationToken cancellationToken)
    {
        var entity = new Screen();
        Apply(entity, request);
        db.Screens.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetScreenAsync(entity.ScreenId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }

    public async Task<ScreenDto?> UpdateScreenAsync(Guid id, ScreenRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Screens.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        Apply(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetScreenAsync(id, cancellationToken);
    }

    public async Task<ScreenDto?> PatchScreenAsync(Guid id, ScreenPatch patch, CancellationToken cancellationToken)
    {
        var entity = await db.Screens.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        entity.CinemaId = patch.CinemaId ?? entity.CinemaId;
        entity.Name = patch.Name ?? entity.Name;
        entity.SeatMatrixJson = patch.SeatMatrixJson ?? entity.SeatMatrixJson;
        entity.TotalCapacity = patch.TotalCapacity ?? entity.TotalCapacity;
        entity.LayoutVersion = patch.LayoutVersion ?? entity.LayoutVersion;
        entity.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return await GetScreenAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteScreenAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await db.Screens.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.Screens.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static void Apply(Screen entity, ScreenRequest request)
    {
        entity.CinemaId = request.CinemaId;
        entity.Name = request.Name;
        entity.SeatMatrixJson = request.SeatMatrixJson;
        entity.TotalCapacity = request.TotalCapacity;
        entity.LayoutVersion = request.LayoutVersion;
        entity.UpdatedAt = DateTime.UtcNow;
    }
}
