using System.ComponentModel.DataAnnotations;

namespace Galaxy.BookingApi.Bookings.Contracts;

/// <summary>Partial update: omitted or null properties are left unchanged.</summary>
public sealed record BookingPatch(
    [StringLength(8, MinimumLength = 8)] string? BookingReference = null,
    int? CustomerId = null,
    int? ShowtimeId = null,
    [StringLength(20, MinimumLength = 1)] string? Status = null,
    [Range(0.0, 999999.99)] decimal? TotalAmount = null,
    DateTime? ExpiresAt = null);
