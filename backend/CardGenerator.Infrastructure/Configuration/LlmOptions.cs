namespace CardGenerator.Infrastructure.Configuration;

public class LlmOptions
{
    public const string SectionName = "Llm";

    public string Provider { get; set; } = "DeepSeek";
    public string Model { get; set; } = "deepseek-chat";
    public string? ApiKey { get; set; }
    public string? BaseUrl { get; set; } = "https://api.deepseek.com";
    public int TimeoutSeconds { get; set; } = 60;

    /// <summary>Limite de tokens de saída. DeepSeek (deepseek-chat) aceita no máximo 8192.</summary>
    public int MaxTokens { get; set; } = 8192;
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
