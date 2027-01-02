using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Galaxy.ServiceDefaults.Writes;

namespace Galaxy.ServiceDefaults;

public static class GalaxyService
{
    public static IMvcBuilder AddApiServices(IServiceCollection services)
    {
        var controllers = services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options => options.DescribeAllParametersInCamelCase());
        services.AddProblemDetails();
        services.AddExceptionHandler<DbConflictExceptionHandler>();
        return controllers;
    }

    public static void AddFrontendCors(IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.WithOrigins(origins).AllowAnyMethod().AllowAnyHeader()));
    }

    public static async Task RunAsync<TContext>(
        string[] args, string name, string schema, Action<IServiceCollection>? configureServices = null,
        Action<WebApplicationBuilder>? configureBuilder = null, string? migrationHistorySchema = null)
        where TContext : DbContext
    {
        var builder = WebApplication.CreateBuilder(args);
        configureBuilder?.Invoke(builder);
        var connectionString = builder.Configuration.GetConnectionString("Galaxy")
            ?? throw new InvalidOperationException("ConnectionStrings:Galaxy is required.");

        builder.Services.AddDbContext<TContext>(options => options.UseSqlServer(connectionString,
            sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", migrationHistorySchema ?? schema)));

        AddApiServices(builder.Services);
        AddFrontendCors(builder.Services, builder.Configuration);
        configureServices?.Invoke(builder.Services);

        var app = builder.Build();

        app.UseExceptionHandler();
        app.UseCors();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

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
