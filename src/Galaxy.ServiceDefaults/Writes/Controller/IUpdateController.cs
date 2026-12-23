using Microsoft.AspNetCore.Mvc;

namespace Galaxy.ServiceDefaults.Writes.Controller;

/// <summary>PUT: replaces a resource. Apply <c>[HttpPut("{id}")]</c> and validation attributes on the implementing method.</summary>
public interface IUpdateController<TKey, TDto, TUpdate>
{
    Task<ActionResult<TDto>> Update(TKey id, TUpdate request, CancellationToken cancellationToken);
}
