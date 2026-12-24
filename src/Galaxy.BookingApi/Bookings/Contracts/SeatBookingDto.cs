namespace Galaxy.BookingApi.Bookings.Contracts;

public sealed record SeatBookingDto(string SeatId, string TicketCategory, decimal PricePaid, string Status);
