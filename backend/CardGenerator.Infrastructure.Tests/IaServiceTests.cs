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

    private class SequenceLlmClient : ILlmClient
    {
        private readonly Queue<string> _responses;
        public int Calls { get; private set; }

        public SequenceLlmClient(params string[] responses) => _responses = new Queue<string>(responses);

        public Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
        {
            Calls++;
            return Task.FromResult(_responses.Count > 0 ? _responses.Dequeue() : "");
        }
    }

    private static ProjectContext CreateTestContext(
        IReadOnlyList<ProjectContextItem>? items = null,
        string name = "Projeto Teste",
        ProjectScope scope = ProjectScope.Backend,
        string? description = "Descrição de teste do projeto")
    {
        return new ProjectContext(name, scope, description, items ?? new List<ProjectContextItem>());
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

        var result = await service.GenerateGrillMeQuestionsAsync("Criar botão de exportar", CreateTestContext(context));

        Assert.NotNull(result);
        Assert.Single(result.Questions);
        Assert.Equal("Qual o formato do arquivo exportado?", result.Questions[0].Text);
        Assert.Equal("Esclarecer formato.", result.Questions[0].Reason);
        Assert.Equal("CSV ou PDF", result.Questions[0].SuggestedAnswer);

        // Verify prompt composition
        Assert.Contains(promptProvider.GetGrillMeInstruction(), fakeLlm.LastSystemPrompt);
        Assert.Contains("CONTEXTO DO PROJETO", fakeLlm.LastUserPrompt);
        Assert.Contains("PROJETO: Projeto Teste", fakeLlm.LastUserPrompt);
        Assert.Contains("DESCRIÇÃO: Descrição de teste do projeto", fakeLlm.LastUserPrompt);
        Assert.Contains("[Backend]", fakeLlm.LastUserPrompt);
        Assert.Contains(".NET 10", fakeLlm.LastUserPrompt);
        Assert.Contains("[Frontend]", fakeLlm.LastUserPrompt);
        Assert.Contains("MUI v5", fakeLlm.LastUserPrompt);
        Assert.Contains("Criar botão de exportar", fakeLlm.LastUserPrompt);
    }

    [Fact]
    public async Task GenerateGrillMeRound2QuestionsAsync_ShouldComposePromptAndLimitToFourQuestions()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = @"{
                ""questions"": [
                    { ""text"": ""Pergunta 1?"", ""reason"": ""Motivo 1"", ""suggestedAnswer"": ""Sugestão 1"" },
                    { ""text"": ""Pergunta 2?"", ""reason"": ""Motivo 2"", ""suggestedAnswer"": null },
                    { ""text"": ""Pergunta 3?"", ""reason"": ""Motivo 3"", ""suggestedAnswer"": null },
                    { ""text"": ""Pergunta 4?"", ""reason"": ""Motivo 4"", ""suggestedAnswer"": null },
                    { ""text"": ""Pergunta 5 excedente?"", ""reason"": ""Motivo 5"", ""suggestedAnswer"": null }
                ]
            }"
        };

        var promptProvider = new EmbeddedPromptProvider();
        var service = new IaService(promptProvider, fakeLlm);

        var answeredRound1 = new List<GrillMeAnswer>
        {
            new("Qual o formato?", "PDF")
        };

        var result = await service.GenerateGrillMeRound2QuestionsAsync("Criar botão", CreateTestContext(), answeredRound1);

        Assert.NotNull(result);
        Assert.Equal(4, result.Questions.Count); // Enforces Max 4 (Take(4))
        Assert.Equal("Pergunta 1?", result.Questions[0].Text);

        Assert.Contains(promptProvider.GetGrillMeRound2Instruction(), fakeLlm.LastSystemPrompt);
        Assert.Contains("BLOCO 3: RESPOSTAS DO GRILL ME (RODADA 1)", fakeLlm.LastUserPrompt);
        Assert.Contains("Qual o formato?", fakeLlm.LastUserPrompt);
        Assert.Contains("PDF", fakeLlm.LastUserPrompt);
    }

    [Fact]
    public async Task IaService_ShouldStripMarkdownCodeFences()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "```json\n{\n  \"questions\": [\n    {\n      \"text\": \"Pergunta 1\",\n      \"reason\": \"Motivo\",\n      \"suggestedAnswer\": null\n    }\n  ]\n}\n```"
        };

        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var result = await service.GenerateGrillMeQuestionsAsync("Demanda", CreateTestContext());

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
        var result = await service.GenerateGrillMeQuestionsAsync("Demanda", CreateTestContext());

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
        var result = await service.GenerateGrillMeQuestionsAsync("Demanda", CreateTestContext());

        Assert.Empty(result.Questions);
    }

    [Fact]
    public async Task IaService_ShouldThrowIaException_WhenResponseIsEmpty()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "   " };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateGrillMeQuestionsAsync("Demanda", CreateTestContext()));
    }

    [Fact]
    public async Task IaService_ShouldThrowIaException_WhenJsonIsInvalid()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "not a json" };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateGrillMeQuestionsAsync("Demanda", CreateTestContext()));
    }

    [Fact]
    public async Task IaService_ShouldRetryOnce_WhenFirstResponseIsInvalidJson()
    {
        var fakeLlm = new SequenceLlmClient("{\"questions\": [{\"text\": \"Trunc", "{\"questions\": [{\"text\": \"Pergunta?\", \"reason\": \"r\", \"suggestedAnswer\": null}]}");
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var result = await service.GenerateGrillMeRound2QuestionsAsync("Demanda", CreateTestContext(), new List<GrillMeAnswer>());

        Assert.Single(result.Questions);
        Assert.Equal(2, fakeLlm.Calls);
    }

    [Fact]
    public async Task IaService_ShouldThrowIaException_AfterAllAttemptsReturnInvalidJson()
    {
        var fakeLlm = new SequenceLlmClient("not json", "still not json");
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", CreateTestContext(), new List<GrillMeAnswer>()));

        Assert.Contains("JSON inválido", ex.Message);
        Assert.Equal(2, fakeLlm.Calls);
    }

    [Fact]
    public async Task IaService_ShouldIgnoreTextAroundJsonObject()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "Aqui está o resultado:\n{\"questions\": [{\"text\": \"P?\", \"reason\": \"r\"}]}\nEspero ter ajudado."
        };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var result = await service.GenerateGrillMeQuestionsAsync("Demanda", CreateTestContext());

        Assert.Single(result.Questions);
    }

    [Fact]
    public async Task IaService_ShouldThrowIaException_WhenQuestionsMissing()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "{\"otherField\": 123}" };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateGrillMeQuestionsAsync("Demanda", CreateTestContext()));
    }

    [Fact]
    public async Task IaService_ShouldThrowIaException_WhenQuestionTextIsEmpty()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "{\"questions\": [{\"text\": \" \", \"reason\": \"R\", \"suggestedAnswer\": null}]}"
        };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateGrillMeQuestionsAsync("Demanda", CreateTestContext()));
    }

    [Fact]
    public async Task IaService_ShouldThrowIaException_WhenLlmThrows()
    {
        var fakeLlm = new FakeLlmClient { ExceptionToThrow = new HttpRequestException("Timeout") };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateGrillMeQuestionsAsync("Demanda", CreateTestContext()));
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

        var drafts = await service.GenerateTicketDraftsAsync("Demanda para exportar", CreateTestContext(context), answers);

        Assert.Equal(2, drafts.Count);
        Assert.Equal(1, drafts[0].TicketNumber);
        Assert.Equal("Funcionalidade A", drafts[0].Title);
        Assert.Equal("# [Feature] Funcionalidade A", drafts[0].Content);

        // Verify prompt structure
        Assert.Contains(promptProvider.GetTicketInstruction(), fakeLlm.LastSystemPrompt);
        Assert.Contains("BLOCO 1: CONTEXTO GERAL DO PROJETO", fakeLlm.LastUserPrompt);
        Assert.Contains("PROJETO: Projeto Teste", fakeLlm.LastUserPrompt);
        Assert.Contains("DESCRIÇÃO: Descrição de teste do projeto", fakeLlm.LastUserPrompt);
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
        await service.GenerateTicketDraftsAsync("Demanda", CreateTestContext(), new List<GrillMeAnswer>());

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
        var drafts = await service.GenerateTicketDraftsAsync("Demanda", CreateTestContext(), new List<GrillMeAnswer>());

        Assert.Single(drafts);
        Assert.Equal("T1", drafts[0].Title);
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldThrowIaException_WhenResponseIsEmpty()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "   " };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", CreateTestContext(), new List<GrillMeAnswer>()));
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldThrowIaException_WhenJsonIsInvalid()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "not valid json" };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", CreateTestContext(), new List<GrillMeAnswer>()));
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldThrowIaException_WhenTicketsArrayIsEmptyOrMissing()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "{\"tickets\": []}" };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", CreateTestContext(), new List<GrillMeAnswer>()));
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldThrowIaException_WhenRequiredFieldIsMissing()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "{\"tickets\": [{\"ticketNumber\": 1, \"title\": \"\", \"type\": \"Feature\", \"content\": \"C\"}]}"
        };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", CreateTestContext(), new List<GrillMeAnswer>()));
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldThrowIaException_WhenTicketTypeIsNotSupported()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "{\"tickets\": [{\"ticketNumber\": 1, \"title\": \"Epic Title\", \"type\": \"Epic\", \"content\": \"C\"}]}"
        };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", CreateTestContext(), new List<GrillMeAnswer>()));
        Assert.Contains("Epic", ex.Message);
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

        var drafts = await service.GenerateTicketDraftsAsync("Demanda", CreateTestContext(), new List<GrillMeAnswer>());

        Assert.Single(drafts);
        Assert.Equal(1, drafts[0].TicketNumber);
        Assert.Equal("Correção de Bug Crítico", drafts[0].Title);
        Assert.Contains("**Tipo:** Bug", drafts[0].Content);
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_WithDefaultConfiguration_ShouldAcceptAllFourTypes()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = """
            {
              "tickets": [
                { "ticketNumber": 1, "title": "Feat 1", "type": "Feature", "content": "# [Feature] F" },
                { "ticketNumber": 1, "title": "Feat 1 Var", "type": "Feature", "content": "# [Feature] F Var" },
                { "ticketNumber": 2, "title": "Bug 1", "type": "Bug", "content": "# [Bug] B" },
                { "ticketNumber": 2, "title": "Bug 1 Var", "type": "Bug", "content": "# [Bug] B Var" },
                { "ticketNumber": 3, "title": "Spike 1", "type": "Spike", "content": "# [Spike] S" },
                { "ticketNumber": 3, "title": "Spike 1 Var", "type": "Spike", "content": "# [Spike] S Var" },
                { "ticketNumber": 4, "title": "Chore 1", "type": "Tarefa Técnica", "content": "# [Tarefa Técnica] T" },
                { "ticketNumber": 4, "title": "Chore 1 Var", "type": "TechnicalTask", "content": "# [Tarefa Técnica] T Var" }
              ]
            }
            """
        };

        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var drafts = await service.GenerateTicketDraftsAsync("Demanda ampla", CreateTestContext(), new List<GrillMeAnswer>());

        Assert.Equal(8, drafts.Count);
        Assert.Equal("Feat 1", drafts[0].Title);
        Assert.Equal("Chore 1 Var", drafts[7].Title);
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

        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", CreateTestContext(), new List<GrillMeAnswer>()));
        Assert.Contains("Spike", ex.Message);
    }

    [Fact]
    public async Task IaService_GenerateTicketDraftsAsync_ShouldThrowIaException_WhenLlmThrows()
    {
        var fakeLlm = new FakeLlmClient { ExceptionToThrow = new InvalidOperationException("API error") };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateTicketDraftsAsync("Demanda", CreateTestContext(), new List<GrillMeAnswer>()));
        Assert.Contains("API error", ex.Message);
    }

    [Fact]
    public async Task IaService_GenerateOnboardingQuestionsAsync_ShouldComposePromptAndParseQuestions()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = """
            {
              "questions": [
                {
                  "questionText": "Qual a linguagem e versão do backend?",
                  "projectPart": "Backend",
                  "order": 1
                },
                {
                  "questionText": "Qual o provedor de infraestrutura?",
                  "projectPart": "Infra",
                  "order": 2
                }
              ]
            }
            """
        };

        var promptProvider = new EmbeddedPromptProvider();
        var service = new IaService(promptProvider, fakeLlm);

        var result = await service.GenerateOnboardingQuestionsAsync("Meu App", ProjectScope.Backend, "App de gestão financeira");

        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("Qual a linguagem e versão do backend?", result[0].QuestionText);
        Assert.Equal(ProjectPart.Backend, result[0].ProjectPart);
        Assert.Equal(1, result[0].Order);

        Assert.Equal("Qual o provedor de infraestrutura?", result[1].QuestionText);
        Assert.Equal(ProjectPart.Infra, result[1].ProjectPart);
        Assert.Equal(2, result[1].Order);

        // Verify prompt composition
        Assert.Contains(promptProvider.GetOnboardingInstruction(), fakeLlm.LastSystemPrompt);
        Assert.Contains("DADOS DO PROJETO PARA ONBOARDING", fakeLlm.LastUserPrompt);
        Assert.Contains("NOME DO PROJETO: Meu App", fakeLlm.LastUserPrompt);
        Assert.Contains("ESCOPO DO PROJETO: Backend", fakeLlm.LastUserPrompt);
        Assert.Contains("DESCRIÇÃO DO PROJETO: App de gestão financeira", fakeLlm.LastUserPrompt);
    }

    [Fact]
    public async Task IaService_GenerateOnboardingQuestionsAsync_ShouldStripMarkdownCodeFences()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "```json\n{\n  \"questions\": [\n    {\n      \"questionText\": \"Qual framework?\",\n      \"projectPart\": \"Frontend\",\n      \"order\": 1\n    }\n  ]\n}\n```"
        };

        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var result = await service.GenerateOnboardingQuestionsAsync("Portal Web", ProjectScope.Frontend);

        Assert.Single(result);
        Assert.Equal("Qual framework?", result[0].QuestionText);
        Assert.Equal(ProjectPart.Frontend, result[0].ProjectPart);
    }

    [Fact]
    public async Task IaService_GenerateOnboardingQuestionsAsync_ShouldThrowIaException_WhenProjectPartIsInvalid()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = """
            {
              "questions": [
                {
                  "questionText": "Como será a estrutura geral?",
                  "projectPart": "UnknownPart",
                  "order": 1
                }
              ]
            }
            """
        };

        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateOnboardingQuestionsAsync("Core", ProjectScope.Backend));
        Assert.Contains("não é suportada", ex.Message);
    }

    [Fact]
    public async Task IaService_GenerateOnboardingQuestionsAsync_ShouldThrowIaException_WhenProjectPartIsMissing()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = """
            {
              "questions": [
                {
                  "questionText": "Quais as regras de negócio?",
                  "projectPart": "   ",
                  "order": 1
                }
              ]
            }
            """
        };

        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateOnboardingQuestionsAsync("Core", ProjectScope.Backend));
        Assert.Contains("área arquitetural não informada", ex.Message);
    }

    [Fact]
    public async Task IaService_GenerateOnboardingQuestionsAsync_ShouldThrowIaException_WhenOrderIsInvalid()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = """
            {
              "questions": [
                {
                  "questionText": "Pergunta",
                  "projectPart": "Backend",
                  "order": 0
                }
              ]
            }
            """
        };

        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateOnboardingQuestionsAsync("Core", ProjectScope.Backend));
        Assert.Contains("ordenação inválida", ex.Message);
    }

    [Fact]
    public async Task IaService_GenerateOnboardingQuestionsAsync_ShouldThrowIaException_WhenResponseIsEmpty()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "   " };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateOnboardingQuestionsAsync("Projeto", ProjectScope.Backend));
    }

    [Fact]
    public async Task IaService_GenerateOnboardingQuestionsAsync_ShouldThrowIaException_WhenJsonIsInvalid()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "not valid json" };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        await Assert.ThrowsAsync<IaException>(() => service.GenerateOnboardingQuestionsAsync("Projeto", ProjectScope.Backend));
    }

    [Fact]
    public async Task IaService_GenerateOnboardingQuestionsAsync_ShouldThrowIaException_WhenQuestionsEmptyOrMissing()
    {
        var fakeLlm = new FakeLlmClient { ResponseToReturn = "{\"questions\": []}" };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateOnboardingQuestionsAsync("Projeto", ProjectScope.Backend));
        Assert.Contains("não contém perguntas de onboarding", ex.Message);
    }

    [Fact]
    public async Task IaService_GenerateOnboardingQuestionsAsync_ShouldThrowIaException_WhenQuestionTextIsEmpty()
    {
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "{\"questions\": [{\"questionText\": \" \", \"projectPart\": \"Backend\", \"order\": 1}]}"
        };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateOnboardingQuestionsAsync("Projeto", ProjectScope.Backend));
        Assert.Contains("texto vazio", ex.Message);
    }

    [Fact]
    public async Task IaService_GenerateOnboardingQuestionsAsync_ShouldThrowIaException_WhenLlmThrows()
    {
        var fakeLlm = new FakeLlmClient { ExceptionToThrow = new HttpRequestException("Falha na API DeepSeek") };
        var service = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var ex = await Assert.ThrowsAsync<IaException>(() => service.GenerateOnboardingQuestionsAsync("Projeto", ProjectScope.Backend));
        Assert.Contains("Falha na API DeepSeek", ex.Message);
    }
}
