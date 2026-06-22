using MediatR;
using CardGenerator.Application.Commands.GenerateTicketOptions;

namespace CardGenerator.Application.Handlers.GenerateTicketOptions
{
    public class GenerateTicketOptionsCommandHandler : IRequestHandler<GenerateTicketOptionsCommand, GenerateTicketOptionsResult>
    {
        private const string TicketOption1 = @"## [FEAT] Implementar Autenticação com OAuth2

**Tipo:** ✨ Feature
**Prioridade:** 🔴 Alta
**Sprint:** Sprint 12
**Story Points:** 8
**Responsável:** A definir

---

### Descrição

Implementar o fluxo completo de autenticação utilizando OAuth2, com suporte a login via **Google** e **GitHub** como provedores de identidade externos, além do fluxo tradicional de e-mail e senha.

### Critérios de Aceite

- [ ] Usuário consegue se autenticar via conta Google
- [ ] Usuário consegue se autenticar via conta GitHub
- [ ] Token JWT é gerado, assinado e retornado ao cliente após login bem-sucedido
- [ ] Refresh token é armazenado de forma segura e renova o access token corretamente
- [ ] Logout invalida o token no servidor e limpa o cookie/localStorage no cliente
- [ ] Dados do usuário (nome, e-mail, avatar) são importados do provedor na primeira autenticação

### Notas Técnicas

- Utilizar a biblioteca `OpenIddict` para gerenciamento de tokens
- Armazenar refresh tokens criptografados (AES-256) no banco de dados PostgreSQL
- Implementar rate limiting (máx. 5 tentativas/min por IP) para prevenir brute force
- Configurar variáveis de ambiente para `ClientId` e `ClientSecret` de cada provedor

### Definition of Done

- [ ] Código revisado e aprovado por no mínimo 2 desenvolvedores
- [ ] Cobertura de testes unitários ≥ 80% para os casos de uso de autenticação
- [ ] Documentação dos endpoints atualizada no Swagger
- [ ] Testado manualmente no ambiente de staging
- [ ] Sem vulnerabilidades críticas ou altas identificadas pelo SonarQube";

        private const string TicketOption2 = @"## [BUG] Corrigir Validação de E-mail no Formulário de Cadastro

**Tipo:** 🐛 Bug
**Prioridade:** 🟡 Média
**Sprint:** Sprint 12
**Story Points:** 3
**Responsável:** A definir

---

### Descrição

O campo de e-mail no formulário de cadastro de usuários está rejeitando indevidamente endereços válidos que contêm subdomínios (ex: `usuario@mail.empresa.com.br`), exibindo a mensagem de erro ""E-mail inválido"".

### Passos para Reproduzir

1. Acessar a tela de cadastro de usuários (`/cadastro`)
2. Preencher o campo **E-mail** com um endereço que possua subdomínio (ex: `joao@mail.empresa.com.br`)
3. Clicar no botão **""Criar Conta""**
4. **Resultado observado:** Mensagem de erro `""E-mail inválido""` é exibida incorretamente

### Comportamento Esperado

O formulário deve aceitar todos os endereços de e-mail sintaticamente válidos, incluindo aqueles com subdomínios, conforme o padrão RFC 5322.

### Comportamento Atual

A regex de validação atual não suporta múltiplos níveis de subdomínio, causando rejeição indevida de e-mails válidos.

### Solução Proposta

Substituir a regex atual pela validação nativa do atributo `[EmailAddress]` do .NET ou adotar o `FluentValidation` com a regra `EmailAddress(EmailValidationMode.AspNetCoreCompatible)`.

### Definition of Done

- [ ] Bug corrigido e validado com os exemplos listados acima
- [ ] Teste de regressão adicionado para cobrir e-mails com subdomínios
- [ ] PR aprovado com no mínimo 1 revisor
- [ ] Verificado que a correção não quebra validações de e-mails inválidos existentes";

        public async Task<GenerateTicketOptionsResult> Handle(GenerateTicketOptionsCommand request, CancellationToken cancellationToken)
        {
            var approvedCount = request.Evaluations.Count(e => e.IsApproved);
            Console.WriteLine($"=== Gerando opções de ticket. Cards aprovados: {approvedCount}/{request.Evaluations.Count} ===");

            await Task.Delay(500, cancellationToken);

            return new GenerateTicketOptionsResult
            {
                TicketOptions = new List<string> { TicketOption1, TicketOption2 }
            };
        }
    }
}
