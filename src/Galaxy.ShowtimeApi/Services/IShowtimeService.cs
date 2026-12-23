using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;

namespace Galaxy.ShowtimeApi.Services;

/// <summary>
/// Coordinates film, showtime, and ticket zone operations for the Showtime API.
/// </summary>
public interface IShowtimeService
{
    /// <summary>Gets a page of films.</summary>
    Task<PagedResult<FilmDto>> ListFilmsAsync(FilmFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets films matching the supplied identifiers.</summary>
    Task<IReadOnlyList<FilmDto>> GetFilmsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    /// <summary>Gets a film by identifier.</summary>
    Task<FilmDto?> GetFilmAsync(int id, CancellationToken cancellationToken);
    /// <summary>Creates a film.</summary>
    Task<FilmDto> CreateFilmAsync(FilmRequest request, CancellationToken cancellationToken);

    /// <summary>Replaces a film.</summary>
    Task<FilmDto?> UpdateFilmAsync(int id, FilmRequest request, CancellationToken cancellationToken);

    /// <summary>Patches a film.</summary>
    Task<FilmDto?> PatchFilmAsync(int id, FilmPatch patch, CancellationToken cancellationToken);

    /// <summary>Deletes a film.</summary>
    Task<bool> DeleteFilmAsync(int id, CancellationToken cancellationToken);

    /// <summary>Gets a page of showtimes.</summary>
    Task<PagedResult<ShowtimeDto>> ListShowtimesAsync(ShowtimeFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets showtimes matching the supplied identifiers.</summary>
    Task<IReadOnlyList<ShowtimeDto>> GetShowtimesAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    /// <summary>Gets a showtime by identifier.</summary>
    Task<ShowtimeDto?> GetShowtimeAsync(int id, CancellationToken cancellationToken);

    /// <summary>Creates a showtime.</summary>
    Task<ShowtimeDto> CreateShowtimeAsync(ShowtimeRequest request, CancellationToken cancellationToken);

    /// <summary>Replaces a showtime.</summary>
    Task<ShowtimeDto?> UpdateShowtimeAsync(int id, ShowtimeRequest request, CancellationToken cancellationToken);

    /// <summary>Patches a showtime.</summary>
    Task<ShowtimeDto?> PatchShowtimeAsync(int id, ShowtimePatch patch, CancellationToken cancellationToken);

    /// <summary>Deletes a showtime.</summary>
    Task<bool> DeleteShowtimeAsync(int id, CancellationToken cancellationToken);

    /// <summary>Gets a page of ticket zones.</summary>
    Task<PagedResult<TicketZoneDto>> ListTicketZonesAsync(TicketZoneFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets ticket zones matching the supplied identifiers.</summary>
    Task<IReadOnlyList<TicketZoneDto>> GetTicketZonesAsync(IReadOnlyCollection<string> ids, CancellationToken cancellationToken);

    /// <summary>Gets a ticket zone by identifier.</summary>
    Task<TicketZoneDto?> GetTicketZoneAsync(string id, CancellationToken cancellationToken);

    /// <summary>Creates a ticket zone.</summary>
    Task<TicketZoneDto> CreateTicketZoneAsync(TicketZoneCreateRequest request, CancellationToken cancellationToken);

    /// <summary>Replaces a ticket zone.</summary>
    Task<TicketZoneDto?> UpdateTicketZoneAsync(string id, TicketZoneRequest request, CancellationToken cancellationToken);

    /// <summary>Patches a ticket zone.</summary>
    Task<TicketZoneDto?> PatchTicketZoneAsync(string id, TicketZonePatch patch, CancellationToken cancellationToken);

    /// <summary>Deletes a ticket zone.</summary>
    Task<bool> DeleteTicketZoneAsync(string id, CancellationToken cancellationToken);
}
