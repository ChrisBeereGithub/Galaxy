using System.ComponentModel.DataAnnotations;

namespace Galaxy.BookingApi.Contracts;

/// <summary>Partial update: omitted or null properties are left unchanged.</summary>
public sealed record BookingPatch(
    [StringLength(12, MinimumLength = 8)] string? BookingReference = null,
    Guid? CustomerId = null,
    Guid? ShowtimeId = null,
    [StringLength(20, MinimumLength = 1)] string? Status = null,
    [Range(0.0, 999999.99)] decimal? TotalAmount = null,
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
