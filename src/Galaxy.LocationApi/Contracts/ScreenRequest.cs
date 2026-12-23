using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Writes;

namespace Galaxy.LocationApi.Contracts;

public sealed record ScreenRequest(
    int CinemaId,
    [Required, StringLength(50, MinimumLength = 1)] string Name,
    [Required, ValidJson] string SeatMatrixJson,
    [Range(0, int.MaxValue)] int TotalCapacity = 0,
    [Range(1, int.MaxValue)] int LayoutVersion = 1);
