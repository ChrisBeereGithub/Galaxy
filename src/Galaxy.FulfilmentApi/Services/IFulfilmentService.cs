using Galaxy.FulfilmentApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.FulfilmentApi.Services;

public interface IFulfilmentService
{
    Task<PagedResult<CustomerDto>> ListCustomersAsync(CustomerFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<CustomerDto>> GetCustomersAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);

    Task<CustomerDto?> GetCustomerAsync(Guid id, CancellationToken cancellationToken);

    Task<CustomerDto> CreateCustomerAsync(CustomerRequest request, CancellationToken cancellationToken);

    Task<CustomerDto?> UpdateCustomerAsync(Guid id, CustomerRequest request, CancellationToken cancellationToken);

    Task<CustomerDto?> PatchCustomerAsync(Guid id, CustomerPatch patch, CancellationToken cancellationToken);

    Task<bool> DeleteCustomerAsync(Guid id, CancellationToken cancellationToken);

    Task<EmailSubmissionResult> SendEmailAsync(Guid customerId, string subject, string body, CancellationToken cancellationToken);
}
