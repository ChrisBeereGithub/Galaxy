using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.ShowtimeApi.Services;
using Galaxy.ShowtimeApi.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.ShowtimeApi.Controllers;

[ApiController]
[Route("showtimes")]
public sealed class ShowtimesController(IShowtimeService service)
    : ControllerBase, IRestController<int, ShowtimeDto, ShowtimeFilter, ShowtimeRequest, ShowtimeRequest, ShowtimePatch>
{
    [HttpGet]
    public Task<PagedResult<ShowtimeDto>> List(
        [FromQuery] ShowtimeFilter filter,
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        service.ListShowtimesAsync(filter, page, pageSize, cancellationToken);

    [HttpGet("batch")]
    public Task<IReadOnlyList<ShowtimeDto>> Batch(
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] int[] ids,
        CancellationToken cancellationToken) =>
        service.GetShowtimesAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<ShowtimeDto>> Get(int id, CancellationToken cancellationToken)
    {
        var dto = await service.GetShowtimeAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<ShowtimeDto>> Create(ShowtimeRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateShowtimeAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.ShowtimeId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ShowtimeDto>> Update(int id, ShowtimeRequest request, CancellationToken cancellationToken)
    {
        var dto = await service.UpdateShowtimeAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<ShowtimeDto>> Patch(int id, ShowtimePatch request, CancellationToken cancellationToken)
    {
        var dto = await service.PatchShowtimeAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return await service.DeleteShowtimeAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
