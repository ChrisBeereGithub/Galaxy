using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;

namespace Galaxy.ShowtimeApi.Services;

public interface IFilmEntityService
{
    Task<PagedResult<FilmResponse>> ListFilmsAsync(FilmFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<FilmResponse>> GetFilmsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<FilmResponse?> GetFilmAsync(Guid id, CancellationToken cancellationToken);
    Task<FilmResponse> CreateFilmAsync(FilmRequest request, CancellationToken cancellationToken);
    Task<FilmResponse?> UpdateFilmAsync(Guid id, FilmRequest request, CancellationToken cancellationToken);

    Task<bool> DeleteFilmAsync(Guid id, CancellationToken cancellationToken);
}
