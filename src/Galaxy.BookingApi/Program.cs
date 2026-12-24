using Galaxy.BookingApi.Bookings;
using Galaxy.BookingApi.Bookings.Contracts;
using Galaxy.BookingApi.Bookings.Interfaces;
using Galaxy.BookingApi.Bookings.Repositories;
using Galaxy.BookingApi.Checkout;
using Galaxy.BookingApi.Checkout.Interfaces;
using Galaxy.BookingApi.Data;
using Galaxy.BookingApi.Reservations;
using Galaxy.BookingApi.Reservations.Interfaces;
using Galaxy.ServiceDefaults;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;
using Microsoft.AspNetCore.Diagnostics;

// RunAsync invokes the builder callback first, then registers BookingDbContext with AddDbContext
// using ConnectionStrings:Galaxy and the booking migration-history schema. The concrete context is
// scoped and can be constructor-injected without an interface or another registration here.
// It also configures the shared API infrastructure, invokes the services callback, builds the app,
// applies migrations and starts it.
await GalaxyService.RunAsync<BookingDbContext>(args, "BookingApi", BookingDbContext.Schema, services =>
{
    // These mappings tell DI which implementation to construct when a consumer requests each
    // repository or application-service interface. Scoped instances are reused within a scope
    // (normally an HTTP request) and receive that scope's BookingDbContext.
    services.AddScoped<IReadRepository<int, BookingDto, BookingFilter>, BookingReadRepository>();
    services.AddScoped<IWriteRepository<int, BookingDto, BookingRequest, BookingRequest, BookingPatch>, BookingWriteRepository>();
    services.AddScoped<IBookingService, BookingService>();
    services.AddScoped<IReservationService, ReservationService>();
    services.AddScoped<ICheckoutService, CheckoutService>();
    services.AddScoped<ICheckoutQueue, CheckoutQueue>();
    services.AddScoped<ICheckoutOutboxPublisher, CheckoutOutboxPublisher>();

    // Expose the same singleton through both interfaces: application code can request the managed
    // handler, while ASP.NET Core's exception-handling pipeline discovers it as IExceptionHandler.
    services.AddSingleton<IManagedBookingConflictHandler, ManagedBookingConflictHandler>();
    services.AddSingleton<IExceptionHandler>(provider => provider.GetRequiredService<IManagedBookingConflictHandler>());
}, builder =>
{
    if (builder.Environment.IsDevelopment())
    {
        // Each hosted service creates a scope for its worker and DbContext on each pass.
        builder.Services.AddScoped<IReservationExpiryWorker, ReservationExpiryWorker>();
        builder.Services.AddSingleton<IReservationExpiryHostedService, ReservationExpiryHostedService>();
        builder.Services.AddSingleton<ICheckoutOutboxHostedService, CheckoutOutboxHostedService>();
        builder.Services.AddHostedService(provider => provider.GetRequiredService<IReservationExpiryHostedService>());
        builder.Services.AddHostedService(provider => provider.GetRequiredService<ICheckoutOutboxHostedService>());
    }

    if (!string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("sbemulatorns")))
    {
        builder.AddAzureServiceBusClient("sbemulatorns");
    }
});
