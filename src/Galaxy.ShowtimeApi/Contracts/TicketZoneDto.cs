namespace Galaxy.ShowtimeApi.Contracts;

public sealed record TicketZoneDto(string TicketZoneId, string Name, int DisplayOrder, bool IsActive, DateTime CreatedAt);
