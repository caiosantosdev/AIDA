using CardGenerator.Application.Interfaces;
using CardGenerator.Application.Queries.GetOnboardingSession;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.GetOnboardingSession;

public class GetOnboardingSessionByProjectQueryHandler : IRequestHandler<GetOnboardingSessionByProjectQuery, OnboardingSessionDto?>
{
    private readonly IOnboardingSessionRepository _repository;
    private readonly ICurrentUser _currentUser;

    public GetOnboardingSessionByProjectQueryHandler(IOnboardingSessionRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<OnboardingSessionDto?> Handle(GetOnboardingSessionByProjectQuery request, CancellationToken cancellationToken)
    {
        var ownerId = _currentUser.GetRequiredId();
        var session = await _repository.GetByProjectIdForOwnerAsync(request.ProjectId, ownerId, cancellationToken);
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
            session.Project?.Description,
            session.IsCompleted,
            session.CompletedAt,
            questionsDto);
    }
}
