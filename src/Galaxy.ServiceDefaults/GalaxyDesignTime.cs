using Microsoft.EntityFrameworkCore;

namespace Galaxy.ServiceDefaults;

public static class GalaxyDesignTime
{
    public static DbContextOptions<TContext> CreateOptions<TContext>(string schema) where TContext : DbContext
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Galaxy")
            ?? throw new InvalidOperationException("Set ConnectionStrings__Galaxy to the service's database connection string before running dotnet ef.");
        return new DbContextOptionsBuilder<TContext>()
            .UseSqlServer(connectionString, sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", schema))
            .Options;
    }
}
