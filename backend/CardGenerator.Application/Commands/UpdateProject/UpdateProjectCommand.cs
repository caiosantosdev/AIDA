using CardGenerator.Domain.Enums;
using MediatR;

namespace CardGenerator.Application.Commands.UpdateProject;

public record UpdateProjectResult(Guid Id, string Name, ProjectScope Scope, string? Description, DateTime UpdatedAt);

public record UpdateProjectCommand(Guid Id, string Name, ProjectScope Scope, string? Description = null) : IRequest<UpdateProjectResult>;
