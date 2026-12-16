# Cobertura de testes do frontend

Como medir a cobertura dos testes automatizados do frontend (React, Vitest, provedor v8) e ler o resultado.

## Como rodar

Pré-requisito: Node 20 ou superior. Na raiz do repositório:

```bash
scripts/coverage.sh frontend
```

O comando instala as dependências se `frontend/node_modules` não existir, roda `npm run test:coverage` (`vitest run --coverage`), copia o relatório para `coverage-report/frontend/` e gera a tabela por camada com `scripts/frontend-layers.mjs`. Leva cerca de 15 segundos.

Para rodar só os testes, sem cobertura: `cd frontend && npm test`.

Para rodar backend e frontend de uma vez: `scripts/coverage.sh` (equivale a `all`).

## Onde ver o resultado

| Arquivo | Conteúdo |
|---|---|
| `coverage-report/frontend/index.html` | Relatório navegável: pasta, arquivo e linha a linha |
| `coverage-report/frontend/Summary.md` | Tabela por camada (linhas, branches e funções) |
| `coverage-report/frontend/coverage-summary.json` | Totais por arquivo, em JSON |
| `coverage-report/frontend/cobertura-coverage.xml` | Resultado no formato Cobertura |

`coverage-report/` e `frontend/coverage/` estão no `.gitignore`.

## O que é medido

A configuração está em `frontend/vitest.config.ts` (chave `test.coverage`, que estende o `vite.config.ts`). Entram todos os arquivos `src/**/*.{ts,tsx}`, mesmo os que nenhum teste importa. Ficam de fora:

- `src/**/*.test.{ts,tsx}` e `src/test/**`: os próprios testes e seus utilitários.
- `src/main.tsx`: ponto de entrada.
- `src/vite-env.d.ts` e `src/types/**`: só declarações de tipo, sem código executável.

Os 40 arquivos de teste rodam no ambiente `node` do Vitest. Os componentes são renderizados com `renderToString` ou com um mini-DOM (`src/test/mockDom.ts`). Não há jsdom, então interações de clique dentro do navegador não são exercitadas.

## Resultados de referência

Medido em 15/12/2026 com 239 testes passando em 40 arquivos:

| Camada | Arquivos | Linhas | Branches | Funções |
|---|---:|---:|---:|---:|
| (raiz: App, theme) | 2 | 23,6% (13/55) | 0,0% (0/1) | 0,0% (0/1) |
| components | 18 | 75,3% (1214/1613) | 71,4% (95/133) | 25,4% (15/59) |
| hooks | 2 | 81,4% (149/183) | 56,4% (22/39) | 100,0% (3/3) |
| pages | 25 | 59,2% (1258/2125) | 80,1% (189/236) | 34,5% (19/55) |
| services | 2 | 90,6% (309/341) | 89,9% (89/99) | 89,5% (34/38) |
| store | 4 | 42,0% (47/112) | 86,4% (19/22) | 57,1% (8/14) |
| styles | 1 | 100,0% (136/136) | 70,0% (7/10) | - (0/0) |
| utils | 3 | 96,2% (50/52) | 97,2% (35/36) | 100,0% (9/9) |
| **Total** | 57 | **68,8%** (3176/4617) | 79,2% (456/576) | 49,2% (88/179) |

Como ler:

- A lógica de negócio do cliente (`services`, `utils`, `styles`) passa de 90%.
- A cobertura de funções (49,2%) é bem menor que a de linhas porque os testes renderizam componentes no servidor: o JSX é percorrido, mas os manipuladores de evento (`onClick`, `onChange`) não disparam. Isso pesa mais em `components` e `pages`.
- `pages` e `store` têm as menores coberturas de linhas, e `App.tsx` (roteamento) não tem teste.

## CI

O workflow `.github/workflows/coverage.yml` roda `scripts/coverage.sh frontend` em cada push na `main` e em cada PR. Ele só reporta: a tabela por camada aparece no resumo do job e o relatório HTML fica como artifact (`coverage-frontend`). Não há limite mínimo que derrube o build.

Cobertura do backend: [backend-coverage.md](backend-coverage.md).
