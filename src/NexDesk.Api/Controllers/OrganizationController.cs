namespace NexDesk.Api.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexDesk.Application.Common.Models;
using NexDesk.Application.Organization.Commands;
using NexDesk.Application.Organization.Models;
using NexDesk.Application.Organization.Queries;

[ApiController]
[Route("api/v1/organization")]
[Authorize]
public class OrganizationController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrganizationController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // ─── Companies ───────────────────────────────────────────

    [HttpGet("companies")]
    public async Task<ActionResult<ApiResponse<List<CompanyDto>>>> GetCompanies()
    {
        var result = await _mediator.Send(new GetCompaniesQuery());

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<List<CompanyDto>>.Fail(result.Error.Message));
        }

        return Ok(ApiResponse<List<CompanyDto>>.Ok(result.Value));
    }

    [HttpPost("companies")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateCompany(CreateCompanyCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
        }

        return CreatedAtAction(nameof(GetCompanies), ApiResponse<Guid>.Ok(result.Value));
    }

    // ─── Departments ─────────────────────────────────────────

    [HttpGet("departments")]
    public async Task<ActionResult<ApiResponse<List<DepartmentDto>>>> GetDepartments([FromQuery] Guid? branchId)
    {
        var result = await _mediator.Send(new GetDepartmentsQuery(branchId));

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<List<DepartmentDto>>.Fail(result.Error.Message));
        }

        return Ok(ApiResponse<List<DepartmentDto>>.Ok(result.Value));
    }

    [HttpPost("departments")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateDepartment(CreateDepartmentCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
        }

        return CreatedAtAction(nameof(GetDepartments), ApiResponse<Guid>.Ok(result.Value));
    }
}
