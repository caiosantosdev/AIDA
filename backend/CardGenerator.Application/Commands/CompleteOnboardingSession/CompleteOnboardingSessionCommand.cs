using CardGenerator.Application.Queries.GetOnboardingSession;
using MediatR;

namespace CardGenerator.Application.Commands.CompleteOnboardingSession;

public record QuestionAnswerInput(Guid QuestionId, string AnswerText);

public record CompleteOnboardingSessionCommand(
    Guid ProjectId,
    List<QuestionAnswerInput> Answers) : IRequest<OnboardingSessionDto>;
