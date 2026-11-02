using CardGenerator.Domain.Enums;
using MediatR;

namespace CardGenerator.Application.Queries.GetProjects;

public record ProjectChatListItemDto(Guid Id, string Name, DateTime UpdatedAt);

public record ProjectListItemDto(
    Guid Id,
    string Name,
    ProjectScope Scope,
    string? Description,
    List<ProjectChatListItemDto> Chats,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public class GetProjectsQuery : IRequest<List<ProjectListItemDto>>
{
}
