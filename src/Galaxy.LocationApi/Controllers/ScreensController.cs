using System.ComponentModel.DataAnnotations;
using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.ServiceDefaults.Reads.Service;
using Galaxy.ServiceDefaults.Writes.Service;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.LocationApi.Controllers;

[ApiController]
[Route("screens")]
public sealed class ScreensController(
    IReadService<int, ScreenDto, ScreenFilter> service,
    IWriteService<int, ScreenDto, ScreenRequest, ScreenRequest, ScreenPatch> writer)
    : ControllerBase, IRestController<int, ScreenDto, ScreenFilter, ScreenRequest, ScreenRequest, ScreenPatch>
{
    [HttpGet]
    public Task<PagedResult<ScreenDto>> List(
        [FromQuery] ScreenFilter filter,
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        service.ListAsync(filter, page, pageSize, cancellationToken);

    [HttpGet("batch")]
    public Task<IReadOnlyList<ScreenDto>> Batch(
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] int[] ids,
        CancellationToken cancellationToken) =>
        service.GetManyAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<ScreenDto>> Get(int id, CancellationToken cancellationToken)
    {
        var dto = await service.GetAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<ScreenDto>> Create(ScreenRequest request, CancellationToken cancellationToken)
    {
        var created = await writer.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.ScreenId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ScreenDto>> Update(int id, ScreenRequest request, CancellationToken cancellationToken)
    {
        var dto = await writer.UpdateAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<ScreenDto>> Patch(int id, ScreenPatch request, CancellationToken cancellationToken)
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
