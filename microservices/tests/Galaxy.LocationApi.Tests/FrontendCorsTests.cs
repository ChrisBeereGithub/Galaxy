using System.Net;
using Galaxy.ServiceDefaults;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Galaxy.LocationApi.Tests;

public sealed class FrontendCorsTests
{
    [Theory]
    [InlineData("http://localhost:5173", "GET", true)]
    [InlineData("http://localhost:5173", "PUT", true)]
    [InlineData("http://localhost:5174", "GET", false)]
    public async Task OnlyConfiguredOriginCanMakePreflightRequests(string origin, string method, bool allowed)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Cors:AllowedOrigins:0"] = "http://localhost:5173"
        });
        GalaxyService.AddFrontendCors(builder.Services, builder.Configuration);
        await using var app = builder.Build();
        app.UseCors();
        app.MapGet("/status", () => "ok");
        await app.StartAsync();
        using var client = app.GetTestClient();
        using var request = new HttpRequestMessage(HttpMethod.Options, "/status");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", method);
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(allowed, response.Headers.Contains("Access-Control-Allow-Origin"));
        if (allowed) Assert.Equal(origin, response.Headers.GetValues("Access-Control-Allow-Origin").Single());

        using var get = new HttpRequestMessage(HttpMethod.Get, "/status");
        get.Headers.Add("Origin", origin);
        using var getResponse = await client.SendAsync(get);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        Assert.Equal(allowed, getResponse.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task NoOriginsAreAllowedByDefault()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        GalaxyService.AddFrontendCors(builder.Services, builder.Configuration);
        await using var app = builder.Build();
        app.UseCors();
        app.MapGet("/status", () => "ok");
        await app.StartAsync();
        using var client = app.GetTestClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/status");
        request.Headers.Add("Origin", "http://localhost:5173");
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }
}
