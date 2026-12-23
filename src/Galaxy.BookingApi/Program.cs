using Galaxy.BookingApi.Contracts;
using Galaxy.BookingApi.Data;
using Galaxy.BookingApi.Repositories;
using Galaxy.BookingApi.Services;
using Galaxy.ServiceDefaults;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

await GalaxyService.RunAsync<BookingDbContext>(args, "BookingApi", BookingDbContext.Schema, services =>
{
    services.AddScoped<IReadRepository<int, BookingDto, BookingFilter>, BookingReadRepository>();
    services.AddScoped<IWriteRepository<int, BookingDto, BookingRequest, BookingRequest, BookingPatch>, BookingWriteRepository>();
    services.AddScoped<IBookingService, BookingService>();
});
