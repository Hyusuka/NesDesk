namespace NexDesk.Api.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexDesk.Application.Assets.Commands;
using NexDesk.Application.Assets.Models;
using NexDesk.Application.Assets.Queries;
using NexDesk.Application.Common.Models;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class AssetsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AssetsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<AssetDto>>>> GetAssets()
    {
        var result = await _mediator.Send(new GetAssetsQuery());
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<List<AssetDto>>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<List<AssetDto>>.Fail(result.Error.Message));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateAsset(CreateAssetCommand command)
    {
        var result = await _mediator.Send(command);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<Guid>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
    }
}
