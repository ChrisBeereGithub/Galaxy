using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.ShowtimeApi.Services;
using Galaxy.ShowtimeApi.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.ShowtimeApi.Controllers;

[ApiController]
[Route("films")]
public sealed class FilmsController(IShowtimeService service)
    : ControllerBase, IRestController<int, FilmDto, FilmFilter, FilmRequest, FilmRequest, FilmPatch>
{
    [HttpGet]
    public Task<PagedResult<FilmDto>> List(
        [FromQuery] FilmFilter filter,
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        service.ListFilmsAsync(filter, page, pageSize, cancellationToken);

    [HttpGet("batch")]
    public Task<IReadOnlyList<FilmDto>> Batch(
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] int[] ids,
        CancellationToken cancellationToken) =>
        service.GetFilmsAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<FilmDto>> Get(int id, CancellationToken cancellationToken)
    {
        var dto = await service.GetFilmAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<FilmDto>> Create(FilmRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateFilmAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.FilmId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<FilmDto>> Update(int id, FilmRequest request, CancellationToken cancellationToken)
    {
        var dto = await service.UpdateFilmAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<FilmDto>> Patch(int id, FilmPatch request, CancellationToken cancellationToken)
    {
        var dto = await service.PatchFilmAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return await service.DeleteFilmAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
