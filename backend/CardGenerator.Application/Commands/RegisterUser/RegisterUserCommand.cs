using MediatR;

namespace CardGenerator.Application.Commands.RegisterUser;

public record RegisterUserCommand(string Email) : IRequest<RegisterUserResult>;

public record RegisterUserResult(Guid Id, string Email, string Password);

