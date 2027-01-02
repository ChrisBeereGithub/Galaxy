using Galaxy.ContractTests;
using Galaxy.ShowtimeApi.Contracts;
using Galaxy.ShowtimeApi.Controllers;
using Galaxy.ShowtimeApi.Services;

namespace Galaxy.ShowtimeApi.Tests;

public sealed class ApiContractTests(ApiContractFixture<FilmsController, IFilmEntityService> api)
    : IClassFixture<ApiContractFixture<FilmsController, IFilmEntityService>>
{
    [Theory]
    [InlineData("/v1/films", "isActive,page,pageSize")]
    [InlineData("/v1/ticket-zones", "isActive,page,pageSize")]
    [InlineData("/v1/showtimes", "filmIds,page,pageSize,screenIds,startTimeFromUtc,startTimeToUtc,status")]
    public Task SwaggerUsesCamelCase(string path, string parameters) => api.AssertSwaggerAsync(path, parameters, "FilmRequest", "title,synopsis,runtimeMinutes,ageRating,releaseDate,posterUrl,isActive");

    [Theory]
    [InlineData("isActive=true")]
    [InlineData("IsActive=true")]
    public Task QueryBindsToPascalCaseModel(string query) => api.AssertQueryAsync("/v1/films", query, "isActive", "True");

    [Fact]
    public Task JsonBodyUsesCamelCase() => api.AssertBodyAsync(HttpMethod.Post, "/v1/films", "{\"title\":\"Film\",\"runtimeMinutes\":120,\"ageRating\":\"PG\",\"isActive\":true}", "runtimeMinutes", "120");

    [Fact]
    public void ResponseJsonUsesCamelCase() => api.AssertResponseJson(new FilmResponse(Guid.Empty, "Film", null, 120, "PG", null, null, true, default), "filmId,title,synopsis,runtimeMinutes,ageRating,releaseDate,posterUrl,isActive,createdAt");

    [Theory]
    [InlineData("/v1/films")]
    [InlineData("/v1/ticket-zones")]
    [InlineData("/v1/showtimes")]
    public Task PatchEndpointIsAbsent(string path) => api.AssertNoPatchAsync(path);
}
