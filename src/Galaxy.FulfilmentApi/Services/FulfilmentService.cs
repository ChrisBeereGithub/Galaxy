using System.Linq.Expressions;
using System.Net;
using System.Net.Mail;
using Galaxy.FulfilmentApi.Contracts;
using Galaxy.FulfilmentApi.Data;
using Galaxy.ServiceDefaults.Reads;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.FulfilmentApi.Services;

/// <summary>Coordinates customer operations and provides the controller-facing application API.</summary>
public sealed class FulfilmentService(FulfilmentDbContext db, IConfiguration configuration, ILogger<FulfilmentService> logger) : IFulfilmentService
{
    private static readonly Expression<Func<Customer, CustomerDto>> CustomerProjection = e =>
        new CustomerDto(e.CustomerId, e.Email, e.FullName, e.PhoneNumber, e.IsGuest, e.CreatedAt, e.UpdatedAt);

    /// <summary>Gets a page of customers.</summary>
    public async Task<PagedResult<CustomerDto>> ListCustomersAsync(CustomerFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.Customers.AsNoTracking();
        if (filter.Email is { } email)
        {
            var normalized = email.Trim().ToUpperInvariant();
            query = query.Where(e => e.NormalizedEmail == normalized);
        }
        if (filter.IsGuest is { } isGuest) query = query.Where(e => e.IsGuest == isGuest);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(e => e.CustomerId).Skip((page - 1) * pageSize).Take(pageSize).Select(CustomerProjection).ToListAsync(cancellationToken);
        return new PagedResult<CustomerDto>(items, page, pageSize, total);
    }

    /// <summary>Gets customers matching the supplied identifiers.</summary>
    public async Task<IReadOnlyList<CustomerDto>> GetCustomersAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.Customers.AsNoTracking().Where(e => keys.Contains(e.CustomerId)).OrderBy(e => e.CustomerId).Select(CustomerProjection).ToListAsync(cancellationToken);
    }

    /// <summary>Gets a customer by identifier.</summary>
    public Task<CustomerDto?> GetCustomerAsync(Guid id, CancellationToken cancellationToken) =>
        db.Customers.AsNoTracking().Where(e => e.CustomerId == id).Select(CustomerProjection).SingleOrDefaultAsync(cancellationToken);

    /// <summary>Creates a customer.</summary>
    public async Task<CustomerDto> CreateCustomerAsync(CustomerRequest request, CancellationToken cancellationToken)
    {
        var entity = new Customer();
        ApplyCustomerUpdate(entity, request);
        db.Customers.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetCustomerAsync(entity.CustomerId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }

    /// <summary>Replaces a customer.</summary>
    public async Task<CustomerDto?> UpdateCustomerAsync(Guid id, CustomerRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Customers.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        ApplyCustomerUpdate(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetCustomerAsync(id, cancellationToken);
    }

    /// <summary>Patches a customer.</summary>
    public async Task<CustomerDto?> PatchCustomerAsync(Guid id, CustomerPatch patch, CancellationToken cancellationToken)
    {
        var entity = await db.Customers.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        entity.Email = patch.Email ?? entity.Email;
        entity.FullName = patch.FullName ?? entity.FullName;
        entity.PhoneNumber = patch.PhoneNumber ?? entity.PhoneNumber;
        entity.IsGuest = patch.IsGuest ?? entity.IsGuest;
        entity.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return await GetCustomerAsync(id, cancellationToken);
    }

    /// <summary>Deletes a customer.</summary>
    public async Task<bool> DeleteCustomerAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await db.Customers.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.Customers.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>Sends a plain-text email to a customer through the configured SMTP server.</summary>
    public async Task<EmailSubmissionResult> SendEmailAsync(Guid customerId, string subject, string body, CancellationToken cancellationToken)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer ID must not be empty.", nameof(customerId));
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);
        ArgumentNullException.ThrowIfNull(body);

        var customer = await GetCustomerAsync(customerId, cancellationToken);
        if (customer is null) return EmailSubmissionResult.CustomerNotFound;

        var host = configuration["Smtp:Host"];
        var from = configuration["Smtp:From"];
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
            throw new InvalidOperationException("Smtp:Host and Smtp:From must be configured before sending email.");

        var port = configuration.GetValue<int?>("Smtp:Port") ?? 587;
        var enableSsl = configuration.GetValue<bool?>("Smtp:EnableSsl") ?? true;
        var timeoutSeconds = configuration.GetValue<int?>("Smtp:TimeoutSeconds") ?? 30;
        var username = configuration["Smtp:Username"];
        var password = configuration["Smtp:Password"];
        if (port is < 1 or > 65535 || timeoutSeconds is < 1 or > 3600)
            throw new InvalidOperationException("Smtp:Port must be between 1 and 65535 and Smtp:TimeoutSeconds must be between 1 and 3600.");
        if (string.IsNullOrWhiteSpace(username) != string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Smtp:Username and Smtp:Password must both be configured for SMTP authentication.");
        if (!enableSsl && !string.IsNullOrWhiteSpace(username))
            throw new InvalidOperationException("SMTP authentication requires TLS. Enable Smtp:EnableSsl.");

        using var message = new MailMessage(new MailAddress(from), new MailAddress(customer.Email))
        {
            Subject = subject,
            Body = body
        };
        using var client = new SmtpClient(host, port) { EnableSsl = enableSsl };
        if (!string.IsNullOrWhiteSpace(username))
            client.Credentials = new NetworkCredential(username, password);

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));
        try
        {
            await client.SendMailAsync(message, timeout.Token);
            return EmailSubmissionResult.Sent;
        }
        catch (SmtpException exception)
        {
            logger.LogError(exception, "SMTP email submission failed.");
            return EmailSubmissionResult.SmtpFailure;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("SMTP email submission timed out.");
            return EmailSubmissionResult.TimedOut;
        }
    }

    private static void ApplyCustomerUpdate(Customer entity, CustomerRequest request)
    {
        entity.Email = request.Email;
        entity.FullName = request.FullName;
        entity.PhoneNumber = request.PhoneNumber;
        entity.IsGuest = request.IsGuest;
        entity.UpdatedAt = DateTime.UtcNow;
    }
}
