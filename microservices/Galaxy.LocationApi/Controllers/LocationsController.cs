using System.ComponentModel.DataAnnotations;
using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.LocationApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.LocationApi.Controllers;

/// <summary>
/// Full REST surface for a resource: GET (list, get), POST (batch, create), PUT and DELETE. Controllers that support only
/// some verbs should implement the individual interfaces instead.
/// <para>The read actions every API controller exposes are implemented directly by each controller (there is no shared base class,
/// so each API can use its own read strategy) and let callers and tests depend on, or mock, the contract rather than a concrete controller.
/// Routing and validation attributes belong on the implementing methods, because MVC does not read them from interfaces.
/// This API defines <see cref="LocationFilter"/> (use <see cref="NoFilter"/> when a resource has none) for filtering locations by supported fields, including country code.</para>
/// <para>POST: creates a resource. Apply <c>[HttpPost]</c> and validation attributes on the implementing method.</para>
/// <para>PUT: replaces a resource. Apply <c>[HttpPut("{id}")]</c> and validation attributes on the implementing method.</para>
/// <para>DELETE: removes a resource. Apply <c>[HttpDelete("{id}")]</c> on the implementing method.</para>
/// </summary>
[ApiController]
[Route("v1/locations")]
public sealed class LocationsController(ILocationEntityService service)
    : ControllerBase, IRestController<Guid, LocationResponse, LocationFilter, LocationRequest, LocationRequest>
{
    [HttpGet]
    public Task<PagedResult<LocationResponse>> List(
        [FromQuery] LocationFilter filter,
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        service.ListLocationsAsync(filter, page, pageSize, cancellationToken);

    [HttpPost("batch")]
    public Task<IReadOnlyList<LocationResponse>> Batch(
        [FromBody, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] Guid[] ids,
        CancellationToken cancellationToken) =>
        service.GetLocationsAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<LocationResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        var response = await service.GetLocationAsync(id, cancellationToken);
        if (response is null)
        {
            return NotFound();
        }

        return response;
    }

    [HttpPost]
    public async Task<ActionResult<LocationResponse>> Create(LocationRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateLocationAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.LocationId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<LocationResponse>> Update(Guid id, LocationRequest request, CancellationToken cancellationToken)
    {
        var response = await service.UpdateLocationAsync(id, request, cancellationToken);
        if (response is null)
        {
            return NotFound();
        }

        return response;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        return await service.DeleteLocationAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
