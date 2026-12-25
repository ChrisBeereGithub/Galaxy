namespace Galaxy.ShowtimeApi.Contracts;

public sealed record FilmDto(
    Guid FilmId, string Title, string? Synopsis, int RuntimeMinutes, string AgeRating,
    DateOnly? ReleaseDate, string? PosterUrl, bool IsActive, DateTime CreatedAt);
