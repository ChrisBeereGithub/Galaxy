namespace Galaxy.FulfilmentApi.Contracts;

public sealed record CustomerResponse(
    Guid CustomerId, string Email, string? FullName, string? PhoneNumber, bool IsGuest, DateTime CreatedAt, DateTime UpdatedAt);
