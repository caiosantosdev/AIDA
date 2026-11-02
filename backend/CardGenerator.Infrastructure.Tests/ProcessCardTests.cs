using CardGenerator.Application.Commands.ProcessCard;
using CardGenerator.Application.Handlers.ProcessCard;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Llm;
using CardGenerator.Infrastructure.Prompts;
using CardGenerator.Infrastructure.Services;
using Xunit;

namespace CardGenerator.Infrastructure.Tests;

public class ProcessCardTests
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

            return Task.FromResult(ResponseToReturn ?? "{\"questions\": []}");
        }
    }

    private sealed class FakeChatRepository : IChatRepository
    {
        public List<Chat> Chats { get; } = new();
        public bool SaveChangesCalled { get; private set; }

        public Task<Chat?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Chats.FirstOrDefault(c => c.Id == id));
        }

        public Task<Chat?> GetByIdForOwnerAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Chats.FirstOrDefault(c => c.Id == id));
        }

        public Task AddAsync(Chat chat, CancellationToken cancellationToken = default)
        {
            Chats.Add(chat);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesCalled = true;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeProjectRepository : IProjectRepository
    {
        private readonly List<Project> _projects = new();

        public FakeProjectRepository(IEnumerable<Project>? projects = null)
        {
            if (projects != null) _projects.AddRange(projects);
        }

        public Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_projects.FirstOrDefault(p => p.Id == id));

        public Task<Project?> GetByIdForOwnerAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default) =>

            GetByIdAsync(id, cancellationToken).ContinueWith(t => t.Result is { } p && p.OwnerId == ownerId ? p : null);


        public Task<IReadOnlyList<Project>> GetAllWithChatsByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Project>>(_projects);

        public Task AddAsync(Project project, CancellationToken cancellationToken = default)
        {
            _projects.Add(project);
            return Task.CompletedTask;
        }

        public void Update(Project project) { }
        public void Delete(Project project) { _projects.Remove(project); }
        public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private static Project CreateProjectWithCompletedOnboarding(string projectName = "Projeto Alpha")
    {
        var project = new Project(projectName, ProjectScope.Backend, FakeCurrentUser.DefaultId);
        var session = project.CreateOnboardingSession();
        var q1 = session.AddQuestion("Qual a tecnologia backend?", ProjectPart.Backend, 1);
        q1.Answer("C# com .NET 10");
        var q2 = session.AddQuestion("Qual a biblioteca de UI?", ProjectPart.Frontend, 2);
        q2.Answer("MUI v5");
        session.Complete();
        return project;
    }

    [Fact]
    public async Task ProcessCard_ShouldPersistChatAndQuestions_OnSuccess()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository();

        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = """
            {
              "questions": [
                {
                  "text": "Qual o fluxo alternativo em caso de falha?",
                  "reason": "Mapear tratamento de erro.",
                  "suggestedAnswer": "Exibir modal com mensagem amigável."
                },
                {
                  "text": "Quem pode aprovar esta solicitação?",
                  "reason": "Definir permissões.",
                  "suggestedAnswer": null
                }
              ]
            }
            """
        };

        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var handler = new ProcessCardCommandHandler(fakeProjRepo, fakeChatRepo, iaService, new FakeCurrentUser());

        var command = new ProcessCardCommand(project.Id, "Implementar fluxo de aprovação de despesas");
        var result = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.ChatId);
        Assert.Equal(2, result.Questions.Count);

        Assert.Equal("Qual o fluxo alternativo em caso de falha?", result.Questions[0].Text);
        Assert.Equal("Mapear tratamento de erro.", result.Questions[0].Reason);
        Assert.Equal("Exibir modal com mensagem amigável.", result.Questions[0].SuggestedAnswer);
        Assert.Equal(1, result.Questions[0].Order);

        Assert.Equal("Quem pode aprovar esta solicitação?", result.Questions[1].Text);
        Assert.Null(result.Questions[1].SuggestedAnswer);
        Assert.Equal(2, result.Questions[1].Order);

        // Verify persistence
        Assert.True(fakeChatRepo.SaveChangesCalled);
        var persistedChat = Assert.Single(fakeChatRepo.Chats);
        Assert.Equal(result.ChatId, persistedChat.Id);
        Assert.Equal(project.Id, persistedChat.ProjectId);
        Assert.Equal("Implementar fluxo de aprovação de despesas", persistedChat.UserInput);
        Assert.Equal(2, persistedChat.GrillMeQuestions.Count);
        Assert.All(persistedChat.GrillMeQuestions, q => Assert.False(q.IsAnswered));
    }

    [Fact]
    public async Task ProcessCard_ShouldHandleZeroQuestions()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository();

        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "{\"questions\": []}"
        };

        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var handler = new ProcessCardCommandHandler(fakeProjRepo, fakeChatRepo, iaService, new FakeCurrentUser());

        var command = new ProcessCardCommand(project.Id, "Demanda super clara e completa");
        var result = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Empty(result.Questions);
        Assert.True(fakeChatRepo.SaveChangesCalled);
        var persistedChat = Assert.Single(fakeChatRepo.Chats);
        Assert.Empty(persistedChat.GrillMeQuestions);
    }

    [Fact]
    public async Task ProcessCard_ShouldRejectBlankUserInput()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository();
        var fakeLlm = new FakeLlmClient();
        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var handler = new ProcessCardCommandHandler(fakeProjRepo, fakeChatRepo, iaService, new FakeCurrentUser());

        var command = new ProcessCardCommand(project.Id, "   ");
        var ex = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(command, CancellationToken.None));
        Assert.Equal("O conteúdo da demanda não pode ser vazio.", ex.Message);
        Assert.False(fakeChatRepo.SaveChangesCalled);
        Assert.Empty(fakeChatRepo.Chats);
    }

    [Fact]
    public async Task ProcessCard_ShouldRejectUnknownProject()
    {
        var fakeProjRepo = new FakeProjectRepository();
        var fakeChatRepo = new FakeChatRepository();
        var fakeLlm = new FakeLlmClient();
        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var handler = new ProcessCardCommandHandler(fakeProjRepo, fakeChatRepo, iaService, new FakeCurrentUser());

        var unknownId = Guid.NewGuid();
        var command = new ProcessCardCommand(unknownId, "Demanda");
        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(command, CancellationToken.None));
        Assert.Contains(unknownId.ToString(), ex.Message);
        Assert.False(fakeChatRepo.SaveChangesCalled);
        Assert.Empty(fakeChatRepo.Chats);
    }

    [Fact]
    public async Task ProcessCard_ShouldRejectProjectWithNoCompletedOnboarding()
    {
        // Project with only incomplete onboarding session
        var project = new Project("Projeto Sem Onboarding", ProjectScope.Backend, FakeCurrentUser.DefaultId);
        project.CreateOnboardingSession(); // not completed

        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository();
        var fakeLlm = new FakeLlmClient();
        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var handler = new ProcessCardCommandHandler(fakeProjRepo, fakeChatRepo, iaService, new FakeCurrentUser());

        var command = new ProcessCardCommand(project.Id, "Demanda");
        var ex = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(command, CancellationToken.None));
        Assert.Equal("Conclua o onboarding do projeto antes de criar um ticket.", ex.Message);
        Assert.False(fakeChatRepo.SaveChangesCalled);
        Assert.Empty(fakeChatRepo.Chats);
    }

    [Fact]
    public async Task ProcessCard_ShouldPersistNothing_WhenAiFails()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository();

        var fakeLlm = new FakeLlmClient
        {
            ExceptionToThrow = new HttpRequestException("LLM service offline")
        };

        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var handler = new ProcessCardCommandHandler(fakeProjRepo, fakeChatRepo, iaService, new FakeCurrentUser());

        var command = new ProcessCardCommand(project.Id, "Demanda");
        await Assert.ThrowsAsync<IaException>(() => handler.Handle(command, CancellationToken.None));

        // Invariant: nothing persisted on AI failure
        Assert.False(fakeChatRepo.SaveChangesCalled);
        Assert.Empty(fakeChatRepo.Chats);
    }

    [Fact]
    public async Task ProcessCard_PromptInputsShouldContainOnboardingQaAndDemanda()
    {
        var project = CreateProjectWithCompletedOnboarding("AIDA Card Generator");
        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository();

        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "{\"questions\": []}"
        };

        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var handler = new ProcessCardCommandHandler(fakeProjRepo, fakeChatRepo, iaService, new FakeCurrentUser());

        var demanda = "Adicionar exportação para formato PDF";
        var command = new ProcessCardCommand(project.Id, demanda);
        await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(fakeLlm.LastUserPrompt);
        Assert.Contains(demanda, fakeLlm.LastUserPrompt);
        Assert.Contains("Qual a tecnologia backend?", fakeLlm.LastUserPrompt);
        Assert.Contains("C# com .NET 10", fakeLlm.LastUserPrompt);
        Assert.Contains("Qual a biblioteca de UI?", fakeLlm.LastUserPrompt);
        Assert.Contains("MUI v5", fakeLlm.LastUserPrompt);
    }

    [Fact]
    public async Task ProcessCard_WithPartialOnboarding_PromptInputsShouldExcludeUnansweredQuestions()
    {
        var project = new Project("Projeto Parcial", ProjectScope.Backend, FakeCurrentUser.DefaultId);
        var session = project.CreateOnboardingSession();
        var q1 = session.AddQuestion("Qual a tecnologia backend?", ProjectPart.Backend, 1);
        q1.Answer("C# com .NET 10");
        session.AddQuestion("Pergunta em branco", ProjectPart.Frontend, 2);
        session.Complete();

        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository();

        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = "{\"questions\": []}"
        };

        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var handler = new ProcessCardCommandHandler(fakeProjRepo, fakeChatRepo, iaService, new FakeCurrentUser());

        var demanda = "Adicionar exportação para formato PDF";
        var command = new ProcessCardCommand(project.Id, demanda);
        await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(fakeLlm.LastUserPrompt);
        Assert.Contains("Qual a tecnologia backend?", fakeLlm.LastUserPrompt);
        Assert.Contains("C# com .NET 10", fakeLlm.LastUserPrompt);
        Assert.DoesNotContain("Pergunta em branco", fakeLlm.LastUserPrompt);
    }
}
