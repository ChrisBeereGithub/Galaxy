namespace Galaxy.BookingApi.Bookings.Contracts;

public sealed record BookingDto(
    int BookingId, string BookingReference, int CustomerId, int ShowtimeId, string Status,
    decimal TotalAmount, DateTime? ExpiresAt, DateTime CreatedAt, IReadOnlyList<SeatBookingDto> Seats);
