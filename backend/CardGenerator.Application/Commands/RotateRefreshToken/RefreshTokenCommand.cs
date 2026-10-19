using MediatR;

namespace CardGenerator.Application.Commands.RotateRefreshToken;

public record RefreshTokenResult(string AccessToken, string RefreshToken);

public record RefreshTokenCommand(string RefreshToken) : IRequest<RefreshTokenResult>;

