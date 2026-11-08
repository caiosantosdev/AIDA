using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CardGenerator.Domain.Entities;
using CardGenerator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CardGenerator.API.Tests;

public class AuthSignupTests
{
    private const string PublicRegistrationKey = "public-registration";

    private record SignupResponse(string AccessToken, string RefreshToken);

    private static async Task SetFlagAsync(CustomWebApplicationFactory factory, string key, bool isEnabled)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.FeatureFlags.Add(new FeatureFlag(key, isEnabled));
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task Signup_WithFlagOpenAndValidData_ShouldReturn201WithTokensAndPersistUser()
    {
        using var factory = new CustomWebApplicationFactory();
        await SetFlagAsync(factory, PublicRegistrationKey, true);
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/signup", new
        {
            email = "  New.User@domain.com  ",
            password = "senha1234"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<SignupResponse>(new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(body.RefreshToken));

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == "new.user@domain.com");
        Assert.NotNull(user);
        Assert.NotEqual("senha1234", user.PasswordHash);
    }

    [Fact]
    public async Task Signup_ThenLoginWithSameCredentials_ShouldReturn200()
    {
        using var factory = new CustomWebApplicationFactory();
        await SetFlagAsync(factory, PublicRegistrationKey, true);
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/api/auth/signup", new { email = "a@b.com", password = "senha1234" });
        var login = await client.PostAsJsonAsync("/api/auth/login", new { email = "a@b.com", password = "senha1234" });

        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    [Fact]
    public async Task Signup_WithFlagClosed_ShouldReturn403AndNotCreateUser()
    {
        using var factory = new CustomWebApplicationFactory();
        await SetFlagAsync(factory, PublicRegistrationKey, false);
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/signup", new { email = "a@b.com", password = "senha1234" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Empty(await db.Users.ToListAsync());
    }

    [Fact]
    public async Task Signup_WithFlagMissing_ShouldReturn403()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/signup", new { email = "a@b.com", password = "senha1234" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData("curta1")]
    [InlineData("somenteletras")]
    [InlineData("12345678")]
    [InlineData("")]
    public async Task Signup_WithWeakPassword_ShouldReturn400(string password)
    {
        using var factory = new CustomWebApplicationFactory();
        await SetFlagAsync(factory, PublicRegistrationKey, true);
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/signup", new { email = "a@b.com", password });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Signup_WithInvalidEmail_ShouldReturn400()
    {
        using var factory = new CustomWebApplicationFactory();
        await SetFlagAsync(factory, PublicRegistrationKey, true);
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/signup", new { email = "not-an-email", password = "senha1234" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Signup_WithExistingEmail_ShouldReturn409()
    {
        using var factory = new CustomWebApplicationFactory();
        await SetFlagAsync(factory, PublicRegistrationKey, true);
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/api/auth/signup", new { email = "a@b.com", password = "senha1234" });
        var second = await client.PostAsJsonAsync("/api/auth/signup", new { email = "A@B.com", password = "outrasenha1" });

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task AdminRegister_WithFlagClosed_ShouldStillReturn201()
    {
        using var factory = new CustomWebApplicationFactory();
        await SetFlagAsync(factory, PublicRegistrationKey, false);
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");

        var response = await client.PostAsJsonAsync("/api/auth/register", new { email = "admin.created@domain.com" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
