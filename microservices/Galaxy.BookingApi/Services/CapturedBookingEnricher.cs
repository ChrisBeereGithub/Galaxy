using System.Net.Http.Json;
using Galaxy.ServiceDefaults.Events;

namespace Galaxy.BookingApi.Services;

public sealed class CapturedBookingEnricher(IHttpClientFactory clients, IConfiguration configuration)
{
    public async Task<PaymentCapturedEvent> CreateAsync(CapturedBookingDraft draft, CancellationToken cancellationToken)
    {
        if (draft.EventId == Guid.Empty || draft.PaymentId == Guid.Empty || draft.BookingId == Guid.Empty ||
            draft.CustomerId == Guid.Empty || draft.ShowtimeId == Guid.Empty || string.IsNullOrWhiteSpace(draft.BookingReference) ||
            draft.Seats is not { Count: > 0 } || draft.Seats.Any(s => s is null || string.IsNullOrWhiteSpace(s.SeatId) || string.IsNullOrWhiteSpace(s.TicketCategory)))
            throw new InvalidDataException("The captured booking draft is incomplete.");

        var customer = await GetAsync<Customer>("FulfilmentApi", $"customers/{draft.CustomerId}", cancellationToken);
        var showtime = await GetAsync<Showtime>("ShowtimeApi", $"showtimes/{draft.ShowtimeId}", cancellationToken);
        var film = await GetAsync<Film>("ShowtimeApi", $"films/{showtime.FilmId}", cancellationToken);
        var screen = await GetAsync<Screen>("LocationApi", $"screens/{showtime.ScreenId}", cancellationToken);
        var cinema = await GetAsync<Cinema>("LocationApi", $"cinemas/{screen.CinemaId}", cancellationToken);
        var location = await GetAsync<Location>("LocationApi", $"locations/{cinema.LocationId}", cancellationToken);
        if (string.IsNullOrWhiteSpace(customer.Email) || string.IsNullOrWhiteSpace(film.Title) ||
            string.IsNullOrWhiteSpace(screen.Name) || string.IsNullOrWhiteSpace(cinema.Name) ||
            string.IsNullOrWhiteSpace(location.Name) || string.IsNullOrWhiteSpace(location.CountryCode) || string.IsNullOrWhiteSpace(location.TimeZoneId) ||
            string.IsNullOrWhiteSpace(showtime.Format) || string.IsNullOrWhiteSpace(showtime.AudioLanguage) ||
            showtime.StartTimeUtc == default || showtime.EndTimeUtc <= showtime.StartTimeUtc)
            throw new InvalidDataException("Captured booking details are incomplete.");

        return new PaymentCapturedEvent(draft.EventId, draft.PaymentId, draft.CapturedAtUtc,
            draft.BookingId, draft.BookingReference, customer.Email, customer.FullName, film.Title, cinema.Name,
            cinema.AddressLine1, cinema.Postcode, location.Name, location.Region, location.CountryCode, location.TimeZoneId,
            screen.Name, DateTime.SpecifyKind(showtime.StartTimeUtc, DateTimeKind.Utc),
            DateTime.SpecifyKind(showtime.EndTimeUtc, DateTimeKind.Utc), showtime.Format, showtime.AudioLanguage,
            showtime.HasSubtitles, showtime.HasAudioDescription, draft.BookingCreatedAtUtc,
            draft.Amount, "GBP", draft.Seats);
    }

    private async Task<T> GetAsync<T>(string service, string path, CancellationToken cancellationToken)
    {
        var url = configuration[$"Services:{service}"];
        if (!Uri.TryCreate(url, UriKind.Absolute, out var baseUri) || baseUri.Scheme is not ("http" or "https"))
            throw new InvalidDataException($"Services:{service} must be an absolute HTTP URL.");
        var client = clients.CreateClient();
        return await client.GetFromJsonAsync<T>(new Uri(new Uri(baseUri.AbsoluteUri.TrimEnd('/') + "/"), $"v1/{path}"), cancellationToken)
            ?? throw new InvalidDataException($"{service} returned an empty response.");
    }

    private sealed record Customer(string Email, string? FullName);
    private sealed record Showtime(Guid FilmId, Guid ScreenId, DateTime StartTimeUtc, DateTime EndTimeUtc, string Format, string AudioLanguage, bool HasSubtitles, bool HasAudioDescription);
    private sealed record Film(string Title);
    private sealed record Screen(Guid CinemaId, string Name);
    private sealed record Cinema(Guid LocationId, string Name, string? AddressLine1, string? Postcode);
    private sealed record Location(string Name, string? Region, string CountryCode, string TimeZoneId);
}
