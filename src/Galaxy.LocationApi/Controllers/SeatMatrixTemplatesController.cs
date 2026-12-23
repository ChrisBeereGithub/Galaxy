using System.ComponentModel.DataAnnotations;
using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.LocationApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.LocationApi.Controllers;

[ApiController]
[Route("seat-matrix-templates")]
public sealed class SeatMatrixTemplatesController(ILocationService service)
    : ControllerBase, IRestController<int, SeatMatrixTemplateDto, NoFilter, SeatMatrixTemplateRequest, SeatMatrixTemplateRequest, SeatMatrixTemplatePatch>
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
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] int[] ids,
        CancellationToken cancellationToken) =>
        service.GetTemplatesAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<SeatMatrixTemplateDto>> Get(int id, CancellationToken cancellationToken)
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
    public async Task<ActionResult<SeatMatrixTemplateDto>> Update(int id, SeatMatrixTemplateRequest request, CancellationToken cancellationToken)
    {
        var dto = await service.UpdateTemplateAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<SeatMatrixTemplateDto>> Patch(int id, SeatMatrixTemplatePatch request, CancellationToken cancellationToken)
    {
        var dto = await service.PatchTemplateAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return await service.DeleteTemplateAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
