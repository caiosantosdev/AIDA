# Cobertura de testes do backend

Como medir a cobertura dos testes automatizados do backend (.NET 10, xUnit, coverlet) e ler o resultado.

## Como rodar

Pré-requisitos: .NET SDK 10 e Node 20 ou superior (usado só para gerar a tabela por camada). Na raiz do repositório:

```bash
scripts/coverage.sh backend
```

O comando faz, em ordem:

1. `dotnet tool restore`: instala o ReportGenerator na versão fixada em `.config/dotnet-tools.json`.
2. `dotnet test backend/CardGenerator.slnx --settings backend/cov.runsettings`: roda os três projetos de teste (Domain, Infrastructure e API) com o coletor coverlet. Cada projeto gera um `coverage.cobertura.xml`.
3. `reportgenerator`: une os três XMLs em um relatório único (HTML + `Cobertura.xml`).
4. `scripts/backend-layers.mjs`: gera a tabela por camada em `Summary.md`.

A execução leva cerca de 2 minutos, quase todos nos testes de integração da API. Não precisa de Postgres: os testes de integração usam `UseInMemoryDatabase`.

Para rodar só os testes, sem cobertura: `dotnet test backend/CardGenerator.slnx`.

## Onde ver o resultado

| Arquivo | Conteúdo |
|---|---|
| `coverage-report/backend/index.html` | Relatório navegável: camada, classe e linha a linha (verde coberta, vermelha não coberta) |
| `coverage-report/backend/Summary.md` | Tabela por camada (linhas e branches) |
| `coverage-report/backend/Cobertura.xml` | Resultado unido, no formato Cobertura |
| `coverage-report/backend/raw/` | XMLs brutos, um por projeto de teste |

A pasta `coverage-report/` está no `.gitignore`.

## O que é medido

Os três projetos de teste cobrem camadas diferentes, e cada um mede os assemblies que o código exercita. O número só é válido depois da união:

| Projeto de teste | Foco |
|---|---|
| `CardGenerator.Domain.Tests` | Regras e entidades do domínio (testes unitários) |
| `CardGenerator.Infrastructure.Tests` | Repositórios, cliente de LLM, hash de senha e serviços (testes com o banco em memória e clientes simulados) |
| `CardGenerator.API.Tests` | Controllers, autenticação e fluxos completos via HTTP, com `WebApplicationFactory` (testes de integração) |

As regras de medição estão em `backend/cov.runsettings`. Ficam de fora:

- `**/Migrations/**`: código gerado pelo EF Core.
- `**/obj/**` e tipos marcados com `[GeneratedCode]` ou `[CompilerGenerated]`: código gerado em tempo de compilação.
- `**/Program.cs`: ponto de entrada, sem lógica própria.
- Os próprios assemblies de teste.

DTOs, comandos e records entram na conta.

## Resultados de referência

Medido em 15/12/2026 com 359 testes passando (111 Domain, 162 Infrastructure, 86 API):

| Camada | Arquivos | Linhas | Branches |
|---|---:|---:|---:|
| API | 8 | 91,5% (43/47) | 90,9% (40/44) |
| Application | 34 | 97,1% (303/312) | 36,4% (8/22) |
| Domain | 21 | 93,8% (379/404) | 92,5% (98/106) |
| Infrastructure | 27 | 88,6% (854/964) | 70,2% (139/198) |
| **Total** | 90 | **91,4%** (1579/1727) | 77,0% (285/370) |

Como ler:

- **Cobertura de linhas** mede quantas linhas executáveis rodaram durante os testes. **Cobertura de branches** mede quantas ramificações (`if`, `switch`, `?:`, `&&`) foram percorridas nos dois sentidos.
- A camada Application tem poucos branches (22 no total), então o percentual de branches dela (36,4%) pesa pouco no resultado geral.
- Rodar só um projeto de teste dá um número baixo e enganoso. Só o `Infrastructure.Tests` isolado marca 27,7%, porque os 86 testes da API ficam de fora.

Lacunas conhecidas (0% de linhas), que a medição expõe:

- `IntegrationsController` e `ConnectTrelloCommandHandler`: integração com o Trello, sem teste.
- `AppDbContextFactory`: usada só em tempo de design pelo `dotnet ef`.
- `MockIaService` (36,9%): implementação de simulação do serviço de IA, só parcialmente exercitada.

## CI

O workflow `.github/workflows/coverage.yml` roda `scripts/coverage.sh backend` em cada push na `main` e em cada PR. Ele só reporta: a tabela por camada aparece no resumo do job e o relatório HTML fica como artifact (`coverage-backend`). Não há limite mínimo que derrube o build.

Cobertura do frontend: [frontend-coverage.md](frontend-coverage.md).
