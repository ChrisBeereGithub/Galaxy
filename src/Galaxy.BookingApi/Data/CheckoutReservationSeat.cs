namespace Galaxy.BookingApi.Data;

public sealed class CheckoutReservationSeat
{
    public int BookingId { get; set; }
    public string SeatId { get; set; } = string.Empty;
    public string TicketCategory { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
