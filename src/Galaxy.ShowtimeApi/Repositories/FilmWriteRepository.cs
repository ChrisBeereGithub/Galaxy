using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;
using Galaxy.ShowtimeApi.Contracts;
using Galaxy.ShowtimeApi.Data;

namespace Galaxy.ShowtimeApi.Repositories;

public sealed class FilmWriteRepository(ShowtimeDbContext db, IReadRepository<int, FilmDto, FilmFilter> reader)
    : WriteRepository<Film, int, FilmDto, FilmFilter, FilmRequest, FilmRequest, FilmPatch>(db, reader)
{
    protected override Film ToEntity(FilmRequest request)
    {
        var entity = new Film();
        ApplyUpdate(entity, request);
        return entity;
    }

    protected override void ApplyUpdate(Film entity, FilmRequest request)
    {
        entity.Title = request.Title;
        entity.Synopsis = request.Synopsis;
        entity.RuntimeMinutes = request.RuntimeMinutes;
        entity.AgeRating = request.AgeRating;
        entity.ReleaseDate = request.ReleaseDate;
        entity.PosterUrl = request.PosterUrl;
        entity.IsActive = request.IsActive;
    }

    protected override void ApplyPatch(Film entity, FilmPatch patch)
    {
        entity.Title = patch.Title ?? entity.Title;
        entity.Synopsis = patch.Synopsis ?? entity.Synopsis;
        entity.RuntimeMinutes = patch.RuntimeMinutes ?? entity.RuntimeMinutes;
        entity.AgeRating = patch.AgeRating ?? entity.AgeRating;
        entity.ReleaseDate = patch.ReleaseDate ?? entity.ReleaseDate;
        entity.PosterUrl = patch.PosterUrl ?? entity.PosterUrl;
        entity.IsActive = patch.IsActive ?? entity.IsActive;
    }
}
