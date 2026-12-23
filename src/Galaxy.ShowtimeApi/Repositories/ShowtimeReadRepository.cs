using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ShowtimeApi.Contracts;
using Galaxy.ShowtimeApi.Data;

namespace Galaxy.ShowtimeApi.Repositories;

public sealed class ShowtimeReadRepository(ShowtimeDbContext db)
    : ReadRepository<Showtime, int, ShowtimeDto, ShowtimeFilter>(db, nameof(Showtime.ShowtimeId),
        e => new ShowtimeDto(e.ShowtimeId, e.ScreenId, e.FilmId, e.StartTimeUtc, e.EndTimeUtc, e.Format,
            e.AudioLanguage, e.HasSubtitles, e.HasAudioDescription, e.Status, e.CreatedAt,
            e.ZonePricing
                .OrderBy(p => p.TicketZoneId).ThenBy(p => p.TicketCategory)
                .Select(p => new ZonePriceDto(p.TicketZoneId, p.TicketCategory, p.Price))
                .ToList()))
{
    protected override IQueryable<Showtime> ApplyFilter(IQueryable<Showtime> query, ShowtimeFilter filter)
    {
        if (filter.FilmIds is { Length: > 0 } films)
        {
            var filmIds = films.ToList();
            query = query.Where(e => filmIds.Contains(e.FilmId));
        }

        if (filter.ScreenIds is { Length: > 0 } screens)
        {
            var screenIds = screens.ToList();
            query = query.Where(e => screenIds.Contains(e.ScreenId));
        }

        if (filter.Status is { } status)
        {
            query = query.Where(e => e.Status == status);
        }

        if (filter.StartTimeFromUtc is { } from)
        {
            query = query.Where(e => e.StartTimeUtc >= from);
        }

        if (filter.StartTimeToUtc is { } to)
        {
            query = query.Where(e => e.StartTimeUtc < to);
        }

        return query;
    }
}
