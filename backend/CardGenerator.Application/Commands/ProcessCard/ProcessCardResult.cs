namespace CardGenerator.Application.Commands.ProcessCard;

public record GrillMeQuestionDto(
    Guid Id,
    string Text,
    string? Reason,
    string? SuggestedAnswer,
    int Order);

public record ProcessCardResult(
    Guid ChatId,
    List<GrillMeQuestionDto> Questions);