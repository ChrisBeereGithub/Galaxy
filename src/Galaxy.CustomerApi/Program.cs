using Galaxy.CustomerApi.Contracts;
using Galaxy.CustomerApi.Data;
using Galaxy.CustomerApi.Repositories;
using Galaxy.ServiceDefaults;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

await GalaxyService.RunAsync<CustomerDbContext>(args, "CustomerApi", CustomerDbContext.Schema, services =>
{
    services.AddScoped<IReadRepository<int, CustomerDto, CustomerFilter>, CustomerRepository>();
    services.AddScoped<IWriteRepository<int, CustomerDto, CustomerRequest, CustomerRequest, CustomerPatch>, CustomerWriteRepository>();
});
