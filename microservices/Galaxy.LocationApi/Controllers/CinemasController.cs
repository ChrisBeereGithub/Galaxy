using System.ComponentModel.DataAnnotations;
using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Writes.Controller;
using Galaxy.LocationApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.LocationApi.Controllers;

/// <summary>
/// Full REST surface for a resource: GET (list, get), POST (batch, create), PUT and DELETE. Controllers that support only
/// some verbs should implement the individual interfaces instead.
/// <para>The read actions every API controller exposes are implemented directly by each controller (there is no shared base class,
/// so each API can use its own read strategy) and let callers and tests depend on, or mock, the contract rather than a concrete controller.
/// Routing and validation attributes belong on the implementing methods, because MVC does not read them from interfaces.
/// The search endpoint accepts a <see cref="CinemaFilter"/> in the request body to select cinemas by location.</para>
/// <para>POST: creates a resource. Apply <c>[HttpPost]</c> and validation attributes on the implementing method.</para>
/// <para>PUT: replaces a resource. Apply <c>[HttpPut("{id}")]</c> and validation attributes on the implementing method.</para>
/// <para>DELETE: removes a resource. Apply <c>[HttpDelete("{id}")]</c> on the implementing method.</para>
/// </summary>
[ApiController]
[Route("v1/cinemas")]
public sealed class CinemasController(ICinemasEntityService service)
    : ControllerBase, ICreateController<CinemaResponse, CinemaRequest>, IUpdateController<Guid, CinemaResponse, CinemaRequest>, IDeleteController<Guid>
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<CinemaResponse>>> List(
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        if (Request.Query.ContainsKey("locationIds"))
            return BadRequest("Use POST /v1/cinemas/search to filter by location IDs.");

        return await service.ListCinemasAsync(new CinemaFilter(Page: page, PageSize: pageSize), cancellationToken);
    }

    [HttpPost("search")]
    public async Task<ActionResult<PagedResult<CinemaResponse>>> Search(
        [FromBody] CinemaFilter filter,
        CancellationToken cancellationToken = default)
    {
        if (Request.Query.Count > 0)
            return BadRequest("Search parameters must be supplied in the request body.");

        return await service.ListCinemasAsync(filter, cancellationToken);
    }

    [HttpPost("batch")]
    public Task<IReadOnlyList<CinemaResponse>> Batch(
        [FromBody, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] Guid[] ids,
        CancellationToken cancellationToken) =>
        service.GetCinemasAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<CinemaResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        var response = await service.GetCinemaAsync(id, cancellationToken);
        if (response is null)
        {
            return NotFound();
        }

        return response;
    }

    [HttpPost]
    public async Task<ActionResult<CinemaResponse>> Create(CinemaRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateCinemaAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.CinemaId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CinemaResponse>> Update(Guid id, CinemaRequest request, CancellationToken cancellationToken)
    {
        var response = await service.UpdateCinemaAsync(id, request, cancellationToken);
        if (response is null)
        {
            return NotFound();
        }

        return response;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        return await service.DeleteCinemaAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
