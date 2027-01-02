using System.ComponentModel.DataAnnotations;

namespace Galaxy.ShowtimeApi.Contracts;

/// <summary>Creates or replaces a showtime. Ticket-zone pricing is read-only through the showtime.</summary>
public sealed record ShowtimeRequest(
    Guid ScreenId,
    Guid FilmId,
    DateTime StartTimeUtc,
    DateTime EndTimeUtc,
    [Required, StringLength(20, MinimumLength = 1)] string Format = "2D",
    [Required, StringLength(10, MinimumLength = 1)] string AudioLanguage = "EN",
    bool HasSubtitles = false,
    bool HasAudioDescription = false,
    [Required, StringLength(20, MinimumLength = 1)] string Status = "SCHEDULED") : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ScreenId == Guid.Empty)
            yield return new ValidationResult("ScreenId must not be empty.", [nameof(ScreenId)]);
        if (FilmId == Guid.Empty)
            yield return new ValidationResult("FilmId must not be empty.", [nameof(FilmId)]);
    }
}
