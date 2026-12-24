using Microsoft.EntityFrameworkCore;

namespace Galaxy.ServiceDefaults;

/// <summary>
/// Builds the <see cref="DbContextOptions{TContext}"/> shared by every API's design-time factory. The connection string
/// comes from the <c>ConnectionStrings__Galaxy</c> environment variable (not Aspire user secrets), and the migrations
/// history schema must match the location configured by <see cref="GalaxyService"/> at runtime.
/// </summary>
public static class GalaxyDesignTime
{
    public static DbContextOptions<TContext> CreateOptions<TContext>(string historySchema) where TContext : DbContext
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Galaxy")
            ?? throw new InvalidOperationException("Set ConnectionStrings__Galaxy to the service's database connection string before running dotnet ef.");
        return new DbContextOptionsBuilder<TContext>()
            .UseSqlServer(connectionString, sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", historySchema))
            .Options;
    }
}
