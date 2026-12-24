namespace Galaxy.BookingApi.Checkout.Interfaces;

public interface ICheckoutService
{
    Task<CheckoutResult?> GetAsync(int bookingId, CancellationToken cancellationToken);

    Task<(CheckoutResult? Result, string? Error)> AuthorizeAsync(int bookingId, string outcome, CancellationToken cancellationToken);

    Task<CheckoutReadiness?> GetReadinessAsync(int bookingId, CancellationToken cancellationToken);

    Task<(CheckoutResult? Result, string? Error)> ConfirmCaptureAsync(int bookingId, CancellationToken cancellationToken);
}
