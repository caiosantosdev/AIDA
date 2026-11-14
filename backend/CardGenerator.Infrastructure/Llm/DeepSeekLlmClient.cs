using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;
using Polly.Timeout;

namespace CardGenerator.Infrastructure.Llm;

public class DeepSeekLlmClient : ILlmClient
{
    private readonly HttpClient _httpClient;
    private readonly LlmOptions _options;
    private readonly ILogger<DeepSeekLlmClient>? _logger;
    private readonly ResiliencePipeline<HttpResponseMessage> _pipeline;

    public DeepSeekLlmClient(
        HttpClient httpClient,
        LlmOptions options,
        ILogger<DeepSeekLlmClient>? logger = null)
    {
        _httpClient = httpClient;
        _options = options;
        _logger = logger;

        var retryAttempts = options.RetryAttempts > 0 ? options.RetryAttempts : 3;
        var initialDelay = TimeSpan.FromMilliseconds(options.InitialRetryDelayMs > 0 ? options.InitialRetryDelayMs : 1000);
        var timeout = TimeSpan.FromSeconds(options.TimeoutSeconds > 0 ? options.TimeoutSeconds : LlmOptions.DefaultTimeoutSeconds);

        _pipeline = new ResiliencePipelineBuilder<HttpResponseMessage>()
            .AddRetry(new RetryStrategyOptions<HttpResponseMessage>
            {
                MaxRetryAttempts = retryAttempts,
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                Delay = initialDelay,
                ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                    .Handle<HttpRequestException>()
                    .Handle<TimeoutRejectedException>()
                    .Handle<TimeoutException>()
                    .Handle<TaskCanceledException>()
                    .HandleResult(response => response.StatusCode == HttpStatusCode.TooManyRequests ||
                                              (int)response.StatusCode >= 500),
                OnRetry = args =>
                {
                    _logger?.LogWarning(
                        args.Outcome.Exception,
                        "Tentativa {AttemptNumber} ao chamar API da LLM falhou. Aguardando {Delay} antes de tentar novamente. Status: {StatusCode}",
                        args.AttemptNumber,
                        args.RetryDelay,
                        args.Outcome.Result?.StatusCode);
                    return ValueTask.CompletedTask;
                }
            })
            .AddTimeout(new TimeoutStrategyOptions
            {
                Timeout = timeout
            })
            .Build();
    }

    public async Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new IaException("Chave de API do DeepSeek não configurada. Defina a variável LLM__APIKEY (ou DEEPSEEK_API_KEY).");
        }

        var endpoint = _options.ResolveEndpoint();

        var requestPayload = new
        {
            model = string.IsNullOrWhiteSpace(_options.Model) ? LlmOptions.DefaultModel : _options.Model,
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            temperature = 0.2,
            max_tokens = _options.MaxTokens > 0 ? _options.MaxTokens : LlmOptions.DefaultMaxTokens,
            response_format = new { type = "json_object" }
        };

        var jsonBody = JsonSerializer.Serialize(requestPayload);

        HttpResponseMessage response;
        try
        {
            response = await _pipeline.ExecuteAsync(async state =>
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
                {
                    Content = new StringContent(jsonBody, Encoding.UTF8, "application/json")
                };

                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                return await _httpClient.SendAsync(request, state);
            }, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (IaException)
        {
            throw;
        }
        catch (TimeoutRejectedException ex)
        {
            throw new IaException("Tempo limite excedido ao comunicar com o serviço DeepSeek.", ex);
        }
        catch (Exception ex)
        {
            throw new IaException($"Falha na comunicação com o serviço de IA: {ex.Message}", ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = string.Empty;
            try
            {
                errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
            }
            catch
            {
                // ignore
            }

            throw response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => new IaException("Chave de API do DeepSeek inválida ou não autorizada (HTTP 401). Verifique a variável LLM__APIKEY."),
                HttpStatusCode.PaymentRequired => new IaException("Saldo insuficiente na conta DeepSeek (HTTP 402). Verifique seus créditos na plataforma."),
                HttpStatusCode.TooManyRequests => new IaException("Limite de requisições excedido na API DeepSeek (HTTP 429). Tente novamente em instantes."),
                var code when (int)code >= 500 => new IaException($"O serviço DeepSeek está temporariamente instável (HTTP {(int)code}). Tente novamente em instantes."),
                _ => new IaException($"Erro retornado pela API DeepSeek (HTTP {(int)response.StatusCode}): {errorBody}")
            };
        }

        string rawResponse;
        try
        {
            rawResponse = await response.Content.ReadAsStringAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            throw new IaException($"Falha ao ler a resposta da API DeepSeek: {ex.Message}", ex);
        }

        if (string.IsNullOrWhiteSpace(rawResponse))
        {
            throw new IaException("O serviço de IA retornou uma resposta vazia.");
        }

        LlmChatCompletionResponse? completion;
        try
        {
            completion = JsonSerializer.Deserialize<LlmChatCompletionResponse>(rawResponse, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (Exception ex)
        {
            throw new IaException("O serviço de IA retornou um formato de resposta inválido.", ex);
        }

        var choice = completion?.Choices?.FirstOrDefault();

        if (string.Equals(choice?.FinishReason, "length", StringComparison.OrdinalIgnoreCase))
        {
            _logger?.LogWarning("Resposta da LLM truncada por limite de tokens (finish_reason=length, max_tokens={MaxTokens}).", _options.MaxTokens);
            throw new IaException("A resposta do serviço de IA foi truncada por exceder o limite de tokens. Tente simplificar a demanda ou tente novamente.");
        }

        var content = choice?.Message?.Content;
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new IaException("O serviço de IA retornou uma resposta sem conteúdo na mensagem.");
        }

        return content;
    }

    private class LlmChatCompletionResponse
    {
        public List<LlmChoiceItem>? Choices { get; set; }
    }

    private class LlmChoiceItem
    {
        public LlmMessageItem? Message { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("finish_reason")]
        public string? FinishReason { get; set; }
    }

    private class LlmMessageItem
    {
        public string? Content { get; set; }
    }
}

