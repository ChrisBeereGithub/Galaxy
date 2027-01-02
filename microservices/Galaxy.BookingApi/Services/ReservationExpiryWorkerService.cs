using System.Data;
using Galaxy.BookingApi.Data;
using Galaxy.BookingApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.BookingApi.Services;

/// <summary>Releases expired managed reservations and voids their simulated authorizations.</summary>
/// <remarks>
/// The development-only hosted service creates a scoped worker for each expiry pass. No payment
/// provider is contacted; database errors and cancellation propagate to the hosted service.
/// </remarks>
public sealed class ReservationExpiryWorkerService(IReservationDomainService domain) : IReservationExpiryWorkerService
{
    /// <summary>Expires a batch of managed reservations whose seat holds have elapsed.</summary>
    /// <param name="cancellationToken">A token used to cancel database operations.</param>
    /// <returns>A task that completes after the selected reservations have been checked.</returns>
    /// <remarks>
    /// Selects up to 100 expired bookings still marked <c>RESERVED</c> and associated with a
    /// checkout reservation. Each is rechecked in a serializable transaction. If still expired,
    /// the booking becomes <c>EXPIRED</c>, any authorized, legacy pending or ready payment becomes
    /// <c>VOIDED</c>, and its seat bookings are removed to release the seats.
    /// </remarks>
    public Task ExpireReservationsAsync(CancellationToken cancellationToken) =>
        domain.ExpireAsync(cancellationToken);
}
