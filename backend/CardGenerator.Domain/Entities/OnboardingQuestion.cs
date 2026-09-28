using CardGenerator.Domain.Common;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;

namespace CardGenerator.Domain.Entities;

public class OnboardingQuestion : AuditableEntity
{
    public Guid OnboardingSessionId { get; private set; }
    public OnboardingSession? OnboardingSession { get; private set; }

    public string QuestionText { get; private set; } = string.Empty;
    public string? AnswerText { get; private set; }
    public ProjectPart ProjectPart { get; private set; }
    public int Order { get; private set; }

    public OnboardingQuestion(Guid onboardingSessionId, string questionText, ProjectPart projectPart, int order) : base()
    {
        if (onboardingSessionId == Guid.Empty)
            throw new DomainException("O ID da sessão de onboarding é obrigatório.");

        SetQuestionText(questionText);
        SetOrder(order);

        OnboardingSessionId = onboardingSessionId;
        ProjectPart = projectPart;
    }

    protected OnboardingQuestion() : base()
    {
    }

    public void Answer(string answerText)
    {
        if (string.IsNullOrWhiteSpace(answerText))
            throw new DomainException("A resposta não pode ser vazia.");

        AnswerText = answerText.Trim();
        Touch();
    }

    public void UpdateQuestionText(string questionText)
    {
        SetQuestionText(questionText);
        Touch();
    }

    public void UpdateOrder(int order)
    {
        SetOrder(order);
        Touch();
    }

    private void SetQuestionText(string questionText)
    {
        if (string.IsNullOrWhiteSpace(questionText))
            throw new DomainException("O texto da pergunta não pode ser vazio.");

        QuestionText = questionText.Trim();
    }

    private void SetOrder(int order)
    {
        if (order < 0)
            throw new DomainException("A ordem da pergunta deve ser maior ou igual a zero.");

        Order = order;
    }
}
