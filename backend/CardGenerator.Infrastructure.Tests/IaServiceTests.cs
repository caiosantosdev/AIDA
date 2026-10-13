using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Llm;
using CardGenerator.Infrastructure.Prompts;
using CardGenerator.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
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

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldComposePromptAndParseTickets()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = """
            {
              "tickets": [
                {
                  "ticketNumber": 1,
                  "title": "Funcionalidade A",
                  "type": "Feature",
                  "content": "# [Feature] Funcionalidade A"
                },
                {
                  "ticketNumber": 1,
                  "title": "Funcionalidade A Variação",
                  "type": "Feature",
                  "content": "# [Feature] Funcionalidade A Variação"
                }
              ]
            }
            """
        };

        var promptProvider = new EmbeddedPromptProvider();
        var service = new IaService(promptProvider, fakeLlm);

        var context = new List<ProjectContextItem>
        {
            new(ProjectPart.Backend, "Qual o banco?", "PostgreSQL")
        };
        var answers = new List<GrillMeAnswer>
        {
            new("Qual o formato?", "PDF")
        };

        var drafts = await service.GenerateTicketDraftsAsync("Demanda para exportar", context, answers);

        Assert.Equal(2, drafts.Count);
        Assert.Equal(1, drafts[0].TicketNumber);
        Assert.Equal("Funcionalidade A", drafts[0].Title);
        Assert.Equal("# [Feature] Funcionalidade A", drafts[0].Content);

        // Verify prompt structure
        Assert.Contains(promptProvider.GetTicketInstruction(), fakeLlm.LastSystemPrompt);
        Assert.Contains("BLOCO 1: CONTEXTO GERAL DO PROJETO", fakeLlm.LastUserPrompt);
        Assert.Contains("PostgreSQL", fakeLlm.LastUserPrompt);
        Assert.Contains("BLOCO 2: SOLICITAÇÃO ATUAL DO USUÁRIO", fakeLlm.LastUserPrompt);
        Assert.Contains("Demanda para exportar", fakeLlm.LastUserPrompt);
        Assert.Contains("BLOCO 3: RESPOSTAS DO GRILL ME", fakeLlm.LastUserPrompt);
        Assert.Contains("Qual o formato?", fakeLlm.LastUserPrompt);
        Assert.Contains("PDF", fakeLlm.LastUserPrompt);
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldExplicitlyNoteZeroAnsweredQuestions()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = """
            {
              "tickets": [
                {
                  "ticketNumber": 1,
                  "title": "T1",
                  "type": "Feature",
                  "content": "Conteúdo"
                }
              ]
            }
            """
        };

        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        await service.GenerateTicketDraftsAsync("Demanda", new List<ProjectContextItem>(), new List<GrillMeAnswer>());

        Assert.Contains("Nenhuma pergunta do Grill Me foi respondida pelo usuário.", fakeLlm.LastUserPrompt);
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldStripMarkdownCodeFences()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "```json\n{\n  \"tickets\": [\n    {\n      \"ticketNumber\": 1,\n      \"title\": \"T1\",\n      \"type\": \"Feature\",\n      \"content\": \"C1\"\n    }\n  ]\n}\n```"
        };

        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var drafts = await service.GenerateTicketDraftsAsync("Demanda", new List<ProjectContextItem>(), new List<GrillMeAnswer>());

        Assert.Single(drafts);
        Assert.Equal("T1", drafts[0].Title);
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldThrowIaException_WhenResponseIsEmpty()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "   " };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", new List<ProjectContextItem>(), new List<GrillMeAnswer>()));
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldThrowIaException_WhenJsonIsInvalid()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "not valid json" };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", new List<ProjectContextItem>(), new List<GrillMeAnswer>()));
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldThrowIaException_WhenTicketsArrayIsEmptyOrMissing()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "{\"tickets\": []}" };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", new List<ProjectContextItem>(), new List<GrillMeAnswer>()));
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldThrowIaException_WhenRequiredFieldIsMissing()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "{\"tickets\": [{\"ticketNumber\": 1, \"title\": \"\", \"type\": \"Feature\", \"content\": \"C\"}]}"
        };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", new List<ProjectContextItem>(), new List<GrillMeAnswer>()));
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldThrowIaException_WhenTicketTypeIsNotSupported()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "{\"tickets\": [{\"ticketNumber\": 1, \"title\": \"Bug Fix\", \"type\": \"Bug\", \"content\": \"C\"}]}"
        };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", new List<ProjectContextItem>(), new List<GrillMeAnswer>()));
        Assert.Contains("Bug", ex.Message);
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_WhenBugEnabledThroughConfiguration_ShouldAcceptBugTicket()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Tickets:EnabledTypes:0"] = "Feature",
                ["Tickets:EnabledTypes:1"] = "Bug"
            })
            .Build();

        var promptProvider = new EmbeddedPromptProvider(config);

        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = """
            {
              "tickets": [
                {
                  "ticketNumber": 1,
                  "title": "Correção de Bug Crítico",
                  "type": "Bug",
                  "content": "# [Bug] Correção de Bug Crítico\n\n**Tipo:** Bug\n\n## 🐛 Comportamento Atual vs. Esperado\nErro de login.\n"
                }
              ]
            }
            """
        };

        var service = new IaService(promptProvider, fakeLlm);

        var drafts = await service.GenerateTicketDraftsAsync("Demanda", new List<ProjectContextItem>(), new List<GrillMeAnswer>());

        Assert.Single(drafts);
        Assert.Equal(1, drafts[0].TicketNumber);
        Assert.Equal("Correção de Bug Crítico", drafts[0].Title);
        Assert.Contains("**Tipo:** Bug", drafts[0].Content);
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_WhenTypeIsDisabled_ShouldThrowIaException()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Tickets:EnabledTypes:0"] = "Feature",
                ["Tickets:EnabledTypes:1"] = "Bug"
            })
            .Build();

        var promptProvider = new EmbeddedPromptProvider(config);

        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = """
            {
              "tickets": [
                {
                  "ticketNumber": 1,
                  "title": "Spike de Pesquisa",
                  "type": "Spike",
                  "content": "# [Spike] Pesquisa\n\n**Tipo:** Spike"
                }
              ]
            }
            """
        };

        var service = new IaService(promptProvider, fakeLlm);

        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", new List<ProjectContextItem>(), new List<GrillMeAnswer>()));
        Assert.Contains("Spike", ex.Message);
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldThrowIaException_WhenLlmThrows()
    {
        var fakeLlm = new FakeLlmClient { ExceptionToThrow = new InvalidOperationException("API error") };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", new List<ProjectContextItem>(), new List<GrillMeAnswer>()));
        Assert.Contains("API error", ex.Message);
    }
}
