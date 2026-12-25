namespace Galaxy.ShowtimeApi.Contracts;

public sealed record ZonePriceDto(Guid TicketZoneId, string TicketCategory, decimal Price);
