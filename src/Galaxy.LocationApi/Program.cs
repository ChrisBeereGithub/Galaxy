using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.LocationApi.Repositories;
using Galaxy.LocationApi.Services;
using Galaxy.ServiceDefaults;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

await GalaxyService.RunAsync<LocationDbContext>(args, "LocationApi", LocationDbContext.Schema, services =>
{
    services.AddScoped<IReadRepository<int, LocationDto, LocationFilter>, LocationReadRepository>();
    services.AddScoped<IReadRepository<int, CinemaDto, CinemaFilter>, CinemaReadRepository>();
    services.AddScoped<IReadRepository<int, ScreenDto, ScreenFilter>, ScreenReadRepository>();
    services.AddScoped<IReadRepository<int, SeatMatrixTemplateDto, NoFilter>, SeatMatrixTemplateReadRepository>();

    services.AddScoped<IWriteRepository<int, LocationDto, LocationRequest, LocationRequest, LocationPatch>, LocationWriteRepository>();
    services.AddScoped<IWriteRepository<int, CinemaDto, CinemaRequest, CinemaRequest, CinemaPatch>, CinemaWriteRepository>();
    services.AddScoped<IWriteRepository<int, ScreenDto, ScreenRequest, ScreenRequest, ScreenPatch>, ScreenWriteRepository>();
    services.AddScoped<IWriteRepository<int, SeatMatrixTemplateDto, SeatMatrixTemplateRequest, SeatMatrixTemplateRequest, SeatMatrixTemplatePatch>, SeatMatrixTemplateWriteRepository>();
    services.AddScoped<ILocationService, LocationService>();
});
