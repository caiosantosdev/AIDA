using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CardGenerator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CardGenerator.API.Tests;

public class AuthRegisterTests
{
    private record RegisterResponse(string Email, string Password);

    [Fact]
    public async Task Register_WithValidKeyAndEmail_ShouldReturn201WithNormalizedEmailAndTemporaryPassword()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        var payload = new { email = "  Evaluator.User@domain.com  " };

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/register", payload);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<RegisterResponse>(new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(body);
        Assert.Equal("evaluator.user@domain.com", body.Email);
        Assert.Equal(16, body.Password.Length);

        // Verify stored user in Db has password hash and not plain password
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == "evaluator.user@domain.com");

        Assert.NotNull(user);
        Assert.NotEqual(body.Password, user.PasswordHash);
        Assert.True(user.PasswordHash.Length > 20);
    }

    [Fact]
    public async Task Register_WithWrongRegistrationKey_ShouldReturn401()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "wrong-key-456");

        var payload = new { email = "test@domain.com" };

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/register", payload);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithMissingRegistrationKeyHeader_ShouldReturn401()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();
        // No header added

        var payload = new { email = "test@domain.com" };

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/register", payload);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_WhenRegistrationKeyUnconfigured_ShouldReturn404()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory { RegistrationKey = null };
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "any-key");

        var payload = new { email = "test@domain.com" };

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/register", payload);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-an-email")]
    [InlineData("@missinguser.com")]
    public async Task Register_WithInvalidEmail_ShouldReturn400(string invalidEmail)
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        var payload = new { email = invalidEmail };

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/register", payload);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithDuplicateEmailDifferentCasing_ShouldReturn409()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        // 1st registration
        var firstResponse = await client.PostAsJsonAsync("/api/auth/register", new { email = "evaluator@domain.com" });
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        // 2nd registration with different casing and spaces
        var secondResponse = await client.PostAsJsonAsync("/api/auth/register", new { email = "  EVALUATOR@DOMAIN.COM  " });

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }
}

