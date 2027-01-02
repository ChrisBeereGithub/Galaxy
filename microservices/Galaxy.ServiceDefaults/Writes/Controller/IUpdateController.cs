using Microsoft.AspNetCore.Mvc;

namespace Galaxy.ServiceDefaults.Writes.Controller;

public interface IUpdateController<TKey, TDto, TUpdate>
{
    Task<ActionResult<TDto>> Update(TKey id, TUpdate request, CancellationToken cancellationToken);
}
