namespace Galaxy.FulfilmentApi.Contracts;

public sealed record CustomerDto(
    Guid CustomerId, string Email, string? FullName, string? PhoneNumber, bool IsGuest, DateTime CreatedAt, DateTime UpdatedAt);
