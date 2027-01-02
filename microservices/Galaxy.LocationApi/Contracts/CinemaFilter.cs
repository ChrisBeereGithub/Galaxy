using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Contracts;

/// <summary>Search filter for <c>POST /v1/cinemas/search</c>; location GUIDs may repeat.</summary>
public sealed record CinemaFilter(
    [MaxLength(ReadLimits.MaxBatchSize)] Guid[]? LocationIds = null,
    [Range(1, ReadLimits.MaxPage)] int Page = 1,
    [Range(1, ReadLimits.MaxPageSize)] int PageSize = ReadLimits.DefaultPageSize);
