using System.ComponentModel.DataAnnotations;

namespace Galaxy.LocationApi.Contracts;

public sealed record CinemaRequest(
    Guid LocationId,
    [Required, StringLength(100, MinimumLength = 1)] string Name,
    [StringLength(150)] string? AddressLine1,
    [StringLength(15)] string? Postcode,
    [Range(-90.0, 90.0)] decimal Latitude,
    [Range(-180.0, 180.0)] decimal Longitude,
    [StringLength(100)] string? ExternalPlaceId) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (LocationId == Guid.Empty)
            yield return new ValidationResult("LocationId must not be empty.", [nameof(LocationId)]);
    }
}
