using MediatR;

namespace CardGenerator.Application.Queries.GetOnboardingSession;

public record OnboardingQuestionDto(
    Guid Id,
    string QuestionText,
    string? AnswerText,
    string ProjectPart,
    int Order);

public record OnboardingSessionDto(
    Guid Id,
    Guid ProjectId,
    string? ProjectDescription,
    bool IsCompleted,
    DateTime? CompletedAt,
    List<OnboardingQuestionDto> Questions);

public record GetOnboardingSessionByProjectQuery(Guid ProjectId) : IRequest<OnboardingSessionDto?>;
