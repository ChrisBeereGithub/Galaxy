using Galaxy.BookingApi.Contracts;
using Galaxy.BookingApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Galaxy.BookingApi.Controllers;

[ApiController]
[Route("v1/reservations")]
[DevelopmentOnly]
public sealed class ReservationController(IReservationDomainService domain) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ReservationResponse>> Create(ReservationRequest request, CancellationToken cancellationToken)
    {
        var reservation = await domain.CreateAsync(request, cancellationToken);
        if (reservation is null)
            return Conflict(new ProblemDetails { Status = StatusCodes.Status409Conflict, Title = "Conflict", Detail = "The requested seats are unavailable." });

        return CreatedAtAction(nameof(BookingController.Get), "Booking", new { id = reservation.BookingId }, reservation);
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class DevelopmentOnlyAttribute : Attribute, IAsyncResourceFilter
{
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        if (!context.HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment())
        {
            context.Result = new NotFoundResult();
            return;
        }

        await next();
    }
}
