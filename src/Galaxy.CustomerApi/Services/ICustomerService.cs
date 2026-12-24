using Galaxy.CustomerApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.CustomerApi.Services;

public interface ICustomerService
{
    Task<PagedResult<CustomerDto>> ListAsync(CustomerFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<CustomerDto>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    Task<CustomerDto?> GetAsync(int id, CancellationToken cancellationToken);

    Task<CustomerDto> CreateAsync(CustomerRequest request, CancellationToken cancellationToken);

    Task<CustomerDto?> UpdateAsync(int id, CustomerRequest request, CancellationToken cancellationToken);

    Task<CustomerDto?> PatchAsync(int id, CustomerPatch patch, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
