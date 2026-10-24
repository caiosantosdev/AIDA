using CardGenerator.Application.Interfaces;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Interfaces;

namespace CardGenerator.Infrastructure.Tests;

public sealed class FakeCurrentUser : ICurrentUser
{
    public static readonly Guid DefaultId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public FakeCurrentUser(Guid? id = null)
    {
        Id = id ?? DefaultId;
    }

    public Guid? Id { get; }
    public string? Email => "fake@tcc.edu.br";
    public bool IsAuthenticated => true;
}

public sealed class OwnedProjectRepository : IProjectRepository
{
    private readonly List<Project> _projects;

    public OwnedProjectRepository(params Project[] projects)
    {
        _projects = projects.ToList();
    }

    public Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_projects.FirstOrDefault(p => p.Id == id));

    public Task<Project?> GetByIdForOwnerAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_projects.FirstOrDefault(p => p.Id == id && p.OwnerId == ownerId));

    public Task<IReadOnlyList<Project>> GetAllWithChatsByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Project>>(_projects.Where(p => p.OwnerId == ownerId).ToList());

    public Task AddAsync(Project project, CancellationToken cancellationToken = default)
    {
        _projects.Add(project);
        return Task.CompletedTask;
    }

    public void Update(Project project) { }
    public void Delete(Project project) => _projects.Remove(project);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
}
