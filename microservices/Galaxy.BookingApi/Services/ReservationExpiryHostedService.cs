using Galaxy.BookingApi.Reservations.Interfaces;
using Galaxy.BookingApi.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Trace;

namespace Galaxy.BookingApi.Reservations;

/// <summary>Hosts the reservation expiry worker for the lifetime of the application.</summary>
public sealed class ReservationExpiryHostedService(
    IServiceScopeFactory scopes,
    ILogger<ReservationExpiryHostedService> logger) : BackgroundService, IReservationExpiryHostedService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);


    /// <summary>
    /// This method is called when the IHostedService starts.The implementation should return a task that represents the lifetime of the long running operation(s) being performed.
    /// </summary>
    /// <param name="stoppingToken">Signals that the host is stopping and work should be cancelled.</param>
    /// <returns>A task representing the lifetime of the reservation expiry background operation.</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            // Run an expiry pass immediately and then on each five-second tick.
            using var timer = new PeriodicTimer(PollInterval);
            do
            {
                try
                {
                    // Each pass gets a scoped worker and DbContext.
                    await using var scope = scopes.CreateAsyncScope();
                    await scope.ServiceProvider.GetRequiredService<IReservationExpiryWorkerService>().ExpireReservationsAsync(stoppingToken);
                }
                // Log expected database failures and retry on a later tick.
                catch (SqlException exception)
                {
                    logger.LogError(exception, "Unable to process checkout database records; the operation will be retried.");
                }
                catch (DbUpdateException exception)
                {
                    logger.LogError(exception, "Unable to update checkout database records; the operation will be retried.");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        // Host shutdown is expected; cancellation from other causes is not suppressed here.
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }
}
