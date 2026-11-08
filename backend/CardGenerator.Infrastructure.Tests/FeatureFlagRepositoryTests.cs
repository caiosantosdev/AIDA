using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Persistence;
using CardGenerator.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace CardGenerator.Infrastructure.Tests;

public class FeatureFlagRepositoryTests
{
    private class CountingFeatureFlagRepository : IFeatureFlagRepository
    {
        private readonly Dictionary<string, FeatureFlag> _flags = new();
        public int Calls { get; private set; }

        public void Set(string key, bool isEnabled) => _flags[key] = new FeatureFlag(key, isEnabled);

        public Task<FeatureFlag?> GetByKeyAsync(string key, CancellationToken cancellationToken = default)
        {
            Calls++;
            return Task.FromResult(_flags.GetValueOrDefault(key));
        }
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetByKeyAsync_WithExistingKey_ShouldReturnRequestedFlagOnly()
    {
        await using var context = CreateContext();
        context.FeatureFlags.AddRange(new FeatureFlag("alpha", true), new FeatureFlag("beta", false));
        await context.SaveChangesAsync();
        var repository = new FeatureFlagRepository(context);

        var flag = await repository.GetByKeyAsync("beta");

        Assert.NotNull(flag);
        Assert.Equal("beta", flag.Key);
        Assert.False(flag.IsEnabled);
    }

    [Fact]
    public async Task GetByKeyAsync_WithUnknownKey_ShouldReturnNull()
    {
        await using var context = CreateContext();
        var repository = new FeatureFlagRepository(context);

        Assert.Null(await repository.GetByKeyAsync("missing"));
    }

    [Fact]
    public async Task Cached_SecondReadWithinTtl_ShouldNotHitInnerRepositoryAgain()
    {
        var inner = new CountingFeatureFlagRepository();
        inner.Set("alpha", true);
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var cached = new CachedFeatureFlagRepository(inner, cache, TimeSpan.FromMinutes(5));

        await cached.GetByKeyAsync("alpha");
        inner.Set("alpha", false);
        var second = await cached.GetByKeyAsync("alpha");

        Assert.Equal(1, inner.Calls);
        Assert.True(second!.IsEnabled);
    }

    [Fact]
    public async Task Cached_AfterTtlExpires_ShouldReadInnerRepositoryAgain()
    {
        var inner = new CountingFeatureFlagRepository();
        inner.Set("alpha", true);
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var cached = new CachedFeatureFlagRepository(inner, cache, TimeSpan.FromMilliseconds(50));

        await cached.GetByKeyAsync("alpha");
        inner.Set("alpha", false);
        await Task.Delay(150);
        var afterExpiry = await cached.GetByKeyAsync("alpha");

        Assert.Equal(2, inner.Calls);
        Assert.False(afterExpiry!.IsEnabled);
    }

    [Fact]
    public async Task Cached_WithMissingKey_ShouldReturnNullAndCacheTheAbsence()
    {
        var inner = new CountingFeatureFlagRepository();
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var cached = new CachedFeatureFlagRepository(inner, cache, TimeSpan.FromMinutes(5));

        Assert.Null(await cached.GetByKeyAsync("missing"));
        Assert.Null(await cached.GetByKeyAsync("missing"));

        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public async Task Cached_DifferentKeys_ShouldNotShareEntries()
    {
        var inner = new CountingFeatureFlagRepository();
        inner.Set("alpha", true);
        inner.Set("beta", false);
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var cached = new CachedFeatureFlagRepository(inner, cache, TimeSpan.FromMinutes(5));

        var alpha = await cached.GetByKeyAsync("alpha");
        var beta = await cached.GetByKeyAsync("beta");

        Assert.True(alpha!.IsEnabled);
        Assert.False(beta!.IsEnabled);
    }
}
