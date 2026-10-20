using CardGenerator.Application.Commands.RotateRefreshToken;
using CardGenerator.Application.Handlers.RotateRefreshToken;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using Xunit;

namespace CardGenerator.API.Tests;

public class RefreshTokenCommandHandlerTests
{
    private class FakeUserRepository : IUserRepository
    {
        public User? UserToReturn { get; set; }

        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) => Task.FromResult(UserToReturn);
        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(UserToReturn);
        public Task AddAsync(User user, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private class FakeRefreshTokenRepository : IRefreshTokenRepository
    {
        public RefreshToken? TokenToReturn { get; set; }
        public RefreshToken? AddedToken { get; private set; }
        public RefreshToken? RotatedOldToken { get; private set; }
        public RefreshToken? RotatedNewToken { get; private set; }
        public bool RevokeAllForUserCalled { get; private set; }
        public Guid? RevokedUserId { get; private set; }
        public DateTime? RevokedTimestamp { get; private set; }

        public Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
        {
            AddedToken = refreshToken;
            return Task.CompletedTask;
        }

        public Task<RefreshToken?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(TokenToReturn);
        }

        public Task RotateAsync(RefreshToken oldToken, RefreshToken newToken, CancellationToken cancellationToken = default)
        {
            RotatedOldToken = oldToken;
            RotatedNewToken = newToken;
            AddedToken = newToken;
            return Task.CompletedTask;
        }

        public Task RevokeAsync(RefreshToken token, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task RevokeAllForUserAsync(Guid userId, DateTime revokedAt, CancellationToken cancellationToken = default)
        {
            RevokeAllForUserCalled = true;
            RevokedUserId = userId;
            RevokedTimestamp = revokedAt;
            return Task.CompletedTask;
        }
    }

    private class FakeTokenService : ITokenService
    {
        public ValidatedToken? ValidatedTokenToReturn { get; set; }
        public string TokenHashToReturn { get; set; } = "valid_hash";

        public GeneratedTokens GenerateTokens(User user)
        {
            var now = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc);
            return new GeneratedTokens(
                AccessToken: "new_access_token",
                RefreshToken: "new_refresh_token",
                RefreshTokenJti: Guid.NewGuid(),
                RefreshTokenHash: "new_refresh_hash",
                CreatedAt: now,
                RefreshTokenExpiresAt: now.AddDays(7)
            );
        }

        public ValidatedToken? ValidateToken(string token, string expectedTokenUse, bool validateLifetime = true) => ValidatedTokenToReturn;
        public string HashToken(string token) => TokenHashToReturn;
    }

