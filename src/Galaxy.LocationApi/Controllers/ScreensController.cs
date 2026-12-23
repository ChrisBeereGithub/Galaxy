using System.ComponentModel.DataAnnotations;
using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.LocationApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.LocationApi.Controllers;

[ApiController]
[Route("screens")]
public sealed class ScreensController(ILocationService service)
    : ControllerBase, IRestController<int, ScreenDto, ScreenFilter, ScreenRequest, ScreenRequest, ScreenPatch>
{
    [HttpGet]
    public Task<PagedResult<ScreenDto>> List(
        [FromQuery] ScreenFilter filter,
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        service.ListScreensAsync(filter, page, pageSize, cancellationToken);

    [HttpGet("batch")]
    public Task<IReadOnlyList<ScreenDto>> Batch(
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] int[] ids,
        CancellationToken cancellationToken) =>
        service.GetScreensAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<ScreenDto>> Get(int id, CancellationToken cancellationToken)
    {
        var dto = await service.GetScreenAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<ScreenDto>> Create(ScreenRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateScreenAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.ScreenId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ScreenDto>> Update(int id, ScreenRequest request, CancellationToken cancellationToken)
    {
        var dto = await service.UpdateScreenAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<ScreenDto>> Patch(int id, ScreenPatch request, CancellationToken cancellationToken)
    {
        var dto = await service.PatchScreenAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return await service.DeleteScreenAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
