using MediatR;
using CardGenerator.Application.Commands.GenerateTicketOptions;

namespace CardGenerator.Application.Handlers.GenerateTicketOptions
{
    public class GenerateTicketOptionsCommandHandler : IRequestHandler<GenerateTicketOptionsCommand, GenerateTicketOptionsResult>
    {
        // ── Set 1 · Ticket de Feature: Autenticação OAuth2 ──────────────────────

        private const string Set1OptionA = @"## [FEAT] Implementar Autenticação com OAuth2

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

        private const string Set1OptionB = @"## [FEAT] Login Social via OAuth2 (Google e GitHub)

**Tipo:** ✨ Feature
**Prioridade:** 🔴 Alta
**Sprint:** Sprint 12
**Story Points:** 5
**Responsável:** A definir

---

### Descrição

Adicionar autenticação social por meio de **Google** e **GitHub** na tela de login, integrando com o fluxo OAuth2 já existente no backend. O usuário pode optar pelo login social ou continuar usando e-mail e senha.

### Critérios de Aceite

- [ ] Botões ""Entrar com Google"" e ""Entrar com GitHub"" exibidos na tela de login
- [ ] Fluxo de redirect e callback OAuth2 funciona corretamente para ambos os provedores
- [ ] Token de sessão é criado após autenticação social bem-sucedida
- [ ] Novo usuário é criado automaticamente na primeira autenticação social

### Notas Técnicas

- Implementar callbacks em `/auth/google/callback` e `/auth/github/callback`
- Utilizar `HttpClient` para trocar o código de autorização pelo token de acesso do provedor
- Persistir apenas e-mail, nome e URL de avatar — nunca armazenar senha ou token do provedor

### Definition of Done

- [ ] Fluxo OAuth2 testado localmente para Google e GitHub
- [ ] PR aprovado com no mínimo 1 revisor
- [ ] Nenhum dado sensível exposto nos logs de aplicação";

        // ── Set 2 · Ticket de Bug: Validação de E-mail ───────────────────────────

        private const string Set2OptionA = @"## [BUG] Corrigir Validação de E-mail no Formulário de Cadastro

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

O formulário deve aceitar todos os endereços de e-mail sintaticamente válidos com subdomínios, conforme o padrão RFC 5322.

### Solução Proposta

Substituir a regex atual pela validação nativa do `[EmailAddress]` do .NET ou adotar `FluentValidation` com `EmailAddress(EmailValidationMode.AspNetCoreCompatible)`.

### Definition of Done

- [ ] Bug corrigido e validado com os exemplos listados acima
- [ ] Teste de regressão adicionado para cobrir e-mails com subdomínios
- [ ] PR aprovado com no mínimo 1 revisor
- [ ] Verificado que a correção não quebra validações de e-mails inválidos existentes";

        private const string Set2OptionB = @"## [BUG] Campo de E-mail rejeita endereços com subdomínio

**Tipo:** 🐛 Bug
**Prioridade:** 🟡 Média
**Sprint:** Sprint 12
**Story Points:** 2
**Responsável:** A definir

---

### Descrição

A regex de validação do campo de e-mail no cadastro não suporta múltiplos níveis de subdomínio, rejeitando e-mails válidos como `usuario@mail.empresa.com.br` com a mensagem ""E-mail inválido"".

### Reprodução Rápida

```
Entrada : usuario@mail.empresa.com.br
Esperado: aceitar (RFC 5322 válido)
Atual   : rejeitar com ""E-mail inválido""
```

### Correção Proposta

Remover a regex customizada e usar o atributo `[EmailAddress]` padrão do DataAnnotations ou configurar o `FluentValidation` com `EmailAddress(EmailValidationMode.AspNetCoreCompatible)`.

### Definition of Done

- [ ] Correção aplicada e testada com os casos de reprodução
- [ ] Nenhum e-mail previamente inválido passa a ser aceito após a correção
- [ ] Teste de regressão adicionado ao suite de testes do formulário";

        public async Task<GenerateTicketOptionsResult> Handle(
            GenerateTicketOptionsCommand request,
            CancellationToken cancellationToken)
        {
            var approvedCount = request.Evaluations.Count(e => e.IsApproved);
            Console.WriteLine($"=== Gerando conjuntos de tickets. Cards aprovados: {approvedCount}/{request.Evaluations.Count} ===");

            await Task.Delay(500, cancellationToken);

            return new GenerateTicketOptionsResult
            {
                TicketSets =
                [
                    new TicketOptionSetDto { SetIndex = 0, Options = [Set1OptionA, Set1OptionB] },
                    new TicketOptionSetDto { SetIndex = 1, Options = [Set2OptionA, Set2OptionB] },
                ]
            };
        }
    }
}