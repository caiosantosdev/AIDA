using CardGenerator.Application.Queries.GetChatTickets;
using MediatR;

namespace CardGenerator.Application.Commands.SelectTicketDrafts;

public record ChosenTicketDraftItem(Guid DraftId, string? Title = null, string? Content = null);

public record SelectTicketDraftsCommand(
    Guid ChatId,
    List<ChosenTicketDraftItem> ChosenDrafts) : IRequest<ChatTicketsDto>
{
    public SelectTicketDraftsCommand(Guid chatId, List<Guid> chosenDraftIds)
        : this(chatId, chosenDraftIds.Select(id => new ChosenTicketDraftItem(id)).ToList())
    {
    }

    public List<Guid> ChosenDraftIds => ChosenDrafts.Select(d => d.DraftId).ToList();
}
