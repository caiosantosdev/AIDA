using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Exceptions;
using Xunit;

namespace CardGenerator.Domain.Tests;

public class UserTests
{
    [Fact]
    public void User_Creation_WithValidParameters_ShouldNormalizeEmailAndSetProperties()
    {
        // Arrange
        var rawEmail = "  Evaluator.User@Example.COM  ";
        var passwordHash = "hashed_pw_123";

        // Act
        var user = new User(rawEmail, passwordHash);

        // Assert
        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal("evaluator.user@example.com", user.Email);
        Assert.Equal("hashed_pw_123", user.PasswordHash);
        Assert.True(user.CreatedAt <= DateTime.UtcNow);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void User_Creation_WithEmptyEmail_ShouldThrowValidationException(string? invalidEmail)
    {
        var ex = Assert.Throws<ValidationException>(() => new User(invalidEmail!, "hash123"));
        Assert.Contains("e-mail", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("plainaddress")]
    [InlineData("missingatsign.com")]
    [InlineData("missingdot@com")]
    [InlineData("@missinguser.com")]
    [InlineData("user@.com")]
    public void User_Creation_WithInvalidEmailFormat_ShouldThrowValidationException(string invalidEmail)
    {
        var ex = Assert.Throws<ValidationException>(() => new User(invalidEmail, "hash123"));
        Assert.Contains("e-mail", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void User_Creation_WithEmptyPasswordHash_ShouldThrowValidationException(string? invalidHash)
    {
        var ex = Assert.Throws<ValidationException>(() => new User("user@test.com", invalidHash!));
        Assert.Contains("senha", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
}

