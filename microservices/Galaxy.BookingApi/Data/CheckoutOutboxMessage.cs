using Galaxy.BookingApi.Constants;

namespace Galaxy.BookingApi.Data;

public sealed class CheckoutOutboxMessage
{
    public Guid BookingId { get; set; }
    public Guid MessageId { get; set; }
    public string Status { get; set; } = CheckoutOutboxStatus.Pending;
    public DateTime CreatedAt { get; set; }
    public DateTime NextAttemptAt { get; set; }
    public int AttemptCount { get; set; }
    public Guid? LeaseId { get; set; }
    public DateTime? LeaseUntil { get; set; }
    public string? LastError { get; set; }
    public DateTime? PublishedAt { get; set; }
}
