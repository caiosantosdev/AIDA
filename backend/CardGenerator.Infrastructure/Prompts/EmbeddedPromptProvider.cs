using System.Reflection;
using CardGenerator.Domain.Interfaces;

namespace CardGenerator.Infrastructure.Prompts;

public class EmbeddedPromptProvider : IPromptProvider
{
    private const string GrillMeInstructionResource = "CardGenerator.Infrastructure.Prompts.GrillMeInstruction.md";
    private const string TicketInstructionResource = "CardGenerator.Infrastructure.Prompts.TicketInstruction.md";
    private const string FeatureTemplateResource = "CardGenerator.Infrastructure.Prompts.TicketTemplate.Feature.md";

    private readonly Lazy<string> _grillMeInstruction = new(() => Load(GrillMeInstructionResource));
    private readonly Lazy<string> _ticketInstruction = new(() =>
        Load(TicketInstructionResource) + "\n\n" + Load(FeatureTemplateResource));

    public string GetGrillMeInstruction() => _grillMeInstruction.Value;
    public string GetTicketInstruction() => _ticketInstruction.Value;

    private static string Load(string resourceName)
    {
        var assembly = typeof(EmbeddedPromptProvider).Assembly;

        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException(
                $"Recurso embutido '{resourceName}' não encontrado em {assembly.GetName().Name}.");

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}

