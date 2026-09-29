using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CardGenerator.Infrastructure.Persistence.Repositories;

public class OnboardingSessionRepository : IOnboardingSessionRepository
{
    private readonly AppDbContext _context;

    public OnboardingSessionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<OnboardingSession?> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        return await _context.OnboardingSessions
            .Include(s => s.Questions)
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefaultAsync(s => s.ProjectId == projectId, cancellationToken);
    }

    public async Task<OnboardingSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.OnboardingSessions
            .Include(s => s.Questions)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<OnboardingQuestion?> GetQuestionByIdAsync(Guid questionId, CancellationToken cancellationToken = default)
    {
        return await _context.OnboardingQuestions
            .FirstOrDefaultAsync(q => q.Id == questionId, cancellationToken);
    }

    public async Task AddAsync(OnboardingSession session, CancellationToken cancellationToken = default)
    {
        await _context.OnboardingSessions.AddAsync(session, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
