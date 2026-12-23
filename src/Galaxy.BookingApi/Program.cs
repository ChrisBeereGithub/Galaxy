using Galaxy.BookingApi.Data;
using Galaxy.ServiceDefaults;

await GalaxyService.RunAsync<BookingDbContext>(args, "BookingApi", BookingDbContext.Schema);
