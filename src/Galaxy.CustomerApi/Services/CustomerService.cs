using Galaxy.CustomerApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

namespace Galaxy.CustomerApi.Services;

/// <summary>
/// Coordinates customer operations and provides the controller-facing application API for this service.
/// </summary>
public sealed class CustomerService(
    IReadRepository<int, CustomerDto, CustomerFilter> reader,
    IWriteRepository<int, CustomerDto, CustomerRequest, CustomerRequest, CustomerPatch> writer) : ICustomerService
{
    /// <summary>Gets a page of customers.</summary>
    public async Task<PagedResult<CustomerDto>> ListAsync(CustomerFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var (items, total) = await reader.GetPageAsync(filter, (page - 1) * pageSize, pageSize, cancellationToken);
        return new PagedResult<CustomerDto>(items, page, pageSize, total);
    }

    /// <summary>Gets customers matching the supplied identifiers.</summary>
    public Task<IReadOnlyList<CustomerDto>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) =>
        reader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);

    /// <summary>Gets a customer by identifier.</summary>
    public async Task<CustomerDto?> GetAsync(int id, CancellationToken cancellationToken)
    {
        var items = await reader.GetByIdsAsync([id], cancellationToken);
        return items.Count == 0 ? null : items[0];
    }

    /// <summary>Creates a customer.</summary>
    public Task<CustomerDto> CreateAsync(CustomerRequest request, CancellationToken cancellationToken) =>
        writer.CreateAsync(request, cancellationToken);

    /// <summary>Replaces a customer.</summary>
    public Task<CustomerDto?> UpdateAsync(int id, CustomerRequest request, CancellationToken cancellationToken) =>
        writer.UpdateAsync(id, request, cancellationToken);

    /// <summary>Patches a customer.</summary>
    public Task<CustomerDto?> PatchAsync(int id, CustomerPatch patch, CancellationToken cancellationToken) =>
        writer.PatchAsync(id, patch, cancellationToken);

    /// <summary>Deletes a customer.</summary>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        writer.DeleteAsync(id, cancellationToken);
}
