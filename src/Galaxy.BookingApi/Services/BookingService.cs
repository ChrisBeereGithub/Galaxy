using Galaxy.BookingApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

namespace Galaxy.BookingApi.Services;

/// <inheritdoc />
public sealed class BookingService(
    IReadRepository<int, BookingDto, BookingFilter> reader,
    IWriteRepository<int, BookingDto, BookingRequest, BookingRequest, BookingPatch> writer) : IBookingService
{
    public async Task<PagedResult<BookingDto>> ListAsync(BookingFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var (items, total) = await reader.GetPageAsync(filter, (page - 1) * pageSize, pageSize, cancellationToken);
        return new PagedResult<BookingDto>(items, page, pageSize, total);
    }

    public Task<IReadOnlyList<BookingDto>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) =>
        reader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);

    public async Task<BookingDto?> GetAsync(int id, CancellationToken cancellationToken)
    {
        var items = await reader.GetByIdsAsync([id], cancellationToken);
        return items.Count == 0 ? null : items[0];
    }

    public Task<BookingDto> CreateAsync(BookingRequest request, CancellationToken cancellationToken) =>
        writer.CreateAsync(request, cancellationToken);

    public Task<BookingDto?> UpdateAsync(int id, BookingRequest request, CancellationToken cancellationToken) =>
        writer.UpdateAsync(id, request, cancellationToken);

    public Task<BookingDto?> PatchAsync(int id, BookingPatch patch, CancellationToken cancellationToken) =>
        writer.PatchAsync(id, patch, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        writer.DeleteAsync(id, cancellationToken);
}
