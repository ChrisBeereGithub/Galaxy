using Galaxy.CustomerApi.Contracts;
using Galaxy.CustomerApi.Data;
using Galaxy.ServiceDefaults.Reads.Repository;

namespace Galaxy.CustomerApi.Repositories;

public sealed class CustomerReadRepository(CustomerDbContext db)
    : ReadRepository<Customer, int, CustomerDto, CustomerFilter>(db, nameof(Customer.CustomerId),
        e => new CustomerDto(e.CustomerId, e.Email, e.FullName, e.PhoneNumber, e.IsGuest, e.CreatedAt, e.UpdatedAt))
{
    protected override IQueryable<Customer> ApplyFilter(IQueryable<Customer> query, CustomerFilter filter)
    {
        if (filter.Email is { } email)
        {
            var normalized = email.Trim().ToUpperInvariant();
            query = query.Where(e => e.NormalizedEmail == normalized);
        }

        if (filter.IsGuest is { } isGuest)
        {
            query = query.Where(e => e.IsGuest == isGuest);
        }

        return query;
    }
}
