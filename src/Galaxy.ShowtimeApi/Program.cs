using Galaxy.ServiceDefaults;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;
using Galaxy.ShowtimeApi.Contracts;
using Galaxy.ShowtimeApi.Data;
using Galaxy.ShowtimeApi.Repositories;
using Galaxy.ShowtimeApi.Services;

await GalaxyService.RunAsync<ShowtimeDbContext>(args, "ShowtimeApi", ShowtimeDbContext.Schema, services =>
{
    services.AddScoped<IReadRepository<int, FilmDto, FilmFilter>, FilmReadRepository>();
    services.AddScoped<IReadRepository<int, ShowtimeDto, ShowtimeFilter>, ShowtimeReadRepository>();
    services.AddScoped<IReadRepository<string, TicketZoneDto, TicketZoneFilter>, TicketZoneReadRepository>();

    services.AddScoped<IWriteRepository<int, FilmDto, FilmRequest, FilmRequest, FilmPatch>, FilmWriteRepository>();
    services.AddScoped<IWriteRepository<int, ShowtimeDto, ShowtimeRequest, ShowtimeRequest, ShowtimePatch>, ShowtimeWriteRepository>();
    services.AddScoped<IWriteRepository<string, TicketZoneDto, TicketZoneCreateRequest, TicketZoneRequest, TicketZonePatch>, TicketZoneWriteRepository>();
    services.AddScoped<IShowtimeService, ShowtimeService>();
});
