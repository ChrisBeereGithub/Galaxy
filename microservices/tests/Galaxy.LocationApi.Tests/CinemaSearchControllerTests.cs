using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Controllers;
using Galaxy.LocationApi.Services;
using Galaxy.ServiceDefaults.Reads;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.LocationApi.Tests;

public sealed class CinemaSearchControllerTests
{
    [Fact]
    public async Task SearchPassesFilterAndPaginationToService()
    {
        var service = new RecordingCinemaService();
        var controller = CreateController(service);
        var filter = new CinemaFilter([Guid.NewGuid(), Guid.NewGuid()], 2, 3);

        var result = await controller.Search(filter);

        Assert.Same(filter, service.Filter);
        Assert.Equal(2, service.Filter.Page);
        Assert.Equal(3, service.Filter.PageSize);
        Assert.Same(service.Result, result.Value);
    }

    [Fact]
    public async Task ListUsesUnfilteredPagination()
    {
        var service = new RecordingCinemaService();
        var controller = CreateController(service);

        var result = await controller.List(2, 3);

        Assert.NotNull(service.Filter);
        Assert.Null(service.Filter.LocationIds);
        Assert.Equal(2, service.Filter.Page);
        Assert.Equal(3, service.Filter.PageSize);
        Assert.Same(service.Result, result.Value);
    }

    [Theory]
    [InlineData("?locationIds=abc")]
    [InlineData("?LocationIds=abc")]
    public async Task ListAndSearchRejectLocationIdsInQuery(string query)
    {
        var service = new RecordingCinemaService();
        var controller = CreateController(service, query);

        Assert.IsType<BadRequestObjectResult>((await controller.List()).Result);
        Assert.IsType<BadRequestObjectResult>((await controller.Search(new CinemaFilter())).Result);
        Assert.Null(service.Filter);
    }

    [Theory]
    [InlineData("?page=2")]
    [InlineData("?PageSize=3")]
    [InlineData("?other=value")]
    public async Task SearchRejectsQueryParameters(string query)
    {
        var service = new RecordingCinemaService();
        var controller = CreateController(service, query);

        Assert.IsType<BadRequestObjectResult>((await controller.Search(new CinemaFilter())).Result);
        Assert.Null(service.Filter);
    }

    private static CinemasController CreateController(RecordingCinemaService service, string query = "") => new(service)
    {
        ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { Request = { QueryString = new QueryString(query) } }
        }
    };

    private sealed class RecordingCinemaService : ICinemasEntityService
    {
        public CinemaFilter? Filter { get; private set; }
        public PagedResult<CinemaResponse> Result { get; } = new([], 2, 3, 0);

        public Task<PagedResult<CinemaResponse>> ListCinemasAsync(CinemaFilter filter, CancellationToken cancellationToken)
        {
            Filter = filter;
            return Task.FromResult(Result);
        }

        public Task<IReadOnlyList<CinemaResponse>> GetCinemasAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<CinemaResponse?> GetCinemaAsync(Guid id, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<CinemaResponse> CreateCinemaAsync(CinemaRequest request, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<CinemaResponse?> UpdateCinemaAsync(Guid id, CinemaRequest request, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<bool> DeleteCinemaAsync(Guid id, CancellationToken cancellationToken) => throw new NotSupportedException();
    }
}
