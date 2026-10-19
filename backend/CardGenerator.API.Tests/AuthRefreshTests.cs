using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CardGenerator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace CardGenerator.API.Tests;

public class AuthRefreshTests
{
    private record RegisterResponse(string Email, string Password);
    private record AuthResponse(string AccessToken, string RefreshToken);
    private record ErrorResponse(string Error);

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
    public async Task Refresh_SuccessAndRotation_RevokesOldToken_LinksReplacement_AndPersistsNewTokenHash()
    {
        var fixedTime = new DateTimeOffset(2026, 10, 25, 10, 0, 0, TimeSpan.Zero);
        var timeProvider = new ControllableTimeProvider(fixedTime);

        using var factory = new CustomWebApplicationFactory
        {
            TimeProvider = timeProvider
        };
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        // 1. Register & Login
        var regResponse = await client.PostAsJsonAsync("/api/auth/register", new { email = "rotation.user@domain.com" });
        Assert.Equal(HttpStatusCode.Created, regResponse.StatusCode);
        var regBody = await regResponse.Content.ReadFromJsonAsync<RegisterResponse>(JsonOptions);

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "rotation.user@domain.com",
            password = regBody!.Password
        });
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        var loginBody = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(loginBody);

        var handler = new JwtSecurityTokenHandler();
        var initialRefreshJwt = handler.ReadJwtToken(loginBody.RefreshToken);
        var initialRefreshJti = Guid.Parse(initialRefreshJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Jti || c.Type == "jti").Value);

        // 2. Advance clock by 1 day and Refresh
        timeProvider.Advance(TimeSpan.FromDays(1));
        var refreshTime = timeProvider.GetUtcNow();

        var refreshResponse = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = loginBody.RefreshToken
        });

        Assert.Equal(HttpStatusCode.OK, refreshResponse.StatusCode);
        var refreshBody = await refreshResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(refreshBody);
        Assert.NotEqual(loginBody.AccessToken, refreshBody.AccessToken);
        Assert.NotEqual(loginBody.RefreshToken, refreshBody.RefreshToken);

        // 3. Verify new tokens claims and lifetimes
        var newAccessJwt = handler.ReadJwtToken(refreshBody.AccessToken);
        var newRefreshJwt = handler.ReadJwtToken(refreshBody.RefreshToken);

        var userId = initialRefreshJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub || c.Type == "sub").Value;
        Assert.Equal(userId, newAccessJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub || c.Type == "sub").Value);
        Assert.Equal(userId, newRefreshJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub || c.Type == "sub").Value);

        Assert.Equal("rotation.user@domain.com", newAccessJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email || c.Type == "email").Value);
        Assert.Equal("rotation.user@domain.com", newRefreshJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email || c.Type == "email").Value);

        Assert.Equal("access", newAccessJwt.Claims.First(c => c.Type == "token_use").Value);
        Assert.Equal("refresh", newRefreshJwt.Claims.First(c => c.Type == "token_use").Value);

        Assert.Equal(refreshTime.AddMinutes(15).UtcDateTime, newAccessJwt.ValidTo);
        Assert.Equal(refreshTime.AddDays(7).UtcDateTime, newRefreshJwt.ValidTo);

        var newRefreshJti = Guid.Parse(newRefreshJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Jti || c.Type == "jti").Value);
        Assert.NotEqual(initialRefreshJti, newRefreshJti);

        // 4. Verify DB state: old token revoked and replaced; new token persisted by hash only
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var oldStoredToken = await db.RefreshTokens.FirstOrDefaultAsync(rt => rt.Id == initialRefreshJti);
        Assert.NotNull(oldStoredToken);
        Assert.Equal(refreshTime.UtcDateTime, oldStoredToken.RevokedAt);
        Assert.Equal(newRefreshJti, oldStoredToken.ReplacedById);

        var newStoredToken = await db.RefreshTokens.FirstOrDefaultAsync(rt => rt.Id == newRefreshJti);
        Assert.NotNull(newStoredToken);
        Assert.Null(newStoredToken.RevokedAt);
        Assert.Equal(refreshTime.UtcDateTime, newStoredToken.CreatedAt);
        Assert.Equal(refreshTime.AddDays(7).UtcDateTime, newStoredToken.ExpiresAt);

        var expectedHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshBody.RefreshToken))).ToLowerInvariant();
        Assert.Equal(expectedHash, newStoredToken.TokenHash);
        Assert.DoesNotContain(refreshBody.RefreshToken, await db.RefreshTokens.Select(rt => rt.TokenHash).ToListAsync());

        // 5. Verify that the old token fails afterwards
        var oldTokenRefreshResponse = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = loginBody.RefreshToken
        });
        Assert.Equal(HttpStatusCode.Unauthorized, oldTokenRefreshResponse.StatusCode);
    }

    [Fact]
    public async Task Refresh_ReuseOfRevokedToken_Returns401_AndRevokesEverySessionForThatUser()
    {
        var fixedTime = new DateTimeOffset(2026, 10, 25, 10, 0, 0, TimeSpan.Zero);
        var timeProvider = new ControllableTimeProvider(fixedTime);

        using var factory = new CustomWebApplicationFactory
        {
            TimeProvider = timeProvider
        };
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        // 1. Register & Login
        var regResponse = await client.PostAsJsonAsync("/api/auth/register", new { email = "reuse.test@domain.com" });
        var regBody = await regResponse.Content.ReadFromJsonAsync<RegisterResponse>(JsonOptions);

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "reuse.test@domain.com",
            password = regBody!.Password
        });
        var loginBody = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);

        // 2. Perform legitimate first refresh (rotation)
        timeProvider.Advance(TimeSpan.FromHours(2));
        var firstRefreshResponse = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = loginBody!.RefreshToken
        });
        Assert.Equal(HttpStatusCode.OK, firstRefreshResponse.StatusCode);
        var rotatedBody = await firstRefreshResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(rotatedBody);

        // 3. Attacker presents the OLD, already revoked refresh token
        timeProvider.Advance(TimeSpan.FromMinutes(10));
        var reuseResponse = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = loginBody.RefreshToken // Reusing old token!
        });

        // Must return 401
        Assert.Equal(HttpStatusCode.Unauthorized, reuseResponse.StatusCode);

        // 4. Legitimate user attempts to refresh with the NEW token (rotatedBody.RefreshToken)
        timeProvider.Advance(TimeSpan.FromMinutes(5));
        var subsequentRefreshResponse = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = rotatedBody.RefreshToken
        });

        // The newest refresh token MUST now fail as well because reuse detection killed all sessions!
        Assert.Equal(HttpStatusCode.Unauthorized, subsequentRefreshResponse.StatusCode);

        // 5. Verify all tokens in DB are revoked
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var userTokens = await db.RefreshTokens.ToListAsync();
        Assert.NotEmpty(userTokens);
        Assert.All(userTokens, token => Assert.NotNull(token.RevokedAt));
    }

    [Fact]
    public async Task Refresh_After7Days_Returns401()
    {
        var fixedTime = new DateTimeOffset(2026, 10, 25, 10, 0, 0, TimeSpan.Zero);
        var timeProvider = new ControllableTimeProvider(fixedTime);

        using var factory = new CustomWebApplicationFactory
        {
            TimeProvider = timeProvider
        };
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        var regResponse = await client.PostAsJsonAsync("/api/auth/register", new { email = "expired.token@domain.com" });
        var regBody = await regResponse.Content.ReadFromJsonAsync<RegisterResponse>(JsonOptions);

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "expired.token@domain.com",
            password = regBody!.Password
        });
        var loginBody = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);

        // Advance past 7 days (e.g. 7 days + 1 minute)
        timeProvider.Advance(TimeSpan.FromDays(7).Add(TimeSpan.FromMinutes(1)));

        var response = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = loginBody!.RefreshToken
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_WithAccessTokenSentAsRefresh_Returns401()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        var regResponse = await client.PostAsJsonAsync("/api/auth/register", new { email = "wrongtype@domain.com" });
        var regBody = await regResponse.Content.ReadFromJsonAsync<RegisterResponse>(JsonOptions);

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "wrongtype@domain.com",
            password = regBody!.Password
        });
        var loginBody = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);

        // Send access token instead of refresh token
        var response = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = loginBody!.AccessToken
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_WithGarbageOrMalformedToken_Returns401()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = "not-a-valid-jwt-token-string"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_WithBadlySignedToken_Returns401()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var differentSecret = "different-secret-key-that-is-at-least-32-chars-long!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(differentSecret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, "badsignature@domain.com"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("token_use", "refresh")
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = creds
        };

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(tokenDescriptor);
        var badlySignedJwt = handler.WriteToken(token);

        var response = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = badlySignedJwt
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_WithUnknownJti_Returns401()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(factory.JwtSecret!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, "unknownjti@domain.com"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Valid signature, but JTI not in DB!
                new Claim("token_use", "refresh")
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = creds
        };

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(tokenDescriptor);
        var unknownJtiJwt = handler.WriteToken(token);

        var response = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = unknownJtiJwt
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_ReuseOfRevokedToken_EvenWhenExpired_Returns401_AndRevokesEverySessionForThatUser()
    {
        var fixedTime = new DateTimeOffset(2026, 10, 25, 10, 0, 0, TimeSpan.Zero);
        var timeProvider = new ControllableTimeProvider(fixedTime);

        using var factory = new CustomWebApplicationFactory
        {
            TimeProvider = timeProvider
        };
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        // 1. Register & Login
        var regResponse = await client.PostAsJsonAsync("/api/auth/register", new { email = "expired.reuse@domain.com" });
        var regBody = await regResponse.Content.ReadFromJsonAsync<RegisterResponse>(JsonOptions);

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "expired.reuse@domain.com",
            password = regBody!.Password
        });
        var loginBody = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);

        // 2. Legitimate refresh: rotates the initial token
        timeProvider.Advance(TimeSpan.FromHours(1));
        var firstRefreshResponse = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = loginBody!.RefreshToken
        });
        Assert.Equal(HttpStatusCode.OK, firstRefreshResponse.StatusCode);
        var rotatedBody = await firstRefreshResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);

        // 3. Advance past 7 days: initial refresh token is now both REVOKED and EXPIRED
        timeProvider.Advance(TimeSpan.FromDays(8));

        // 4. Attacker presents the old, revoked, expired refresh token
        var attackerResponse = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = loginBody.RefreshToken
        });

        // Must still detect reuse and return 401
        Assert.Equal(HttpStatusCode.Unauthorized, attackerResponse.StatusCode);

        // 5. Active sessions for that user must now be revoked
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var userTokens = await db.RefreshTokens.ToListAsync();
        Assert.NotEmpty(userTokens);
        Assert.All(userTokens, token => Assert.NotNull(token.RevokedAt));
    }
}

