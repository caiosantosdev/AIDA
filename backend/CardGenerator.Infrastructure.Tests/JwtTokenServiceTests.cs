using System.IdentityModel.Tokens.Jwt;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Services;
using Xunit;

namespace CardGenerator.Infrastructure.Tests;

public class JwtTokenServiceTests
{
    private const string ValidSecret = "super-secret-key-that-is-at-least-32-chars-long!";
    private readonly FakeTimeProvider _timeProvider = new(new DateTimeOffset(2026, 10, 20, 12, 0, 0, TimeSpan.Zero));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("short-secret-under-32-chars!")]
    public void Constructor_WithMissingOrShortSecret_ThrowsInvalidOperationException(string? invalidSecret)
    {
        Assert.Throws<InvalidOperationException>(() => new JwtTokenService(invalidSecret!, _timeProvider));
    }

    [Fact]
    public void GenerateTokens_ReturnsValidHs256Tokens_WithExpectedClaimsAndLifetimes()
    {
        var service = new JwtTokenService(ValidSecret, _timeProvider);
        var user = new User("teste@exemplo.com", "hashed_password");

        var tokens = service.GenerateTokens(user);

        Assert.NotNull(tokens.AccessToken);
        Assert.NotNull(tokens.RefreshToken);
        Assert.NotEqual(Guid.Empty, tokens.RefreshTokenJti);
        Assert.NotEmpty(tokens.RefreshTokenHash);

        var handler = new JwtSecurityTokenHandler();

        // Access Token checks
        var accessJwt = handler.ReadJwtToken(tokens.AccessToken);
        Assert.Equal("HS256", accessJwt.Header.Alg);
        Assert.Equal(user.Id.ToString(), accessJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub || c.Type == "sub").Value);
        Assert.Equal(user.Email, accessJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email || c.Type == "email").Value);
        Assert.Equal("access", accessJwt.Claims.First(c => c.Type == "token_use").Value);
        Assert.Equal(_timeProvider.GetUtcNow().AddMinutes(15).UtcDateTime, accessJwt.ValidTo);

        // Refresh Token checks
        var refreshJwt = handler.ReadJwtToken(tokens.RefreshToken);
        Assert.Equal("HS256", refreshJwt.Header.Alg);
        Assert.Equal(user.Id.ToString(), refreshJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub || c.Type == "sub").Value);
        Assert.Equal(user.Email, refreshJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email || c.Type == "email").Value);
        Assert.Equal("refresh", refreshJwt.Claims.First(c => c.Type == "token_use").Value);
        Assert.Equal(tokens.RefreshTokenJti.ToString(), refreshJwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Jti || c.Type == "jti").Value);
        Assert.Equal(_timeProvider.GetUtcNow().AddDays(7).UtcDateTime, refreshJwt.ValidTo);
        Assert.Equal(tokens.RefreshTokenExpiresAt, refreshJwt.ValidTo);

        // Hash verification
        Assert.Equal(service.HashToken(tokens.RefreshToken), tokens.RefreshTokenHash);
    }

    [Fact]
    public void ValidateToken_WithValidToken_ReturnsValidatedToken()
    {
        var service = new JwtTokenService(ValidSecret, _timeProvider);
        var user = new User("teste@exemplo.com", "hashed_password");
        var tokens = service.GenerateTokens(user);

        var validatedAccess = service.ValidateToken(tokens.AccessToken, "access");
        Assert.NotNull(validatedAccess);
        Assert.Equal(user.Id, validatedAccess.UserId);
        Assert.Equal(user.Email, validatedAccess.Email);
        Assert.Equal("access", validatedAccess.TokenUse);

        var validatedRefresh = service.ValidateToken(tokens.RefreshToken, "refresh");
        Assert.NotNull(validatedRefresh);
        Assert.Equal(user.Id, validatedRefresh.UserId);
        Assert.Equal(user.Email, validatedRefresh.Email);
        Assert.Equal(tokens.RefreshTokenJti, validatedRefresh.Jti);
        Assert.Equal("refresh", validatedRefresh.TokenUse);
    }

    [Fact]
    public void ValidateToken_WithWrongTokenUse_ReturnsNull()
    {
        var service = new JwtTokenService(ValidSecret, _timeProvider);
        var user = new User("teste@exemplo.com", "hashed_password");
        var tokens = service.GenerateTokens(user);

        var result = service.ValidateToken(tokens.AccessToken, "refresh");
        Assert.Null(result);
    }

    [Fact]
    public void ValidateToken_WithExpiredToken_ReturnsNull()
    {
        var service = new JwtTokenService(ValidSecret, _timeProvider);
        var user = new User("teste@exemplo.com", "hashed_password");
        var tokens = service.GenerateTokens(user);

        // Advance past access token lifetime (15 mins)
        _timeProvider.Advance(TimeSpan.FromMinutes(16));

        var result = service.ValidateToken(tokens.AccessToken, "access");
        Assert.Null(result);
    }

    [Fact]
    public void ValidateToken_WithTamperedTokenOrInvalidSignature_ReturnsNull()
    {
        var service = new JwtTokenService(ValidSecret, _timeProvider);
        var anotherService = new JwtTokenService("another-secret-key-that-is-at-least-32-chars-long!", _timeProvider);
        var user = new User("teste@exemplo.com", "hashed_password");
        var tokens = service.GenerateTokens(user);

        var resultFromWrongSecret = anotherService.ValidateToken(tokens.AccessToken, "access");
        Assert.Null(resultFromWrongSecret);

        var tamperedResult = service.ValidateToken(tokens.AccessToken + "tampered", "access");
        Assert.Null(tamperedResult);
    }

    [Fact]
    public void ValidateToken_WithMissingEmailClaim_ReturnsNull()
    {
        var service = new JwtTokenService(ValidSecret, _timeProvider);
        var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(ValidSecret));
        var creds = new Microsoft.IdentityModel.Tokens.SigningCredentials(key, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);

        var tokenWithoutEmail = new JwtSecurityToken(
            claims: new[]
            {
                new System.Security.Claims.Claim(JwtRegisteredClaimNames.Sub, Guid.NewGuid().ToString()),
                new System.Security.Claims.Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new System.Security.Claims.Claim("token_use", "access")
            },
            notBefore: _timeProvider.GetUtcNow().UtcDateTime,
            expires: _timeProvider.GetUtcNow().AddMinutes(15).UtcDateTime,
            signingCredentials: creds
        );
        var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenWithoutEmail);

        var result = service.ValidateToken(tokenString, "access");
        Assert.Null(result);
    }

    private class FakeTimeProvider : TimeProvider
    {
        private DateTimeOffset _utcNow;
        public FakeTimeProvider(DateTimeOffset utcNow) => _utcNow = utcNow;
        public override DateTimeOffset GetUtcNow() => _utcNow;
        public void Advance(TimeSpan timeSpan) => _utcNow = _utcNow.Add(timeSpan);
    }
}

