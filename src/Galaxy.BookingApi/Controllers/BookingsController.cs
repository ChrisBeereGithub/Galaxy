using System.ComponentModel.DataAnnotations;
using Galaxy.BookingApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.ServiceDefaults.Reads.Service;
using Galaxy.ServiceDefaults.Writes.Service;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.BookingApi.Controllers;

[ApiController]
[Route("bookings")]
public sealed class BookingsController(
    IReadService<int, BookingDto, BookingFilter> service,
    IWriteService<int, BookingDto, BookingRequest, BookingRequest, BookingPatch> writer)
    : ControllerBase, IRestController<int, BookingDto, BookingFilter, BookingRequest, BookingRequest, BookingPatch>
{
    [HttpGet]
    public Task<PagedResult<BookingDto>> List(
        [FromQuery] BookingFilter filter,
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        service.ListAsync(filter, page, pageSize, cancellationToken);

    [HttpGet("batch")]
    public Task<IReadOnlyList<BookingDto>> Batch(
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] int[] ids,
        CancellationToken cancellationToken) =>
        service.GetManyAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<BookingDto>> Get(int id, CancellationToken cancellationToken)
    {
        var dto = await service.GetAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<BookingDto>> Create(BookingRequest request, CancellationToken cancellationToken)
    {
        var created = await writer.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.BookingId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BookingDto>> Update(int id, BookingRequest request, CancellationToken cancellationToken)
    {
        var dto = await writer.UpdateAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<BookingDto>> Patch(int id, BookingPatch request, CancellationToken cancellationToken)
    {
        var dto = await writer.PatchAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        await writer.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
