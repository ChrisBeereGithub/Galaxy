using System.Data;
using System.Linq.Expressions;
using Galaxy.BookingApi.Bookings.Interfaces;
using Galaxy.BookingApi.Bookings.Contracts;
using Galaxy.BookingApi.Data;
using Galaxy.ServiceDefaults.Reads;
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
public sealed class BookingService(BookingDbContext db) : IBookingService
{
    private static readonly Expression<Func<Booking, BookingDto>> Projection = e =>
        new BookingDto(e.BookingId, e.BookingReference, e.CustomerId, e.ShowtimeId, e.Status,
            e.TotalAmount, e.ExpiresAt, e.CreatedAt,
            e.SeatBookings.OrderBy(s => s.SeatId)
                .Select(s => new SeatBookingDto(s.SeatId, s.TicketCategory, s.PricePaid, s.Status)).ToList());

    /// <summary>Gets a filtered page of bookings ordered by booking identifier.</summary>
    /// <param name="filter">Customer and showtime identifiers, status and booking reference used to narrow the results.</param>
    /// <param name="page">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of bookings to return per page.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The matching page, its page information and the total matching booking count.</returns>
    public async Task<PagedResult<BookingDto>> ListAsync(BookingFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = ApplyFilter(db.Bookings.AsNoTracking(), filter);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(b => b.BookingId).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(Projection).ToListAsync(cancellationToken);
        return new PagedResult<BookingDto>(items, page, pageSize, total);
    }

    /// <summary>Gets bookings matching a collection of identifiers.</summary>
    /// <param name="ids">The identifiers to look up; duplicate identifiers are ignored.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>Existing bookings ordered by booking identifier; identifiers not found are omitted.</returns>
    public async Task<IReadOnlyList<BookingDto>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.Bookings.AsNoTracking().Where(b => keys.Contains(b.BookingId))
            .OrderBy(b => b.BookingId).Select(Projection).ToListAsync(cancellationToken);
    }

    /// <summary>Gets a booking and its seat bookings by identifier.</summary>
    /// <param name="id">The booking identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The booking, or <see langword="null"/> if it does not exist.</returns>
    public Task<BookingDto?> GetAsync(int id, CancellationToken cancellationToken) =>
        db.Bookings.AsNoTracking().Where(b => b.BookingId == id).Select(Projection).SingleOrDefaultAsync(cancellationToken);

    /// <summary>Creates a booking header without creating a reservation or seat bookings.</summary>
    /// <param name="request">The reference, customer, showtime, status, total and expiry for the new booking.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The persisted booking, read back with its database-generated values.</returns>
    public async Task<BookingDto> CreateAsync(BookingRequest request, CancellationToken cancellationToken)
    {
        var booking = new Booking();
        ApplyUpdate(booking, request);
        db.Bookings.Add(booking);
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(booking.BookingId, cancellationToken)
            ?? throw new InvalidOperationException("The created row could not be read back.");
    }

    /// <summary>Replaces the writable header fields of an existing booking.</summary>
    /// <param name="id">The booking identifier.</param>
    /// <param name="request">The replacement header values; seat bookings are not changed.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The updated booking, or <see langword="null"/> if it does not exist.</returns>
    /// <exception cref="ManagedBookingConflictException">The booking has an associated checkout reservation.</exception>
    public Task<BookingDto?> UpdateAsync(int id, BookingRequest request, CancellationToken cancellationToken) =>
        GuardWriteAsync(id, () => UpdateBookingAsync(id, booking => ApplyUpdate(booking, request), cancellationToken), cancellationToken);

    /// <summary>Updates the supplied non-null header fields of an existing booking.</summary>
    /// <param name="id">The booking identifier.</param>
    /// <param name="patch">The header fields to change; omitted or null fields remain unchanged, including expiry.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The updated booking, or <see langword="null"/> if it does not exist.</returns>
    /// <exception cref="ManagedBookingConflictException">The booking has an associated checkout reservation.</exception>
    public Task<BookingDto?> PatchAsync(int id, BookingPatch patch, CancellationToken cancellationToken) =>
        GuardWriteAsync(id, () => UpdateBookingAsync(id, booking => ApplyPatch(booking, patch), cancellationToken), cancellationToken);

    /// <summary>Deletes an existing booking that is not managed by the reservation flow.</summary>
    /// <param name="id">The booking identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns><see langword="true"/> if the booking was deleted; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ManagedBookingConflictException">The booking has an associated checkout reservation.</exception>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        GuardWriteAsync(id, async () =>
        {
            var booking = await db.Bookings.FindAsync([id], cancellationToken);
            if (booking is null) return false;
            db.Bookings.Remove(booking);
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }, cancellationToken);

    private async Task<T> GuardWriteAsync<T>(int id, Func<Task<T>> write, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        if (await db.Reservations.AnyAsync(r => r.BookingId == id, cancellationToken))
        {
            throw new ManagedBookingConflictException();
        }

        var result = await write();
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    private async Task<BookingDto?> UpdateBookingAsync(int id, Action<Booking> apply, CancellationToken cancellationToken)
    {
        var booking = await db.Bookings.FindAsync([id], cancellationToken);
        if (booking is null) return null;
        apply(booking);
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }

    private static IQueryable<Booking> ApplyFilter(IQueryable<Booking> query, BookingFilter filter)
    {
        if (filter.CustomerIds is { Length: > 0 } customers)
        {
            var customerIds = customers.ToList();
            query = query.Where(b => customerIds.Contains(b.CustomerId));
        }
        if (filter.ShowtimeIds is { Length: > 0 } showtimes)
        {
            var showtimeIds = showtimes.ToList();
            query = query.Where(b => showtimeIds.Contains(b.ShowtimeId));
        }
        if (filter.Status is { } status) query = query.Where(b => b.Status == status);
        if (filter.BookingReference is { } reference) query = query.Where(b => b.BookingReference == reference);
        return query;
    }

    private static void ApplyUpdate(Booking booking, BookingRequest request)
    {
        booking.BookingReference = request.BookingReference;
        booking.CustomerId = request.CustomerId;
        booking.ShowtimeId = request.ShowtimeId;
        booking.Status = request.Status;
        booking.TotalAmount = request.TotalAmount;
        booking.ExpiresAt = request.ExpiresAt;
    }

    private static void ApplyPatch(Booking booking, BookingPatch patch)
    {
        booking.BookingReference = patch.BookingReference ?? booking.BookingReference;
        booking.CustomerId = patch.CustomerId ?? booking.CustomerId;
        booking.ShowtimeId = patch.ShowtimeId ?? booking.ShowtimeId;
        booking.Status = patch.Status ?? booking.Status;
        booking.TotalAmount = patch.TotalAmount ?? booking.TotalAmount;
        booking.ExpiresAt = patch.ExpiresAt ?? booking.ExpiresAt;
    }
}
