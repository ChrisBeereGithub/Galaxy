namespace Galaxy.BookingApi.Data;

public sealed class ReservationSeat
{
    public Guid ReservationSeatId { get; set; } = Guid.NewGuid();
    public Guid BookingId { get; set; }
    public string SeatId { get; set; } = string.Empty;
    public string TicketCategory { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
