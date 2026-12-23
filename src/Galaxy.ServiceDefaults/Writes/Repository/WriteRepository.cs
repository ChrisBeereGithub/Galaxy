using Galaxy.ServiceDefaults.Reads.Repository;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.ServiceDefaults.Writes.Repository;

/// <summary>
/// Tracked-entity writes for a single-key aggregate. Derived classes only map requests onto the entity. The read repository
/// dependency is injected into this base class so create, update, and patch results are re-read after SaveChangesAsync and
/// database-generated values (identity, defaults, computed columns) and the DTO shape always match what GET returns.
/// </summary>
public abstract class WriteRepository<TEntity, TKey, TDto, TFilter, TCreate, TUpdate, TPatch>(
    DbContext db,
    IReadRepository<TKey, TDto, TFilter> reader) : IWriteRepository<TKey, TDto, TCreate, TUpdate, TPatch>
    where TEntity : class
    where TKey : notnull
{
    protected abstract TEntity ToEntity(TCreate request);

    protected abstract void ApplyUpdate(TEntity entity, TUpdate request);

    protected abstract void ApplyPatch(TEntity entity, TPatch patch);

    public async Task<TDto> CreateAsync(TCreate request, CancellationToken cancellationToken)
    {
        var entity = ToEntity(request);
        db.Set<TEntity>().Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        var entry = db.Entry(entity);
        var keyName = entry.Metadata.FindPrimaryKey()!.Properties[0].Name;
        return await ReadAsync((TKey)entry.Property(keyName).CurrentValue!, cancellationToken)
            ?? throw new InvalidOperationException("The created row could not be read back.");
    }

    public async Task<TDto?> UpdateAsync(TKey id, TUpdate request, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        if (entity is null)
        {
            return default;
        }

        ApplyUpdate(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await ReadAsync(id, cancellationToken);
    }

    public async Task<TDto?> PatchAsync(TKey id, TPatch request, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        if (entity is null)
        {
            return default;
        }

        ApplyPatch(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await ReadAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(TKey id, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        db.Set<TEntity>().Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async ValueTask<TEntity?> FindAsync(TKey id, CancellationToken cancellationToken) =>
        await db.Set<TEntity>().FindAsync(new object?[] { id }, cancellationToken);

    private async Task<TDto?> ReadAsync(TKey id, CancellationToken cancellationToken)
    {
        var items = await reader.GetByIdsAsync([id], cancellationToken);
        return items.Count == 0 ? default : items[0];
    }
}
