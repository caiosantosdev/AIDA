using CardGenerator.Application.Commands.CompleteOnboardingSession;
using CardGenerator.Application.Commands.ConcludeGrillMe;
using CardGenerator.Application.Commands.CreateProject;
using CardGenerator.Application.Commands.ProcessCard;
using CardGenerator.Application.Commands.SelectTicketDrafts;
using CardGenerator.Application.Handlers.CompleteOnboardingSession;
using CardGenerator.Application.Handlers.ConcludeGrillMe;
using CardGenerator.Application.Handlers.CreateProject;
using CardGenerator.Application.Handlers.GetChatTickets;
using CardGenerator.Application.Handlers.GetOnboardingSession;
using CardGenerator.Application.Handlers.ProcessCard;
using CardGenerator.Application.Handlers.SelectTicketDrafts;
using CardGenerator.Application.Queries.GetChatTickets;
using CardGenerator.Application.Queries.GetOnboardingSession;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Llm;
using CardGenerator.Infrastructure.Prompts;
using CardGenerator.Infrastructure.Services;
using Xunit;

namespace CardGenerator.Infrastructure.Tests;

public class EndToEndDeepSeekFlowTests
{
    private sealed class InMemoryProjectRepository : IProjectRepository
    {
        private readonly List<Project> _projects = new();
        public bool SaveChangesCalled { get; private set; }

