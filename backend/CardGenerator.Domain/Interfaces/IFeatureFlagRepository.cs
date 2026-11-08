using CardGenerator.Domain.Entities;

namespace CardGenerator.Domain.Interfaces;

public interface IFeatureFlagRepository
{
    Task<FeatureFlag?> GetByKeyAsync(string key, CancellationToken cancellationToken = default);
}
