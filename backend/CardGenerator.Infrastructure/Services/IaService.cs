using System.Text;
using System.Text.Json;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Llm;
using Microsoft.Extensions.Logging;

namespace CardGenerator.Infrastructure.Services;

public class IaService : IIaService
{
    private readonly IPromptProvider _promptProvider;
    private readonly ILlmClient _llmClient;
    private readonly IReadOnlyList<string> _enabledTypes;
    private readonly ILogger<IaService>? _logger;

    private const int MaxJsonAttempts = 2;

    private static readonly JsonSerializerOptions LlmJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        AllowTrailingCommas = true,
        ReadCommentHandling = JsonCommentHandling.Skip
    };

    public IaService(
        IPromptProvider promptProvider,
        ILlmClient llmClient,
        CardGenerator.Infrastructure.Configuration.TicketOptions? ticketOptions = null,
        ILogger<IaService>? logger = null)
    {
        _promptProvider = promptProvider;
        _llmClient = llmClient;
        _logger = logger;
        _enabledTypes = ticketOptions?.EnabledTypes != null && ticketOptions.EnabledTypes.Count > 0
            ? ticketOptions.EnabledTypes
            : promptProvider.GetEnabledTicketTypes();
    }

    public Task<GrillMeResult> GenerateGrillMeQuestionsAsync(
        string userInput,
        ProjectContext projectContext,
        CancellationToken cancellationToken = default)
    {
        var systemPrompt = _promptProvider.GetGrillMeInstruction();
        var userPrompt = BuildUserPrompt(userInput, projectContext);
        return ExecuteGrillMeAsync(systemPrompt, userPrompt, 6, cancellationToken);
    }

    public Task<GrillMeResult> GenerateGrillMeRound2QuestionsAsync(
        string userInput,
        ProjectContext projectContext,
        IReadOnlyList<GrillMeAnswer> answeredQuestions,
        CancellationToken cancellationToken = default)
    {
        var systemPrompt = _promptProvider.GetGrillMeRound2Instruction();
        var userPrompt = BuildGrillMeRound2UserPrompt(userInput, projectContext, answeredQuestions);
        return ExecuteGrillMeAsync(systemPrompt, userPrompt, 4, cancellationToken);
    }

    private async Task<GrillMeResult> ExecuteGrillMeAsync(
        string systemPrompt,
        string userPrompt,
        int maxQuestions,
        CancellationToken cancellationToken)
    {
        var parsed = await CompleteJsonAsync<LlmGrillMeResponse>(systemPrompt, userPrompt, cancellationToken);

        if (parsed?.Questions == null)
            throw new IaException("A resposta do serviço de IA não contém os campos obrigatórios.");

        var drafts = new List<GrillMeQuestionDraft>();
        foreach (var q in parsed.Questions.Take(maxQuestions))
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

    public async Task<IReadOnlyList<OnboardingQuestionSeed>> GenerateOnboardingQuestionsAsync(
        string projectName,
        ProjectScope scope,
        string? projectDescription = null,
        CancellationToken cancellationToken = default)
    {
        var systemPrompt = _promptProvider.GetOnboardingInstruction();
        var userPrompt = BuildOnboardingUserPrompt(projectName, scope, projectDescription);

        var parsed = await CompleteJsonAsync<LlmOnboardingResponse>(systemPrompt, userPrompt, cancellationToken);

        if (parsed?.Questions == null || parsed.Questions.Count == 0)
            throw new IaException("A resposta do serviço de IA não contém perguntas de onboarding.");

        var seeds = new List<OnboardingQuestionSeed>();
        foreach (var q in parsed.Questions)
        {
            if (string.IsNullOrWhiteSpace(q.QuestionText))
                throw new IaException("A resposta do serviço de IA contém pergunta com texto vazio.");

            if (q.Order <= 0)
                throw new IaException("A resposta do serviço de IA contém pergunta com ordenação inválida.");

            var part = ParseProjectPart(q.ProjectPart);

            seeds.Add(new OnboardingQuestionSeed(
                q.QuestionText.Trim(),
                part,
                q.Order
            ));
        }

        return seeds;
    }

    public async Task<IReadOnlyList<TicketDraftSeed>> GenerateTicketDraftsAsync(
        string userInput,
        ProjectContext projectContext,
        IReadOnlyList<GrillMeAnswer> answeredQuestions,
        CancellationToken cancellationToken = default)
    {
        var systemPrompt = _promptProvider.GetTicketInstruction();
        var userPrompt = BuildTicketUserPrompt(userInput, projectContext, answeredQuestions);

        var parsed = await CompleteJsonAsync<LlmTicketsResponse>(systemPrompt, userPrompt, cancellationToken);

        if (parsed?.Tickets == null || parsed.Tickets.Count == 0)
            throw new IaException("A resposta do serviço de IA não contém os campos obrigatórios.");

        var drafts = new List<TicketDraftSeed>();
        foreach (var t in parsed.Tickets)
        {
            if (t.TicketNumber <= 0 ||
                string.IsNullOrWhiteSpace(t.Title) ||
                string.IsNullOrWhiteSpace(t.Content) ||
                string.IsNullOrWhiteSpace(t.Type))
            {
                throw new IaException("A resposta do serviço de IA não contém os campos obrigatórios.");
            }

            var normalizedType = CardGenerator.Infrastructure.Prompts.EmbeddedPromptProvider.NormalizeTypeName(t.Type);
            bool isSupported = _enabledTypes.Any(enabled =>
                string.Equals(CardGenerator.Infrastructure.Prompts.EmbeddedPromptProvider.NormalizeTypeName(enabled), normalizedType, StringComparison.OrdinalIgnoreCase));

            if (!isSupported)
            {
                throw new IaException($"O tipo de ticket '{t.Type}' não é suportado.");
            }

            drafts.Add(new TicketDraftSeed(
                t.TicketNumber,
                t.Title.Trim(),
                t.Content.Trim()));
        }

        return drafts;
    }

    private static string BuildGrillMeRound2UserPrompt(
        string userInput,
        ProjectContext projectContext,
        IReadOnlyList<GrillMeAnswer> answeredQuestions)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=========================================");
        sb.AppendLine("BLOCO 1: CONTEXTO GERAL DO PROJETO");
        sb.AppendLine("=========================================");

        AppendProjectContext(sb, projectContext);

        sb.AppendLine();
        sb.AppendLine("=========================================");
        sb.AppendLine("BLOCO 2: SOLICITAÇÃO ATUAL DO USUÁRIO");
        sb.AppendLine("=========================================");
        sb.AppendLine(userInput);

        sb.AppendLine();
        sb.AppendLine("=========================================");
        sb.AppendLine("BLOCO 3: RESPOSTAS DO GRILL ME (RODADA 1)");
        sb.AppendLine("=========================================");

        if (answeredQuestions.Count == 0)
        {
            sb.AppendLine("Nenhuma pergunta do Grill Me foi respondida pelo usuário.");
        }
        else
        {
            foreach (var item in answeredQuestions)
            {
                sb.AppendLine($"- Pergunta: {item.QuestionText}");
                sb.AppendLine($"  Resposta: {item.AnswerText}");
            }
        }

        return sb.ToString();
    }

    private static string BuildTicketUserPrompt(
        string userInput,
        ProjectContext projectContext,
        IReadOnlyList<GrillMeAnswer> answeredQuestions)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=========================================");
        sb.AppendLine("BLOCO 1: CONTEXTO GERAL DO PROJETO");
        sb.AppendLine("=========================================");

        AppendProjectContext(sb, projectContext);

        sb.AppendLine();
        sb.AppendLine("=========================================");
        sb.AppendLine("BLOCO 2: SOLICITAÇÃO ATUAL DO USUÁRIO");
        sb.AppendLine("=========================================");
        sb.AppendLine(userInput);

        sb.AppendLine();
        sb.AppendLine("=========================================");
        sb.AppendLine("BLOCO 3: RESPOSTAS DO GRILL ME");
        sb.AppendLine("=========================================");

        if (answeredQuestions.Count == 0)
        {
            sb.AppendLine("Nenhuma pergunta do Grill Me foi respondida pelo usuário.");
        }
        else
        {
            foreach (var item in answeredQuestions)
            {
                sb.AppendLine($"- Pergunta: {item.QuestionText}");
                sb.AppendLine($"  Resposta: {item.AnswerText}");
            }
        }

        return sb.ToString();
    }

    private static string BuildUserPrompt(string userInput, ProjectContext projectContext)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=========================================");
        sb.AppendLine("CONTEXTO DO PROJETO");
        sb.AppendLine("=========================================");

        AppendProjectContext(sb, projectContext);

        sb.AppendLine();
        sb.AppendLine("=========================================");
        sb.AppendLine("INPUT DO USUÁRIO");
        sb.AppendLine("=========================================");
        sb.AppendLine(userInput);

        return sb.ToString();
    }

    private static void AppendProjectContext(StringBuilder sb, ProjectContext projectContext)
    {
        sb.AppendLine($"PROJETO: {projectContext.Name} (Escopo: {projectContext.Scope})");
        sb.AppendLine($"DESCRIÇÃO: {(string.IsNullOrWhiteSpace(projectContext.Description) ? "Nenhuma descrição informada." : projectContext.Description)}");

        if (projectContext.Items.Count == 0)
        {
            sb.AppendLine();
            sb.AppendLine("Nenhum contexto técnico adicional registrado.");
            return;
        }

        var grouped = projectContext.Items.GroupBy(c => c.Part);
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

    /// <summary>
    /// Chama a LLM e desserializa a resposta como JSON. Como a saída de LLMs é não determinística
    /// (truncamento, texto extra, tipos divergentes), tenta novamente uma vez antes de falhar.
    /// </summary>
    private async Task<T> CompleteJsonAsync<T>(string systemPrompt, string userPrompt, CancellationToken cancellationToken)
        where T : class
    {
        IaException? lastFailure = null;

        for (var attempt = 1; attempt <= MaxJsonAttempts; attempt++)
        {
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
            {
                lastFailure = new IaException("O serviço de IA retornou uma resposta vazia.");
                _logger?.LogWarning("Resposta vazia da LLM para {Target} (tentativa {Attempt}/{Max}).",
                    typeof(T).Name, attempt, MaxJsonAttempts);
                continue;
            }

            try
            {
                var parsed = JsonSerializer.Deserialize<T>(ExtractJson(rawResponse), LlmJsonOptions);
                if (parsed != null)
                    return parsed;

                lastFailure = new IaException("O serviço de IA retornou um formato JSON inválido.");
            }
            catch (JsonException ex)
            {
                lastFailure = new IaException("O serviço de IA retornou um formato JSON inválido.", ex);
                _logger?.LogWarning(ex,
                    "JSON inválido da LLM para {Target} (tentativa {Attempt}/{Max}). Path: {Path}, Linha: {Line}, Posição: {Pos}. Tamanho: {Length} chars. Início: {Head} ... Fim: {Tail}",
                    typeof(T).Name, attempt, MaxJsonAttempts, ex.Path, ex.LineNumber, ex.BytePositionInLine,
                    rawResponse.Length, Truncate(rawResponse, 300, fromEnd: false), Truncate(rawResponse, 300, fromEnd: true));
            }
        }

        throw lastFailure!;
    }

    private static string Truncate(string text, int max, bool fromEnd) =>
        text.Length <= max ? text : fromEnd ? text[^max..] : text[..max];

    /// <summary>
    /// Extrai o objeto JSON da resposta, tolerando cercas markdown (```json) e texto antes/depois do objeto.
    /// </summary>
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

        var start = trimmed.IndexOf('{');
        var end = trimmed.LastIndexOf('}');
        if (start > 0 && end > start)
        {
            trimmed = trimmed.Substring(start, end - start + 1);
        }

        return trimmed;
    }

    private static string BuildOnboardingUserPrompt(string projectName, ProjectScope scope, string? projectDescription)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=========================================");
        sb.AppendLine("DADOS DO PROJETO PARA ONBOARDING");
        sb.AppendLine("=========================================");
        sb.AppendLine($"NOME DO PROJETO: {projectName}");
        sb.AppendLine($"ESCOPO DO PROJETO: {scope}");
        if (!string.IsNullOrWhiteSpace(projectDescription))
        {
            sb.AppendLine($"DESCRIÇÃO DO PROJETO: {projectDescription.Trim()}");
        }
        return sb.ToString();
    }

    private static ProjectPart ParseProjectPart(string? partString)
    {
        if (string.IsNullOrWhiteSpace(partString))
            throw new IaException("A resposta do serviço de IA contém pergunta com área arquitetural não informada.");

        if (Enum.TryParse<ProjectPart>(partString.Trim(), ignoreCase: true, out var part))
            return part;

        throw new IaException($"A área arquitetural '{partString}' retornada pelo serviço de IA não é suportada.");
    }

    private class LlmOnboardingResponse
    {
        public List<LlmOnboardingQuestionItem>? Questions { get; set; }
    }

    private class LlmOnboardingQuestionItem
    {
        public string? QuestionText { get; set; }
        public string? ProjectPart { get; set; }
        public int Order { get; set; }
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

    private class LlmTicketsResponse
    {
        public List<LlmTicketItem>? Tickets { get; set; }
    }

    private class LlmTicketItem
    {
        public int TicketNumber { get; set; }
        public string? Title { get; set; }
        public string? Type { get; set; }
        public string? Content { get; set; }
    }
}
