namespace Galaxy.FulfilmentApi.Data;

public sealed class Booking
{
    public Guid BookingId { get; set; }
    public Guid EventId { get; set; }
    public string BookingReference { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; }
    public DateTime? BarcodeStubCompletedAt { get; set; }
    public DateTime? EmailStubCompletedAt { get; set; }
}
