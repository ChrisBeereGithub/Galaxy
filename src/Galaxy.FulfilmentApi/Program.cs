using Galaxy.FulfilmentApi.Data;
using Galaxy.FulfilmentApi.Services;
using Galaxy.ServiceDefaults;

await GalaxyService.RunAsync<FulfilmentDbContext>(args, "FulfilmentApi", FulfilmentDbContext.Schema, services =>
{
    services.AddScoped<IFulfilmentService, FulfilmentService>();
}, migrationHistorySchema: FulfilmentDbContext.MigrationHistorySchema);
