using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace CardGenerator.Infrastructure.Persistence.Repositories;

/// <summary>
/// Decorator que mantém em memória, por um TTL curto, o resultado da leitura de cada flag
/// (inclusive a ausência da flag). Falhas do repository interno não são cacheadas.
/// </summary>
public class CachedFeatureFlagRepository : IFeatureFlagRepository
{
    public static readonly TimeSpan DefaultTtl = TimeSpan.FromSeconds(30);

    private readonly IFeatureFlagRepository _inner;
    private readonly IMemoryCache _cache;
    private readonly TimeSpan _ttl;

    public CachedFeatureFlagRepository(IFeatureFlagRepository inner, IMemoryCache cache, TimeSpan? ttl = null)
    {
        _inner = inner;
        _cache = cache;
        _ttl = ttl ?? DefaultTtl;
    }

    public async Task<FeatureFlag?> GetByKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"feature-flag:{key}";

        if (_cache.TryGetValue(cacheKey, out FeatureFlag? cached))
            return cached;

        var flag = await _inner.GetByKeyAsync(key, cancellationToken);
        _cache.Set(cacheKey, flag, _ttl);
        return flag;
    }
}
