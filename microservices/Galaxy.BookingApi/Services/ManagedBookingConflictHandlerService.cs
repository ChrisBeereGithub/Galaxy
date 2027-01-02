using Galaxy.BookingApi.Services.Interfaces;
using Microsoft.AspNetCore.Diagnostics;

namespace Galaxy.BookingApi.Services;

public sealed class ManagedBookingConflictException : Exception;

public sealed class ManagedBookingConflictHandlerService(IProblemDetailsService problemDetails) : IManagedBookingConflictHandlerService
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not ManagedBookingConflictException)
        {
            return false;
        }

        context.Response.StatusCode = StatusCodes.Status409Conflict;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails =
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Conflict",
                Detail = "Bookings created by the reservation flow cannot be modified through the generic booking endpoints."
            }
        });
    }
}
