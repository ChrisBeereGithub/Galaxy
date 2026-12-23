using Galaxy.LocationApi.Data;
using Galaxy.ServiceDefaults;

await GalaxyService.RunAsync<LocationDbContext>(args, "LocationApi", LocationDbContext.Schema);
