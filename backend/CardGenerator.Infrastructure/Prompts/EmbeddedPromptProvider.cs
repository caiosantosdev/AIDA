using System.Reflection;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CardGenerator.Infrastructure.Prompts;

public class EmbeddedPromptProvider : IPromptProvider
{
    private const string GrillMeInstructionResource = "CardGenerator.Infrastructure.Prompts.GrillMeInstruction.md";
    private const string GrillMeRound2InstructionResource = "CardGenerator.Infrastructure.Prompts.GrillMeRound2Instruction.md";
    private const string TicketInstructionResource = "CardGenerator.Infrastructure.Prompts.TicketInstruction.md";
    private const string OnboardingInstructionResource = "CardGenerator.Infrastructure.Prompts.OnboardingInstruction.md";

    private static readonly Dictionary<string, string> TemplateResources = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Feature"] = "CardGenerator.Infrastructure.Prompts.TicketTemplate.Feature.md",
        ["Bug"] = "CardGenerator.Infrastructure.Prompts.TicketTemplate.Bug.md",
        ["Tarefa Técnica"] = "CardGenerator.Infrastructure.Prompts.TicketTemplate.TarefaTecnica.md",
        ["Tarefa Tecnica"] = "CardGenerator.Infrastructure.Prompts.TicketTemplate.TarefaTecnica.md",
        ["TechnicalTask"] = "CardGenerator.Infrastructure.Prompts.TicketTemplate.TarefaTecnica.md",
        ["Technical Task"] = "CardGenerator.Infrastructure.Prompts.TicketTemplate.TarefaTecnica.md",
        ["Spike"] = "CardGenerator.Infrastructure.Prompts.TicketTemplate.Spike.md"
    };

    private readonly Lazy<string> _grillMeInstruction = new(() => Load(GrillMeInstructionResource));
    private readonly Lazy<string> _grillMeRound2Instruction = new(() => Load(GrillMeRound2InstructionResource));
    private readonly Lazy<string> _onboardingInstruction = new(() => Load(OnboardingInstructionResource));
    private readonly Lazy<string> _ticketInstruction;
    private readonly IReadOnlyList<string> _enabledTypes;

    public EmbeddedPromptProvider() : this(new TicketOptions())
    {
    }

    public EmbeddedPromptProvider(IConfiguration configuration)
        : this(BindOptions(configuration))
    {
    }

    [ActivatorUtilitiesConstructor]
    public EmbeddedPromptProvider(TicketOptions options)
        : this(options.EnabledTypes)
    {
    }

    public EmbeddedPromptProvider(IEnumerable<string>? enabledTypes)
    {
        var sanitized = (enabledTypes ?? Enumerable.Empty<string>())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(NormalizeTypeName)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (sanitized.Count == 0)
        {
            sanitized.Add("Feature");
            sanitized.Add("Bug");
            sanitized.Add("Spike");
            sanitized.Add("Tarefa Técnica");
        }

        _enabledTypes = sanitized.AsReadOnly();
        _ticketInstruction = new Lazy<string>(() => AssembleTicketInstruction(_enabledTypes));
    }

    public string GetGrillMeInstruction() => _grillMeInstruction.Value;

    public string GetGrillMeRound2Instruction() => _grillMeRound2Instruction.Value;

    public string GetOnboardingInstruction() => _onboardingInstruction.Value;

    public string GetTicketInstruction() => _ticketInstruction.Value;

    public string GetTicketInstruction(IEnumerable<string> enabledTypes) =>
        AssembleTicketInstruction(enabledTypes.Select(NormalizeTypeName).Distinct(StringComparer.OrdinalIgnoreCase).ToList());

    public IReadOnlyList<string> GetEnabledTicketTypes() => _enabledTypes;

    public string GetTemplate(string type)
    {
        var normalized = NormalizeTypeName(type);
        if (!TemplateResources.TryGetValue(normalized, out var resourceName))
        {
            throw new InvalidOperationException($"Recurso de template para o tipo '{type}' não encontrado.");
        }

        return Load(resourceName);
    }

    public static string NormalizeTypeName(string type)
    {
        var trimmed = type?.Trim() ?? string.Empty;
        if (string.Equals(trimmed, "Feature", StringComparison.OrdinalIgnoreCase)) return "Feature";
        if (string.Equals(trimmed, "Bug", StringComparison.OrdinalIgnoreCase)) return "Bug";
        if (string.Equals(trimmed, "Spike", StringComparison.OrdinalIgnoreCase)) return "Spike";
        if (string.Equals(trimmed, "Tarefa Técnica", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(trimmed, "Tarefa Tecnica", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(trimmed, "TechnicalTask", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(trimmed, "Technical Task", StringComparison.OrdinalIgnoreCase))
            return "Tarefa Técnica";

        return trimmed;
    }

    public static TicketOptions BindOptions(IConfiguration configuration)
    {
        var options = new TicketOptions();
        var typesList = new List<string>();

        var sectionChildren = configuration.GetSection("Tickets:EnabledTypes").GetChildren().ToList();
        if (sectionChildren.Count > 0)
        {
            typesList.AddRange(sectionChildren.Select(c => c.Value).Where(v => !string.IsNullOrWhiteSpace(v))!);
        }
        else
        {
            var singleVal = configuration["Tickets:EnabledTypes"];
            if (!string.IsNullOrWhiteSpace(singleVal))
            {
                typesList.AddRange(singleVal.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
            }
        }

        if (typesList.Count > 0)
        {
            options.EnabledTypes = typesList;
        }

        return options;
    }

    private string AssembleTicketInstruction(IReadOnlyList<string> types)
    {
        var baseInstruction = Load(TicketInstructionResource);
        var typesListText = string.Join("\n", types.Select(t => $"- {t}"));
        var assembledBase = baseInstruction.Replace("{ENABLED_TYPES}", typesListText);

        var templates = types
            .Select(GetTemplate)
            .ToList();

        if (templates.Count == 0)
        {
            return assembledBase;
        }

        return assembledBase + "\n\n" + string.Join("\n\n", templates);
    }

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
