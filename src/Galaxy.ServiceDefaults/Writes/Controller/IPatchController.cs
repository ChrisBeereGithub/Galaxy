using Microsoft.AspNetCore.Mvc;

namespace Galaxy.ServiceDefaults.Writes.Controller;

/// <summary>PATCH: partially updates a resource. Apply <c>[HttpPatch("{id}")]</c> and validation attributes on the implementing method.</summary>
public interface IPatchController<TKey, TDto, TPatch>
{
    Task<ActionResult<TDto>> Patch(TKey id, TPatch request, CancellationToken cancellationToken);
}
