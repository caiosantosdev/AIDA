namespace CardGenerator.Domain.Interfaces;

public interface IPromptProvider
{
    string GetGrillMeInstruction();
    string GetGrillMeRound2Instruction();
    string GetTicketInstruction();
    string GetOnboardingInstruction();
    IReadOnlyList<string> GetEnabledTicketTypes();
}
