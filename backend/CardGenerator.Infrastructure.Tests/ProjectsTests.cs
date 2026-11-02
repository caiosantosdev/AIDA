using CardGenerator.API.Controllers;
using CardGenerator.Application.Commands.CreateProject;
using CardGenerator.Application.Handlers.CreateProject;
using CardGenerator.Application.Handlers.GetProjectScopes;
using CardGenerator.Application.Queries.GetProjectScopes;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Llm;
using CardGenerator.Infrastructure.Prompts;
using CardGenerator.Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace CardGenerator.Infrastructure.Tests;

public class ProjectsTests
{
    [Fact]
    public async Task GetProjectScopesQueryHandler_ShouldReturnAllThreeScopesWithLabels()
    {
        var handler = new GetProjectScopesQueryHandler();
        var result = await handler.Handle(new GetProjectScopesQuery(), CancellationToken.None);

        Assert.Equal(3, result.Count);
        Assert.Contains(result, s => s.Value == (int)ProjectScope.Frontend && s.Name == "Frontend" && s.Label == "Frontend");
        Assert.Contains(result, s => s.Value == (int)ProjectScope.Backend && s.Name == "Backend" && s.Label == "Backend");
        Assert.Contains(result, s => s.Value == (int)ProjectScope.Infra && s.Name == "Infra" && s.Label == "Infraestrutura");
    }

    [Fact]
    public async Task CreateProjectCommandHandler_WithInfraScope_ShouldCreateProjectWithInfraScope()
    {
        // Arrange
        var fakeRepo = new FakeProjectRepository();
        var iaService = new MockIaService();
        var handler = new CreateProjectCommandHandler(fakeRepo, iaService, new FakeCurrentUser());

        var command = new CreateProjectCommand("Projeto Infraestrutura", ProjectScope.Infra);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Projeto Infraestrutura", result.Name);
        Assert.Equal(ProjectScope.Infra, result.Scope);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.NotNull(fakeRepo.SavedProject);
        Assert.Equal(ProjectScope.Infra, fakeRepo.SavedProject.Scope);
    }

    [Fact]
    public async Task CreateProjectCommandHandler_ShouldCreateProjectWithSessionAndQuestions()
    {
        // Arrange
        var fakeRepo = new FakeProjectRepository();
        var iaService = new MockIaService();
        var handler = new CreateProjectCommandHandler(fakeRepo, iaService, new FakeCurrentUser());

        var command = new CreateProjectCommand("Sistema AIDA", ProjectScope.Backend);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Sistema AIDA", result.Name);
        Assert.Equal(ProjectScope.Backend, result.Scope);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.NotEqual(Guid.Empty, result.OnboardingSessionId);

        Assert.NotNull(fakeRepo.SavedProject);
        Assert.Single(fakeRepo.SavedProject.OnboardingSessions);
        var session = fakeRepo.SavedProject.OnboardingSessions.First();
        Assert.Equal(5, session.Questions.Count);
        Assert.True(fakeRepo.SaveChangesCalled);
    }

    [Fact]
    public async Task CreateProjectCommandHandler_WithRealIaServiceAndMockLlmClient_ShouldCreateProjectWithGeneratedQuestions()
    {
        // Arrange
        var fakeRepo = new FakeProjectRepository();
        var promptProvider = new EmbeddedPromptProvider();
        var mockLlm = new MockLlmClient();
        var iaService = new IaService(promptProvider, mockLlm);
        var handler = new CreateProjectCommandHandler(fakeRepo, iaService, new FakeCurrentUser());

        var command = new CreateProjectCommand("Sistema Cloud", ProjectScope.Infra);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(fakeRepo.SavedProject);
        var session = Assert.Single(fakeRepo.SavedProject.OnboardingSessions);
        Assert.Equal(5, session.Questions.Count);
        Assert.Contains(session.Questions, q => q.ProjectPart == ProjectPart.Infra);
        Assert.True(fakeRepo.SaveChangesCalled);
    }

    [Fact]
    public async Task CreateProjectCommandHandler_WhenIaServiceThrows_ShouldNotPersistProject()
    {
        // Arrange
        var fakeRepo = new FakeProjectRepository();
        var throwingIa = new ThrowingIaService();
        var handler = new CreateProjectCommandHandler(fakeRepo, throwingIa, new FakeCurrentUser());

        var command = new CreateProjectCommand("Projeto Falha", ProjectScope.Backend);

        // Act & Assert
        await Assert.ThrowsAsync<IaException>(() => handler.Handle(command, CancellationToken.None));
        Assert.Null(fakeRepo.SavedProject);
        Assert.False(fakeRepo.SaveChangesCalled);
    }

