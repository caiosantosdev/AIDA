using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;
using Xunit;

namespace CardGenerator.Domain.Tests;

public class ProjectTests
{
    [Fact]
    public void Project_Creation_WithValidParameters_ShouldInitializeCorrectly()
    {
        // Arrange
        var name = "  AIDA Platform  ";
        var scope = ProjectScope.Backend;

        // Act
        var project = new Project(name, scope, Guid.NewGuid());

        // Assert
        Assert.NotEqual(Guid.Empty, project.Id);
        Assert.Equal("AIDA Platform", project.Name);
        Assert.Equal(ProjectScope.Backend, project.Scope);
        Assert.True(project.CreatedAt <= DateTime.UtcNow);
        Assert.True(project.UpdatedAt <= DateTime.UtcNow);
        Assert.Empty(project.OnboardingSessions);
        Assert.Empty(project.Chats);
    }

    [Fact]
    public void Project_Creation_WithOwner_ShouldAssignOwnerId()
    {
        var ownerId = Guid.NewGuid();

        var project = new Project("AIDA", ProjectScope.Backend, ownerId);

        Assert.Equal(ownerId, project.OwnerId);
    }

    [Fact]
    public void Project_Creation_WithEmptyOwner_ShouldThrowDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new Project("AIDA", ProjectScope.Backend, Guid.Empty));
        Assert.Equal("O projeto precisa ter um dono.", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Project_Creation_WithInvalidName_ShouldThrowDomainException(string? invalidName)
    {
        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => new Project(invalidName!, ProjectScope.Backend, Guid.NewGuid()));
        Assert.Equal("O nome do projeto não pode ser vazio.", ex.Message);
    }

    [Fact]
    public void Project_UpdateName_WithValidName_ShouldUpdateNameAndRefreshUpdatedAt()
    {
        // Arrange
        var project = new Project("Original Name", ProjectScope.Frontend, Guid.NewGuid());
        var initialUpdatedAt = project.UpdatedAt;

        // Act
        project.UpdateName("Updated Name");

        // Assert
        Assert.Equal("Updated Name", project.Name);
        Assert.True(project.UpdatedAt >= initialUpdatedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Project_UpdateName_WithInvalidName_ShouldThrowDomainException(string? invalidName)
    {
        // Arrange
        var project = new Project("Valid Name", ProjectScope.Frontend, Guid.NewGuid());

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => project.UpdateName(invalidName!));
        Assert.Equal("O nome do projeto não pode ser vazio.", ex.Message);
    }

    [Fact]
    public void Project_UpdateScope_ShouldUpdateScopeAndRefreshUpdatedAt()
    {
        // Arrange
        var project = new Project("Project Alpha", ProjectScope.Backend, Guid.NewGuid());
        var initialUpdatedAt = project.UpdatedAt;

        // Act
        project.UpdateScope(ProjectScope.Infra);

        // Assert
        Assert.Equal(ProjectScope.Infra, project.Scope);
        Assert.True(project.UpdatedAt >= initialUpdatedAt);
    }

    [Fact]
    public void Project_CreationAndScopeUpdate_WithInfraScope_ShouldSetScopeCorrectly()
    {
        // Arrange & Act
        var project = new Project("Infra Project", ProjectScope.Infra, Guid.NewGuid());

        // Assert
        Assert.Equal(ProjectScope.Infra, project.Scope);

        // Act 2
        project.UpdateScope(ProjectScope.Backend);
        Assert.Equal(ProjectScope.Backend, project.Scope);

        project.UpdateScope(ProjectScope.Infra);
        Assert.Equal(ProjectScope.Infra, project.Scope);
    }

    [Fact]
    public void Project_Creation_WithDescription_ShouldTrimAndAssign()
    {
        var project = new Project("Sistema AIDA", ProjectScope.Backend, Guid.NewGuid(), "  Visão geral da plataforma  ");

        Assert.Equal("Visão geral da plataforma", project.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Project_Creation_WithNullOrWhitespaceDescription_ShouldSetNull(string? description)
    {
        var project = new Project("Sistema AIDA", ProjectScope.Backend, Guid.NewGuid(), description);

        Assert.Null(project.Description);
    }

    [Fact]
    public void Project_UpdateDescription_ShouldUpdateAndRefreshUpdatedAt()
    {
        var project = new Project("Sistema AIDA", ProjectScope.Backend, Guid.NewGuid());
        var initialUpdatedAt = project.UpdatedAt;

        project.UpdateDescription(" Nova descrição ");

        Assert.Equal("Nova descrição", project.Description);
        Assert.True(project.UpdatedAt >= initialUpdatedAt);

        project.UpdateDescription("   ");
        Assert.Null(project.Description);
    }
}
