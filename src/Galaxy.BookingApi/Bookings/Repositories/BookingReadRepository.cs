using Galaxy.BookingApi.Bookings.Contracts;
using Galaxy.BookingApi.Data;
using Galaxy.ServiceDefaults.Reads.Repository;

namespace Galaxy.BookingApi.Bookings.Repositories;

public sealed class BookingReadRepository(BookingDbContext db)
    : ReadRepository<Booking, int, BookingDto, BookingFilter>(db, nameof(Booking.BookingId),
        e => new BookingDto(e.BookingId, e.BookingReference, e.CustomerId, e.ShowtimeId, e.Status,
            e.TotalAmount, e.ExpiresAt, e.CreatedAt,
            e.SeatBookings
                .OrderBy(s => s.SeatId)
                .Select(s => new SeatBookingDto(s.SeatId, s.TicketCategory, s.PricePaid, s.Status))
                .ToList()))
{
    protected override IQueryable<Booking> ApplyFilter(IQueryable<Booking> query, BookingFilter filter)
    {
        if (filter.CustomerIds is { Length: > 0 } customers)
        {
            var customerIds = customers.ToList();
            query = query.Where(e => customerIds.Contains(e.CustomerId));
        }

        if (filter.ShowtimeIds is { Length: > 0 } showtimes)
        {
            var showtimeIds = showtimes.ToList();
            query = query.Where(e => showtimeIds.Contains(e.ShowtimeId));
        }

        if (filter.Status is { } status)
        {
            query = query.Where(e => e.Status == status);
        }

        if (filter.BookingReference is { } reference)
        {
            query = query.Where(e => e.BookingReference == reference);
        }

        return query;
    }
}
