using CardGenerator.Application.Commands.Logout;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ITokenService _tokenService;
    private readonly TimeProvider _timeProvider;

    public LogoutCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        ITokenService tokenService,
        TimeProvider? timeProvider = null)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _tokenService = tokenService;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return;
        }

        // Validate cryptographic structure, signature and token_use claim.
        // We do not reject based on lifetime here so that users logging out with an expired session
        // still have their refresh token marked revoked in the database.
        var validatedToken = _tokenService.ValidateToken(request.RefreshToken, TokenUse.Refresh, validateLifetime: false);
        if (validatedToken == null)
        {
            return;
        }

        var storedToken = await _refreshTokenRepository.GetByIdAsync(validatedToken.Jti, cancellationToken);
        if (storedToken == null)
        {
            return;
        }

        if (storedToken.UserId != validatedToken.UserId)
        {
            return;
        }

        var tokenHash = _tokenService.HashToken(request.RefreshToken);
        if (storedToken.TokenHash != tokenHash)
        {
            return;
        }

        // Idempotent: only revoke if not already revoked
        if (storedToken.RevokedAt == null)
        {
            var now = _timeProvider.GetUtcNow().UtcDateTime;
            storedToken.Revoke(now);
            await _refreshTokenRepository.RevokeAsync(storedToken, cancellationToken);
        }
    }
}

