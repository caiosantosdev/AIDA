using CardGenerator.Domain.Entities;

namespace CardGenerator.Domain.Interfaces;

public interface IOnboardingSessionRepository
{
    Task<OnboardingSession?> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<OnboardingSession?> GetByProjectIdForOwnerAsync(Guid projectId, Guid ownerId, CancellationToken cancellationToken = default);
    Task<OnboardingSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OnboardingQuestion?> GetQuestionByIdAsync(Guid questionId, CancellationToken cancellationToken = default);
    Task<OnboardingQuestion?> GetQuestionByIdForOwnerAsync(Guid questionId, Guid ownerId, CancellationToken cancellationToken = default);
    Task AddAsync(OnboardingSession session, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
