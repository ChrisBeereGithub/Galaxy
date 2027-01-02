using System.Linq.Expressions;
using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.ServiceDefaults.Reads;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.LocationApi.Services;

public sealed class CinemaEntityService(LocationDbContext db) : ICinemasEntityService
{
    private static readonly Expression<Func<Cinema, CinemaResponse>> Projection = e =>
        new CinemaResponse(e.CinemaId, e.LocationId, e.Name, e.AddressLine1, e.Postcode, e.Latitude, e.Longitude, e.ExternalPlaceId, e.CreatedAt);

    public async Task<PagedResult<CinemaResponse>> ListCinemasAsync(CinemaFilter filter, CancellationToken cancellationToken)
    {
        var query = db.Cinemas.AsNoTracking();
        if (filter.LocationIds is { Length: > 0 } ids) { var keys = ids.ToList(); query = query.Where(e => keys.Contains(e.LocationId)); }
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(e => e.CinemaId).Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).Select(Projection).ToListAsync(cancellationToken);
        return new(items, filter.Page, filter.PageSize, total);
    }

    public async Task<IReadOnlyList<CinemaResponse>> GetCinemasAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.Cinemas.AsNoTracking().Where(e => keys.Contains(e.CinemaId)).OrderBy(e => e.CinemaId).Select(Projection).ToListAsync(cancellationToken);
    }

    public Task<CinemaResponse?> GetCinemaAsync(Guid id, CancellationToken cancellationToken) =>
        db.Cinemas.AsNoTracking().Where(e => e.CinemaId == id).Select(Projection).SingleOrDefaultAsync(cancellationToken);

    public async Task<CinemaResponse> CreateCinemaAsync(CinemaRequest request, CancellationToken cancellationToken)
    {
        var entity = new Cinema();
        Apply(entity, request);
        db.Cinemas.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetCinemaAsync(entity.CinemaId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }

    public async Task<CinemaResponse?> UpdateCinemaAsync(Guid id, CinemaRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Cinemas.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        Apply(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetCinemaAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteCinemaAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await db.Cinemas.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.Cinemas.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static void Apply(Cinema entity, CinemaRequest request)
    {
        entity.LocationId = request.LocationId;
        entity.Name = request.Name;
        entity.AddressLine1 = request.AddressLine1;
        entity.Postcode = request.Postcode;
        entity.Latitude = request.Latitude;
        entity.Longitude = request.Longitude;
        entity.ExternalPlaceId = request.ExternalPlaceId;
    }
}
