namespace Galaxy.LocationApi.Contracts;

public sealed record LocationDto(Guid LocationId, string Name, string? Region, string CountryCode, string TimeZoneId, DateTime CreatedAt);
