using Microsoft.AspNetCore.Mvc;

namespace Galaxy.ServiceDefaults.Writes.Controller;

/// <summary>POST: creates a resource. Apply <c>[HttpPost]</c> and validation attributes on the implementing method.</summary>
public interface ICreateController<TDto, TCreate>
{
    Task<ActionResult<TDto>> Create(TCreate request, CancellationToken cancellationToken);
}
