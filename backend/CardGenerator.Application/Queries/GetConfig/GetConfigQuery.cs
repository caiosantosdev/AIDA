using MediatR;

namespace CardGenerator.Application.Queries.GetConfig;

public record GetConfigQuery : IRequest<ConfigResult>;

public record ConfigResult(bool PublicRegistrationEnabled);
