namespace CardGenerator.Infrastructure.Llm;

public class MockLlmClient : ILlmClient
{
    public Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
    {
        if (systemPrompt.Contains("onboarding", StringComparison.OrdinalIgnoreCase) ||
            userPrompt.Contains("Escopo do Projeto", StringComparison.OrdinalIgnoreCase) ||
            userPrompt.Contains("DADOS DO PROJETO PARA ONBOARDING", StringComparison.OrdinalIgnoreCase))
        {
            var onboardingJson = """
            {
              "questions": [
                {
                  "questionText": "[Arquitetura] Qual o padrão arquitetural principal adotado no projeto (ex.: Clean Architecture, Modular Monolith, Microserviços)?",
                  "projectPart": "Architecture",
                  "order": 1
                },
                {
                  "questionText": "[Backend] Quais as principais tecnologias, versões e convenções da API no projeto (ex.: .NET 10, MediatR, CQRS)?",
                  "projectPart": "Backend",
                  "order": 2
                },
                {
                  "questionText": "[Frontend] Qual o ecossistema frontend e biblioteca de componentes adotada (ex.: React, Vite, MUI)?",
                  "projectPart": "Frontend",
                  "order": 3
                },
                {
                  "questionText": "[Banco de Dados] Qual o mecanismo de banco de dados e estratégia de migrações (ex.: PostgreSQL com EF Core)?",
                  "projectPart": "Database",
                  "order": 4
                },
                {
                  "questionText": "[Infraestrutura] Como a aplicação é orquestrada para desenvolvimento e deploy (ex.: Docker Compose, CI/CD)?",
                  "projectPart": "Infra",
                  "order": 5
                }
              ]
            }
            """;
            return Task.FromResult(onboardingJson);
        }

        if (systemPrompt.Contains("analista de requisitos", StringComparison.OrdinalIgnoreCase))
        {
            if (systemPrompt.Contains("rodada", StringComparison.OrdinalIgnoreCase) ||
                systemPrompt.Contains("segunda", StringComparison.OrdinalIgnoreCase) ||
                userPrompt.Contains("[demanda clara]", StringComparison.OrdinalIgnoreCase) ||
                userPrompt.Contains("zero questions", StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult("""
                {
                  "questions": []
                }
                """);
            }

            var grillMeJson = """
            {
              "questions": [
                {
                  "text": "Qual o comportamento esperado quando o usuário submete a solicitação sem preencher todos os campos?",
                  "reason": "Esclarecer regras de validação e feedback visual de erro.",
                  "suggestedAnswer": "Exibir alertas de validação nos campos obrigatórios e bloquear o envio."
                },
                {
                  "text": "Quais perfis de usuário terão permissão de acesso a esta funcionalidade?",
                  "reason": "Definir requisitos de autorização e controle de acesso.",
                  "suggestedAnswer": null
                }
              ]
            }
            """;
            return Task.FromResult(grillMeJson);
        }

        if (systemPrompt.Contains("tickets", StringComparison.OrdinalIgnoreCase) ||
            systemPrompt.Contains("Especialista Ágil", StringComparison.OrdinalIgnoreCase) ||
            userPrompt.Contains("BLOCO 3: RESPOSTAS DO GRILL ME", StringComparison.OrdinalIgnoreCase))
        {
            var ticketsJson = """
            {
              "tickets": [
                {
                  "ticketNumber": 1,
                  "title": "Implementar funcionalidade principal",
                  "type": "Feature",
                  "content": "# [Feature] Implementar funcionalidade principal\n\n**Tipo:** Feature\n**Dependências:** Nenhuma\n\n## 📝 Contexto e Descrição\nDescrição detalhada da funcionalidade atendendo às regras do projeto.\n\n## 📖 História do Usuário\n**Como um** usuário,\n**Eu quero** executar a funcionalidade principal,\n**Para que** eu alcance o objetivo de negócio.\n\n## ✅ Critérios de Aceite (BDD - Gherkin)\n**Cenário 1: Fluxo principal**\n* **Dado** que o usuário está na tela correspondente\n* **Quando** aciona a funcionalidade\n* **Então** a operação é realizada com sucesso\n\n## 🚦 Definição de Preparado (DoR)\n* [ ] Critérios de aceite validados com o PO\n\n## ☑️ Definição de Pronto (DoD)\n* [ ] Cenários cobertos por testes automatizados\n* [ ] Code review aprovado\n\n## 🛠️ Notas Técnicas e Restrições\n* Respeitar os padrões de arquitetura."
                },
                {
                  "ticketNumber": 1,
                  "title": "Implementar fluxo otimizado da funcionalidade principal",
                  "type": "Feature",
                  "content": "# [Feature] Implementar fluxo otimizado da funcionalidade principal\n\n**Tipo:** Feature\n**Dependências:** Nenhuma\n\n## 📝 Contexto e Descrição\nVariação de abordagem com foco em simplicidade.\n\n## 📖 História do Usuário\n**Como um** usuário,\n**Eu quero** uma versão simplificada do fluxo,\n**Para que** eu conclua o processo em menos etapas.\n\n## ✅ Critérios de Aceite (BDD - Gherkin)\n**Cenário 1: Fluxo direto**\n* **Dado** os dados já pré-carregados\n* **Quando** o usuário confirma a ação\n* **Então** a conclusão ocorre em uma única etapa\n\n## 🚦 Definição de Preparado (DoR)\n* [ ] Critérios de aceite validados com o PO\n\n## ☑️ Definição de Pronto (DoD)\n* [ ] Cenários cobertos por testes automatizados\n* [ ] Code review aprovado\n\n## 🛠️ Notas Técnicas e Restrições\n* Seguir convenções do projeto."
                },
                {
                  "ticketNumber": 2,
                  "title": "Interface visual e componentes da tela",
                  "type": "Feature",
                  "content": "# [Feature] Interface visual e componentes da tela\n\n**Tipo:** Feature\n**Dependências:** 1\n\n## 📝 Contexto e Descrição\nDesenho dos componentes visuais com foco na experiência do usuário.\n\n## 📖 História do Usuário\n**Como um** usuário,\n**Eu quero** componentes visuais intuitivos,\n**Para que** a navegação seja fluida.\n\n## ✅ Critérios de Aceite (BDD - Gherkin)\n**Cenário 1: Renderização de componentes**\n* **Dado** acesso à página\n* **Quando** os dados são carregados\n* **Então** a interface exibe os campos esperados\n\n## 🚦 Definição de Preparado (DoR)\n* [ ] Critérios de aceite validados com o PO\n\n## ☑️ Definição de Pronto (DoD)\n* [ ] Cenários cobertos por testes automatizados\n* [ ] Code review aprovado\n\n## 🛠️ Notas Técnicas e Restrições\n* Usar a biblioteca de componentes padrão."
                },
                {
                  "ticketNumber": 2,
                  "title": "Interface com feedback visual reativo",
                  "type": "Feature",
                  "content": "# [Feature] Interface com feedback visual reativo\n\n**Tipo:** Feature\n**Dependências:** 1\n\n## 📝 Contexto e Descrição\nVariação focada em alertas, validações visuais e estados de carregamento.\n\n## 📖 História do Usuário\n**Como um** usuário,\n**Eu quero** feedback em tempo real das ações,\n**Para que** eu acompanhe o status da operação.\n\n## ✅ Critérios de Aceite (BDD - Gherkin)\n**Cenário 1: Indicador de progresso**\n* **Dado** uma submissão em andamento\n* **Quando** o usuário clica em enviar\n* **Então** um indicador de carregamento é exibido\n\n## 🚦 Definição de Preparado (DoR)\n* [ ] Critérios de aceite validados com o PO\n\n## ☑️ Definição de Pronto (DoD)\n* [ ] Cenários cobertos por testes automatizados\n* [ ] Code review aprovado\n\n## 🛠️ Notas Técnicas e Restrições\n* Design responsivo mobile-first."
                }
              ]
            }
            """;
            return Task.FromResult(ticketsJson);
        }

        var json = """
        {
          "questions": [
            {
              "text": "Qual o comportamento esperado quando o usuário submete a solicitação sem preencher todos os campos?",
              "reason": "Esclarecer regras de validação e feedback visual de erro.",
              "suggestedAnswer": "Exibir alertas de validação nos campos obrigatórios e bloquear o envio."
            },
            {
              "text": "Quais perfis de usuário terão permissão de acesso a esta funcionalidade?",
              "reason": "Definir requisitos de autorização e controle de acesso.",
              "suggestedAnswer": null
            }
          ]
        }
        """;

        return Task.FromResult(json);
    }
}
