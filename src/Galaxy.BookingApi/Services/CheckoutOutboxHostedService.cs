using Galaxy.BookingApi.Checkout.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.BookingApi.Checkout;

/// <summary>Runs scoped outbox publication passes while the development application is running.</summary>
public sealed class CheckoutOutboxHostedService(IServiceScopeFactory scopes, ILogger<CheckoutOutboxHostedService> logger) : BackgroundService, ICheckoutOutboxHostedService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        try
        {
            do
            {
                try
                {
                    await using var scope = scopes.CreateAsyncScope();
                    await scope.ServiceProvider.GetRequiredService<ICheckoutOutboxPublisherService>().PublishDueAsync(stoppingToken);
                }
                catch (SqlException exception)
                {
                    logger.LogError(exception, "Checkout outbox database operation failed; another pass will retry.");
                }
                catch (DbUpdateException exception)
                {
                    logger.LogError(exception, "Checkout outbox update failed; another pass will retry.");
                }
                catch (InvalidOperationException exception) when (exception.InnerException is SqlException)
                {
                    logger.LogError(exception, "Checkout outbox database operation failed; another pass will retry.");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }
}
