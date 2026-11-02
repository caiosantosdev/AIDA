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
    public void GetGrillMeRound2Instruction_ShouldLoadEmbeddedResourceWithoutFilePath()
    {
        var provider = new EmbeddedPromptProvider();

        var text = provider.GetGrillMeRound2Instruction();

        Assert.False(string.IsNullOrWhiteSpace(text));
        Assert.Contains("SEGUNDA E ÚLTIMA rodada", text);
        Assert.Contains("Máximo de 4 perguntas", text);
        Assert.Contains("\"questions\"", text);
        Assert.Same(text, provider.GetGrillMeRound2Instruction());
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
    public void GetTicketInstruction_ShouldIncludeQualityRulesAndInvestCheck()
    {
        var provider = new EmbeddedPromptProvider();

        var text = provider.GetTicketInstruction();

        Assert.Contains("REGRA CRÍTICA", text);
        Assert.Contains("sem trechos de código-fonte", text);
        Assert.Contains("RN-xx", text);
        Assert.Contains("Esquema do Cenário", text);
        Assert.Contains("INVEST", text);
        Assert.Contains("Proibição de Termos Vagos", text);
        Assert.Contains("Variações Substantivas", text);
    }

    [Fact]
    public void PromptProvider_ShouldFindEveryNewEmbeddedResourceWithRefinedSections()
    {
        var provider = new EmbeddedPromptProvider();

        var feature = provider.GetTemplate("Feature");
        var bug = provider.GetTemplate("Bug");
        var tarefaTecnica = provider.GetTemplate("Tarefa Técnica");
        var spike = provider.GetTemplate("Spike");

        // Feature
        Assert.Contains("Template: Feature", feature);
        Assert.Contains("**Tipo:** Feature", feature);
        Assert.Contains("**Dependências:**", feature);
        Assert.Contains("História do Usuário", feature);
        Assert.Contains("Regras de Negócio", feature);
        Assert.Contains("Fora do Escopo", feature);
        Assert.Contains("Critérios de Aceite (BDD - Gherkin)", feature);
        Assert.Contains("Esquema do Cenário", feature);
        Assert.Contains("Requisitos Não Funcionais", feature);
        Assert.Contains("Notas Técnicas e Restrições", feature);
        Assert.Contains("Premissas e Questões em Aberto", feature);
        Assert.Contains("Definição de Pronto", feature);
        Assert.Contains("sem trechos de código-fonte", feature);

        // Bug
        Assert.Contains("Template: Bug", bug);
        Assert.Contains("**Tipo:** Bug", bug);
        Assert.Contains("**Dependências:**", bug);
        Assert.Contains("Comportamento Atual vs. Esperado", bug);
        Assert.Contains("Passos para Reprodução", bug);
        Assert.Contains("Ambiente e Pré-condições", bug);
        Assert.Contains("Severidade e Impacto", bug);
        Assert.Contains("Frequência de Ocorrência", bug);
        Assert.Contains("Evidências", bug);
        Assert.Contains("Fora do Escopo", bug);
        Assert.Contains("Critérios de Aceite (BDD - Gherkin)", bug);
        Assert.Contains("Premissas e Questões em Aberto", bug);
        Assert.Contains("Definição de Pronto", bug);
        Assert.DoesNotContain("História do Usuário", bug);
        Assert.Contains("sem trechos de código-fonte", bug);

        // Tarefa Técnica
        Assert.Contains("Template: Tarefa Técnica", tarefaTecnica);
        Assert.Contains("**Tipo:** Tarefa Técnica", tarefaTecnica);
        Assert.Contains("**Dependências:**", tarefaTecnica);
        Assert.Contains("Motivação e Contexto", tarefaTecnica);
        Assert.Contains("Escopo e Entregáveis", tarefaTecnica);
        Assert.Contains("Riscos e Impactos", tarefaTecnica);
        Assert.Contains("Estratégia de Validação", tarefaTecnica);
        Assert.Contains("Plano de Rollback", tarefaTecnica);
        Assert.Contains("Requisitos Não Funcionais", tarefaTecnica);
        Assert.Contains("Critérios de Aceite", tarefaTecnica);
        Assert.Contains("Premissas e Questões em Aberto", tarefaTecnica);
        Assert.Contains("Definição de Pronto", tarefaTecnica);
        Assert.Contains("sem trechos de código-fonte", tarefaTecnica);

        // Spike
        Assert.Contains("Template: Spike", spike);
        Assert.Contains("**Tipo:** Spike", spike);
        Assert.Contains("**Dependências:**", spike);
        Assert.Contains("Pergunta de Pesquisa (Research Question)", spike);
        Assert.Contains("Timebox", spike);
        Assert.Contains("Contexto e Motivação", spike);
        Assert.Contains("Alternativas/Hipóteses a Avaliar", spike);
        Assert.Contains("Decisão que este Spike Destrava", spike);
        Assert.Contains("Saída Esperada (Expected Output)", spike);
        Assert.Contains("Premissas e Questões em Aberto", spike);
        Assert.Contains("sem trechos de código-fonte", spike);
    }

    [Fact]
    public void GetTicketInstruction_Default_ShouldIncludeAllFourTemplatesAndEnabledTypes()
    {
        var provider = new EmbeddedPromptProvider();

        var text = provider.GetTicketInstruction();

        Assert.Contains("- Feature", text);
        Assert.Contains("- Bug", text);
        Assert.Contains("- Spike", text);
        Assert.Contains("- Tarefa Técnica", text);
        Assert.Contains("Template: Feature", text);
        Assert.Contains("Template: Bug", text);
        Assert.Contains("Template: Spike", text);
        Assert.Contains("Template: Tarefa Técnica", text);
    }

    [Fact]
    public void GetTicketInstruction_WithOnlyFeatureEnabledExplicitly_ShouldNotContainBugTemplateText()
    {
        var provider = new EmbeddedPromptProvider(new[] { "Feature" });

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
