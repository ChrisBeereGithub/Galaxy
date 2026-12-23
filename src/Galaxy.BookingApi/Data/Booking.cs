namespace Galaxy.BookingApi.Data;

public sealed class Booking
{
    public int BookingId { get; set; }
    public string BookingReference { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public int ShowtimeId { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<ShowtimeSeatBooking> SeatBookings { get; set; } = [];
}
