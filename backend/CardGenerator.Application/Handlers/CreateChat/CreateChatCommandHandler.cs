using CardGenerator.Application.Commands.CreateChat;
using CardGenerator.Application.Queries.GetChatTickets;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.CreateChat;

public class CreateChatCommandHandler : IRequestHandler<CreateChatCommand, CreateChatResult>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IChatRepository _chatRepository;
    private readonly IIaService _iaService;

    public CreateChatCommandHandler(
        IProjectRepository projectRepository,
        IChatRepository chatRepository,
        IIaService iaService)
    {
        _projectRepository = projectRepository;
        _chatRepository = chatRepository;
        _iaService = iaService;
    }

    public async Task<CreateChatResult> Handle(CreateChatCommand request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project == null)
            throw new KeyNotFoundException($"Projeto com Id '{request.ProjectId}' não encontrado.");

        var chat = project.CreateChat(request.UserInput);

        var draftSeeds = await _iaService.GenerateTicketDraftsAsync(
            request.UserInput,
            project.Scope,
            cancellationToken);

        foreach (var seed in draftSeeds)
        {
            chat.AddTicketDraft(seed.TicketNumber, seed.Title, seed.Content);
        }

        await _chatRepository.AddAsync(chat, cancellationToken);
        await _chatRepository.SaveChangesAsync(cancellationToken);

        var draftsDto = chat.TicketDrafts
            .OrderBy(d => d.TicketNumber)
            .ThenBy(d => d.CreatedAt)
            .Select(d => new TicketDraftDto(d.Id, d.TicketNumber, d.Title, d.Content, d.IsChosen))
            .ToList();

        return new CreateChatResult(
            chat.Id,
            chat.ProjectId,
            chat.UserInput,
            draftsDto,
            chat.CreatedAt);
    }
}
