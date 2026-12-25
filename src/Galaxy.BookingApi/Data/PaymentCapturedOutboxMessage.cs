namespace Galaxy.BookingApi.Data;

public sealed class PaymentCapturedOutboxMessage
{
    public Guid EventId { get; set; }
    public Guid BookingId { get; set; }
    public string Payload { get; set; } = string.Empty;
    public bool IsEnriched { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime NextAttemptAt { get; set; }
    public int AttemptCount { get; set; }
    public Guid? LeaseId { get; set; }
    public DateTime? LeaseUntil { get; set; }
    public DateTime? PublishedAt { get; set; }
    public string? LastError { get; set; }
}
