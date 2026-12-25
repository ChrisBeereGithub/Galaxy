using System.ComponentModel.DataAnnotations;
using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.LocationApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.LocationApi.Controllers;

/// <summary>
/// Full REST surface for a resource: GET (list, batch, get), POST, PUT, PATCH and DELETE. Controllers that support only
/// some verbs should implement the individual interfaces instead.
/// <para>The read actions every API controller exposes are implemented directly by each controller (there is no shared base class,
/// so each API can use its own read strategy) and let callers and tests depend on, or mock, the contract rather than a concrete controller.
/// Routing and validation attributes belong on the implementing methods, because MVC does not read them from interfaces.
/// Each API defines its own <see cref="CinemaFilter"/> (use <see cref="NoFilter"/> when a resource has none) so a caller such as the BFF can
/// select related rows by foreign key without paging a whole collection.</para>
/// <para>POST: creates a resource. Apply <c>[HttpPost]</c> and validation attributes on the implementing method.</para>
/// <para>PUT: replaces a resource. Apply <c>[HttpPut("{id}")]</c> and validation attributes on the implementing method.</para>
/// <para>PATCH: partially updates a resource. Apply <c>[HttpPatch("{id}")]</c> and validation attributes on the implementing method.</para>
/// <para>DELETE: removes a resource. Apply <c>[HttpDelete("{id}")]</c> on the implementing method.</para>
/// </summary>
[ApiController]
[Route("cinemas")]
public sealed class CinemasController(ICinemasEntityService service)
    : ControllerBase, IRestController<Guid, CinemaDto, CinemaFilter, CinemaRequest, CinemaRequest, CinemaPatch>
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
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] Guid[] ids,
        CancellationToken cancellationToken) =>
        service.GetCinemasAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<CinemaDto>> Get(Guid id, CancellationToken cancellationToken)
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
    public async Task<ActionResult<CinemaDto>> Update(Guid id, CinemaRequest request, CancellationToken cancellationToken)
    {
        var dto = await service.UpdateCinemaAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<CinemaDto>> Patch(Guid id, CinemaPatch request, CancellationToken cancellationToken)
    {
        var dto = await service.PatchCinemaAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        return await service.DeleteCinemaAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
