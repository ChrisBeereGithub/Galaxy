using Galaxy.FulfilmentApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.FulfilmentApi.Services;

public interface IFulfilmentService
{
    Task<PagedResult<CustomerDto>> ListCustomersAsync(CustomerFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<CustomerDto>> GetCustomersAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    Task<CustomerDto?> GetCustomerAsync(int id, CancellationToken cancellationToken);

    Task<CustomerDto> CreateCustomerAsync(CustomerRequest request, CancellationToken cancellationToken);

    Task<CustomerDto?> UpdateCustomerAsync(int id, CustomerRequest request, CancellationToken cancellationToken);

    Task<CustomerDto?> PatchCustomerAsync(int id, CustomerPatch patch, CancellationToken cancellationToken);

    Task<bool> DeleteCustomerAsync(int id, CancellationToken cancellationToken);

    Task<EmailSubmissionResult> SendEmailAsync(int customerId, string subject, string body, CancellationToken cancellationToken);
}
