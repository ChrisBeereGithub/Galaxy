namespace Galaxy.LocationApi.Data;

public sealed class Cinema
{
    public int CinemaId { get; set; }
    public int LocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? AddressLine1 { get; set; }
    public string? Postcode { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? ExternalPlaceId { get; set; }
    public DateTime CreatedAt { get; set; }
    public Location Location { get; set; } = null!;
    public ICollection<Screen> Screens { get; set; } = [];
}
