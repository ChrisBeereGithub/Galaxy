using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.BookingApi.Bookings.Contracts;

/// <summary>List filter for <c>GET /bookings</c>. Ids may repeat (<c>?customerIds=1&amp;customerIds=2</c>).</summary>
public sealed record BookingFilter(
    [MaxLength(ReadLimits.MaxBatchSize)] int[]? CustomerIds = null,
    [MaxLength(ReadLimits.MaxBatchSize)] int[]? ShowtimeIds = null,
    [StringLength(20, MinimumLength = 1)] string? Status = null,
    [StringLength(8, MinimumLength = 8)] string? BookingReference = null);
