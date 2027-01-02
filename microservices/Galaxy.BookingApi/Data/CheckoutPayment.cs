namespace Galaxy.BookingApi.Data;

public sealed class CheckoutPayment
{
    public Guid BookingId { get; set; }
    public Guid MessageId { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public bool CaptureShouldFail { get; set; }
    public DateTime? LastDispatchedAt { get; set; }
    public DateTime? QueuePublishedAt { get; set; }
    public DateTime? QueueCompletedAt { get; set; }
}
