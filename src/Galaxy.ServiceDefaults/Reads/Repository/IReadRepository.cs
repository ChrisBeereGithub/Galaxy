namespace Galaxy.ServiceDefaults.Reads.Repository;

public interface IReadRepository<TKey, TDto, TFilter>
{
    Task<IReadOnlyList<TDto>> GetByIdsAsync(IReadOnlyCollection<TKey> ids, CancellationToken cancellationToken);

    Task<(IReadOnlyList<TDto> Items, int TotalCount)> GetPageAsync(TFilter filter, int skip, int take, CancellationToken cancellationToken);
}
