using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Writes;

namespace Galaxy.LocationApi.Contracts;

/// <summary>Partial update: omitted or null properties are left unchanged.</summary>
public sealed record SeatMatrixTemplatePatch(
    [StringLength(100, MinimumLength = 1)] string? Name = null,
    [ValidJson] string? TemplateJson = null);
