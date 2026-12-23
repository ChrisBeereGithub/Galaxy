using System.ComponentModel.DataAnnotations;
using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.ServiceDefaults.Reads.Service;
using Galaxy.ServiceDefaults.Writes.Service;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.LocationApi.Controllers;

[ApiController]
[Route("cinemas")]
public sealed class CinemasController(
    IReadService<int, CinemaDto, CinemaFilter> service,
    IWriteService<int, CinemaDto, CinemaRequest, CinemaRequest, CinemaPatch> writer)
    : ControllerBase, IRestController<int, CinemaDto, CinemaFilter, CinemaRequest, CinemaRequest, CinemaPatch>
{
    [HttpGet]
    public Task<PagedResult<CinemaDto>> List(
        [FromQuery] CinemaFilter filter,
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        service.ListAsync(filter, page, pageSize, cancellationToken);

    [HttpGet("batch")]
    public Task<IReadOnlyList<CinemaDto>> Batch(
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] int[] ids,
        CancellationToken cancellationToken) =>
        service.GetManyAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<CinemaDto>> Get(int id, CancellationToken cancellationToken)
    {
        var dto = await service.GetAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<CinemaDto>> Create(CinemaRequest request, CancellationToken cancellationToken)
    {
        var created = await writer.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.CinemaId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CinemaDto>> Update(int id, CinemaRequest request, CancellationToken cancellationToken)
    {
        var dto = await writer.UpdateAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<CinemaDto>> Patch(int id, CinemaPatch request, CancellationToken cancellationToken)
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
