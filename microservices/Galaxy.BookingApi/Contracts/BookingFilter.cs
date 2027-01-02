using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.BookingApi.Contracts;

/// <summary>List filter for <c>GET /v1/bookings</c>. GUID identifiers may be repeated in the query string.</summary>
public sealed record BookingFilter(
    [MaxLength(ReadLimits.MaxBatchSize)] Guid[]? CustomerIds = null,
    [MaxLength(ReadLimits.MaxBatchSize)] Guid[]? ShowtimeIds = null,
    [StringLength(20, MinimumLength = 1)] string? Status = null,
    [StringLength(12, MinimumLength = 8)] string? BookingReference = null);
