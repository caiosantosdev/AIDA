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

public class OwnershipPropagationApiTests
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    private record RegisterResponse(string Email, string Password);
    private record LoginResponse(string AccessToken, string RefreshToken);
    private record CreatedProject(Guid Id, string Name, ProjectScope Scope, Guid OnboardingSessionId);
    private record OnboardingSessionDto(Guid Id, Guid ProjectId, bool IsCompleted, DateTime? CompletedAt, List<OnboardingQuestionDto> Questions);
    private record OnboardingQuestionDto(Guid Id, string QuestionText, string? AnswerText, string ProjectPart, int Order);
    private record ProcessCardResult(Guid ChatId, List<GrillMeQuestionDto> Questions);
    private record GrillMeQuestionDto(Guid Id, string Text, string? Reason, string? SuggestedAnswer, int Order);
    private record ConcludeGrillMeResult(string Status, int CurrentRound, int MaxRounds, List<GrillMeQuestionDto>? Questions, ChatTicketsDto? Tickets);
    private record ChatTicketsDto(Guid Id, Guid ProjectId, string UserInput, bool IsAllChosen, List<TicketDraftDto> Drafts, List<TicketDraftDto> ChosenTickets);
    private record TicketDraftDto(Guid Id, int TicketNumber, string Title, string Content, bool IsChosen);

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

    private static async Task<CreatedProject> CreateProjectAndCompleteOnboardingAsync(HttpClient client, string name)
    {
        var response = await client.PostAsJsonAsync("/api/projects", new { name, scope = (int)ProjectScope.Backend });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<CreatedProject>(Json))!;

        var getOnboarding = await client.GetAsync($"/api/projects/{created.Id}/onboarding");
        var session = (await getOnboarding.Content.ReadFromJsonAsync<OnboardingSessionDto>(Json))!;

        var answers = session.Questions.Select(q => new { questionId = q.Id, answerText = "Resposta válida" }).ToList();
        var complete = await client.PostAsJsonAsync($"/api/projects/{created.Id}/onboarding/complete", new { answers });
        Assert.Equal(HttpStatusCode.OK, complete.StatusCode);

        return created;
    }

    private static async Task<(Guid ProjectId, Guid SessionId, Guid QuestionId, Guid ChatId)> InsertUnownedProjectWithChatAsync(CustomWebApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var project = new Project("Legado", ProjectScope.Backend, Guid.NewGuid());
        var session = project.CreateOnboardingSession();
        var q = session.AddQuestion("Questão Legada", ProjectPart.Backend, 1);
        q.Answer("Resp");
        session.Complete();
        var chat = project.CreateChat("Demanda Legada");
        chat.AddGrillMeQuestion("Pergunta?", "Motivo", "Sugestão");
        chat.AddTicketDraft(1, "Draft Legado", "Conteúdo");

        db.Projects.Add(project);
        db.Entry(project).Property(p => p.OwnerId).CurrentValue = null;
        await db.SaveChangesAsync();

        return (project.Id, session.Id, q.Id, chat.Id);
    }

    [Fact]
    public async Task ProcessCard_WhenProjectIdBelongsToAnotherUserOrUnowned_Returns404()
    {
        using var factory = new CustomWebApplicationFactory();
        using var alice = await CreateClientForNewUserAsync(factory, "alice@tcc.edu.br");
        using var bob = await CreateClientForNewUserAsync(factory, "bob@tcc.edu.br");

        var aliceProject = await CreateProjectAndCompleteOnboardingAsync(alice, "Projeto Alice");
        var (unownedProjectId, _, _, _) = await InsertUnownedProjectWithChatAsync(factory);
        var missingId = Guid.NewGuid();

        // 1. Foreign project ID requested by Bob
        var foreignRes = await bob.PostAsJsonAsync("/api/cards/process", new
        {
            projectId = aliceProject.Id,
            userInput = "Nova demanda"
        });
        Assert.Equal(HttpStatusCode.NotFound, foreignRes.StatusCode);

        // 2. Unowned project ID requested by Alice
        var unownedRes = await alice.PostAsJsonAsync("/api/cards/process", new
        {
            projectId = unownedProjectId,
            userInput = "Nova demanda"
        });
        Assert.Equal(HttpStatusCode.NotFound, unownedRes.StatusCode);

        // 3. Non-existent project ID
        var missingRes = await alice.PostAsJsonAsync("/api/cards/process", new
        {
            projectId = missingId,
            userInput = "Nova demanda"
        });
        Assert.Equal(HttpStatusCode.NotFound, missingRes.StatusCode);

        // Response shape parity: foreign behaves as non-existent
        var missingBody = await missingRes.Content.ReadAsStringAsync();
        var foreignBody = await foreignRes.Content.ReadAsStringAsync();
        Assert.Equal(
            missingBody.Replace(missingId.ToString(), "X"),
            foreignBody.Replace(aliceProject.Id.ToString(), "X"));

        // 4. Owner Alice creates chat successfully
        var ownerRes = await alice.PostAsJsonAsync("/api/cards/process", new
        {
            projectId = aliceProject.Id,
            userInput = "Nova demanda válida"
        });
        Assert.Equal(HttpStatusCode.OK, ownerRes.StatusCode);
        var processResult = await ownerRes.Content.ReadFromJsonAsync<ProcessCardResult>(Json);
        Assert.NotNull(processResult);
        Assert.NotEqual(Guid.Empty, processResult.ChatId);
    }

    [Fact]
    public async Task UpdateOnboardingQuestion_WhenQuestionBelongsToAnotherUserOrUnowned_Returns404()
    {
        using var factory = new CustomWebApplicationFactory();
        using var alice = await CreateClientForNewUserAsync(factory, "alice@tcc.edu.br");
        using var bob = await CreateClientForNewUserAsync(factory, "bob@tcc.edu.br");

        var aliceProject = await CreateProjectAndCompleteOnboardingAsync(alice, "Projeto Alice");
        var getOnboarding = await alice.GetAsync($"/api/projects/{aliceProject.Id}/onboarding");
        var session = (await getOnboarding.Content.ReadFromJsonAsync<OnboardingSessionDto>(Json))!;
        var aliceQuestionId = session.Questions[0].Id;

        var (_, _, unownedQuestionId, _) = await InsertUnownedProjectWithChatAsync(factory);
        var missingId = Guid.NewGuid();

        // 1. Foreign question ID requested by Bob
        var foreignRes = await bob.PutAsJsonAsync($"/api/onboarding-questions/{aliceQuestionId}", new { answerText = "Hack" });
        Assert.Equal(HttpStatusCode.NotFound, foreignRes.StatusCode);

        // 2. Unowned question ID requested by Alice
        var unownedRes = await alice.PutAsJsonAsync($"/api/onboarding-questions/{unownedQuestionId}", new { answerText = "Hack" });
        Assert.Equal(HttpStatusCode.NotFound, unownedRes.StatusCode);

        // 3. Non-existent question ID
        var missingRes = await alice.PutAsJsonAsync($"/api/onboarding-questions/{missingId}", new { answerText = "Hack" });
        Assert.Equal(HttpStatusCode.NotFound, missingRes.StatusCode);

        // Response shape parity
        var missingBody = await missingRes.Content.ReadAsStringAsync();
        var foreignBody = await foreignRes.Content.ReadAsStringAsync();
        Assert.Equal(
            missingBody.Replace(missingId.ToString(), "X"),
            foreignBody.Replace(aliceQuestionId.ToString(), "X"));

        // 4. Owner Alice updates question successfully
        var ownerRes = await alice.PutAsJsonAsync($"/api/onboarding-questions/{aliceQuestionId}", new { answerText = "Nova Resposta" });
        Assert.Equal(HttpStatusCode.OK, ownerRes.StatusCode);
        var updated = await ownerRes.Content.ReadFromJsonAsync<OnboardingQuestionDto>(Json);
        Assert.Equal("Nova Resposta", updated!.AnswerText);
    }

    [Fact]
    public async Task ChatRoutes_WhenChatBelongsToAnotherUserOrUnowned_AllReturn404()
    {
        using var factory = new CustomWebApplicationFactory();
        using var alice = await CreateClientForNewUserAsync(factory, "alice@tcc.edu.br");
        using var bob = await CreateClientForNewUserAsync(factory, "bob@tcc.edu.br");

        var aliceProject = await CreateProjectAndCompleteOnboardingAsync(alice, "Projeto Alice");
        var processRes = await alice.PostAsJsonAsync("/api/cards/process", new
        {
            projectId = aliceProject.Id,
            userInput = "Demanda para criar chat"
        });
        var processResult = (await processRes.Content.ReadFromJsonAsync<ProcessCardResult>(Json))!;
        var aliceChatId = processResult.ChatId;

        var (_, _, _, unownedChatId) = await InsertUnownedProjectWithChatAsync(factory);
        var missingId = Guid.NewGuid();

        foreach (var chatId in new[] { aliceChatId, unownedChatId, missingId })
        {
            // Client to use: Bob for aliceChatId, Alice for unowned and missing
            var client = chatId == aliceChatId ? bob : alice;

            // Route 1: GET /api/chats/{id}/tickets
            var ticketsRes = await client.GetAsync($"/api/chats/{chatId}/tickets");
            Assert.Equal(HttpStatusCode.NotFound, ticketsRes.StatusCode);

            // Route 2: GET /api/chats/{id}/grill-me
            var grillMeRes = await client.GetAsync($"/api/chats/{chatId}/grill-me");
            Assert.Equal(HttpStatusCode.NotFound, grillMeRes.StatusCode);

            // Route 3: POST /api/chats/{id}/grill-me-concluded
            var concludeRes = await client.PostAsJsonAsync($"/api/chats/{chatId}/grill-me-concluded", new
            {
                answers = Array.Empty<object>()
            });
            Assert.Equal(HttpStatusCode.NotFound, concludeRes.StatusCode);

            // Route 4: PUT /api/chats/{id}/ticket-drafts/choose
            var chooseRes = await client.PutAsJsonAsync($"/api/chats/{chatId}/ticket-drafts/choose", new
            {
                chosenDraftIds = new[] { Guid.NewGuid() }
            });
            Assert.Equal(HttpStatusCode.NotFound, chooseRes.StatusCode);
        }

        // Response shape parity: foreign chat returns identical 404 message template
        var missingTickets = await alice.GetAsync($"/api/chats/{missingId}/tickets");
        var foreignTickets = await bob.GetAsync($"/api/chats/{aliceChatId}/tickets");
        Assert.Equal(
            (await missingTickets.Content.ReadAsStringAsync()).Replace(missingId.ToString(), "X"),
            (await foreignTickets.Content.ReadAsStringAsync()).Replace(aliceChatId.ToString(), "X"));

        // Owner Alice can operate normally on all 4 routes
        // 1. GET grill-me
        var aliceGrillMe = await alice.GetAsync($"/api/chats/{aliceChatId}/grill-me");
        Assert.Equal(HttpStatusCode.OK, aliceGrillMe.StatusCode);

        // 2. POST grill-me-concluded
        var aliceConclude = await alice.PostAsJsonAsync($"/api/chats/{aliceChatId}/grill-me-concluded", new
        {
            answers = Array.Empty<object>()
        });
        Assert.Equal(HttpStatusCode.OK, aliceConclude.StatusCode);
        var concludeBody = (await aliceConclude.Content.ReadFromJsonAsync<ConcludeGrillMeResult>(Json))!;
        Assert.Equal("Completed", concludeBody.Status);
        var ticketsBody = concludeBody.Tickets!;
        Assert.NotEmpty(ticketsBody.Drafts);
        var draftToChoose = ticketsBody.Drafts[0].Id;

        // 3. GET tickets
        var aliceTickets = await alice.GetAsync($"/api/chats/{aliceChatId}/tickets");
        Assert.Equal(HttpStatusCode.OK, aliceTickets.StatusCode);

        // 4. PUT choose drafts
        var aliceChoose = await alice.PutAsJsonAsync($"/api/chats/{aliceChatId}/ticket-drafts/choose", new
        {
            chosenDraftIds = new[] { draftToChoose }
        });
        Assert.Equal(HttpStatusCode.OK, aliceChoose.StatusCode);
        var chosenResult = await aliceChoose.Content.ReadFromJsonAsync<ChatTicketsDto>(Json);
        Assert.Contains(chosenResult!.ChosenTickets, d => d.Id == draftToChoose);
    }
}
