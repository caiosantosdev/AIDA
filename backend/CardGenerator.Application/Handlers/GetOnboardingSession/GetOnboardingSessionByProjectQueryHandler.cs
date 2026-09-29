using CardGenerator.Application.Queries.GetOnboardingSession;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.GetOnboardingSession;

public class GetOnboardingSessionByProjectQueryHandler : IRequestHandler<GetOnboardingSessionByProjectQuery, OnboardingSessionDto?>
{
    private readonly IOnboardingSessionRepository _repository;

    public GetOnboardingSessionByProjectQueryHandler(IOnboardingSessionRepository repository)
    {
        _repository = repository;
    }

    public async Task<OnboardingSessionDto?> Handle(GetOnboardingSessionByProjectQuery request, CancellationToken cancellationToken)
    {
        var session = await _repository.GetByProjectIdAsync(request.ProjectId, cancellationToken);
        if (session == null)
            return null;

        var questionsDto = session.Questions
            .OrderBy(q => q.Order)
            .Select(q => new OnboardingQuestionDto(
                q.Id,
                q.QuestionText,
                q.AnswerText,
                q.ProjectPart.ToString(),
                q.Order))
            .ToList();

        return new OnboardingSessionDto(
            session.Id,
            session.ProjectId,
            session.IsCompleted,
            session.CompletedAt,
            questionsDto);
    }
}
