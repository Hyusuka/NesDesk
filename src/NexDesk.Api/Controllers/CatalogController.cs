namespace NexDesk.Api.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexDesk.Application.Catalog.Commands;
using NexDesk.Application.Catalog.Models;
using NexDesk.Application.Catalog.Queries;
using NexDesk.Application.Common.Models;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class CatalogController : ControllerBase
{
    private readonly IMediator _mediator;

    public CatalogController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("products")]
    public async Task<ActionResult<ApiResponse<List<ProductDto>>>> GetProducts()
    {
        var result = await _mediator.Send(new GetProductsQuery());

        if (result.IsSuccess)
        {
            return Ok(ApiResponse<List<ProductDto>>.Ok(result.Value));
        }

        return BadRequest(ApiResponse<List<ProductDto>>.Fail(result.Error.Message));
    }

    [HttpPost("products")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateProduct(CreateProductCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsSuccess)
        {
            return Ok(ApiResponse<Guid>.Ok(result.Value));
        }

        return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
    }
}
