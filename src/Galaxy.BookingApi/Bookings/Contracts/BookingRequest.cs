using System.ComponentModel.DataAnnotations;

namespace Galaxy.BookingApi.Bookings.Contracts;

/// <summary>Creates or replaces a booking header. Seat bookings are read-only through the booking.</summary>
public sealed record BookingRequest(
    [Required, StringLength(8, MinimumLength = 8)] string BookingReference,
    int CustomerId,
    int ShowtimeId,
    [Required, StringLength(20, MinimumLength = 1)] string Status,
    [Range(0.0, 999999.99)] decimal TotalAmount = 0,
    DateTime? ExpiresAt = null);
