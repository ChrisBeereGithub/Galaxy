using System.Data;
using Azure.Messaging.ServiceBus;
using Galaxy.BookingApi.Checkout.Interfaces;
using Galaxy.BookingApi.Data;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.BookingApi.Checkout;

/// <summary>Claims and publishes durable checkout outbox messages without holding a database transaction during broker calls.</summary>
public sealed class CheckoutOutboxPublisher(BookingDbContext db, ICheckoutQueue queue, ILogger<CheckoutOutboxPublisher> logger) : ICheckoutOutboxPublisher
{
    private static readonly TimeSpan LeaseDuration = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan SendTimeout = TimeSpan.FromSeconds(30);

    /// <summary>Processes a bounded batch of due messages; expired leases can be reclaimed by another instance.</summary>
    public async Task PublishDueAsync(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var candidates = await db.Set<CheckoutOutboxMessage>().AsNoTracking()
            .Where(m => m.Status == "PENDING" && m.NextAttemptAt <= now && (m.LeaseUntil == null || m.LeaseUntil <= now))
            .OrderBy(m => m.NextAttemptAt).ThenBy(m => m.BookingId)
            .Select(m => m.BookingId).Take(20).ToListAsync(cancellationToken);

        foreach (var bookingId in candidates)
        {
            await PublishAsync(bookingId, cancellationToken);
        }
    }

    /// <summary>Attempts to publish a due checkout, coordinating with other publishers through its lease.</summary>
    public async Task PublishAsync(int bookingId, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var leaseId = Guid.NewGuid();
        var claimed = await db.Set<CheckoutOutboxMessage>()
            .Where(m => m.BookingId == bookingId && m.Status == "PENDING" && m.NextAttemptAt <= now && (m.LeaseUntil == null || m.LeaseUntil <= now))
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.LeaseId, leaseId).SetProperty(m => m.LeaseUntil, now.Add(LeaseDuration)), cancellationToken);
        if (claimed == 0) return;

        var message = await db.Set<CheckoutOutboxMessage>().AsNoTracking().SingleAsync(m => m.BookingId == bookingId && m.LeaseId == leaseId, cancellationToken);
        if (!await IsEligibleAsync(bookingId, cancellationToken))
        {
            await CancelAsync(bookingId, leaseId, cancellationToken);
            return;
        }

        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(SendTimeout);
            await queue.PublishAsync(bookingId, message.MessageId, timeout.Token);
        }
        catch (ServiceBusException exception)
        {
            logger.LogWarning(exception, "Checkout outbox publication failed for booking {BookingId}; it will be retried.", bookingId);
            await RetryAsync(message, leaseId, exception.Reason.ToString(), cancellationToken);
            return;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("Checkout outbox publication timed out for booking {BookingId}; it will be retried.", bookingId);
            await RetryAsync(message, leaseId, "Send timed out", cancellationToken);
            return;
        }
        catch (TimeoutException exception)
        {
            logger.LogWarning(exception, "Checkout outbox publication timed out for booking {BookingId}; it will be retried.", bookingId);
            await RetryAsync(message, leaseId, "Send timed out", cancellationToken);
            return;
        }

        await MarkPublishedAsync(bookingId, leaseId, cancellationToken);
    }

    private async Task<bool> IsEligibleAsync(int bookingId, CancellationToken cancellationToken)
    {
        var payment = await db.CheckoutPayments.AsNoTracking().SingleAsync(p => p.BookingId == bookingId, cancellationToken);
        var reservation = await db.CheckoutReservations.AsNoTracking().SingleAsync(r => r.BookingId == bookingId, cancellationToken);
        var booking = await db.Bookings.AsNoTracking().Include(b => b.SeatBookings).SingleAsync(b => b.BookingId == bookingId, cancellationToken);
        var seats = await db.CheckoutReservationSeats.AsNoTracking().Where(s => s.BookingId == bookingId).ToListAsync(cancellationToken);
        return (payment.Status is "AUTHORIZED" or "CAPTURE_PENDING" or "READY_FOR_CAPTURE") &&
            CheckoutService.CanFulfill(booking, reservation, seats, DateTime.UtcNow);
    }

    private async Task CancelAsync(int bookingId, Guid leaseId, CancellationToken cancellationToken)
    {
        var updated = await db.Set<CheckoutOutboxMessage>().Where(m => m.BookingId == bookingId && m.Status == "PENDING" && m.LeaseId == leaseId)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.Status, "CANCELLED").SetProperty(m => m.LeaseId, (Guid?)null).SetProperty(m => m.LeaseUntil, (DateTime?)null), cancellationToken);
        if (updated != 0) logger.LogWarning("Cancelled checkout outbox publication for booking {BookingId}; the authorization or reservation is no longer eligible.", bookingId);
    }

    private async Task RetryAsync(CheckoutOutboxMessage message, Guid leaseId, string error, CancellationToken cancellationToken)
    {
        var attempt = message.AttemptCount + 1;
        var delay = TimeSpan.FromSeconds(Math.Min(60, Math.Pow(2, Math.Min(attempt, 6))));
        var next = DateTime.UtcNow.Add(delay);
        await db.Set<CheckoutOutboxMessage>().Where(m => m.BookingId == message.BookingId && m.Status == "PENDING" && m.LeaseId == leaseId)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.AttemptCount, attempt).SetProperty(m => m.NextAttemptAt, next)
                .SetProperty(m => m.LastError, error).SetProperty(m => m.LeaseId, (Guid?)null).SetProperty(m => m.LeaseUntil, (DateTime?)null), cancellationToken);
    }

    private async Task MarkPublishedAsync(int bookingId, Guid leaseId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var message = await db.Set<CheckoutOutboxMessage>().SingleOrDefaultAsync(m => m.BookingId == bookingId && m.Status == "PENDING" && m.LeaseId == leaseId, cancellationToken);
        if (message is null)
        {
            logger.LogWarning("Checkout outbox lease was lost after sending booking {BookingId}; a duplicate may have been published.", bookingId);
            return;
        }
        var payment = await db.CheckoutPayments.SingleAsync(p => p.BookingId == bookingId, cancellationToken);
        var now = DateTime.UtcNow;
        message.Status = "PUBLISHED";
        message.PublishedAt = now;
        message.LeaseId = null;
        message.LeaseUntil = null;
        message.LastError = null;
        payment.QueuePublishedAt = now;
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        db.ChangeTracker.Clear();
    }
}
