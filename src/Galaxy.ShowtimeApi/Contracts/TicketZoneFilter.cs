namespace Galaxy.ShowtimeApi.Contracts;

/// <summary>List filter for <c>GET /ticket-zones</c>: <c>?isActive=true</c>.</summary>
public sealed record TicketZoneFilter(bool? IsActive = null);
