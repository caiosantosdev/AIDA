using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CardGenerator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CardGenerator.API.Tests;

public class AuthLogoutTests
{
    private record RegisterResponse(string Email, string Password);
    private record AuthResponse(string AccessToken, string RefreshToken);

    private class ControllableTimeProvider : TimeProvider
    {
        private DateTimeOffset _utcNow;
        public ControllableTimeProvider(DateTimeOffset initial) => _utcNow = initial;
        public override DateTimeOffset GetUtcNow() => _utcNow;
        public void Advance(TimeSpan delta) => _utcNow = _utcNow.Add(delta);
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    [Fact]
    public async Task Logout_ThenRefreshFails_Returns401()
    {
        var fixedTime = new DateTimeOffset(2026, 10, 25, 10, 0, 0, TimeSpan.Zero);
        var timeProvider = new ControllableTimeProvider(fixedTime);

        using var factory = new CustomWebApplicationFactory
        {
            TimeProvider = timeProvider
        };
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        // 1. Register and Login
        var regResponse = await client.PostAsJsonAsync("/api/auth/register", new { email = "logout.test@domain.com" });
        var regBody = await regResponse.Content.ReadFromJsonAsync<RegisterResponse>(JsonOptions);

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "logout.test@domain.com",
            password = regBody!.Password
        });
        var loginBody = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(loginBody);

        // 2. Logout
        timeProvider.Advance(TimeSpan.FromHours(1));
        var logoutResponse = await client.PostAsJsonAsync("/api/auth/logout", new
        {
            refreshToken = loginBody.RefreshToken
        });

        Assert.Equal(HttpStatusCode.NoContent, logoutResponse.StatusCode);

        // 3. Verify in DB that the token is marked revoked
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(loginBody.RefreshToken);
        var jti = Guid.Parse(jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Jti || c.Type == "jti").Value);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var storedToken = await db.RefreshTokens.FirstOrDefaultAsync(rt => rt.Id == jti);
        Assert.NotNull(storedToken);
        Assert.NotNull(storedToken.RevokedAt);

        // 4. Using that refresh token on the refresh route returns 401
        var refreshResponse = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = loginBody.RefreshToken
        });

        Assert.Equal(HttpStatusCode.Unauthorized, refreshResponse.StatusCode);
    }

    [Fact]
    public async Task Logout_Twice_Returns204BothTimes()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        // 1. Register and Login
        var regResponse = await client.PostAsJsonAsync("/api/auth/register", new { email = "idempotent.logout@domain.com" });
        var regBody = await regResponse.Content.ReadFromJsonAsync<RegisterResponse>(JsonOptions);

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "idempotent.logout@domain.com",
            password = regBody!.Password
        });
        var loginBody = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(loginBody);

        // First logout -> 204
        var logoutResponse1 = await client.PostAsJsonAsync("/api/auth/logout", new
        {
            refreshToken = loginBody.RefreshToken
        });
        Assert.Equal(HttpStatusCode.NoContent, logoutResponse1.StatusCode);

        // Second logout with same token -> 204
        var logoutResponse2 = await client.PostAsJsonAsync("/api/auth/logout", new
        {
            refreshToken = loginBody.RefreshToken
        });
        Assert.Equal(HttpStatusCode.NoContent, logoutResponse2.StatusCode);
    }

    [Fact]
    public async Task Logout_WithGarbage_Returns204_AndLeavesOtherSessionsOfSameUserUntouched()
    {
        var fixedTime = new DateTimeOffset(2026, 10, 25, 10, 0, 0, TimeSpan.Zero);
        var timeProvider = new ControllableTimeProvider(fixedTime);

        using var factory = new CustomWebApplicationFactory
        {
            TimeProvider = timeProvider
        };
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        // 1. Register user
        var regResponse = await client.PostAsJsonAsync("/api/auth/register", new { email = "multi.session@domain.com" });
        var regBody = await regResponse.Content.ReadFromJsonAsync<RegisterResponse>(JsonOptions);

        // 2. Login session 1
        var login1Response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "multi.session@domain.com",
            password = regBody!.Password
        });
        var login1Body = await login1Response.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(login1Body);

        // 3. Login session 2
        timeProvider.Advance(TimeSpan.FromMinutes(5));
        var login2Response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "multi.session@domain.com",
            password = regBody.Password
        });
        var login2Body = await login2Response.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(login2Body);

        // 4. Logout with garbage token -> returns 204
        var logoutResponse = await client.PostAsJsonAsync("/api/auth/logout", new
        {
            refreshToken = "this-is-complete-garbage-not-a-token"
        });
        Assert.Equal(HttpStatusCode.NoContent, logoutResponse.StatusCode);

        // 5. Verify both sessions are still valid and active!
        timeProvider.Advance(TimeSpan.FromMinutes(10));
        var refreshSession1Response = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = login1Body.RefreshToken
        });
        Assert.Equal(HttpStatusCode.OK, refreshSession1Response.StatusCode);

        var refreshSession2Response = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = login2Body.RefreshToken
        });
        Assert.Equal(HttpStatusCode.OK, refreshSession2Response.StatusCode);
    }

    [Fact]
    public async Task Logout_WithUnknownOrExpiredOrEmptyToken_Returns204()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        // Null / empty
        var response1 = await client.PostAsJsonAsync("/api/auth/logout", new { refreshToken = "" });
        Assert.Equal(HttpStatusCode.NoContent, response1.StatusCode);

        // Non-existent JWT
        var response2 = await client.PostAsJsonAsync("/api/auth/logout", new { refreshToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.e30.t-IDcSemACt8x4iTMCda8Yhe3iZaWbvV5XKSTbuAn0M" });
        Assert.Equal(HttpStatusCode.NoContent, response2.StatusCode);
    }
}

