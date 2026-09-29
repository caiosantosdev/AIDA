using CardGenerator.Application.Queries.GetChatTickets;
using MediatR;

namespace CardGenerator.Application.Commands.SelectTicketDrafts;

public record SelectTicketDraftsCommand(
    Guid ChatId,
    List<Guid> ChosenDraftIds) : IRequest<ChatTicketsDto>;
