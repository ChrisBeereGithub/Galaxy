using Yarp.ReverseProxy.Configuration;

var builder = WebApplication.CreateBuilder(args);
var bffUrl = builder.Configuration["BFF_URL"]
    ?? throw new InvalidOperationException("BFF_URL must be configured by the AppHost.");

builder.Services.AddReverseProxy().LoadFromMemory(
    [new RouteConfig { RouteId = "bff", ClusterId = "bff", Match = new RouteMatch { Path = "/api/{**catch-all}" } }],
    [new ClusterConfig { ClusterId = "bff", Destinations = new Dictionary<string, DestinationConfig>
        { ["bff"] = new() { Address = bffUrl } } }]);

var app = builder.Build();
app.MapReverseProxy();
app.Run();
