using Galaxy.LocationApi.Data;
using Galaxy.LocationApi.Services;
using Galaxy.ServiceDefaults;

await GalaxyService.RunAsync<LocationDbContext>(args, "LocationApi", LocationDbContext.Schema, services =>
{
    services.AddScoped<ILocationService, LocationService>();
});
