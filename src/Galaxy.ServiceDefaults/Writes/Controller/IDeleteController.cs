using Microsoft.AspNetCore.Mvc;

namespace Galaxy.ServiceDefaults.Writes.Controller;

/// <summary>DELETE: removes a resource. Apply <c>[HttpDelete("{id}")]</c> on the implementing method.</summary>
public interface IDeleteController<TKey>
{
    Task<IActionResult> Delete(TKey id, CancellationToken cancellationToken);
}
