using System.ComponentModel.DataAnnotations;

namespace Galaxy.ShowtimeApi.Contracts;

/// <summary>Creates a ticket zone with a generated identifier.</summary>
public sealed record TicketZoneCreateRequest(
    [Required, StringLength(50, MinimumLength = 1)] string Name,
    int DisplayOrder = 0,
    bool IsActive = true);
