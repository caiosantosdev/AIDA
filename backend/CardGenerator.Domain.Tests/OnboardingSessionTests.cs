using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;
using Xunit;

namespace CardGenerator.Domain.Tests;

public class OnboardingSessionTests
{
    [Fact]
    public void OnboardingSession_Creation_WithValidProjectId_ShouldInitializeCorrectly()
    {
        // Arrange
        var projectId = Guid.NewGuid();

        // Act
        var session = new OnboardingSession(projectId);

        // Assert
        Assert.NotEqual(Guid.Empty, session.Id);
        Assert.Equal(projectId, session.ProjectId);
        Assert.Null(session.CompletedAt);
        Assert.False(session.IsCompleted);
        Assert.Empty(session.Questions);
    }

    [Fact]
    public void OnboardingSession_Creation_WithEmptyProjectId_ShouldThrowDomainException()
    {
        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => new OnboardingSession(Guid.Empty));
        Assert.Equal("O ID do projeto é obrigatório.", ex.Message);
    }

    [Fact]
    public void Project_CreateOnboardingSession_WhenNoOpenSessionExists_ShouldSucceed()
    {
        // Arrange
        var project = new Project("Test Project", ProjectScope.Backend, Guid.NewGuid());

        // Act
        var session = project.CreateOnboardingSession();

        // Assert
        Assert.Single(project.OnboardingSessions);
        Assert.Contains(session, project.OnboardingSessions);
        Assert.Equal(project.Id, session.ProjectId);
    }

    [Fact]
    public void Project_CreateOnboardingSession_WhenSessionAlreadyOpen_ShouldThrowDomainException()
    {
        // Arrange
        var project = new Project("Test Project", ProjectScope.Backend, Guid.NewGuid());
        project.CreateOnboardingSession();

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => project.CreateOnboardingSession());
        Assert.Equal("O projeto já possui uma sessão de onboarding em andamento.", ex.Message);
    }

    [Fact]
    public void OnboardingSession_AddQuestion_WithValidParameters_ShouldAddQuestion()
    {
        // Arrange
        var session = new OnboardingSession(Guid.NewGuid());

        // Act
        var question = session.AddQuestion("Qual o banco de dados utilizado?", ProjectPart.Database, 0);

        // Assert
        Assert.Single(session.Questions);
        Assert.Equal("Qual o banco de dados utilizado?", question.QuestionText);
        Assert.Equal(ProjectPart.Database, question.ProjectPart);
        Assert.Equal(0, question.Order);
        Assert.Null(question.AnswerText);
        Assert.Equal(session.Id, question.OnboardingSessionId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void OnboardingQuestion_Creation_WithInvalidQuestionText_ShouldThrowDomainException(string? invalidText)
    {
        // Act & Assert
        var ex = Assert.Throws<DomainException>(() =>
            new OnboardingQuestion(Guid.NewGuid(), invalidText!, ProjectPart.Backend, 1));
        Assert.Equal("O texto da pergunta não pode ser vazio.", ex.Message);
    }

    [Fact]
    public void OnboardingQuestion_Creation_WithNegativeOrder_ShouldThrowDomainException()
    {
        // Act & Assert
        var ex = Assert.Throws<DomainException>(() =>
            new OnboardingQuestion(Guid.NewGuid(), "Texto válido", ProjectPart.Backend, -1));
        Assert.Equal("A ordem da pergunta deve ser maior ou igual a zero.", ex.Message);
    }

    [Fact]
    public void OnboardingQuestion_Answer_WithValidText_ShouldUpdateAnswerTextAndTouch()
    {
        // Arrange
        var question = new OnboardingQuestion(Guid.NewGuid(), "Pergunta", ProjectPart.Infra, 0);
        var initialUpdatedAt = question.UpdatedAt;

        // Act
        question.Answer("  PostgreSQL 17 com pgvector  ");

        // Assert
        Assert.Equal("PostgreSQL 17 com pgvector", question.AnswerText);
        Assert.True(question.UpdatedAt >= initialUpdatedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void OnboardingQuestion_Answer_WithEmptyText_ShouldThrowDomainException(string? invalidAnswer)
    {
        // Arrange
        var question = new OnboardingQuestion(Guid.NewGuid(), "Pergunta", ProjectPart.Architecture, 0);

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => question.Answer(invalidAnswer!));
        Assert.Equal("A resposta não pode ser vazia.", ex.Message);
    }

    [Fact]
    public void OnboardingSession_Complete_WhenAllQuestionsAnswered_ShouldSetCompletedAt()
    {
        // Arrange
        var session = new OnboardingSession(Guid.NewGuid());
        var q1 = session.AddQuestion("Q1", ProjectPart.Backend, 0);
        var q2 = session.AddQuestion("Q2", ProjectPart.Frontend, 1);
        q1.Answer("Resp 1");
        q2.Answer("Resp 2");

        // Act
        session.Complete();

        // Assert
        Assert.True(session.IsCompleted);
        Assert.NotNull(session.CompletedAt);
    }

    [Fact]
    public void OnboardingSession_Complete_WhenNoQuestionsExist_ShouldThrowDomainException()
    {
        // Arrange
        var session = new OnboardingSession(Guid.NewGuid());

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => session.Complete());
        Assert.Equal("A sessão de onboarding não possui perguntas cadastradas.", ex.Message);
    }

    [Fact]
    public void OnboardingSession_Complete_WhenQuestionsArePartiallyAnswered_ShouldSucceed()
    {
        // Arrange
        var session = new OnboardingSession(Guid.NewGuid());
        var q1 = session.AddQuestion("Q1", ProjectPart.Backend, 0);
        session.AddQuestion("Q2", ProjectPart.Frontend, 1);
        q1.Answer("Resp 1");

        // Act
        session.Complete();

        // Assert
        Assert.True(session.IsCompleted);
        Assert.NotNull(session.CompletedAt);
    }

    [Fact]
    public void OnboardingSession_Complete_WhenNoQuestionsAreAnswered_ShouldSucceed()
    {
        // Arrange
        var session = new OnboardingSession(Guid.NewGuid());
        session.AddQuestion("Q1", ProjectPart.Backend, 0);
        session.AddQuestion("Q2", ProjectPart.Frontend, 1);

        // Act
        session.Complete();

        // Assert
        Assert.True(session.IsCompleted);
        Assert.NotNull(session.CompletedAt);
    }

    [Fact]
    public void OnboardingSession_Complete_WhenAlreadyCompleted_ShouldThrowDomainException()
    {
        // Arrange
        var session = new OnboardingSession(Guid.NewGuid());
        var q1 = session.AddQuestion("Q1", ProjectPart.Backend, 0);
        q1.Answer("Resp 1");
        session.Complete();

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => session.Complete());
        Assert.Equal("A sessão de onboarding já foi concluída.", ex.Message);
    }

    [Fact]
    public void OnboardingSession_AddQuestion_WhenSessionAlreadyCompleted_ShouldThrowDomainException()
    {
        // Arrange
        var session = new OnboardingSession(Guid.NewGuid());
        var q1 = session.AddQuestion("Q1", ProjectPart.Backend, 0);
        q1.Answer("Resp 1");
        session.Complete();

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => session.AddQuestion("Q2", ProjectPart.Infra, 1));
        Assert.Equal("Não é possível adicionar perguntas a uma sessão já concluída.", ex.Message);
    }

    [Fact]
    public void Project_CreateOnboardingSession_AfterPreviousSessionCompleted_ShouldSucceed()
    {
        // Arrange
        var project = new Project("Test Project", ProjectScope.Backend, Guid.NewGuid());
        var s1 = project.CreateOnboardingSession();
        var q1 = s1.AddQuestion("Q1", ProjectPart.Backend, 0);
        q1.Answer("Resp 1");
        s1.Complete();

        // Act
        var s2 = project.CreateOnboardingSession();

        // Assert
        Assert.Equal(2, project.OnboardingSessions.Count);
        Assert.Contains(s2, project.OnboardingSessions);
    }
}
