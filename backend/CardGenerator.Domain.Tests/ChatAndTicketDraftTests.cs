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
        var project = new Project("AIDA", ProjectScope.Fullstack);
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
        var draft = chat.AddTicketDraft("  [FEAT] Login JWT  ", "  Conteúdo do ticket  ");

        // Assert
        Assert.Single(chat.TicketDrafts);
        Assert.Contains(draft, chat.TicketDrafts);
        Assert.Equal(chat.Id, draft.ChatId);
        Assert.Equal("[FEAT] Login JWT", draft.Title);
        Assert.Equal("Conteúdo do ticket", draft.Content);
        Assert.False(draft.IsChosen);
    }

    [Fact]
    public void TicketDraft_Creation_WithEmptyChatId_ShouldThrowDomainException()
    {
        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => new TicketDraft(Guid.Empty, "Título", "Conteúdo"));
        Assert.Equal("O ID do chat é obrigatório.", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void TicketDraft_Creation_WithInvalidTitle_ShouldThrowDomainException(string? invalidTitle)
    {
        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => new TicketDraft(Guid.NewGuid(), invalidTitle!, "Conteúdo"));
        Assert.Equal("O título do ticket não pode ser vazio.", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void TicketDraft_Creation_WithInvalidContent_ShouldThrowDomainException(string? invalidContent)
    {
        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => new TicketDraft(Guid.NewGuid(), "Título", invalidContent!));
        Assert.Equal("O conteúdo do ticket não pode ser vazio.", ex.Message);
    }

    [Fact]
    public void TicketDraft_Choose_ShouldSetIsChosenTrueAndTouch()
    {
        // Arrange
        var draft = new TicketDraft(Guid.NewGuid(), "Título", "Conteúdo");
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
        var draft = new TicketDraft(Guid.NewGuid(), "Título", "Conteúdo");
        draft.Choose();
        var afterChooseUpdatedAt = draft.UpdatedAt;

        // Act
        draft.Unchoose();

        // Assert
        Assert.False(draft.IsChosen);
        Assert.True(draft.UpdatedAt >= afterChooseUpdatedAt);
    }

    [Fact]
    public void TicketDraft_MultipleDraftsChosen_InSameChat_ShouldBeAllowed()
    {
        // Arrange
        var chat = new Chat(Guid.NewGuid(), "Demanda com múltiplos tickets");
        var draft1 = chat.AddTicketDraft("Ticket 1", "Conteúdo 1");
        var draft2 = chat.AddTicketDraft("Ticket 2", "Conteúdo 2");

        // Act
        draft1.Choose();
        draft2.Choose();

        // Assert
        Assert.True(draft1.IsChosen);
        Assert.True(draft2.IsChosen);
        Assert.Equal(2, chat.TicketDrafts.Count(d => d.IsChosen));
    }

    [Fact]
    public void TicketDraft_UpdateContent_WithValidData_ShouldUpdateTitleContentAndTouch()
    {
        // Arrange
        var draft = new TicketDraft(Guid.NewGuid(), "Título Antigo", "Conteúdo Antigo");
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
        var draft = new TicketDraft(Guid.NewGuid(), "Título", "Conteúdo");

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
        var draft = new TicketDraft(Guid.NewGuid(), "Título", "Conteúdo");

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => draft.UpdateContent(title, invalidContent!));
        Assert.Equal("O conteúdo do ticket não pode ser vazio.", ex.Message);
    }
}
