using Galaxy.ServiceDefaults;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;
using Galaxy.ShowtimeApi.Contracts;
using Galaxy.ShowtimeApi.Data;
using Galaxy.ShowtimeApi.Repositories;

await GalaxyService.RunAsync<ShowtimeDbContext>(args, "ShowtimeApi", ShowtimeDbContext.Schema, services =>
{
    services.AddScoped<IReadRepository<int, FilmDto, FilmFilter>, FilmRepository>();
    services.AddScoped<IReadRepository<int, ShowtimeDto, ShowtimeFilter>, ShowtimeRepository>();
    services.AddScoped<IReadRepository<string, TicketZoneDto, TicketZoneFilter>, TicketZoneRepository>();

    services.AddScoped<IWriteRepository<int, FilmDto, FilmRequest, FilmRequest, FilmPatch>, FilmWriteRepository>();
    services.AddScoped<IWriteRepository<int, ShowtimeDto, ShowtimeRequest, ShowtimeRequest, ShowtimePatch>, ShowtimeWriteRepository>();
    services.AddScoped<IWriteRepository<string, TicketZoneDto, TicketZoneCreateRequest, TicketZoneRequest, TicketZonePatch>, TicketZoneWriteRepository>();
});
