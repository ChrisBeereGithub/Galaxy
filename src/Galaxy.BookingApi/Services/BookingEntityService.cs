using System.Linq.Expressions;
using Galaxy.BookingApi.Data;
using Galaxy.ServiceDefaults.Reads;
using Microsoft.EntityFrameworkCore;
using Galaxy.BookingApi.Services.Interfaces;
using Galaxy.BookingApi.Contracts;

namespace Galaxy.BookingApi.Services;

public sealed class BookingEntityService(BookingDbContext db) : IBookingEntityService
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
    public async Task<IReadOnlyList<BookingDto>> GetManyAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.Bookings.AsNoTracking().Where(b => keys.Contains(b.BookingId))
            .OrderBy(b => b.BookingId).Select(Projection).ToListAsync(cancellationToken);
    }

    /// <summary>Gets a booking and its seat bookings by identifier.</summary>
    /// <param name="id">The booking identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The booking, or <see langword="null"/> if it does not exist.</returns>
    public Task<BookingDto?> GetAsync(Guid id, CancellationToken cancellationToken) =>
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
    public async Task<BookingDto?> UpdateAsync(Guid id, BookingRequest request, CancellationToken cancellationToken)
    {
        var booking = await db.Bookings.FindAsync([id], cancellationToken);
        if (booking is null) return null;
        ApplyUpdate(booking, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }

    /// <summary>Updates the supplied non-null header fields of an existing booking.</summary>
    /// <param name="id">The booking identifier.</param>
    /// <param name="patch">The header fields to change; omitted or null fields remain unchanged, including expiry.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The updated booking, or <see langword="null"/> if it does not exist.</returns>
    public async Task<BookingDto?> PatchAsync(Guid id, BookingPatch patch, CancellationToken cancellationToken)
    {
        var booking = await db.Bookings.FindAsync([id], cancellationToken);
        if (booking is null) return null;
        ApplyPatch(booking, patch);
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }

    /// <summary>Deletes an existing booking that is not managed by the reservation flow.</summary>
    /// <param name="id">The booking identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns><see langword="true"/> if the booking was deleted; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var booking = await db.Bookings.FindAsync([id], cancellationToken);
        if (booking is null) return false;
        db.Bookings.Remove(booking);
        await db.SaveChangesAsync(cancellationToken);
        return true;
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
