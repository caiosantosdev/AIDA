using CardGenerator.Application.Queries.GetConfig;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CardGenerator.Application.Handlers.GetConfig;

public class GetConfigQueryHandler : IRequestHandler<GetConfigQuery, ConfigResult>
{
    private readonly IFeatureFlagRepository _featureFlagRepository;
    private readonly ILogger<GetConfigQueryHandler> _logger;

    public GetConfigQueryHandler(IFeatureFlagRepository featureFlagRepository, ILogger<GetConfigQueryHandler> logger)
    {
        _featureFlagRepository = featureFlagRepository;
        _logger = logger;
    }

    public async Task<ConfigResult> Handle(GetConfigQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var flag = await _featureFlagRepository.GetByKeyAsync(FeatureFlagKeys.PublicRegistration, cancellationToken);
            return new ConfigResult(flag is { IsEnabled: true });
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Falha ao ler a feature flag {Key}; considerando fechada.", FeatureFlagKeys.PublicRegistration);
            return new ConfigResult(false);
        }
    }
}