        public Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_projects.FirstOrDefault(p => p.Id == id));
        }

        public Task<Project?> GetByIdForOwnerAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default) =>

            GetByIdAsync(id, cancellationToken).ContinueWith(t => t.Result is { } p && p.OwnerId == ownerId ? p : null);


        public Task<IReadOnlyList<Project>> GetAllWithChatsByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<Project>>(_projects.AsReadOnly());
        }

        public Task AddAsync(Project project, CancellationToken cancellationToken = default)
        {
            _projects.Add(project);
            return Task.CompletedTask;
        }

        public void Update(Project project) { }
        public void Delete(Project project) { _projects.Remove(project); }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesCalled = true;
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryOnboardingSessionRepository : IOnboardingSessionRepository
    {
        private readonly List<OnboardingSession> _sessions = new();
        public bool SaveChangesCalled { get; private set; }

        public Task<OnboardingSession?> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_sessions.FirstOrDefault(s => s.ProjectId == projectId));
        }

        public Task<OnboardingSession?> GetByProjectIdForOwnerAsync(Guid projectId, Guid ownerId, CancellationToken cancellationToken = default) =>
            GetByProjectIdAsync(projectId, cancellationToken);

        public Task<OnboardingSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_sessions.FirstOrDefault(s => s.Id == id));
        }

        public Task<OnboardingQuestion?> GetQuestionByIdAsync(Guid questionId, CancellationToken cancellationToken = default)
        {
            var q = _sessions.SelectMany(s => s.Questions).FirstOrDefault(x => x.Id == questionId);
            return Task.FromResult(q);
        }

        public Task<OnboardingQuestion?> GetQuestionByIdForOwnerAsync(Guid questionId, Guid ownerId, CancellationToken cancellationToken = default) =>
            GetQuestionByIdAsync(questionId, cancellationToken);

        public Task AddAsync(OnboardingSession session, CancellationToken cancellationToken = default)
        {
            _sessions.Add(session);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesCalled = true;
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryChatRepository : IChatRepository
    {
        private readonly List<Chat> _chats = new();
        public bool SaveChangesCalled { get; private set; }

        public Task<Chat?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_chats.FirstOrDefault(c => c.Id == id));
        }

        public Task<Chat?> GetByIdForOwnerAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default) =>
            GetByIdAsync(id, cancellationToken);

        public Task AddAsync(Chat chat, CancellationToken cancellationToken = default)
        {
            _chats.Add(chat);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesCalled = true;
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task FullFlow_ProjectCreation_To_Onboarding_To_GrillMe_To_TicketSelection_ShouldSucceed()
    {
        // Setup infrastructure
        var promptProvider = new EmbeddedPromptProvider();
        var mockLlm = new MockLlmClient();
        var iaService = new IaService(promptProvider, mockLlm);

        var projectRepo = new InMemoryProjectRepository();
        var onboardingRepo = new InMemoryOnboardingSessionRepository();
        var chatRepo = new InMemoryChatRepository();

        // 1. Criar Projeto com Escopo Infra
        var createProjectHandler = new CreateProjectCommandHandler(projectRepo, iaService, new FakeCurrentUser());
        var projectResult = await createProjectHandler.Handle(
            new CreateProjectCommand("Infraestrutura de Nuvem", ProjectScope.Infra),
            CancellationToken.None);

        Assert.NotNull(projectResult);
        Assert.NotEqual(Guid.Empty, projectResult.Id);
        Assert.NotEqual(Guid.Empty, projectResult.OnboardingSessionId);
        Assert.Equal(ProjectScope.Infra, projectResult.Scope);

        // O aggregate Project contém a sessão e perguntas
        var project = await projectRepo.GetByIdAsync(projectResult.Id);
        Assert.NotNull(project);
        var session = Assert.Single(project.OnboardingSessions);
        Assert.Equal(5, session.Questions.Count);
        Assert.Contains(session.Questions, q => q.ProjectPart == ProjectPart.Infra);

        // Add to onboarding repo to simulate persistence
        await onboardingRepo.AddAsync(session);

        // 2. Consultar Onboarding Session
        var getOnboardingHandler = new GetOnboardingSessionByProjectQueryHandler(onboardingRepo, new FakeCurrentUser());
        var onboardingDto = await getOnboardingHandler.Handle(
            new GetOnboardingSessionByProjectQuery(project.Id),
            CancellationToken.None);

        Assert.NotNull(onboardingDto);
        Assert.False(onboardingDto.IsCompleted);
        Assert.Equal(5, onboardingDto.Questions.Count);

        // 3. Responder perguntas do Onboarding e Concluir
        var completeOnboardingHandler = new CompleteOnboardingSessionCommandHandler(onboardingRepo, new FakeCurrentUser());
        var answersInput = onboardingDto.Questions.Select(q =>
            new QuestionAnswerInput(q.Id, $"Definição técnica para {q.ProjectPart}: padrão corporativo")
        ).ToList();

        var completedDto = await completeOnboardingHandler.Handle(
            new CompleteOnboardingSessionCommand(project.Id, answersInput),
            CancellationToken.None);

        Assert.True(completedDto.IsCompleted);
        Assert.NotNull(completedDto.CompletedAt);

        // 4. Processar demanda do usuário (POST /api/cards/process)
        var processCardHandler = new ProcessCardCommandHandler(projectRepo, chatRepo, iaService, new FakeCurrentUser());
        var processResult = await processCardHandler.Handle(
            new ProcessCardCommand(project.Id, "Configurar cluster Kubernetes gerenciado na AWS com Terraform"),
            CancellationToken.None);

        Assert.NotNull(processResult);
        Assert.NotEqual(Guid.Empty, processResult.ChatId);
        Assert.NotEmpty(processResult.Questions);

        var chat = await chatRepo.GetByIdAsync(processResult.ChatId);
        Assert.NotNull(chat);
        Assert.True(chat.IsPending);
        Assert.Equal(processResult.Questions.Count, chat.GrillMeQuestions.Count);

        // 5. Responder perguntas do Grill Me e Concluir gerando Tickets (POST /api/chats/{id}/grill-me-concluded)
        var concludeGrillMeHandler = new ConcludeGrillMeCommandHandler(chatRepo, projectRepo, iaService, new FakeCurrentUser());
        var grillMeAnswers = processResult.Questions.Take(1).Select(q =>
            new ConcludeGrillMeAnswerInput(q.Id, "Utilizar EKS com node groups gerenciados e terraform-aws-modules")
        ).ToList();

        var concludeResult = await concludeGrillMeHandler.Handle(
            new ConcludeGrillMeCommand(chat.Id, grillMeAnswers),
            CancellationToken.None);

        Assert.NotNull(concludeResult);
        Assert.Equal("Completed", concludeResult.Status);
        var ticketsDto = concludeResult.Tickets!;
        Assert.False(ticketsDto.IsAllChosen);
        Assert.NotEmpty(ticketsDto.Drafts);
        // Verifica se os tickets gerados possuem critérios de aceite BDD
        Assert.All(ticketsDto.Drafts, draft =>
        {
            Assert.Contains("História do Usuário", draft.Content);
            Assert.Contains("Critérios de Aceite (BDD - Gherkin)", draft.Content);
        });

        // 6. Escolher variações de tickets (PUT /api/chats/{id}/ticket-drafts/choose)
        var selectTicketsHandler = new SelectTicketDraftsCommandHandler(chatRepo, new FakeCurrentUser());
        var ticket1 = ticketsDto.Drafts.First(d => d.TicketNumber == 1);
        var ticket2 = ticketsDto.Drafts.First(d => d.TicketNumber == 2);

        var chooseResult = await selectTicketsHandler.Handle(
            new SelectTicketDraftsCommand(chat.Id, new List<Guid> { ticket1.Id, ticket2.Id }),
            CancellationToken.None);

        Assert.True(chooseResult.IsAllChosen);
        Assert.Equal(2, chooseResult.ChosenTickets.Count);

        // 7. Consultar tickets finais (GET /api/chats/{id}/tickets)
        var getTicketsHandler = new GetChatTicketsQueryHandler(chatRepo, new FakeCurrentUser());
        var finalTickets = await getTicketsHandler.Handle(
            new GetChatTicketsQuery(chat.Id),
            CancellationToken.None);

        Assert.True(finalTickets.IsAllChosen);
        Assert.Equal(2, finalTickets.ChosenTickets.Count);
        Assert.Contains("História do Usuário", finalTickets.ChosenTickets[0].Content);
    }

    [Fact]
    public async Task ClearDemand_ShouldReturnZeroQuestions_AndAllowDirectConclusion()
    {
        var promptProvider = new EmbeddedPromptProvider();
        var mockLlm = new MockLlmClient();
        var iaService = new IaService(promptProvider, mockLlm);

        var projectRepo = new InMemoryProjectRepository();
        var chatRepo = new InMemoryChatRepository();

        // Projeto com onboarding concluído
        var project = new Project("Sistema Alpha", ProjectScope.Backend, FakeCurrentUser.DefaultId);
        var session = project.CreateOnboardingSession();
        var q = session.AddQuestion("Stack?", ProjectPart.Backend, 1);
        q.Answer(".NET 10");
        session.Complete();
        await projectRepo.AddAsync(project);

        // Envio com demanda que dispara zero questions no mock
        var processHandler = new ProcessCardCommandHandler(projectRepo, chatRepo, iaService, new FakeCurrentUser());
        var processResult = await processHandler.Handle(
            new ProcessCardCommand(project.Id, "[demanda clara] implementar CRUD de usuários"),
            CancellationToken.None);

        Assert.NotNull(processResult);
        Assert.Empty(processResult.Questions);

        // Auto-conclusão imediata passando lista vazia de respostas
        var concludeHandler = new ConcludeGrillMeCommandHandler(chatRepo, projectRepo, iaService, new FakeCurrentUser());
        var concludeResult = await concludeHandler.Handle(
            new ConcludeGrillMeCommand(processResult.ChatId, new List<ConcludeGrillMeAnswerInput>()),
            CancellationToken.None);

        Assert.NotNull(concludeResult);
        Assert.Equal("Completed", concludeResult.Status);
        var ticketsDto = concludeResult.Tickets!;
        Assert.NotEmpty(ticketsDto.Drafts);
    }

    [Fact]
    public async Task ProcessCard_WhenOnboardingNotCompleted_ShouldThrowDomainException()
    {
        var promptProvider = new EmbeddedPromptProvider();
        var mockLlm = new MockLlmClient();
        var iaService = new IaService(promptProvider, mockLlm);

        var projectRepo = new InMemoryProjectRepository();
        var chatRepo = new InMemoryChatRepository();

        var project = new Project("Sistema Beta", ProjectScope.Frontend, FakeCurrentUser.DefaultId);
        project.CreateOnboardingSession(); // Sessão aberta, não concluída
        await projectRepo.AddAsync(project);

        var processHandler = new ProcessCardCommandHandler(projectRepo, chatRepo, iaService, new FakeCurrentUser());

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            processHandler.Handle(new ProcessCardCommand(project.Id, "Criar tela de login"), CancellationToken.None));

        Assert.Contains("Conclua o onboarding do projeto antes de criar um ticket", ex.Message);
    }

    [Fact]
    public async Task FullFlow_UsingDeepSeekLlmClient_WithMockHttpWire_ShouldSendCorrectHttpPayloadsAndProcessTickets()
    {
        var httpHandler = new DeepSeekLlmClientTests.MockHttpMessageHandler();

        // 1. Onboarding response
        var onboardingLlmJson = """
        {
          "id": "chatcmpl-onboarding",
          "choices": [
            {
              "message": {
                "role": "assistant",
                "content": "{\"questions\": [{\"questionText\": \"Qual cloud provider?\", \"projectPart\": \"Infra\", \"order\": 1}]}"
              }
            }
          ]
        }
        """;
        httpHandler.Enqueue(System.Net.HttpStatusCode.OK, onboardingLlmJson);

        // 2. Grill Me response
        var grillMeLlmJson = """
        {
          "id": "chatcmpl-grillme",
          "choices": [
            {
              "message": {
                "role": "assistant",
                "content": "{\"questions\": [{\"text\": \"Qual a região da AWS?\", \"reason\": \"Definir região\", \"suggestedAnswer\": \"us-east-1\"}]}"
              }
            }
          ]
        }
        """;
        httpHandler.Enqueue(System.Net.HttpStatusCode.OK, grillMeLlmJson);

        // 3. Ticket generation response
        var ticketsLlmJson = """
        {
          "id": "chatcmpl-tickets",
          "choices": [
            {
              "message": {
                "role": "assistant",
                "content": "{\"tickets\": [{\"ticketNumber\": 1, \"title\": \"Infra EKS\", \"type\": \"Feature\", \"content\": \"# [Feature] Infra EKS\\n\\n## 📖 História do Usuário\\nComo dev...\\n\\n## ✅ Critérios de Aceite (BDD - Gherkin)\\nCenário 1...\"}]}"
              }
            }
          ]
        }
        """;
        var round2LlmJson = """
        {
          "choices": [
            {
              "message": {
                "role": "assistant",
                "content": "{\"questions\": []}"
              }
            }
          ]
        }
        """;
        httpHandler.Enqueue(System.Net.HttpStatusCode.OK, round2LlmJson);
        httpHandler.Enqueue(System.Net.HttpStatusCode.OK, ticketsLlmJson);

        var httpClient = new HttpClient(httpHandler);
        var llmOptions = new CardGenerator.Infrastructure.Configuration.LlmOptions
        {
            ApiKey = "sk-test-deepseek-wire",
            BaseUrl = "https://api.deepseek.com",
            Model = "deepseek-chat"
        };
        var deepSeekClient = new DeepSeekLlmClient(httpClient, llmOptions);
        var promptProvider = new EmbeddedPromptProvider();
        var iaService = new IaService(promptProvider, deepSeekClient);

        var projectRepo = new InMemoryProjectRepository();
        var onboardingRepo = new InMemoryOnboardingSessionRepository();
        var chatRepo = new InMemoryChatRepository();

        // 1. Create project (calls DeepSeek for onboarding)
        var createProjectHandler = new CreateProjectCommandHandler(projectRepo, iaService, new FakeCurrentUser());
        var projectResult = await createProjectHandler.Handle(
            new CreateProjectCommand("Projeto Wire", ProjectScope.Infra),
            CancellationToken.None);

        Assert.NotNull(projectResult);
        var project = await projectRepo.GetByIdAsync(projectResult.Id);
        var session = Assert.Single(project!.OnboardingSessions);
        Assert.Single(session.Questions);
        var firstQuestion = session.Questions.First();
        Assert.Equal("Qual cloud provider?", firstQuestion.QuestionText);

        // 2. Complete onboarding
        await onboardingRepo.AddAsync(session);
        var completeOnboardingHandler = new CompleteOnboardingSessionCommandHandler(onboardingRepo, new FakeCurrentUser());
        await completeOnboardingHandler.Handle(
            new CompleteOnboardingSessionCommand(project.Id, new List<QuestionAnswerInput>
            {
                new(firstQuestion.Id, "AWS")
            }),
            CancellationToken.None);

        // 3. Process Card (calls DeepSeek for Grill Me)
        var processCardHandler = new ProcessCardCommandHandler(projectRepo, chatRepo, iaService, new FakeCurrentUser());
        var processResult = await processCardHandler.Handle(
            new ProcessCardCommand(project.Id, "Provisionar infraestrutura"),
            CancellationToken.None);

        Assert.Single(processResult.Questions);
        Assert.Equal("Qual a região da AWS?", processResult.Questions[0].Text);

        // 4. Conclude Grill Me (calls DeepSeek for Round 2 check, then DeepSeek for Tickets)
        var concludeHandler = new ConcludeGrillMeCommandHandler(chatRepo, projectRepo, iaService, new FakeCurrentUser());
        var concludeResult = await concludeHandler.Handle(
            new ConcludeGrillMeCommand(processResult.ChatId, new List<ConcludeGrillMeAnswerInput>
            {
                new(processResult.Questions[0].Id, "us-east-1")
            }),
            CancellationToken.None);

        Assert.NotNull(concludeResult);
        Assert.Equal("Completed", concludeResult.Status);
        var ticketsResult = concludeResult.Tickets!;
        Assert.Single(ticketsResult.Drafts);
        Assert.Equal("Infra EKS", ticketsResult.Drafts[0].Title);

        // Verify HTTP Wire assertions (onboarding, grill me round 1, grill me round 2, tickets)
        Assert.Equal(4, httpHandler.ReceivedRequests.Count);
        Assert.All(httpHandler.ReceivedRequests, req =>
        {
            Assert.Equal("https://api.deepseek.com/chat/completions", req.RequestUri!.ToString());
            Assert.Equal("Bearer", req.Headers.Authorization!.Scheme);
            Assert.Equal("sk-test-deepseek-wire", req.Headers.Authorization!.Parameter);
        });

        // Verify request bodies had deepseek-chat model and json_object response format
        Assert.All(httpHandler.ReceivedBodies, body =>
        {
            Assert.Contains("\"model\":\"deepseek-chat\"", body);
            Assert.Contains("\"response_format\":{\"type\":\"json_object\"}", body);
        });
    }
}
