using System.ComponentModel.DataAnnotations;

namespace Galaxy.ShowtimeApi.Contracts;

/// <summary>Partial update: omitted or null properties are left unchanged.</summary>
public sealed record ShowtimePatch(
    Guid? ScreenId = null,
    Guid? FilmId = null,
    DateTime? StartTimeUtc = null,
    DateTime? EndTimeUtc = null,
    [StringLength(20, MinimumLength = 1)] string? Format = null,
    [StringLength(10, MinimumLength = 1)] string? AudioLanguage = null,
    bool? HasSubtitles = null,
    bool? HasAudioDescription = null,
    [StringLength(20, MinimumLength = 1)] string? Status = null) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ScreenId == Guid.Empty)
            yield return new ValidationResult("ScreenId must not be empty.", [nameof(ScreenId)]);
        if (FilmId == Guid.Empty)
            yield return new ValidationResult("FilmId must not be empty.", [nameof(FilmId)]);
    }
}