    [Fact]
    public async Task ProjectsController_GetScopes_ShouldReturnOkWithScopes()
    {
        // Arrange
        var scopes = new List<ProjectScopeDto>
        {
            new(1, "Frontend", "Frontend"),
            new(2, "Backend", "Backend")
        };
        var fakeMediator = new FakeMediator(scopesResponse: scopes);
        var controller = new ProjectsController(fakeMediator);

        // Act
        var actionResult = await controller.GetScopes();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var returned = Assert.IsAssignableFrom<List<ProjectScopeDto>>(okResult.Value);
        Assert.Equal(2, returned.Count);
    }

    [Fact]
    public async Task ProjectsController_CreateProject_WithValidCommand_ShouldReturnCreated()
    {
        // Arrange
        var command = new CreateProjectCommand("Novo Projeto", ProjectScope.Backend);
        var resultDto = new CreateProjectResult(Guid.NewGuid(), "Novo Projeto", ProjectScope.Backend, null, Guid.NewGuid(), DateTime.UtcNow);
        var fakeMediator = new FakeMediator(createProjectResponse: resultDto);
        var controller = new ProjectsController(fakeMediator);

        // Act
        var actionResult = await controller.CreateProject(command);

        // Assert
        var objResult = Assert.IsType<ObjectResult>(actionResult);
        Assert.Equal(201, objResult.StatusCode);
        Assert.Equal(resultDto, objResult.Value);
    }

    [Fact]
    public async Task CreateProjectCommandHandler_ShouldAssignCurrentUserAsOwner()
    {
        var fakeRepo = new FakeProjectRepository();
        var currentUser = new FakeCurrentUser(Guid.NewGuid());
        var handler = new CreateProjectCommandHandler(fakeRepo, new MockIaService(), currentUser);

        await handler.Handle(new CreateProjectCommand("Meu Projeto", ProjectScope.Backend), CancellationToken.None);

        Assert.Equal(currentUser.Id, fakeRepo.SavedProject!.OwnerId);
    }

    [Fact]
    public async Task GetProjectsQueryHandler_ShouldReturnOnlyProjectsOwnedByCurrentUser()
    {
        var mine = new Project("Meu", ProjectScope.Backend, FakeCurrentUser.DefaultId);
        var theirs = new Project("Dele", ProjectScope.Backend, Guid.NewGuid());
        var fakeRepo = new FakeProjectRepository(new[] { mine, theirs });
        var handler = new CardGenerator.Application.Handlers.GetProjects.GetProjectsQueryHandler(fakeRepo, new FakeCurrentUser());

        var result = await handler.Handle(new CardGenerator.Application.Queries.GetProjects.GetProjectsQuery(), CancellationToken.None);

        var item = Assert.Single(result);
        Assert.Equal(mine.Id, item.Id);
    }

