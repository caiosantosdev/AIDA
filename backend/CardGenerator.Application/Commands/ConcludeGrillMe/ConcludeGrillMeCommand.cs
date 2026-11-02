using CardGenerator.Application.Queries.GetChatTickets;
using MediatR;

namespace CardGenerator.Application.Commands.ConcludeGrillMe;

public record ConcludeGrillMeAnswerInput(Guid QuestionId, string? Answer);

public record ConcludeGrillMeCommand(
    Guid ChatId,
    List<ConcludeGrillMeAnswerInput> Answers) : IRequest<ConcludeGrillMeResult>;
