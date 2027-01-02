using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Galaxy.ServiceDefaults.Events;

public sealed class MissingServiceBusWarning(ILogger<MissingServiceBusWarning> logger) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogWarning("Service Bus is not configured; captured-payment messaging is disabled until ConnectionStrings:sbemulatorns is supplied and the service is restarted.");
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
