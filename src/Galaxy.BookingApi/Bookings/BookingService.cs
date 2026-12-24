using System.Data;
using Galaxy.BookingApi.Bookings.Interfaces;
using Galaxy.BookingApi.Bookings.Contracts;
using Galaxy.BookingApi.Data;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.BookingApi.Bookings;

/// <summary>
/// Provides the booking controller with general booking reads and booking-header create, update and delete operations.
/// </summary>
/// <remarks>
/// <para>
/// Read results include the booking header and its seat bookings, ordered by seat identifier. List results
/// can be filtered by customer, showtime, status and booking reference, and are ordered by booking identifier.
/// Header writes do not create or modify seat bookings through their request contracts.
/// </para>
/// <para>
/// Reservation-managed bookings can be read but cannot be updated, patched or deleted through this service.
/// Each of those writes checks for an associated checkout reservation and performs the check and write in
/// a serializable transaction. A managed booking causes <see cref="ManagedBookingConflictException"/>;
/// the HTTP exception handler translates that conflict to a 409 response.
/// </para>
/// <para>
/// Generic booking creation is separate from reserving seats and authorizing or capturing checkout payments.
/// Request validation and pagination limits are applied by the HTTP controller; direct callers must supply
/// valid requests and pagination values. Database errors and cancellation propagate to the caller.
/// </para>
/// </remarks>
public sealed class BookingService(
    IReadRepository<int, BookingDto, BookingFilter> reader,
    IWriteRepository<int, BookingDto, BookingRequest, BookingRequest, BookingPatch> writer,
    BookingDbContext db) : IBookingService
{
    /// <summary>Gets a filtered page of bookings ordered by booking identifier.</summary>
    /// <param name="filter">Customer and showtime identifiers, status and booking reference used to narrow the results.</param>
    /// <param name="page">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of bookings to return per page.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The matching page, its page information and the total matching booking count.</returns>
    public async Task<PagedResult<BookingDto>> ListAsync(BookingFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var (items, total) = await reader.GetPageAsync(filter, (page - 1) * pageSize, pageSize, cancellationToken);
        return new PagedResult<BookingDto>(items, page, pageSize, total);
    }

    /// <summary>Gets bookings matching a collection of identifiers.</summary>
    /// <param name="ids">The identifiers to look up; duplicate identifiers are ignored.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>Existing bookings ordered by booking identifier; identifiers not found are omitted.</returns>
    public Task<IReadOnlyList<BookingDto>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) =>
        reader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);

    /// <summary>Gets a booking and its seat bookings by identifier.</summary>
    /// <param name="id">The booking identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The booking, or <see langword="null"/> if it does not exist.</returns>
    public async Task<BookingDto?> GetAsync(int id, CancellationToken cancellationToken)
    {
        var items = await reader.GetByIdsAsync([id], cancellationToken);
        return items.Count == 0 ? null : items[0];
    }

    /// <summary>Creates a booking header without creating a reservation or seat bookings.</summary>
    /// <param name="request">The reference, customer, showtime, status, total and expiry for the new booking.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The persisted booking, read back with its database-generated values.</returns>
    public Task<BookingDto> CreateAsync(BookingRequest request, CancellationToken cancellationToken) =>
        writer.CreateAsync(request, cancellationToken);

    /// <summary>Replaces the writable header fields of an existing booking.</summary>
    /// <param name="id">The booking identifier.</param>
    /// <param name="request">The replacement header values; seat bookings are not changed.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The updated booking, or <see langword="null"/> if it does not exist.</returns>
    /// <exception cref="ManagedBookingConflictException">The booking has an associated checkout reservation.</exception>
    public Task<BookingDto?> UpdateAsync(int id, BookingRequest request, CancellationToken cancellationToken) =>
        GuardWriteAsync(id, () => writer.UpdateAsync(id, request, cancellationToken), cancellationToken);

    /// <summary>Updates the supplied non-null header fields of an existing booking.</summary>
    /// <param name="id">The booking identifier.</param>
    /// <param name="patch">The header fields to change; omitted or null fields remain unchanged, including expiry.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The updated booking, or <see langword="null"/> if it does not exist.</returns>
    /// <exception cref="ManagedBookingConflictException">The booking has an associated checkout reservation.</exception>
    public Task<BookingDto?> PatchAsync(int id, BookingPatch patch, CancellationToken cancellationToken) =>
        GuardWriteAsync(id, () => writer.PatchAsync(id, patch, cancellationToken), cancellationToken);

    /// <summary>Deletes an existing booking that is not managed by the reservation flow.</summary>
    /// <param name="id">The booking identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns><see langword="true"/> if the booking was deleted; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ManagedBookingConflictException">The booking has an associated checkout reservation.</exception>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        GuardWriteAsync(id, () => writer.DeleteAsync(id, cancellationToken), cancellationToken);

    private async Task<T> GuardWriteAsync<T>(int id, Func<Task<T>> write, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        if (await db.CheckoutReservations.AnyAsync(r => r.BookingId == id, cancellationToken))
        {
            throw new ManagedBookingConflictException();
        }

        var result = await write();
        await transaction.CommitAsync(cancellationToken);
        return result;
    }
}
