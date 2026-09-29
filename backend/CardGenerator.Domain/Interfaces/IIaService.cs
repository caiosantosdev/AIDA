using CardGenerator.Domain.Enums;

namespace CardGenerator.Domain.Interfaces;

public record OnboardingQuestionSeed(string QuestionText, ProjectPart ProjectPart, int Order);
public record TicketDraftSeed(int TicketNumber, string Title, string Content);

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
}
