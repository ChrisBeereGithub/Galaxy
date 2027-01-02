using Galaxy.BookingApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.BookingApi.Services.Interfaces;

public interface IBookingEntityService
{
    Task<PagedResult<BookingResponse>> ListAsync(BookingFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<BookingResponse>> GetManyAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<BookingResponse?> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<BookingResponse> CreateAsync(BookingRequest request, CancellationToken cancellationToken);
    Task<BookingResponse?> UpdateAsync(Guid id, BookingRequest request, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
