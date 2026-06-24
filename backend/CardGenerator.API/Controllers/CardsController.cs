using CardGenerator.Application.Commands.ProcessCard;
using CardGenerator.Application.Commands.GenerateTicketOptions;
using CardGenerator.Application.Commands.ConfirmFinalTicket;
using CardGenerator.Application.Queries.GetContextCards;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CardGenerator.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CardsController : ControllerBase
{
    private readonly IMediator _mediator;

    public CardsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("process")]
    public async Task<IActionResult> ProcessCard([FromBody] ProcessCardCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.RawContent))
            return BadRequest("O conteúdo da demanda não pode estar vazio.");

        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpGet("context-cards")]
    public async Task<IActionResult> GetContextCards()
    {
        var result = await _mediator.Send(new GetContextCardsQuery());
        return Ok(result);
    }

    [HttpPost("generate-ticket-options")]
    public async Task<IActionResult> GenerateTicketOptions([FromBody] GenerateTicketOptionsCommand command)
    {
        if (command.Evaluations == null || command.Evaluations.Count == 0)
            return BadRequest("A lista de avaliações não pode estar vazia.");

        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPost("confirm-final-ticket")]
    public async Task<IActionResult> ConfirmFinalTicket([FromBody] ConfirmFinalTicketCommand command)
    {
        if (command.SelectedTickets == null || command.SelectedTickets.Count == 0)
            return BadRequest("O conteúdo do ticket não pode estar vazio.");

        await _mediator.Send(command);
        return Ok(new { success = true });
    }
}