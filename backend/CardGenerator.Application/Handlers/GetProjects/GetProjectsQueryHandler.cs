using CardGenerator.Application.Queries.GetProjects;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.GetProjects;

public class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery, List<ProjectListItemDto>>
{
    private readonly IProjectRepository _projectRepository;

    public GetProjectsQueryHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<List<ProjectListItemDto>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
    {
        var projects = await _projectRepository.GetAllWithChatsAsync(cancellationToken);

        return projects.Select(p => new ProjectListItemDto(
            p.Id,
            p.Name,
            p.Scope,
            p.Chats.OrderByDescending(c => c.UpdatedAt).Select(c => new ProjectChatListItemDto(
                c.Id,
                FormatChatName(c.UserInput),
                c.UpdatedAt
            )).ToList(),
            p.CreatedAt,
            p.UpdatedAt
        )).ToList();
    }

    private static string FormatChatName(string userInput)
    {
        if (string.IsNullOrWhiteSpace(userInput)) return "Chat";
        var trimmed = userInput.Trim();
        return trimmed.Length <= 35 ? trimmed : trimmed.Substring(0, 35) + "…";
    }
}
