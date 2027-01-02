using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.ShowtimeApi.Contracts;

/// <summary>
/// List filter for <c>GET /v1/showtimes</c>. GUID identifiers may repeat. The start-time range includes
/// <paramref name="StartTimeFromUtc"/> and excludes <paramref name="StartTimeToUtc"/>.
/// </summary>
public sealed record ShowtimeFilter(
    [MaxLength(ReadLimits.MaxBatchSize)] Guid[]? FilmIds = null,
    [MaxLength(ReadLimits.MaxBatchSize)] Guid[]? ScreenIds = null,
    [StringLength(20, MinimumLength = 1)] string? Status = null,
    DateTime? StartTimeFromUtc = null,
    DateTime? StartTimeToUtc = null);
