using System.ComponentModel.DataAnnotations;

namespace Galaxy.ShowtimeApi.Contracts;

public sealed record FilmRequest(
    [Required, StringLength(200, MinimumLength = 1)] string Title,
    string? Synopsis,
    [Range(1, int.MaxValue)] int RuntimeMinutes,
    [Required, StringLength(10, MinimumLength = 1)] string AgeRating,
    DateOnly? ReleaseDate,
    [StringLength(500)] string? PosterUrl,
    bool IsActive = true);
