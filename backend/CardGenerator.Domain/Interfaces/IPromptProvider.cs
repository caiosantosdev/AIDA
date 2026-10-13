namespace CardGenerator.Domain.Interfaces;

public interface IPromptProvider
{
    string GetGrillMeInstruction();
    string GetTicketInstruction();
    IReadOnlyList<string> GetEnabledTicketTypes();
}
