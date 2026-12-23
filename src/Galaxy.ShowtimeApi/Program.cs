using Galaxy.ServiceDefaults;
using Galaxy.ShowtimeApi.Data;

await GalaxyService.RunAsync<ShowtimeDbContext>(args, "ShowtimeApi", ShowtimeDbContext.Schema);
