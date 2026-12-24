using Galaxy.BookingApi.Checkout.Interfaces;

namespace Galaxy.BookingApi.Services.Interfaces;

public interface ICheckoutDomainService
{
    Task<(CheckoutResult? Result, string? Error)> AuthorizeAsync(int bookingId, string outcome, CancellationToken cancellationToken);
    Task<CheckoutReadiness?> GetReadinessAsync(int bookingId, CancellationToken cancellationToken);
    Task<(CheckoutResult? Result, string? Error)> ConfirmCaptureAsync(int bookingId, CancellationToken cancellationToken);
}
