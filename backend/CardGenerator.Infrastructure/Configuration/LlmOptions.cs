namespace CardGenerator.Infrastructure.Configuration;

public class LlmOptions
{
    public const string SectionName = "Llm";

    public string Provider { get; set; } = "OpenAI";
    public string Model { get; set; } = "gpt-4.1-mini";
    public string? ApiKey { get; set; }
    public string? BaseUrl { get; set; }
}
