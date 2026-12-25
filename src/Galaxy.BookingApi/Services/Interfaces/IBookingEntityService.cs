using Galaxy.BookingApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.BookingApi.Services.Interfaces;

public interface IBookingEntityService
{
    Task<PagedResult<BookingDto>> ListAsync(BookingFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<BookingDto>> GetManyAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<BookingDto?> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<BookingDto> CreateAsync(BookingRequest request, CancellationToken cancellationToken);
    Task<BookingDto?> UpdateAsync(Guid id, BookingRequest request, CancellationToken cancellationToken);
    Task<BookingDto?> PatchAsync(Guid id, BookingPatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
