using CardGenerator.Application.Commands.UpdateProject;
using CardGenerator.Application.Interfaces;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.UpdateProject;

public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand, UpdateProjectResult>
{
    private readonly IProjectRepository _projectRepository;
    private readonly ICurrentUser _currentUser;

    public UpdateProjectCommandHandler(IProjectRepository projectRepository, ICurrentUser currentUser)
    {
        _projectRepository = projectRepository;
        _currentUser = currentUser;
    }

    public async Task<UpdateProjectResult> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var ownerId = _currentUser.GetRequiredId();

        var project = await _projectRepository.GetByIdForOwnerAsync(request.Id, ownerId, cancellationToken);
        if (project == null)
            throw new KeyNotFoundException($"Projeto com Id '{request.Id}' não encontrado.");

        project.UpdateName(request.Name);
        project.UpdateScope(request.Scope);
        project.UpdateDescription(request.Description);

        _projectRepository.Update(project);
        await _projectRepository.SaveChangesAsync(cancellationToken);

        return new UpdateProjectResult(
            project.Id,
            project.Name,
            project.Scope,
            project.Description,
            project.UpdatedAt);
    }
}
