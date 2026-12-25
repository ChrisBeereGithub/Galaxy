using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;

namespace Galaxy.ShowtimeApi.Services;

public interface IFilmEntityService
{
    Task<PagedResult<FilmDto>> ListFilmsAsync(FilmFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<FilmDto>> GetFilmsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);
    Task<FilmDto?> GetFilmAsync(int id, CancellationToken cancellationToken);
    Task<FilmDto> CreateFilmAsync(FilmRequest request, CancellationToken cancellationToken);
    Task<FilmDto?> UpdateFilmAsync(int id, FilmRequest request, CancellationToken cancellationToken);
    Task<FilmDto?> PatchFilmAsync(int id, FilmPatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteFilmAsync(int id, CancellationToken cancellationToken);
}
