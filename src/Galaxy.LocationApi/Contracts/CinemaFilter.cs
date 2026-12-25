using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Contracts;

/// <summary>List filter for <c>GET /cinemas</c>; location GUIDs may repeat.</summary>
public sealed record CinemaFilter(
    [MaxLength(ReadLimits.MaxBatchSize)] Guid[]? LocationIds = null);
