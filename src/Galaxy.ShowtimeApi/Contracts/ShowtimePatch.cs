using System.ComponentModel.DataAnnotations;

namespace Galaxy.ShowtimeApi.Contracts;

/// <summary>Partial update: omitted or null properties are left unchanged.</summary>
public sealed record ShowtimePatch(
    int? ScreenId = null,
    int? FilmId = null,
    DateTime? StartTimeUtc = null,
    DateTime? EndTimeUtc = null,
    [StringLength(20, MinimumLength = 1)] string? Format = null,
    [StringLength(10, MinimumLength = 1)] string? AudioLanguage = null,
    bool? HasSubtitles = null,
    bool? HasAudioDescription = null,
    [StringLength(20, MinimumLength = 1)] string? Status = null);
