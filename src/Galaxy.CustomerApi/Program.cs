using Galaxy.CustomerApi.Data;
using Galaxy.ServiceDefaults;

await GalaxyService.RunAsync<CustomerDbContext>(args, "CustomerApi", CustomerDbContext.Schema);
