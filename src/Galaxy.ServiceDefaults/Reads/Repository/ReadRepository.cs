using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.ServiceDefaults.Reads.Repository;

public abstract class ReadRepository<TEntity, TKey, TDto, TFilter>(
    DbContext db,
    string keyProperty,
    Expression<Func<TEntity, TDto>> projection) : IReadRepository<TKey, TDto, TFilter>
    where TEntity : class
{
    private IQueryable<TEntity> Query => db.Set<TEntity>().AsNoTracking().OrderBy(e => EF.Property<TKey>(e, keyProperty));

    /// <summary>Narrows the list query for <paramref name="filter"/>. The default applies no filtering.</summary>
    protected virtual IQueryable<TEntity> ApplyFilter(IQueryable<TEntity> query, TFilter filter) => query;

    public async Task<IReadOnlyList<TDto>> GetByIdsAsync(IReadOnlyCollection<TKey> ids, CancellationToken cancellationToken)
    {
        // A List (not an array) keeps Contains translatable by EF under C# 14 expression-tree rules.
        var keys = ids.ToList();
        return await Query
            .Where(e => keys.Contains(EF.Property<TKey>(e, keyProperty)))
            .Select(projection)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<TDto> Items, int TotalCount)> GetPageAsync(TFilter filter, int skip, int take, CancellationToken cancellationToken)
    {
        var filtered = ApplyFilter(db.Set<TEntity>().AsNoTracking(), filter);
        var total = await filtered.CountAsync(cancellationToken);
        var items = await ApplyFilter(Query, filter).Skip(skip).Take(take).Select(projection).ToListAsync(cancellationToken);
        return (items, total);
    }
}
