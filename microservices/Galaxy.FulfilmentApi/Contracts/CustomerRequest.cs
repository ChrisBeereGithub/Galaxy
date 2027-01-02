using System.ComponentModel.DataAnnotations;

namespace Galaxy.FulfilmentApi.Contracts;

public sealed record CustomerRequest(
    [Required, EmailAddress, StringLength(255, MinimumLength = 3)] string Email,
    [StringLength(100)] string? FullName,
    [StringLength(30)] string? PhoneNumber,
    bool IsGuest = true);
