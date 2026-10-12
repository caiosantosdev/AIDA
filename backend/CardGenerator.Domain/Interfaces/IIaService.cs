using CardGenerator.Domain.Enums;

namespace CardGenerator.Domain.Interfaces;

public record OnboardingQuestionSeed(string QuestionText, ProjectPart ProjectPart, int Order);
public record TicketDraftSeed(int TicketNumber, string Title, string Content);

public record GrillMeResult(List<GrillMeQuestionDraft> Questions);

public record GrillMeQuestionDraft(
    string Text,
    string Reason,
    string? SuggestedAnswer);

public record ProjectContextItem(ProjectPart Part, string Question, string Answer);

public record GrillMeAnswer(string QuestionText, string AnswerText);

public interface IIaService
{
    Task<IReadOnlyList<OnboardingQuestionSeed>> GenerateOnboardingQuestionsAsync(
        string projectName,
        ProjectScope scope,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TicketDraftSeed>> GenerateTicketDraftsAsync(
        string userInput,
        ProjectScope scope,
        CancellationToken cancellationToken = default);

    Task<GrillMeResult> GenerateGrillMeQuestionsAsync(
        string userInput,
        IReadOnlyList<ProjectContextItem> projectContext,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TicketDraftSeed>> GenerateTicketDraftsAsync(
        string userInput,
        IReadOnlyList<ProjectContextItem> projectContext,
        IReadOnlyList<GrillMeAnswer> answeredQuestions,
        CancellationToken cancellationToken = default);
}
