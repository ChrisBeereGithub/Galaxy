namespace Galaxy.ServiceDefaults.Reads.Service;

public interface IReadService<TKey, TDto, TFilter>
{
    Task<TDto?> GetAsync(TKey id, CancellationToken cancellationToken);

    Task<IReadOnlyList<TDto>> GetManyAsync(IReadOnlyCollection<TKey> ids, CancellationToken cancellationToken);

    Task<PagedResult<TDto>> ListAsync(TFilter filter, int page, int pageSize, CancellationToken cancellationToken);
}
