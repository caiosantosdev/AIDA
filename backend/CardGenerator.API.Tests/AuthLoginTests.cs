using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CardGenerator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CardGenerator.API.Tests;

public class AuthLoginTests
{
    private record RegisterResponse(string Email, string Password);
    private record LoginResponse(string AccessToken, string RefreshToken);
    private record ErrorResponse(string Error);

    private class ControllableTimeProvider : TimeProvider
    {
        private DateTimeOffset _utcNow;
        public ControllableTimeProvider(DateTimeOffset initial) => _utcNow = initial;
        public override DateTimeOffset GetUtcNow() => _utcNow;
        public void Advance(TimeSpan delta) => _utcNow = _utcNow.Add(delta);
    }

    [Fact]
    public async Task Login_WithValidCredentials_Returns200WithTokens_AndPersistsOnlyRefreshTokenHash()
    {
        var fixedTime = new DateTimeOffset(2026, 10, 25, 10, 0, 0, TimeSpan.Zero);
        var timeProvider = new ControllableTimeProvider(fixedTime);

        using var factory = new CustomWebApplicationFactory
        {
            TimeProvider = timeProvider
        };
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        // 1. Register a user
        var regResponse = await client.PostAsJsonAsync("/api/auth/register", new { email = "LoginUser@Domain.com" });
        Assert.Equal(HttpStatusCode.Created, regResponse.StatusCode);
        var regBody = await regResponse.Content.ReadFromJsonAsync<RegisterResponse>(new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        Assert.NotNull(regBody);

        // 2. Perform Login with mixed casing and spaces in email
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "  LOGINUSER@DOMAIN.COM  ",
            password = regBody.Password
        });

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        var loginBody = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>(new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        Assert.NotNull(loginBody);
        Assert.False(string.IsNullOrWhiteSpace(loginBody.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(loginBody.RefreshToken));

        // 3. Inspect JWT tokens and verify claims and lifetimes
        var handler = new JwtSecurityTokenHandler();

        var accessJwt = handler.ReadJwtToken(loginBody.AccessToken);
        Assert.Equal("HS256", accessJwt.Header.Alg);
        Assert.Equal("loginuser@domain.com", accessJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email || c.Type == "email").Value);
        Assert.Equal("access", accessJwt.Claims.First(c => c.Type == "token_use").Value);
        Assert.Equal(fixedTime.AddMinutes(15).UtcDateTime, accessJwt.ValidTo);

        var refreshJwt = handler.ReadJwtToken(loginBody.RefreshToken);
        Assert.Equal("HS256", refreshJwt.Header.Alg);
        Assert.Equal("loginuser@domain.com", refreshJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email || c.Type == "email").Value);
        Assert.Equal("refresh", refreshJwt.Claims.First(c => c.Type == "token_use").Value);
        Assert.Equal(fixedTime.AddDays(7).UtcDateTime, refreshJwt.ValidTo);

        var subClaim = accessJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub || c.Type == "sub").Value;
        Assert.Equal(subClaim, refreshJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub || c.Type == "sub").Value);
        var userId = Guid.Parse(subClaim);

        var refreshJti = Guid.Parse(refreshJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Jti || c.Type == "jti").Value);

        // 4. Inspect Database persistence
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var storedRefreshToken = await db.RefreshTokens.FirstOrDefaultAsync(rt => rt.Id == refreshJti);
        Assert.NotNull(storedRefreshToken);
        Assert.Equal(userId, storedRefreshToken.UserId);
        Assert.Equal(fixedTime.UtcDateTime, storedRefreshToken.CreatedAt);
        Assert.Equal(fixedTime.AddDays(7).UtcDateTime, storedRefreshToken.ExpiresAt);
        Assert.Null(storedRefreshToken.RevokedAt);

        // Verify hash stored matches SHA-256 of plain refresh token and plain token is never stored
        var expectedHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(loginBody.RefreshToken))).ToLowerInvariant();
        Assert.Equal(expectedHash, storedRefreshToken.TokenHash);
        Assert.NotEqual(loginBody.RefreshToken, storedRefreshToken.TokenHash);

        var allRefreshTokenHashes = await db.RefreshTokens.Select(rt => rt.TokenHash).ToListAsync();
        Assert.DoesNotContain(loginBody.RefreshToken, allRefreshTokenHashes);
    }

    [Fact]
    public async Task Login_WithUnknownEmail_Returns401WithGenericMessage()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "unknown@domain.com",
            password = "AnyPassword123!"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ErrorResponse>(new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        Assert.NotNull(body);
        Assert.Equal("e-mail ou senha incorretos", body.Error);
    }

    [Fact]
    public async Task Login_WithWrongPassword_Returns401WithGenericMessage()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        var regResponse = await client.PostAsJsonAsync("/api/auth/register", new { email = "realuser@domain.com" });
        Assert.Equal(HttpStatusCode.Created, regResponse.StatusCode);

        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "realuser@domain.com",
            password = "WrongPassword123!"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ErrorResponse>(new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        Assert.NotNull(body);
        Assert.Equal("e-mail ou senha incorretos", body.Error);
    }

    [Fact]
    public async Task Login_UnknownEmailAndWrongPassword_ReturnIdenticalResponses()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        await client.PostAsJsonAsync("/api/auth/register", new { email = "registered@domain.com" });

        var unknownEmailResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "unknown@domain.com",
            password = "SomePassword123!"
        });

        var wrongPasswordResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "registered@domain.com",
            password = "WrongPassword123!"
        });

        var unknownBody = await unknownEmailResponse.Content.ReadAsStringAsync();
        var wrongPasswordBody = await wrongPasswordResponse.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, unknownEmailResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrongPasswordResponse.StatusCode);
        Assert.Equal(unknownBody, wrongPasswordBody);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("short-secret-under-32-chars!")]
    public void Startup_WithMissingOrShortJwtSecret_ThrowsInvalidOperationException(string? invalidSecret)
    {
        using var factory = new CustomWebApplicationFactory
        {
            JwtSecret = invalidSecret
        };

        var ex = Assert.ThrowsAny<Exception>(() => factory.CreateClient());
        Assert.Contains("Auth__JwtSecret", ex.ToString());
    }
}

