using CardGenerator.Application.Commands.ConnectTrello;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CardGenerator.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IntegrationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public IntegrationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("trello/connect")]
    public async Task<IActionResult> ConnectTrello([FromBody] ConnectTrelloCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.ApiKey) ||
            string.IsNullOrWhiteSpace(command.AccessToken) ||
            string.IsNullOrWhiteSpace(command.BoardUrl))
        {
            return BadRequest("Todos os campos são obrigatórios.");
        }

        var result = await _mediator.Send(command);
        return Ok(result);
    }
}
