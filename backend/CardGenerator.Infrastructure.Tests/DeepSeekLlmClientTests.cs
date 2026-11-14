using System.Net;
using System.Text;
using System.Text.Json;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Configuration;
using CardGenerator.Infrastructure.Llm;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CardGenerator.Infrastructure.Tests;

public class DeepSeekLlmClientTests
{
    [Fact]
    public async Task CompleteAsync_WhenSuccessful_ShouldReturnMessageContentAndSendCorrectHeadersAndPayload()
    {
        // Arrange
        var handler = new MockHttpMessageHandler();
        var successResponse = """
        {
          "id": "chatcmpl-123",
          "object": "chat.completion",
          "created": 1677652288,
          "model": "deepseek-chat",
          "choices": [
            {
              "index": 0,
              "message": {
                "role": "assistant",
                "content": "{\"status\":\"ok\"}"
              },
              "finish_reason": "stop"
            }
          ]
        }
        """;
        handler.Enqueue(HttpStatusCode.OK, successResponse);

        var httpClient = new HttpClient(handler);
        var options = new LlmOptions
        {
            ApiKey = "sk-test-key-123",
            BaseUrl = "https://api.deepseek.com",
            Model = "deepseek-flash"
        };
        var client = new DeepSeekLlmClient(httpClient, options);

        // Act
        var result = await client.CompleteAsync("System instruction", "User query");

        // Assert
        Assert.Equal("{\"status\":\"ok\"}", result);
        Assert.Single(handler.ReceivedRequests);

        var req = handler.ReceivedRequests[0];
        Assert.Equal(HttpMethod.Post, req.Method);
        Assert.Equal("https://api.deepseek.com/chat/completions", req.RequestUri?.ToString());
        Assert.Equal("Bearer", req.Headers.Authorization?.Scheme);
        Assert.Equal("sk-test-key-123", req.Headers.Authorization?.Parameter);

        var requestBody = handler.ReceivedBodies[0];
        using var jsonDoc = JsonDocument.Parse(requestBody);
        var root = jsonDoc.RootElement;
        Assert.Equal("deepseek-flash", root.GetProperty("model").GetString());
        Assert.Equal(0.2, root.GetProperty("temperature").GetDouble());
        Assert.Equal("json_object", root.GetProperty("response_format").GetProperty("type").GetString());
        Assert.Equal(65536, root.GetProperty("max_tokens").GetInt32());

        var messages = root.GetProperty("messages");
        Assert.Equal(2, messages.GetArrayLength());
        Assert.Equal("system", messages[0].GetProperty("role").GetString());
        Assert.Equal("System instruction", messages[0].GetProperty("content").GetString());
        Assert.Equal("user", messages[1].GetProperty("role").GetString());
        Assert.Equal("User query", messages[1].GetProperty("content").GetString());
    }

    [Fact]
    public async Task CompleteAsync_WhenFinishReasonIsLength_ShouldThrowTruncationIaException()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(HttpStatusCode.OK, """
        {"choices":[{"index":0,"message":{"role":"assistant","content":"{\"tickets\": [{\"title\": \"abc"},"finish_reason":"length"}]}
        """);
        var client = new DeepSeekLlmClient(new HttpClient(handler), new LlmOptions { ApiKey = "sk-test", Model = "deepseek-chat" });

        var ex = await Assert.ThrowsAsync<IaException>(() => client.CompleteAsync("s", "u"));

