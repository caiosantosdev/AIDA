using CardGenerator.Application.Commands.Logout;
using CardGenerator.Application.Handlers.Logout;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Interfaces;
using Xunit;

namespace CardGenerator.API.Tests;

public class LogoutCommandHandlerTests
{
    private class FakeRefreshTokenRepository : IRefreshTokenRepository
    {
        public RefreshToken? TokenToReturn { get; set; }
        public bool RevokeCalled { get; private set; }
        public RefreshToken? RevokedToken { get; private set; }
        public DateTime? RevokedTimestamp { get; private set; }

        public Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<RefreshToken?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(TokenToReturn);
        public Task RotateAsync(RefreshToken oldToken, RefreshToken newToken, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task RevokeAsync(RefreshToken token, CancellationToken cancellationToken = default)
        {
            RevokeCalled = true;
            RevokedToken = token;
            return Task.CompletedTask;
        }

        public Task RevokeAllForUserAsync(Guid userId, DateTime revokedAt, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private class FakeTokenService : ITokenService
    {
        public ValidatedToken? ValidatedTokenToReturn { get; set; }
        public string TokenHashToReturn { get; set; } = "matching_hash";

        public GeneratedTokens GenerateTokens(User user) => throw new NotImplementedException();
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
    public async Task Handle_WithNullOrEmptyToken_DoesNothing(string? token)
    {
        var tokenRepo = new FakeRefreshTokenRepository();
        var tokenService = new FakeTokenService();
        var timeProvider = new FakeTimeProvider(DateTimeOffset.UtcNow);

        var handler = new LogoutCommandHandler(tokenRepo, tokenService, timeProvider);

        await handler.Handle(new LogoutCommand(token), CancellationToken.None);

        Assert.False(tokenRepo.RevokeCalled);
    }

    [Fact]
    public async Task Handle_WithCryptographicallyInvalidToken_DoesNothing()
    {
        var tokenRepo = new FakeRefreshTokenRepository();
        var tokenService = new FakeTokenService { ValidatedTokenToReturn = null };
        var timeProvider = new FakeTimeProvider(DateTimeOffset.UtcNow);

        var handler = new LogoutCommandHandler(tokenRepo, tokenService, timeProvider);

        await handler.Handle(new LogoutCommand("invalid.jwt.token"), CancellationToken.None);

        Assert.False(tokenRepo.RevokeCalled);
    }

    [Fact]
    public async Task Handle_WithUnknownJtiInDb_DoesNothing()
    {
        var jti = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var tokenRepo = new FakeRefreshTokenRepository { TokenToReturn = null };
        var tokenService = new FakeTokenService
        {
            ValidatedTokenToReturn = new ValidatedToken(userId, "user@test.com", jti, TokenUse.Refresh)
        };
        var timeProvider = new FakeTimeProvider(DateTimeOffset.UtcNow);

        var handler = new LogoutCommandHandler(tokenRepo, tokenService, timeProvider);

        await handler.Handle(new LogoutCommand("valid.jwt.unknown.db"), CancellationToken.None);

        Assert.False(tokenRepo.RevokeCalled);
    }

    [Fact]
    public async Task Handle_WithMismatchedUserId_DoesNothing()
    {
        var jti = Guid.NewGuid();
        var userIdFromToken = Guid.NewGuid();
        var userIdInDb = Guid.NewGuid();
        var now = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc);
        var storedToken = new RefreshToken(jti, userIdInDb, "matching_hash", now, now.AddDays(7));

        var tokenRepo = new FakeRefreshTokenRepository { TokenToReturn = storedToken };
        var tokenService = new FakeTokenService
        {
            ValidatedTokenToReturn = new ValidatedToken(userIdFromToken, "user@test.com", jti, TokenUse.Refresh),
            TokenHashToReturn = "matching_hash"
        };
        var timeProvider = new FakeTimeProvider(now.AddHours(1));

        var handler = new LogoutCommandHandler(tokenRepo, tokenService, timeProvider);

        await handler.Handle(new LogoutCommand("token.string"), CancellationToken.None);

        Assert.False(tokenRepo.RevokeCalled);
        Assert.Null(storedToken.RevokedAt);
    }

    [Fact]
    public async Task Handle_WithMismatchedHash_DoesNothing()
    {
        var jti = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var now = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc);
        var storedToken = new RefreshToken(jti, userId, "matching_hash", now, now.AddDays(7));

        var tokenRepo = new FakeRefreshTokenRepository { TokenToReturn = storedToken };
        var tokenService = new FakeTokenService
        {
            ValidatedTokenToReturn = new ValidatedToken(userId, "user@test.com", jti, TokenUse.Refresh),
            TokenHashToReturn = "different_hash"
        };
        var timeProvider = new FakeTimeProvider(now.AddHours(1));

        var handler = new LogoutCommandHandler(tokenRepo, tokenService, timeProvider);

        await handler.Handle(new LogoutCommand("token.string"), CancellationToken.None);

        Assert.False(tokenRepo.RevokeCalled);
        Assert.Null(storedToken.RevokedAt);
    }

    [Fact]
    public async Task Handle_WithAlreadyRevokedToken_DoesNothingAndIsIdempotent()
    {
        var jti = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var now = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc);
        var originalRevokedAt = now.AddHours(1);
        var storedToken = new RefreshToken(jti, userId, "matching_hash", now, now.AddDays(7));
        storedToken.Revoke(originalRevokedAt);

        var tokenRepo = new FakeRefreshTokenRepository { TokenToReturn = storedToken };
        var tokenService = new FakeTokenService
        {
            ValidatedTokenToReturn = new ValidatedToken(userId, "user@test.com", jti, TokenUse.Refresh),
            TokenHashToReturn = "matching_hash"
        };
        var secondLogoutTime = now.AddHours(2);
        var timeProvider = new FakeTimeProvider(secondLogoutTime);

        var handler = new LogoutCommandHandler(tokenRepo, tokenService, timeProvider);

        await handler.Handle(new LogoutCommand("token.string"), CancellationToken.None);

        Assert.False(tokenRepo.RevokeCalled);
        Assert.Equal(originalRevokedAt, storedToken.RevokedAt);
    }

