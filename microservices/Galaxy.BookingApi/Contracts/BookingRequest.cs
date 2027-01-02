using System.ComponentModel.DataAnnotations;

namespace Galaxy.BookingApi.Contracts;

/// <summary>Creates or replaces a booking header. Seat bookings are read-only through the booking.</summary>
public sealed record BookingRequest(
    [Required, StringLength(12, MinimumLength = 8)] string BookingReference,
    Guid CustomerId,
    Guid ShowtimeId,
    [Required, StringLength(20, MinimumLength = 1)] string Status,
    [Range(0.0, 999999.99)] decimal TotalAmount = 0,
    DateTime? ExpiresAt = null) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CustomerId == Guid.Empty)
            yield return new ValidationResult("CustomerId must not be empty.", [nameof(CustomerId)]);
        if (ShowtimeId == Guid.Empty)
            yield return new ValidationResult("ShowtimeId must not be empty.", [nameof(ShowtimeId)]);
    }
}
