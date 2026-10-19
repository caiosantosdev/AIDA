using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Exceptions;
using Xunit;

namespace CardGenerator.Domain.Tests;

public class RefreshTokenTests
{
    [Fact]
    public void RefreshToken_Creation_WithValidParameters_ShouldInitializeCorrectly()
    {
        var jti = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var tokenHash = "sha256_hash_here";
        var createdAt = DateTime.UtcNow;
        var expiresAt = createdAt.AddDays(7);

        var token = new RefreshToken(jti, userId, tokenHash, createdAt, expiresAt);

        Assert.Equal(jti, token.Id);
        Assert.Equal(userId, token.UserId);
        Assert.Equal(tokenHash, token.TokenHash);
        Assert.Equal(createdAt, token.CreatedAt);
        Assert.Equal(expiresAt, token.ExpiresAt);
        Assert.Null(token.RevokedAt);
        Assert.Null(token.ReplacedById);
        Assert.True(token.IsActive(createdAt.AddDays(1)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void RefreshToken_Creation_WithInvalidTokenHash_ShouldThrowValidationException(string? invalidHash)
    {
        var jti = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        var ex = Assert.Throws<ValidationException>(() =>
            new RefreshToken(jti, userId, invalidHash!, now, now.AddDays(7)));

        Assert.Contains("hash", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RefreshToken_Creation_WithEmptyIds_ShouldThrowValidationException()
    {
        var now = DateTime.UtcNow;

        Assert.Throws<ValidationException>(() =>
            new RefreshToken(Guid.Empty, Guid.NewGuid(), "hash", now, now.AddDays(7)));

        Assert.Throws<ValidationException>(() =>
            new RefreshToken(Guid.NewGuid(), Guid.Empty, "hash", now, now.AddDays(7)));
    }

    [Fact]
    public void RefreshToken_Creation_WithInvalidExpiration_ShouldThrowValidationException()
    {
        var now = DateTime.UtcNow;

        var ex = Assert.Throws<ValidationException>(() =>
            new RefreshToken(Guid.NewGuid(), Guid.NewGuid(), "hash", now, now.AddSeconds(-1)));

        Assert.Contains("expiração", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RefreshToken_IsActive_WhenExpired_ShouldReturnFalse()
    {
        var now = DateTime.UtcNow;
        var token = new RefreshToken(Guid.NewGuid(), Guid.NewGuid(), "hash", now, now.AddDays(7));

        Assert.True(token.IsActive(now.AddDays(6)));
        Assert.False(token.IsActive(now.AddDays(8)));
    }

    [Fact]
    public void RefreshToken_Revoke_ShouldSetRevokedAtAndReplacedByIdAndDeactivate()
    {
        var now = DateTime.UtcNow;
        var token = new RefreshToken(Guid.NewGuid(), Guid.NewGuid(), "hash", now, now.AddDays(7));
        var replacedById = Guid.NewGuid();
        var revokeTime = now.AddDays(2);

        token.Revoke(revokeTime, replacedById);

        Assert.Equal(revokeTime, token.RevokedAt);
        Assert.Equal(replacedById, token.ReplacedById);
        Assert.False(token.IsActive(now.AddDays(3)));
    }
}

