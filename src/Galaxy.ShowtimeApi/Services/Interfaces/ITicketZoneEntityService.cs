using Galaxy.ServiceDefaults.Reads;
using Galaxy.ShowtimeApi.Contracts;

namespace Galaxy.ShowtimeApi.Services;

public interface ITicketZoneEntityService
{
    Task<PagedResult<TicketZoneDto>> ListTicketZonesAsync(TicketZoneFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<TicketZoneDto>> GetTicketZonesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<TicketZoneDto?> GetTicketZoneAsync(Guid id, CancellationToken cancellationToken);
    Task<TicketZoneDto> CreateTicketZoneAsync(TicketZoneCreateRequest request, CancellationToken cancellationToken);
    Task<TicketZoneDto?> UpdateTicketZoneAsync(Guid id, TicketZoneRequest request, CancellationToken cancellationToken);
    Task<TicketZoneDto?> PatchTicketZoneAsync(Guid id, TicketZonePatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteTicketZoneAsync(Guid id, CancellationToken cancellationToken);
}
