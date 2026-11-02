using CardGenerator.API.Controllers;
using CardGenerator.Application.Commands.CompleteOnboardingSession;
using CardGenerator.Application.Commands.UpdateOnboardingQuestion;
using CardGenerator.Application.Handlers.CompleteOnboardingSession;
using CardGenerator.Application.Handlers.GetOnboardingSession;
using CardGenerator.Application.Handlers.UpdateOnboardingQuestion;
using CardGenerator.Application.Queries.GetOnboardingSession;
using CardGenerator.Domain.Common;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace CardGenerator.Infrastructure.Tests;

public class OnboardingTests
{

    [Fact]
    public async Task GetOnboardingSession_WhenProjectBelongsToAnotherUser_ShouldReturnNull()
    {
        var projectId = Guid.NewGuid();
        var repo = new FakeOnboardingSessionRepository(new[] { new OnboardingSession(projectId) }, _ => Guid.NewGuid());
        var handler = new GetOnboardingSessionByProjectQueryHandler(repo, new FakeCurrentUser());

        Assert.Null(await handler.Handle(new GetOnboardingSessionByProjectQuery(projectId), CancellationToken.None));
    }

    [Fact]
    public async Task CompleteOnboardingSession_WhenProjectBelongsToAnotherUser_ShouldThrowKeyNotFoundException()
    {
        var projectId = Guid.NewGuid();
        var repo = new FakeOnboardingSessionRepository(new[] { new OnboardingSession(projectId) }, _ => Guid.NewGuid());
        var handler = new CompleteOnboardingSessionCommandHandler(repo, new FakeCurrentUser());

        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(
            new CompleteOnboardingSessionCommand(projectId, new List<QuestionAnswerInput>()), CancellationToken.None));
    }

    [Fact]
    public async Task GetOnboardingSessionByProject_ShouldReturnSessionWithQuestions()
    {
        var projectId = Guid.NewGuid();
        var session = new OnboardingSession(projectId);
        session.AddQuestion("Qual o banco?", ProjectPart.Database, 1);
        session.AddQuestion("Qual a auth?", ProjectPart.Architecture, 2);

        var repo = new FakeOnboardingSessionRepository(new[] { session });
        var handler = new GetOnboardingSessionByProjectQueryHandler(repo, new FakeCurrentUser());

        var result = await handler.Handle(new GetOnboardingSessionByProjectQuery(projectId), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(projectId, result.ProjectId);
        Assert.False(result.IsCompleted);
        Assert.Equal(2, result.Questions.Count);
        Assert.Equal("Qual o banco?", result.Questions[0].QuestionText);
    }

    [Fact]
    public async Task CompleteOnboardingSession_WithAllAnswers_ShouldCompleteSession()
    {
        var projectId = Guid.NewGuid();
        var session = new OnboardingSession(projectId);
        var q1 = session.AddQuestion("Pergunta 1", ProjectPart.Frontend, 1);
        var q2 = session.AddQuestion("Pergunta 2", ProjectPart.Backend, 2);

        var repo = new FakeOnboardingSessionRepository(new[] { session });
        var handler = new CompleteOnboardingSessionCommandHandler(repo, new FakeCurrentUser());

        var command = new CompleteOnboardingSessionCommand(projectId, new List<QuestionAnswerInput>
        {
            new(q1.Id, "Resposta 1"),
            new(q2.Id, "Resposta 2")
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result.IsCompleted);
        Assert.NotNull(result.CompletedAt);
        Assert.True(repo.SaveChangesCalled);
    }

    [Fact]
    public async Task CompleteOnboardingSession_WhenPartialAnswers_ShouldCompleteAndSaveOnlyProvidedAnswers()
    {
        var projectId = Guid.NewGuid();
        var session = new OnboardingSession(projectId);
        var q1 = session.AddQuestion("Pergunta 1", ProjectPart.Frontend, 1);
        var q2 = session.AddQuestion("Pergunta 2", ProjectPart.Backend, 2);

        var repo = new FakeOnboardingSessionRepository(new[] { session });
        var handler = new CompleteOnboardingSessionCommandHandler(repo, new FakeCurrentUser());

        // Only answer q1, q2 is omitted
        var command = new CompleteOnboardingSessionCommand(projectId, new List<QuestionAnswerInput>
        {
            new(q1.Id, "Resposta 1")
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result.IsCompleted);
        Assert.Equal("Resposta 1", q1.AnswerText);
        Assert.Null(q2.AnswerText);
        Assert.True(repo.SaveChangesCalled);
    }

    [Fact]
    public async Task CompleteOnboardingSession_WhenNoAnswersProvided_ShouldCompleteWithNullAnswers()
    {
        var projectId = Guid.NewGuid();
        var session = new OnboardingSession(projectId);
        var q1 = session.AddQuestion("Pergunta 1", ProjectPart.Frontend, 1);
        var q2 = session.AddQuestion("Pergunta 2", ProjectPart.Backend, 2);

        var repo = new FakeOnboardingSessionRepository(new[] { session });
        var handler = new CompleteOnboardingSessionCommandHandler(repo, new FakeCurrentUser());

        var command = new CompleteOnboardingSessionCommand(projectId, new List<QuestionAnswerInput>());

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result.IsCompleted);
        Assert.Null(q1.AnswerText);
        Assert.Null(q2.AnswerText);
        Assert.True(repo.SaveChangesCalled);
    }

    [Fact]
    public async Task UpdateOnboardingQuestionAnswer_WhenProjectBelongsToAnotherUser_ShouldThrowKeyNotFoundException()
    {
        var projectId = Guid.NewGuid();
        var session = new OnboardingSession(projectId);
        var q = session.AddQuestion("P1", ProjectPart.Backend, 1);
        var repo = new FakeOnboardingSessionRepository(new[] { session }, _ => Guid.NewGuid());
        var handler = new UpdateOnboardingQuestionAnswerCommandHandler(repo, new FakeCurrentUser());

        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(
            new UpdateOnboardingQuestionAnswerCommand(q.Id, "Resposta"), CancellationToken.None));
    }

    [Fact]
    public async Task UpdateOnboardingQuestionAnswer_ShouldUpdateAnswerText()
    {
        var projectId = Guid.NewGuid();
        var session = new OnboardingSession(projectId);
        var q1 = session.AddQuestion("Pergunta 1", ProjectPart.Architecture, 1);

        var repo = new FakeOnboardingSessionRepository(new[] { session });
        var handler = new UpdateOnboardingQuestionAnswerCommandHandler(repo, new FakeCurrentUser());

        var command = new UpdateOnboardingQuestionAnswerCommand(q1.Id, "Nova Resposta Inline");
        var result = await handler.Handle(command, CancellationToken.None);

        Assert.Equal("Nova Resposta Inline", result.AnswerText);
        Assert.Equal("Nova Resposta Inline", q1.AnswerText);
        Assert.True(repo.SaveChangesCalled);
    }

    [Fact]
    public async Task UpdateOnboardingQuestionAnswer_WhenQuestionNotFound_ShouldThrowKeyNotFoundException()
    {
        var repo = new FakeOnboardingSessionRepository();
        var handler = new UpdateOnboardingQuestionAnswerCommandHandler(repo, new FakeCurrentUser());

        var command = new UpdateOnboardingQuestionAnswerCommand(Guid.NewGuid(), "Texto");
        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task OnboardingQuestionsController_UpdateAnswer_ShouldReturnOk()
    {
        var questionId = Guid.NewGuid();
        var expectedDto = new OnboardingQuestionDto(questionId, "Pergunta", "Resposta", "Architecture", 1);
        var fakeMediator = new FakeOnboardingMediator(updateAnswerResult: expectedDto);
        var controller = new OnboardingQuestionsController(fakeMediator);

        var actionResult = await controller.UpdateAnswer(questionId, new OnboardingQuestionsController.UpdateAnswerRequest("Resposta"));

        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        Assert.Equal(expectedDto, okResult.Value);
    }

    [Fact]
    public async Task ProjectsController_GetOnboarding_ShouldReturnOk()
    {
        var projectId = Guid.NewGuid();
        var expectedSession = new OnboardingSessionDto(Guid.NewGuid(), projectId, "Descrição Teste", false, null, new());
        var fakeMediator = new FakeOnboardingMediator(sessionResult: expectedSession);
        var controller = new ProjectsController(fakeMediator);

        var actionResult = await controller.GetOnboarding(projectId);

        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        Assert.Equal(expectedSession, okResult.Value);
    }

    private sealed class FakeOnboardingSessionRepository : IOnboardingSessionRepository
    {
        private readonly List<OnboardingSession> _sessions = new();
        private readonly Func<Guid, Guid?>? _projectOwnerLookup;
        public bool SaveChangesCalled { get; private set; }

        public FakeOnboardingSessionRepository(IEnumerable<OnboardingSession>? sessions = null, Func<Guid, Guid?>? projectOwnerLookup = null)
        {
            if (sessions != null) _sessions.AddRange(sessions);
            _projectOwnerLookup = projectOwnerLookup;
        }

        public Task<OnboardingSession?> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_sessions.FirstOrDefault(s => s.ProjectId == projectId));
        }

        public Task<OnboardingSession?> GetByProjectIdForOwnerAsync(Guid projectId, Guid ownerId, CancellationToken cancellationToken = default)
        {
            var session = _sessions.FirstOrDefault(s => s.ProjectId == projectId);
            if (session == null) return Task.FromResult<OnboardingSession?>(null);
            if (_projectOwnerLookup != null)
            {
                var owner = _projectOwnerLookup(projectId);
                return Task.FromResult(owner == ownerId ? session : null);
            }
            return Task.FromResult<OnboardingSession?>(session);
        }

        public Task<OnboardingSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_sessions.FirstOrDefault(s => s.Id == id));
        }

        public Task<OnboardingQuestion?> GetQuestionByIdAsync(Guid questionId, CancellationToken cancellationToken = default)
        {
            var question = _sessions
                .SelectMany(s => s.Questions)
                .FirstOrDefault(q => q.Id == questionId);
            return Task.FromResult(question);
        }

        public Task<OnboardingQuestion?> GetQuestionByIdForOwnerAsync(Guid questionId, Guid ownerId, CancellationToken cancellationToken = default)
        {
            var session = _sessions.FirstOrDefault(s => s.Questions.Any(q => q.Id == questionId));
            if (session == null) return Task.FromResult<OnboardingQuestion?>(null);
            if (_projectOwnerLookup != null)
            {
                var owner = _projectOwnerLookup(session.ProjectId);
                if (owner != ownerId) return Task.FromResult<OnboardingQuestion?>(null);
            }
            var question = session.Questions.FirstOrDefault(q => q.Id == questionId);
            return Task.FromResult(question);
        }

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

    private sealed class FakeOnboardingMediator : IMediator
    {
        private readonly OnboardingSessionDto? _sessionResult;
        private readonly OnboardingQuestionDto? _updateAnswerResult;

        public FakeOnboardingMediator(
            OnboardingSessionDto? sessionResult = null,
            OnboardingQuestionDto? updateAnswerResult = null)
        {
            _sessionResult = sessionResult;
            _updateAnswerResult = updateAnswerResult;
        }

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            if (request is GetOnboardingSessionByProjectQuery && _sessionResult is TResponse s)
                return Task.FromResult(s);

            if (request is UpdateOnboardingQuestionAnswerCommand && _updateAnswerResult is TResponse q)
                return Task.FromResult(q);

            throw new NotImplementedException();
        }

        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest => Task.CompletedTask;
        public Task<object?> Send(object request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task Publish(object notification, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default) where TNotification : INotification => throw new NotImplementedException();
        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    }
}
