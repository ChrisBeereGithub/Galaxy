using Galaxy.ServiceDefaults.Writes.Repository;

namespace Galaxy.ServiceDefaults.Writes.Service;

public sealed class WriteService<TKey, TDto, TCreate, TUpdate, TPatch>(
    IWriteRepository<TKey, TDto, TCreate, TUpdate, TPatch> repository)
    : IWriteService<TKey, TDto, TCreate, TUpdate, TPatch>
{
    public Task<TDto> CreateAsync(TCreate request, CancellationToken cancellationToken) =>
        repository.CreateAsync(request, cancellationToken);

    public Task<TDto?> UpdateAsync(TKey id, TUpdate request, CancellationToken cancellationToken) =>
        repository.UpdateAsync(id, request, cancellationToken);

    public Task<TDto?> PatchAsync(TKey id, TPatch request, CancellationToken cancellationToken) =>
        repository.PatchAsync(id, request, cancellationToken);

    public Task<bool> DeleteAsync(TKey id, CancellationToken cancellationToken) =>
        repository.DeleteAsync(id, cancellationToken);
}
