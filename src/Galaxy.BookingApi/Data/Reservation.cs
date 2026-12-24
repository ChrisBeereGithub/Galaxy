namespace Galaxy.BookingApi.Data;

public sealed class Reservation
{
    public int BookingId { get; set; }
    public int ShowtimeId { get; set; }
    public int SeatCount { get; set; }
    public decimal Amount { get; set; }
}
