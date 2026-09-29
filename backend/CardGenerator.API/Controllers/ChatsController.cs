using CardGenerator.Application.Commands.SelectTicketDrafts;
using CardGenerator.Application.Queries.GetChatTickets;
using CardGenerator.Domain.Exceptions;
using MediatR;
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
