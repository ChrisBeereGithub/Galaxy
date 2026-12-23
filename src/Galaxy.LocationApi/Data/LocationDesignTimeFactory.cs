using Galaxy.ServiceDefaults;
using Microsoft.EntityFrameworkCore.Design;

namespace Galaxy.LocationApi.Data;

public sealed class LocationDesignTimeFactory : IDesignTimeDbContextFactory<LocationDbContext>
{
    public LocationDbContext CreateDbContext(string[] args) =>
        new(GalaxyDesignTime.CreateOptions<LocationDbContext>(LocationDbContext.Schema));
}
