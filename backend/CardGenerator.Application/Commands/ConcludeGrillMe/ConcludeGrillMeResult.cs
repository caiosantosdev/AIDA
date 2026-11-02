using CardGenerator.Application.Commands.ProcessCard;
using CardGenerator.Application.Queries.GetChatTickets;

namespace CardGenerator.Application.Commands.ConcludeGrillMe;

public static class ConcludeGrillMeStatus
{
    public const string NextRound = "NextRound";
    public const string Completed = "Completed";
}

public record ConcludeGrillMeResult(
    string Status,
    int CurrentRound,
    int MaxRounds,
    List<GrillMeQuestionDto>? Questions = null,
    ChatTicketsDto? Tickets = null)
{
    public static ConcludeGrillMeResult NextRound(int currentRound, int maxRounds, List<GrillMeQuestionDto> questions) =>
        new(ConcludeGrillMeStatus.NextRound, currentRound, maxRounds, Questions: questions, Tickets: null);

    public static ConcludeGrillMeResult Completed(int currentRound, int maxRounds, ChatTicketsDto tickets) =>
        new(ConcludeGrillMeStatus.Completed, currentRound, maxRounds, Questions: null, Tickets: tickets);
}

