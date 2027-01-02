using Microsoft.AspNetCore.Mvc;

namespace Galaxy.ServiceDefaults.Writes.Controller;

public interface ICreateController<TDto, TCreate>
{
    Task<ActionResult<TDto>> Create(TCreate request, CancellationToken cancellationToken);
}
