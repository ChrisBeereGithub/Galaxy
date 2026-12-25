using Galaxy.ServiceDefaults.Events;

namespace Galaxy.BookingApi.Services;

public sealed record CapturedBookingDraft(
    Guid EventId, Guid PaymentId, Guid BookingId, string BookingReference,
    int CustomerId, int ShowtimeId, DateTime CapturedAtUtc, DateTime BookingCreatedAtUtc,
    decimal Amount, IReadOnlyList<PaymentCapturedSeat> Seats);
