using System.Text;
using System.Text.Json;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Llm;

namespace CardGenerator.Infrastructure.Services;

public class IaService : IIaService
{
    private readonly IPromptProvider _promptProvider;
    private readonly ILlmClient _llmClient;

    public IaService(IPromptProvider promptProvider, ILlmClient llmClient)
    {
        _promptProvider = promptProvider;
        _llmClient = llmClient;
    }

    public async Task<GrillMeResult> GenerateGrillMeQuestionsAsync(
        string userInput,
        IReadOnlyList<ProjectContextItem> projectContext,
        CancellationToken cancellationToken = default)
    {
        var systemPrompt = _promptProvider.GetGrillMeInstruction();
        var userPrompt = BuildUserPrompt(userInput, projectContext);

        string rawResponse;
        try
        {
            rawResponse = await _llmClient.CompleteAsync(systemPrompt, userPrompt, cancellationToken);
        }
        catch (Exception ex)
        {
            throw new IaException($"Falha na comunicação com o serviço de IA: {ex.Message}", ex);
        }

        if (string.IsNullOrWhiteSpace(rawResponse))
            throw new IaException("O serviço de IA retornou uma resposta vazia.");

        var cleanJson = ExtractJson(rawResponse);

        LlmGrillMeResponse? parsed;
        try
        {
            parsed = JsonSerializer.Deserialize<LlmGrillMeResponse>(cleanJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (Exception ex)
        {
            throw new IaException("O serviço de IA retornou um formato JSON inválido.", ex);
        }

        if (parsed?.Questions == null)
            throw new IaException("A resposta do serviço de IA não contém os campos obrigatórios.");

        var drafts = new List<GrillMeQuestionDraft>();
        foreach (var q in parsed.Questions.Take(6))
        {
            if (string.IsNullOrWhiteSpace(q.Text))
                throw new IaException("A resposta do serviço de IA contém pergunta com texto vazio.");

            drafts.Add(new GrillMeQuestionDraft(
                q.Text.Trim(),
                q.Reason?.Trim() ?? string.Empty,
                string.IsNullOrWhiteSpace(q.SuggestedAnswer) ? null : q.SuggestedAnswer.Trim()));
        }

        return new GrillMeResult(drafts);
    }

    public Task<IReadOnlyList<OnboardingQuestionSeed>> GenerateOnboardingQuestionsAsync(
        string projectName,
        ProjectScope scope,
        CancellationToken cancellationToken = default)
    {
        // Delegates to default canned onboarding questions until LLM onboarding is built
        var mock = new MockIaService();
        return mock.GenerateOnboardingQuestionsAsync(projectName, scope, cancellationToken);
    }

    public Task<IReadOnlyList<TicketDraftSeed>> GenerateTicketDraftsAsync(
        string userInput,
        ProjectScope scope,
        CancellationToken cancellationToken = default)
    {
        // Delegates to default canned drafts until ticket 02/07
        var mock = new MockIaService();
        return mock.GenerateTicketDraftsAsync(userInput, scope, cancellationToken);
    }

    private static string BuildUserPrompt(string userInput, IReadOnlyList<ProjectContextItem> projectContext)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=========================================");
        sb.AppendLine("CONTEXTO DO PROJETO");
        sb.AppendLine("=========================================");

        if (projectContext.Count == 0)
        {
            sb.AppendLine("Nenhum contexto prévio registrado.");
        }
        else
        {
            var grouped = projectContext.GroupBy(c => c.Part);
            foreach (var group in grouped)
            {
                sb.AppendLine();
                sb.AppendLine($"[{group.Key}]");
                foreach (var item in group)
                {
                    sb.AppendLine($"- Pergunta: {item.Question}");
                    sb.AppendLine($"  Resposta: {item.Answer}");
                }
            }
        }

        sb.AppendLine();
        sb.AppendLine("=========================================");
        sb.AppendLine("INPUT DO USUÁRIO");
        sb.AppendLine("=========================================");
        sb.AppendLine(userInput);

        return sb.ToString();
    }

    private static string ExtractJson(string text)
    {
        var trimmed = text.Trim();
        if (trimmed.StartsWith("```"))
        {
            var firstLineEnd = trimmed.IndexOf('\n');
            if (firstLineEnd != -1)
            {
                trimmed = trimmed.Substring(firstLineEnd + 1);
            }
            if (trimmed.EndsWith("```"))
            {
                trimmed = trimmed.Substring(0, trimmed.Length - 3);
            }
            trimmed = trimmed.Trim();
        }
        return trimmed;
    }

    private class LlmGrillMeResponse
    {
        public List<LlmGrillMeQuestionItem>? Questions { get; set; }
    }

    private class LlmGrillMeQuestionItem
    {
        public string? Text { get; set; }
        public string? Reason { get; set; }
        public string? SuggestedAnswer { get; set; }
    }
}
