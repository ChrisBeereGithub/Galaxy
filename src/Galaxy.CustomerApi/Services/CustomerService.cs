using Galaxy.CustomerApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

namespace Galaxy.CustomerApi.Services;

/// <inheritdoc />
public sealed class CustomerService(
    IReadRepository<int, CustomerDto, CustomerFilter> reader,
    IWriteRepository<int, CustomerDto, CustomerRequest, CustomerRequest, CustomerPatch> writer) : ICustomerService
{
    public async Task<PagedResult<CustomerDto>> ListAsync(CustomerFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var (items, total) = await reader.GetPageAsync(filter, (page - 1) * pageSize, pageSize, cancellationToken);
        return new PagedResult<CustomerDto>(items, page, pageSize, total);
    }

    public Task<IReadOnlyList<CustomerDto>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) =>
        reader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);

    public async Task<CustomerDto?> GetAsync(int id, CancellationToken cancellationToken)
    {
        var items = await reader.GetByIdsAsync([id], cancellationToken);
        return items.Count == 0 ? null : items[0];
    }

    public Task<CustomerDto> CreateAsync(CustomerRequest request, CancellationToken cancellationToken) =>
        writer.CreateAsync(request, cancellationToken);

    public Task<CustomerDto?> UpdateAsync(int id, CustomerRequest request, CancellationToken cancellationToken) =>
        writer.UpdateAsync(id, request, cancellationToken);

    public Task<CustomerDto?> PatchAsync(int id, CustomerPatch patch, CancellationToken cancellationToken) =>
        writer.PatchAsync(id, patch, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        writer.DeleteAsync(id, cancellationToken);
}
