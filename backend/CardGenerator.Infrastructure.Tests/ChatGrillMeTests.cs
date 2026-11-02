using CardGenerator.API.Controllers;
using CardGenerator.Application.Commands.ConcludeGrillMe;
using CardGenerator.Application.Handlers.ConcludeGrillMe;
using CardGenerator.Application.Handlers.GetChatGrillMe;
using CardGenerator.Application.Queries.GetChatGrillMe;
using CardGenerator.Application.Queries.GetChatTickets;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Llm;
using CardGenerator.Infrastructure.Prompts;
using CardGenerator.Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace CardGenerator.Infrastructure.Tests;

public class ChatGrillMeTests
{
    private class FakeLlmClient : ILlmClient
    {
        public string? ResponseToReturn { get; set; }
        public Queue<string> Responses { get; } = new();
        public Exception? ExceptionToThrow { get; set; }
        public string? LastSystemPrompt { get; private set; }
        public string? LastUserPrompt { get; private set; }

        public Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
        {
            LastSystemPrompt = systemPrompt;
            LastUserPrompt = userPrompt;

            if (ExceptionToThrow != null)
                throw ExceptionToThrow;

            if (Responses.Count > 0)
                return Task.FromResult(Responses.Dequeue());

            if (systemPrompt.Contains("analista de requisitos", StringComparison.OrdinalIgnoreCase))
            {
                if (ResponseToReturn != null && ResponseToReturn.Contains("questions", StringComparison.OrdinalIgnoreCase))
                {
                    return Task.FromResult(ResponseToReturn);
                }
                return Task.FromResult("{\"questions\": []}");
            }

            if (ResponseToReturn != null)
                return Task.FromResult(ResponseToReturn);

            return Task.FromResult("""
            {
              "tickets": [
                {
                  "ticketNumber": 1,
                  "title": "T1",
                  "type": "Feature",
                  "content": "# [Feature] T1"
                },
                {
                  "ticketNumber": 1,
                  "title": "T1 Alt",
                  "type": "Feature",
                  "content": "# [Feature] T1 Alt"
                }
              ]
            }
            """);
        }
    }

    private sealed class FakeChatRepository : IChatRepository
    {
        public List<Chat> Chats { get; } = new();
        public int SaveChangesCallCount { get; private set; }

        public FakeChatRepository(IEnumerable<Chat>? chats = null)
        {
            if (chats != null) Chats.AddRange(chats);
        }

        public Task<Chat?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Chats.FirstOrDefault(c => c.Id == id));

