using MediatR;

namespace CardGenerator.Application.Queries.GetProjectScopes;

public record ProjectScopeDto(int Value, string Name, string Label);

public class GetProjectScopesQuery : IRequest<List<ProjectScopeDto>>
{
}
