namespace Galaxy.LocationApi.Data;

public sealed class Location
{
    public Guid LocationId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string? Region { get; set; }
    public string CountryCode { get; set; } = "GB";
    public string TimeZoneId { get; set; } = "GMT Standard Time";
    public DateTime CreatedAt { get; set; }
    public ICollection<Cinema> Cinemas { get; set; } = [];
}