        public Task<Chat?> GetByIdForOwnerAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default) =>
            Task.FromResult(Chats.FirstOrDefault(c => c.Id == id));

        public Task AddAsync(Chat chat, CancellationToken cancellationToken = default)
        {
            Chats.Add(chat);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesCallCount++;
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
        var project = new Project(projectName, ProjectScope.Backend, Guid.NewGuid());
        var session = project.CreateOnboardingSession();
        var q1 = session.AddQuestion("Qual o backend?", ProjectPart.Backend, 1);
        q1.Answer(".NET 10");
        session.Complete();
        return project;
    }

    // ==========================================
    // GET /api/chats/{id}/grill-me tests
    // ==========================================

    [Fact]
    public async Task GetChatGrillMe_PendingChat_ShouldReturnAllUnansweredQuestions()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Minha demanda");
        var q1 = chat.AddGrillMeQuestion("Pergunta 1?", "Motivo 1", "Sugestão 1");
        var q2 = chat.AddGrillMeQuestion("Pergunta 2?", "Motivo 2", null);

        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var handler = new GetChatGrillMeQueryHandler(fakeChatRepo, new FakeCurrentUser());

        var result = await handler.Handle(new GetChatGrillMeQuery(chat.Id), CancellationToken.None);

        Assert.Equal(chat.Id, result.ChatId);
        Assert.Equal("Minha demanda", result.Demanda);
        Assert.True(result.IsPending);
        Assert.Equal(2, result.Questions.Count);
        Assert.Equal(q1.Id, result.Questions[0].Id);
        Assert.Null(result.Questions[0].Answer);
        Assert.Equal(q2.Id, result.Questions[1].Id);
    }

    [Fact]
    public async Task GetChatGrillMe_ConcludedChat_ShouldReturnOnlyAnsweredQuestions()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda concluída");
        var q1 = chat.AddGrillMeQuestion("Pergunta 1?");
        chat.AddGrillMeQuestion("Pergunta 2 descartada?");
        chat.AnswerGrillMeQuestion(q1.Id, "Resposta 1");
        chat.DiscardUnansweredGrillMeQuestions();
        chat.AddTicketDraft(1, "Draft 1", "Conteúdo");

        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var handler = new GetChatGrillMeQueryHandler(fakeChatRepo, new FakeCurrentUser());

        var result = await handler.Handle(new GetChatGrillMeQuery(chat.Id), CancellationToken.None);

        Assert.False(result.IsPending);
        Assert.Single(result.Questions);
        Assert.Equal(q1.Id, result.Questions[0].Id);
        Assert.Equal("Resposta 1", result.Questions[0].Answer);
    }

    [Fact]
    public async Task GetChatGrillMe_UnknownChat_ShouldThrowKeyNotFoundException()
    {
        var fakeChatRepo = new FakeChatRepository();
        var handler = new GetChatGrillMeQueryHandler(fakeChatRepo, new FakeCurrentUser());

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            handler.Handle(new GetChatGrillMeQuery(Guid.NewGuid()), CancellationToken.None));
    }

    // ==========================================
    // POST /api/chats/{id}/grill-me-concluded tests
    // ==========================================

    [Fact]
    public async Task ConcludeGrillMe_WithPartialAnswers_ShouldKeepAnsweredAndDiscardUnansweredInOneSave()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda para concluir");
        var q1 = chat.AddGrillMeQuestion("Pergunta 1?");
        var q2 = chat.AddGrillMeQuestion("Pergunta 2?");
        var q3 = chat.AddGrillMeQuestion("Pergunta 3?");

        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var fakeLlm = new FakeLlmClient();
        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var handler = new ConcludeGrillMeCommandHandler(fakeChatRepo, fakeProjRepo, iaService, new FakeCurrentUser());

        var answers = new List<ConcludeGrillMeAnswerInput>
        {
            new(q1.Id, "Resposta para 1"),
            new(q2.Id, "   "), // blank -> count as skipped
            // q3 omitted -> count as skipped
        };

        var command = new ConcludeGrillMeCommand(chat.Id, answers);
        var result = await handler.Handle(command, CancellationToken.None);

        // Result shape is ConcludeGrillMeResult
        Assert.NotNull(result);
        Assert.Equal("Completed", result.Status);
        Assert.NotNull(result.Tickets);
        Assert.Equal(chat.Id, result.Tickets.ChatId);
        Assert.Equal(project.Id, result.Tickets.ProjectId);
        Assert.Equal("Demanda para concluir", result.Tickets.UserInput);
        Assert.NotEmpty(result.Tickets.Drafts);

        // Domain assertions
        Assert.False(chat.IsPending);
        Assert.Single(chat.GrillMeQuestions);
        var remainingQuestion = chat.GrillMeQuestions.Single();
        Assert.Equal(q1.Id, remainingQuestion.Id);
        Assert.Equal("Resposta para 1", remainingQuestion.Answer);
        Assert.True(remainingQuestion.IsAnswered);

        // Exactly one save
        Assert.Equal(1, fakeChatRepo.SaveChangesCallCount);

        // LLM prompt assertions
        Assert.Contains("BLOCO 3: RESPOSTAS DO GRILL ME", fakeLlm.LastUserPrompt);
        Assert.Contains("Resposta para 1", fakeLlm.LastUserPrompt);
        Assert.DoesNotContain("Pergunta 2?", fakeLlm.LastUserPrompt);
    }

    [Fact]
    public async Task ConcludeGrillMe_WhenRound1HasAnswersAndAiRequestsRound2_ShouldAdvanceToRound2AndPersistConsecutiveQuestions()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda que precisa de rodada 2");
        var q1 = chat.AddGrillMeQuestion("Pergunta 1?");
        var q2 = chat.AddGrillMeQuestion("Pergunta 2?");
        var q3 = chat.AddGrillMeQuestion("Pergunta 3?");

        Assert.Equal(1, q1.Order);
        Assert.Equal(2, q2.Order);
        Assert.Equal(3, q3.Order);

        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var fakeLlm = new FakeLlmClient();

        // LLM retorna perguntas na chamada da rodada 2
        fakeLlm.Responses.Enqueue(@"{
            ""questions"": [
                { ""text"": ""Pergunta 4 da rodada 2?"", ""reason"": ""Motivo 4"", ""suggestedAnswer"": ""Sugestão 4"" },
                { ""text"": ""Pergunta 5 da rodada 2?"", ""reason"": ""Motivo 5"", ""suggestedAnswer"": null }
            ]
        }");

        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);
        var handler = new ConcludeGrillMeCommandHandler(fakeChatRepo, fakeProjRepo, iaService, new FakeCurrentUser());

        // Usuário responde apenas q1, deixando q2 e q3 em branco
        var answers = new List<ConcludeGrillMeAnswerInput>
        {
            new(q1.Id, "Resposta para pergunta 1")
        };

        var command = new ConcludeGrillMeCommand(chat.Id, answers);
        var result = await handler.Handle(command, CancellationToken.None);

        // Retorno NextRound
        Assert.NotNull(result);
        Assert.Equal("NextRound", result.Status);
        Assert.Equal(2, result.CurrentRound);
        Assert.Equal(2, result.MaxRounds);
        Assert.Null(result.Tickets);
        Assert.NotNull(result.Questions);
        Assert.Equal(2, result.Questions.Count);

        // A numeração da 2ª rodada DEVE continuar a partir do maior número gerado na 1ª rodada (3 -> 4, 5)
        Assert.Equal(4, result.Questions[0].Order);
        Assert.Equal("Pergunta 4 da rodada 2?", result.Questions[0].Text);
        Assert.Equal(5, result.Questions[1].Order);
        Assert.Equal("Pergunta 5 da rodada 2?", result.Questions[1].Text);

        // O chat ainda é pendente, com q1 respondida e as novas q4 e q5 não respondidas (q2 e q3 descartadas)
        Assert.True(chat.IsPending);
        Assert.Equal(2, chat.CurrentRound);
        Assert.Equal(5, chat.LastAssignedGrillMeOrder);
        Assert.Equal(3, chat.GrillMeQuestions.Count); // q1 (answered), q4 (unanswered), q5 (unanswered)

        // Agora responder rodada 2 e concluir gerando tickets
        var q4 = chat.GrillMeQuestions.First(q => q.Order == 4);
        var round2Answers = new List<ConcludeGrillMeAnswerInput>
        {
            new(q4.Id, "Resposta para pergunta 4")
        };

        var round2Command = new ConcludeGrillMeCommand(chat.Id, round2Answers);
        var round2Result = await handler.Handle(round2Command, CancellationToken.None);

        Assert.NotNull(round2Result);
        Assert.Equal("Completed", round2Result.Status);
        Assert.NotNull(round2Result.Tickets);
        Assert.NotEmpty(round2Result.Tickets.Drafts);
        Assert.False(chat.IsPending);

        // O prompt de tickets deve conter as respostas de ambas as rodadas (q1 e q4)
        Assert.Contains("Resposta para pergunta 1", fakeLlm.LastUserPrompt);
        Assert.Contains("Resposta para pergunta 4", fakeLlm.LastUserPrompt);
    }

    [Fact]
    public async Task ConcludeGrillMe_WithZeroAnswers_ShouldConcludeSuccessfullyWithPromptExplicitlyStatingZero()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda sem respostas");
        chat.AddGrillMeQuestion("Pergunta 1?");
        chat.AddGrillMeQuestion("Pergunta 2?");

        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var fakeLlm = new FakeLlmClient();
        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var handler = new ConcludeGrillMeCommandHandler(fakeChatRepo, fakeProjRepo, iaService, new FakeCurrentUser());

        var command = new ConcludeGrillMeCommand(chat.Id, new List<ConcludeGrillMeAnswerInput>());
        var result = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(result);
        Assert.False(chat.IsPending);
        Assert.Empty(chat.GrillMeQuestions); // all discarded
        Assert.NotEmpty(chat.TicketDrafts);
        Assert.Equal(1, fakeChatRepo.SaveChangesCallCount);

        Assert.Contains("Nenhuma pergunta do Grill Me foi respondida pelo usuário.", fakeLlm.LastUserPrompt);
    }

    [Fact]
    public async Task ConcludeGrillMe_AlreadyConcludedChat_ShouldThrowChatAlreadyConcludedException()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda");
        chat.AddTicketDraft(1, "Já tem draft", "Conteúdo"); // Not pending

        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var fakeLlm = new FakeLlmClient();
        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var handler = new ConcludeGrillMeCommandHandler(fakeChatRepo, fakeProjRepo, iaService, new FakeCurrentUser());

        var ex = await Assert.ThrowsAsync<ChatAlreadyConcludedException>(() =>
            handler.Handle(new ConcludeGrillMeCommand(chat.Id, new()), CancellationToken.None));

        Assert.Equal("Este chat já teve os tickets gerados.", ex.Message);
        Assert.Equal(0, fakeChatRepo.SaveChangesCallCount);
        Assert.Null(fakeLlm.LastUserPrompt); // AI was not called
    }

    [Fact]
    public async Task ConcludeGrillMe_UnknownChat_ShouldThrowKeyNotFoundException()
    {
        var fakeProjRepo = new FakeProjectRepository();
        var fakeChatRepo = new FakeChatRepository();
        var fakeLlm = new FakeLlmClient();
        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var handler = new ConcludeGrillMeCommandHandler(fakeChatRepo, fakeProjRepo, iaService, new FakeCurrentUser());

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            handler.Handle(new ConcludeGrillMeCommand(Guid.NewGuid(), new()), CancellationToken.None));

        Assert.Equal(0, fakeChatRepo.SaveChangesCallCount);
        Assert.Null(fakeLlm.LastUserPrompt);
    }

    [Fact]
    public async Task ConcludeGrillMe_WhenAiFails_ShouldRollbackAndNotPersistAnything()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda com falha IA");
        var q1 = chat.AddGrillMeQuestion("Pergunta 1?");

        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var fakeLlm = new FakeLlmClient
        {
            ExceptionToThrow = new HttpRequestException("OpenAI rate limit")
        };
        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var handler = new ConcludeGrillMeCommandHandler(fakeChatRepo, fakeProjRepo, iaService, new FakeCurrentUser());

        var answers = new List<ConcludeGrillMeAnswerInput> { new(q1.Id, "Minha resposta") };
        var command = new ConcludeGrillMeCommand(chat.Id, answers);

        var ex = await Assert.ThrowsAsync<IaException>(() => handler.Handle(command, CancellationToken.None));
        Assert.Contains("OpenAI rate limit", ex.Message);

        // Verification: SaveChanges was NEVER called
        Assert.Equal(0, fakeChatRepo.SaveChangesCallCount);

        // Chat in memory was NOT mutated: questions are still unanswered and pending
        Assert.True(chat.IsPending);
        Assert.Empty(chat.TicketDrafts);
        Assert.Single(chat.GrillMeQuestions);
        Assert.False(chat.GrillMeQuestions.Single().IsAnswered);
    }

    [Fact]
    public async Task ConcludeGrillMe_WhenAiReturnsDisabledType_ShouldRejectAndNotPersistAnything()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda que IA tenta gerar Bug sem estar habilitado");
        var q1 = chat.AddGrillMeQuestion("Pergunta 1?");

        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = """
            {
              "tickets": [
                {
                  "ticketNumber": 1,
                  "title": "Tipo desabilitado ou invalido",
                  "type": "Epic",
                  "content": "# [Epic] Inesperado\n\n**Tipo:** Epic\n"
                }
              ]
            }
            """
        };
        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var handler = new ConcludeGrillMeCommandHandler(fakeChatRepo, fakeProjRepo, iaService, new FakeCurrentUser());

        var answers = new List<ConcludeGrillMeAnswerInput> { new(q1.Id, "Minha resposta") };
        var command = new ConcludeGrillMeCommand(chat.Id, answers);

        var ex = await Assert.ThrowsAsync<IaException>(() => handler.Handle(command, CancellationToken.None));
        Assert.Contains("Epic", ex.Message);

        // Verification: SaveChanges was NEVER called
        Assert.Equal(0, fakeChatRepo.SaveChangesCallCount);

        // Aggregate was NOT mutated
        Assert.True(chat.IsPending);
        Assert.Empty(chat.TicketDrafts);
        Assert.Single(chat.GrillMeQuestions);
        Assert.False(chat.GrillMeQuestions.Single().IsAnswered);
    }

    [Fact]
    public async Task ConcludeGrillMe_WhenBugEnabledAndAiReturnsBug_ShouldSucceedAndPersistDraft()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda de correção de Bug");
        var q1 = chat.AddGrillMeQuestion("Pergunta 1?");

        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var fakeLlm = new FakeLlmClient
        {
            ResponseToReturn = """
            {
              "tickets": [
                {
                  "ticketNumber": 1,
                  "title": "Correção de Bug",
                  "type": "Bug",
                  "content": "# [Bug] Correção de Bug\n\n**Tipo:** Bug\n"
                }
              ]
            }
            """
        };

        var promptProvider = new EmbeddedPromptProvider(new[] { "Feature", "Bug" });
        var iaService = new IaService(promptProvider, fakeLlm);

        var handler = new ConcludeGrillMeCommandHandler(fakeChatRepo, fakeProjRepo, iaService, new FakeCurrentUser());

        var answers = new List<ConcludeGrillMeAnswerInput> { new(q1.Id, "Minha resposta") };
        var command = new ConcludeGrillMeCommand(chat.Id, answers);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("Completed", result.Status);
        Assert.NotNull(result.Tickets);
        Assert.Single(result.Tickets.Drafts);
        Assert.Equal("Correção de Bug", result.Tickets.Drafts[0].Title);

        // Verification: Persisted successfully
        Assert.Equal(1, fakeChatRepo.SaveChangesCallCount);
        Assert.False(chat.IsPending);
        Assert.Single(chat.TicketDrafts);
        Assert.Equal("Correção de Bug", chat.TicketDrafts.First().Title);
    }

    // ==========================================
    // Controller tests
    // ==========================================

    private sealed class FakeMediator : IMediator
    {
        private readonly Func<object, Task<object>> _handler;

        public FakeMediator(Func<object, Task<object>> handler)
        {
            _handler = handler;
        }

        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            var result = await _handler(request);
            return (TResponse)result;
        }

        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest => Task.CompletedTask;
        public Task<object?> Send(object request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task Publish(object notification, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default) where TNotification : INotification => throw new NotImplementedException();
        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    }

    [Fact]
    public async Task ChatsController_GetGrillMe_ShouldReturnOk_WhenFound()
    {
        var chatId = Guid.NewGuid();
        var expectedDto = new ChatGrillMeDto(chatId, "Demanda", true, 1, 2, new());
        var mediator = new FakeMediator(req => Task.FromResult<object>(expectedDto));
        var controller = new ChatsController(mediator);

        var result = await controller.GetGrillMe(chatId);
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(expectedDto, okResult.Value);
    }

    [Fact]
    public async Task ChatsController_GetGrillMe_ShouldReturnNotFound_WhenUnknown()
    {
        var mediator = new FakeMediator(req => throw new KeyNotFoundException("Chat não encontrado."));
        var controller = new ChatsController(mediator);

        var result = await controller.GetGrillMe(Guid.NewGuid());
        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(notFound.Value);
    }

    [Fact]
    public async Task ChatsController_ConcludeGrillMe_ShouldReturnConflict_WhenAlreadyConcluded()
    {
        var mediator = new FakeMediator(req => throw new ChatAlreadyConcludedException("Este chat já teve os tickets gerados."));
        var controller = new ChatsController(mediator);

        var result = await controller.ConcludeGrillMe(Guid.NewGuid(), new ChatsController.ConcludeGrillMeRequest(new()));
        var conflict = Assert.IsType<ConflictObjectResult>(result);
        Assert.NotNull(conflict.Value);
    }

    [Fact]
    public async Task ChatsController_ConcludeGrillMe_ShouldReturnBadGateway_WhenIaFails()
    {
        var mediator = new FakeMediator(req => throw new IaException("Erro IA"));
        var controller = new ChatsController(mediator);

        var result = await controller.ConcludeGrillMe(Guid.NewGuid(), new ChatsController.ConcludeGrillMeRequest(new()));
        var statusResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status502BadGateway, statusResult.StatusCode);
    }

    [Fact]
    public async Task ChatsController_ConcludeGrillMe_ShouldReturnBadRequest_WhenValidationFails()
    {
        var errors = new List<string> { "Erro 1", "Erro 2" };
        var mediator = new FakeMediator(req => throw new ValidationException(errors));
        var controller = new ChatsController(mediator);

        var result = await controller.ConcludeGrillMe(Guid.NewGuid(), new ChatsController.ConcludeGrillMeRequest(new()));
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequest.Value);

        var valueObj = badRequest.Value;
        var errorProp = valueObj.GetType().GetProperty("error")?.GetValue(valueObj) as string;
        var errorsProp = valueObj.GetType().GetProperty("errors")?.GetValue(valueObj) as IReadOnlyList<string>;

        Assert.Equal("Erro 1", errorProp);
        Assert.Equal(errors, errorsProp);
    }

    // ==========================================
    // Validator tests against FakeChatRepository
    // ==========================================

    [Fact]
    public async Task ConcludeGrillMeCommandValidator_UnknownChat_ShouldThrowKeyNotFoundException()
    {
        var fakeChatRepo = new FakeChatRepository();
        var validator = new ConcludeGrillMeCommandValidator(fakeChatRepo, new FakeCurrentUser());
        var command = new ConcludeGrillMeCommand(Guid.NewGuid(), new());

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            validator.ValidateAsync(command));
    }

    [Fact]
    public async Task ConcludeGrillMeCommandValidator_AlreadyConcludedChat_ShouldThrowChatAlreadyConcludedException()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda concluída");
        chat.AddTicketDraft(1, "Draft 1", "Conteúdo"); // Not pending

        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var validator = new ConcludeGrillMeCommandValidator(fakeChatRepo, new FakeCurrentUser());
        var command = new ConcludeGrillMeCommand(chat.Id, new()
        {
            new(Guid.NewGuid(), new string('a', 5000)) // even with invalid answers
        });

        var ex = await Assert.ThrowsAsync<ChatAlreadyConcludedException>(() =>
            validator.ValidateAsync(command));

        Assert.Equal("Este chat já teve os tickets gerados.", ex.Message);
    }

    [Fact]
    public async Task ConcludeGrillMeCommandValidator_ValidCommandWithEmptyOrSkippedAnswers_ShouldPass()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda");
        var q1 = chat.AddGrillMeQuestion("Pergunta 1?");
        var q2 = chat.AddGrillMeQuestion("Pergunta 2?");

        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var validator = new ConcludeGrillMeCommandValidator(fakeChatRepo, new FakeCurrentUser());

        // Empty list is valid
        var resultEmpty = await validator.ValidateAsync(new ConcludeGrillMeCommand(chat.Id, new()));
        Assert.True(resultEmpty.IsValid);

        // Blank or whitespace-only answers are valid (treated as skipped)
        var resultSkipped = await validator.ValidateAsync(new ConcludeGrillMeCommand(chat.Id, new()
        {
            new(q1.Id, ""),
            new(q2.Id, "   \t\n  ")
        }));
        Assert.True(resultSkipped.IsValid);
    }

    [Fact]
    public async Task ConcludeGrillMeCommandValidator_ForeignQuestionId_ShouldFailWithExactPortugueseMessage()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda");
        chat.AddGrillMeQuestion("Pergunta 1?");

        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var validator = new ConcludeGrillMeCommandValidator(fakeChatRepo, new FakeCurrentUser());

        var foreignId = Guid.NewGuid();
        var command = new ConcludeGrillMeCommand(chat.Id, new()
        {
            new(foreignId, "Resposta")
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Single(result.Errors);
        Assert.Equal($"A pergunta com id '{foreignId}' não pertence a este chat.", result.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task ConcludeGrillMeCommandValidator_DuplicateQuestionId_ShouldFailWithExactPortugueseMessageQuotingQuestionText()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda");
        var q1 = chat.AddGrillMeQuestion("Como será a autenticação?");

        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var validator = new ConcludeGrillMeCommandValidator(fakeChatRepo, new FakeCurrentUser());

        var command = new ConcludeGrillMeCommand(chat.Id, new()
        {
            new(q1.Id, "Resposta 1"),
            new(q1.Id, "Resposta 2")
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Single(result.Errors);
        Assert.Equal("A pergunta \"Como será a autenticação?\" foi respondida mais de uma vez.", result.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task ConcludeGrillMeCommandValidator_AnswerExceeding4000Chars_ShouldFailWithExactPortugueseMessageQuotingQuestionText()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda");
        var q1 = chat.AddGrillMeQuestion("Qual a arquitetura?");

        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var validator = new ConcludeGrillMeCommandValidator(fakeChatRepo, new FakeCurrentUser());

        var longAnswer = new string('x', 4001);
        var command = new ConcludeGrillMeCommand(chat.Id, new()
        {
            new(q1.Id, longAnswer)
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Single(result.Errors);
        Assert.Equal("A resposta para a pergunta \"Qual a arquitetura?\" excede o limite de 4000 caracteres.", result.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task ConcludeGrillMeCommandValidator_MultipleErrors_ShouldAllBeReportedTogether()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda");
        var q1 = chat.AddGrillMeQuestion("Pergunta 1?");
        var q2 = chat.AddGrillMeQuestion("Pergunta 2?");
        var foreignId = Guid.NewGuid();

        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var validator = new ConcludeGrillMeCommandValidator(fakeChatRepo, new FakeCurrentUser());

        var command = new ConcludeGrillMeCommand(chat.Id, new()
        {
            new(foreignId, "Resposta para foreign"),
            new(q1.Id, "Primeira resposta"),
            new(q1.Id, "Segunda resposta duplicada"),
            new(q2.Id, new string('z', 4001))
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        var messages = result.Errors.Select(e => e.ErrorMessage).ToList();

        Assert.Contains($"A pergunta com id '{foreignId}' não pertence a este chat.", messages);
        Assert.Contains("A pergunta \"Pergunta 1?\" foi respondida mais de uma vez.", messages);
        Assert.Contains("A resposta para a pergunta \"Pergunta 2?\" excede o limite de 4000 caracteres.", messages);
        Assert.Equal(3, messages.Count);
    }

    [Fact]
    public async Task ConcludeGrillMe_HandlerSeamWithValidationPipeline_InvalidSubmission_ShouldPersistNothingAndNotCallAi()
    {
        var project = CreateProjectWithCompletedOnboarding();
        var chat = project.CreateChat("Demanda de teste");
        var q1 = chat.AddGrillMeQuestion("Pergunta válida?");

        var fakeProjRepo = new FakeProjectRepository(new[] { project });
        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var fakeLlm = new FakeLlmClient();
        var iaService = new IaService(new EmbeddedPromptProvider(), fakeLlm);

        var handler = new ConcludeGrillMeCommandHandler(fakeChatRepo, fakeProjRepo, iaService, new FakeCurrentUser());
        var validator = new ConcludeGrillMeCommandValidator(fakeChatRepo, new FakeCurrentUser());
        var behavior = new CardGenerator.Application.Behaviors.ValidationBehavior<ConcludeGrillMeCommand, ConcludeGrillMeResult>(
            new[] { validator });

        var invalidCommand = new ConcludeGrillMeCommand(chat.Id, new()
        {
            new(Guid.NewGuid(), "Pergunta inexistente"),
            new(q1.Id, new string('a', 5000))
        });

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            behavior.Handle(invalidCommand, (ct) => handler.Handle(invalidCommand, ct), CancellationToken.None));

        Assert.NotEmpty(ex.Errors);
        Assert.Equal(2, ex.Errors.Count);

        // Verification: SaveChanges was never called, AI was never called, Chat was not mutated
        Assert.Equal(0, fakeChatRepo.SaveChangesCallCount);
        Assert.Null(fakeLlm.LastUserPrompt);
        Assert.True(chat.IsPending);
        Assert.Empty(chat.TicketDrafts);
        Assert.False(q1.IsAnswered);
    }
}
