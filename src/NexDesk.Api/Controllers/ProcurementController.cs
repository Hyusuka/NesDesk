namespace NexDesk.Api.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexDesk.Application.Procurement.Commands;
using NexDesk.Application.Procurement.Models;
using NexDesk.Application.Procurement.Queries;
using NexDesk.Application.Common.Models;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class ProcurementController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProcurementController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("suppliers")]
    public async Task<ActionResult<ApiResponse<List<SupplierDto>>>> GetSuppliers()
    {
        var result = await _mediator.Send(new GetSuppliersQuery());
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<List<SupplierDto>>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<List<SupplierDto>>.Fail(result.Error.Message));
    }

    [HttpPost("suppliers")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateSupplier(CreateSupplierCommand command)
    {
        var result = await _mediator.Send(command);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<Guid>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
    }
    
    [HttpGet("orders")]
    public async Task<ActionResult<ApiResponse<List<PurchaseOrderDto>>>> GetPurchaseOrders()
    {
        var result = await _mediator.Send(new GetPurchaseOrdersQuery());
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<List<PurchaseOrderDto>>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<List<PurchaseOrderDto>>.Fail(result.Error.Message));
    }

    [HttpPost("orders")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreatePurchaseOrder(CreatePurchaseOrderCommand command)
    {
        var result = await _mediator.Send(command);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<Guid>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
    }
}
