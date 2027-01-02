using Microsoft.AspNetCore.Mvc;

namespace Galaxy.ServiceDefaults.Reads.Controller;

public interface IReadController<TKey, TDto, TFilter>
{
    Task<PagedResult<TDto>> List(TFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<TDto>> Batch(TKey[] ids, CancellationToken cancellationToken);

    Task<ActionResult<TDto>> Get(TKey id, CancellationToken cancellationToken);
}
