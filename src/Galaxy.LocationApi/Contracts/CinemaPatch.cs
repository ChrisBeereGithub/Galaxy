using System.ComponentModel.DataAnnotations;

namespace Galaxy.LocationApi.Contracts;

/// <summary>Partial update: omitted or null properties are left unchanged.</summary>
public sealed record CinemaPatch(
    Guid? LocationId = null,
    [StringLength(100, MinimumLength = 1)] string? Name = null,
    [StringLength(150)] string? AddressLine1 = null,
    [StringLength(15)] string? Postcode = null,
    [Range(-90.0, 90.0)] decimal? Latitude = null,
    [Range(-180.0, 180.0)] decimal? Longitude = null,
    [StringLength(100)] string? ExternalPlaceId = null) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (LocationId == Guid.Empty)
            yield return new ValidationResult("LocationId must not be empty.", [nameof(LocationId)]);
    }
}
