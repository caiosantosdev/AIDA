using System.Reflection;
using CardGenerator.Domain.Interfaces;

namespace CardGenerator.Infrastructure.Prompts;

public class EmbeddedPromptProvider : IPromptProvider
{
    private const string GrillMeInstructionResource = "CardGenerator.Infrastructure.Prompts.GrillMeInstruction.md";

    private readonly Lazy<string> _grillMeInstruction = new(() => Load(GrillMeInstructionResource));

    public string GetGrillMeInstruction() => _grillMeInstruction.Value;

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

