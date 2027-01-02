using Galaxy.BookingApi.Checkout.Interfaces;

namespace Galaxy.BookingApi.Services.Interfaces;

public interface ICheckoutDomainService
{
    Task<(CheckoutResult? Result, string? Error)> AuthorizeAsync(Guid bookingId, string outcome, CancellationToken cancellationToken);
    Task<CheckoutReadiness?> GetReadinessAsync(Guid bookingId, CancellationToken cancellationToken);
    Task<(CheckoutResult? Result, string? Error)> ConfirmCaptureAsync(Guid bookingId, CancellationToken cancellationToken);
}
