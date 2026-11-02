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

public record ProjectContext(
    string Name,
    ProjectScope Scope,
    string? Description,
    IReadOnlyList<ProjectContextItem> Items);

public record GrillMeAnswer(string QuestionText, string AnswerText);

public interface IIaService
{
    Task<IReadOnlyList<OnboardingQuestionSeed>> GenerateOnboardingQuestionsAsync(
        string projectName,
        ProjectScope scope,
        string? projectDescription = null,
        CancellationToken cancellationToken = default);

    Task<GrillMeResult> GenerateGrillMeQuestionsAsync(
        string userInput,
        ProjectContext projectContext,
        CancellationToken cancellationToken = default);

    Task<GrillMeResult> GenerateGrillMeRound2QuestionsAsync(
        string userInput,
        ProjectContext projectContext,
        IReadOnlyList<GrillMeAnswer> answeredQuestions,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TicketDraftSeed>> GenerateTicketDraftsAsync(
        string userInput,
        ProjectContext projectContext,
        IReadOnlyList<GrillMeAnswer> answeredQuestions,
        CancellationToken cancellationToken = default);
}
