using Galaxy.ServiceDefaults;
using Galaxy.ShowtimeApi.Data;
using Galaxy.ShowtimeApi.Services;

await GalaxyService.RunAsync<ShowtimeDbContext>(args, "ShowtimeApi", ShowtimeDbContext.Schema, services =>
{
    services.AddScoped<IFilmEntityService, FilmEntityService>();
    services.AddScoped<IShowtimeEntityService, ShowtimeEntityService>();
    services.AddScoped<ITicketZoneEntityService, TicketZoneEntityService>();
    services.AddScoped<IDomainService, DomainService>();
});
