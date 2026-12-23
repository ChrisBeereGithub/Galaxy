using System.ComponentModel.DataAnnotations;
using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.LocationApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.LocationApi.Controllers;

[ApiController]
[Route("cinemas")]
public sealed class CinemasController(ILocationService service)
    : ControllerBase, IRestController<int, CinemaDto, CinemaFilter, CinemaRequest, CinemaRequest, CinemaPatch>
{
    [HttpGet]
    public Task<PagedResult<CinemaDto>> List(
        [FromQuery] CinemaFilter filter,
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        service.ListCinemasAsync(filter, page, pageSize, cancellationToken);

    [HttpGet("batch")]
    public Task<IReadOnlyList<CinemaDto>> Batch(
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] int[] ids,
        CancellationToken cancellationToken) =>
        service.GetCinemasAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<CinemaDto>> Get(int id, CancellationToken cancellationToken)
    {
        var dto = await service.GetCinemaAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<CinemaDto>> Create(CinemaRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateCinemaAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.CinemaId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CinemaDto>> Update(int id, CinemaRequest request, CancellationToken cancellationToken)
    {
        var dto = await service.UpdateCinemaAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<CinemaDto>> Patch(int id, CinemaPatch request, CancellationToken cancellationToken)
    {
        var dto = await service.PatchCinemaAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return await service.DeleteCinemaAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
