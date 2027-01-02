using Galaxy.ContractTests;
using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Controllers;
using Galaxy.LocationApi.Services;

namespace Galaxy.LocationApi.Tests;

public sealed class ApiContractTests(
    ApiContractFixture<LocationsController, ILocationEntityService> api,
    ApiContractFixture<CinemasController, ICinemasEntityService> cinemaApi)
    : IClassFixture<ApiContractFixture<LocationsController, ILocationEntityService>>,
      IClassFixture<ApiContractFixture<CinemasController, ICinemasEntityService>>
{
    [Theory]
    [InlineData("/v1/locations", "countryCode,page,pageSize")]
    [InlineData("/v1/cinemas", "page,pageSize")]
    [InlineData("/v1/screens", "cinemaIds,page,pageSize")]
    [InlineData("/v1/seat-matrix-templates", "filter,page,pageSize")]
    public Task SwaggerUsesCamelCase(string path, string parameters) => api.AssertSwaggerAsync(path, parameters, "LocationRequest", "name,region,countryCode,timeZoneId");

    [Theory]
    [InlineData("countryCode=GB")]
    [InlineData("CountryCode=GB")]
    public Task QueryBindsToPascalCaseModel(string query) => api.AssertQueryAsync("/v1/locations", query, "countryCode", "GB");

    [Fact]
    public Task JsonBodyUsesCamelCase() => api.AssertBodyAsync(HttpMethod.Post, "/v1/locations", "{\"name\":\"London\",\"countryCode\":\"GB\",\"timeZoneId\":\"UTC\"}", "countryCode", "GB");

    [Fact]
    public void ResponseJsonUsesCamelCase() => api.AssertResponseJson(new LocationResponse(Guid.Empty, "London", null, "GB", "UTC", default), "locationId,name,region,countryCode,timeZoneId,createdAt");

    [Fact]
    public Task LocationResponseSwaggerUsesCamelCase() => api.AssertSwaggerAsync("/v1/locations", "countryCode,page,pageSize", "LocationResponse", "locationId,name,region,countryCode,timeZoneId,createdAt");

    [Fact]
    public Task CinemaSearchSwaggerUsesBody() => cinemaApi.AssertSearchSwaggerAsync("/v1/cinemas/search", "CinemaFilter");

    [Theory]
    [InlineData("{\"locationIds\":[\"2a88f814-86a7-42d2-9922-d8b9b80cb53a\",\"6e2b71aa-78fa-4579-93c0-500952d1ca8c\"],\"page\":2,\"pageSize\":3}")]
    [InlineData("{\"locationIds\":[],\"page\":100000,\"pageSize\":100}")]
    [InlineData("{\"locationIds\":null}")]
    [InlineData("{}")]
    public Task CinemaSearchBindsFilterFromBody(string body) => cinemaApi.AssertSearchBodyAsync("/v1/cinemas/search", body, System.Net.HttpStatusCode.OK);

    [Theory]
    [InlineData("{\"locationIds\":[\"not-a-guid\"]}")]
    [InlineData("{\"page\":0}")]
    [InlineData("{\"page\":100001}")]
    [InlineData("{\"pageSize\":0}")]
    [InlineData("{\"pageSize\":101}")]
    [InlineData("{\"page\":1.5}")]
    [InlineData("{\"pageSize\":null}")]
    [InlineData("null")]
    [InlineData("{")]
    public Task CinemaSearchRejectsInvalidBody(string body) => cinemaApi.AssertSearchBodyAsync("/v1/cinemas/search", body, System.Net.HttpStatusCode.BadRequest);

    [Theory]
    [InlineData(100, System.Net.HttpStatusCode.OK)]
    [InlineData(101, System.Net.HttpStatusCode.BadRequest)]
    public Task CinemaSearchEnforcesLocationLimit(int count, System.Net.HttpStatusCode status)
    {
        var body = System.Text.Json.JsonSerializer.Serialize(new { locationIds = Enumerable.Repeat(Guid.Empty, count) });
        return cinemaApi.AssertSearchBodyAsync("/v1/cinemas/search", body, status);
    }

    [Fact]
    public void CinemaResponseJsonUsesCamelCase() => api.AssertResponseJson(new CinemaResponse(Guid.Empty, Guid.Empty, "Cinema", null, null, 0, 0, null, default), "cinemaId,locationId,name,addressLine1,postcode,latitude,longitude,externalPlaceId,createdAt");

    [Fact]
    public Task CinemaResponseSwaggerUsesCamelCase() => api.AssertSwaggerAsync("/v1/cinemas", "page,pageSize", "CinemaResponse", "cinemaId,locationId,name,addressLine1,postcode,latitude,longitude,externalPlaceId,createdAt");

    [Fact]
    public void ScreenResponseJsonUsesCamelCase() => api.AssertResponseJson(new ScreenResponse(Guid.Empty, Guid.Empty, "Screen", 0, 0, "{}", default), "screenId,cinemaId,name,totalCapacity,layoutVersion,seatMatrixJson,updatedAt");

    [Fact]
    public Task ScreenResponseSwaggerUsesCamelCase() => api.AssertSwaggerAsync("/v1/screens", "cinemaIds,page,pageSize", "ScreenResponse", "screenId,cinemaId,name,totalCapacity,layoutVersion,seatMatrixJson,updatedAt");

    [Theory]
    [InlineData("/v1/locations")]
    [InlineData("/v1/cinemas")]
    [InlineData("/v1/screens")]
    [InlineData("/v1/seat-matrix-templates")]
    public Task PatchEndpointIsAbsent(string path) => api.AssertNoPatchAsync(path);
}
