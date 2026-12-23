using Galaxy.ServiceDefaults;
using Microsoft.EntityFrameworkCore.Design;

namespace Galaxy.ShowtimeApi.Data;

public sealed class ShowtimeDesignTimeFactory : IDesignTimeDbContextFactory<ShowtimeDbContext>
{
    public ShowtimeDbContext CreateDbContext(string[] args) =>
        new(GalaxyDesignTime.CreateOptions<ShowtimeDbContext>(ShowtimeDbContext.Schema));
}
