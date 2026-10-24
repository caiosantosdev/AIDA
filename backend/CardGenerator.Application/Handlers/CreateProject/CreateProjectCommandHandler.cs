using CardGenerator.Application.Commands.CreateProject;
using CardGenerator.Application.Interfaces;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.CreateProject;

public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, CreateProjectResult>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IIaService _iaService;
    private readonly ICurrentUser _currentUser;

    public CreateProjectCommandHandler(IProjectRepository projectRepository, IIaService iaService, ICurrentUser currentUser)
    {
        _projectRepository = projectRepository;
        _iaService = iaService;
        _currentUser = currentUser;
    }

    public async Task<CreateProjectResult> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var ownerId = _currentUser.Id
            ?? throw new UnauthorizedAccessException("Usuário não autenticado.");

        var project = new Project(request.Name, request.Scope, ownerId);
        var session = project.CreateOnboardingSession();

        var questionSeeds = await _iaService.GenerateOnboardingQuestionsAsync(
            project.Name,
            project.Scope,
            cancellationToken);

        foreach (var seed in questionSeeds)
        {
            session.AddQuestion(seed.QuestionText, seed.ProjectPart, seed.Order);
        }

        await _projectRepository.AddAsync(project, cancellationToken);
        await _projectRepository.SaveChangesAsync(cancellationToken);

        return new CreateProjectResult(
            project.Id,
            project.Name,
            project.Scope,
            session.Id,
            project.CreatedAt);
    }
}