    [Fact]
    public async Task Handle_WithValidActiveToken_RevokesToken()
    {
        var jti = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var now = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc);
        var storedToken = new RefreshToken(jti, userId, "matching_hash", now, now.AddDays(7));

        var tokenRepo = new FakeRefreshTokenRepository { TokenToReturn = storedToken };
        var tokenService = new FakeTokenService
        {
            ValidatedTokenToReturn = new ValidatedToken(userId, "user@test.com", jti, TokenUse.Refresh),
            TokenHashToReturn = "matching_hash"
        };
        var logoutTime = now.AddHours(2);
        var timeProvider = new FakeTimeProvider(logoutTime);

        var handler = new LogoutCommandHandler(tokenRepo, tokenService, timeProvider);

        await handler.Handle(new LogoutCommand("token.string"), CancellationToken.None);

        Assert.True(tokenRepo.RevokeCalled);
        Assert.Equal(storedToken, tokenRepo.RevokedToken);
        Assert.Equal(logoutTime, storedToken.RevokedAt);
        Assert.Null(storedToken.ReplacedById);
    }

    [Fact]
    public async Task Handle_WithExpiredUnrevokedToken_StillRevokesToken()
    {
        var jti = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var now = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc);
        var storedToken = new RefreshToken(jti, userId, "matching_hash", now, now.AddDays(7));

        var tokenRepo = new FakeRefreshTokenRepository { TokenToReturn = storedToken };
        var tokenService = new FakeTokenService
        {
            ValidatedTokenToReturn = new ValidatedToken(userId, "user@test.com", jti, TokenUse.Refresh),
            TokenHashToReturn = "matching_hash"
        };
        var expiredLogoutTime = now.AddDays(10);
        var timeProvider = new FakeTimeProvider(expiredLogoutTime);

        var handler = new LogoutCommandHandler(tokenRepo, tokenService, timeProvider);

        await handler.Handle(new LogoutCommand("token.string"), CancellationToken.None);

        Assert.True(tokenRepo.RevokeCalled);
        Assert.Equal(expiredLogoutTime, storedToken.RevokedAt);
    }
}

