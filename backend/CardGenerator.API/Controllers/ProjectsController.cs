using CardGenerator.Application.Commands.CreateProject;
using CardGenerator.Application.Queries.GetProjectScopes;
using CardGenerator.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CardGenerator.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProjectsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetProjects()
    {
        var result = await _mediator.Send(new CardGenerator.Application.Queries.GetProjects.GetProjectsQuery());
        return Ok(result);
    }

    [HttpGet("scopes")]
    public async Task<IActionResult> GetScopes()
    {
        var result = await _mediator.Send(new GetProjectScopesQuery());
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return StatusCode(201, result);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateProject(Guid id, [FromBody] CardGenerator.Application.Commands.UpdateProject.UpdateProjectCommand command)
    {
        try
        {
            var updateCommand = command with { Id = id };
            var result = await _mediator.Send(updateCommand);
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

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteProject(Guid id)
    {
        try
        {
            await _mediator.Send(new CardGenerator.Application.Commands.DeleteProject.DeleteProjectCommand(id));
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpGet("{id:guid}/onboarding")]
    public async Task<IActionResult> GetOnboarding(Guid id)
    {
        var result = await _mediator.Send(new CardGenerator.Application.Queries.GetOnboardingSession.GetOnboardingSessionByProjectQuery(id));
        if (result == null)
            return NotFound(new { error = "Sessão de onboarding não encontrada para este projeto." });
        return Ok(result);
    }

    public record CompleteOnboardingRequest(List<CardGenerator.Application.Commands.CompleteOnboardingSession.QuestionAnswerInput> Answers);

    [HttpPost("{id:guid}/onboarding/complete")]
    public async Task<IActionResult> CompleteOnboarding(Guid id, [FromBody] CompleteOnboardingRequest request)
    {
        try
        {
            var result = await _mediator.Send(new CardGenerator.Application.Commands.CompleteOnboardingSession.CompleteOnboardingSessionCommand(id, request.Answers));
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

    public record CreateChatRequest(string UserInput);

    [HttpPost("{projectId:guid}/chats")]
    public async Task<IActionResult> CreateChat(Guid projectId, [FromBody] CreateChatRequest request)
    {
        try
        {
            var result = await _mediator.Send(new CardGenerator.Application.Commands.CreateChat.CreateChatCommand(projectId, request.UserInput));
            return StatusCode(201, result);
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


