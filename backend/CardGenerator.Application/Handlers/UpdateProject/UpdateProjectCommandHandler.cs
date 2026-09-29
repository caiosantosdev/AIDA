using CardGenerator.Application.Commands.UpdateProject;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.UpdateProject;

public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand, UpdateProjectResult>
{
    private readonly IProjectRepository _projectRepository;

    public UpdateProjectCommandHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<UpdateProjectResult> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(request.Id, cancellationToken);
        if (project == null)
            throw new KeyNotFoundException($"Projeto com Id '{request.Id}' não encontrado.");

        project.UpdateName(request.Name);
        project.UpdateScope(request.Scope);

        _projectRepository.Update(project);
        await _projectRepository.SaveChangesAsync(cancellationToken);

        return new UpdateProjectResult(
            project.Id,
            project.Name,
            project.Scope,
            project.UpdatedAt);
    }
}
