using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Llm;
using CardGenerator.Infrastructure.Prompts;
using CardGenerator.Infrastructure.Services;
using Xunit;

namespace CardGenerator.Infrastructure.Tests;

public class IaServiceTests
{
    private class FakeLlmClient : ILlmClient
    {
        public string? ResponseToReturn { get; set; }
        public Exception? ExceptionToThrow { get; set; }
        public string? LastSystemPrompt { get; private set; }
        public string? LastUserPrompt { get; private set; }

        public Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
        {
            LastSystemPrompt = systemPrompt;
            LastUserPrompt = userPrompt;

            if (ExceptionToThrow != null)
                throw ExceptionToThrow;

            return Task.FromResult(ResponseToReturn ?? "{}");
        }
    }

    [Fact]
    public async Task IaService_ShouldComposePromptAndParseQuestions()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = """
            {
              "questions": [
                {
                  "text": "Qual o formato do arquivo exportado?",
                  "reason": "Esclarecer formato.",
                  "suggestedAnswer": "CSV ou PDF"
                }
              ]
            }
            """
        };

        var promptProvider = new EmbeddedPromptProvider();
        var service = new IaService(promptProvider, fakeLlm);

        var context = new List<ProjectContextItem>
        {
            new(ProjectPart.Backend, "Qual a tecnologia?", ".NET 10"),
            new(ProjectPart.Frontend, "Qual a lib visual?", "MUI v5")
        };

        var result = await service.GenerateGrillMeQuestionsAsync("Criar botão de exportar", context);

        Assert.NotNull(result);
        Assert.Single(result.Questions);
        Assert.Equal("Qual o formato do arquivo exportado?", result.Questions[0].Text);
        Assert.Equal("Esclarecer formato.", result.Questions[0].Reason);
        Assert.Equal("CSV ou PDF", result.Questions[0].SuggestedAnswer);

        // Verify prompt composition
        Assert.Contains(promptProvider.GetGrillMeInstruction(), fakeLlm.LastSystemPrompt);
        Assert.Contains("CONTEXTO DO PROJETO", fakeLlm.LastUserPrompt);
        Assert.Contains("[Backend]", fakeLlm.LastUserPrompt);
        Assert.Contains(".NET 10", fakeLlm.LastUserPrompt);
        Assert.Contains("[Frontend]", fakeLlm.LastUserPrompt);
        Assert.Contains("MUI v5", fakeLlm.LastUserPrompt);
        Assert.Contains("Criar botão de exportar", fakeLlm.LastUserPrompt);
    }

    [Fact]
    public async Task IaService_ShouldStripMarkdownCodeFences()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "```json\n{\n  \"questions\": [\n    {\n      \"text\": \"Pergunta 1\",\n      \"reason\": \"Motivo\",\n      \"suggestedAnswer\": null\n    }\n  ]\n}\n```"
        };

        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var result = await service.GenerateGrillMeQuestionsAsync("Demanda", new List<ProjectContextItem>());

        Assert.Single(result.Questions);
        Assert.Equal("Pergunta 1", result.Questions[0].Text);
    }

    [Fact]
    public async Task IaService_ShouldCapQuestionsAtSix()
    {
        var questionsJson = string.Join(",", Enumerable.Range(1, 10).Select(i => $"{{\"text\": \"Pergunta {i}\", \"reason\": \"R\", \"suggestedAnswer\": null}}"));
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = $"{{\"questions\": [{questionsJson}]}}"
        };

        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var result = await service.GenerateGrillMeQuestionsAsync("Demanda", new List<ProjectContextItem>());

        Assert.Equal(6, result.Questions.Count);
    }

    [Fact]
    public async Task IaService_ShouldHandleEmptyQuestionsList()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "{\"questions\": []}"
        };

        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var result = await service.GenerateGrillMeQuestionsAsync("Demanda", new List<ProjectContextItem>());

        Assert.Empty(result.Questions);
    }

    [Fact]
    public async Task IaService_ShouldThrowIaException_WhenResponseIsEmpty()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "   " };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateGrillMeQuestionsAsync("Demanda", new List<ProjectContextItem>()));
    }

    [Fact]
    public async Task IaService_ShouldThrowIaException_WhenJsonIsInvalid()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "not a json" };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateGrillMeQuestionsAsync("Demanda", new List<ProjectContextItem>()));
    }

    [Fact]
    public async Task IaService_ShouldThrowIaException_WhenQuestionsMissing()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "{\"otherField\": 123}" };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateGrillMeQuestionsAsync("Demanda", new List<ProjectContextItem>()));
    }

    [Fact]
    public async Task IaService_ShouldThrowIaException_WhenQuestionTextIsEmpty()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "{\"questions\": [{\"text\": \" \", \"reason\": \"R\", \"suggestedAnswer\": null}]}"
        };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateGrillMeQuestionsAsync("Demanda", new List<ProjectContextItem>()));
    }

    [Fact]
    public async Task IaService_ShouldThrowIaException_WhenLlmThrows()
    {
        var fakeLlm = new FakeLlmClient { ExceptionToThrow = new HttpRequestException("Timeout") };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateGrillMeQuestionsAsync("Demanda", new List<ProjectContextItem>()));
        Assert.Contains("Timeout", ex.Message);
    }
}
