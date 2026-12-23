using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.ServiceDefaults.Reads.Service;
using Galaxy.ServiceDefaults.Writes.Service;
using Galaxy.ShowtimeApi.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.ShowtimeApi.Controllers;

[ApiController]
[Route("ticket-zones")]
public sealed class TicketZonesController(
    IReadService<string, TicketZoneDto, TicketZoneFilter> service,
    IWriteService<string, TicketZoneDto, TicketZoneCreateRequest, TicketZoneRequest, TicketZonePatch> writer)
    : ControllerBase, IRestController<string, TicketZoneDto, TicketZoneFilter, TicketZoneCreateRequest, TicketZoneRequest, TicketZonePatch>
{
    [HttpGet]
    public Task<PagedResult<TicketZoneDto>> List(
        [FromQuery] TicketZoneFilter filter,
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        service.ListAsync(filter, page, pageSize, cancellationToken);

    [HttpGet("batch")]
    public Task<IReadOnlyList<TicketZoneDto>> Batch(
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] string[] ids,
        CancellationToken cancellationToken) =>
        service.GetManyAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<TicketZoneDto>> Get(string id, CancellationToken cancellationToken)
    {
        var dto = await service.GetAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<TicketZoneDto>> Create(TicketZoneCreateRequest request, CancellationToken cancellationToken)
    {
        var created = await writer.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.TicketZoneId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TicketZoneDto>> Update(string id, TicketZoneRequest request, CancellationToken cancellationToken)
    {
        var dto = await writer.UpdateAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<TicketZoneDto>> Patch(string id, TicketZonePatch request, CancellationToken cancellationToken)
    {
        var dto = await writer.PatchAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken) =>
        await writer.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
