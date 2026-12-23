using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.ShowtimeApi.Contracts;

/// <summary>
/// List filter for <c>GET /showtimes</c>. Ids may repeat (<c>?filmIds=1&amp;filmIds=2</c>). The start-time range includes
/// <paramref name="StartTimeFromUtc"/> and excludes <paramref name="StartTimeToUtc"/>.
/// </summary>
public sealed record ShowtimeFilter(
    [MaxLength(ReadLimits.MaxBatchSize)] int[]? FilmIds = null,
    [MaxLength(ReadLimits.MaxBatchSize)] int[]? ScreenIds = null,
    [StringLength(20, MinimumLength = 1)] string? Status = null,
    DateTime? StartTimeFromUtc = null,
    DateTime? StartTimeToUtc = null);
