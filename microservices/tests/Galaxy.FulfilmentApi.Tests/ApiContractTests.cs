using Galaxy.ContractTests;
using Galaxy.FulfilmentApi.Contracts;
using Galaxy.FulfilmentApi.Controllers;
using Galaxy.FulfilmentApi.Services;

namespace Galaxy.FulfilmentApi.Tests;

public sealed class ApiContractTests(ApiContractFixture<CustomerController, IFulfilmentService> api)
    : IClassFixture<ApiContractFixture<CustomerController, IFulfilmentService>>
{
    [Fact]
    public Task SwaggerUsesCamelCase() => api.AssertSwaggerAsync("/v1/customers", "email,isGuest,page,pageSize", "CustomerRequest", "email,fullName,phoneNumber,isGuest");

    [Theory]
    [InlineData("isGuest=true")]
    [InlineData("IsGuest=true")]
    public Task QueryBindsToPascalCaseModel(string query) => api.AssertQueryAsync("/v1/customers", query, "isGuest", "True");

    [Fact]
    public Task JsonBodyUsesCamelCase() => api.AssertBodyAsync(HttpMethod.Post, "/v1/customers", "{\"email\":\"test@example.test\",\"fullName\":\"Test Customer\",\"phoneNumber\":\"123\",\"isGuest\":true}", "fullName", "Test Customer");

    [Fact]
    public void ResponseJsonUsesCamelCase() => api.AssertResponseJson(new CustomerResponse(Guid.Empty, "test@example.test", "Test Customer", null, true, default, default), "customerId,email,fullName,phoneNumber,isGuest,createdAt,updatedAt");

    [Fact]
    public Task PatchEndpointIsAbsent() => api.AssertNoPatchAsync("/v1/customers");
}
