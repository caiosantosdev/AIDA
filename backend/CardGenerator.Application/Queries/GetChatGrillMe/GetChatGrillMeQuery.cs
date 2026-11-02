using MediatR;

namespace CardGenerator.Application.Queries.GetChatGrillMe;

public record ChatGrillMeQuestionDto(
    Guid Id,
    int Order,
    string Text,
    string? Reason,
    string? SuggestedAnswer,
    string? Answer = null);

public record ChatGrillMeDto(
    Guid ChatId,
    string Demanda,
    bool IsPending,
    int CurrentRound = 1,
    int MaxRounds = 2,
    List<ChatGrillMeQuestionDto>? Questions = null);

public record GetChatGrillMeQuery(Guid ChatId) : IRequest<ChatGrillMeDto>;
