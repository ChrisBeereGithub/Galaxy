namespace Galaxy.LocationApi.Contracts;

public sealed record CinemaDto(
    int CinemaId, int LocationId, string Name, string? AddressLine1, string? Postcode,
    decimal Latitude, decimal Longitude, string? ExternalPlaceId, DateTime CreatedAt);
