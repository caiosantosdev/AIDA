using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Services;
using Xunit;
using CardGenerator.Application.Handlers.SelectTicketDrafts;
using CardGenerator.Application.Commands.SelectTicketDrafts;
using CardGenerator.Application.Handlers.GetChatTickets;
using CardGenerator.Application.Queries.GetChatTickets;
using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace CardGenerator.Infrastructure.Tests;

public class ChatTests
{
    [Fact]
    public async Task SelectTicketDrafts_ShouldEnforceOnlyOneChosenPerTicketNumber()
    {
        var projectId = Guid.NewGuid();
        var chat = new Chat(projectId, "Minha Demanda");
        var d1 = chat.AddTicketDraft(1, "Draft 1A", "Conteúdo 1A");
        var d2 = chat.AddTicketDraft(1, "Draft 1B", "Conteúdo 1B");
        var d3 = chat.AddTicketDraft(2, "Draft 2A", "Conteúdo 2A");

        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var handler = new SelectTicketDraftsCommandHandler(fakeChatRepo, new FakeCurrentUser());

        // Select d1 for ticket 1 and d3 for ticket 2
        var command1 = new SelectTicketDraftsCommand(chat.Id, new List<Guid> { d1.Id, d3.Id });
        var res1 = await handler.Handle(command1, CancellationToken.None);

        Assert.True(res1.IsAllChosen);
        Assert.Equal(2, res1.ChosenTickets.Count);
        Assert.True(d1.IsChosen);
        Assert.False(d2.IsChosen);
        Assert.True(d3.IsChosen);

        // Now select d2 for ticket 1 (should automatically unchoose d1)
        var command2 = new SelectTicketDraftsCommand(chat.Id, new List<Guid> { d2.Id });
        var res2 = await handler.Handle(command2, CancellationToken.None);

        Assert.False(d1.IsChosen);
        Assert.True(d2.IsChosen);
        Assert.True(d3.IsChosen);
        Assert.Equal(2, res2.ChosenTickets.Count);
    }

    [Fact]
    public async Task SelectTicketDrafts_WithEditedTitleAndContent_ShouldUpdateDraftAndPersist()
    {
        var projectId = Guid.NewGuid();
        var chat = new Chat(projectId, "Minha Demanda");
        var d1 = chat.AddTicketDraft(1, "Draft 1A", "Conteúdo 1A");
        var d2 = chat.AddTicketDraft(1, "Draft 1B", "Conteúdo 1B");

        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var handler = new SelectTicketDraftsCommandHandler(fakeChatRepo, new FakeCurrentUser());

        var items = new List<ChosenTicketDraftItem>
        {
            new(d1.Id, "Draft 1A Editado", "Conteúdo 1A Editado")
        };
        var command = new SelectTicketDraftsCommand(chat.Id, items);
        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(d1.IsChosen);
        Assert.False(d2.IsChosen);
        Assert.Equal("Draft 1A Editado", d1.Title);
        Assert.Equal("Conteúdo 1A Editado", d1.Content);
        Assert.True(fakeChatRepo.SaveChangesCalled);

        var chosen = Assert.Single(result.ChosenTickets);
        Assert.Equal("Draft 1A Editado", chosen.Title);
        Assert.Equal("Conteúdo 1A Editado", chosen.Content);
    }

    [Fact]
    public async Task GetChatTicketsQueryHandler_ShouldReturnDraftsAndFlagWhetherAllChosen()
    {
        var projectId = Guid.NewGuid();
        var chat = new Chat(projectId, "Demanda");
        var d1 = chat.AddTicketDraft(1, "D1", "C1");
        var d2 = chat.AddTicketDraft(2, "D2", "C2");

        var fakeChatRepo = new FakeChatRepository(new[] { chat });
        var handler = new GetChatTicketsQueryHandler(fakeChatRepo, new FakeCurrentUser());

        // Initially neither is chosen
        var result1 = await handler.Handle(new GetChatTicketsQuery(chat.Id), CancellationToken.None);
        Assert.False(result1.IsAllChosen);
        Assert.Empty(result1.ChosenTickets);

        // Choose d1 and d2
        chat.SelectTicketDraft(d1.Id);
        chat.SelectTicketDraft(d2.Id);

        var result2 = await handler.Handle(new GetChatTicketsQuery(chat.Id), CancellationToken.None);
        Assert.True(result2.IsAllChosen);
        Assert.Equal(2, result2.ChosenTickets.Count);
    }

