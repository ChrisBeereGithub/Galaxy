namespace Galaxy.BookingApi.Data;

public sealed class Booking
{
    public Guid BookingId { get; set; } = Guid.NewGuid();
    public string BookingReference { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public Guid ShowtimeId { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<ShowtimeSeatBooking> SeatBookings { get; set; } = [];
}
