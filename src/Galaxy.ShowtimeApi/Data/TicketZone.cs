namespace Galaxy.ShowtimeApi.Data;

public sealed class TicketZone
{
    public string TicketZoneId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<ShowtimeTicketZonePricing> ShowtimePricing { get; set; } = [];
}
