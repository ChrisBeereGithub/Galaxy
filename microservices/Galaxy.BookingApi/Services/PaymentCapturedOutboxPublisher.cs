using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Galaxy.BookingApi.Data;
using Galaxy.ServiceDefaults.Events;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.BookingApi.Services;

public sealed class PaymentCapturedOutboxPublisher(BookingDbContext db, ServiceBusClient serviceBus, CapturedBookingEnricher enricher, ILogger<PaymentCapturedOutboxPublisher> logger)
{
    public async Task PublishDueAsync(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var ids = await db.PaymentCapturedOutboxMessages.AsNoTracking()
            .Where(m => m.PublishedAt == null && m.NextAttemptAt <= now && (m.LeaseUntil == null || m.LeaseUntil <= now))
            .OrderBy(m => m.NextAttemptAt).ThenBy(m => m.CreatedAt)
            .Select(m => m.EventId).Take(20).ToListAsync(cancellationToken);

        foreach (var id in ids)
            await PublishAsync(id, cancellationToken);
    }

    private async Task PublishAsync(Guid eventId, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var leaseId = Guid.NewGuid();
        var claimed = await db.PaymentCapturedOutboxMessages
            .Where(m => m.EventId == eventId && m.PublishedAt == null && m.NextAttemptAt <= now && (m.LeaseUntil == null || m.LeaseUntil <= now))
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.LeaseId, leaseId).SetProperty(m => m.LeaseUntil, now.AddMinutes(2)), cancellationToken);
        if (claimed == 0) return;

        var entry = await db.PaymentCapturedOutboxMessages.AsNoTracking().SingleAsync(m => m.EventId == eventId && m.LeaseId == leaseId, cancellationToken);
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(30));
            var payload = entry.Payload;
            if (!entry.IsEnriched)
            {
                var draft = JsonSerializer.Deserialize<CapturedBookingDraft>(payload)
                    ?? throw new InvalidDataException("The captured booking draft is empty.");
                if (draft.EventId != eventId || draft.BookingId != entry.BookingId)
                    throw new InvalidDataException("The captured booking draft identity does not match the outbox entry.");
                payload = JsonSerializer.Serialize(await enricher.CreateAsync(draft, timeout.Token));
                var saved = await db.PaymentCapturedOutboxMessages.Where(m => m.EventId == eventId && m.PublishedAt == null && m.LeaseId == leaseId && !m.IsEnriched)
                    .ExecuteUpdateAsync(s => s.SetProperty(m => m.Payload, payload).SetProperty(m => m.IsEnriched, true), cancellationToken);
                if (saved == 0)
                {
                    logger.LogWarning("Payment-captured outbox lease was lost before enrichment for event {EventId}.", eventId);
                    return;
                }
            }
            await using var sender = serviceBus.CreateSender(PaymentCapturedMessaging.Topic);
            var message = new ServiceBusMessage(payload)
            {
                MessageId = eventId.ToString("D"),
                Subject = PaymentCapturedMessaging.Subject,
                ContentType = "application/json"
            };
            await sender.SendMessageAsync(message, timeout.Token);
        }
        catch (Exception exception) when (exception is ServiceBusException or TimeoutException or HttpRequestException or JsonException or InvalidDataException || exception is OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(exception, "Payment-captured event publication failed for booking {BookingId}; it will be retried.", entry.BookingId);
            var attempts = entry.AttemptCount + 1;
            var next = DateTime.UtcNow.AddSeconds(Math.Min(60, Math.Pow(2, Math.Min(attempts, 6))));
            await db.PaymentCapturedOutboxMessages.Where(m => m.EventId == eventId && m.PublishedAt == null && m.LeaseId == leaseId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.AttemptCount, attempts).SetProperty(m => m.NextAttemptAt, next)
                    .SetProperty(m => m.LastError, exception is ServiceBusException bus ? bus.Reason.ToString() : exception.GetType().Name)
                    .SetProperty(m => m.LeaseId, (Guid?)null).SetProperty(m => m.LeaseUntil, (DateTime?)null), cancellationToken);
            return;
        }

        var updated = await db.PaymentCapturedOutboxMessages.Where(m => m.EventId == eventId && m.PublishedAt == null && m.LeaseId == leaseId)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.PublishedAt, DateTime.UtcNow).SetProperty(m => m.LastError, (string?)null)
                .SetProperty(m => m.LeaseId, (Guid?)null).SetProperty(m => m.LeaseUntil, (DateTime?)null), cancellationToken);
        if (updated == 0)
            logger.LogWarning("Payment-captured outbox lease was lost after sending event {EventId}; a duplicate may be published.", eventId);
    }
}
