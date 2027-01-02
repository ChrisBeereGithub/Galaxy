using System.ComponentModel.DataAnnotations;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.ShowtimeApi.Services;
using Galaxy.ShowtimeApi.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.ShowtimeApi.Controllers;

/// <summary>
/// Full REST surface for a resource: GET (list, get), POST (batch, create), PUT and DELETE. Controllers that support only
/// some verbs should implement the individual interfaces instead.
/// <para>The read actions every API controller exposes are implemented directly by each controller (there is no shared base class,
/// so each API can use its own read strategy) and let callers and tests depend on, or mock, the contract rather than a concrete controller.
/// Routing and validation attributes belong on the implementing methods, because MVC does not read them from interfaces.
/// Each API defines its own <see cref="ShowtimeFilter"/> (use <see cref="NoFilter"/> when a resource has none) so a frontend caller can
/// select related rows by foreign key without paging a whole collection.</para>
/// <para>POST: creates a resource. Apply <c>[HttpPost]</c> and validation attributes on the implementing method.</para>
/// <para>PUT: replaces a resource. Apply <c>[HttpPut("{id}")]</c> and validation attributes on the implementing method.</para>
/// <para>DELETE: removes a resource. Apply <c>[HttpDelete("{id}")]</c> on the implementing method.</para>
/// </summary>
[ApiController]
[Route("v1/showtimes")]
public sealed class ShowtimesController(IShowtimeEntityService service)
    : ControllerBase, IRestController<Guid, ShowtimeResponse, ShowtimeFilter, ShowtimeRequest, ShowtimeRequest>
{
    [HttpGet]
    public Task<PagedResult<ShowtimeResponse>> List(
        [FromQuery] ShowtimeFilter filter,
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        service.ListShowtimesAsync(filter, page, pageSize, cancellationToken);

    [HttpPost("batch")]
    public Task<IReadOnlyList<ShowtimeResponse>> Batch(
        [FromBody, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] Guid[] ids,
        CancellationToken cancellationToken) =>
        service.GetShowtimesAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<ShowtimeResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        var dto = await service.GetShowtimeAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<ShowtimeResponse>> Create(ShowtimeRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateShowtimeAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.ShowtimeId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ShowtimeResponse>> Update(Guid id, ShowtimeRequest request, CancellationToken cancellationToken)
    {
        var dto = await service.UpdateShowtimeAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        return await service.DeleteShowtimeAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
