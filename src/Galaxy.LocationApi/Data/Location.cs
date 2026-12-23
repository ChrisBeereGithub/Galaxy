namespace Galaxy.LocationApi.Data;

public sealed class Location
{
    public int LocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Region { get; set; }
    public string CountryCode { get; set; } = "GB";
    public string TimeZoneId { get; set; } = "GMT Standard Time";
    public DateTime CreatedAt { get; set; }
    public ICollection<Cinema> Cinemas { get; set; } = [];
}
