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
/// This resource uses <see cref="NoFilter"/> because it has no resource filters; callers can still page the collection without filtering it.</para>
/// <para>POST: creates a resource. Apply <c>[HttpPost]</c> and validation attributes on the implementing method.</para>
/// <para>PUT: replaces a resource. Apply <c>[HttpPut("{id}")]</c> and validation attributes on the implementing method.</para>
/// <para>PATCH: partially updates a resource. Apply <c>[HttpPatch("{id}")]</c> and validation attributes on the implementing method.</para>
/// <para>DELETE: removes a resource. Apply <c>[HttpDelete("{id}")]</c> on the implementing method.</para>
/// </summary>
[ApiController]
[Route("seat-matrix-templates")]
public sealed class SeatMatrixTemplatesController(ISeatMatrixTemplateEntityService service)
    : ControllerBase, IRestController<Guid, SeatMatrixTemplateDto, NoFilter, SeatMatrixTemplateRequest, SeatMatrixTemplateRequest, SeatMatrixTemplatePatch>
{
    [HttpGet]
    public Task<PagedResult<SeatMatrixTemplateDto>> List(
        [FromQuery] NoFilter filter,
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        service.ListTemplatesAsync(filter, page, pageSize, cancellationToken);

    [HttpGet("batch")]
    public Task<IReadOnlyList<SeatMatrixTemplateDto>> Batch(
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] Guid[] ids,
        CancellationToken cancellationToken) =>
        service.GetTemplatesAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<SeatMatrixTemplateDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var dto = await service.GetTemplateAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<SeatMatrixTemplateDto>> Create(SeatMatrixTemplateRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateTemplateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.TemplateId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SeatMatrixTemplateDto>> Update(Guid id, SeatMatrixTemplateRequest request, CancellationToken cancellationToken)
    {
        var dto = await service.UpdateTemplateAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<SeatMatrixTemplateDto>> Patch(Guid id, SeatMatrixTemplatePatch request, CancellationToken cancellationToken)
    {
        var dto = await service.PatchTemplateAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        return await service.DeleteTemplateAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
