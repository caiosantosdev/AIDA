# TCC - Caio Santos de Souza 

(Não mais presente em ambiente produtivo)

### Proof of Concept - Card Generator (AIDA)

> **Quer só rodar o projeto?** Vá direto para [Como executar o projeto](#como-executar-o-projeto) (do zero, com Docker, e como trocar o modelo de LLM).

Esse repositório versiona a implementação concreta da arquitetura proposta no Trabalho de Conclusão de Curso de Caio Santos de Souza.

O projeto consiste em um gerador de artefatos ágeis (cards, tratados no sistema como *tickets*) com auxílio de Inteligência Artificial (LLMs). Para reduzir ambiguidades e alucinações, o contexto não vem de um banco vetorial: a própria LLM formula perguntas ao usuário, em dois momentos, e as respostas ficam armazenadas e são reinseridas na janela de contexto da LLM nas gerações seguintes:

1. **Criação do projeto:** a partir do nome, do escopo técnico (Frontend, Backend ou Infraestrutura) e da descrição, a LLM gera perguntas sobre o projeto. As respostas viram o *contexto do projeto*.
2. **Escrita de cada demanda:** com o contexto do projeto na janela de contexto, a LLM formula perguntas sobre a funcionalidade (*Grill Me*, até 2 rodadas, respostas opcionais) e, em seguida, gera duas opções de ticket para comparação lado a lado (Opção A e Opção B). O usuário escolhe, edita e confirma a versão final.

RAG (recuperação sobre o histórico de tickets) não faz parte da PoC; consta como trabalho futuro no artigo.

### Organização:

##### Backend:
- Desenvolvido com a plataforma .NET 10, utilizando Clean Architecture para a separação de camadas (API, Application, Infrastructure e Domain).
- Padrão de projeto utilizado é o MediatR, para a criação de commands, queries e handlers.
- O projeto faz o uso abstrato do conceito de Ports And Adapters, para permitir o desacoplamento das unidades de execução do projeto, como a persistência (repositórios sobre PostgreSQL) e a comunicação com a LLM utilizada (`ILlmClient`).
- Autenticação com JWT (access token + refresh token com rotação) e persistência com Entity Framework Core + PostgreSQL.

##### Frontend:
- Desenvolvido em React, com uso de TypeScript.
- Biblioteca de componentes utilizada é a Material UI (MUI).
- Para o gerenciamento de estado, é utilizado o zustand.
- Para o roteamento, é utilizado o React Router DOM.

##### Infraestrutura:
- `docker-compose.yml` sobe três serviços: PostgreSQL (`pgvector/pgvector:pg17`), backend e frontend.
- Toda a configuração sensível e a escolha da LLM são feitas por variáveis de ambiente, em um único arquivo `.env` na raiz.

---

## Como executar o projeto

Este guia assume uma máquina sem nada instalado e usa apenas Docker; não é preciso instalar .NET, Node.js nem PostgreSQL.

### 1. Pré-requisitos

| Ferramenta | Observação |
|---|---|
| [Git](https://git-scm.com/downloads) | Para clonar o repositório |
| [Docker](https://docs.docker.com/get-docker/) com Docker Compose v2 | Docker Desktop (macOS/Windows) ou Docker Engine + plugin compose (Linux). Teste: `docker compose version` |
| Chave de API de um provedor de LLM (opcional) | Por padrão, [DeepSeek](https://platform.deepseek.com/api_keys). Sem chave, o sistema usa um *mock* (veja [Modo mock](#modo-mock-sem-chave-de-api)) |
| `openssl` e `curl` (opcionais) | Para gerar segredos e criar o primeiro usuário. Alternativas: qualquer gerador de string aleatória e cliente HTTP |

Portas usadas (precisam estar livres): **5432** (PostgreSQL), **5299** (API) e **5173** (frontend).

### 2. Clonar e criar o `.env`

```bash
git clone <url-do-repositório> aida
cd aida
cp .env.example .env
```

Edite o `.env` (na **raiz** do repositório; é o único arquivo que o Docker Compose lê). Valores mínimos para funcionar:

1. `Auth__JwtSecret`: gere com `openssl rand -base64 48` (mínimo de 32 caracteres; sem isso a API **não inicia**).
2. `Auth__RegistrationKey`: gere com `openssl rand -hex 24`. É a chave que permite criar o primeiro usuário.
3. `LLM__APIKEY`: cole a chave do provedor, ou deixe **vazio** para usar o mock.

> O `.env` está no `.gitignore`. Nunca versione chaves reais.

### 3. Subir com Docker

```bash
docker compose up --build
```

Na primeira execução o Docker baixa as imagens e restaura os pacotes (alguns minutos). O backend só inicia depois que o PostgreSQL estiver saudável e **aplica as migrações automaticamente** (o compose define `ASPNETCORE_ENVIRONMENT=Development`). Está pronto quando o log do backend mostrar `Now listening on: http://[::]:8080`.

| Serviço | URL |
|---|---|
| Frontend | http://localhost:5173 |
| API | http://localhost:5299/api |
| OpenAPI (só em Development) | http://localhost:5299/openapi/v1.json |
| PostgreSQL | `localhost:5432`, banco `aida`, usuário e senha `postgres` |

O código-fonte é montado como volume: o backend usa `dotnet watch` e o frontend usa o servidor do Vite, então edições locais recarregam sozinhas.

Comandos úteis:

```bash
docker compose up -d                 # sobe em segundo plano
docker compose logs -f backend       # logs da API (mostra qual cliente de LLM foi registrado)
docker compose down                  # para os contêineres (mantém o banco)
docker compose down -v               # para e APAGA o banco (volume postgres_data)
docker compose up -d --force-recreate backend   # reaplica mudanças feitas no .env
```

> Mudou o `.env`? Variáveis só são lidas na criação do contêiner: rode `docker compose up -d --force-recreate backend`.
> Ao usar Docker, **não crie** `backend/.env`: o diretório é montado em `/app` e o arquivo seria lido como fonte extra para variáveis vazias.

### 4. Criar o primeiro usuário

O sistema não tem usuário inicial. Há duas formas:

**Opção 1: cadastro administrativo (usa `Auth__RegistrationKey`).** A API gera uma senha temporária e a devolve na resposta:

```bash
curl -X POST http://localhost:5299/api/auth/register \
  -H "Content-Type: application/json" \
  -H "X-Registration-Key: <valor de Auth__RegistrationKey>" \
  -d '{"email":"voce@exemplo.com"}'
# => {"email":"voce@exemplo.com","password":"<senha-temporária>"}
```

Respostas: `404` se `Auth__RegistrationKey` estiver vazia, `401` se o header estiver ausente ou errado, `409` se o e-mail já existir.

**Opção 2: cadastro público (feature flag).** A tela `/signup` fica bloqueada (`403`) até a flag `public-registration` ser aberta no banco. A flag é de *runtime* (sem redeploy; o cache dura até 30 s):

```bash
# abrir
docker compose exec postgres psql -U postgres -d aida -c \
  "UPDATE feature_flags SET is_enabled = true, updated_at = now() WHERE key = 'public-registration';"
# fechar: troque true por false
```

Depois acesse http://localhost:5173/signup. A senha escolhida precisa ter no mínimo 8 caracteres, com ao menos uma letra e um número.

### 5. Usar a aplicação

1. Entre em http://localhost:5173/login com o e-mail e a senha.
2. **Crie um projeto:** informe nome, escopo técnico (Frontend, Backend ou Infraestrutura) e descrição.
3. **Responda as perguntas de contexto** geradas pela LLM sobre o projeto (arquitetura, tecnologias, regras de negócio). Elas ficam salvas e acompanham todas as demandas do projeto.
4. **Crie uma demanda (chat)** descrevendo em linguagem natural o que precisa ser feito.
5. **Responda o Grill Me:** perguntas de esclarecimento sobre a demanda (até 2 rodadas; respostas opcionais).
6. **Compare as Opções A e B** de cada ticket lado a lado, edite se quiser e escolha uma.
7. Veja o resultado final dos tickets escolhidos e use o *Preview* para ler o Markdown formatado.

### 6. Referência de variáveis de ambiente

Todas são lidas pelo backend. Em .NET, `__` (dois sublinhados) equivale a `:` na hierarquia de configuração (`LLM__MODEL` = `Llm:Model`; os nomes não diferenciam maiúsculas de minúsculas). A precedência é: variável de ambiente > `appsettings.{Environment}.json` > `appsettings.json`.

#### Autenticação (obrigatórias)

| Variável | Padrão | Descrição |
|---|---|---|
| `Auth__JwtSecret` | nenhum | Segredo de assinatura dos JWT. **Mínimo de 32 caracteres**; ausente ou curto = a API falha ao iniciar. Trocar o valor invalida todos os tokens emitidos. |
| `Auth__RegistrationKey` | vazio | Chave aceita no header `X-Registration-Key` de `POST /api/auth/register`. Vazia = rota desabilitada (`404`). |

#### LLM

| Variável | Padrão | Descrição |
|---|---|---|
| `LLM__APIKEY` | vazio | Chave de API (enviada como `Authorization: Bearer`). **Vazia = `MockLlmClient`.** Alternativas aceitas, nesta ordem de prioridade após `LLM__APIKEY`: `DEEPSEEK_API_KEY`, `LLM_API_KEY`. |
| `LLM__BASEURL` | `https://api.deepseek.com` | URL base do provedor. A API chama `{BASEURL}/chat/completions` (se a URL já terminar com `/chat/completions`, é usada como está). |
| `LLM__MODEL` | `deepseek-flash` | Identificador do modelo enviado no campo `model`. |
| `LLM__MAXTOKENS` | `65536` | `max_tokens` por resposta. Deve respeitar o limite de saída do modelo escolhido. Se a resposta for truncada (`finish_reason=length`), a requisição falha com erro explicando o limite. |
| `LLM__TIMEOUTSECONDS` | `240` | Tempo máximo por chamada. |
| `LLM__RETRYATTEMPTS` | `3` | Novas tentativas em erro de rede, timeout, HTTP 429 e 5xx (backoff exponencial com jitter). |
| `LLM__INITIALRETRYDELAYMS` | `1000` | Atraso inicial do backoff, em ms. |
| `LLM__PROVIDER` | `DeepSeek` | **Apenas informativa hoje:** não seleciona o adaptador. O único cliente real é `DeepSeekLlmClient`, que fala o protocolo `chat/completions` (veja [como trocar o modelo](#como-trocar-o-modelo-de-llm)). |

O `docker-compose.yml` declara explicitamente `LLM__PROVIDER`, `LLM__MODEL`, `LLM__APIKEY`, `LLM__BASEURL`, `LLM__MAXTOKENS` e `LLM__TIMEOUTSECONDS` (com os padrões acima caso faltem no `.env`). As demais (`LLM__RETRYATTEMPTS`, `LLM__INITIALRETRYDELAYMS`, `Tickets__EnabledTypes__N`) chegam ao contêiner porque o compose repassa todo o `.env` (`env_file`).

#### Tickets

| Variável | Padrão | Descrição |
|---|---|---|
| `Tickets__EnabledTypes__N` (N = 0, 1, 2, 3) | os 4 tipos do `appsettings.json` | Tipos de ticket que a LLM pode gerar: `Feature`, `Bug`, `Spike`, `Tarefa Técnica`. |

Atenção: arrays do `appsettings.json` são **mesclados por índice** com as variáveis. `Tickets__EnabledTypes__0=Feature` sozinho **não** restringe a lista (continuam Bug, Spike e Tarefa Técnica). Para usar só `Feature`, zere os demais índices (como no `.env.example`):

```env
Tickets__EnabledTypes__0=Feature
Tickets__EnabledTypes__1=
Tickets__EnabledTypes__2=
Tickets__EnabledTypes__3=
```

Para escolher dois tipos, por exemplo: `__0=Feature`, `__1=Bug`, `__2=` e `__3=` vazios. A forma separada por vírgula (`Tickets__EnabledTypes=Feature,Bug`) é ignorada enquanto o `appsettings.json` define a lista.

#### Banco de dados

| Variável | Padrão | Descrição |
|---|---|---|
| `ConnectionStrings__DefaultConnection` | `Host=postgres;Port=5432;Database=aida;Username=postgres;Password=postgres` | String de conexão Npgsql. É **fixada no `docker-compose.yml`** e sobrepõe qualquer valor do `.env`; para mudar o banco, edite o compose. |

As credenciais do PostgreSQL (`postgres`/`postgres`, banco `aida`) e as portas (5432, 5299, 5173) estão **fixas no `docker-compose.yml`**, não no `.env`. Para mudá-las, edite o compose (inclusive `VITE_API_URL` do frontend e a connection string do backend, que devem permanecer coerentes).

#### ASP.NET Core (definidas no `docker-compose.yml`)

| Variável | Valor | Efeito |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Development` | Habilita o OpenAPI e **aplica as migrações automaticamente** ao iniciar. Em outro ambiente, aplique o `backend/migrate.sql` (script idempotente) manualmente. |
| `ASPNETCORE_HTTP_PORTS` | `8080` | Porta interna do contêiner (publicada como 5299). |
| `DOTNET_USE_POLLING_FILE_WATCHER` | `true` | Faz o `dotnet watch` detectar mudanças em volumes montados. |

#### Frontend

| Variável | Padrão | Descrição |
|---|---|---|
| `VITE_API_URL` | `http://localhost:5299/api` | URL base da API. É lida em tempo de build/dev pelo Vite (no compose já vem definida). Em deploy estático (ex.: Vercel, com `vercel.json` de SPA), defina-a no build apontando para a API pública. |

> A API libera CORS para qualquer origem (`AllowAnyOrigin`), então não há variável de CORS a ajustar. Restrinja isso em `Program.cs` antes de expor publicamente.

### Modo mock (sem chave de API)

Com `LLM__APIKEY` (e `DEEPSEEK_API_KEY`) vazios, a API registra o `MockLlmClient` e o log mostra `[AVISO] Chave de API da LLM não configurada ... Utilizando MockLlmClient`. O fluxo completo funciona com respostas fixas, útil para conhecer a interface sem custo. Com chave, o log mostra `[INFO] Chave de API configurada. Registrando DeepSeekLlmClient (Modelo: ..., Endpoint: ...)`. Confira com `docker compose logs backend`.

### Como trocar o modelo de LLM

O modelo é escolhido **somente por variáveis de ambiente**; nenhuma recompilação é necessária (apenas `docker compose up -d --force-recreate backend`).

**1. Outro modelo do mesmo provedor (DeepSeek):** altere `LLM__MODEL` no `.env`.

```env
LLM__MODEL=deepseek-chat
```

**2. Outro provedor compatível com a API de *chat completions* da OpenAI:** altere `LLM__BASEURL`, `LLM__MODEL` e `LLM__APIKEY`.

```env
# exemplo (OpenAI)
LLM__BASEURL=https://api.openai.com/v1
LLM__MODEL=gpt-4o-mini
LLM__APIKEY=sk-...
LLM__MAXTOKENS=16384

# exemplo (OpenRouter)
LLM__BASEURL=https://openrouter.ai/api/v1
LLM__MODEL=<provedor>/<modelo>

# exemplo (modelo local via Ollama rodando no host; o contêiner acessa o host por host.docker.internal)
LLM__BASEURL=http://host.docker.internal:11434/v1
LLM__MODEL=<modelo-baixado>
LLM__APIKEY=qualquer-valor-nao-vazio
```

O que o provedor precisa aceitar, pois é o que o `DeepSeekLlmClient` envia em `POST {BASEURL}/chat/completions`:

- cabeçalho `Authorization: Bearer <LLM__APIKEY>`;
- corpo com `model`, `messages` (`system` + `user`), `temperature: 0.2`, `max_tokens` e `response_format: {"type": "json_object"}` (as respostas da LLM são lidas como JSON);
- resposta no formato `choices[0].message.content` e `choices[0].finish_reason`.

Ajuste `LLM__MAXTOKENS` ao limite de saída do modelo (valores acima do limite costumam gerar HTTP 400) e `LLM__TIMEOUTSECONDS` à latência dele (modelos com raciocínio estendido são mais lentos).

> Verificado na PoC e no artigo: somente DeepSeek (`deepseek-flash`). Os exemplos para outros provedores seguem a compatibilidade do protocolo e **não foram testados** aqui. Modelos que rejeitam `temperature` ou `max_tokens` (por exemplo, alguns modelos de raciocínio da OpenAI, que exigem `max_completion_tokens`) exigem ajustar o payload em `backend/CardGenerator.Infrastructure/Llm/DeepSeekLlmClient.cs`. As mensagens de erro desse cliente citam "DeepSeek" independentemente do provedor configurado.

**3. Provedor com API diferente (Anthropic, Gemini nativo etc.):** implemente um novo adaptador da porta `ILlmClient` (`CardGenerator.Infrastructure/Llm/ILlmClient.cs`, método `CompleteAsync(systemPrompt, userPrompt, ct)` que devolve a string JSON) e registre-o em `CardGenerator.Infrastructure/DependencyInjection.cs` no lugar do `DeepSeekLlmClient`. Nenhuma outra camada muda; é o ganho do desacoplamento por Ports and Adapters descrito no artigo. Como `LLM__PROVIDER` ainda não seleciona o adaptador, a troca de classe é feita nesse registro.

**4. Ajustar o comportamento sem trocar de modelo:** as instruções enviadas à LLM são arquivos Markdown embutidos no assembly, em `backend/CardGenerator.Infrastructure/Prompts/` (`OnboardingInstruction.md`, `GrillMeInstruction.md`, `GrillMeRound2Instruction.md`, `TicketInstruction.md` e um `TicketTemplate.<Tipo>.md` por tipo de ticket). Edite-os; com o Docker em modo `dotnet watch` a API recompila sozinha.

### 7. Testes

Com os contêineres no ar:

```bash
docker compose exec backend dotnet test CardGenerator.slnx   # backend (Domain, API, Infrastructure)
docker compose exec frontend npm test                        # frontend (Vitest)
docker compose exec frontend npm run build                   # checagem de tipos + build de produção
```

#### Cobertura de testes

Para medir a cobertura de testes (linhas e branches, por camada), rode na raiz do repositório, fora do Docker:

```bash
scripts/coverage.sh            # backend e frontend; aceita também `backend` ou `frontend`
```

O relatório HTML e a tabela por camada ficam em `coverage-report/`. O passo a passo, os critérios de medição e os resultados de referência estão em [backend-coverage.md](backend-coverage.md) e [frontend-coverage.md](frontend-coverage.md).

### 8. Problemas comuns

| Sintoma | Causa e solução |
|---|---|
| Contêiner `aida-backend` encerra com `Auth__JwtSecret configuration is missing or fewer than 32 characters` | Defina `Auth__JwtSecret` com 32+ caracteres no `.env` e recrie o backend. |
| `404` em `/api/auth/register` | `Auth__RegistrationKey` está vazia. |
| `403` em `/api/auth/signup` | Cadastro público fechado; abra a flag (seção 4, opção 2) e aguarde até 30 s. |
| Gerações falham com "Chave de API ... inválida (HTTP 401)" | `LLM__APIKEY` com valor errado ou de exemplo. Corrija, ou deixe **vazia** para o mock. |
| Erro HTTP 402 | Sem saldo na conta do provedor. |
| Erro HTTP 429 / timeouts | Limite de requisições ou lentidão do provedor; aumente `LLM__TIMEOUTSECONDS` ou aguarde (já há novas tentativas automáticas). |
| "resposta ... truncada por exceder o limite de tokens" | Aumente `LLM__MAXTOKENS` (se o modelo permitir) ou simplifique a demanda. |
| `port is already allocated` (5432, 5299 ou 5173) | Outro processo usa a porta; pare-o. Um PostgreSQL local na 5432 é o caso mais comum. |
| Mudei o `.env` e nada mudou | `docker compose up -d --force-recreate backend`. |
| Quero um banco limpo | `docker compose down -v` e suba novamente. |
| Frontend não alcança a API | Confira `VITE_API_URL` e se a API responde em http://localhost:5299/api/config. |
