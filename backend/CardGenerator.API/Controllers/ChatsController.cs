using CardGenerator.Application.Commands.ConcludeGrillMe;
using CardGenerator.Application.Commands.SelectTicketDrafts;
using CardGenerator.Application.Queries.GetChatGrillMe;
using CardGenerator.Application.Queries.GetChatTickets;
using CardGenerator.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CardGenerator.API.Controllers;

[ApiController]
[Route("api/chats")]
public class ChatsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ChatsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id:guid}/tickets")]
    public async Task<IActionResult> GetTickets(Guid id)
    {
        try
        {
            var result = await _mediator.Send(new GetChatTicketsQuery(id));
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpGet("{id:guid}/grill-me")]
    public async Task<IActionResult> GetGrillMe(Guid id)
    {
        try
        {
            var result = await _mediator.Send(new GetChatGrillMeQuery(id));
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    public record ConcludeGrillMeRequest(List<ConcludeGrillMeAnswerInput>? Answers);

    [HttpPost("{id:guid}/grill-me-concluded")]
    public async Task<IActionResult> ConcludeGrillMe(Guid id, [FromBody] ConcludeGrillMeRequest? request)
    {
        try
        {
            var result = await _mediator.Send(new ConcludeGrillMeCommand(id, request?.Answers ?? new()));
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ChatAlreadyConcludedException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { error = ex.Message, errors = ex.Errors });
        }
        catch (IaException ex)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { error = ex.Message });
        }
    }

    public record ChooseTicketDraftsRequest(List<Guid> ChosenDraftIds);

    [HttpPut("{id:guid}/ticket-drafts/choose")]
    public async Task<IActionResult> ChooseDrafts(Guid id, [FromBody] ChooseTicketDraftsRequest request)
    {
        try
        {
            var result = await _mediator.Send(new SelectTicketDraftsCommand(id, request.ChosenDraftIds));
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
