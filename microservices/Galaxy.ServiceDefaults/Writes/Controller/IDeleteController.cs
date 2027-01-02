using Microsoft.AspNetCore.Mvc;

namespace Galaxy.ServiceDefaults.Writes.Controller;

public interface IDeleteController<TKey>
{
    Task<IActionResult> Delete(TKey id, CancellationToken cancellationToken);
}
