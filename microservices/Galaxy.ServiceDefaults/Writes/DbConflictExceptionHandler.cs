using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.ServiceDefaults.Writes;

/// <summary>
/// Turns SQL Server unique-key (2601, 2627) and foreign-key/check (547) violations into a 409 problem response, so duplicate
/// or still-referenced rows are reported as conflicts instead of server errors. The SQL error text is deliberately not exposed.
/// </summary>
public sealed class DbConflictExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 or 547 } })
        {
            return false;
        }

        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails =
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Conflict",
                Detail = "The request conflicts with existing data: a value is duplicated or related rows still reference this resource.",
            },
        });
    }
}
