using System.Linq.Expressions;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;
using Galaxy.ShowtimeApi.Data;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.ShowtimeApi.Services;

public sealed class FilmEntityService(ShowtimeDbContext db) : IFilmEntityService
{
    private static readonly Expression<Func<Film, FilmDto>> FilmProjection = e =>
        new FilmDto(e.FilmId, e.Title, e.Synopsis, e.RuntimeMinutes, e.AgeRating, e.ReleaseDate, e.PosterUrl, e.IsActive, e.CreatedAt);

    public async Task<PagedResult<FilmDto>> ListFilmsAsync(FilmFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.Films.AsNoTracking();
        if (filter.IsActive is { } active) query = query.Where(e => e.IsActive == active);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(e => e.FilmId).Skip((page - 1) * pageSize).Take(pageSize).Select(FilmProjection).ToListAsync(cancellationToken);
        return new(items, page, pageSize, total);
    }

    public async Task<IReadOnlyList<FilmDto>> GetFilmsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.Films.AsNoTracking().Where(e => keys.Contains(e.FilmId)).OrderBy(e => e.FilmId).Select(FilmProjection).ToListAsync(cancellationToken);
    }

    public Task<FilmDto?> GetFilmAsync(Guid id, CancellationToken cancellationToken) =>
        db.Films.AsNoTracking().Where(e => e.FilmId == id).Select(FilmProjection).SingleOrDefaultAsync(cancellationToken);

    public async Task<FilmDto> CreateFilmAsync(FilmRequest request, CancellationToken cancellationToken)
    {
        var entity = new Film();
        ApplyFilm(entity, request);
        db.Films.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetFilmAsync(entity.FilmId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }

    public async Task<FilmDto?> UpdateFilmAsync(Guid id, FilmRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Films.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        ApplyFilm(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetFilmAsync(id, cancellationToken);
    }

    public async Task<FilmDto?> PatchFilmAsync(Guid id, FilmPatch patch, CancellationToken cancellationToken)
    {
        var entity = await db.Films.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        entity.Title = patch.Title ?? entity.Title;
        entity.Synopsis = patch.Synopsis ?? entity.Synopsis;
        entity.RuntimeMinutes = patch.RuntimeMinutes ?? entity.RuntimeMinutes;
        entity.AgeRating = patch.AgeRating ?? entity.AgeRating;
        entity.ReleaseDate = patch.ReleaseDate ?? entity.ReleaseDate;
        entity.PosterUrl = patch.PosterUrl ?? entity.PosterUrl;
        entity.IsActive = patch.IsActive ?? entity.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return await GetFilmAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteFilmAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await db.Films.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.Films.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static void ApplyFilm(Film entity, FilmRequest request)
    {
        entity.Title = request.Title;
        entity.Synopsis = request.Synopsis;
        entity.RuntimeMinutes = request.RuntimeMinutes;
        entity.AgeRating = request.AgeRating;
        entity.ReleaseDate = request.ReleaseDate;
        entity.PosterUrl = request.PosterUrl;
        entity.IsActive = request.IsActive;
    }
}
