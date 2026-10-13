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
        var scope = ProjectScope.Fullstack;

        // Act
        var project = new Project(name, scope);

        // Assert
        Assert.NotEqual(Guid.Empty, project.Id);
        Assert.Equal("AIDA Platform", project.Name);
        Assert.Equal(ProjectScope.Fullstack, project.Scope);
        Assert.True(project.CreatedAt <= DateTime.UtcNow);
        Assert.True(project.UpdatedAt <= DateTime.UtcNow);
        Assert.Empty(project.OnboardingSessions);
        Assert.Empty(project.Chats);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Project_Creation_WithInvalidName_ShouldThrowDomainException(string? invalidName)
    {
        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => new Project(invalidName!, ProjectScope.Backend));
        Assert.Equal("O nome do projeto não pode ser vazio.", ex.Message);
    }

    [Fact]
    public void Project_UpdateName_WithValidName_ShouldUpdateNameAndRefreshUpdatedAt()
    {
        // Arrange
        var project = new Project("Original Name", ProjectScope.Frontend);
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
        var project = new Project("Valid Name", ProjectScope.Mobile);

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => project.UpdateName(invalidName!));
        Assert.Equal("O nome do projeto não pode ser vazio.", ex.Message);
    }

    [Fact]
    public void Project_UpdateScope_ShouldUpdateScopeAndRefreshUpdatedAt()
    {
        // Arrange
        var project = new Project("Project Alpha", ProjectScope.Backend);
        var initialUpdatedAt = project.UpdatedAt;

        // Act
        project.UpdateScope(ProjectScope.Fullstack);

        // Assert
        Assert.Equal(ProjectScope.Fullstack, project.Scope);
        Assert.True(project.UpdatedAt >= initialUpdatedAt);
    }

    [Fact]
    public void Project_CreationAndScopeUpdate_WithInfraScope_ShouldSetScopeCorrectly()
    {
        // Arrange & Act
        var project = new Project("Infra Project", ProjectScope.Infra);

        // Assert
        Assert.Equal(ProjectScope.Infra, project.Scope);

        // Act 2
        project.UpdateScope(ProjectScope.Backend);
        Assert.Equal(ProjectScope.Backend, project.Scope);

        project.UpdateScope(ProjectScope.Infra);
        Assert.Equal(ProjectScope.Infra, project.Scope);
    }
}
