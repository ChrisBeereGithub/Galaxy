using System.ComponentModel.DataAnnotations;

namespace Galaxy.ShowtimeApi.Contracts;

/// <summary>Partial update: omitted or null properties are left unchanged.</summary>
public sealed record TicketZonePatch(
    [StringLength(50, MinimumLength = 1)] string? Name = null,
    int? DisplayOrder = null,
    bool? IsActive = null);
