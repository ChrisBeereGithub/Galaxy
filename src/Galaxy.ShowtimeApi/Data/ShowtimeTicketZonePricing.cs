namespace Galaxy.ShowtimeApi.Data;

public sealed class ShowtimeTicketZonePricing
{
    public int ShowtimeId { get; set; }
    public string TicketZoneId { get; set; } = string.Empty;
    public string TicketCategory { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public Showtime Showtime { get; set; } = null!;
    public TicketZone TicketZone { get; set; } = null!;
}
