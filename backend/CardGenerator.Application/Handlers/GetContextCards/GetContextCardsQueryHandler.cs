using MediatR;
using CardGenerator.Application.Queries.GetContextCards;

namespace CardGenerator.Application.Handlers.GetContextCards
{
    public class GetContextCardsQueryHandler : IRequestHandler<GetContextCardsQuery, List<ContextCardResult>>
    {
        public async Task<List<ContextCardResult>> Handle(GetContextCardsQuery request, CancellationToken cancellationToken)
        {
            await Task.Delay(200, cancellationToken);

            return new List<ContextCardResult>
            {
                new ContextCardResult
                {
                    Id = "GCG-089",
                    Title = "Cadastro de Usuário com E-mail e Senha",
                    Description = "Implementado o fluxo de cadastro de novos usuários via POST /api/users/register. O endpoint valida unicidade do e-mail, aplica hash BCrypt na senha antes de persistir e retorna HTTP 201 com o id do usuário criado. A entidade User foi criada no Domain com as propriedades Id, Email e PasswordHash."
                },
                new ContextCardResult
                {
                    Id = "GCG-134",
                    Title = "Fluxo de Recuperação de Senha por E-mail",
                    Description = "Criado o fluxo de reset de senha em duas etapas: POST /api/auth/forgot-password gera um token temporário (válido por 15 minutos) e envia por e-mail; POST /api/auth/reset-password valida o token e persiste o novo hash BCrypt. Tokens expirados ou já utilizados retornam HTTP 400."
                },
                new ContextCardResult
                {
                    Id = "GCG-156",
                    Title = "Auditoria e Bloqueio de Tentativas de Login Maliciosas",
                    Description = "Implementado rate limiting no endpoint POST /api/auth/login: após 5 tentativas com credenciais inválidas em 1 minuto o IP é bloqueado por 10 minutos e retorna HTTP 429. Cada tentativa malsucedida é registrada na tabela LoginAuditLogs com timestamp, IP de origem e e-mail utilizado."
                },
                new ContextCardResult
                {
                    Id = "GCG-201",
                    Title = "Componente de Formulário de Login (React)",
                    Description = "Criado o componente LoginForm em React com campos de e-mail e senha, botão de exibir/ocultar senha, validação de formato de e-mail no client-side e feedback visual de erro inline. O estado de loading é exibido durante o envio e o usuário é redirecionado para /dashboard após resposta bem-sucedida."
                },
                // new ContextCardResult
                // {
                //     Id = "GCG-218",
                //     Title = "Página de Perfil do Usuário — Exibição e Edição de Dados",
                //     Description = "Implementada a rota /perfil no frontend exibindo nome, e-mail e data de cadastro do usuário. Permite editar nome e e-mail, exigindo confirmação de senha para salvar alterações. Os dados são carregados via GET /api/users/me e atualizados via PATCH /api/users/me."
                // }
            };
        }
    }
}
