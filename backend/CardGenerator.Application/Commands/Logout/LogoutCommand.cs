using MediatR;

namespace CardGenerator.Application.Commands.Logout;

public record LogoutCommand(string? RefreshToken) : IRequest;

