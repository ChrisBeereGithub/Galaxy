using System.ComponentModel.DataAnnotations;

namespace Galaxy.LocationApi.Contracts;

/// <summary>Partial update: omitted or null properties are left unchanged.</summary>
public sealed record LocationPatch(
    [StringLength(100, MinimumLength = 1)] string? Name = null,
    [StringLength(100)] string? Region = null,
    [StringLength(2, MinimumLength = 2)] string? CountryCode = null,
    [StringLength(50, MinimumLength = 1)] string? TimeZoneId = null);
