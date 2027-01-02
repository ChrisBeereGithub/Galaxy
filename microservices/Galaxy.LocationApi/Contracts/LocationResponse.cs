namespace Galaxy.LocationApi.Contracts;

public sealed record LocationResponse(Guid LocationId, string Name, string? Region, string CountryCode, string TimeZoneId, DateTime CreatedAt);
