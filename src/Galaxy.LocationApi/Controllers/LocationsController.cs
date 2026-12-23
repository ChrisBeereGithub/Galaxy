using System.ComponentModel.DataAnnotations;
using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.LocationApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.LocationApi.Controllers;

[ApiController]
[Route("locations")]
public sealed class LocationsController(ILocationService service)
    : ControllerBase, IRestController<int, LocationDto, LocationFilter, LocationRequest, LocationRequest, LocationPatch>
{
    [HttpGet]
    public Task<PagedResult<LocationDto>> List(
        [FromQuery] LocationFilter filter,
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        service.ListLocationsAsync(filter, page, pageSize, cancellationToken);

    [HttpGet("batch")]
    public Task<IReadOnlyList<LocationDto>> Batch(
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] int[] ids,
        CancellationToken cancellationToken) =>
        service.GetLocationsAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<LocationDto>> Get(int id, CancellationToken cancellationToken)
    {
        var dto = await service.GetLocationAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<LocationDto>> Create(LocationRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateLocationAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.LocationId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<LocationDto>> Update(int id, LocationRequest request, CancellationToken cancellationToken)
    {
        var dto = await service.UpdateLocationAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<LocationDto>> Patch(int id, LocationPatch request, CancellationToken cancellationToken)
    {
        var dto = await service.PatchLocationAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return await service.DeleteLocationAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
