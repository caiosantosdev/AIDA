using CardGenerator.Application.Queries.GetOnboardingSession;
using MediatR;

namespace CardGenerator.Application.Commands.UpdateOnboardingQuestion;

public record UpdateOnboardingQuestionAnswerCommand(
    Guid QuestionId,
    string AnswerText) : IRequest<OnboardingQuestionDto>;
