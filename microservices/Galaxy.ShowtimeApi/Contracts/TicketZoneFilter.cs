namespace Galaxy.ShowtimeApi.Contracts;

/// <summary>List filter for <c>GET /v1/ticket-zones</c>: <c>?isActive=true</c>.</summary>
public sealed record TicketZoneFilter(bool? IsActive = null);
