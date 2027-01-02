using System.Data;
using System.Text.Json;
using Galaxy.FulfilmentApi.Data;
using Galaxy.ServiceDefaults.Events;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.FulfilmentApi.Services;

public sealed class PaymentCapturedHandler(FulfilmentDbContext db, ILogger<PaymentCapturedHandler> logger)
{
    public async Task HandleAsync(PaymentCapturedEvent captured, string payload, CancellationToken cancellationToken)
    {
        if (captured.BookingReference is not { Length: >= 8 and <= 12 } || string.IsNullOrWhiteSpace(captured.BookingReference))
            throw new InvalidDataException("The captured booking reference must contain between 8 and 12 characters.");

        await using (var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken))
        {
            var existing = await LockedBookingAsync(captured.BookingId, cancellationToken);
            if (existing is null)
            {
                db.Bookings.Add(new Booking
                {
                    BookingId = captured.BookingId,
                    EventId = captured.EventId,
                    BookingReference = captured.BookingReference,
                    Payload = payload,
                    ReceivedAt = DateTime.UtcNow
                });
                await db.SaveChangesAsync(cancellationToken);
            }
            else if (existing.EventId != captured.EventId || existing.Payload != payload || existing.BookingReference != captured.BookingReference)
            {
                throw new InvalidDataException("The booking already has a different captured event.");
            }
            await transaction.CommitAsync(cancellationToken);
        }

        await ProcessStoredAsync(captured.BookingId, cancellationToken);
    }

    public async Task ProcessStoredAsync(Guid bookingId, CancellationToken cancellationToken)
    {
        await ProcessStepAsync(bookingId, barcode: true, cancellationToken);
        await ProcessStepAsync(bookingId, barcode: false, cancellationToken);
    }

    private async Task ProcessStepAsync(Guid bookingId, bool barcode, CancellationToken cancellationToken)
    {
        db.ChangeTracker.Clear();
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var booking = await LockedBookingAsync(bookingId, cancellationToken)
            ?? throw new InvalidOperationException("The persisted fulfilment booking could not be read back.");
        var captured = JsonSerializer.Deserialize<PaymentCapturedEvent>(booking.Payload)
            ?? throw new InvalidDataException("The persisted fulfilment payload is invalid.");
        if (barcode && booking.BarcodeStubCompletedAt is null)
        {
            await FetchBarcodeStubAsync(captured, cancellationToken);
            booking.BarcodeStubCompletedAt = DateTime.UtcNow;
        }
        if (!barcode && booking.EmailStubCompletedAt is null)
        {
            if (booking.BarcodeStubCompletedAt is null)
                throw new InvalidOperationException("The barcode step must complete before the email step.");
            await SendEmailStubAsync(captured, cancellationToken);
            booking.EmailStubCompletedAt = DateTime.UtcNow;
        }
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private Task<Booking?> LockedBookingAsync(Guid bookingId, CancellationToken cancellationToken) =>
        db.Bookings.FromSqlInterpolated($"SELECT * FROM [fulfilment].[Booking] WITH (UPDLOCK, HOLDLOCK) WHERE [BookingId] = {bookingId}")
            .SingleOrDefaultAsync(cancellationToken);

    private Task FetchBarcodeStubAsync(PaymentCapturedEvent captured, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        logger.LogInformation("Simulated barcode fetch succeeded for booking {BookingId}; no barcode was generated.", captured.BookingId);
        return Task.CompletedTask;
    }

    private Task SendEmailStubAsync(PaymentCapturedEvent captured, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        logger.LogInformation("Simulated email send succeeded for booking {BookingId}; no email was sent.", captured.BookingId);
        return Task.CompletedTask;
    }
}
