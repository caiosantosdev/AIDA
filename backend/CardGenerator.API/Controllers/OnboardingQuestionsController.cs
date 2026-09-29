using CardGenerator.Application.Commands.UpdateOnboardingQuestion;
using CardGenerator.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CardGenerator.API.Controllers;

[ApiController]
[Route("api/onboarding-questions")]
public class OnboardingQuestionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public OnboardingQuestionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public record UpdateAnswerRequest(string AnswerText);

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAnswer(Guid id, [FromBody] UpdateAnswerRequest request)
    {
        try
        {
            var result = await _mediator.Send(new UpdateOnboardingQuestionAnswerCommand(id, request.AnswerText));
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
