using Galaxy.ServiceDefaults;
using Microsoft.EntityFrameworkCore.Design;

namespace Galaxy.CustomerApi.Data;

/// <summary>
/// Lets the <c>dotnet ef</c> tools create a <see cref="CustomerDbContext"/> at design time (migrations add/script,
/// database update) without running the API's host, which would start the service and apply migrations.
/// Reads the connection string from the <c>ConnectionStrings__Galaxy</c> environment variable and is never used at runtime.
/// </summary>
public sealed class CustomerDesignTimeFactory : IDesignTimeDbContextFactory<CustomerDbContext>
{
    public CustomerDbContext CreateDbContext(string[] args) =>
        new(GalaxyDesignTime.CreateOptions<CustomerDbContext>(CustomerDbContext.Schema));
}
