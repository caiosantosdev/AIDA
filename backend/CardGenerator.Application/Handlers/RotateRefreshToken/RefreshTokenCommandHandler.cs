using CardGenerator.Application.Commands.RotateRefreshToken;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.RotateRefreshToken;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, RefreshTokenResult>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly TimeProvider _timeProvider;

    public RefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository,
        ITokenService tokenService,
        TimeProvider? timeProvider = null)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
        _tokenService = tokenService;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public async Task<RefreshTokenResult> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            throw new InvalidTokenException();
        }

        // Validate cryptographic signature, structure, and token_use without rejecting on lifetime yet,
        // so that an attacker presenting an already-revoked expired token still triggers reuse detection.
        var validatedToken = _tokenService.ValidateToken(request.RefreshToken, TokenUse.Refresh, validateLifetime: false);
        if (validatedToken == null)
        {
            throw new InvalidTokenException();
        }

        var storedToken = await _refreshTokenRepository.GetByIdAsync(validatedToken.Jti, cancellationToken);
        if (storedToken == null)
        {
            throw new InvalidTokenException();
        }

        var tokenHash = _tokenService.HashToken(request.RefreshToken);
        if (storedToken.TokenHash != tokenHash)
        {
            throw new InvalidTokenException();
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;

        // If the token was already revoked, token reuse is detected!
        if (storedToken.RevokedAt != null)
        {
            await _refreshTokenRepository.RevokeAllForUserAsync(storedToken.UserId, now, cancellationToken);
            throw new InvalidTokenException();
        }

        // Verify the token is active (not expired)
        if (!storedToken.IsActive(now))
        {
            throw new InvalidTokenException();
        }

        var user = await _userRepository.GetByIdAsync(storedToken.UserId, cancellationToken);
        if (user == null)
        {
            throw new InvalidTokenException();
        }

        var newTokens = _tokenService.GenerateTokens(user);

        // Revoke the presented refresh token and link it to the replacement
        storedToken.Revoke(newTokens.CreatedAt, newTokens.RefreshTokenJti);

        var newRefreshToken = new RefreshToken(
            newTokens.RefreshTokenJti,
            user.Id,
            newTokens.RefreshTokenHash,
            newTokens.CreatedAt,
            newTokens.RefreshTokenExpiresAt
        );

        await _refreshTokenRepository.RotateAsync(storedToken, newRefreshToken, cancellationToken);

        return new RefreshTokenResult(newTokens.AccessToken, newTokens.RefreshToken);
    }
}
