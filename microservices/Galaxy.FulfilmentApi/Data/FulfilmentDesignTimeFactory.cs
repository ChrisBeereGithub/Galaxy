using Galaxy.ServiceDefaults;
using Microsoft.EntityFrameworkCore.Design;

namespace Galaxy.FulfilmentApi.Data;

/// <summary>
/// Lets the <c>dotnet ef</c> tools create a <see cref="FulfilmentDbContext"/> at design time (migrations add/script,
/// database update) without running the API's host, which would start the service and apply migrations.
/// Reads the connection string from the <c>ConnectionStrings__Galaxy</c> environment variable and is never used at runtime.
/// </summary>
public sealed class FulfilmentDesignTimeFactory : IDesignTimeDbContextFactory<FulfilmentDbContext>
{
    public FulfilmentDbContext CreateDbContext(string[] args) =>
        new(GalaxyDesignTime.CreateOptions<FulfilmentDbContext>(FulfilmentDbContext.MigrationHistorySchema));
}
