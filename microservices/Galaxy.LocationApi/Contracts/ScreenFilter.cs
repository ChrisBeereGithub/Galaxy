using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Contracts;

/// <summary>List filter for <c>GET /v1/screens</c>; cinema GUIDs may repeat.</summary>
public sealed record ScreenFilter(
    [MaxLength(ReadLimits.MaxBatchSize)] Guid[]? CinemaIds = null);
