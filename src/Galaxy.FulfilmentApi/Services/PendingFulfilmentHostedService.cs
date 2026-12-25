using System.Text.Json;
using Galaxy.FulfilmentApi.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.FulfilmentApi.Services;

public sealed class PendingFulfilmentHostedService(IServiceScopeFactory scopes, ILogger<PendingFulfilmentHostedService> logger) : BackgroundService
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
                    var db = scope.ServiceProvider.GetRequiredService<FulfilmentDbContext>();
                    var ids = await db.Bookings.AsNoTracking()
                        .Where(b => b.BarcodeStubCompletedAt == null || b.EmailStubCompletedAt == null)
                        .OrderBy(b => b.ReceivedAt).Select(b => b.BookingId).Take(20).ToListAsync(stoppingToken);
                    var handler = scope.ServiceProvider.GetRequiredService<PaymentCapturedHandler>();
                    foreach (var id in ids)
                    {
                        try
                        {
                            await handler.ProcessStoredAsync(id, stoppingToken);
                        }
                        catch (Exception exception) when (exception is JsonException or InvalidDataException or InvalidOperationException)
                        {
                            logger.LogError(exception, "Unable to resume fulfilment for booking {BookingId}; it remains pending for reconciliation.", id);
                        }
                    }
                }
                catch (Exception exception) when (exception is SqlException or DbUpdateException || exception is InvalidOperationException { InnerException: SqlException })
                {
                    logger.LogError(exception, "Pending fulfilment database operation failed; another pass will retry.");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }
}
