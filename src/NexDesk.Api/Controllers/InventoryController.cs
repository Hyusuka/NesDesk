namespace NexDesk.Api.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexDesk.Application.Inventory.Commands;
using NexDesk.Application.Inventory.Models;
using NexDesk.Application.Inventory.Queries;
using NexDesk.Application.Common.Models;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public InventoryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("warehouses")]
    public async Task<ActionResult<ApiResponse<List<WarehouseDto>>>> GetWarehouses()
    {
        var result = await _mediator.Send(new GetWarehousesQuery());

        if (result.IsSuccess)
        {
            return Ok(ApiResponse<List<WarehouseDto>>.Ok(result.Value));
        }

        return BadRequest(ApiResponse<List<WarehouseDto>>.Fail(result.Error.Message));
    }

    [HttpPost("warehouses")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateWarehouse(CreateWarehouseCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsSuccess)
        {
            return Ok(ApiResponse<Guid>.Ok(result.Value));
        }

        return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
    }
    
    [HttpGet("levels")]
    public async Task<ActionResult<ApiResponse<List<InventoryItemDto>>>> GetInventoryLevels([FromQuery] Guid? warehouseId, [FromQuery] Guid? productId)
    {
        var result = await _mediator.Send(new GetInventoryLevelsQuery(warehouseId, productId));

        if (result.IsSuccess)
        {
            return Ok(ApiResponse<List<InventoryItemDto>>.Ok(result.Value));
        }

        return BadRequest(ApiResponse<List<InventoryItemDto>>.Fail(result.Error.Message));
    }
}
