namespace Galaxy.ShowtimeApi.Contracts;

public sealed record TicketZoneDto(Guid TicketZoneId, string Name, int DisplayOrder, bool IsActive, DateTime CreatedAt);
