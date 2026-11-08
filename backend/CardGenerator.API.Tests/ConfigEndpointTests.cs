using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CardGenerator.API.Tests;

public class ConfigEndpointTests
{
    private record ConfigResponse(bool PublicRegistrationEnabled);

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private class ThrowingFeatureFlagRepository : IFeatureFlagRepository
    {
        public Task<FeatureFlag?> GetByKeyAsync(string key, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("database unavailable");
    }

    private static async Task SetFlagAsync(CustomWebApplicationFactory factory, bool isEnabled)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.FeatureFlags.Add(new FeatureFlag(FeatureFlagKeys.PublicRegistration, isEnabled));
        await db.SaveChangesAsync();
    }

    private static async Task<ConfigResponse?> GetConfigAsync(HttpClient client)
    {
        var response = await client.GetAsync("/api/config");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<ConfigResponse>(JsonOptions);
    }

    [Fact]
    public async Task GetConfig_WithoutAuthAndFlagOpen_ShouldReturnRegistrationEnabled()
    {
        using var factory = new CustomWebApplicationFactory();
        await SetFlagAsync(factory, true);
        using var client = factory.CreateClient();

        var body = await GetConfigAsync(client);

        Assert.NotNull(body);
        Assert.True(body.PublicRegistrationEnabled);
    }

    [Fact]
    public async Task GetConfig_WithFlagClosed_ShouldReturnRegistrationDisabled()
    {
        using var factory = new CustomWebApplicationFactory();
        await SetFlagAsync(factory, false);
        using var client = factory.CreateClient();

        var body = await GetConfigAsync(client);

        Assert.NotNull(body);
        Assert.False(body.PublicRegistrationEnabled);
    }

    [Fact]
    public async Task GetConfig_WithFlagMissing_ShouldReturnRegistrationDisabled()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var body = await GetConfigAsync(client);

        Assert.NotNull(body);
        Assert.False(body.PublicRegistrationEnabled);
    }

    [Fact]
    public async Task GetConfig_WhenFlagReadFails_ShouldReturnRegistrationDisabled()
    {
        using var factory = new CustomWebApplicationFactory();
        using var failing = factory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.AddScoped<IFeatureFlagRepository, ThrowingFeatureFlagRepository>();
            }));
        using var client = failing.CreateClient();

        var body = await GetConfigAsync(client);

        Assert.NotNull(body);
        Assert.False(body.PublicRegistrationEnabled);
    }
}
