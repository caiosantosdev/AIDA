using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CardGenerator.Infrastructure.Persistence.Repositories;

public class FeatureFlagRepository : IFeatureFlagRepository
{
    private readonly AppDbContext _context;

    public FeatureFlagRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FeatureFlag?> GetByKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        return await _context.FeatureFlags
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Key == key, cancellationToken);
    }
}
