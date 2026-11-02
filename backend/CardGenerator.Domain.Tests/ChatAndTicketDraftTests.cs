using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;
using Xunit;

namespace CardGenerator.Domain.Tests;

public class ChatAndTicketDraftTests
{
    [Fact]
    public void Chat_Creation_WithValidParameters_ShouldInitializeCorrectly()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var userInput = "  Criar autenticação JWT  ";

        // Act
        var chat = new Chat(projectId, userInput);

        // Assert
        Assert.NotEqual(Guid.Empty, chat.Id);
        Assert.Equal(projectId, chat.ProjectId);
        Assert.Equal("Criar autenticação JWT", chat.UserInput);
        Assert.True(chat.CreatedAt <= DateTime.UtcNow);
        Assert.True(chat.UpdatedAt <= DateTime.UtcNow);
        Assert.Empty(chat.TicketDrafts);
    }

    [Fact]
    public void Chat_Creation_WithEmptyProjectId_ShouldThrowDomainException()
    {
        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => new Chat(Guid.Empty, "Demanda"));
        Assert.Equal("O ID do projeto é obrigatório.", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Chat_Creation_WithInvalidUserInput_ShouldThrowDomainException(string? invalidInput)
    {
        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => new Chat(Guid.NewGuid(), invalidInput!));
        Assert.Equal("O input do usuário não pode ser vazio.", ex.Message);
    }

    [Fact]
    public void Project_CreateChat_ShouldAddChatToProjectAndTouchProject()
    {
        // Arrange
        var project = new Project("AIDA", ProjectScope.Backend, Guid.NewGuid());
        var initialUpdatedAt = project.UpdatedAt;

        // Act
        var chat = project.CreateChat("Demanda de teste");

        // Assert
        Assert.Single(project.Chats);
        Assert.Contains(chat, project.Chats);
        Assert.Equal(project.Id, chat.ProjectId);
        Assert.True(project.UpdatedAt >= initialUpdatedAt);
    }

    [Fact]
    public void Chat_AddTicketDraft_WithValidParameters_ShouldAddDraftToChat()
    {
        // Arrange
        var chat = new Chat(Guid.NewGuid(), "Demanda");

        // Act
        var draft = chat.AddTicketDraft(1, "  [FEAT] Login JWT  ", "  Conteúdo do ticket  ");

        // Assert
        Assert.Single(chat.TicketDrafts);
        Assert.Contains(draft, chat.TicketDrafts);
        Assert.Equal(chat.Id, draft.ChatId);
        Assert.Equal(1, draft.TicketNumber);
        Assert.Equal("[FEAT] Login JWT", draft.Title);
        Assert.Equal("Conteúdo do ticket", draft.Content);
        Assert.False(draft.IsChosen);
    }

    [Fact]
    public void TicketDraft_Creation_WithEmptyChatId_ShouldThrowDomainException()
    {
        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => new TicketDraft(Guid.Empty, 1, "Título", "Conteúdo"));
        Assert.Equal("O ID do chat é obrigatório.", ex.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void TicketDraft_Creation_WithInvalidTicketNumber_ShouldThrowDomainException(int invalidNumber)
    {
        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => new TicketDraft(Guid.NewGuid(), invalidNumber, "Título", "Conteúdo"));
        Assert.Equal("O número do ticket deve ser maior ou igual a 1.", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void TicketDraft_Creation_WithInvalidTitle_ShouldThrowDomainException(string? invalidTitle)
    {
        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => new TicketDraft(Guid.NewGuid(), 1, invalidTitle!, "Conteúdo"));
        Assert.Equal("O título do ticket não pode ser vazio.", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void TicketDraft_Creation_WithInvalidContent_ShouldThrowDomainException(string? invalidContent)
    {
        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => new TicketDraft(Guid.NewGuid(), 1, "Título", invalidContent!));
        Assert.Equal("O conteúdo do ticket não pode ser vazio.", ex.Message);
    }

    [Fact]
    public void TicketDraft_Choose_ShouldSetIsChosenTrueAndTouch()
    {
        // Arrange
        var draft = new TicketDraft(Guid.NewGuid(), 1, "Título", "Conteúdo");
        var initialUpdatedAt = draft.UpdatedAt;

        // Act
        draft.Choose();

        // Assert
        Assert.True(draft.IsChosen);
        Assert.True(draft.UpdatedAt >= initialUpdatedAt);
    }

    [Fact]
    public void TicketDraft_Unchoose_ShouldSetIsChosenFalseAndTouch()
    {
        // Arrange
        var draft = new TicketDraft(Guid.NewGuid(), 1, "Título", "Conteúdo");
        draft.Choose();
        var afterChooseUpdatedAt = draft.UpdatedAt;

        // Act
        draft.Unchoose();

        // Assert
        Assert.False(draft.IsChosen);
        Assert.True(draft.UpdatedAt >= afterChooseUpdatedAt);
    }

    [Fact]
    public void Chat_SelectTicketDraft_ShouldChooseDraftAndUnchooseOtherDraftWithSameTicketNumber()
    {
        // Arrange
        var chat = new Chat(Guid.NewGuid(), "Demanda");
        var option1 = chat.AddTicketDraft(1, "Opção 1A", "Conteúdo 1A");
        var option2 = chat.AddTicketDraft(1, "Opção 1B", "Conteúdo 1B");

        // Act
        chat.SelectTicketDraft(option1.Id);

        // Assert
        Assert.True(option1.IsChosen);
        Assert.False(option2.IsChosen);

        // Act 2: Select option2 instead
        chat.SelectTicketDraft(option2.Id);

        // Assert 2
        Assert.False(option1.IsChosen);
        Assert.True(option2.IsChosen);
    }

    [Fact]
    public void Chat_SelectTicketDraft_WithDifferentTicketNumbers_ShouldKeepBothChosen()
    {
        // Arrange
        var chat = new Chat(Guid.NewGuid(), "Demanda com múltiplos tickets");
        var ticket1Option1 = chat.AddTicketDraft(1, "Ticket 1A", "Conteúdo 1A");
        var ticket2Option1 = chat.AddTicketDraft(2, "Ticket 2A", "Conteúdo 2A");

        // Act
        chat.SelectTicketDraft(ticket1Option1.Id);
        chat.SelectTicketDraft(ticket2Option1.Id);

        // Assert
        Assert.True(ticket1Option1.IsChosen);
        Assert.True(ticket2Option1.IsChosen);
        Assert.Equal(2, chat.TicketDrafts.Count(d => d.IsChosen));
    }

    [Fact]
    public void TicketDraft_UpdateContent_WithValidData_ShouldUpdateTitleContentAndTouch()
    {
        // Arrange
        var draft = new TicketDraft(Guid.NewGuid(), 1, "Título Antigo", "Conteúdo Antigo");
        var initialUpdatedAt = draft.UpdatedAt;

        // Act
        draft.UpdateContent("  Título Novo  ", "  Conteúdo Novo  ");

        // Assert
        Assert.Equal("Título Novo", draft.Title);
        Assert.Equal("Conteúdo Novo", draft.Content);
        Assert.True(draft.UpdatedAt >= initialUpdatedAt);
    }

    [Theory]
    [InlineData("", "Conteúdo Válido")]
    [InlineData("   ", "Conteúdo Válido")]
    [InlineData(null, "Conteúdo Válido")]
    public void TicketDraft_UpdateContent_WithInvalidTitle_ShouldThrowDomainException(string? invalidTitle, string content)
    {
        // Arrange
        var draft = new TicketDraft(Guid.NewGuid(), 1, "Título", "Conteúdo");

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => draft.UpdateContent(invalidTitle!, content));
        Assert.Equal("O título do ticket não pode ser vazio.", ex.Message);
    }

    [Theory]
    [InlineData("Título Válido", "")]
    [InlineData("Título Válido", "   ")]
    [InlineData("Título Válido", null)]
    public void TicketDraft_UpdateContent_WithInvalidContent_ShouldThrowDomainException(string title, string? invalidContent)
    {
        // Arrange
        var draft = new TicketDraft(Guid.NewGuid(), 1, "Título", "Conteúdo");

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => draft.UpdateContent(title, invalidContent!));
        Assert.Equal("O conteúdo do ticket não pode ser vazio.", ex.Message);
    }

    [Fact]
    public void Chat_IsPending_ShouldBeTrueWhenNoDrafts_AndFalseWhenDraftsExist()
    {
        var chat = new Chat(Guid.NewGuid(), "Demanda");
        Assert.True(chat.IsPending);

        chat.AddTicketDraft(1, "Draft 1", "Content 1");
        Assert.False(chat.IsPending);
    }

    [Fact]
    public void Chat_AnswerGrillMeQuestion_ShouldRegisterAnswerAndTouch()
    {
        var chat = new Chat(Guid.NewGuid(), "Demanda");
        var q = chat.AddGrillMeQuestion("Pergunta?");
        var beforeAnswerUpdatedAt = chat.UpdatedAt;

        chat.AnswerGrillMeQuestion(q.Id, "Resposta fornecida");

        Assert.True(q.IsAnswered);
        Assert.Equal("Resposta fornecida", q.Answer);
        Assert.True(chat.UpdatedAt >= beforeAnswerUpdatedAt);
    }

    [Fact]
    public void Chat_AnswerGrillMeQuestion_ShouldThrowDomainException_WhenQuestionNotFound()
    {
        var chat = new Chat(Guid.NewGuid(), "Demanda");
        var ex = Assert.Throws<DomainException>(() => chat.AnswerGrillMeQuestion(Guid.NewGuid(), "Resposta"));
        Assert.Equal("Pergunta do Grill Me não encontrada neste chat.", ex.Message);
    }

    [Fact]
    public void Chat_DiscardUnansweredGrillMeQuestions_ShouldRemoveOnlyUnansweredQuestionsAndTouch()
    {
        var chat = new Chat(Guid.NewGuid(), "Demanda");
        var q1 = chat.AddGrillMeQuestion("Pergunta 1?");
        var q2 = chat.AddGrillMeQuestion("Pergunta 2?");
        var q3 = chat.AddGrillMeQuestion("Pergunta 3?");

        chat.AnswerGrillMeQuestion(q2.Id, "Resposta da P2");
        var beforeDiscard = chat.UpdatedAt;

        chat.DiscardUnansweredGrillMeQuestions();

        Assert.Single(chat.GrillMeQuestions);
        Assert.Contains(q2, chat.GrillMeQuestions);
        Assert.DoesNotContain(q1, chat.GrillMeQuestions);
        Assert.DoesNotContain(q3, chat.GrillMeQuestions);
        Assert.True(chat.UpdatedAt >= beforeDiscard);
    }

    [Fact]
    public void Chat_AnswerGrillMeQuestion_ShouldThrowChatAlreadyConcludedException_WhenNotPending()
    {
        var chat = new Chat(Guid.NewGuid(), "Demanda");
        var q = chat.AddGrillMeQuestion("Pergunta?");
        chat.AddTicketDraft(1, "Draft", "Conteúdo"); // chat is now concluded

        var ex = Assert.Throws<ChatAlreadyConcludedException>(() =>
            chat.AnswerGrillMeQuestion(q.Id, "Resposta"));
        Assert.Equal("Este chat já teve os tickets gerados.", ex.Message);
    }

    [Fact]
    public void Chat_DiscardUnansweredGrillMeQuestions_ShouldThrowChatAlreadyConcludedException_WhenNotPending()
    {
        var chat = new Chat(Guid.NewGuid(), "Demanda");
        chat.AddGrillMeQuestion("Pergunta?");
        chat.AddTicketDraft(1, "Draft", "Conteúdo"); // chat is now concluded

        var ex = Assert.Throws<ChatAlreadyConcludedException>(() =>
            chat.DiscardUnansweredGrillMeQuestions());
        Assert.Equal("Este chat já teve os tickets gerados.", ex.Message);
    }

    [Fact]
    public void Chat_SelectTicketDraft_WithUpdatedTitleAndContent_ShouldUpdateDraftAndChoose()
    {
        // Arrange
        var chat = new Chat(Guid.NewGuid(), "Demanda");
        var option1 = chat.AddTicketDraft(1, "Opção 1A", "Conteúdo 1A");
        var option2 = chat.AddTicketDraft(1, "Opção 1B", "Conteúdo 1B");

        // Act
        chat.SelectTicketDraft(option1.Id, "Novo Título 1A", "Novo Conteúdo 1A");

        // Assert
        Assert.True(option1.IsChosen);
        Assert.False(option2.IsChosen);
        Assert.Equal("Novo Título 1A", option1.Title);
        Assert.Equal("Novo Conteúdo 1A", option1.Content);
    }

    [Theory]
    [InlineData("", "Conteúdo Válido")]
    [InlineData("   ", "Conteúdo Válido")]
    public void Chat_SelectTicketDraft_WithInvalidTitle_ShouldThrowDomainException(string invalidTitle, string content)
    {
        // Arrange
        var chat = new Chat(Guid.NewGuid(), "Demanda");
        var draft = chat.AddTicketDraft(1, "Título Original", "Conteúdo Original");

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() =>
            chat.SelectTicketDraft(draft.Id, invalidTitle, content));
        Assert.Equal("O título do ticket não pode ser vazio.", ex.Message);
    }

    [Theory]
    [InlineData("Título Válido", "")]
    [InlineData("Título Válido", "   ")]
    public void Chat_SelectTicketDraft_WithInvalidContent_ShouldThrowDomainException(string title, string invalidContent)
    {
        // Arrange
        var chat = new Chat(Guid.NewGuid(), "Demanda");
        var draft = chat.AddTicketDraft(1, "Título Original", "Conteúdo Original");

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() =>
            chat.SelectTicketDraft(draft.Id, title, invalidContent));
        Assert.Equal("O conteúdo do ticket não pode ser vazio.", ex.Message);
    }
}
