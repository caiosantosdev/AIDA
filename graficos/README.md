# Gráficos da avaliação experimental

Gera as figuras e a tabela do capítulo de Avaliação Experimental do TCC a partir
das respostas do formulário (`forms/avaliacao.csv`), usando [Altair](https://altair-viz.github.io/).

## Instalação

```bash
python3 -m venv graficos/.venv
graficos/.venv/bin/pip install -r graficos/requirements.txt
```

## Uso

Da raiz do repositório:

```bash
graficos/.venv/bin/python graficos/gerar_graficos.py
```

Opções: `--csv <arquivo>` (padrão `forms/avaliacao.csv`) e `--saida <pasta>`
(padrão `article/figuras/avaliacao`).

## Saídas (em `article/figuras/avaliacao/`)

| Arquivo | Conteúdo |
|---|---|
| `likert_fluxo_ancoragem.*` | Q1 a Q8: fluxo de interação e ancoragem no contexto (sem título) |
| `likert_invest.*` | Q9 a Q14: heurísticas INVEST (sem título) |
| `likert_criterios_estrutura_prontidao.*` | Q15 a Q20: critérios, estrutura e prontidão (sem título) |
| `likert_por_pergunta.*` | As 20 afirmações em uma única figura, com título |
| `mapa_respondentes.*` | Mapa de calor participante × afirmação |
| `tabela_estatisticas.tex` | Tabela LaTeX (`\input` no `main.tex`) |
| `estatisticas.csv` | Estatísticas por afirmação |
| `resumo.txt` | Números citados no texto (médias, % de concordância e contagens) |

Cada gráfico sai em `.pdf` (LaTeX), `.png` e `.html` (interativo, com tooltip).

## Tratamento dos dados

- Escala codificada de 1 (Discordo totalmente) a 5 (Concordo totalmente).
- "Não se aplica" e respostas em branco são excluídas do cálculo de cada afirmação.
- % de concordância = Concordo + Concordo totalmente sobre as respostas válidas.
- A análise é descritiva, por afirmação: não há escores agregados nem medidas de consistência interna.
- O agrupamento das afirmações em dimensões e os rótulos curtos ficam nos
  dicionários `DIMENSOES` e `ROTULOS` no início do script.

Se o CSV mudar, rode o script de novo e confira os números citados no texto
do capítulo contra o `resumo.txt`.