    [Fact]
    public async Task UpdateAndDeleteHandlers_WhenProjectBelongsToAnotherUser_ShouldThrowKeyNotFoundException()
    {
        var theirs = new Project("Dele", ProjectScope.Backend, Guid.NewGuid());
        var fakeRepo = new FakeProjectRepository(new[] { theirs });
        var update = new CardGenerator.Application.Handlers.UpdateProject.UpdateProjectCommandHandler(fakeRepo, new FakeCurrentUser());
        var delete = new CardGenerator.Application.Handlers.DeleteProject.DeleteProjectCommandHandler(fakeRepo, new FakeCurrentUser());

        await Assert.ThrowsAsync<KeyNotFoundException>(() => update.Handle(
            new CardGenerator.Application.Commands.UpdateProject.UpdateProjectCommand(theirs.Id, "X", ProjectScope.Backend), CancellationToken.None));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => delete.Handle(
            new CardGenerator.Application.Commands.DeleteProject.DeleteProjectCommand(theirs.Id), CancellationToken.None));
        Assert.Equal("Dele", theirs.Name);
    }

    [Fact]
    public async Task GetProjectsQueryHandler_ShouldReturnProjectsWithFormattedChats()
    {
        // Arrange
        var project = new Project("Sistema Core", ProjectScope.Backend, FakeCurrentUser.DefaultId);
        project.CreateChat("Uma demanda bem longa que deve ser truncada se exceder o limite de caracteres definido para o nome");
        var fakeRepo = new FakeProjectRepository(new List<Project> { project });
        var handler = new CardGenerator.Application.Handlers.GetProjects.GetProjectsQueryHandler(fakeRepo, new FakeCurrentUser());

        // Act
        var result = await handler.Handle(new CardGenerator.Application.Queries.GetProjects.GetProjectsQuery(), CancellationToken.None);

        // Assert
        Assert.Single(result);
        var projDto = result[0];
        Assert.Equal("Sistema Core", projDto.Name);
        Assert.Single(projDto.Chats);
        var chatDto = projDto.Chats[0];
        Assert.EndsWith("…", chatDto.Name);
        Assert.True(chatDto.Name.Length <= 36);
    }

    [Fact]
    public async Task ProjectsController_GetProjects_ShouldReturnOkWithList()
    {
        // Arrange
        var projects = new List<CardGenerator.Application.Queries.GetProjects.ProjectListItemDto>
        {
            new(Guid.NewGuid(), "Projeto 1", ProjectScope.Frontend, null, new(), DateTime.UtcNow, DateTime.UtcNow)
        };
        var fakeMediator = new FakeMediator(projectsResponse: projects);
        var controller = new ProjectsController(fakeMediator);

        // Act
        var actionResult = await controller.GetProjects();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var returned = Assert.IsAssignableFrom<List<CardGenerator.Application.Queries.GetProjects.ProjectListItemDto>>(okResult.Value);
        Assert.Single(returned);
    }

    [Fact]
    public async Task UpdateProjectCommandHandler_ShouldUpdateNameAndScope()
    {
        // Arrange
        var project = new Project("Original", ProjectScope.Frontend, FakeCurrentUser.DefaultId);
        var fakeRepo = new FakeProjectRepository(new[] { project });
        var handler = new CardGenerator.Application.Handlers.UpdateProject.UpdateProjectCommandHandler(fakeRepo, new FakeCurrentUser());

        var command = new CardGenerator.Application.Commands.UpdateProject.UpdateProjectCommand(project.Id, "Atualizado", ProjectScope.Backend);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal("Atualizado", result.Name);
        Assert.Equal(ProjectScope.Backend, result.Scope);
        Assert.Equal(project.Id, result.Id);
        Assert.Equal("Atualizado", project.Name);
        Assert.Equal(ProjectScope.Backend, project.Scope);
        Assert.True(fakeRepo.SaveChangesCalled);
    }

    [Fact]
    public async Task UpdateProjectCommandHandler_WithInfraScope_ShouldUpdateScopeToInfra()
    {
        // Arrange
        var project = new Project("Original", ProjectScope.Backend, FakeCurrentUser.DefaultId);
        var fakeRepo = new FakeProjectRepository(new[] { project });
        var handler = new CardGenerator.Application.Handlers.UpdateProject.UpdateProjectCommandHandler(fakeRepo, new FakeCurrentUser());

        var command = new CardGenerator.Application.Commands.UpdateProject.UpdateProjectCommand(project.Id, "Projeto Infra", ProjectScope.Infra);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal("Projeto Infra", result.Name);
        Assert.Equal(ProjectScope.Infra, result.Scope);
        Assert.Equal(ProjectScope.Infra, project.Scope);
        Assert.True(fakeRepo.SaveChangesCalled);
    }

    [Fact]
    public async Task UpdateProjectCommandHandler_WhenProjectNotFound_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var fakeRepo = new FakeProjectRepository();
        var handler = new CardGenerator.Application.Handlers.UpdateProject.UpdateProjectCommandHandler(fakeRepo, new FakeCurrentUser());
        var command = new CardGenerator.Application.Commands.UpdateProject.UpdateProjectCommand(Guid.NewGuid(), "Nome", ProjectScope.Backend);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteProjectCommandHandler_ShouldDeleteProject()
    {
        // Arrange
        var project = new Project("Para Deletar", ProjectScope.Backend, FakeCurrentUser.DefaultId);
        var fakeRepo = new FakeProjectRepository(new[] { project });
        var handler = new CardGenerator.Application.Handlers.DeleteProject.DeleteProjectCommandHandler(fakeRepo, new FakeCurrentUser());

        var command = new CardGenerator.Application.Commands.DeleteProject.DeleteProjectCommand(project.Id);

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(await fakeRepo.GetByIdAsync(project.Id));
        Assert.True(fakeRepo.SaveChangesCalled);
    }

    [Fact]
    public async Task DeleteProjectCommandHandler_WhenNotFound_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var fakeRepo = new FakeProjectRepository();
        var handler = new CardGenerator.Application.Handlers.DeleteProject.DeleteProjectCommandHandler(fakeRepo, new FakeCurrentUser());
        var command = new CardGenerator.Application.Commands.DeleteProject.DeleteProjectCommand(Guid.NewGuid());

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task ProjectsController_UpdateProject_ShouldReturnOk()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var updateResult = new CardGenerator.Application.Commands.UpdateProject.UpdateProjectResult(projectId, "Atualizado", ProjectScope.Backend, null, DateTime.UtcNow);
        var fakeMediator = new FakeMediator(updateProjectResponse: updateResult);
        var controller = new ProjectsController(fakeMediator);

        // Act
        var actionResult = await controller.UpdateProject(projectId, new CardGenerator.Application.Commands.UpdateProject.UpdateProjectCommand(projectId, "Atualizado", ProjectScope.Backend));

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        Assert.Equal(updateResult, okResult.Value);
    }

    [Fact]
    public async Task ProjectsController_DeleteProject_ShouldReturnNoContent()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var fakeMediator = new FakeMediator();
        var controller = new ProjectsController(fakeMediator);

        // Act
        var actionResult = await controller.DeleteProject(projectId);

        // Assert
        Assert.IsType<NoContentResult>(actionResult);
    }

    private sealed class FakeProjectRepository : IProjectRepository
    {
        private readonly List<Project> _projects = new();
        public Project? SavedProject { get; private set; }
        public bool SaveChangesCalled { get; private set; }

        public FakeProjectRepository(IEnumerable<Project>? initial = null)
        {
            if (initial != null) _projects.AddRange(initial);
        }

        public Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var found = _projects.FirstOrDefault(p => p.Id == id) ?? (SavedProject?.Id == id ? SavedProject : null);
            return Task.FromResult(found);
        }

        public Task<Project?> GetByIdForOwnerAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default) =>

            GetByIdAsync(id, cancellationToken).ContinueWith(t => t.Result is { } p && p.OwnerId == ownerId ? p : null);


        public Task<IReadOnlyList<Project>> GetAllWithChatsByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default)
        {
            var all = new List<Project>(_projects);
            if (SavedProject != null && !all.Contains(SavedProject)) all.Add(SavedProject);
            return Task.FromResult<IReadOnlyList<Project>>(all.Where(p => p.OwnerId == ownerId).ToList());
        }

        public Task AddAsync(Project project, CancellationToken cancellationToken = default)
        {
            SavedProject = project;
            _projects.Add(project);
            return Task.CompletedTask;
        }

        public void Update(Project project)
        {
            SavedProject = project;
        }

        public void Delete(Project project)
        {
            _projects.Remove(project);
            if (SavedProject == project) SavedProject = null;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesCalled = true;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeMediator : IMediator
    {
        private readonly List<ProjectScopeDto>? _scopesResponse;
        private readonly CreateProjectResult? _createProjectResponse;
        private readonly List<CardGenerator.Application.Queries.GetProjects.ProjectListItemDto>? _projectsResponse;
        private readonly CardGenerator.Application.Commands.UpdateProject.UpdateProjectResult? _updateProjectResponse;

        public FakeMediator(
            List<ProjectScopeDto>? scopesResponse = null,
            CreateProjectResult? createProjectResponse = null,
            List<CardGenerator.Application.Queries.GetProjects.ProjectListItemDto>? projectsResponse = null,
            CardGenerator.Application.Commands.UpdateProject.UpdateProjectResult? updateProjectResponse = null)
        {
            _scopesResponse = scopesResponse;
            _createProjectResponse = createProjectResponse;
            _projectsResponse = projectsResponse;
            _updateProjectResponse = updateProjectResponse;
        }

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            if (request is GetProjectScopesQuery && _scopesResponse is TResponse scopes)
                return Task.FromResult(scopes);

            if (request is CreateProjectCommand && _createProjectResponse is TResponse createResult)
                return Task.FromResult(createResult);

            if (request is CardGenerator.Application.Queries.GetProjects.GetProjectsQuery && _projectsResponse is TResponse projects)
                return Task.FromResult(projects);

            if (request is CardGenerator.Application.Commands.UpdateProject.UpdateProjectCommand && _updateProjectResponse is TResponse updateResult)
                return Task.FromResult(updateResult);

            throw new NotImplementedException($"No fake response configured for {request.GetType().Name}");
        }

        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest
        {
            return Task.CompletedTask;
        }

        public Task<object?> Send(object request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task Publish(object notification, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default) where TNotification : INotification => throw new NotImplementedException();
        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    }

    private sealed class ThrowingIaService : IIaService
    {
        public Task<GrillMeResult> GenerateGrillMeQuestionsAsync(string userInput, ProjectContext projectContext, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<GrillMeResult> GenerateGrillMeRound2QuestionsAsync(string userInput, ProjectContext projectContext, IReadOnlyList<GrillMeAnswer> answeredQuestions, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<IReadOnlyList<OnboardingQuestionSeed>> GenerateOnboardingQuestionsAsync(string projectName, ProjectScope scope, string? projectDescription = null, CancellationToken cancellationToken = default) => throw new IaException("Simulated AI Failure");
        public Task<IReadOnlyList<TicketDraftSeed>> GenerateTicketDraftsAsync(string userInput, ProjectContext projectContext, IReadOnlyList<GrillMeAnswer> answeredQuestions, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    }
}
