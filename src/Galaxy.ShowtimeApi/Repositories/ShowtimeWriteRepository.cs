using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;
using Galaxy.ShowtimeApi.Contracts;
using Galaxy.ShowtimeApi.Data;

namespace Galaxy.ShowtimeApi.Repositories;

public sealed class ShowtimeWriteRepository(ShowtimeDbContext db, IReadRepository<int, ShowtimeDto, ShowtimeFilter> reader)
    : WriteRepository<Showtime, int, ShowtimeDto, ShowtimeFilter, ShowtimeRequest, ShowtimeRequest, ShowtimePatch>(db, reader)
{
    protected override Showtime ToEntity(ShowtimeRequest request)
    {
        var entity = new Showtime();
        ApplyUpdate(entity, request);
        return entity;
    }

    protected override void ApplyUpdate(Showtime entity, ShowtimeRequest request)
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

    protected override void ApplyPatch(Showtime entity, ShowtimePatch patch)
    {
        entity.ScreenId = patch.ScreenId ?? entity.ScreenId;
        entity.FilmId = patch.FilmId ?? entity.FilmId;
        entity.StartTimeUtc = patch.StartTimeUtc ?? entity.StartTimeUtc;
        entity.EndTimeUtc = patch.EndTimeUtc ?? entity.EndTimeUtc;
        entity.Format = patch.Format ?? entity.Format;
        entity.AudioLanguage = patch.AudioLanguage ?? entity.AudioLanguage;
        entity.HasSubtitles = patch.HasSubtitles ?? entity.HasSubtitles;
        entity.HasAudioDescription = patch.HasAudioDescription ?? entity.HasAudioDescription;
        entity.Status = patch.Status ?? entity.Status;
    }
}
