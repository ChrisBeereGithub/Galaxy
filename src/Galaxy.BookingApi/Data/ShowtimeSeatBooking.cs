namespace Galaxy.BookingApi.Data;

public sealed class ShowtimeSeatBooking
{
    public Guid ShowtimeSeatBookingId { get; set; } = Guid.NewGuid();
    public Guid ShowtimeId { get; set; }
    public string SeatId { get; set; } = string.Empty;
    public Guid BookingId { get; set; }
    public string TicketCategory { get; set; } = string.Empty;
    public decimal PricePaid { get; set; }
    public string Status { get; set; } = string.Empty;
    public Booking Booking { get; set; } = null!;
}