    // [Fact]
    // public async Task ChatsController_GetTickets_ShouldReturnOk()
    // {
    //     var chatId = Guid.NewGuid();
    //     var expectedDto = new ChatTicketsDto(chatId, Guid.NewGuid(), "Demanda", true, new(), new());
    //     var fakeMediator = new FakeChatMediator(getTicketsResponse: expectedDto);
    //     var controller = new ChatsController(fakeMediator);

    //     var actionResult = await controller.GetTickets(chatId);
    //     var okResult = Assert.IsType<OkObjectResult>(actionResult);
    //     Assert.Equal(expectedDto, okResult.Value);
    // }

    // [Fact]
    // public async Task ChatsController_ChooseDrafts_ShouldReturnOk()
    // {
    //     var chatId = Guid.NewGuid();
    //     var expectedDto = new ChatTicketsDto(chatId, Guid.NewGuid(), "Demanda", true, new(), new());
    //     var fakeMediator = new FakeChatMediator(chooseDraftsResponse: expectedDto);
    //     var controller = new ChatsController(fakeMediator);

    //     var actionResult = await controller.ChooseDrafts(chatId, new ChatsController.ChooseTicketDraftsRequest(new List<Guid> { Guid.NewGuid() }));
    //     var okResult = Assert.IsType<OkObjectResult>(actionResult);
    //     Assert.Equal(expectedDto, okResult.Value);
    // }

    private sealed class FakeChatRepository : IChatRepository
    {
        private readonly List<Chat> _chats = new();
        public bool SaveChangesCalled { get; private set; }

        public FakeChatRepository(IEnumerable<Chat>? chats = null)
        {
            if (chats != null) _chats.AddRange(chats);
        }

        public Task<Chat?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_chats.FirstOrDefault(c => c.Id == id));
        }

        public Task<Chat?> GetByIdForOwnerAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_chats.FirstOrDefault(c => c.Id == id));
        }

        public Task AddAsync(Chat chat, CancellationToken cancellationToken = default)
        {
            _chats.Add(chat);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesCalled = true;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeProjectRepository : IProjectRepository
    {
        private readonly List<Project> _projects = new();

        public FakeProjectRepository(IEnumerable<Project>? projects = null)
        {
            if (projects != null) _projects.AddRange(projects);
        }

        public Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_projects.FirstOrDefault(p => p.Id == id));

        public Task<Project?> GetByIdForOwnerAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default) =>

            GetByIdAsync(id, cancellationToken).ContinueWith(t => t.Result is { } p && p.OwnerId == ownerId ? p : null);


        public Task<IReadOnlyList<Project>> GetAllWithChatsByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Project>>(_projects);

        public Task AddAsync(Project project, CancellationToken cancellationToken = default)
        {
            _projects.Add(project);
            return Task.CompletedTask;
        }

        public void Update(Project project) { }
        public void Delete(Project project) { _projects.Remove(project); }
        public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class FakeChatMediator : IMediator
    {
        private readonly ChatTicketsDto? _getTicketsResponse;
        private readonly ChatTicketsDto? _chooseDraftsResponse;

        public FakeChatMediator(
            ChatTicketsDto? getTicketsResponse = null,
            ChatTicketsDto? chooseDraftsResponse = null)
        {
            _getTicketsResponse = getTicketsResponse;
            _chooseDraftsResponse = chooseDraftsResponse;
        }

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            if (request is GetChatTicketsQuery && _getTicketsResponse is TResponse g)
                return Task.FromResult(g);

            if (request is SelectTicketDraftsCommand && _chooseDraftsResponse is TResponse c)
                return Task.FromResult(c);

            throw new NotImplementedException();
        }

        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest => Task.CompletedTask;
        public Task<object?> Send(object request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task Publish(object notification, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default) where TNotification : INotification => throw new NotImplementedException();
        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    }
}
