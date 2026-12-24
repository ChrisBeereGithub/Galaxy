using Microsoft.AspNetCore.Mvc;

namespace Galaxy.ServiceDefaults.Writes.Controller;

public interface IPatchController<TKey, TDto, TPatch>
{
    Task<ActionResult<TDto>> Patch(TKey id, TPatch request, CancellationToken cancellationToken);
}
