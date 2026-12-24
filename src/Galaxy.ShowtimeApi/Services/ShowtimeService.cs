using System.Linq.Expressions;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;
using Galaxy.ShowtimeApi.Data;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.ShowtimeApi.Services;

/// <summary>Coordinates film, showtime, and ticket zone operations.</summary>
public sealed class ShowtimeService(ShowtimeDbContext db) : IShowtimeService
{
    private static readonly Expression<Func<Film, FilmDto>> FilmProjection = e =>
        new FilmDto(e.FilmId, e.Title, e.Synopsis, e.RuntimeMinutes, e.AgeRating, e.ReleaseDate, e.PosterUrl, e.IsActive, e.CreatedAt);
    private static readonly Expression<Func<Showtime, ShowtimeDto>> ShowtimeProjection = e =>
        new ShowtimeDto(e.ShowtimeId, e.ScreenId, e.FilmId, e.StartTimeUtc, e.EndTimeUtc, e.Format, e.AudioLanguage,
            e.HasSubtitles, e.HasAudioDescription, e.Status, e.CreatedAt,
            e.ZonePricing.OrderBy(p => p.TicketZoneId).ThenBy(p => p.TicketCategory)
                .Select(p => new ZonePriceDto(p.TicketZoneId, p.TicketCategory, p.Price)).ToList());
    private static readonly Expression<Func<TicketZone, TicketZoneDto>> ZoneProjection = e =>
        new TicketZoneDto(e.TicketZoneId, e.Name, e.DisplayOrder, e.IsActive, e.CreatedAt);

    public async Task<PagedResult<FilmDto>> ListFilmsAsync(FilmFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.Films.AsNoTracking();
        if (filter.IsActive is { } active) query = query.Where(e => e.IsActive == active);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(e => e.FilmId).Skip((page - 1) * pageSize).Take(pageSize).Select(FilmProjection).ToListAsync(cancellationToken);
        return new(items, page, pageSize, total);
    }
    public async Task<IReadOnlyList<FilmDto>> GetFilmsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.Films.AsNoTracking().Where(e => keys.Contains(e.FilmId)).OrderBy(e => e.FilmId).Select(FilmProjection).ToListAsync(cancellationToken);
    }
    public Task<FilmDto?> GetFilmAsync(int id, CancellationToken cancellationToken) =>
        db.Films.AsNoTracking().Where(e => e.FilmId == id).Select(FilmProjection).SingleOrDefaultAsync(cancellationToken);
    public async Task<FilmDto> CreateFilmAsync(FilmRequest request, CancellationToken cancellationToken)
    {
        var entity = new Film();
        ApplyFilm(entity, request);
        db.Films.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetFilmAsync(entity.FilmId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }
    public async Task<FilmDto?> UpdateFilmAsync(int id, FilmRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Films.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        ApplyFilm(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetFilmAsync(id, cancellationToken);
    }
    public async Task<FilmDto?> PatchFilmAsync(int id, FilmPatch patch, CancellationToken cancellationToken)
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
    public async Task<bool> DeleteFilmAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await db.Films.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.Films.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<PagedResult<ShowtimeDto>> ListShowtimesAsync(ShowtimeFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.Showtimes.AsNoTracking();
        if (filter.FilmIds is { Length: > 0 } films) { var keys = films.ToList(); query = query.Where(e => keys.Contains(e.FilmId)); }
        if (filter.ScreenIds is { Length: > 0 } screens) { var keys = screens.ToList(); query = query.Where(e => keys.Contains(e.ScreenId)); }
        if (filter.Status is { } status) query = query.Where(e => e.Status == status);
        if (filter.StartTimeFromUtc is { } from) query = query.Where(e => e.StartTimeUtc >= from);
        if (filter.StartTimeToUtc is { } to) query = query.Where(e => e.StartTimeUtc < to);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(e => e.ShowtimeId).Skip((page - 1) * pageSize).Take(pageSize).Select(ShowtimeProjection).ToListAsync(cancellationToken);
        return new(items, page, pageSize, total);
    }
    public async Task<IReadOnlyList<ShowtimeDto>> GetShowtimesAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.Showtimes.AsNoTracking().Where(e => keys.Contains(e.ShowtimeId)).OrderBy(e => e.ShowtimeId).Select(ShowtimeProjection).ToListAsync(cancellationToken);
    }
    public Task<ShowtimeDto?> GetShowtimeAsync(int id, CancellationToken cancellationToken) =>
        db.Showtimes.AsNoTracking().Where(e => e.ShowtimeId == id).Select(ShowtimeProjection).SingleOrDefaultAsync(cancellationToken);
    public async Task<ShowtimeDto> CreateShowtimeAsync(ShowtimeRequest request, CancellationToken cancellationToken)
    {
        var entity = new Showtime();
        ApplyShowtime(entity, request);
        db.Showtimes.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetShowtimeAsync(entity.ShowtimeId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }
    public async Task<ShowtimeDto?> UpdateShowtimeAsync(int id, ShowtimeRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Showtimes.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        ApplyShowtime(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetShowtimeAsync(id, cancellationToken);
    }
    public async Task<ShowtimeDto?> PatchShowtimeAsync(int id, ShowtimePatch patch, CancellationToken cancellationToken)
    {
        var entity = await db.Showtimes.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        entity.ScreenId = patch.ScreenId ?? entity.ScreenId;
        entity.FilmId = patch.FilmId ?? entity.FilmId;
        entity.StartTimeUtc = patch.StartTimeUtc ?? entity.StartTimeUtc;
        entity.EndTimeUtc = patch.EndTimeUtc ?? entity.EndTimeUtc;
        entity.Format = patch.Format ?? entity.Format;
        entity.AudioLanguage = patch.AudioLanguage ?? entity.AudioLanguage;
        entity.HasSubtitles = patch.HasSubtitles ?? entity.HasSubtitles;
        entity.HasAudioDescription = patch.HasAudioDescription ?? entity.HasAudioDescription;
        entity.Status = patch.Status ?? entity.Status;
        await db.SaveChangesAsync(cancellationToken);
        return await GetShowtimeAsync(id, cancellationToken);
    }
    public async Task<bool> DeleteShowtimeAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await db.Showtimes.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.Showtimes.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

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
    private static void ApplyShowtime(Showtime entity, ShowtimeRequest request)
    {
        entity.ScreenId = request.ScreenId;
        entity.FilmId = request.FilmId;
        entity.StartTimeUtc = request.StartTimeUtc;
        entity.EndTimeUtc = request.EndTimeUtc;
        entity.Format = request.Format;
        entity.AudioLanguage = request.AudioLanguage;
        entity.HasSubtitles = request.HasSubtitles;
        entity.HasAudioDescription = request.HasAudioDescription;
        entity.Status = request.Status;
    }
}
