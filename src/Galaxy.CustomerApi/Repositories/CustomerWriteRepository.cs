using Galaxy.CustomerApi.Contracts;
using Galaxy.CustomerApi.Data;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

namespace Galaxy.CustomerApi.Repositories;

public sealed class CustomerWriteRepository(CustomerDbContext db, IReadRepository<int, CustomerDto, CustomerFilter> reader)
    : WriteRepository<Customer, int, CustomerDto, CustomerFilter, CustomerRequest, CustomerRequest, CustomerPatch>(db, reader)
{
    protected override Customer ToEntity(CustomerRequest request)
    {
        var entity = new Customer();
        ApplyUpdate(entity, request);
        return entity;
    }

    protected override void ApplyUpdate(Customer entity, CustomerRequest request)
    {
        entity.Email = request.Email;
        entity.FullName = request.FullName;
        entity.PhoneNumber = request.PhoneNumber;
        entity.IsGuest = request.IsGuest;
        entity.UpdatedAt = DateTime.UtcNow;
    }

    protected override void ApplyPatch(Customer entity, CustomerPatch patch)
    {
        entity.Email = patch.Email ?? entity.Email;
        entity.FullName = patch.FullName ?? entity.FullName;
        entity.PhoneNumber = patch.PhoneNumber ?? entity.PhoneNumber;
        entity.IsGuest = patch.IsGuest ?? entity.IsGuest;
        entity.UpdatedAt = DateTime.UtcNow;
    }
}
