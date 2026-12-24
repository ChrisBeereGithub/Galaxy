using System.Globalization;
using Azure.Messaging.ServiceBus;
using Galaxy.BookingApi.Services.Interfaces;

namespace Galaxy.BookingApi.Checkout;

/// <summary>Publishes and completes simulated checkout messages using a separate session per booking.</summary>
public sealed class CheckoutQueueService(ServiceBusClient? serviceBus = null) : ICheckoutQueueService
{
    private const string QueueName = "booking-checkout";

    /// <summary>Publishes an authorized checkout message directly to its booking session.</summary>
    public async Task PublishAsync(int bookingId, Guid messageId, CancellationToken cancellationToken)
    {
        var client = GetClient();
        await using var sender = client.CreateSender(QueueName);
        var message = new ServiceBusMessage(bookingId.ToString(CultureInfo.InvariantCulture))
        {
            MessageId = messageId.ToString("D"),
            SessionId = bookingId.ToString(CultureInfo.InvariantCulture),
            ContentType = "text/plain"
        };
        await sender.SendMessageAsync(message, cancellationToken);
    }

    /// <summary>Completes all messages for a booking after its capture has been recorded.</summary>
    public async Task CompleteAsync(int bookingId, CancellationToken cancellationToken)
    {
        var client = GetClient();
        await using var receiver = await AcceptSessionAsync(client, bookingId, cancellationToken);
        var completed = 0;
        while (true)
        {
            var messages = await receiver.ReceiveMessagesAsync(100, TimeSpan.FromSeconds(1), cancellationToken);
            if (messages.Count == 0) break;
            foreach (var message in messages)
            {
                await receiver.CompleteMessageAsync(message, cancellationToken);
                completed++;
            }
        }
        if (completed == 0)
        {
            throw new ServiceBusException("The published checkout message was not found; reconciliation is required.", ServiceBusFailureReason.GeneralError);
        }
    }

    private static async Task<ServiceBusSessionReceiver> AcceptSessionAsync(ServiceBusClient client, int bookingId, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        try
        {
            return await client.AcceptSessionAsync(QueueName, bookingId.ToString(CultureInfo.InvariantCulture), cancellationToken: timeout.Token);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ServiceBusException("The checkout queue session could not be acquired; retry or reconcile the booking.", ServiceBusFailureReason.ServiceTimeout, QueueName, exception);
        }
    }

    private ServiceBusClient GetClient() => serviceBus ?? throw new ServiceBusException("Service Bus is not configured.", ServiceBusFailureReason.ServiceCommunicationProblem);
}
