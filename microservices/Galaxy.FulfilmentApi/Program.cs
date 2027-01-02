using Galaxy.FulfilmentApi.Data;
using Galaxy.FulfilmentApi.Services;
using Galaxy.ServiceDefaults;
using Galaxy.ServiceDefaults.Events;

await GalaxyService.RunAsync<FulfilmentDbContext>(args, "FulfilmentApi", FulfilmentDbContext.Schema, services =>
{
    services.AddScoped<IFulfilmentService, FulfilmentService>();
    services.AddScoped<PaymentCapturedHandler>();
}, builder =>
{
    if (builder.Environment.IsDevelopment())
    {
        builder.Services.AddHostedService<PendingFulfilmentHostedService>();
        if (!string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("sbemulatorns")))
        {
            builder.AddAzureServiceBusClient("sbemulatorns");
            builder.Services.AddHostedService<PaymentCapturedSubscriber>();
        }
        else
        {
            builder.Services.AddHostedService<MissingServiceBusWarning>();
        }
    }
}, migrationHistorySchema: FulfilmentDbContext.MigrationHistorySchema);
