namespace Galaxy.ShowtimeApi.Data;

public sealed class ShowtimeTicketZonePricing
{
    public Guid ShowtimeTicketZonePricingId { get; set; } = Guid.NewGuid();
    public Guid ShowtimeId { get; set; }
    public Guid TicketZoneId { get; set; }
    public string TicketCategory { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public Showtime Showtime { get; set; } = null!;
    public TicketZone TicketZone { get; set; } = null!;
}
