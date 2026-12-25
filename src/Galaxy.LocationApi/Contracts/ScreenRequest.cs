using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Writes;

namespace Galaxy.LocationApi.Contracts;

public sealed record ScreenRequest(
    Guid CinemaId,
    [Required, StringLength(50, MinimumLength = 1)] string Name,
    [Required, ValidJson] string SeatMatrixJson,
    [Range(0, int.MaxValue)] int TotalCapacity = 0,
    [Range(1, int.MaxValue)] int LayoutVersion = 1) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CinemaId == Guid.Empty)
            yield return new ValidationResult("CinemaId must not be empty.", [nameof(CinemaId)]);
    }
}
