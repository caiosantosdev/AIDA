using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Interfaces;

namespace CardGenerator.Infrastructure.Services;

public class MockIaService : IIaService
{
    public Task<IReadOnlyList<OnboardingQuestionSeed>> GenerateOnboardingQuestionsAsync(
        string projectName,
        ProjectScope scope,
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

    public Task<IReadOnlyList<TicketDraftSeed>> GenerateTicketDraftsAsync(
        string userInput,
        ProjectScope scope,
        CancellationToken cancellationToken = default)
    {
        var drafts = new List<TicketDraftSeed>
        {
            // Ticket 1 - Variações
            new(
                1,
                $"[FEAT] Implementar funcionalidade principal: {Truncate(userInput, 40)}",
                $"## Descrição\nComo desenvolvedor, desejo atender a demanda bruta: {userInput}.\n\n### Critérios de Aceite\n- [ ] Implementar regras de domínio pertinentes\n- [ ] Expor endpoints REST e contratos DTO\n- [ ] Garantir cobertura com testes automatizados"
            ),
            new(
                1,
                $"[REFACTOR] Estruturação modular da demanda: {Truncate(userInput, 40)}",
                $"## Contexto Técnico\nRefatoração e entrega orientada a Clean Architecture para: {userInput}.\n\n### Tarefas\n- [ ] Isolar casos de uso com MediatR CQRS\n- [ ] Segregar leitura e escrita com repositórios\n- [ ] Validar invariantes de negócio"
            ),

            // Ticket 2 - Variações
            new(
                2,
                $"[UI/UX] Interface de usuário para {Truncate(userInput, 35)}",
                $"## Interface do Usuário\nDesenvolver componentes React e integração com API para a demanda: {userInput}.\n\n### Especificações Visuais\n- [ ] Seguir tema MUI centralizado\n- [ ] Integrar chamadas assíncronas com tratamento de erros\n- [ ] Implementar feedback de validação com Snackbar"
            ),
            new(
                2,
                $"[TEST] Testes e garantia de qualidade para {Truncate(userInput, 35)}",
                $"## Qualidade e Testes\nEscrever suíte de testes de integração e unitários cobrindo o fluxo: {userInput}.\n\n### Escopo dos Testes\n- [ ] Testes de controladores e handlers\n- [ ] Testes de componentes na interface\n- [ ] Validação de fluxos de exceção de domínio"
            )
        };

        return Task.FromResult<IReadOnlyList<TicketDraftSeed>>(drafts);
    }

    public Task<GrillMeResult> GenerateGrillMeQuestionsAsync(
        string userInput,
        IReadOnlyList<ProjectContextItem> projectContext,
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

    private static string Truncate(string text, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        var trimmed = text.Trim();
        return trimmed.Length <= maxLength ? trimmed : trimmed.Substring(0, maxLength) + "…";
    }
}
