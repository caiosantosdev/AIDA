using CardGenerator.Application.Queries.GetChatTickets;
using MediatR;

namespace CardGenerator.Application.Commands.CreateChat;

public record CreateChatResult(
    Guid Id,
    Guid ProjectId,
    string UserInput,
    List<TicketDraftDto> Drafts,
    DateTime CreatedAt);

public record CreateChatCommand(
    Guid ProjectId,
    string UserInput) : IRequest<CreateChatResult>;
