using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.BookingApi.Services;

public sealed class PaymentCapturedOutboxHostedService(IServiceScopeFactory scopes, ILogger<PaymentCapturedOutboxHostedService> logger) : BackgroundService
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
                    await scope.ServiceProvider.GetRequiredService<PaymentCapturedOutboxPublisher>().PublishDueAsync(stoppingToken);
                }
                catch (Exception exception) when (exception is SqlException or DbUpdateException || exception is InvalidOperationException { InnerException: SqlException })
                {
                    logger.LogError(exception, "Payment-captured outbox database operation failed; another pass will retry.");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }
}
