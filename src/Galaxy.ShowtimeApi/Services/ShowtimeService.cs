using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;
using Galaxy.ShowtimeApi.Contracts;

namespace Galaxy.ShowtimeApi.Services;

/// <summary>
/// Coordinates film, showtime, and ticket zone operations for the Showtime API.
/// </summary>
public sealed class ShowtimeService(
    IReadRepository<int, FilmDto, FilmFilter> filmReader,
    IWriteRepository<int, FilmDto, FilmRequest, FilmRequest, FilmPatch> filmWriter,
    IReadRepository<int, ShowtimeDto, ShowtimeFilter> showtimeReader,
    IWriteRepository<int, ShowtimeDto, ShowtimeRequest, ShowtimeRequest, ShowtimePatch> showtimeWriter,
    IReadRepository<string, TicketZoneDto, TicketZoneFilter> ticketZoneReader,
    IWriteRepository<string, TicketZoneDto, TicketZoneCreateRequest, TicketZoneRequest, TicketZonePatch> ticketZoneWriter) : IShowtimeService
{
    /// <summary>Gets a page of films.</summary>
    public Task<PagedResult<FilmDto>> ListFilmsAsync(FilmFilter filter, int page, int pageSize, CancellationToken cancellationToken) => PageAsync(filmReader, filter, page, pageSize, cancellationToken);
    /// <summary>Gets films matching the supplied identifiers.</summary>
    public Task<IReadOnlyList<FilmDto>> GetFilmsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) => filmReader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);
    /// <summary>Gets a film by identifier.</summary>
    public Task<FilmDto?> GetFilmAsync(int id, CancellationToken cancellationToken) => GetAsync(filmReader, id, cancellationToken);
    /// <summary>Creates a film.</summary>
    public Task<FilmDto> CreateFilmAsync(FilmRequest request, CancellationToken cancellationToken) => filmWriter.CreateAsync(request, cancellationToken);
    /// <summary>Replaces a film.</summary>
    public Task<FilmDto?> UpdateFilmAsync(int id, FilmRequest request, CancellationToken cancellationToken) => filmWriter.UpdateAsync(id, request, cancellationToken);
    /// <summary>Patches a film.</summary>
    public Task<FilmDto?> PatchFilmAsync(int id, FilmPatch patch, CancellationToken cancellationToken) => filmWriter.PatchAsync(id, patch, cancellationToken);
    /// <summary>Deletes a film.</summary>
    public Task<bool> DeleteFilmAsync(int id, CancellationToken cancellationToken) => filmWriter.DeleteAsync(id, cancellationToken);

    /// <summary>Gets a page of showtimes.</summary>
    public Task<PagedResult<ShowtimeDto>> ListShowtimesAsync(ShowtimeFilter filter, int page, int pageSize, CancellationToken cancellationToken) => PageAsync(showtimeReader, filter, page, pageSize, cancellationToken);
    /// <summary>Gets showtimes matching the supplied identifiers.</summary>
    public Task<IReadOnlyList<ShowtimeDto>> GetShowtimesAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) => showtimeReader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);
    /// <summary>Gets a showtime by identifier.</summary>
    public Task<ShowtimeDto?> GetShowtimeAsync(int id, CancellationToken cancellationToken) => GetAsync(showtimeReader, id, cancellationToken);
    /// <summary>Creates a showtime.</summary>
    public Task<ShowtimeDto> CreateShowtimeAsync(ShowtimeRequest request, CancellationToken cancellationToken) => showtimeWriter.CreateAsync(request, cancellationToken);
    /// <summary>Replaces a showtime.</summary>
    public Task<ShowtimeDto?> UpdateShowtimeAsync(int id, ShowtimeRequest request, CancellationToken cancellationToken) => showtimeWriter.UpdateAsync(id, request, cancellationToken);
    /// <summary>Patches a showtime.</summary>
    public Task<ShowtimeDto?> PatchShowtimeAsync(int id, ShowtimePatch patch, CancellationToken cancellationToken) => showtimeWriter.PatchAsync(id, patch, cancellationToken);
    /// <summary>Deletes a showtime.</summary>
    public Task<bool> DeleteShowtimeAsync(int id, CancellationToken cancellationToken) => showtimeWriter.DeleteAsync(id, cancellationToken);

    /// <summary>Gets a page of ticket zones.</summary>
    public Task<PagedResult<TicketZoneDto>> ListTicketZonesAsync(TicketZoneFilter filter, int page, int pageSize, CancellationToken cancellationToken) => PageAsync(ticketZoneReader, filter, page, pageSize, cancellationToken);
    /// <summary>Gets ticket zones matching the supplied identifiers.</summary>
    public Task<IReadOnlyList<TicketZoneDto>> GetTicketZonesAsync(IReadOnlyCollection<string> ids, CancellationToken cancellationToken) => ticketZoneReader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);
    /// <summary>Gets a ticket zone by identifier.</summary>
    public Task<TicketZoneDto?> GetTicketZoneAsync(string id, CancellationToken cancellationToken) => GetAsync(ticketZoneReader, id, cancellationToken);
    /// <summary>Creates a ticket zone.</summary>
    public Task<TicketZoneDto> CreateTicketZoneAsync(TicketZoneCreateRequest request, CancellationToken cancellationToken) => ticketZoneWriter.CreateAsync(request, cancellationToken);
    /// <summary>Replaces a ticket zone.</summary>
    public Task<TicketZoneDto?> UpdateTicketZoneAsync(string id, TicketZoneRequest request, CancellationToken cancellationToken) => ticketZoneWriter.UpdateAsync(id, request, cancellationToken);
    /// <summary>Patches a ticket zone.</summary>
    public Task<TicketZoneDto?> PatchTicketZoneAsync(string id, TicketZonePatch patch, CancellationToken cancellationToken) => ticketZoneWriter.PatchAsync(id, patch, cancellationToken);
    /// <summary>Deletes a ticket zone.</summary>
    public Task<bool> DeleteTicketZoneAsync(string id, CancellationToken cancellationToken) => ticketZoneWriter.DeleteAsync(id, cancellationToken);

    private static async Task<PagedResult<TDto>> PageAsync<TKey, TDto, TFilter>(IReadRepository<TKey, TDto, TFilter> reader, TFilter filter, int page, int pageSize, CancellationToken cancellationToken)
        where TKey : notnull
    {
        var (items, total) = await reader.GetPageAsync(filter, (page - 1) * pageSize, pageSize, cancellationToken);
        return new PagedResult<TDto>(items, page, pageSize, total);
    }

    private static async Task<TDto?> GetAsync<TKey, TDto, TFilter>(IReadRepository<TKey, TDto, TFilter> reader, TKey id, CancellationToken cancellationToken)
        where TKey : notnull
    {
        var items = await reader.GetByIdsAsync([id], cancellationToken);
        return items.Count == 0 ? default : items[0];
    }
}
