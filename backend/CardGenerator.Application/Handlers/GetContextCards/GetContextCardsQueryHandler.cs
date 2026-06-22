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
                    Id = "CTX-001",
                    Title = "Autenticação e Autorização",
                    Description = "O sistema utiliza JWT Bearer Tokens para autenticação. Tokens de acesso expiram em 24 horas e refresh tokens em 7 dias. Suporte a login via e-mail/senha e provedores OAuth2 (Google, GitHub)."
                },
                new ContextCardResult
                {
                    Id = "CTX-002",
                    Title = "Arquitetura do Sistema",
                    Description = "Aplicação construída com .NET (Clean Architecture) no backend e React no frontend. Comunicação via REST API. Deploy realizado em containers Docker orquestrados pelo Kubernetes."
                },
                new ContextCardResult
                {
                    Id = "CTX-003",
                    Title = "Padrões de Código e Convenções",
                    Description = "O projeto segue os princípios SOLID e Clean Code. Commits no padrão Conventional Commits. Cobertura mínima de testes exigida de 80%. PRs precisam de aprovação de pelo menos 2 revisores."
                },
                new ContextCardResult
                {
                    Id = "CTX-004",
                    Title = "Banco de Dados e Persistência",
                    Description = "PostgreSQL como banco de dados principal. ORM Entity Framework Core com Migrations versionadas. Redis para caching de sessões e respostas de API com alta frequência de acesso."
                },
                new ContextCardResult
                {
                    Id = "CTX-005",
                    Title = "Integrações com Serviços Externos",
                    Description = "Integração com API de pagamentos Stripe. Envio de e-mails via SendGrid. Notificações push via Firebase Cloud Messaging (FCM). Todas as chaves armazenadas no Azure Key Vault."
                }
            };
        }
    }
}
