using CardGenerator.Domain.Common;
using CardGenerator.Domain.Exceptions;

namespace CardGenerator.Domain.Entities;

public class TicketDraft : AuditableEntity
{
    public Guid ChatId { get; private set; }
    public Chat? Chat { get; private set; }

    public int TicketNumber { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Content { get; private set; } = string.Empty;
    public bool IsChosen { get; private set; }

    public TicketDraft(Guid chatId, int ticketNumber, string title, string content) : base()
    {
        if (chatId == Guid.Empty)
            throw new DomainException("O ID do chat é obrigatório.");

        SetTicketNumber(ticketNumber);
        SetTitle(title);
        SetContent(content);

        ChatId = chatId;
        IsChosen = false;
    }

    protected TicketDraft() : base()
    {
    }

    public void SetTicketNumber(int ticketNumber)
    {
        if (ticketNumber < 1)
            throw new DomainException("O número do ticket deve ser maior ou igual a 1.");

        TicketNumber = ticketNumber;
        Touch();
    }

    public void Choose()
    {
        IsChosen = true;
        Touch();
    }

    public void Unchoose()
    {
        IsChosen = false;
        Touch();
    }

    public void UpdateContent(string title, string content)
    {
        SetTitle(title);
        SetContent(content);
        Touch();
    }

    private void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("O título do ticket não pode ser vazio.");

        Title = title.Trim();
    }

    private void SetContent(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("O conteúdo do ticket não pode ser vazio.");

        Content = content.Trim();
    }
}
