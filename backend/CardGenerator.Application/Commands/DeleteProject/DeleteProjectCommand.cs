using MediatR;

namespace CardGenerator.Application.Commands.DeleteProject;

public record DeleteProjectCommand(Guid Id) : IRequest;
