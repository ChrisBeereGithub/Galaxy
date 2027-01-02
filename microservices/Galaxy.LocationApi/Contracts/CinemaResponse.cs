namespace Galaxy.LocationApi.Contracts;

public sealed record CinemaResponse(
    Guid CinemaId, Guid LocationId, string Name, string? AddressLine1, string? Postcode,
    decimal Latitude, decimal Longitude, string? ExternalPlaceId, DateTime CreatedAt);
