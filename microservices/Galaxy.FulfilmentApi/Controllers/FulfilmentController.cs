using Galaxy.FulfilmentApi.Contracts;
using Galaxy.FulfilmentApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.FulfilmentApi.Controllers;

/// <summary>Provides development-only operations for fulfilment.</summary>
[ApiController]
[Route("v1/fulfilment")]
public sealed class FulfilmentController(
    IFulfilmentService service,
    IWebHostEnvironment environment) : ControllerBase
{
    /// <summary>Sends a plain-text email to an existing customer through the configured SMTP server.</summary>
    /// <returns>204 when accepted by the SMTP server, 400 for an invalid request, 503 on SMTP failure, or 404 if the customer is missing or outside Development.</returns>
    /// <remarks>SMTP acceptance does not guarantee delivery. A failed or interrupted request may still have sent the message.</remarks>
    [HttpPost("email")]
    [RequestSizeLimit(262144)]
    public async Task<IActionResult> SendEmail(SendEmailRequest request, CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment()) return NotFound();

        var result = await service.SendEmailAsync(request.CustomerId, request.Subject, request.Body, cancellationToken);
        return result switch
        {
            EmailSubmissionResult.Sent => NoContent(),
            EmailSubmissionResult.CustomerNotFound => NotFound(),
            EmailSubmissionResult.SmtpFailure => Problem("Email submission failed; the server may have accepted the message. Check before retrying.", statusCode: StatusCodes.Status503ServiceUnavailable),
            EmailSubmissionResult.TimedOut => Problem("Email submission timed out; the server may have accepted the message. Check before retrying.", statusCode: StatusCodes.Status503ServiceUnavailable),
            _ => throw new InvalidOperationException("Unknown email submission result.")
        };
    }
}
