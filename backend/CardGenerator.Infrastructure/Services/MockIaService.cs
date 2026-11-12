using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Interfaces;

namespace CardGenerator.Infrastructure.Services;

public class MockIaService : IIaService
{
    public Task<IReadOnlyList<OnboardingQuestionSeed>> GenerateOnboardingQuestionsAsync(
        string projectName,
        ProjectScope scope,
        string? projectDescription = null,
        CancellationToken cancellationToken = default)
    {
        var questions = new List<OnboardingQuestionSeed>
        {
            new(
                $"[Arquitetura] Qual o padrão arquitetural principal adotado no projeto '{projectName}' (ex.: Clean Architecture, Modular Monolith, Microserviços)?",
                ProjectPart.Architecture,
                1
            ),
            new(
                $"[Backend] Quais as principais tecnologias, versões e convenções da API no projeto '{projectName}' (ex.: .NET 10, MediatR, CQRS)?",
                ProjectPart.Backend,
                2
            ),
            new(
                $"[Frontend] Qual o ecossistema frontend e biblioteca de componentes adotada no escopo {scope} (ex.: React, Vite, MUI)?",
                ProjectPart.Frontend,
                3
            ),
            new(
                $"[Banco de Dados] Qual o mecanismo de banco de dados e estratégia de migrações (ex.: PostgreSQL com EF Core Migrations)?",
                ProjectPart.Database,
                4
            ),
            new(
                $"[Infraestrutura] Como a aplicação é orquestrada para desenvolvimento e deploy (ex.: Docker Compose, CI/CD)?",
                ProjectPart.Infra,
                5
            )
        };

        return Task.FromResult<IReadOnlyList<OnboardingQuestionSeed>>(questions);
    }

    public Func<string, ProjectContext, IReadOnlyList<GrillMeAnswer>, GrillMeResult>? MockRound2Callback { get; set; }

    public Task<GrillMeResult> GenerateGrillMeQuestionsAsync(
        string userInput,
        ProjectContext projectContext,
        CancellationToken cancellationToken = default)
    {
        var questions = new List<GrillMeQuestionDraft>
        {
            new(
                "Qual o comportamento esperado quando o usuário submete a solicitação sem preencher todos os campos?",
                "Esclarecer regras de validação e mensagens de feedback de erro.",
                "Exibir alertas de validação nos campos obrigatórios e bloquear o envio."
            ),
            new(
                "Quais perfis de usuário terão permissão de acesso a esta funcionalidade?",
                "Definir requisitos de autorização e controle de acesso.",
                null
            )
        };

        return Task.FromResult(new GrillMeResult(questions));
    }

    public Task<GrillMeResult> GenerateGrillMeRound2QuestionsAsync(
        string userInput,
        ProjectContext projectContext,
        IReadOnlyList<GrillMeAnswer> answeredQuestions,
        CancellationToken cancellationToken = default)
    {
        if (MockRound2Callback != null)
        {
            return Task.FromResult(MockRound2Callback(userInput, projectContext, answeredQuestions));
        }

        return Task.FromResult(new GrillMeResult(new List<GrillMeQuestionDraft>()));
    }

