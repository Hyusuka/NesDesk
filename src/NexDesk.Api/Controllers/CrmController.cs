namespace NexDesk.Api.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexDesk.Application.Common.Models;
using NexDesk.Application.Crm.Commands;
using NexDesk.Application.Crm.Models;
using NexDesk.Application.Crm.Queries;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class CrmController : ControllerBase
{
    private readonly IMediator _mediator;

    public CrmController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("customers")]
    public async Task<ActionResult<ApiResponse<List<CustomerDto>>>> GetCustomers()
    {
        var result = await _mediator.Send(new GetCustomersQuery());

        if (result.IsSuccess)
        {
            return Ok(ApiResponse<List<CustomerDto>>.Ok(result.Value));
        }

        return BadRequest(ApiResponse<List<CustomerDto>>.Fail(result.Error.Message));
    }

    [HttpPost("customers")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateCustomer(CreateCustomerCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsSuccess)
        {
            return Ok(ApiResponse<Guid>.Ok(result.Value));
        }

        return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
    }
}
