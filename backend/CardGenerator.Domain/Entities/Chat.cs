using CardGenerator.Domain.Common;
using CardGenerator.Domain.Exceptions;

namespace CardGenerator.Domain.Entities;

public class Chat : Entity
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

    public TicketDraft AddTicketDraft(string title, string content)
    {
        var draft = new TicketDraft(Id, title, content);
        _ticketDrafts.Add(draft);
        return draft;
    }
}
