namespace Galaxy.BookingApi.Contracts;

public sealed record SeatBookingResponse(string SeatId, string TicketCategory, decimal PricePaid, string Status);
