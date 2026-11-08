using CardGenerator.Application.Commands.Signup;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.Signup;

public class SignupCommandHandler : IRequestHandler<SignupCommand, SignupResult>
{
    private readonly IFeatureFlagRepository _featureFlagRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public SignupCommandHandler(
        IFeatureFlagRepository featureFlagRepository,
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IRefreshTokenRepository refreshTokenRepository)
    {
        _featureFlagRepository = featureFlagRepository;
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _refreshTokenRepository = refreshTokenRepository;
    }

    public async Task<SignupResult> Handle(SignupCommand request, CancellationToken cancellationToken)
    {
        var flag = await _featureFlagRepository.GetByKeyAsync(FeatureFlagKeys.PublicRegistration, cancellationToken);
        if (flag is not { IsEnabled: true })
            throw new RegistrationClosedException();

        var normalizedEmail = User.NormalizeAndValidateEmail(request.Email);
        User.ValidatePassword(request.Password);

        var existing = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (existing != null)
            throw new UserAlreadyExistsException();

        var user = new User(normalizedEmail, _passwordHasher.HashPassword(request.Password));
        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        var tokens = _tokenService.GenerateTokens(user);
        var refreshToken = new RefreshToken(
            tokens.RefreshTokenJti,
            user.Id,
            tokens.RefreshTokenHash,
            tokens.CreatedAt,
            tokens.RefreshTokenExpiresAt);

        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

        return new SignupResult(tokens.AccessToken, tokens.RefreshToken);
    }
}
