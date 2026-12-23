using System.ComponentModel.DataAnnotations;

namespace Galaxy.LocationApi.Contracts;

public sealed record LocationRequest(
    [Required, StringLength(100, MinimumLength = 1)] string Name,
    [StringLength(100)] string? Region,
    [Required, StringLength(2, MinimumLength = 2)] string CountryCode = "GB",
    [Required, StringLength(50, MinimumLength = 1)] string TimeZoneId = "GMT Standard Time");
