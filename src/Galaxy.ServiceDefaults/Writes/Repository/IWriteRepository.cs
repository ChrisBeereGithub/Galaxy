namespace Galaxy.ServiceDefaults.Writes.Repository;

public interface IWriteRepository<TKey, TDto, TCreate, TUpdate, TPatch>
{
    Task<TDto> CreateAsync(TCreate request, CancellationToken cancellationToken);

    Task<TDto?> UpdateAsync(TKey id, TUpdate request, CancellationToken cancellationToken);

    Task<TDto?> PatchAsync(TKey id, TPatch request, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(TKey id, CancellationToken cancellationToken);
}
