using Galaxy.FulfilmentApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.FulfilmentApi.Services;

public interface IFulfilmentService
{
    Task<PagedResult<CustomerResponse>> ListCustomersAsync(CustomerFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<CustomerResponse>> GetCustomersAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);

    Task<CustomerResponse?> GetCustomerAsync(Guid id, CancellationToken cancellationToken);

    Task<CustomerResponse> CreateCustomerAsync(CustomerRequest request, CancellationToken cancellationToken);

    Task<CustomerResponse?> UpdateCustomerAsync(Guid id, CustomerRequest request, CancellationToken cancellationToken);



    Task<bool> DeleteCustomerAsync(Guid id, CancellationToken cancellationToken);

    Task<EmailSubmissionResult> SendEmailAsync(Guid customerId, string subject, string body, CancellationToken cancellationToken);
}
