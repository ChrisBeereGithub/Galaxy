namespace Galaxy.LocationApi.Contracts;

public sealed record ScreenResponse(
    Guid ScreenId, Guid CinemaId, string Name, int TotalCapacity, int LayoutVersion, string SeatMatrixJson, DateTime UpdatedAt);
