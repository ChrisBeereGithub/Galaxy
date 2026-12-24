namespace Galaxy.BookingApi.Contracts;

public sealed record SeatBookingDto(string SeatId, string TicketCategory, decimal PricePaid, string Status);
