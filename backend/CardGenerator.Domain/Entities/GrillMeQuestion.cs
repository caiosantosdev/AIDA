using CardGenerator.Domain.Common;
using CardGenerator.Domain.Exceptions;

namespace CardGenerator.Domain.Entities;

public class GrillMeQuestion : Entity
{
    public Guid ChatId { get; private set; }
    public Chat? Chat { get; private set; }

    public int Order { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public string? Reason { get; private set; }
    public string? SuggestedAnswer { get; private set; }

    /// <summary>Null significa que a pergunta ainda não foi respondida.</summary>
    public string? Answer { get; private set; }
    public DateTime? AnsweredAt { get; private set; }

    public bool IsAnswered => Answer is not null;

    public GrillMeQuestion(Guid chatId, int order, string text, string? reason = null, string? suggestedAnswer = null) : base()
    {
        if (chatId == Guid.Empty)
            throw new DomainException("O ID do chat é obrigatório.");

        if (order < 0)
            throw new DomainException("A ordem da pergunta deve ser maior ou igual a zero.");

        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException("O texto da pergunta não pode ser vazio.");

        ChatId = chatId;
        Order = order;
        Text = text.Trim();
        Reason = NormalizeOptional(reason);
        SuggestedAnswer = NormalizeOptional(suggestedAnswer);
    }

    protected GrillMeQuestion() : base()
    {
    }

    public void RegisterAnswer(string answer)
    {
        if (IsAnswered)
            throw new DomainException("A pergunta já foi respondida.");

        if (string.IsNullOrWhiteSpace(answer))
            throw new DomainException("A resposta não pode ser vazia.");

        Answer = answer.Trim();
        AnsweredAt = DateTime.UtcNow;
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

