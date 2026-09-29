using CardGenerator.Domain.Common;
using CardGenerator.Domain.Exceptions;

namespace CardGenerator.Domain.Entities;

public class Chat : AuditableEntity
{
    private readonly List<TicketDraft> _ticketDrafts = new();

    public Guid ProjectId { get; private set; }
    public Project? Project { get; private set; }
    public string UserInput { get; private set; } = string.Empty;

    public IReadOnlyCollection<TicketDraft> TicketDrafts => _ticketDrafts.AsReadOnly();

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

    public void SelectTicketDraft(Guid ticketDraftId)
    {
        var draftToSelect = _ticketDrafts.FirstOrDefault(d => d.Id == ticketDraftId)
            ?? throw new DomainException("Rascunho de ticket não encontrado neste chat.");

        foreach (var draft in _ticketDrafts.Where(d => d.TicketNumber == draftToSelect.TicketNumber && d.Id != ticketDraftId))
        {
            draft.Unchoose();
        }

        draftToSelect.Choose();
        Touch();
    }
}
