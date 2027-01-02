using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;

namespace Galaxy.ShowtimeApi.Services;

public interface ITicketZoneEntityService
{
    Task<PagedResult<TicketZoneResponse>> ListTicketZonesAsync(TicketZoneFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<TicketZoneResponse>> GetTicketZonesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<TicketZoneResponse?> GetTicketZoneAsync(Guid id, CancellationToken cancellationToken);
    Task<TicketZoneResponse> CreateTicketZoneAsync(TicketZoneCreateRequest request, CancellationToken cancellationToken);
    Task<TicketZoneResponse?> UpdateTicketZoneAsync(Guid id, TicketZoneRequest request, CancellationToken cancellationToken);

    Task<bool> DeleteTicketZoneAsync(Guid id, CancellationToken cancellationToken);
}
