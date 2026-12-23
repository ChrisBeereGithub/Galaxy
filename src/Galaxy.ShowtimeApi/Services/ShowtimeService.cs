using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;
using Galaxy.ShowtimeApi.Contracts;

namespace Galaxy.ShowtimeApi.Services;

/// <inheritdoc />
public sealed class ShowtimeService(
    IReadRepository<int, FilmDto, FilmFilter> filmReader,
    IWriteRepository<int, FilmDto, FilmRequest, FilmRequest, FilmPatch> filmWriter,
    IReadRepository<int, ShowtimeDto, ShowtimeFilter> showtimeReader,
    IWriteRepository<int, ShowtimeDto, ShowtimeRequest, ShowtimeRequest, ShowtimePatch> showtimeWriter,
    IReadRepository<string, TicketZoneDto, TicketZoneFilter> ticketZoneReader,
    IWriteRepository<string, TicketZoneDto, TicketZoneCreateRequest, TicketZoneRequest, TicketZonePatch> ticketZoneWriter) : IShowtimeService
{
    public Task<PagedResult<FilmDto>> ListFilmsAsync(FilmFilter filter, int page, int pageSize, CancellationToken cancellationToken) => PageAsync(filmReader, filter, page, pageSize, cancellationToken);
    public Task<IReadOnlyList<FilmDto>> GetFilmsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) => filmReader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);
    public Task<FilmDto?> GetFilmAsync(int id, CancellationToken cancellationToken) => GetAsync(filmReader, id, cancellationToken);
    public Task<FilmDto> CreateFilmAsync(FilmRequest request, CancellationToken cancellationToken) => filmWriter.CreateAsync(request, cancellationToken);
    public Task<FilmDto?> UpdateFilmAsync(int id, FilmRequest request, CancellationToken cancellationToken) => filmWriter.UpdateAsync(id, request, cancellationToken);
    public Task<FilmDto?> PatchFilmAsync(int id, FilmPatch patch, CancellationToken cancellationToken) => filmWriter.PatchAsync(id, patch, cancellationToken);
    public Task<bool> DeleteFilmAsync(int id, CancellationToken cancellationToken) => filmWriter.DeleteAsync(id, cancellationToken);

    public Task<PagedResult<ShowtimeDto>> ListShowtimesAsync(ShowtimeFilter filter, int page, int pageSize, CancellationToken cancellationToken) => PageAsync(showtimeReader, filter, page, pageSize, cancellationToken);
    public Task<IReadOnlyList<ShowtimeDto>> GetShowtimesAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) => showtimeReader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);
    public Task<ShowtimeDto?> GetShowtimeAsync(int id, CancellationToken cancellationToken) => GetAsync(showtimeReader, id, cancellationToken);
    public Task<ShowtimeDto> CreateShowtimeAsync(ShowtimeRequest request, CancellationToken cancellationToken) => showtimeWriter.CreateAsync(request, cancellationToken);
    public Task<ShowtimeDto?> UpdateShowtimeAsync(int id, ShowtimeRequest request, CancellationToken cancellationToken) => showtimeWriter.UpdateAsync(id, request, cancellationToken);
    public Task<ShowtimeDto?> PatchShowtimeAsync(int id, ShowtimePatch patch, CancellationToken cancellationToken) => showtimeWriter.PatchAsync(id, patch, cancellationToken);
    public Task<bool> DeleteShowtimeAsync(int id, CancellationToken cancellationToken) => showtimeWriter.DeleteAsync(id, cancellationToken);

    public Task<PagedResult<TicketZoneDto>> ListTicketZonesAsync(TicketZoneFilter filter, int page, int pageSize, CancellationToken cancellationToken) => PageAsync(ticketZoneReader, filter, page, pageSize, cancellationToken);
    public Task<IReadOnlyList<TicketZoneDto>> GetTicketZonesAsync(IReadOnlyCollection<string> ids, CancellationToken cancellationToken) => ticketZoneReader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);
    public Task<TicketZoneDto?> GetTicketZoneAsync(string id, CancellationToken cancellationToken) => GetAsync(ticketZoneReader, id, cancellationToken);
    public Task<TicketZoneDto> CreateTicketZoneAsync(TicketZoneCreateRequest request, CancellationToken cancellationToken) => ticketZoneWriter.CreateAsync(request, cancellationToken);
    public Task<TicketZoneDto?> UpdateTicketZoneAsync(string id, TicketZoneRequest request, CancellationToken cancellationToken) => ticketZoneWriter.UpdateAsync(id, request, cancellationToken);
    public Task<TicketZoneDto?> PatchTicketZoneAsync(string id, TicketZonePatch patch, CancellationToken cancellationToken) => ticketZoneWriter.PatchAsync(id, patch, cancellationToken);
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
