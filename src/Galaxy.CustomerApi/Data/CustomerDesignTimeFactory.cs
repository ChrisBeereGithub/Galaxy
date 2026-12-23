using Galaxy.ServiceDefaults;
using Microsoft.EntityFrameworkCore.Design;

namespace Galaxy.CustomerApi.Data;

public sealed class CustomerDesignTimeFactory : IDesignTimeDbContextFactory<CustomerDbContext>
{
    public CustomerDbContext CreateDbContext(string[] args) =>
        new(GalaxyDesignTime.CreateOptions<CustomerDbContext>(CustomerDbContext.Schema));
}
