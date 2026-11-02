using CardGenerator.Application.Commands.SelectTicketDrafts;
using CardGenerator.Application.Interfaces;
using CardGenerator.Application.Queries.GetChatTickets;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.SelectTicketDrafts;

public class SelectTicketDraftsCommandHandler : IRequestHandler<SelectTicketDraftsCommand, ChatTicketsDto>
{
    private readonly IChatRepository _chatRepository;
    private readonly ICurrentUser _currentUser;

    public SelectTicketDraftsCommandHandler(IChatRepository chatRepository, ICurrentUser currentUser)
    {
        _chatRepository = chatRepository;
        _currentUser = currentUser;
    }

    public async Task<ChatTicketsDto> Handle(SelectTicketDraftsCommand request, CancellationToken cancellationToken)
    {
        var ownerId = _currentUser.GetRequiredId();
        var chat = await _chatRepository.GetByIdForOwnerAsync(request.ChatId, ownerId, cancellationToken);
        if (chat == null)
            throw new KeyNotFoundException($"Chat com Id '{request.ChatId}' não encontrado.");

        foreach (var item in request.ChosenDrafts)
        {
            chat.SelectTicketDraft(item.DraftId, item.Title, item.Content);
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
