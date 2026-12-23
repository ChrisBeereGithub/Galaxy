using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Galaxy.ServiceDefaults.Reads.Service;
using Galaxy.ServiceDefaults.Writes;
using Galaxy.ServiceDefaults.Writes.Service;

namespace Galaxy.ServiceDefaults;

public static class GalaxyService
{
    public static async Task RunAsync<TContext>(
        string[] args, string name, string schema, Action<IServiceCollection>? configureServices = null)
        where TContext : DbContext
    {
        var builder = WebApplication.CreateBuilder(args);
        var connectionString = builder.Configuration.GetConnectionString("Galaxy")
            ?? throw new InvalidOperationException("ConnectionStrings:Galaxy is required.");

        builder.Services.AddDbContext<TContext>(options => options.UseSqlServer(connectionString,
            sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", schema)));

        builder.Services.AddControllers();
        builder.Services.AddScoped(typeof(IReadService<,,>), typeof(ReadService<,,>));
        builder.Services.AddScoped(typeof(IWriteService<,,,,>), typeof(WriteService<,,,,>));
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<DbConflictExceptionHandler>();
        configureServices?.Invoke(builder.Services);

        var app = builder.Build();

        app.UseExceptionHandler();

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<TContext>();
            await db.Database.MigrateAsync();
        }

        app.MapGet("/status", async (TContext db, CancellationToken cancellationToken) =>
            await db.Database.CanConnectAsync(cancellationToken)
                ? Results.Ok(new { service = name, schema, database = "connected" })
                : Results.Problem($"{name} cannot connect to the database.", statusCode: 503));

        app.MapControllers();

        await app.RunAsync();
    }
}
