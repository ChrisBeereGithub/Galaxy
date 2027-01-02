using Galaxy.BookingApi.Contracts;
using Galaxy.BookingApi.Controllers;
using Galaxy.BookingApi.Services.Interfaces;
using Galaxy.ContractTests;

namespace Galaxy.BookingApi.Tests;

public sealed class ApiContractTests(ApiContractFixture<BookingController, IBookingEntityService> api)
    : IClassFixture<ApiContractFixture<BookingController, IBookingEntityService>>
{
    [Fact]
    public Task SwaggerUsesCamelCase() => api.AssertSwaggerAsync("/v1/bookings", "bookingReference,customerIds,page,pageSize,showtimeIds,status", "BookingRequest", "bookingReference,customerId,showtimeId,status,totalAmount,expiresAt");

    [Theory]
    [InlineData("bookingReference=BK123456")]
    [InlineData("BookingReference=BK123456")]
    public Task QueryBindsToPascalCaseModel(string query) => api.AssertQueryAsync("/v1/bookings", query, "bookingReference", "BK123456");

    [Fact]
    public Task JsonBodyUsesCamelCase() => api.AssertBodyAsync(HttpMethod.Put, "/v1/bookings/11111111-1111-1111-1111-111111111111", "{\"bookingReference\":\"BK123456\",\"customerId\":\"11111111-1111-1111-1111-111111111111\",\"showtimeId\":\"22222222-2222-2222-2222-222222222222\",\"status\":\"NEW\",\"totalAmount\":25}", "bookingReference", "BK123456");

    [Fact]
    public void ResponseJsonUsesCamelCase() => api.AssertResponseJson(new BookingResponse(Guid.Empty, "BK123456", Guid.Empty, Guid.Empty, "NEW", 25, null, default, []), "bookingId,bookingReference,customerId,showtimeId,status,totalAmount,expiresAt,createdAt,seats");

    [Fact]
    public Task PatchEndpointIsAbsent() => api.AssertNoPatchAsync("/v1/bookings");
}
