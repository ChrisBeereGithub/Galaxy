using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Contracts;

/// <summary>List filter for <c>GET /cinemas</c>: <c>?locationIds=1&amp;locationIds=2</c>.</summary>
public sealed record CinemaFilter(
    [MaxLength(ReadLimits.MaxBatchSize)] int[]? LocationIds = null);
