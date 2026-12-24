using Galaxy.CustomerApi.Data;
using Galaxy.CustomerApi.Services;
using Galaxy.ServiceDefaults;

await GalaxyService.RunAsync<CustomerDbContext>(args, "CustomerApi", CustomerDbContext.Schema, services =>
{
    services.AddScoped<ICustomerService, CustomerService>();
});
