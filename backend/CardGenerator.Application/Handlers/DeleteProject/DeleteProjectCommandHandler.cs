using CardGenerator.Application.Commands.DeleteProject;
using CardGenerator.Application.Interfaces;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.DeleteProject;

public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand>
{
    private readonly IProjectRepository _projectRepository;
    private readonly ICurrentUser _currentUser;

    public DeleteProjectCommandHandler(IProjectRepository projectRepository, ICurrentUser currentUser)
    {
        _projectRepository = projectRepository;
        _currentUser = currentUser;
    }

    public async Task Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var ownerId = _currentUser.Id
            ?? throw new UnauthorizedAccessException("Usuário não autenticado.");

        var project = await _projectRepository.GetByIdForOwnerAsync(request.Id, ownerId, cancellationToken);
        if (project == null)
            throw new KeyNotFoundException($"Projeto com Id '{request.Id}' não encontrado.");

        _projectRepository.Delete(project);
        await _projectRepository.SaveChangesAsync(cancellationToken);
    }
}
