using System.ComponentModel.DataAnnotations;

namespace Galaxy.ShowtimeApi.Contracts;

/// <summary>Replaces a ticket zone's mutable fields.</summary>
public sealed record TicketZoneRequest(
    [Required, StringLength(50, MinimumLength = 1)] string Name,
    int DisplayOrder = 0,
    bool IsActive = true);
