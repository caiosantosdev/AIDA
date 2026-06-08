using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CardGenerator.Application.Commands.ProcessCard;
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
        {
            return BadRequest("O conteúdo da demanda não pode estar vazio.");
        }

        var result = await _mediator.Send(command);

        return Ok(result);
    }
}