using Galaxy.ServiceDefaults;
using Galaxy.ShowtimeApi.Data;
using Galaxy.ShowtimeApi.Services;

await GalaxyService.RunAsync<ShowtimeDbContext>(args, "ShowtimeApi", ShowtimeDbContext.Schema, services =>
{
    services.AddScoped<IShowtimeService, ShowtimeService>();
});
