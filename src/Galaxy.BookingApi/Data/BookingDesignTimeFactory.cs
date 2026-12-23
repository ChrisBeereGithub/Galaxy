using Galaxy.ServiceDefaults;
using Microsoft.EntityFrameworkCore.Design;

namespace Galaxy.BookingApi.Data;

public sealed class BookingDesignTimeFactory : IDesignTimeDbContextFactory<BookingDbContext>
{
    public BookingDbContext CreateDbContext(string[] args) =>
        new(GalaxyDesignTime.CreateOptions<BookingDbContext>(BookingDbContext.Schema));
}
