using Galaxy.BookingApi.Checkout.Interfaces;
using Galaxy.BookingApi.Data;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.BookingApi.Services;

public sealed record CheckoutResult(Guid BookingId, string Status, decimal Amount, string Currency);

public sealed record CheckoutReadiness(Guid BookingId, string Status, bool ReadyToCapture, DateTime? ExpiresAt);

public sealed class CheckoutPaymentEntityService(BookingDbContext db) : ICheckoutPaymentEntityService
{
    /// <summary>Retrieves the current simulated payment status and amount for a booking.</summary>
    /// <param name="bookingId">The booking associated with the payment.</param>
    /// <param name="cancellationToken">A token used to cancel the database query.</param>
    /// <returns>The payment result in GBP, or <see langword="null"/> if no payment exists.</returns>
    public async Task<CheckoutResult?> GetAsync(Guid bookingId, CancellationToken cancellationToken)
    {
        var payment = await db.CheckoutPayments.AsNoTracking().SingleOrDefaultAsync(p => p.BookingId == bookingId, cancellationToken);
        return payment is null ? null : ToResult(payment);
    }

    /// <summary>Maps a stored simulated payment to its checkout result.</summary>
    /// <param name="payment">The payment whose booking, status and amount are returned.</param>
    /// <returns>A checkout result with the simulation's GBP currency.</returns>
    internal static CheckoutResult ToResult(CheckoutPayment payment) => new(payment.BookingId, payment.Status, payment.Amount, "GBP");
}
