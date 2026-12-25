namespace Galaxy.BookingApi.Contracts;

public sealed record BookingDto(
    Guid BookingId, string BookingReference, Guid CustomerId, Guid ShowtimeId, string Status,
    decimal TotalAmount, DateTime? ExpiresAt, DateTime CreatedAt, IReadOnlyList<SeatBookingDto> Seats);
