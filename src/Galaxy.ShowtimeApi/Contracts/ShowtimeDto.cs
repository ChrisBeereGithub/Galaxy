namespace Galaxy.ShowtimeApi.Contracts;

public sealed record ShowtimeDto(
    Guid ShowtimeId, Guid ScreenId, Guid FilmId, DateTime StartTimeUtc, DateTime EndTimeUtc, string Format,
    string AudioLanguage, bool HasSubtitles, bool HasAudioDescription, string Status, DateTime CreatedAt,
    IReadOnlyList<ZonePriceDto> Pricing);
