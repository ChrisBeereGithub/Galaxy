using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;

namespace Galaxy.ShowtimeApi.Services;

public interface IFilmEntityService
{
    Task<PagedResult<FilmDto>> ListFilmsAsync(FilmFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<FilmDto>> GetFilmsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<FilmDto?> GetFilmAsync(Guid id, CancellationToken cancellationToken);
    Task<FilmDto> CreateFilmAsync(FilmRequest request, CancellationToken cancellationToken);
    Task<FilmDto?> UpdateFilmAsync(Guid id, FilmRequest request, CancellationToken cancellationToken);
    Task<FilmDto?> PatchFilmAsync(Guid id, FilmPatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteFilmAsync(Guid id, CancellationToken cancellationToken);
}
