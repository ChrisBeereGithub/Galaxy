using Galaxy.ServiceDefaults.Reads.Repository;

namespace Galaxy.ServiceDefaults.Reads.Service;

public sealed class ReadService<TKey, TDto, TFilter>(IReadRepository<TKey, TDto, TFilter> repository) : IReadService<TKey, TDto, TFilter>
    where TKey : notnull
{
    public async Task<TDto?> GetAsync(TKey id, CancellationToken cancellationToken)
    {
        var items = await repository.GetByIdsAsync([id], cancellationToken);
        return items.Count == 0 ? default : items[0];
    }

    public Task<IReadOnlyList<TDto>> GetManyAsync(IReadOnlyCollection<TKey> ids, CancellationToken cancellationToken) =>
        repository.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);

    public async Task<PagedResult<TDto>> ListAsync(TFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var (items, total) = await repository.GetPageAsync(filter, (page - 1) * pageSize, pageSize, cancellationToken);
        return new PagedResult<TDto>(items, page, pageSize, total);
    }
}
