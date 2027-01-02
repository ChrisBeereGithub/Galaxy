using Galaxy.LocationApi.Data;
using Galaxy.LocationApi.Services;
using Galaxy.ServiceDefaults;

await GalaxyService.RunAsync<LocationDbContext>(args, "LocationApi", LocationDbContext.Schema, services =>
{
    services.AddScoped<ILocationEntityService, LocationEntityService>();
    services.AddScoped<ICinemasEntityService, CinemaEntityService>();
    services.AddScoped<IScreenEntityService, ScreenEntityService>();
    services.AddScoped<ISeatMatrixTemplateEntityService, SeatMatrixTemplateEntityService>();
    services.AddScoped<IDomainService, DomainService>();
});
