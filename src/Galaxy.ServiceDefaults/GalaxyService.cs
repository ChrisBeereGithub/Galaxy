using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Galaxy.ServiceDefaults;

public static class GalaxyService
{
    public static async Task RunAsync<TContext>(string[] args, string name, string schema)
        where TContext : DbContext
    {
        var builder = WebApplication.CreateBuilder(args);
        var connectionString = builder.Configuration.GetConnectionString("Galaxy")
            ?? throw new InvalidOperationException("ConnectionStrings:Galaxy is required.");

        builder.Services.AddDbContext<TContext>(options => options.UseSqlServer(connectionString,
            sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", schema)));

        var app = builder.Build();

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<TContext>();
            await db.Database.MigrateAsync();
        }

        app.MapGet("/status", async (TContext db, CancellationToken cancellationToken) =>
            await db.Database.CanConnectAsync(cancellationToken)
                ? Results.Ok(new { service = name, schema, database = "connected" })
                : Results.Problem($"{name} cannot connect to the database.", statusCode: 503));

        await app.RunAsync();
    }
}
