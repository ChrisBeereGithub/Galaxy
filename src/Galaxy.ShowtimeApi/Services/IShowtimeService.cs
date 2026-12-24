using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;

namespace Galaxy.ShowtimeApi.Services;

public interface IShowtimeService
{
    Task<PagedResult<FilmDto>> ListFilmsAsync(FilmFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<FilmDto>> GetFilmsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    Task<FilmDto?> GetFilmAsync(int id, CancellationToken cancellationToken);
    Task<FilmDto> CreateFilmAsync(FilmRequest request, CancellationToken cancellationToken);

    Task<FilmDto?> UpdateFilmAsync(int id, FilmRequest request, CancellationToken cancellationToken);

    Task<FilmDto?> PatchFilmAsync(int id, FilmPatch patch, CancellationToken cancellationToken);

    Task<bool> DeleteFilmAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<ShowtimeDto>> ListShowtimesAsync(ShowtimeFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShowtimeDto>> GetShowtimesAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    Task<ShowtimeDto?> GetShowtimeAsync(int id, CancellationToken cancellationToken);

    Task<ShowtimeDto> CreateShowtimeAsync(ShowtimeRequest request, CancellationToken cancellationToken);

    Task<ShowtimeDto?> UpdateShowtimeAsync(int id, ShowtimeRequest request, CancellationToken cancellationToken);

    Task<ShowtimeDto?> PatchShowtimeAsync(int id, ShowtimePatch patch, CancellationToken cancellationToken);

    Task<bool> DeleteShowtimeAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<TicketZoneDto>> ListTicketZonesAsync(TicketZoneFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<TicketZoneDto>> GetTicketZonesAsync(IReadOnlyCollection<string> ids, CancellationToken cancellationToken);

    Task<TicketZoneDto?> GetTicketZoneAsync(string id, CancellationToken cancellationToken);

    Task<TicketZoneDto> CreateTicketZoneAsync(TicketZoneCreateRequest request, CancellationToken cancellationToken);

    Task<TicketZoneDto?> UpdateTicketZoneAsync(string id, TicketZoneRequest request, CancellationToken cancellationToken);

    Task<TicketZoneDto?> PatchTicketZoneAsync(string id, TicketZonePatch patch, CancellationToken cancellationToken);

    Task<bool> DeleteTicketZoneAsync(string id, CancellationToken cancellationToken);
}
