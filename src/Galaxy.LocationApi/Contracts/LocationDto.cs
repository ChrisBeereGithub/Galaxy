namespace Galaxy.LocationApi.Contracts;

public sealed record LocationDto(int LocationId, string Name, string? Region, string CountryCode, string TimeZoneId, DateTime CreatedAt);
