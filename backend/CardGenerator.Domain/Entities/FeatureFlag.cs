using CardGenerator.Domain.Common;
using CardGenerator.Domain.Exceptions;

namespace CardGenerator.Domain.Entities;

public class FeatureFlag : AuditableEntity
{
    public string Key { get; private set; } = string.Empty;
    public bool IsEnabled { get; private set; }

    public FeatureFlag(string key, bool isEnabled) : base()
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ValidationException("A chave da feature flag é obrigatória.");

        Key = key.Trim();
        IsEnabled = isEnabled;
    }

    protected FeatureFlag() : base()
    {
    }
}
