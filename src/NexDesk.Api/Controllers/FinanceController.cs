namespace NexDesk.Api.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexDesk.Application.Finance.Commands;
using NexDesk.Application.Finance.Models;
using NexDesk.Application.Finance.Queries;
using NexDesk.Application.Common.Models;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class FinanceController : ControllerBase
{
    private readonly IMediator _mediator;

    public FinanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("accounts")]
    public async Task<ActionResult<ApiResponse<List<AccountDto>>>> GetAccounts()
    {
        var result = await _mediator.Send(new GetAccountsQuery());
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<List<AccountDto>>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<List<AccountDto>>.Fail(result.Error.Message));
    }

    [HttpPost("accounts")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateAccount(CreateAccountCommand command)
    {
        var result = await _mediator.Send(command);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<Guid>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
    }
    
    [HttpPost("journal-entries")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateJournalEntry(CreateJournalEntryCommand command)
    {
        var result = await _mediator.Send(command);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<Guid>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
    }
}
