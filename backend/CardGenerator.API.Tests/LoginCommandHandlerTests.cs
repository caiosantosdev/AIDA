using CardGenerator.Application.Commands.Login;
using CardGenerator.Application.Handlers.Login;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using Xunit;

namespace CardGenerator.API.Tests;

public class LoginCommandHandlerTests
{
    private class DummyPasswordHasherSpy : IPasswordHasher
    {
        public bool VerifyDummyPasswordCalled { get; private set; }
        public string? LastDummyPasswordPassed { get; private set; }
        public bool VerifyPasswordCalled { get; private set; }
        public bool PasswordVerificationResult { get; set; } = true;

        public string HashPassword(string password) => "hashed_" + password;

        public bool VerifyPassword(string password, string passwordHash)
        {
            VerifyPasswordCalled = true;
            return PasswordVerificationResult;
        }

        public void VerifyDummyPassword(string password)
        {
            VerifyDummyPasswordCalled = true;
            LastDummyPasswordPassed = password;
        }
    }

    private class FakeUserRepository : IUserRepository
    {
        public User? UserToReturn { get; set; }

        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(UserToReturn);
        }

        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(UserToReturn);
        public Task AddAsync(User user, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private class FakeRefreshTokenRepository : IRefreshTokenRepository
    {
        public RefreshToken? AddedToken { get; private set; }

        public Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
        {
            AddedToken = refreshToken;
            return Task.CompletedTask;
        }

        public Task<RefreshToken?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<RefreshToken?>(null);
        public Task RotateAsync(RefreshToken oldToken, RefreshToken newToken, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task RevokeAsync(RefreshToken token, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task RevokeAllForUserAsync(Guid userId, DateTime revokedAt, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private class FakeTokenService : ITokenService
    {
        public GeneratedTokens GenerateTokens(User user)
        {
            var now = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc);
            return new GeneratedTokens(
                AccessToken: "access_token_123",
                RefreshToken: "refresh_token_123",
                RefreshTokenJti: Guid.NewGuid(),
                RefreshTokenHash: "hash_123",
                CreatedAt: now,
                RefreshTokenExpiresAt: now.AddDays(7)
            );
        }

        public ValidatedToken? ValidateToken(string token, string expectedTokenUse, bool validateLifetime = true) => null;
        public string HashToken(string token) => "hash_" + token;
    }

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_CallsVerifyDummyPasswordAndThrowsInvalidCredentialsException()
    {
        var hasherSpy = new DummyPasswordHasherSpy();
        var userRepo = new FakeUserRepository { UserToReturn = null };
        var tokenRepo = new FakeRefreshTokenRepository();
        var tokenService = new FakeTokenService();

        var handler = new LoginCommandHandler(userRepo, hasherSpy, tokenService, tokenRepo);

        var ex = await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            handler.Handle(new LoginCommand("unknown@domain.com", "MyPassword123!"), CancellationToken.None));

        Assert.Equal("e-mail ou senha incorretos", ex.Message);
        Assert.True(hasherSpy.VerifyDummyPasswordCalled);
        Assert.Equal("MyPassword123!", hasherSpy.LastDummyPasswordPassed);
        Assert.False(hasherSpy.VerifyPasswordCalled);
        Assert.Null(tokenRepo.AddedToken);
    }

    [Fact]
    public async Task Handle_WhenPasswordIsIncorrect_ThrowsInvalidCredentialsExceptionWithoutDummyVerification()
    {
        var hasherSpy = new DummyPasswordHasherSpy { PasswordVerificationResult = false };
        var existingUser = new User("user@domain.com", "valid_hash");
        var userRepo = new FakeUserRepository { UserToReturn = existingUser };
        var tokenRepo = new FakeRefreshTokenRepository();
        var tokenService = new FakeTokenService();

        var handler = new LoginCommandHandler(userRepo, hasherSpy, tokenService, tokenRepo);

        var ex = await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            handler.Handle(new LoginCommand("user@domain.com", "WrongPassword!"), CancellationToken.None));

        Assert.Equal("e-mail ou senha incorretos", ex.Message);
        Assert.False(hasherSpy.VerifyDummyPasswordCalled);
        Assert.True(hasherSpy.VerifyPasswordCalled);
        Assert.Null(tokenRepo.AddedToken);
    }

    [Fact]
    public async Task Handle_WhenCredentialsAreValid_ReturnsTokensAndPersistsRefreshToken()
    {
        var hasherSpy = new DummyPasswordHasherSpy { PasswordVerificationResult = true };
        var existingUser = new User("user@domain.com", "valid_hash");
        var userRepo = new FakeUserRepository { UserToReturn = existingUser };
        var tokenRepo = new FakeRefreshTokenRepository();
        var tokenService = new FakeTokenService();

        var handler = new LoginCommandHandler(userRepo, hasherSpy, tokenService, tokenRepo);

        var result = await handler.Handle(new LoginCommand("user@domain.com", "CorrectPassword!"), CancellationToken.None);

        Assert.Equal("access_token_123", result.AccessToken);
        Assert.Equal("refresh_token_123", result.RefreshToken);
        Assert.NotNull(tokenRepo.AddedToken);
        Assert.Equal(existingUser.Id, tokenRepo.AddedToken.UserId);
        Assert.Equal("hash_123", tokenRepo.AddedToken.TokenHash);
    }
}

