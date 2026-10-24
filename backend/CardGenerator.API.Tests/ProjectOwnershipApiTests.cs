using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Enums;
using CardGenerator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CardGenerator.API.Tests;

public class ProjectOwnershipApiTests
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    private record RegisterResponse(string Email, string Password);
    private record LoginResponse(string AccessToken, string RefreshToken);
    private record CreatedProject(Guid Id, string Name);
    private record ListedProject(Guid Id, string Name);

    private static async Task<HttpClient> CreateClientForNewUserAsync(CustomWebApplicationFactory factory, string email)
    {
        using var registerClient = factory.CreateClient();
        registerClient.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");
        var reg = await registerClient.PostAsJsonAsync("/api/auth/register", new { email });
        var regBody = await reg.Content.ReadFromJsonAsync<RegisterResponse>(Json);

        var client = factory.CreateClient();
        var login = await client.PostAsJsonAsync("/api/auth/login", new { email, password = regBody!.Password });
        var loginBody = await login.Content.ReadFromJsonAsync<LoginResponse>(Json);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loginBody!.AccessToken);
        return client;
    }

    private static async Task<CreatedProject> CreateProjectAsync(HttpClient client, string name)
    {
        var response = await client.PostAsJsonAsync("/api/projects", new { name, scope = (int)ProjectScope.Backend });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<CreatedProject>(Json))!;
    }

    private static async Task<List<ListedProject>> ListProjectsAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<List<ListedProject>>("/api/projects", Json))!;

    private static async Task<Guid> InsertUnownedProjectAsync(CustomWebApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var project = new Project("Legado", ProjectScope.Backend, Guid.NewGuid());
        project.CreateOnboardingSession();
        db.Projects.Add(project);
        db.Entry(project).Property(p => p.OwnerId).CurrentValue = null;
        await db.SaveChangesAsync();
        return project.Id;
    }

    [Fact]
    public async Task CreateProject_AssignsCreatorAsOwner_IgnoringOwnerInBody()
    {
        using var factory = new CustomWebApplicationFactory();
        using var alice = await CreateClientForNewUserAsync(factory, "alice@tcc.edu.br");
        using var bob = await CreateClientForNewUserAsync(factory, "bob@tcc.edu.br");

        var response = await alice.PostAsJsonAsync("/api/projects", new
        {
            name = "Do Alice",
            scope = (int)ProjectScope.Backend,
            ownerId = Guid.NewGuid()
        });
        var created = (await response.Content.ReadFromJsonAsync<CreatedProject>(Json))!;

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var aliceUser = await db.Users.SingleAsync(u => u.Email == "alice@tcc.edu.br");
        var stored = await db.Projects.SingleAsync(p => p.Id == created.Id);
        Assert.Equal(aliceUser.Id, stored.OwnerId);
        Assert.Contains(await ListProjectsAsync(alice), p => p.Id == created.Id);
        Assert.Empty(await ListProjectsAsync(bob));
    }

    [Fact]
    public async Task ListProjects_ReturnsOnlyOwnProjects_AndNeverUnowned()
    {
        using var factory = new CustomWebApplicationFactory();
        using var alice = await CreateClientForNewUserAsync(factory, "alice@tcc.edu.br");
        using var bob = await CreateClientForNewUserAsync(factory, "bob@tcc.edu.br");
        var a = await CreateProjectAsync(alice, "Alice 1");
        var b = await CreateProjectAsync(bob, "Bob 1");
        await InsertUnownedProjectAsync(factory);

        var aliceList = await ListProjectsAsync(alice);
        var bobList = await ListProjectsAsync(bob);

        Assert.Equal(new[] { a.Id }, aliceList.Select(p => p.Id));
        Assert.Equal(new[] { b.Id }, bobList.Select(p => p.Id));
    }

    [Fact]
    public async Task OtherUsersProject_AndUnownedProject_BehaveAsNonExistent()
    {
        using var factory = new CustomWebApplicationFactory();
        using var alice = await CreateClientForNewUserAsync(factory, "alice@tcc.edu.br");
        using var bob = await CreateClientForNewUserAsync(factory, "bob@tcc.edu.br");
        var aliceProject = await CreateProjectAsync(alice, "Alice 1");
        var unownedId = await InsertUnownedProjectAsync(factory);
        var missingId = Guid.NewGuid();

        foreach (var id in new[] { aliceProject.Id, unownedId, missingId })
        {
            var update = await bob.PutAsJsonAsync($"/api/projects/{id}", new { name = "Hack", scope = (int)ProjectScope.Frontend });
            var onboarding = await bob.GetAsync($"/api/projects/{id}/onboarding");
            var complete = await bob.PostAsJsonAsync($"/api/projects/{id}/onboarding/complete", new { answers = Array.Empty<object>() });
            var delete = await bob.DeleteAsync($"/api/projects/{id}");

            Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, onboarding.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, complete.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        }

        // Responses for another user's project are identical to a non-existent project
        var foreign = await bob.DeleteAsync($"/api/projects/{aliceProject.Id}");
        var missing = await bob.DeleteAsync($"/api/projects/{missingId}");
        Assert.Equal(
            (await missing.Content.ReadAsStringAsync()).Replace(missingId.ToString(), "X"),
            (await foreign.Content.ReadAsStringAsync()).Replace(aliceProject.Id.ToString(), "X"));

        // Alice's project is untouched
        var aliceList = await ListProjectsAsync(alice);
        Assert.Equal("Alice 1", Assert.Single(aliceList).Name);
    }

    [Fact]
    public async Task Owner_CanUpdateReadOnboardingAndDelete()
    {
        using var factory = new CustomWebApplicationFactory();
        using var alice = await CreateClientForNewUserAsync(factory, "alice@tcc.edu.br");
        var project = await CreateProjectAsync(alice, "Alice 1");

        var update = await alice.PutAsJsonAsync($"/api/projects/{project.Id}", new { name = "Renomeado", scope = (int)ProjectScope.Infra });
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);

        var onboarding = await alice.GetAsync($"/api/projects/{project.Id}/onboarding");
        Assert.Equal(HttpStatusCode.OK, onboarding.StatusCode);

        var complete = await alice.PostAsJsonAsync($"/api/projects/{project.Id}/onboarding/complete", new { answers = Array.Empty<object>() });
        Assert.Equal(HttpStatusCode.OK, complete.StatusCode);

        var delete = await alice.DeleteAsync($"/api/projects/{project.Id}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Empty(await ListProjectsAsync(alice));
    }
}
