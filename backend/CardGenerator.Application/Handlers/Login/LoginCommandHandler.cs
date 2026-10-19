using CardGenerator.Application.Commands.Login;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IRefreshTokenRepository refreshTokenRepository)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _refreshTokenRepository = refreshTokenRepository;
    }

    public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email ?? string.Empty;
        var password = request.Password ?? string.Empty;
        var normalizedEmail = email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user == null)
        {
            _passwordHasher.VerifyDummyPassword(password);
            throw new InvalidCredentialsException();
        }

        var isPasswordValid = _passwordHasher.VerifyPassword(password, user.PasswordHash);
        if (!isPasswordValid)
        {
            throw new InvalidCredentialsException();
        }

        var tokens = _tokenService.GenerateTokens(user);

        var refreshToken = new RefreshToken(
            tokens.RefreshTokenJti,
            user.Id,
            tokens.RefreshTokenHash,
            tokens.CreatedAt,
            tokens.RefreshTokenExpiresAt
        );

        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

        return new LoginResult(tokens.AccessToken, tokens.RefreshToken);
    }
}
