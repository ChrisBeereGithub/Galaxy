using System.ComponentModel.DataAnnotations;
using Galaxy.CustomerApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.CustomerApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.CustomerApi.Controllers;

[ApiController]
[Route("customers")]
public sealed class CustomersController(ICustomerService service)
    : ControllerBase, IRestController<int, CustomerDto, CustomerFilter, CustomerRequest, CustomerRequest, CustomerPatch>
{
    [HttpGet]
    public Task<PagedResult<CustomerDto>> List(
        [FromQuery] CustomerFilter filter,
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        service.ListAsync(filter, page, pageSize, cancellationToken);

    [HttpGet("batch")]
    public Task<IReadOnlyList<CustomerDto>> Batch(
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] int[] ids,
        CancellationToken cancellationToken) =>
        service.GetManyAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDto>> Get(int id, CancellationToken cancellationToken)
    {
        var dto = await service.GetAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(CustomerRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.CustomerId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CustomerDto>> Update(int id, CustomerRequest request, CancellationToken cancellationToken)
    {
        var dto = await service.UpdateAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<CustomerDto>> Patch(int id, CustomerPatch request, CancellationToken cancellationToken)
    {
        var dto = await service.PatchAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return await service.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
