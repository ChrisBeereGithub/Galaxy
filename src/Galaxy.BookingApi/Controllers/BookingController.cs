using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Reads.Controller;
using Galaxy.ServiceDefaults.Writes.Controller;
using Microsoft.AspNetCore.Mvc;
using Galaxy.BookingApi.Services.Interfaces;
using Galaxy.BookingApi.Contracts;

namespace Galaxy.BookingApi.Controllers;

/// <summary>Provides booking reads and generic updates or deletion for unmanaged bookings.</summary>
[ApiController]
[Route("bookings")]
public sealed class BookingController(IBookingEntityService service)
    : ControllerBase, IReadController<Guid, BookingDto, BookingFilter>,
        IUpdateController<Guid, BookingDto, BookingRequest>, IPatchController<Guid, BookingDto, BookingPatch>, IDeleteController<Guid>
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
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] Guid[] ids,
        CancellationToken cancellationToken) =>
        service.GetManyAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<BookingDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var dto = await service.GetAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BookingDto>> Update(Guid id, BookingRequest request, CancellationToken cancellationToken)
    {
        var dto = await service.UpdateAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<BookingDto>> Patch(Guid id, BookingPatch request, CancellationToken cancellationToken)
    {
        var dto = await service.PatchAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        return await service.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
