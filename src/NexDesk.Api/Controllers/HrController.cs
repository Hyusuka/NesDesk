namespace NexDesk.Api.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexDesk.Application.Common.Models;
using NexDesk.Application.HumanResources.Commands;
using NexDesk.Application.HumanResources.Models;
using NexDesk.Application.HumanResources.Queries;

[ApiController]
[Route("api/v1/hr")]
[Authorize]
public class HrController : ControllerBase
{
    private readonly IMediator _mediator;

    public HrController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // ─── Employees ───────────────────────────────────────────

    [HttpGet("employees")]
    public async Task<ActionResult<ApiResponse<List<EmployeeDto>>>> GetEmployees()
    {
        var result = await _mediator.Send(new GetEmployeesQuery());

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<List<EmployeeDto>>.Fail(result.Error.Message));
        }

        return Ok(ApiResponse<List<EmployeeDto>>.Ok(result.Value));
    }

    [HttpPost("employees")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateEmployee(CreateEmployeeCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
        }

        return CreatedAtAction(nameof(GetEmployees), ApiResponse<Guid>.Ok(result.Value));
    }
}
