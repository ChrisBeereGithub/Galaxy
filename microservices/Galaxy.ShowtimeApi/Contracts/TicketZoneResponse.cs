namespace Galaxy.ShowtimeApi.Contracts;

public sealed record TicketZoneResponse(Guid TicketZoneId, string Name, int DisplayOrder, bool IsActive, DateTime CreatedAt);
