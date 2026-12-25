using System.Linq.Expressions;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;
using Galaxy.ShowtimeApi.Data;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.ShowtimeApi.Services;

public sealed class ShowtimeEntityService(ShowtimeDbContext db) : IShowtimeEntityService
{
    private static readonly Expression<Func<Showtime, ShowtimeDto>> ShowtimeProjection = e =>
        new ShowtimeDto(e.ShowtimeId, e.ScreenId, e.FilmId, e.StartTimeUtc, e.EndTimeUtc, e.Format, e.AudioLanguage,
            e.HasSubtitles, e.HasAudioDescription, e.Status, e.CreatedAt,
            e.ZonePricing.OrderBy(p => p.TicketZoneId).ThenBy(p => p.TicketCategory)
                .Select(p => new ZonePriceDto(p.TicketZoneId, p.TicketCategory, p.Price)).ToList());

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

    public async Task<IReadOnlyList<ShowtimeDto>> GetShowtimesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.Showtimes.AsNoTracking().Where(e => keys.Contains(e.ShowtimeId)).OrderBy(e => e.ShowtimeId).Select(ShowtimeProjection).ToListAsync(cancellationToken);
    }

    public Task<ShowtimeDto?> GetShowtimeAsync(Guid id, CancellationToken cancellationToken) =>
        db.Showtimes.AsNoTracking().Where(e => e.ShowtimeId == id).Select(ShowtimeProjection).SingleOrDefaultAsync(cancellationToken);

    public async Task<ShowtimeDto> CreateShowtimeAsync(ShowtimeRequest request, CancellationToken cancellationToken)
    {
        var entity = new Showtime();
        ApplyShowtime(entity, request);
        db.Showtimes.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetShowtimeAsync(entity.ShowtimeId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }

    public async Task<ShowtimeDto?> UpdateShowtimeAsync(Guid id, ShowtimeRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Showtimes.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        ApplyShowtime(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetShowtimeAsync(id, cancellationToken);
    }

    public async Task<ShowtimeDto?> PatchShowtimeAsync(Guid id, ShowtimePatch patch, CancellationToken cancellationToken)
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

    public async Task<bool> DeleteShowtimeAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await db.Showtimes.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.Showtimes.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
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
