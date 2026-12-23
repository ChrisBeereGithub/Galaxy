using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.LocationApi.Repositories;
using Galaxy.ServiceDefaults;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

await GalaxyService.RunAsync<LocationDbContext>(args, "LocationApi", LocationDbContext.Schema, services =>
{
    services.AddScoped<IReadRepository<int, LocationDto, LocationFilter>, LocationRepository>();
    services.AddScoped<IReadRepository<int, CinemaDto, CinemaFilter>, CinemaRepository>();
    services.AddScoped<IReadRepository<int, ScreenDto, ScreenFilter>, ScreenRepository>();
    services.AddScoped<IReadRepository<int, SeatMatrixTemplateDto, NoFilter>, SeatMatrixTemplateRepository>();

    services.AddScoped<IWriteRepository<int, LocationDto, LocationRequest, LocationRequest, LocationPatch>, LocationWriteRepository>();
    services.AddScoped<IWriteRepository<int, CinemaDto, CinemaRequest, CinemaRequest, CinemaPatch>, CinemaWriteRepository>();
    services.AddScoped<IWriteRepository<int, ScreenDto, ScreenRequest, ScreenRequest, ScreenPatch>, ScreenWriteRepository>();
    services.AddScoped<IWriteRepository<int, SeatMatrixTemplateDto, SeatMatrixTemplateRequest, SeatMatrixTemplateRequest, SeatMatrixTemplatePatch>, SeatMatrixTemplateWriteRepository>();
});
