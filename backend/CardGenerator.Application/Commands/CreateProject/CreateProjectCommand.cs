using CardGenerator.Domain.Enums;
using MediatR;

namespace CardGenerator.Application.Commands.CreateProject;

public record CreateProjectResult(Guid Id, string Name, ProjectScope Scope, string? Description, Guid OnboardingSessionId, DateTime CreatedAt);

public record CreateProjectCommand(string Name, ProjectScope Scope, string? Description = null) : IRequest<CreateProjectResult>;
