using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Enums;
using CardGenerator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CardGenerator.Infrastructure.Tests;

public class AppDbContextTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=test;Username=postgres;Password=postgres")
            .UseSnakeCaseNamingConvention()
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public void Should_Instantiate_AppDbContext_With_Options()
    {
        using var context = CreateContext();

        Assert.NotNull(context);
        Assert.NotNull(context.Projects);
        Assert.NotNull(context.OnboardingSessions);
        Assert.NotNull(context.OnboardingQuestions);
        Assert.NotNull(context.Chats);
        Assert.NotNull(context.TicketDrafts);
    }

    [Fact]
    public void Should_Register_AppDbContext_In_ServiceCollection()
    {
        var configuration = new TestConfiguration(new Dictionary<string, string?>
        {
            { "ConnectionStrings:DefaultConnection", "Host=localhost;Database=test;Username=postgres;Password=postgres" },
            { "Auth:JwtSecret", "test-secret-that-is-at-least-32-characters-long!" }
        });

        var services = new ServiceCollection();
        services.AddInfrastructure(configuration);

        using var serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });
        var promptProvider = serviceProvider.GetService<CardGenerator.Domain.Interfaces.IPromptProvider>();
        Assert.NotNull(promptProvider);

        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetService<AppDbContext>();
        var iaService = scope.ServiceProvider.GetService<CardGenerator.Domain.Interfaces.IIaService>();

        Assert.NotNull(context);
        Assert.NotNull(iaService);
    }

    [Fact]
    public void Should_Map_Entities_To_Snake_Case_Tables()
    {
        using var context = CreateContext();
        var model = context.Model;

        var projectEntity = model.FindEntityType(typeof(Project));
        var sessionEntity = model.FindEntityType(typeof(OnboardingSession));
        var questionEntity = model.FindEntityType(typeof(OnboardingQuestion));
        var chatEntity = model.FindEntityType(typeof(Chat));
        var draftEntity = model.FindEntityType(typeof(TicketDraft));

        Assert.NotNull(projectEntity);
        Assert.NotNull(sessionEntity);
        Assert.NotNull(questionEntity);
        Assert.NotNull(chatEntity);
        Assert.NotNull(draftEntity);

        Assert.Equal("projects", projectEntity.GetTableName());
        Assert.Equal("onboarding_sessions", sessionEntity.GetTableName());
        Assert.Equal("onboarding_questions", questionEntity.GetTableName());
        Assert.Equal("chats", chatEntity.GetTableName());
        Assert.Equal("ticket_drafts", draftEntity.GetTableName());
    }

    [Fact]
    public void Should_Configure_Primary_Keys_And_Snake_Case_Columns()
    {
        using var context = CreateContext();
        var model = context.Model;

        var projectEntity = model.FindEntityType(typeof(Project))!;
        Assert.Equal("id", projectEntity.FindPrimaryKey()?.Properties.Single().GetColumnName());
        Assert.Equal("name", projectEntity.FindProperty(nameof(Project.Name))?.GetColumnName());
        Assert.Equal("scope", projectEntity.FindProperty(nameof(Project.Scope))?.GetColumnName());
        Assert.Equal("created_at", projectEntity.FindProperty(nameof(Project.CreatedAt))?.GetColumnName());
        Assert.Equal("updated_at", projectEntity.FindProperty(nameof(Project.UpdatedAt))?.GetColumnName());

        var sessionEntity = model.FindEntityType(typeof(OnboardingSession))!;
        Assert.Equal("id", sessionEntity.FindPrimaryKey()?.Properties.Single().GetColumnName());
        Assert.Equal("project_id", sessionEntity.FindProperty(nameof(OnboardingSession.ProjectId))?.GetColumnName());
        Assert.Equal("completed_at", sessionEntity.FindProperty(nameof(OnboardingSession.CompletedAt))?.GetColumnName());

        var questionEntity = model.FindEntityType(typeof(OnboardingQuestion))!;
        Assert.Equal("id", questionEntity.FindPrimaryKey()?.Properties.Single().GetColumnName());
        Assert.Equal("question_text", questionEntity.FindProperty(nameof(OnboardingQuestion.QuestionText))?.GetColumnName());
        Assert.Equal("answer_text", questionEntity.FindProperty(nameof(OnboardingQuestion.AnswerText))?.GetColumnName());
        Assert.Equal("project_part", questionEntity.FindProperty(nameof(OnboardingQuestion.ProjectPart))?.GetColumnName());
        Assert.Equal("order", questionEntity.FindProperty(nameof(OnboardingQuestion.Order))?.GetColumnName());

        var chatEntity = model.FindEntityType(typeof(Chat))!;
        Assert.Equal("id", chatEntity.FindPrimaryKey()?.Properties.Single().GetColumnName());
        Assert.Equal("user_input", chatEntity.FindProperty(nameof(Chat.UserInput))?.GetColumnName());

        var draftEntity = model.FindEntityType(typeof(TicketDraft))!;
        Assert.Equal("id", draftEntity.FindPrimaryKey()?.Properties.Single().GetColumnName());
        Assert.Equal("is_chosen", draftEntity.FindProperty(nameof(TicketDraft.IsChosen))?.GetColumnName());
    }

    [Fact]
    public void Should_Configure_Project_Entity_Properties_And_Relationships()
    {
        using var context = CreateContext();
        var projectEntity = context.Model.FindEntityType(typeof(Project))!;

        var nameProp = projectEntity.FindProperty(nameof(Project.Name))!;
        Assert.False(nameProp.IsNullable);
        Assert.Equal(200, nameProp.GetMaxLength());

        var scopeProp = projectEntity.FindProperty(nameof(Project.Scope))!;
        Assert.False(scopeProp.IsNullable);
        Assert.Equal(50, scopeProp.GetMaxLength());
        Assert.Equal(typeof(string), scopeProp.GetProviderClrType());

        var sessionsFk = context.Model.FindEntityType(typeof(OnboardingSession))!
            .GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType == projectEntity);
        Assert.Equal(DeleteBehavior.Cascade, sessionsFk.DeleteBehavior);

        var chatsFk = context.Model.FindEntityType(typeof(Chat))!
            .GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType == projectEntity);
        Assert.Equal(DeleteBehavior.Cascade, chatsFk.DeleteBehavior);
    }

    [Fact]
    public void Should_Configure_OnboardingSession_And_Questions()
    {
        using var context = CreateContext();
        var sessionEntity = context.Model.FindEntityType(typeof(OnboardingSession))!;
        var questionEntity = context.Model.FindEntityType(typeof(OnboardingQuestion))!;

        var completedAtProp = sessionEntity.FindProperty(nameof(OnboardingSession.CompletedAt))!;
        Assert.True(completedAtProp.IsNullable);

        var questionFk = questionEntity.GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType == sessionEntity);
        Assert.Equal(DeleteBehavior.Cascade, questionFk.DeleteBehavior);

        var questionTextProp = questionEntity.FindProperty(nameof(OnboardingQuestion.QuestionText))!;
        Assert.False(questionTextProp.IsNullable);
        Assert.Equal("text", questionTextProp.GetColumnType());

        var answerTextProp = questionEntity.FindProperty(nameof(OnboardingQuestion.AnswerText))!;
        Assert.True(answerTextProp.IsNullable);
        Assert.Equal("text", answerTextProp.GetColumnType());

        var partProp = questionEntity.FindProperty(nameof(OnboardingQuestion.ProjectPart))!;
        Assert.False(partProp.IsNullable);
        Assert.Equal(50, partProp.GetMaxLength());
        Assert.Equal(typeof(string), partProp.GetProviderClrType());
    }

    [Fact]
    public void Should_Configure_Chat_And_TicketDrafts()
    {
        using var context = CreateContext();
        var chatEntity = context.Model.FindEntityType(typeof(Chat))!;
        var draftEntity = context.Model.FindEntityType(typeof(TicketDraft))!;

        // Assert.Null(chatEntity.FindProperty("UpdatedAt"));

        var userInputProp = chatEntity.FindProperty(nameof(Chat.UserInput))!;
        Assert.False(userInputProp.IsNullable);
        Assert.Equal("text", userInputProp.GetColumnType());

        var draftsFk = draftEntity.GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType == chatEntity);
        Assert.Equal(DeleteBehavior.Cascade, draftsFk.DeleteBehavior);

        var titleProp = draftEntity.FindProperty(nameof(TicketDraft.Title))!;
        Assert.False(titleProp.IsNullable);
        Assert.Equal(250, titleProp.GetMaxLength());

        var contentProp = draftEntity.FindProperty(nameof(TicketDraft.Content))!;
        Assert.False(contentProp.IsNullable);
        Assert.Equal("text", contentProp.GetColumnType());

        var isChosenProp = draftEntity.FindProperty(nameof(TicketDraft.IsChosen))!;
        Assert.False(isChosenProp.IsNullable);
    }

    [Fact]
    public void Should_Configure_GrillMeQuestion()
    {
        using var context = CreateContext();
        var chatEntity = context.Model.FindEntityType(typeof(Chat))!;
        var questionEntity = context.Model.FindEntityType(typeof(GrillMeQuestion))!;

        var fk = questionEntity.GetForeignKeys()
            .Single(f => f.PrincipalEntityType == chatEntity);
        Assert.Equal(DeleteBehavior.Cascade, fk.DeleteBehavior);
        Assert.Equal(nameof(Chat.GrillMeQuestions), fk.PrincipalToDependent!.Name);

        foreach (var name in new[] { nameof(GrillMeQuestion.Text), nameof(GrillMeQuestion.Reason), nameof(GrillMeQuestion.SuggestedAnswer), nameof(GrillMeQuestion.Answer) })
            Assert.Equal("text", questionEntity.FindProperty(name)!.GetColumnType());

        Assert.False(questionEntity.FindProperty(nameof(GrillMeQuestion.Text))!.IsNullable);
        Assert.True(questionEntity.FindProperty(nameof(GrillMeQuestion.Reason))!.IsNullable);
        Assert.True(questionEntity.FindProperty(nameof(GrillMeQuestion.SuggestedAnswer))!.IsNullable);
        Assert.True(questionEntity.FindProperty(nameof(GrillMeQuestion.Answer))!.IsNullable);
        Assert.True(questionEntity.FindProperty(nameof(GrillMeQuestion.AnsweredAt))!.IsNullable);
        Assert.Null(questionEntity.FindProperty("UpdatedAt"));

        var index = questionEntity.GetIndexes()
            .Single(i => i.Properties.Select(p => p.Name).SequenceEqual(new[] { nameof(GrillMeQuestion.ChatId), nameof(GrillMeQuestion.Order) }));
        Assert.True(index.IsUnique);
    }

    [Fact]
    public void ChatRepository_Query_ShouldInclude_GrillMeQuestions_And_TicketDrafts()
    {
        using var context = CreateContext();
        var query = context.Chats
            .Include(c => c.TicketDrafts)
            .Include(c => c.GrillMeQuestions);

        Assert.NotNull(query);
        var chatEntity = context.Model.FindEntityType(typeof(Chat))!;
        var draftNav = chatEntity.FindNavigation(nameof(Chat.TicketDrafts));
        var questionNav = chatEntity.FindNavigation(nameof(Chat.GrillMeQuestions));

        Assert.NotNull(draftNav);
        Assert.True(draftNav.IsCollection);
        Assert.NotNull(questionNav);
        Assert.True(questionNav.IsCollection);
        Assert.Equal(typeof(GrillMeQuestion), questionNav.TargetEntityType.ClrType);
    }

    [Fact]
    public async Task ChatRepository_GetByIdAsync_ShouldLoadChatWithGrillMeQuestionsAndTicketDrafts()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var dbContext = new AppDbContext(options);

        var chat = new Chat(Guid.NewGuid(), "Demanda de teste para repository");
        chat.AddGrillMeQuestion("Pergunta 1?", "Motivo 1", "Sugestão 1");
        chat.AddGrillMeQuestion("Pergunta 2?", "Motivo 2", null);
        chat.AddTicketDraft(1, "Draft 1", "Conteúdo 1");

        await dbContext.Chats.AddAsync(chat);
        await dbContext.SaveChangesAsync();

        using var readContext = new AppDbContext(options);
        var repository = new Persistence.Repositories.ChatRepository(readContext);

        var loadedChat = await repository.GetByIdAsync(chat.Id);

        Assert.NotNull(loadedChat);
        Assert.Equal(chat.Id, loadedChat.Id);
        Assert.Equal("Demanda de teste para repository", loadedChat.UserInput);
        Assert.Equal(2, loadedChat.GrillMeQuestions.Count);
        Assert.Single(loadedChat.TicketDrafts);
        Assert.Contains(loadedChat.GrillMeQuestions, q => q.Text == "Pergunta 1?" && q.Reason == "Motivo 1");
        Assert.Contains(loadedChat.GrillMeQuestions, q => q.Text == "Pergunta 2?" && q.Reason == "Motivo 2");
        Assert.Contains(loadedChat.TicketDrafts, d => d.Title == "Draft 1");
    }
    [Fact]
    public async Task ChatRepository_GetByIdForOwnerAsync_ShouldFilterByOwner()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var ownerId = Guid.NewGuid();
        var otherOwnerId = Guid.NewGuid();

        using var dbContext = new AppDbContext(options);
        var project = new Project("Proj", ProjectScope.Backend, ownerId);
        var chat = project.CreateChat("Demanda");
        chat.AddTicketDraft(1, "Draft 1", "Content");
        await dbContext.Projects.AddAsync(project);
        await dbContext.SaveChangesAsync();

        using var readContext = new AppDbContext(options);
        var repository = new Persistence.Repositories.ChatRepository(readContext);

        var loadedForOwner = await repository.GetByIdForOwnerAsync(chat.Id, ownerId);
        var loadedForOther = await repository.GetByIdForOwnerAsync(chat.Id, otherOwnerId);

        Assert.NotNull(loadedForOwner);
        Assert.Equal(chat.Id, loadedForOwner.Id);
        Assert.Single(loadedForOwner.TicketDrafts);
        Assert.Null(loadedForOther);
    }

    [Fact]
    public async Task OnboardingSessionRepository_GetByProjectIdForOwnerAsync_ShouldFilterByOwner()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var ownerId = Guid.NewGuid();
        var otherOwnerId = Guid.NewGuid();

        using var dbContext = new AppDbContext(options);
        var project = new Project("Proj", ProjectScope.Backend, ownerId);
        var session = project.CreateOnboardingSession();
        var q = session.AddQuestion("Q1", ProjectPart.Backend, 1);
        await dbContext.Projects.AddAsync(project);
        await dbContext.SaveChangesAsync();

        using var readContext = new AppDbContext(options);
        var repository = new Persistence.Repositories.OnboardingSessionRepository(readContext);

        var loadedForOwner = await repository.GetByProjectIdForOwnerAsync(project.Id, ownerId);
        var loadedForOther = await repository.GetByProjectIdForOwnerAsync(project.Id, otherOwnerId);
        var loadedQuestionForOwner = await repository.GetQuestionByIdForOwnerAsync(q.Id, ownerId);
        var loadedQuestionForOther = await repository.GetQuestionByIdForOwnerAsync(q.Id, otherOwnerId);

        Assert.NotNull(loadedForOwner);
        Assert.Equal(session.Id, loadedForOwner.Id);
        Assert.Null(loadedForOther);

        Assert.NotNull(loadedQuestionForOwner);
        Assert.Equal(q.Id, loadedQuestionForOwner.Id);
        Assert.Null(loadedQuestionForOther);
    }


    [Fact]
    public async Task ProjectRepository_ShouldPersistAndLoadProjectWithInfraScope()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var dbContext = new AppDbContext(options);
        var project = new Project("Infra Project", ProjectScope.Infra, Guid.NewGuid());
        await dbContext.Projects.AddAsync(project);
        await dbContext.SaveChangesAsync();

        using var readContext = new AppDbContext(options);
        var repository = new Persistence.Repositories.ProjectRepository(readContext);
        var loaded = await repository.GetByIdAsync(project.Id);

        Assert.NotNull(loaded);
        Assert.Equal(ProjectScope.Infra, loaded.Scope);
        Assert.Equal("Infra Project", loaded.Name);
    }

    private sealed class TestConfiguration : IConfiguration
    {
        private readonly Dictionary<string, string?> _data;

        public TestConfiguration(Dictionary<string, string?> data) => _data = data;

        public string? this[string key]
        {
            get => _data.TryGetValue(key, out var val) ? val : null;
            set => _data[key] = value;
        }

        public IEnumerable<IConfigurationSection> GetChildren() => Enumerable.Empty<IConfigurationSection>();

        public Microsoft.Extensions.Primitives.IChangeToken GetReloadToken() => throw new NotImplementedException();

        public IConfigurationSection GetSection(string key) => new TestConfigurationSection(this, key);

        private sealed class TestConfigurationSection : IConfigurationSection
        {
            private readonly TestConfiguration _root;
            public string Key { get; }
            public string Path => Key;
            public string? Value
            {
                get => _root[Key];
                set => _root[Key] = value;
            }

            public TestConfigurationSection(TestConfiguration root, string key)
            {
                _root = root;
                Key = key;
            }

            public string? this[string key]
            {
                get => _root[$"{Path}:{key}"];
                set => _root[$"{Path}:{key}"] = value;
            }

            public IEnumerable<IConfigurationSection> GetChildren() => Enumerable.Empty<IConfigurationSection>();
            public Microsoft.Extensions.Primitives.IChangeToken GetReloadToken() => throw new NotImplementedException();
            public IConfigurationSection GetSection(string key) => new TestConfigurationSection(_root, $"{Path}:{key}");
        }
    }
}
