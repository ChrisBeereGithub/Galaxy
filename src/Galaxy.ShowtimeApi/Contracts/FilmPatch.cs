using System.ComponentModel.DataAnnotations;

namespace Galaxy.ShowtimeApi.Contracts;

/// <summary>Partial update: omitted or null properties are left unchanged.</summary>
public sealed record FilmPatch(
    [StringLength(200, MinimumLength = 1)] string? Title = null,
    string? Synopsis = null,
    [Range(1, int.MaxValue)] int? RuntimeMinutes = null,
    [StringLength(10, MinimumLength = 1)] string? AgeRating = null,
    DateOnly? ReleaseDate = null,
    [StringLength(500)] string? PosterUrl = null,
    bool? IsActive = null);
