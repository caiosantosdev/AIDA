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
    List<ChatGrillMeQuestionDto> Questions);

public record GetChatGrillMeQuery(Guid ChatId) : IRequest<ChatGrillMeDto>;
