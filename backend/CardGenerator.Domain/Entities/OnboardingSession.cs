using CardGenerator.Domain.Common;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;

namespace CardGenerator.Domain.Entities;

public class OnboardingSession : AuditableEntity
{
    private readonly List<OnboardingQuestion> _questions = new();

    public Guid ProjectId { get; private set; }
    public Project? Project { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    public bool IsCompleted => CompletedAt.HasValue;
    public IReadOnlyCollection<OnboardingQuestion> Questions => _questions.AsReadOnly();

    public OnboardingSession(Guid projectId) : base()
    {
        if (projectId == Guid.Empty)
            throw new DomainException("O ID do projeto é obrigatório.");

        ProjectId = projectId;
    }

    protected OnboardingSession() : base()
    {
    }

    public OnboardingQuestion AddQuestion(string questionText, ProjectPart projectPart, int order)
    {
        if (IsCompleted)
            throw new DomainException("Não é possível adicionar perguntas a uma sessão já concluída.");

        var question = new OnboardingQuestion(Id, questionText, projectPart, order);
        _questions.Add(question);
        Touch();
        return question;
    }

    public void Complete()
    {
        if (IsCompleted)
            throw new DomainException("A sessão de onboarding já foi concluída.");

        if (_questions.Count == 0)
            throw new DomainException("A sessão de onboarding não possui perguntas cadastradas.");

        if (_questions.Any(q => string.IsNullOrWhiteSpace(q.AnswerText)))
            throw new DomainException("A sessão só pode ser concluída quando todas as perguntas forem respondidas.");

        CompletedAt = DateTime.UtcNow;
        Touch();
    }
}
