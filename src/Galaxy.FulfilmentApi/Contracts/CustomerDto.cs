namespace Galaxy.FulfilmentApi.Contracts;

public sealed record CustomerDto(
    int CustomerId, string Email, string? FullName, string? PhoneNumber, bool IsGuest, DateTime CreatedAt, DateTime UpdatedAt);
