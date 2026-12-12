namespace NexDesk.Api.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexDesk.Application.Sales.Commands;
using NexDesk.Application.Sales.Models;
using NexDesk.Application.Sales.Queries;
using NexDesk.Application.Common.Models;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class SalesController : ControllerBase
{
    private readonly IMediator _mediator;

    public SalesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("orders")]
    public async Task<ActionResult<ApiResponse<List<SalesOrderDto>>>> GetSalesOrders()
    {
        var result = await _mediator.Send(new GetSalesOrdersQuery());
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<List<SalesOrderDto>>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<List<SalesOrderDto>>.Fail(result.Error.Message));
    }

    [HttpPost("orders")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateSalesOrder(CreateSalesOrderCommand command)
    {
        var result = await _mediator.Send(command);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<Guid>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
    }
}
