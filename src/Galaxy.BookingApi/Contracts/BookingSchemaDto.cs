using Galaxy.BookingApi.Services;

namespace Galaxy.BookingApi.Contracts;

public sealed record BookingSchemaDto(
    BookingDto Booking,
    ReservationResponse? Reservation,
    CheckoutResult? Checkout);
