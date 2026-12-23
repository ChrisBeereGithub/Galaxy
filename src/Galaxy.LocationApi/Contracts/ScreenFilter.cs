using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Contracts;

/// <summary>List filter for <c>GET /screens</c>: <c>?cinemaIds=1&amp;cinemaIds=2</c>.</summary>
public sealed record ScreenFilter(
    [MaxLength(ReadLimits.MaxBatchSize)] int[]? CinemaIds = null);
