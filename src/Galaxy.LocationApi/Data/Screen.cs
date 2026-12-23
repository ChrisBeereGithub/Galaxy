namespace Galaxy.LocationApi.Data;

public sealed class Screen
{
    public int ScreenId { get; set; }
    public int CinemaId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TotalCapacity { get; set; }
    public int LayoutVersion { get; set; }
    public string SeatMatrixJson { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
    public Cinema Cinema { get; set; } = null!;
}
