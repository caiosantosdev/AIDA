using MediatR;

namespace CardGenerator.Application.Commands.Login;

public record LoginResult(string AccessToken, string RefreshToken);

public record LoginCommand(string Email, string Password) : IRequest<LoginResult>;

