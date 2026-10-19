using CardGenerator.Infrastructure.Services;
using Xunit;

namespace CardGenerator.Infrastructure.Tests;

public class Pbkdf2PasswordHasherTests
{
    [Fact]
    public void HashPassword_ShouldProduceNonEmptyHashDifferentFromPassword()
    {
        var hasher = new Pbkdf2PasswordHasher();
        var password = "TempPassword123!";

        var hash = hasher.HashPassword(password);

        Assert.False(string.IsNullOrWhiteSpace(hash));
        Assert.NotEqual(password, hash);
    }

    [Fact]
    public void VerifyPassword_WithCorrectPassword_ShouldReturnTrue()
    {
        var hasher = new Pbkdf2PasswordHasher();
        var password = "CorrectPassword123!";
        var hash = hasher.HashPassword(password);

        var isValid = hasher.VerifyPassword(password, hash);

        Assert.True(isValid);
    }

    [Fact]
    public void VerifyPassword_WithWrongPassword_ShouldReturnFalse()
    {
        var hasher = new Pbkdf2PasswordHasher();
        var password = "CorrectPassword123!";
        var wrongPassword = "WrongPassword123!";
        var hash = hasher.HashPassword(password);

        var isValid = hasher.VerifyPassword(wrongPassword, hash);

        Assert.False(isValid);
    }

    [Fact]
    public void VerifyDummyPassword_ExecutesWithoutError()
    {
        var hasher = new Pbkdf2PasswordHasher();
        var exception = Record.Exception(() => hasher.VerifyDummyPassword("AnyPassword123!"));
        Assert.Null(exception);
    }
}

