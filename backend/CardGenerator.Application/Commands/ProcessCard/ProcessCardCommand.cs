using MediatR;

namespace CardGenerator.Application.Commands.ProcessCard;

public record ProcessCardCommand(Guid ProjectId, string UserInput) : IRequest<ProcessCardResult>;