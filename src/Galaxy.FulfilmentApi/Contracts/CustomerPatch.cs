using System.ComponentModel.DataAnnotations;

namespace Galaxy.FulfilmentApi.Contracts;

/// <summary>Partial update: omitted or null properties are left unchanged.</summary>
public sealed record CustomerPatch(
    [EmailAddress, StringLength(255, MinimumLength = 3)] string? Email = null,
    [StringLength(100)] string? FullName = null,
    [StringLength(30)] string? PhoneNumber = null,
    bool? IsGuest = null);
