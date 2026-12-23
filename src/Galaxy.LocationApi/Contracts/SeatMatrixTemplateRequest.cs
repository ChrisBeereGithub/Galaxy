using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Writes;

namespace Galaxy.LocationApi.Contracts;

public sealed record SeatMatrixTemplateRequest(
    [Required, StringLength(100, MinimumLength = 1)] string Name,
    [Required, ValidJson] string TemplateJson);
