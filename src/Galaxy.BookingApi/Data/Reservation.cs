namespace Galaxy.BookingApi.Data;

public sealed class Reservation
{
    public Guid BookingId { get; set; }
    public Guid ShowtimeId { get; set; }
    public int SeatCount { get; set; }
    public decimal Amount { get; set; }
}
