using CardGenerator.Domain.Entities;

namespace CardGenerator.Domain.Interfaces;

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Project?> GetByIdForOwnerAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Project>> GetAllWithChatsByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task AddAsync(Project project, CancellationToken cancellationToken = default);
    void Update(Project project);
    void Delete(Project project);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
