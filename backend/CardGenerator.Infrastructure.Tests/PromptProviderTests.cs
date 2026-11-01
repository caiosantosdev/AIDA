using CardGenerator.Infrastructure.Configuration;
using CardGenerator.Infrastructure.Prompts;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace CardGenerator.Infrastructure.Tests;

public class PromptProviderTests
{
    [Fact]
    public void GetGrillMeInstruction_ShouldLoadEmbeddedResourceWithoutFilePath()
    {
        var provider = new EmbeddedPromptProvider();

        var text = provider.GetGrillMeInstruction();

        Assert.False(string.IsNullOrWhiteSpace(text));
        Assert.Contains("analista de requisitos sênior", text);
        Assert.Contains("\"questions\"", text);
        Assert.Contains("suggestedAnswer", text);
    }

    [Fact]
    public void GetGrillMeInstruction_ShouldReturnSameCachedText()
    {
        var provider = new EmbeddedPromptProvider();

        Assert.Same(provider.GetGrillMeInstruction(), provider.GetGrillMeInstruction());
    }

    [Fact]
    public void GetOnboardingInstruction_ShouldLoadEmbeddedResourceWithoutFilePath()
    {
        var provider = new EmbeddedPromptProvider();

        var text = provider.GetOnboardingInstruction();

        Assert.False(string.IsNullOrWhiteSpace(text));
        Assert.Contains("Arquiteto de Software", text);
        Assert.Contains("Matriz de Referência por Área Técnica", text);
        Assert.Contains("\"questions\"", text);
        Assert.Contains("\"projectPart\"", text);
    }

    [Fact]
    public void GetOnboardingInstruction_ShouldReturnSameCachedText()
    {
        var provider = new EmbeddedPromptProvider();

        Assert.Same(provider.GetOnboardingInstruction(), provider.GetOnboardingInstruction());
    }

    [Fact]
    public void GetTicketInstruction_ShouldLoadEmbeddedResourceWithFeatureTemplate()
    {
        var provider = new EmbeddedPromptProvider();

        var text = provider.GetTicketInstruction();

        Assert.False(string.IsNullOrWhiteSpace(text));
        Assert.Contains("Especialista Ágil", text);
        Assert.Contains("Template: Feature", text);
        Assert.Contains("História do Usuário", text);
        Assert.Contains("\"tickets\"", text);
    }

    [Fact]
    public void GetTicketInstruction_ShouldRequireExactlyTwoOptionsPerTicketSideBySide()
    {
        var provider = new EmbeddedPromptProvider();

        var text = provider.GetTicketInstruction();

        Assert.Contains("EXATAMENTE 2 opções", text);
        Assert.Contains("lado a lado", text);
        Assert.DoesNotContain("carrossel", text, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void PromptProvider_ShouldFindEveryNewEmbeddedResource()
    {
        var provider = new EmbeddedPromptProvider();

        var feature = provider.GetTemplate("Feature");
        var bug = provider.GetTemplate("Bug");
        var tarefaTecnica = provider.GetTemplate("Tarefa Técnica");
        var spike = provider.GetTemplate("Spike");

        // Feature
        Assert.Contains("Template: Feature", feature);
        Assert.Contains("**Tipo:** Feature", feature);
        Assert.Contains("História do Usuário", feature);
        Assert.Contains("Critérios de Aceite (BDD - Gherkin)", feature);
        Assert.Contains("sem trechos de código-fonte", feature);

        // Bug (current vs expected, repro steps, environment, acceptance criteria, no user story)
        Assert.Contains("Template: Bug", bug);
        Assert.Contains("**Tipo:** Bug", bug);
        Assert.Contains("Comportamento Atual vs. Esperado", bug);
        Assert.Contains("Passos para Reprodução", bug);
        Assert.Contains("Ambiente e Pré-condições", bug);
        Assert.Contains("Critérios de Aceite (BDD - Gherkin)", bug);
        Assert.DoesNotContain("História do Usuário", bug);
        Assert.Contains("sem trechos de código-fonte", bug);

        // Tarefa Técnica (refactor, chore, tech debt: motivation, scope, risks, acceptance criteria)
        Assert.Contains("Template: Tarefa Técnica", tarefaTecnica);
        Assert.Contains("**Tipo:** Tarefa Técnica", tarefaTecnica);
        Assert.Contains("Motivação e Contexto", tarefaTecnica);
        Assert.Contains("Escopo e Entregáveis", tarefaTecnica);
        Assert.Contains("Riscos e Impactos", tarefaTecnica);
        Assert.Contains("Critérios de Aceite", tarefaTecnica);
        Assert.Contains("sem trechos de código-fonte", tarefaTecnica);

        // Spike (research question, timebox, expected output)
        Assert.Contains("Template: Spike", spike);
        Assert.Contains("**Tipo:** Spike", spike);
        Assert.Contains("Pergunta de Pesquisa (Research Question)", spike);
        Assert.Contains("Timebox", spike);
        Assert.Contains("Saída Esperada (Expected Output)", spike);
        Assert.Contains("sem trechos de código-fonte", spike);
    }

    [Fact]
    public void GetTicketInstruction_WithOnlyFeatureEnabled_ShouldNotContainBugTemplateText()
    {
        var provider = new EmbeddedPromptProvider(); // Defaults to ["Feature"]

        var text = provider.GetTicketInstruction();

        Assert.Contains("Template: Feature", text);
        Assert.Contains("- Feature", text);
        Assert.DoesNotContain("Template: Bug", text);
        Assert.DoesNotContain("Comportamento Atual vs. Esperado", text);
        Assert.DoesNotContain("Template: Tarefa Técnica", text);
        Assert.DoesNotContain("Template: Spike", text);
    }

    [Fact]
    public void GetTicketInstruction_WhenBugEnabledThroughConfiguration_ShouldIncludeBothFeatureAndBug()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Tickets:EnabledTypes:0"] = "Feature",
                ["Tickets:EnabledTypes:1"] = "Bug"
            })
            .Build();

        var provider = new EmbeddedPromptProvider(config);
        var text = provider.GetTicketInstruction();

        Assert.Contains("Template: Feature", text);
        Assert.Contains("Template: Bug", text);
        Assert.Contains("Comportamento Atual vs. Esperado", text);
        Assert.Contains("- Feature", text);
        Assert.Contains("- Bug", text);
        Assert.DoesNotContain("Template: Tarefa Técnica", text);
        Assert.DoesNotContain("Template: Spike", text);
    }
}
