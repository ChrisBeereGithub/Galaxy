using System.ComponentModel.DataAnnotations;

namespace Galaxy.ShowtimeApi.Contracts;

/// <summary>Creates a ticket zone. The id is client-supplied and immutable, so it is not part of <see cref="TicketZoneRequest"/>.</summary>
public sealed record TicketZoneCreateRequest(
    [Required, StringLength(20, MinimumLength = 1)] string TicketZoneId,
    [Required, StringLength(50, MinimumLength = 1)] string Name,
    int DisplayOrder = 0,
    bool IsActive = true);
