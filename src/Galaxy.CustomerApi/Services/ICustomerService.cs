using Galaxy.CustomerApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.CustomerApi.Services;

/// <summary>
/// Coordinates customer operations and provides the controller-facing application API for this service.
/// </summary>
public interface ICustomerService
{
    /// <summary>Gets a page of customers.</summary>
    Task<PagedResult<CustomerDto>> ListAsync(CustomerFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets customers matching the supplied identifiers.</summary>
    Task<IReadOnlyList<CustomerDto>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    /// <summary>Gets a customer by identifier.</summary>
    Task<CustomerDto?> GetAsync(int id, CancellationToken cancellationToken);

    /// <summary>Creates a customer.</summary>
    Task<CustomerDto> CreateAsync(CustomerRequest request, CancellationToken cancellationToken);

    /// <summary>Replaces a customer.</summary>
    Task<CustomerDto?> UpdateAsync(int id, CustomerRequest request, CancellationToken cancellationToken);

    /// <summary>Patches a customer.</summary>
    Task<CustomerDto?> PatchAsync(int id, CustomerPatch patch, CancellationToken cancellationToken);

    /// <summary>Deletes a customer.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
