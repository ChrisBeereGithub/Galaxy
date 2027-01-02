using System.ComponentModel.DataAnnotations;

namespace Galaxy.LocationApi.Contracts;

/// <summary>List filter for <c>GET /v1/locations</c>.</summary>
public sealed record LocationFilter(
    [StringLength(2, MinimumLength = 2)] string? CountryCode = null);
