using CardGenerator.Application.Queries.GetOnboardingSession;
using CardGenerator.Application.Interfaces;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.GetOnboardingSession;

public class GetOnboardingSessionByProjectQueryHandler : IRequestHandler<GetOnboardingSessionByProjectQuery, OnboardingSessionDto?>
{
    private readonly IOnboardingSessionRepository _repository;
    private readonly IProjectRepository _projectRepository;
    private readonly ICurrentUser _currentUser;

    public GetOnboardingSessionByProjectQueryHandler(IOnboardingSessionRepository repository, IProjectRepository projectRepository, ICurrentUser currentUser)
    {
        _repository = repository;
        _projectRepository = projectRepository;
        _currentUser = currentUser;
    }

    public async Task<OnboardingSessionDto?> Handle(GetOnboardingSessionByProjectQuery request, CancellationToken cancellationToken)
    {
        var ownerId = _currentUser.Id
            ?? throw new UnauthorizedAccessException("Usuário não autenticado.");
        var project = await _projectRepository.GetByIdForOwnerAsync(request.ProjectId, ownerId, cancellationToken);
        var session = project == null ? null : await _repository.GetByProjectIdAsync(request.ProjectId, cancellationToken);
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
