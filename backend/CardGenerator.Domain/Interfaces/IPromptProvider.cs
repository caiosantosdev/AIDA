namespace CardGenerator.Domain.Interfaces;

public interface IPromptProvider
{
    string GetGrillMeInstruction();
    string GetTicketInstruction();
    string GetOnboardingInstruction();
    IReadOnlyList<string> GetEnabledTicketTypes();
}
