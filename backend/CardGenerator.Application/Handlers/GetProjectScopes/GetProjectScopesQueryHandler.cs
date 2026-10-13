using CardGenerator.Application.Queries.GetProjectScopes;
using CardGenerator.Domain.Enums;
using MediatR;

namespace CardGenerator.Application.Handlers.GetProjectScopes;

public class GetProjectScopesQueryHandler : IRequestHandler<GetProjectScopesQuery, List<ProjectScopeDto>>
{
    public Task<List<ProjectScopeDto>> Handle(GetProjectScopesQuery request, CancellationToken cancellationToken)
    {
        var scopes = Enum.GetValues<ProjectScope>()
            .Select(s => new ProjectScopeDto(
                (int)s,
                s.ToString(),
                FormatLabel(s)))
            .ToList();

        return Task.FromResult(scopes);
    }

    private static string FormatLabel(ProjectScope scope) => scope switch
    {
        ProjectScope.Frontend => "Frontend",
        ProjectScope.Backend => "Backend",
        ProjectScope.Fullstack => "Fullstack",
        ProjectScope.Mobile => "Mobile",
        ProjectScope.Infra => "Infraestrutura",
        _ => scope.ToString()
    };
}
