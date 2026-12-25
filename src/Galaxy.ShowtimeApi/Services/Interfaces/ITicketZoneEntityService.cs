using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;

namespace Galaxy.ShowtimeApi.Services;

public interface ITicketZoneEntityService
{
    Task<PagedResult<TicketZoneDto>> ListTicketZonesAsync(TicketZoneFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<TicketZoneDto>> GetTicketZonesAsync(IReadOnlyCollection<string> ids, CancellationToken cancellationToken);
    Task<TicketZoneDto?> GetTicketZoneAsync(string id, CancellationToken cancellationToken);
    Task<TicketZoneDto> CreateTicketZoneAsync(TicketZoneCreateRequest request, CancellationToken cancellationToken);
    Task<TicketZoneDto?> UpdateTicketZoneAsync(string id, TicketZoneRequest request, CancellationToken cancellationToken);
    Task<TicketZoneDto?> PatchTicketZoneAsync(string id, TicketZonePatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteTicketZoneAsync(string id, CancellationToken cancellationToken);
}
