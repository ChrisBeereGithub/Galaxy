namespace Galaxy.ShowtimeApi.Contracts;

public sealed record ZonePriceResponse(Guid TicketZoneId, string TicketCategory, decimal Price);
