using CardGenerator.Domain.Common;
using CardGenerator.Domain.Exceptions;

namespace CardGenerator.Domain.Entities;

public class Chat : AuditableEntity
{
    private readonly List<TicketDraft> _ticketDrafts = new();
    private readonly List<GrillMeQuestion> _grillMeQuestions = new();

    public const int MaxGrillMeRounds = 2;

    public Guid ProjectId { get; private set; }
    public Project? Project { get; private set; }
    public string UserInput { get; private set; } = string.Empty;
    public int CurrentRound { get; private set; } = 1;
    public int LastAssignedGrillMeOrder { get; private set; } = 0;

    public IReadOnlyCollection<TicketDraft> TicketDrafts => _ticketDrafts.AsReadOnly();
    public IReadOnlyCollection<GrillMeQuestion> GrillMeQuestions => _grillMeQuestions.AsReadOnly();

    public bool IsPending => _ticketDrafts.Count == 0;

    public Chat(Guid projectId, string userInput) : base()
    {
        if (projectId == Guid.Empty)
            throw new DomainException("O ID do projeto é obrigatório.");

        if (string.IsNullOrWhiteSpace(userInput))
            throw new DomainException("O input do usuário não pode ser vazio.");

        ProjectId = projectId;
        UserInput = userInput.Trim();
    }

    protected Chat() : base()
    {
    }

    public TicketDraft AddTicketDraft(int ticketNumber, string title, string content)
    {
        var draft = new TicketDraft(Id, ticketNumber, title, content);
        _ticketDrafts.Add(draft);
        Touch();
        return draft;
    }

    public GrillMeQuestion AddGrillMeQuestion(string text, string? reason = null, string? suggestedAnswer = null)
    {
        if (!IsPending)
            throw new ChatAlreadyConcludedException("Este chat já teve os tickets gerados.");

        var order = LastAssignedGrillMeOrder + 1;
        LastAssignedGrillMeOrder = order;
        var question = new GrillMeQuestion(Id, order, text, reason, suggestedAnswer);
        _grillMeQuestions.Add(question);
        Touch();
        return question;
    }

    public void AdvanceToNextGrillMeRound()
    {
        if (!IsPending)
            throw new ChatAlreadyConcludedException("Este chat já teve os tickets gerados.");

        if (CurrentRound >= MaxGrillMeRounds)
            throw new DomainException($"O Grill Me já atingiu o limite máximo de rodadas ({MaxGrillMeRounds}).");

        CurrentRound++;
        Touch();
    }

    public void SelectTicketDraft(Guid ticketDraftId, string? title = null, string? content = null)
    {
        var draftToSelect = _ticketDrafts.FirstOrDefault(d => d.Id == ticketDraftId)
            ?? throw new DomainException("Rascunho de ticket não encontrado neste chat.");

        if (title != null || content != null)
        {
            var newTitle = title ?? draftToSelect.Title;
            var newContent = content ?? draftToSelect.Content;
            draftToSelect.UpdateContent(newTitle, newContent);
        }

        foreach (var draft in _ticketDrafts.Where(d => d.TicketNumber == draftToSelect.TicketNumber && d.Id != ticketDraftId))
        {
            draft.Unchoose();
        }

        draftToSelect.Choose();
        Touch();
    }

    public void AnswerGrillMeQuestion(Guid questionId, string answer)
    {
        if (!IsPending)
            throw new ChatAlreadyConcludedException("Este chat já teve os tickets gerados.");

        var question = _grillMeQuestions.FirstOrDefault(q => q.Id == questionId)
            ?? throw new DomainException("Pergunta do Grill Me não encontrada neste chat.");

        question.RegisterAnswer(answer);
        Touch();
    }

    public void DiscardUnansweredGrillMeQuestions()
    {
        if (!IsPending)
            throw new ChatAlreadyConcludedException("Este chat já teve os tickets gerados.");

        _grillMeQuestions.RemoveAll(q => !q.IsAnswered);
        Touch();
    }
}
