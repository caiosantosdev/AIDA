using CardGenerator.Application.Commands.SelectTicketDrafts;
using CardGenerator.Application.Queries.GetChatTickets;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.SelectTicketDrafts;

public class SelectTicketDraftsCommandHandler : IRequestHandler<SelectTicketDraftsCommand, ChatTicketsDto>
{
    private readonly IChatRepository _chatRepository;

    public SelectTicketDraftsCommandHandler(IChatRepository chatRepository)
    {
        _chatRepository = chatRepository;
    }

    public async Task<ChatTicketsDto> Handle(SelectTicketDraftsCommand request, CancellationToken cancellationToken)
    {
        var chat = await _chatRepository.GetByIdAsync(request.ChatId, cancellationToken);
        if (chat == null)
            throw new KeyNotFoundException($"Chat com Id '{request.ChatId}' não encontrado.");

        foreach (var draftId in request.ChosenDraftIds)
        {
            chat.SelectTicketDraft(draftId);
        }

        await _chatRepository.SaveChangesAsync(cancellationToken);

        var allDrafts = chat.TicketDrafts
            .OrderBy(d => d.TicketNumber)
            .ThenBy(d => d.CreatedAt)
            .Select(d => new TicketDraftDto(d.Id, d.TicketNumber, d.Title, d.Content, d.IsChosen))
            .ToList();

        var chosenTickets = allDrafts.Where(d => d.IsChosen).ToList();
        var distinctNumbers = allDrafts.Select(d => d.TicketNumber).Distinct().ToList();
        var chosenNumbersCount = chosenTickets.Select(d => d.TicketNumber).Distinct().Count();
        bool isAllChosen = distinctNumbers.Count > 0 && chosenNumbersCount == distinctNumbers.Count;

        return new ChatTicketsDto(
            chat.Id,
            chat.ProjectId,
            chat.UserInput,
            isAllChosen,
            allDrafts,
            chosenTickets);
    }
}
