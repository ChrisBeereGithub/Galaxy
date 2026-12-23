using Microsoft.AspNetCore.Mvc;

namespace Galaxy.ServiceDefaults.Reads.Controller;

/// <summary>
/// The read actions every API controller exposes. Implemented directly by each controller (there is no shared base class,
/// so each API can use its own read strategy) and lets callers and tests depend on, or mock, the contract rather than a concrete controller.
/// Routing and validation attributes belong on the implementing methods, because MVC does not read them from interfaces.
/// Each API defines its own <typeparamref name="TFilter"/> (use <see cref="NoFilter"/> when a resource has none) so a caller such as the BFF can
/// select related rows by foreign key without paging a whole collection.
/// </summary>
public interface IReadController<TKey, TDto, TFilter>
{
    Task<PagedResult<TDto>> List(TFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<TDto>> Batch(TKey[] ids, CancellationToken cancellationToken);

    Task<ActionResult<TDto>> Get(TKey id, CancellationToken cancellationToken);
}
