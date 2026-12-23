using Galaxy.BookingApi.Contracts;
using Galaxy.BookingApi.Data;
using Galaxy.BookingApi.Repositories;
using Galaxy.ServiceDefaults;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

await GalaxyService.RunAsync<BookingDbContext>(args, "BookingApi", BookingDbContext.Schema, services =>
{
    services.AddScoped<IReadRepository<int, BookingDto, BookingFilter>, BookingRepository>();
    services.AddScoped<IWriteRepository<int, BookingDto, BookingRequest, BookingRequest, BookingPatch>, BookingWriteRepository>();
});
