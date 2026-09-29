using MediatR;

namespace CardGenerator.Application.Queries.GetChatTickets;

public record TicketDraftDto(
    Guid Id,
    int TicketNumber,
    string Title,
    string Content,
    bool IsChosen);

public record ChatTicketsDto(
    Guid ChatId,
    Guid ProjectId,
    string UserInput,
    bool IsAllChosen,
    List<TicketDraftDto> Drafts,
    List<TicketDraftDto> ChosenTickets);

public record GetChatTicketsQuery(Guid ChatId) : IRequest<ChatTicketsDto>;
