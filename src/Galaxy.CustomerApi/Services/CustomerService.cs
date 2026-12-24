using System.Linq.Expressions;
using Galaxy.CustomerApi.Contracts;
using Galaxy.CustomerApi.Data;
using Galaxy.ServiceDefaults.Reads;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.CustomerApi.Services;

/// <summary>Coordinates customer operations and provides the controller-facing application API.</summary>
public sealed class CustomerService(CustomerDbContext db) : ICustomerService
{
    private static readonly Expression<Func<Customer, CustomerDto>> Projection = e =>
        new CustomerDto(e.CustomerId, e.Email, e.FullName, e.PhoneNumber, e.IsGuest, e.CreatedAt, e.UpdatedAt);

    /// <summary>Gets a page of customers.</summary>
    public async Task<PagedResult<CustomerDto>> ListAsync(CustomerFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.Customers.AsNoTracking();
        if (filter.Email is { } email)
        {
            var normalized = email.Trim().ToUpperInvariant();
            query = query.Where(e => e.NormalizedEmail == normalized);
        }
        if (filter.IsGuest is { } isGuest) query = query.Where(e => e.IsGuest == isGuest);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(e => e.CustomerId).Skip((page - 1) * pageSize).Take(pageSize).Select(Projection).ToListAsync(cancellationToken);
        return new PagedResult<CustomerDto>(items, page, pageSize, total);
    }

    /// <summary>Gets customers matching the supplied identifiers.</summary>
    public async Task<IReadOnlyList<CustomerDto>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.Customers.AsNoTracking().Where(e => keys.Contains(e.CustomerId)).OrderBy(e => e.CustomerId).Select(Projection).ToListAsync(cancellationToken);
    }

    /// <summary>Gets a customer by identifier.</summary>
    public Task<CustomerDto?> GetAsync(int id, CancellationToken cancellationToken) =>
        db.Customers.AsNoTracking().Where(e => e.CustomerId == id).Select(Projection).SingleOrDefaultAsync(cancellationToken);

    /// <summary>Creates a customer.</summary>
    public async Task<CustomerDto> CreateAsync(CustomerRequest request, CancellationToken cancellationToken)
    {
        var entity = new Customer();
        ApplyUpdate(entity, request);
        db.Customers.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(entity.CustomerId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }

    /// <summary>Replaces a customer.</summary>
    public async Task<CustomerDto?> UpdateAsync(int id, CustomerRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Customers.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        ApplyUpdate(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }

    /// <summary>Patches a customer.</summary>
    public async Task<CustomerDto?> PatchAsync(int id, CustomerPatch patch, CancellationToken cancellationToken)
    {
        var entity = await db.Customers.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        entity.Email = patch.Email ?? entity.Email;
        entity.FullName = patch.FullName ?? entity.FullName;
        entity.PhoneNumber = patch.PhoneNumber ?? entity.PhoneNumber;
        entity.IsGuest = patch.IsGuest ?? entity.IsGuest;
        entity.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }

    /// <summary>Deletes a customer.</summary>
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await db.Customers.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.Customers.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static void ApplyUpdate(Customer entity, CustomerRequest request)
    {
        entity.Email = request.Email;
        entity.FullName = request.FullName;
        entity.PhoneNumber = request.PhoneNumber;
        entity.IsGuest = request.IsGuest;
        entity.UpdatedAt = DateTime.UtcNow;
    }
}
