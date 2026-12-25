namespace Galaxy.ShowtimeApi.Data;

public sealed class Film
{
    public Guid FilmId { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Synopsis { get; set; }
    public int RuntimeMinutes { get; set; }
    public string AgeRating { get; set; } = string.Empty;
    public DateOnly? ReleaseDate { get; set; }
    public string? PosterUrl { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<Showtime> Showtimes { get; set; } = [];
}
