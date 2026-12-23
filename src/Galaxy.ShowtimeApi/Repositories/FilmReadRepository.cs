using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ShowtimeApi.Contracts;
using Galaxy.ShowtimeApi.Data;

namespace Galaxy.ShowtimeApi.Repositories;

public sealed class FilmReadRepository(ShowtimeDbContext db)
    : ReadRepository<Film, int, FilmDto, FilmFilter>(db, nameof(Film.FilmId),
        e => new FilmDto(e.FilmId, e.Title, e.Synopsis, e.RuntimeMinutes, e.AgeRating,
            e.ReleaseDate, e.PosterUrl, e.IsActive, e.CreatedAt))
{
    protected override IQueryable<Film> ApplyFilter(IQueryable<Film> query, FilmFilter filter)
    {
        if (filter.IsActive is { } isActive)
        {
            query = query.Where(e => e.IsActive == isActive);
        }

        return query;
    }
}
