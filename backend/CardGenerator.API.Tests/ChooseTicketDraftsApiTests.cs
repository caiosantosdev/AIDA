using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Enums;
using CardGenerator.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CardGenerator.API.Tests;

public class ChooseTicketDraftsApiTests
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };
    private record RegisterResponse(string Email, string Password);
    private record LoginResponse(string AccessToken, string RefreshToken);
    private record ChatTicketsDto(Guid Id, Guid ProjectId, string UserInput, bool IsAllChosen, List<TicketDraftDto> Drafts, List<TicketDraftDto> ChosenTickets);
    private record TicketDraftDto(Guid Id, int TicketNumber, string Title, string Content, bool IsChosen);

    [Fact]
    public async Task ChooseDrafts_WithEditedTitleAndContent_ShouldUpdateDraftAndPersist()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        // 1. Register & login
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");
        var reg = await client.PostAsJsonAsync("/api/auth/register", new { email = "po@test.com" });
        var regBody = await reg.Content.ReadFromJsonAsync<RegisterResponse>(Json);

        var login = await client.PostAsJsonAsync("/api/auth/login", new { email = "po@test.com", password = regBody!.Password });
        var loginBody = await login.Content.ReadFromJsonAsync<LoginResponse>(Json);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loginBody!.AccessToken);

        // 2. Create project and chat with drafts in database
        Guid chatId;
        Guid draftId;
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var user = db.Users.First(u => u.Email == "po@test.com");
            var project = new Project("Projeto Teste", ProjectScope.Backend, user.Id);
            db.Projects.Add(project);
            await db.SaveChangesAsync();

            var chat = project.CreateChat("Minha demanda");
            var draft = chat.AddTicketDraft(1, "Título Original", "Conteúdo Original");
            db.Chats.Add(chat);
            await db.SaveChangesAsync();

            chatId = chat.Id;
            draftId = draft.Id;
        }

        // 3. PUT /api/chats/{chatId}/ticket-drafts/choose with edited content
        var payload = new
        {
            chosenDrafts = new[]
            {
                new { draftId, title = "Título Customizado", content = "Conteúdo Customizado" }
            }
        };

        var response = await client.PutAsJsonAsync($"/api/chats/{chatId}/ticket-drafts/choose", payload);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<ChatTicketsDto>(Json);
        Assert.NotNull(result);
        Assert.True(result.IsAllChosen);
        var chosen = Assert.Single(result.ChosenTickets);
        Assert.Equal(draftId, chosen.Id);
        Assert.Equal("Título Customizado", chosen.Title);
        Assert.Equal("Conteúdo Customizado", chosen.Content);

        // 4. Verify GET /api/chats/{chatId}/tickets returns the updated content
        var getResponse = await client.GetAsync($"/api/chats/{chatId}/tickets");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var getResult = await getResponse.Content.ReadFromJsonAsync<ChatTicketsDto>(Json);
        Assert.NotNull(getResult);
        var persisted = Assert.Single(getResult.ChosenTickets);
        Assert.Equal("Título Customizado", persisted.Title);
        Assert.Equal("Conteúdo Customizado", persisted.Content);
    }
}

