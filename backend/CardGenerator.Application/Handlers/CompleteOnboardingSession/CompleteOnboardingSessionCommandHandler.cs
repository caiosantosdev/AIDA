using CardGenerator.Application.Commands.CompleteOnboardingSession;
using CardGenerator.Application.Queries.GetOnboardingSession;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Application.Interfaces;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.CompleteOnboardingSession;

public class CompleteOnboardingSessionCommandHandler : IRequestHandler<CompleteOnboardingSessionCommand, OnboardingSessionDto>
{
    private readonly IOnboardingSessionRepository _repository;
    private readonly IProjectRepository _projectRepository;
    private readonly ICurrentUser _currentUser;

    public CompleteOnboardingSessionCommandHandler(IOnboardingSessionRepository repository, IProjectRepository projectRepository, ICurrentUser currentUser)
    {
        _repository = repository;
        _projectRepository = projectRepository;
        _currentUser = currentUser;
    }

    public async Task<OnboardingSessionDto> Handle(CompleteOnboardingSessionCommand request, CancellationToken cancellationToken)
    {
        var ownerId = _currentUser.Id
            ?? throw new UnauthorizedAccessException("Usuário não autenticado.");
        var project = await _projectRepository.GetByIdForOwnerAsync(request.ProjectId, ownerId, cancellationToken);
        var session = project == null ? null : await _repository.GetByProjectIdAsync(request.ProjectId, cancellationToken);
        if (session == null)
            throw new KeyNotFoundException($"Sessão de onboarding para o projeto '{request.ProjectId}' não encontrada.");

        var answersDict = request.Answers.ToDictionary(a => a.QuestionId, a => a.AnswerText);

        foreach (var question in session.Questions)
        {
            if (answersDict.TryGetValue(question.Id, out var answerText) && !string.IsNullOrWhiteSpace(answerText))
            {
                question.Answer(answerText);
            }
        }

        // Domain validation: throws DomainException if any question is not answered or if already completed
        session.Complete();

        await _repository.SaveChangesAsync(cancellationToken);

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
