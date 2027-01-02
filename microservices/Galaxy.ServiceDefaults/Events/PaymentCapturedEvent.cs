namespace Galaxy.ServiceDefaults.Events;

public sealed record PaymentCapturedEvent(
    Guid EventId,
    Guid PaymentId,
    DateTime CapturedAtUtc,
    Guid BookingId,
    string BookingReference,
    string CustomerEmail,
    string? CustomerName,
    string FilmTitle,
    string CinemaName,
    string? CinemaAddress,
    string? CinemaPostcode,
    string LocationName,
    string? LocationRegion,
    string CountryCode,
    string TimeZoneId,
    string ScreenName,
    DateTime ShowtimeStartUtc,
    DateTime ShowtimeEndUtc,
    string Format,
    string AudioLanguage,
    bool HasSubtitles,
    bool HasAudioDescription,
    DateTime BookingCreatedAtUtc,
    decimal Amount,
    string Currency,
    IReadOnlyList<PaymentCapturedSeat> Seats);

public sealed record PaymentCapturedSeat(string SeatId, string TicketCategory, decimal PricePaid);
