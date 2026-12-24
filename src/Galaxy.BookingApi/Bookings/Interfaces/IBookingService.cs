using Galaxy.BookingApi.Bookings.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.BookingApi.Bookings.Interfaces;

public interface IBookingService
{
    Task<PagedResult<BookingDto>> ListAsync(BookingFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<BookingDto>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    Task<BookingDto?> GetAsync(int id, CancellationToken cancellationToken);

    Task<BookingDto> CreateAsync(BookingRequest request, CancellationToken cancellationToken);

    Task<BookingDto?> UpdateAsync(int id, BookingRequest request, CancellationToken cancellationToken);

    Task<BookingDto?> PatchAsync(int id, BookingPatch patch, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