    public Task<IReadOnlyList<TicketDraftSeed>> GenerateTicketDraftsAsync(
        string userInput,
        ProjectContext projectContext,
        IReadOnlyList<GrillMeAnswer> answeredQuestions,
        CancellationToken cancellationToken = default)
    {
        var drafts = new List<TicketDraftSeed>
        {
            new(
                1,
                $"[FEAT] Implementar funcionalidade principal: {Truncate(userInput, 40)}",
                $"# [Feature] Implementar funcionalidade principal\n\n**Tipo:** Feature\n**Dependências:** Nenhuma\n\n## 📝 Contexto e Descrição\nAtendimento à demanda com base no contexto do projeto e perguntas do Grill Me.\n\n## 📖 História do Usuário\nComo usuário, desejo atender a demanda bruta: {userInput}.\n\n## ✅ Critérios de Aceite (BDD - Gherkin)\n**Cenário 1: Sucesso**\n* **Dado** que os dados são válidos\n* **Quando** o usuário submete a ação\n* **Então** a funcionalidade é processada com sucesso\n\n## 🚦 Definição de Preparado (DoR)\n* [ ] Critérios de aceite validados com o PO\n\n## ☑️ Definição de Pronto (DoD)\n* [ ] Cenários cobertos por testes automatizados\n* [ ] Code review aprovado\n\n## 🛠️ Notas Técnicas e Restrições\n* Seguir padrões de arquitetura."
            ),
            new(
                1,
                $"[FEAT] Abordagem alternativa para: {Truncate(userInput, 40)}",
                $"# [Feature] Variação alternativa da funcionalidade principal\n\n**Tipo:** Feature\n**Dependências:** Nenhuma\n\n## 📝 Contexto e Descrição\nVariação de implementação para simplificar o uso.\n\n## 📖 História do Usuário\nComo usuário, desejo um fluxo direto para: {userInput}.\n\n## ✅ Critérios de Aceite (BDD - Gherkin)\n**Cenário 1: Execução simplificada**\n* **Dado** contexto inicial preparado\n* **Quando** a ação direta é acionada\n* **Então** o resultado é entregue em uma etapa\n\n## 🚦 Definição de Preparado (DoR)\n* [ ] Critérios de aceite validados com o PO\n\n## ☑️ Definição de Pronto (DoD)\n* [ ] Cenários cobertos por testes automatizados\n* [ ] Code review aprovado\n\n## 🛠️ Notas Técnicas e Restrições\n* Reutilizar serviços existentes."
            ),
            new(
                2,
                $"[FEAT] Interface de usuário para {Truncate(userInput, 35)}",
                $"# [Feature] Interface de usuário\n\n**Tipo:** Feature\n**Dependências:** 1\n\n## 📝 Contexto e Descrição\nComponentes visuais e integração com a API.\n\n## 📖 História do Usuário\nComo usuário, desejo uma interface intuitiva para a funcionalidade: {userInput}.\n\n## ✅ Critérios de Aceite (BDD - Gherkin)\n**Cenário 1: Renderização**\n* **Dado** acesso à tela\n* **Quando** os dados carregam\n* **Então** os campos são apresentados\n\n## 🚦 Definição de Preparado (DoR)\n* [ ] Critérios de aceite validados com o PO\n\n## ☑️ Definição de Pronto (DoD)\n* [ ] Cenários cobertos por testes automatizados\n* [ ] Code review aprovado\n\n## 🛠️ Notas Técnicas e Restrições\n* Usar biblioteca visual do projeto."
            ),
            new(
                2,
                $"[FEAT] Interface com feedback reativo para {Truncate(userInput, 35)}",
                $"# [Feature] Interface com feedback reativo\n\n**Tipo:** Feature\n**Dependências:** 1\n\n## 📝 Contexto e Descrição\nVariação visual com foco em estados de carregamento e confirmações.\n\n## 📖 História do Usuário\nComo usuário, desejo feedback imediato das minhas ações na tela: {userInput}.\n\n## ✅ Critérios de Aceite (BDD - Gherkin)\n**Cenário 1: Confirmação visual**\n* **Dado** formulário preenchido\n* **Quando** clico em salvar\n* **Então** recebo feedback imediato de sucesso\n\n## 🚦 Definição de Preparado (DoR)\n* [ ] Critérios de aceite validados com o PO\n\n## ☑️ Definição de Pronto (DoD)\n* [ ] Cenários cobertos por testes automatizados\n* [ ] Code review aprovado\n\n## 🛠️ Notas Técnicas e Restrições\n* Mobile-first."
            )
        };

        return Task.FromResult<IReadOnlyList<TicketDraftSeed>>(drafts);
    }

    private static string Truncate(string text, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        var trimmed = text.Trim();
        return trimmed.Length <= maxLength ? trimmed : trimmed.Substring(0, maxLength) + "…";
    }
}
