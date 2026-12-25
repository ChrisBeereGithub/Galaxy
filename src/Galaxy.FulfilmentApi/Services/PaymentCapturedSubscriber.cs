using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Galaxy.ServiceDefaults.Events;

namespace Galaxy.FulfilmentApi.Services;

public sealed class PaymentCapturedSubscriber(ServiceBusClient client, IServiceScopeFactory scopes, ILogger<PaymentCapturedSubscriber> logger) : IHostedService, IAsyncDisposable
{
    private ServiceBusProcessor? processor;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        processor = client.CreateProcessor(PaymentCapturedMessaging.Topic, PaymentCapturedMessaging.FulfilmentSubscription,
            new ServiceBusProcessorOptions
            {
                ReceiveMode = ServiceBusReceiveMode.PeekLock,
                AutoCompleteMessages = false,
                MaxConcurrentCalls = 1,
                MaxAutoLockRenewalDuration = TimeSpan.FromMinutes(5)
            });
        processor.ProcessMessageAsync += ProcessMessageAsync;
        processor.ProcessErrorAsync += ProcessErrorAsync;
        await processor.StartProcessingAsync(cancellationToken);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (processor is not null) await processor.StopProcessingAsync(cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (processor is not null) await processor.DisposeAsync();
    }

    private async Task ProcessMessageAsync(ProcessMessageEventArgs args)
    {
        var payload = args.Message.Body.ToString();
        PaymentCapturedEvent? captured;
        try
        {
            captured = JsonSerializer.Deserialize<PaymentCapturedEvent>(payload);
        }
        catch (JsonException exception)
        {
            logger.LogWarning(exception, "Invalid payment-captured JSON received; dead-lettering message {MessageId}.", args.Message.MessageId);
            await args.DeadLetterMessageAsync(args.Message, "InvalidPayload", "Invalid JSON payload.", args.CancellationToken);
            return;
        }

        if (captured is null || captured.EventId == Guid.Empty || captured.PaymentId == Guid.Empty || captured.BookingId == Guid.Empty ||
            string.IsNullOrWhiteSpace(captured.CustomerEmail) || string.IsNullOrWhiteSpace(captured.FilmTitle) ||
            string.IsNullOrWhiteSpace(captured.CinemaName) || string.IsNullOrWhiteSpace(captured.ScreenName) ||
            string.IsNullOrWhiteSpace(captured.LocationName) || string.IsNullOrWhiteSpace(captured.CountryCode) || string.IsNullOrWhiteSpace(captured.TimeZoneId) ||
            string.IsNullOrWhiteSpace(captured.Format) || string.IsNullOrWhiteSpace(captured.AudioLanguage) ||
            captured.CapturedAtUtc == default || captured.BookingCreatedAtUtc == default || captured.ShowtimeStartUtc == default || captured.ShowtimeEndUtc <= captured.ShowtimeStartUtc ||
            captured.BookingReference is not { Length: >= 8 and <= 12 } || string.IsNullOrWhiteSpace(captured.BookingReference) ||
            string.IsNullOrWhiteSpace(captured.Currency) || captured.Seats is not { Count: > 0 } ||
            captured.Seats.Any(s => s is null || string.IsNullOrWhiteSpace(s.SeatId) || string.IsNullOrWhiteSpace(s.TicketCategory)) ||
            args.Message.MessageId != captured.EventId.ToString("D") || args.Message.Subject != PaymentCapturedMessaging.Subject)
        {
            logger.LogWarning("Invalid payment-captured event received; dead-lettering message {MessageId}.", args.Message.MessageId);
            await args.DeadLetterMessageAsync(args.Message, "InvalidPayload", "Invalid event fields or message identity.", args.CancellationToken);
            return;
        }

        try
        {
            await using var scope = scopes.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<PaymentCapturedHandler>().HandleAsync(captured, payload, args.CancellationToken);
        }
        catch (InvalidDataException exception)
        {
            logger.LogError(exception, "Conflicting captured event for booking {BookingId}; dead-lettering message {MessageId}.", captured.BookingId, args.Message.MessageId);
            await args.DeadLetterMessageAsync(args.Message, "ConflictingEvent", "A different event is already stored for this booking.", args.CancellationToken);
            return;
        }

        await args.CompleteMessageAsync(args.Message, args.CancellationToken);
    }

    private Task ProcessErrorAsync(ProcessErrorEventArgs args)
    {
        logger.LogError(args.Exception, "Payment-captured subscription error in {ErrorSource} for {EntityPath}.", args.ErrorSource, args.EntityPath);
        return Task.CompletedTask;
    }
}
