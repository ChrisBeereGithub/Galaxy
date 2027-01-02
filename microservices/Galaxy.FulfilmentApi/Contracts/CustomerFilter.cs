using System.ComponentModel.DataAnnotations;

namespace Galaxy.FulfilmentApi.Contracts;

/// <summary>List filter for <c>GET /v1/customers</c>. <paramref name="Email"/> is an exact match, ignoring case and surrounding spaces.</summary>
public sealed record CustomerFilter(
    [StringLength(255, MinimumLength = 1)] string? Email = null,
    bool? IsGuest = null);
