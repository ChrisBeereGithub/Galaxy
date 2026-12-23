namespace Galaxy.LocationApi.Contracts;

public sealed record ScreenDto(
    int ScreenId, int CinemaId, string Name, int TotalCapacity, int LayoutVersion, string SeatMatrixJson, DateTime UpdatedAt);
