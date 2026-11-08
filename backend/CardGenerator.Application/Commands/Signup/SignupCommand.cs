using MediatR;

namespace CardGenerator.Application.Commands.Signup;

public record SignupResult(string AccessToken, string RefreshToken);

public record SignupCommand(string Email, string Password) : IRequest<SignupResult>;