        Assert.Contains("truncada", ex.Message);
    }

    [Fact]
    public async Task CompleteAsync_WhenApiKeyMissing_ShouldThrowIaException()
    {
        // Arrange
        var handler = new MockHttpMessageHandler();
        var httpClient = new HttpClient(handler);
        var options = new LlmOptions
        {
            ApiKey = null
        };
        var client = new DeepSeekLlmClient(httpClient, options);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<IaException>(() => client.CompleteAsync("sys", "user"));
        Assert.Contains("LLM__APIKEY", ex.Message);
    }

    [Fact]
    public async Task CompleteAsync_WhenTransientFailureOccurs_ShouldRetryAndSucceed()
    {
        // Arrange
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(HttpStatusCode.TooManyRequests, "{\"error\": \"Rate limit exceeded\"}");
        handler.Enqueue(HttpStatusCode.OK, """
        {
          "choices": [
            {
              "message": {
                "content": "{\"recovered\": true}"
              }
            }
          ]
        }
        """);

        var httpClient = new HttpClient(handler);
        var options = new LlmOptions
        {
            ApiKey = "sk-test",
            InitialRetryDelayMs = 10,
            RetryAttempts = 2
        };
        var client = new DeepSeekLlmClient(httpClient, options);

        // Act
        var result = await client.CompleteAsync("sys", "user");

        // Assert
        Assert.Equal("{\"recovered\": true}", result);
        Assert.Equal(2, handler.ReceivedRequests.Count);
    }

    [Fact]
    public async Task CompleteAsync_When500OccursOnce_ShouldRetryAndSucceed()
    {
        // Arrange
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(HttpStatusCode.InternalServerError, "Server error 1");
        handler.Enqueue(HttpStatusCode.OK, """
        {
          "choices": [
            {
              "message": {
                "content": "{\"recovered_from_500\": true}"
              }
            }
          ]
        }
        """);

        var httpClient = new HttpClient(handler);
        var options = new LlmOptions
        {
            ApiKey = "sk-test",
            InitialRetryDelayMs = 10,
            RetryAttempts = 2
        };
        var client = new DeepSeekLlmClient(httpClient, options);

        // Act
        var result = await client.CompleteAsync("sys", "user");

        // Assert
        Assert.Equal("{\"recovered_from_500\": true}", result);
        Assert.Equal(2, handler.ReceivedRequests.Count);
    }

    [Fact]
    public async Task CompleteAsync_WhenCallerCancels_ShouldRethrowOperationCanceledException()
    {
        // Arrange
        var handler = new MockHttpMessageHandler();
        var httpClient = new HttpClient(handler);
        var options = new LlmOptions
        {
            ApiKey = "sk-test"
        };
        var client = new DeepSeekLlmClient(httpClient, options);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.CompleteAsync("sys", "user", cts.Token));
    }

    [Fact]
    public async Task CompleteAsync_WhenAllRetriesExhaustedOn500_ShouldThrowIaException()
    {
        // Arrange
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(HttpStatusCode.InternalServerError, "Server error 1");
        handler.Enqueue(HttpStatusCode.InternalServerError, "Server error 2");
        handler.Enqueue(HttpStatusCode.InternalServerError, "Server error 3");

        var httpClient = new HttpClient(handler);
        var options = new LlmOptions
        {
            ApiKey = "sk-test",
            InitialRetryDelayMs = 10,
            RetryAttempts = 2
        };
        var client = new DeepSeekLlmClient(httpClient, options);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<IaException>(() => client.CompleteAsync("sys", "user"));
        Assert.Contains("500", ex.Message);
        Assert.Equal(3, handler.ReceivedRequests.Count);
    }

    [Fact]
    public async Task CompleteAsync_WhenUnauthorized401_ShouldThrowIaExceptionExplainingApiKey()
    {
        // Arrange
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(HttpStatusCode.Unauthorized, "{\"error\": \"Invalid API key\"}");

        var httpClient = new HttpClient(handler);
        var options = new LlmOptions
        {
            ApiKey = "sk-bad-key",
            InitialRetryDelayMs = 10,
            RetryAttempts = 1
        };
        var client = new DeepSeekLlmClient(httpClient, options);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<IaException>(() => client.CompleteAsync("sys", "user"));
        Assert.Contains("401", ex.Message);
        Assert.Contains("LLM__APIKEY", ex.Message);
    }

    [Fact]
    public async Task CompleteAsync_WhenPaymentRequired402_ShouldThrowIaExceptionExplainingBalance()
    {
        // Arrange
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(HttpStatusCode.PaymentRequired, "{\"error\": \"Insufficient Balance\"}");

        var httpClient = new HttpClient(handler);
        var options = new LlmOptions
        {
            ApiKey = "sk-key",
            InitialRetryDelayMs = 10,
            RetryAttempts = 1
        };
        var client = new DeepSeekLlmClient(httpClient, options);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<IaException>(() => client.CompleteAsync("sys", "user"));
        Assert.Contains("402", ex.Message);
        Assert.Contains("Saldo", ex.Message);
    }

    [Fact]
    public async Task CompleteAsync_WhenEmptyChoices_ShouldThrowIaException()
    {
        // Arrange
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(HttpStatusCode.OK, "{\"choices\": []}");

        var httpClient = new HttpClient(handler);
        var options = new LlmOptions
        {
            ApiKey = "sk-key"
        };
        var client = new DeepSeekLlmClient(httpClient, options);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<IaException>(() => client.CompleteAsync("sys", "user"));
        Assert.Contains("sem conteúdo", ex.Message);
    }

    [Fact]
    public void DependencyInjection_WhenApiKeyMissing_ShouldRegisterMockLlmClient()
    {
        // Arrange
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "ConnectionStrings:DefaultConnection", "Host=localhost;Database=test;Username=postgres;Password=postgres" },
            { "Llm:Provider", "DeepSeek" },
            { "Llm:ApiKey", "" },
            { "Auth:JwtSecret", "test-secret-at-least-32-characters-long!" }
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        var services = new ServiceCollection();
        services.AddInfrastructure(configuration);

        using var serviceProvider = services.BuildServiceProvider();

        // Act
        var llmClient = serviceProvider.GetService<ILlmClient>();

        // Assert
        Assert.NotNull(llmClient);
        Assert.IsType<MockLlmClient>(llmClient);
    }

    [Fact]
    public void DependencyInjection_WhenApiKeyPresent_ShouldRegisterDeepSeekLlmClient()
    {
        // Arrange
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "ConnectionStrings:DefaultConnection", "Host=localhost;Database=test;Username=postgres;Password=postgres" },
            { "Llm:Provider", "DeepSeek" },
            { "Llm:ApiKey", "sk-valid-key-xyz" },
            { "Llm:BaseUrl", "https://api.deepseek.com" },
            { "Auth:JwtSecret", "test-secret-at-least-32-characters-long!" }
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        var services = new ServiceCollection();
        services.AddInfrastructure(configuration);

        using var serviceProvider = services.BuildServiceProvider();

        // Act
        var llmClient = serviceProvider.GetService<ILlmClient>();

        // Assert
        Assert.NotNull(llmClient);
        Assert.IsType<DeepSeekLlmClient>(llmClient);
    }

    [Fact]
    public void DependencyInjection_ShouldBindOptionsFromConfiguration()
    {
        // Arrange
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "ConnectionStrings:DefaultConnection", "Host=localhost;Database=test;Username=postgres;Password=postgres" },
            { "Llm:Provider", "CustomProvider" },
            { "Llm:ApiKey", "sk-custom" },
            { "Llm:Model", "custom-model" },
            { "Llm:BaseUrl", "https://custom.endpoint.com" },
            { "Llm:TimeoutSeconds", "120" },
            { "Llm:MaxTokens", "65536" },
            { "Llm:RetryAttempts", "5" },
            { "Llm:InitialRetryDelayMs", "500" },
            { "Auth:JwtSecret", "test-secret-at-least-32-characters-long!" }
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        var services = new ServiceCollection();
        services.AddInfrastructure(configuration);

        using var serviceProvider = services.BuildServiceProvider();

        // Act
        var options = serviceProvider.GetService<LlmOptions>();

        // Assert
        Assert.NotNull(options);
        Assert.Equal("CustomProvider", options.Provider);
        Assert.Equal("sk-custom", options.ApiKey);
        Assert.Equal("custom-model", options.Model);
        Assert.Equal("https://custom.endpoint.com", options.BaseUrl);
        Assert.Equal(120, options.TimeoutSeconds);
        Assert.Equal(65536, options.MaxTokens);
        Assert.Equal(5, options.RetryAttempts);
        Assert.Equal(500, options.InitialRetryDelayMs);
        Assert.Equal("https://custom.endpoint.com/chat/completions", options.ResolveEndpoint());
    }

    internal class MockHttpMessageHandler : HttpMessageHandler
    {
        private readonly Queue<Func<HttpRequestMessage, HttpResponseMessage>> _responses = new();
        public List<HttpRequestMessage> ReceivedRequests { get; } = new();
        public List<string> ReceivedBodies { get; } = new();

        public void Enqueue(HttpStatusCode statusCode, string content)
        {
            _responses.Enqueue(_ => new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(content, Encoding.UTF8, "application/json")
            });
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            ReceivedRequests.Add(request);
            if (request.Content != null)
            {
                ReceivedBodies.Add(await request.Content.ReadAsStringAsync(cancellationToken));
            }

            if (_responses.Count > 0)
            {
                return _responses.Dequeue()(request);
            }

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            };
        }
    }
}
