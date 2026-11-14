namespace CardGenerator.Infrastructure.Configuration;

public class LlmOptions
{
    public const string SectionName = "Llm";
    public const string DefaultModel = "deepseek-flash";
    public const int DefaultTimeoutSeconds = 240;
    public const int DefaultMaxTokens = 65536;

    public string Provider { get; set; } = "DeepSeek";
    public string Model { get; set; } = DefaultModel;
    public string? ApiKey { get; set; }
    public string? BaseUrl { get; set; } = "https://api.deepseek.com";
    public int TimeoutSeconds { get; set; } = DefaultTimeoutSeconds;

    /// <summary>Limite máximo de tokens de saída por resposta (65536 = 64K).</summary>
    public int MaxTokens { get; set; } = DefaultMaxTokens;
    public int RetryAttempts { get; set; } = 3;
    public int InitialRetryDelayMs { get; set; } = 1000;

    public string ResolveEndpoint()
    {
        if (string.IsNullOrWhiteSpace(BaseUrl))
            return "https://api.deepseek.com/chat/completions";

        var trimmed = BaseUrl.Trim().TrimEnd('/');
        if (trimmed.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase))
            return trimmed;

        return $"{trimmed}/chat/completions";
    }
}
