namespace CardGenerator.Infrastructure.Llm;

public class MockLlmClient : ILlmClient
{
    public Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
    {
        if (userPrompt.Contains("[demanda clara]", StringComparison.OrdinalIgnoreCase) ||
            userPrompt.Contains("zero questions", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult("""
            {
              "questions": []
            }
            """);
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