    private class FakeTimeProvider : TimeProvider
    {
        private DateTimeOffset _utcNow;
        public FakeTimeProvider(DateTimeOffset utcNow) => _utcNow = utcNow;
        public override DateTimeOffset GetUtcNow() => _utcNow;
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Handle_WithNullOrEmptyToken_ThrowsInvalidTokenException(string? invalidToken)
    {
        var tokenRepo = new FakeRefreshTokenRepository();
        var userRepo = new FakeUserRepository();
        var tokenService = new FakeTokenService();
        var timeProvider = new FakeTimeProvider(DateTimeOffset.UtcNow);

        var handler = new RefreshTokenCommandHandler(tokenRepo, userRepo, tokenService, timeProvider);

        await Assert.ThrowsAsync<InvalidTokenException>(() =>
            handler.Handle(new RefreshTokenCommand(invalidToken!), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithCryptographicallyInvalidToken_ThrowsInvalidTokenException()
    {
        var tokenRepo = new FakeRefreshTokenRepository();
        var userRepo = new FakeUserRepository();
        var tokenService = new FakeTokenService { ValidatedTokenToReturn = null };
        var timeProvider = new FakeTimeProvider(DateTimeOffset.UtcNow);

        var handler = new RefreshTokenCommandHandler(tokenRepo, userRepo, tokenService, timeProvider);

        await Assert.ThrowsAsync<InvalidTokenException>(() =>
            handler.Handle(new RefreshTokenCommand("bad.jwt.token"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithUnknownJtiInDb_ThrowsInvalidTokenException()
    {
        var jti = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var tokenRepo = new FakeRefreshTokenRepository { TokenToReturn = null };
        var userRepo = new FakeUserRepository();
        var tokenService = new FakeTokenService
        {
            ValidatedTokenToReturn = new ValidatedToken(userId, "user@test.com", jti, TokenUse.Refresh)
        };
        var timeProvider = new FakeTimeProvider(DateTimeOffset.UtcNow);

        var handler = new RefreshTokenCommandHandler(tokenRepo, userRepo, tokenService, timeProvider);

        await Assert.ThrowsAsync<InvalidTokenException>(() =>
            handler.Handle(new RefreshTokenCommand("valid.jwt.unknown.db"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithMismatchedHash_ThrowsInvalidTokenException()
    {
        var jti = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var storedToken = new RefreshToken(jti, userId, "db_hash_1", now, now.AddDays(7));

        var tokenRepo = new FakeRefreshTokenRepository { TokenToReturn = storedToken };
        var userRepo = new FakeUserRepository();
        var tokenService = new FakeTokenService
        {
            ValidatedTokenToReturn = new ValidatedToken(userId, "user@test.com", jti, TokenUse.Refresh),
            TokenHashToReturn = "different_hash_2"
        };
        var timeProvider = new FakeTimeProvider(now.AddDays(1));

        var handler = new RefreshTokenCommandHandler(tokenRepo, userRepo, tokenService, timeProvider);

        await Assert.ThrowsAsync<InvalidTokenException>(() =>
            handler.Handle(new RefreshTokenCommand("token.string"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithRevokedToken_TriggersReuseDetection_RevokesAllUserSessionsAndThrows()
    {
        var jti = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var now = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc);
        var storedToken = new RefreshToken(jti, userId, "matching_hash", now, now.AddDays(7));
        storedToken.Revoke(now.AddDays(1), Guid.NewGuid()); // Already revoked!

        var tokenRepo = new FakeRefreshTokenRepository { TokenToReturn = storedToken };
        var userRepo = new FakeUserRepository();
        var tokenService = new FakeTokenService
        {
            ValidatedTokenToReturn = new ValidatedToken(userId, "user@test.com", jti, TokenUse.Refresh),
            TokenHashToReturn = "matching_hash"
        };
        var checkTime = now.AddDays(2);
        var timeProvider = new FakeTimeProvider(checkTime);

        var handler = new RefreshTokenCommandHandler(tokenRepo, userRepo, tokenService, timeProvider);

        await Assert.ThrowsAsync<InvalidTokenException>(() =>
            handler.Handle(new RefreshTokenCommand("token.string"), CancellationToken.None));

        Assert.True(tokenRepo.RevokeAllForUserCalled);
        Assert.Equal(userId, tokenRepo.RevokedUserId);
        Assert.Equal(checkTime, tokenRepo.RevokedTimestamp);
    }

    [Fact]
    public async Task Handle_WithRevokedAndExpiredToken_TriggersReuseDetection_RevokesAllUserSessionsAndThrows()
    {
        var jti = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var now = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc);
        var storedToken = new RefreshToken(jti, userId, "matching_hash", now, now.AddDays(7));
        storedToken.Revoke(now.AddDays(1), Guid.NewGuid()); // Already revoked!

        var tokenRepo = new FakeRefreshTokenRepository { TokenToReturn = storedToken };
        var userRepo = new FakeUserRepository();
        var tokenService = new FakeTokenService
        {
            ValidatedTokenToReturn = new ValidatedToken(userId, "user@test.com", jti, TokenUse.Refresh),
            TokenHashToReturn = "matching_hash"
        };
        var expiredTime = now.AddDays(10); // Expired past 7 days!
        var timeProvider = new FakeTimeProvider(expiredTime);

        var handler = new RefreshTokenCommandHandler(tokenRepo, userRepo, tokenService, timeProvider);

        await Assert.ThrowsAsync<InvalidTokenException>(() =>
            handler.Handle(new RefreshTokenCommand("token.string"), CancellationToken.None));

        Assert.True(tokenRepo.RevokeAllForUserCalled);
        Assert.Equal(userId, tokenRepo.RevokedUserId);
        Assert.Equal(expiredTime, tokenRepo.RevokedTimestamp);
    }

    [Fact]
    public async Task Handle_WithExpiredToken_ThrowsInvalidTokenExceptionWithoutRevokingAll()
    {
        var jti = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var now = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc);
        var storedToken = new RefreshToken(jti, userId, "matching_hash", now, now.AddDays(7));

        var tokenRepo = new FakeRefreshTokenRepository { TokenToReturn = storedToken };
        var userRepo = new FakeUserRepository();
        var tokenService = new FakeTokenService
        {
            ValidatedTokenToReturn = new ValidatedToken(userId, "user@test.com", jti, TokenUse.Refresh),
            TokenHashToReturn = "matching_hash"
        };
        var expiredTime = now.AddDays(8); // past expiration
        var timeProvider = new FakeTimeProvider(expiredTime);

        var handler = new RefreshTokenCommandHandler(tokenRepo, userRepo, tokenService, timeProvider);

        await Assert.ThrowsAsync<InvalidTokenException>(() =>
            handler.Handle(new RefreshTokenCommand("token.string"), CancellationToken.None));

        Assert.False(tokenRepo.RevokeAllForUserCalled);
    }

    [Fact]
    public async Task Handle_WithValidActiveToken_RotatesOldToken_PersistsNewToken_AndReturnsTokenPair()
    {
        var jti = Guid.NewGuid();
        var existingUser = new User("user@test.com", "pass_hash");
        var now = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc);
        var storedToken = new RefreshToken(jti, existingUser.Id, "matching_hash", now, now.AddDays(7));

        var tokenRepo = new FakeRefreshTokenRepository { TokenToReturn = storedToken };
        var userRepo = new FakeUserRepository { UserToReturn = existingUser };
        var tokenService = new FakeTokenService
        {
            ValidatedTokenToReturn = new ValidatedToken(existingUser.Id, "user@test.com", jti, TokenUse.Refresh),
            TokenHashToReturn = "matching_hash"
        };
        var currentTime = now.AddDays(1);
        var timeProvider = new FakeTimeProvider(currentTime);

        var handler = new RefreshTokenCommandHandler(tokenRepo, userRepo, tokenService, timeProvider);

        var result = await handler.Handle(new RefreshTokenCommand("valid.refresh.token"), CancellationToken.None);

        Assert.Equal("new_access_token", result.AccessToken);
        Assert.Equal("new_refresh_token", result.RefreshToken);

        // Verify old token was revoked and linked to replacement
        Assert.NotNull(storedToken.RevokedAt);
        Assert.NotNull(storedToken.ReplacedById);
        Assert.NotNull(tokenRepo.AddedToken);
        Assert.Equal(storedToken.ReplacedById, tokenRepo.AddedToken.Id);

        // Verify new token persisted
        Assert.Equal(existingUser.Id, tokenRepo.AddedToken.UserId);
        Assert.Equal("new_refresh_hash", tokenRepo.AddedToken.TokenHash);
    }
}
