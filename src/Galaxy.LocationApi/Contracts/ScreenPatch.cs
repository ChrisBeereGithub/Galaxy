using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Writes;

namespace Galaxy.LocationApi.Contracts;

/// <summary>Partial update: omitted or null properties are left unchanged.</summary>
public sealed record ScreenPatch(
    int? CinemaId = null,
    [StringLength(50, MinimumLength = 1)] string? Name = null,
    [ValidJson] string? SeatMatrixJson = null,
    [Range(0, int.MaxValue)] int? TotalCapacity = null,
    [Range(1, int.MaxValue)] int? LayoutVersion = null);
