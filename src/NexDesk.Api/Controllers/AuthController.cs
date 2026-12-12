namespace NexDesk.Api.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexDesk.Application.Common.Models;
using NexDesk.Application.Identity.Commands;
using NexDesk.Application.Identity.Queries;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<TokenResponse>>> Login(LoginCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<TokenResponse>.Fail(result.Error.Message));
        }

        return Ok(ApiResponse<TokenResponse>.Ok(result.Value));
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<TokenResponse>>> Refresh(RefreshTokenCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<TokenResponse>.Fail(result.Error.Message));
        }

        return Ok(ApiResponse<TokenResponse>.Ok(result.Value));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetCurrentUser()
    {
        var result = await _mediator.Send(new GetCurrentUserQuery());
        
        if (result.IsFailure)
        {
            return NotFound(ApiResponse<UserDto>.Fail(result.Error.Message));
        }

        return Ok(ApiResponse<UserDto>.Ok(result.Value));
    }
}
