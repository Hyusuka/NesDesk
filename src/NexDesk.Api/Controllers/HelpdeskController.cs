namespace NexDesk.Api.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexDesk.Application.Common.Models;
using NexDesk.Application.Helpdesk.Commands;
using NexDesk.Application.Helpdesk.Models;
using NexDesk.Application.Helpdesk.Queries;
using NexDesk.Domain.Helpdesk.Enums;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class HelpdeskController : ControllerBase
{
    private readonly IMediator _mediator;

    public HelpdeskController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("tickets")]
    public async Task<ActionResult<ApiResponse<List<TicketDto>>>> GetTickets(
        [FromQuery] TicketStatus? status = null,
        [FromQuery] TicketPriority? priority = null,
        [FromQuery] TicketCategory? category = null,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetTicketsQuery(status, priority, category, search), cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<List<TicketDto>>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<List<TicketDto>>.Fail(result.Error.Message));
    }

    [HttpGet("tickets/{id:guid}")]
    public async Task<ActionResult<ApiResponse<TicketDetailDto>>> GetTicketById(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetTicketByIdQuery(id), cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<TicketDetailDto>.Ok(result.Value));
        }
        if (result.Error.Code == "Ticket.NotFound")
        {
            return NotFound(ApiResponse<TicketDetailDto>.Fail(result.Error.Message));
        }
        return BadRequest(ApiResponse<TicketDetailDto>.Fail(result.Error.Message));
    }

    [HttpPost("tickets")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateTicket(CreateTicketCommand command, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<Guid>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
    }

    [HttpPost("tickets/{id:guid}/assign")]
    public async Task<ActionResult<ApiResponse>> AssignTicket(Guid id, AssignTicketRequest request, CancellationToken cancellationToken = default)
    {
        var command = new AssignTicketCommand
        {
            TicketId = id,
            AssigneeId = request.AssigneeId,
            ChangedById = request.ChangedById
        };

        var result = await _mediator.Send(command, cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse.Ok("Ticket assigned successfully."));
        }
        if (result.Error.Code == "Ticket.NotFound")
        {
            return NotFound(ApiResponse.Fail(result.Error.Message));
        }
        return BadRequest(ApiResponse.Fail(result.Error.Message));
    }

    [HttpPost("tickets/{id:guid}/status")]
    public async Task<ActionResult<ApiResponse>> UpdateTicketStatus(Guid id, UpdateTicketStatusRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateTicketStatusCommand
        {
            TicketId = id,
            Status = request.Status,
            ChangedById = request.ChangedById
        };

        var result = await _mediator.Send(command, cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse.Ok("Ticket status updated."));
        }
        if (result.Error.Code == "Ticket.NotFound")
        {
            return NotFound(ApiResponse.Fail(result.Error.Message));
        }
        return BadRequest(ApiResponse.Fail(result.Error.Message));
    }

    [HttpPost("tickets/{id:guid}/comments")]
    public async Task<ActionResult<ApiResponse<Guid>>> AddTicketComment(Guid id, AddTicketCommentRequest request, CancellationToken cancellationToken = default)
    {
        var command = new AddTicketCommentCommand
        {
            TicketId = id,
            AuthorId = request.AuthorId,
            Content = request.Content,
            IsInternal = request.IsInternal
        };

        var result = await _mediator.Send(command, cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<Guid>.Ok(result.Value));
        }
        if (result.Error.Code == "Ticket.NotFound")
        {
            return NotFound(ApiResponse<Guid>.Fail(result.Error.Message));
        }
        return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
    }

    [HttpGet("knowledge-articles")]
    public async Task<ActionResult<ApiResponse<List<KnowledgeArticleDto>>>> GetKnowledgeArticles(
        [FromQuery] string? category = null,
        [FromQuery] bool? publishedOnly = null,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetKnowledgeArticlesQuery(category, publishedOnly, search), cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<List<KnowledgeArticleDto>>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<List<KnowledgeArticleDto>>.Fail(result.Error.Message));
    }

    [HttpPost("knowledge-articles")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateKnowledgeArticle(CreateKnowledgeArticleCommand command, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<Guid>.Ok(result.Value));
        }
        return BadRequest(ApiResponse<Guid>.Fail(result.Error.Message));
    }

    [HttpPatch("knowledge-articles/{id:guid}/publish")]
    public async Task<ActionResult<ApiResponse>> SetKnowledgeArticlePublished(
        Guid id,
        [FromBody] SetPublishedRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new SetKnowledgeArticlePublishedCommand(id, request.IsPublished), cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(ApiResponse.Ok("Knowledge article publication status updated."));
        }
        if (result.Error.Code == "KnowledgeArticle.NotFound")
        {
            return NotFound(ApiResponse.Fail(result.Error.Message));
        }
        return BadRequest(ApiResponse.Fail(result.Error.Message));
    }
}

public record AssignTicketRequest(Guid AssigneeId, Guid? ChangedById = null);
public record UpdateTicketStatusRequest(TicketStatus Status, Guid? ChangedById = null);
public record AddTicketCommentRequest(string Content, bool IsInternal = false, Guid? AuthorId = null);
public record SetPublishedRequest(bool IsPublished);
