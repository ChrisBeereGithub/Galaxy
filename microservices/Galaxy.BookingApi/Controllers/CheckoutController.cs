using Azure.Messaging.ServiceBus;
using Galaxy.BookingApi.Checkout.Interfaces;
using Galaxy.BookingApi.Services;
using Galaxy.BookingApi.Constants;
using Galaxy.BookingApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.BookingApi.Controllers;

public sealed record SimulatedCheckoutRequest(string Outcome = "success");

[ApiController]
[Route("v1/bookings/{bookingId:guid}/checkout")]
public sealed class CheckoutController(ICheckoutPaymentEntityService checkoutPayment, ICheckoutDomainService domain, ICheckoutOutboxPublisherService publisher, IWebHostEnvironment environment, ILogger<CheckoutController> logger) : ControllerBase
{
    /// <summary>Gets the current simulated checkout payment status and amount for a booking.</summary>
    /// <param name="bookingId">The booking associated with the payment.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The checkout result, or 404 if no payment exists or the application is not in Development.</returns>
    [HttpGet]
    public async Task<ActionResult<CheckoutResult>> Get(Guid bookingId, CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment()) return NotFound();
        var result = await checkoutPayment.GetAsync(bookingId, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>Creates a simulated payment authorization for a fulfillable reservation or returns its existing payment.</summary>
    /// <param name="bookingId">The booking associated with the reservation.</param>
    /// <param name="request">The simulated outcome: <c>success</c> or <c>authorization_declined</c>.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>
    /// The payment result with 202 for an authorized payment or 200 for another existing or declined result;
    /// 400 for an invalid outcome, 409 if checkout is unavailable, or 404 outside Development.
    /// </returns>
    /// <remarks>Authorization does not capture payment. Queue publication is attempted immediately and retried in the background if needed.</remarks>
    [HttpPost]
    public async Task<ActionResult<CheckoutResult>> Authorize(Guid bookingId, SimulatedCheckoutRequest request, CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment()) return NotFound();
        if (request.Outcome is not ("success" or "authorization_declined"))
        {
            return BadRequest(new ProblemDetails { Title = "Invalid simulated outcome", Detail = "Use success or authorization_declined.", Status = 400 });
        }

        var (result, error) = await domain.AuthorizeAsync(bookingId, request.Outcome, cancellationToken);
        if (result is null)
        {
            return Conflict(new ProblemDetails { Title = "Checkout unavailable", Detail = error, Status = 409 });
        }

        if (result.Status is PaymentStatus.Authorized or PaymentStatus.CapturePending or PaymentStatus.ReadyForCapture)
        {
            await publisher.PublishAsync(bookingId, cancellationToken);
        }

        return result.Status is PaymentStatus.Authorized or PaymentStatus.CapturePending or PaymentStatus.ReadyForCapture
            ? AcceptedAtAction(nameof(Get), new { bookingId }, result)
            : Ok(result);
    }

    /// <summary>Checks whether an authorized booking is currently ready for an external payment capture.</summary>
    /// <param name="bookingId">The booking whose checkout readiness is requested.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The payment status, readiness and reservation expiry, or 404 if checkout is missing or outside Development.</returns>
    /// <remarks>
    /// Readiness requires a queued, authorized payment and a currently fulfillable reservation. It is a
    /// point-in-time result and does not guarantee that the reservation will remain valid during capture.
    /// </remarks>
    [HttpGet("readiness")]
    public async Task<ActionResult<CheckoutReadiness>> GetReadiness(Guid bookingId, CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment()) return NotFound();
        var result = await domain.GetReadinessAsync(bookingId, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>Records a simulated successful capture confirmation and finalizes an eligible booking.</summary>
    /// <param name="bookingId">The booking associated with the captured payment.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The resulting payment status, 409 if no checkout payment exists, 503 if queue completion fails, or 404 outside Development.</returns>
    /// <remarks>
    /// A ready, still-fulfillable booking and its seats are confirmed; otherwise the payment is marked
    /// <c>CAPTURE_REVIEW</c> for reconciliation. Capture is committed before the queued message is completed;
    /// on a 503, retry confirmation because capture may already be recorded. Repeated confirmations return
    /// the existing captured or review result. This simulation does not authenticate or verify a payment provider webhook.
    /// </remarks>
    [HttpPost("capture-confirmation")]
    public async Task<ActionResult<CheckoutResult>> ConfirmCapture(Guid bookingId, CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment()) return NotFound();
        try
        {
            var (result, error) = await domain.ConfirmCaptureAsync(bookingId, cancellationToken);
            if (result is null)
            {
                return Conflict(new ProblemDetails { Title = "Capture confirmation unavailable", Detail = error, Status = 409 });
            }
            return Ok(result);
        }
        catch (ServiceBusException exception)
        {
            logger.LogError(exception, "Unable to complete checkout queue messages for booking {BookingId}.", bookingId);
            return Problem("Capture may already be recorded, but queue completion failed. Retry this confirmation.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}
