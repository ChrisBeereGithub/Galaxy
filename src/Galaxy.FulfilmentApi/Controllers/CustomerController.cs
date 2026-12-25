using System.ComponentModel.DataAnnotations;
using Galaxy.FulfilmentApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Controller;
using Galaxy.FulfilmentApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.FulfilmentApi.Controllers;

/// <summary>
/// Full REST surface for a resource: GET (list, batch, get), POST, PUT, PATCH and DELETE. Controllers that support only
/// some verbs should implement the individual interfaces instead.
/// <para>The read actions every API controller exposes are implemented directly by each controller (there is no shared base class,
/// so each API can use its own read strategy) and let callers and tests depend on, or mock, the contract rather than a concrete controller.
/// Routing and validation attributes belong on the implementing methods, because MVC does not read them from interfaces.
/// This API defines <see cref="CustomerFilter"/> (use <see cref="NoFilter"/> when a resource has none) for filtering customers by supported fields, including email and guest status.</para>
/// <para>POST: creates a resource. Apply <c>[HttpPost]</c> and validation attributes on the implementing method.</para>
/// <para>PUT: replaces a resource. Apply <c>[HttpPut("{id}")]</c> and validation attributes on the implementing method.</para>
/// <para>PATCH: partially updates a resource. Apply <c>[HttpPatch("{id}")]</c> and validation attributes on the implementing method.</para>
/// <para>DELETE: removes a resource. Apply <c>[HttpDelete("{id}")]</c> on the implementing method.</para>
/// </summary>
[ApiController]
[Route("customers")]
public sealed class CustomerController(IFulfilmentService service)
    : ControllerBase, IRestController<Guid, CustomerDto, CustomerFilter, CustomerRequest, CustomerRequest, CustomerPatch>
{
    [HttpGet]
    public Task<PagedResult<CustomerDto>> List(
        [FromQuery] CustomerFilter filter,
        [Range(1, ReadLimits.MaxPage)] int page = 1,
        [Range(1, ReadLimits.MaxPageSize)] int pageSize = ReadLimits.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        service.ListCustomersAsync(filter, page, pageSize, cancellationToken);

    [HttpGet("batch")]
    public Task<IReadOnlyList<CustomerDto>> Batch(
        [FromQuery, MinLength(1), MaxLength(ReadLimits.MaxBatchSize)] Guid[] ids,
        CancellationToken cancellationToken) =>
        service.GetCustomersAsync(ids, cancellationToken);

    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var dto = await service.GetCustomerAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(CustomerRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateCustomerAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.CustomerId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CustomerDto>> Update(Guid id, CustomerRequest request, CancellationToken cancellationToken)
    {
        var dto = await service.UpdateCustomerAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<CustomerDto>> Patch(Guid id, CustomerPatch request, CancellationToken cancellationToken)
    {
        var dto = await service.PatchCustomerAsync(id, request, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return dto;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        return await service.DeleteCustomerAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
