using Galaxy.BookingApi.Checkout;
using Galaxy.BookingApi.Checkout.Interfaces;
using Galaxy.BookingApi.Data;
using Galaxy.BookingApi.Reservations;
using Galaxy.BookingApi.Reservations.Interfaces;
using Galaxy.BookingApi.Services;
using Galaxy.BookingApi.Services.Interfaces;
using Galaxy.ServiceDefaults;
using Galaxy.ServiceDefaults.Events;
using Microsoft.AspNetCore.Diagnostics;

// RunAsync invokes the builder callback first, then registers BookingDbContext with AddDbContext
// using ConnectionStrings:Galaxy and the booking migration-history schema. The concrete context is
// scoped and can be constructor-injected without an interface or another registration here.
// It also configures the shared API infrastructure, invokes the services callback, builds the app,
// applies migrations and starts it.
await GalaxyService.RunAsync<BookingDbContext>(args, "BookingApi", BookingDbContext.Schema, services =>
{
    // Scoped application services share the BookingDbContext within each request.
    services.AddScoped<IBookingEntityService, BookingEntityService>();
    services.AddScoped<IReservationEntityService, ReservationEntityService>();
    services.AddScoped<ICheckoutPaymentEntityService, CheckoutPaymentEntityService>();
    services.AddScoped<IReservationDomainService, ReservationDomainService>();
    services.AddScoped<ICheckoutDomainService, CheckoutDomainService>();
    services.AddScoped<ICheckoutFulfillmentPolicyService, CheckoutFulfillmentPolicyService>();
    services.AddScoped<ICheckoutQueueService, CheckoutQueueService>();
    services.AddScoped<ICheckoutOutboxPublisherService, CheckoutOutboxPublisherService>();

    // Expose the same singleton through both interfaces: application code can request the managed
    // handler, while ASP.NET Core's exception-handling pipeline discovers it as IExceptionHandler.
    services.AddSingleton<IManagedBookingConflictHandlerService, ManagedBookingConflictHandlerService>();
    services.AddSingleton<IExceptionHandler>(provider => provider.GetRequiredService<IManagedBookingConflictHandlerService>());
}, builder =>
{
    if (builder.Environment.IsDevelopment())
    {
        // Each hosted service creates a scope for its worker and DbContext on each pass.
        builder.Services.AddScoped<IReservationExpiryWorkerService, ReservationExpiryWorkerService>();
        builder.Services.AddSingleton<IReservationExpiryHostedService, ReservationExpiryHostedService>();
        builder.Services.AddSingleton<ICheckoutOutboxHostedService, CheckoutOutboxHostedService>();
        builder.Services.AddHostedService(provider => provider.GetRequiredService<IReservationExpiryHostedService>());
        builder.Services.AddHostedService(provider => provider.GetRequiredService<ICheckoutOutboxHostedService>());
    }

    if (!string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("sbemulatorns")))
    {
        builder.AddAzureServiceBusClient("sbemulatorns");
        if (builder.Environment.IsDevelopment())
        {
            builder.Services.AddHttpClient();
            builder.Services.AddScoped<CapturedBookingEnricher>();
            builder.Services.AddScoped<PaymentCapturedOutboxPublisher>();
            builder.Services.AddHostedService<PaymentCapturedOutboxHostedService>();
        }
    }
    else if (builder.Environment.IsDevelopment())
    {
        builder.Services.AddHostedService<MissingServiceBusWarning>();
    }
});
