namespace Galaxy.ShowtimeApi.Data;

public sealed class Showtime
{
    public Guid ShowtimeId { get; set; } = Guid.NewGuid();
    public Guid ScreenId { get; set; }
    public Guid FilmId { get; set; }
    public DateTime StartTimeUtc { get; set; }
    public DateTime EndTimeUtc { get; set; }
    public string Format { get; set; } = "2D";
    public string AudioLanguage { get; set; } = "EN";
    public bool HasSubtitles { get; set; }
    public bool HasAudioDescription { get; set; }
    public string Status { get; set; } = "SCHEDULED";
    public DateTime CreatedAt { get; set; }
    public Film Film { get; set; } = null!;
    public ICollection<ShowtimeTicketZonePricing> ZonePricing { get; set; } = [];
}
