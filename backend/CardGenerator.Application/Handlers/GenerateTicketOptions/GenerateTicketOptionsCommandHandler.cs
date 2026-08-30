using MediatR;
using CardGenerator.Application.Commands.GenerateTicketOptions;

namespace CardGenerator.Application.Handlers.GenerateTicketOptions
{
    public class GenerateTicketOptionsCommandHandler : IRequestHandler<GenerateTicketOptionsCommand, GenerateTicketOptionsResult>
    {
        // ── Set 1 · Ticket de Feature: Autenticação JWT ────────────────────────

        private const string Set1OptionA = @"## [FEAT] Implementar Autenticação com JWT (e-mail e senha)

**Tipo:** ✨ Feature
**Prioridade:** 🔴 Alta
**Sprint:** Sprint 8
**Story Points:** 8
**Responsável:** A definir

---

### Descrição

Implementar o fluxo completo de autenticação por e-mail e senha com emissão de JWT Bearer Token, respeitando os limites de camada da Clean Architecture.

### Critérios de Aceite

- [ ] Entidade `User` criada no Domain com propriedades `Id`, `Email` e `PasswordHash`
- [ ] `LoginCommand` e `LoginCommandHandler` implementados na camada Application
- [ ] `IJwtTokenService` definido na Application e implementado em `JwtTokenService` na Infrastructure
- [ ] `IUserRepository` definido na Application e implementado na Infrastructure com EF Core
- [ ] Endpoint `POST /api/auth/login` criado na camada API retornando `{ token, expiresAt }`
- [ ] Senha armazenada com hash BCrypt — nunca em texto plano
- [ ] Token JWT assinado com chave configurada via variável de ambiente (`Jwt__SecretKey`)

### Notas Técnicas (Clean Architecture)

- **Domain:** entidade `User`, sem dependência de frameworks externos
- **Application:** `LoginCommand`, `LoginCommandHandler`, interfaces `IUserRepository` e `IJwtTokenService`
- **Infrastructure:** `UserRepository` (EF Core + PostgreSQL), `JwtTokenService` (System.IdentityModel.Tokens.Jwt)
- **API:** `AuthController` com `POST /api/auth/login`; configurar `AddAuthentication().AddJwtBearer()` no `Program.cs`

### Definition of Done

- [ ] Código revisado e aprovado por no mínimo 2 desenvolvedores
- [ ] Cobertura de testes unitários ≥ 80% para `LoginCommandHandler`
- [ ] Documentação do endpoint atualizada no Swagger
- [ ] Testado manualmente no ambiente de staging
- [ ] Nenhuma credencial ou segredo exposto nos logs de aplicação";

        private const string Set1OptionB = @"## [FEAT] Endpoint de Login com Geração de JWT

**Tipo:** ✨ Feature
**Prioridade:** 🔴 Alta
**Sprint:** Sprint 8
**Story Points:** 5
**Responsável:** A definir

---

### Descrição

Criar o endpoint `POST /api/auth/login` que recebe e-mail e senha, valida as credenciais e retorna um JWT Bearer Token para uso nas chamadas subsequentes.

### Critérios de Aceite

- [ ] Endpoint `POST /api/auth/login` aceita `{ email, password }` e retorna `{ token, expiresAt }`
- [ ] Credenciais inválidas retornam HTTP 401
- [ ] Token JWT inclui claims de `userId` e `email`
- [ ] Senha nunca armazenada ou logada em texto plano

### Notas Técnicas

- Utilizar `System.IdentityModel.Tokens.Jwt` para geração do token
- Chave de assinatura configurada via `appsettings.json` na chave `Jwt:SecretKey`
- Middleware `AddAuthentication().AddJwtBearer()` configurado no `Program.cs` (camada API)

### Definition of Done

- [ ] Endpoint testado e retornando token válido para credenciais corretas
- [ ] PR aprovado com no mínimo 1 revisor
- [ ] Nenhum dado sensível exposto nos logs de aplicação";

        // ── Set 2 · Ticket de Feature: Autorização de Rotas ─────────────────────────────

        private const string Set2OptionA = @"## [FEAT] Autorização Baseada em Roles nas Rotas Protegidas

**Tipo:** ✨ Feature
**Prioridade:** 🔴 Alta
**Sprint:** Sprint 9
**Story Points:** 5
**Responsável:** A definir

---

### Descrição

Proteger as rotas sensíveis da API utilizando autorização baseada em roles (`Admin` e `User`). As roles devem ser emitidas como claims no JWT durante o login e validadas automaticamente pelo middleware do ASP.NET Core.

### Critérios de Aceite

- [ ] Role `User` emitida no JWT para todos os usuários autenticados
- [ ] Role `Admin` emitida no JWT apenas para usuários com perfil de administrador
- [ ] `POST /api/cards/confirm-final-ticket` protegido com `[Authorize(Roles = ""User,Admin"")]`
- [ ] `POST /api/integrations/trello/connect` protegido com `[Authorize(Roles = ""Admin"")]`
- [ ] Requisições sem token retornam HTTP 401
- [ ] Requisições com token mas sem a role exigida retornam HTTP 403

### Notas Técnicas (Clean Architecture)

- **Application:** `LoginCommandHandler` inclui o claim `role` no resultado retornado ao `IJwtTokenService`
- **Infrastructure:** `JwtTokenService` adiciona `ClaimTypes.Role` ao payload do JWT
- **API:** decorar os action methods com `[Authorize(Roles = ""..."")]` — nenhuma lógica de segurança nas camadas internas

### Definition of Done

- [ ] Código revisado e aprovado por no mínimo 2 desenvolvedores
- [ ] Cobertura de testes ≥ 80% para os casos de autorização
- [ ] Testado manualmente com tokens de roles distintas (Admin e User)
- [ ] Documentação dos endpoints atualizada no Swagger com os security schemes";

        private const string Set2OptionB = @"## [FEAT] Proteção Básica de Rotas com [Authorize]

**Tipo:** ✨ Feature
**Prioridade:** 🔴 Alta
**Sprint:** Sprint 9
**Story Points:** 3
**Responsável:** A definir

---

### Descrição

Adicionar proteção de autenticação às rotas sensíveis da API usando o atributo `[Authorize]` do ASP.NET Core, exigindo apenas que o usuário esteja autenticado (JWT válido), sem distinção de roles.

### Critérios de Aceite

- [ ] `POST /api/cards/confirm-final-ticket` retorna HTTP 401 para requisições sem token
- [ ] `POST /api/integrations/trello/connect` retorna HTTP 401 para requisições sem token
- [ ] Requisições com token JWT válido continuam funcionando normalmente
- [ ] Demais rotas (`POST /api/cards/process`, `GET /api/cards/context-cards`) permanecem públicas

### Notas Técnicas

- Adicionar `[Authorize]` nos action methods `ConfirmFinalTicket` e `ConnectTrello`
- Middleware `AddAuthentication().AddJwtBearer()` já deve estar configurado no `Program.cs` (pré-requisito da tarefa de autenticação)
- Nenhuma alteração necessária nas camadas Application, Infrastructure ou Domain

### Definition of Done

- [ ] Proteção testada com token ausente (401) e token válido (200)
- [ ] PR aprovado com no mínimo 1 revisor
- [ ] Nenhuma rota pública acidentalmente bloqueada";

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