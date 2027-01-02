using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Galaxy.ServiceDefaults;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Galaxy.ContractTests;

public sealed class ApiContractFixture<TController, TService> : IAsyncLifetime
    where TController : class
    where TService : class
{
    private WebApplication app = null!;
    private HttpClient client = null!;

    public async Task InitializeAsync()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(TController).Assembly.FullName,
            EnvironmentName = Environments.Development
        });
        builder.WebHost.UseTestServer();
        GalaxyService.AddApiServices(builder.Services)
            .AddApplicationPart(typeof(TController).Assembly)
            .AddMvcOptions(options => options.Filters.Add<ReturnBoundArgumentsFilter>());
        builder.Services.AddSingleton(DispatchProxy.Create<TService, UnusedServiceProxy>());
        app = builder.Build();
        app.UseSwagger();
        app.MapControllers();
        await app.StartAsync();
        client = app.GetTestClient();
    }

    public async Task DisposeAsync()
    {
        client.Dispose();
        await app.DisposeAsync();
    }

    public async Task AssertSwaggerAsync(string path, string expectedParameters, string schemaName, string expectedProperties)
    {
        using var response = await client.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = document.RootElement;
        var parameters = root.GetProperty("paths").GetProperty(path).GetProperty("get").GetProperty("parameters")
            .EnumerateArray().Select(p => p.GetProperty("name").GetString()).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        Assert.Equal(expectedParameters.Split(',').OrderBy(x => x, StringComparer.Ordinal), parameters);
        var properties = root.GetProperty("components").GetProperty("schemas").GetProperty(schemaName).GetProperty("properties")
            .EnumerateObject().Select(p => p.Name).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        Assert.Equal(expectedProperties.Split(',').OrderBy(x => x, StringComparer.Ordinal), properties);
    }

    public async Task AssertSearchBodyAsync(string path, string body, HttpStatusCode expectedStatus)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        using var response = await client.SendAsync(request);
        Assert.Equal(expectedStatus, response.StatusCode);
        if (expectedStatus != HttpStatusCode.OK) return;

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        using var expected = JsonDocument.Parse(body);
        var filter = document.RootElement.GetProperty("filter");
        if (expected.RootElement.TryGetProperty("locationIds", out var ids))
            Assert.Equal(ids.ToString(), filter.GetProperty("locationIds").ToString());
        else
            Assert.Equal(JsonValueKind.Null, filter.GetProperty("locationIds").ValueKind);
        Assert.Equal(expected.RootElement.TryGetProperty("page", out var page) ? page.GetInt32() : 1, filter.GetProperty("page").GetInt32());
        Assert.Equal(expected.RootElement.TryGetProperty("pageSize", out var size) ? size.GetInt32() : 50, filter.GetProperty("pageSize").GetInt32());
    }

    public async Task AssertSearchSwaggerAsync(string path, string schemaName)
    {
        using var response = await client.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var operation = document.RootElement.GetProperty("paths").GetProperty(path).GetProperty("post");
        Assert.True(!operation.TryGetProperty("parameters", out var parameters) || parameters.GetArrayLength() == 0);
        var schema = operation.GetProperty("requestBody").GetProperty("content").GetProperty("application/json").GetProperty("schema");
        Assert.Equal($"#/components/schemas/{schemaName}", schema.GetProperty("$ref").GetString());
        var properties = document.RootElement.GetProperty("components").GetProperty("schemas").GetProperty(schemaName).GetProperty("properties");
        Assert.Equal(new[] { "locationIds", "page", "pageSize" }, properties.EnumerateObject().Select(p => p.Name).OrderBy(name => name, StringComparer.Ordinal));
    }

    public async Task AssertQueryAsync(string path, string query, string propertyName, string expectedValue)
    {
        using var response = await client.GetAsync($"{path}?{query}&page=2&pageSize=3");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var args = document.RootElement;
        Assert.Equal(expectedValue, args.GetProperty("filter").GetProperty(propertyName).ToString());
        Assert.Equal(2, args.GetProperty("page").GetInt32());
        Assert.Equal(3, args.GetProperty("pageSize").GetInt32());
    }

    public void AssertResponseJson<T>(T model, string expectedProperties)
    {
        var options = app.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<JsonOptions>>().Value.JsonSerializerOptions;
        var json = JsonSerializer.SerializeToElement(model, options);
        var properties = json.EnumerateObject().Select(property => property.Name).OrderBy(name => name, StringComparer.Ordinal);
        Assert.Equal(expectedProperties.Split(',').OrderBy(name => name, StringComparer.Ordinal), properties);
    }

    public async Task AssertNoPatchAsync(string path)
    {
        using var swaggerResponse = await client.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, swaggerResponse.StatusCode);
        using var document = JsonDocument.Parse(await swaggerResponse.Content.ReadAsStringAsync());
        var route = document.RootElement.GetProperty("paths").GetProperty($"{path}/{{id}}");
        Assert.False(route.TryGetProperty("patch", out _));

        using var request = new HttpRequestMessage(HttpMethod.Patch, $"{path}/11111111-1111-1111-1111-111111111111")
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        };
        using var response = await client.SendAsync(request);
        Assert.True(response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed);
    }

    public async Task AssertBodyAsync(HttpMethod method, string path, string body, string propertyName, string expectedValue)
    {
        using var request = new HttpRequestMessage(method, path) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var model = document.RootElement.GetProperty("request");
        Assert.Equal(expectedValue, model.GetProperty(propertyName).ToString());
        Assert.False(model.TryGetProperty(char.ToUpperInvariant(propertyName[0]) + propertyName[1..], out _));
    }
}

public sealed class ReturnBoundArgumentsFilter : IAsyncActionFilter
{
    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var arguments = context.ActionArguments
            .Where(argument => argument.Value is not CancellationToken)
            .ToDictionary(argument => argument.Key, argument => argument.Value);
        context.Result = new OkObjectResult(arguments);
        return Task.CompletedTask;
    }
}

public class UnusedServiceProxy : DispatchProxy
{
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
        throw new InvalidOperationException("The contract test must not call application services.");
}
