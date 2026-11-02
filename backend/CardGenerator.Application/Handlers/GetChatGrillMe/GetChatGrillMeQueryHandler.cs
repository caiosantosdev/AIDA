using CardGenerator.Application.Interfaces;
using CardGenerator.Application.Queries.GetChatGrillMe;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.GetChatGrillMe;

public class GetChatGrillMeQueryHandler : IRequestHandler<GetChatGrillMeQuery, ChatGrillMeDto>
{
    private readonly IChatRepository _chatRepository;
    private readonly ICurrentUser _currentUser;

    public GetChatGrillMeQueryHandler(IChatRepository chatRepository, ICurrentUser currentUser)
    {
        _chatRepository = chatRepository;
        _currentUser = currentUser;
    }

    public async Task<ChatGrillMeDto> Handle(GetChatGrillMeQuery request, CancellationToken cancellationToken)
    {
        var ownerId = _currentUser.GetRequiredId();
        var chat = await _chatRepository.GetByIdForOwnerAsync(request.ChatId, ownerId, cancellationToken);
        if (chat == null)
            throw new KeyNotFoundException($"Chat com Id '{request.ChatId}' não encontrado.");

        var isPending = chat.IsPending;

        var filteredQuestions = isPending
            ? chat.GrillMeQuestions.Where(q => !q.IsAnswered)
            : chat.GrillMeQuestions.Where(q => q.IsAnswered);

        var questionsDto = filteredQuestions
            .OrderBy(q => q.Order)
            .Select(q => new ChatGrillMeQuestionDto(
                q.Id,
                q.Order,
                q.Text,
                q.Reason,
                q.SuggestedAnswer,
                q.Answer))
            .ToList();

        return new ChatGrillMeDto(
            chat.Id,
            chat.UserInput,
            isPending,
            chat.CurrentRound,
            2,
            questionsDto);
    }
}
