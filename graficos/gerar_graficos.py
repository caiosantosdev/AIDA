"""Gera os gráficos e tabelas da avaliação experimental do AIDA.

Lê as respostas do formulário (escala Likert de 5 pontos) e produz:

  1. likert_fluxo_ancoragem                barras divergentes de Q1 a Q8 (sem título)
  2. likert_invest                         barras divergentes de Q9 a Q14 (sem título)
  3. likert_criterios_estrutura_prontidao  barras divergentes de Q15 a Q20 (sem título)
  4. likert_por_pergunta     as 20 afirmações em uma única figura, com título
  5. mapa_respondentes       mapa de calor respondente x afirmação

As figuras 1 a 3 compartilham o mesmo eixo x, para que possam ser comparadas.

Cada gráfico é salvo em PDF (para o LaTeX), PNG e HTML (interativo, com tooltip).
Também são gerados:
  - tabela_estatisticas.tex  tabela descritiva por afirmação (\\input no main.tex)
  - estatisticas.csv         a mesma tabela em CSV
  - resumo.txt               números de apoio para a escrita do texto

Uso (a partir da raiz do repositório):
    graficos/.venv/bin/python graficos/gerar_graficos.py
    graficos/.venv/bin/python graficos/gerar_graficos.py --csv forms/avaliacao.csv --saida article/figuras/avaliacao
"""

from __future__ import annotations

import argparse
import math
import re
from pathlib import Path

import altair as alt
import pandas as pd

RAIZ = Path(__file__).resolve().parent.parent
CSV_PADRAO = RAIZ / "forms" / "avaliacao.csv"
SAIDA_PADRAO = RAIZ / "article" / "figuras" / "avaliacao"

# ---------------------------------------------------------------------------
# Escala e paleta
# ---------------------------------------------------------------------------

ESCALA = ["Discordo totalmente", "Discordo", "Neutro", "Concordo", "Concordo totalmente"]
PONTOS = {rotulo: i + 1 for i, rotulo in enumerate(ESCALA)}
NAO_SE_APLICA = "Não se aplica"
SEM_RESPOSTA = "Sem resposta"

# Paleta divergente vermelho <-> azul com ponto médio cinza neutro.
# Cada braço foi validado como rampa ordinal (monotônica, um matiz, contraste >= 2:1).
CORES = {
    "Discordo totalmente": "#c4302f",
    "Discordo": "#f09a99",
    "Neutro": "#d9d8d3",
    "Concordo": "#86b6ef",
    "Concordo totalmente": "#1c5cab",
}
COR_NA = "#ffffff"
TEXTO_PRIMARIO = "#0b0b0b"
TEXTO_SECUNDARIO = "#52514e"
GRADE = "#e4e3df"
COR_SERIE = "#2a78d6"

FONTE = "Helvetica"

# ---------------------------------------------------------------------------
# Metadados das afirmações
# ---------------------------------------------------------------------------

# Rótulo curto de cada afirmação (Q1..Q20), usado nos eixos.
ROTULOS = {
    1: "Cadastro do projeto é intuitivo",
    2: "Perguntas contextualizam o projeto",
    3: "Perguntas apontam lacunas reais",
    4: "Esclarecimento ágil (até 2 rodadas)",
    5: "Opções A/B ajudam na escolha",
    6: "Reduz o esforço de escrita",
    7: "Reflete restrições técnicas",
    8: "Fiel ao informado (sem suposições)",
    9: "Independente (I)",
    10: "Negociável (N)",
    11: "Valioso (V)",
    12: "Estimável (E)",
    13: "Pequeno (S)",
    14: "Quebra coerente da demanda",
    15: "Critérios claros e verificáveis (T)",
    16: "Critérios cobrem regras e bordas",
    17: "Classifica o tipo do card",
    18: "Formatação legível e padronizada",
    19: "Consistência entre sessões",
    20: "Uso direto com pouca edição",
}

# Agrupamento das afirmações em dimensões de qualidade.
DIMENSOES = {
    "Fluxo de interação": [1, 2, 3, 4, 5, 6],
    "Ancoragem no contexto": [7, 8],
    "Heurísticas INVEST": [9, 10, 11, 12, 13, 14],
    "Critérios de aceitação": [15, 16],
    "Estrutura e padronização": [17, 18, 19],
    "Prontidão para uso": [20],
}

DIMENSAO_DE = {q: d for d, qs in DIMENSOES.items() for q in qs}
ORDEM_DIMENSOES = list(DIMENSOES)

# Figuras sem título usadas no texto: cada uma reúne as dimensões discutidas em
# uma mesma subseção do capítulo de avaliação.
FIGURAS_POR_GRUPO = {
    "likert_fluxo_ancoragem": ["Fluxo de interação", "Ancoragem no contexto"],
    "likert_invest": ["Heurísticas INVEST"],
    "likert_criterios_estrutura_prontidao": ["Critérios de aceitação", "Estrutura e padronização",
                                             "Prontidão para uso"],
}


# ---------------------------------------------------------------------------
# Carga e preparação dos dados
# ---------------------------------------------------------------------------


def numero_da_pergunta(cabecalho: str) -> int:
    m = re.match(r"\s*(\d+)\s*-", cabecalho)
    if not m:
        raise ValueError(f"Cabeçalho sem número de pergunta: {cabecalho!r}")
    return int(m.group(1))


def carregar(caminho: Path) -> tuple[pd.DataFrame, dict[int, str]]:
    """Retorna o formato longo (respondente, pergunta, resposta, valor) e os enunciados."""
    bruto = pd.read_csv(caminho, dtype=str, keep_default_na=False)
    colunas = [c for c in bruto.columns if re.match(r"\s*\d+\s*-", c)]
    enunciados = {numero_da_pergunta(c): re.sub(r"^\s*\d+\s*-\s*", "", c).strip() for c in colunas}

    largo = bruto[colunas].copy()
    largo.columns = [numero_da_pergunta(c) for c in colunas]
    largo.insert(0, "respondente", [f"R{i + 1:02d}" for i in range(len(largo))])

    longo = largo.melt(id_vars="respondente", var_name="pergunta", value_name="resposta")
    longo["pergunta"] = longo["pergunta"].astype(int)
    longo["resposta"] = longo["resposta"].str.strip().replace("", SEM_RESPOSTA)

    desconhecidas = set(longo["resposta"]) - set(ESCALA) - {NAO_SE_APLICA, SEM_RESPOSTA}
    if desconhecidas:
        raise ValueError(f"Respostas fora da escala: {sorted(desconhecidas)}")

    longo["valor"] = longo["resposta"].map(PONTOS)  # NaN para N/A e sem resposta
    longo["dimensao"] = longo["pergunta"].map(DIMENSAO_DE)
    longo["codigo"] = "Q" + longo["pergunta"].astype(str)
    longo["rotulo"] = longo["codigo"] + " · " + longo["pergunta"].map(ROTULOS)
    return longo, enunciados


def estatisticas_por_pergunta(longo: pd.DataFrame) -> pd.DataFrame:
    linhas = []
    for q, g in longo.groupby("pergunta"):
        v = g["valor"].dropna()
        contagem = g["resposta"].value_counts()
        linhas.append(
            {
                "pergunta": q,
                "codigo": f"Q{q}",
                "rotulo": ROTULOS[q],
                "dimensao": DIMENSAO_DE[q],
                "n": len(v),
                "nao_se_aplica": int(contagem.get(NAO_SE_APLICA, 0)),
                "sem_resposta": int(contagem.get(SEM_RESPOSTA, 0)),
                "media": v.mean(),
                "dp": v.std(ddof=1),
                "mediana": v.median(),
                "moda": ESCALA[int(v.mode().iloc[0]) - 1] if len(v) else "",
                "pct_concordancia": (v >= 4).mean() * 100,
                "pct_neutro": (v == 3).mean() * 100,
                "pct_discordancia": (v <= 2).mean() * 100,
                **{f"n_{r}": int(contagem.get(r, 0)) for r in ESCALA},
            }
        )
    return pd.DataFrame(linhas).sort_values("pergunta")


# ---------------------------------------------------------------------------
# Tema
# ---------------------------------------------------------------------------


def tema() -> dict:
    return {
        "config": {
            "font": FONTE,
            "background": "#ffffff",
            "view": {"stroke": None},
            "title": {"font": FONTE, "fontSize": 13, "fontWeight": 600, "color": TEXTO_PRIMARIO,
                      "anchor": "start", "offset": 8},
            "axis": {"labelFont": FONTE, "titleFont": FONTE, "labelColor": TEXTO_SECUNDARIO,
                     "titleColor": TEXTO_SECUNDARIO, "labelFontSize": 11, "titleFontSize": 11,
                     "titleFontWeight": "normal", "gridColor": GRADE, "domainColor": GRADE,
                     "tickColor": GRADE},
            "legend": {"labelFont": FONTE, "titleFont": FONTE, "labelColor": TEXTO_SECUNDARIO,
                       "titleColor": TEXTO_SECUNDARIO, "labelFontSize": 11, "titleFontSize": 11,
                       "symbolType": "square", "orient": "bottom", "direction": "horizontal"},
            "header": {"labelFont": FONTE, "titleFont": FONTE, "labelColor": TEXTO_PRIMARIO,
                       "labelFontSize": 12, "labelFontWeight": 600},
        }
    }


alt.theme.register("aida", enable=True)(tema)
# Números no padrão brasileiro (vírgula decimal) em PDF, PNG e HTML.
alt.renderers.set_embed_options(formatLocale="pt-BR")

# Largura fixa da coluna de rótulos: alinha os blocos empilhados (vconcat) entre si.
LARGURA_ROTULOS = 250

ESCALA_COR = alt.Scale(domain=ESCALA, range=[CORES[r] for r in ESCALA])
LEGENDA_LIKERT = alt.Legend(title=None, orient="bottom", direction="horizontal", columns=5)


# ---------------------------------------------------------------------------
# Gráficos
# ---------------------------------------------------------------------------


def segmentos_divergentes(longo: pd.DataFrame, chave: str) -> pd.DataFrame:
    """Calcula início/fim de cada segmento centrado no ponto neutro.

    Discordâncias ficam à esquerda do zero, concordâncias à direita e o neutro
    é dividido ao meio entre os dois lados. Percentuais sobre respostas válidas.
    """
    validas = longo.dropna(subset=["valor"])
    tab = (validas.groupby([chave, "resposta"]).size().unstack(fill_value=0)
           .reindex(columns=ESCALA, fill_value=0))
    n = tab.sum(axis=1)
    pct = tab.div(n, axis=0) * 100

    linhas = []
    for item, p in pct.iterrows():
        inicio = -(p["Discordo totalmente"] + p["Discordo"] + p["Neutro"] / 2)
        for r in ESCALA:
            fim = inicio + p[r]
            if p[r] > 0:
                linhas.append({chave: item, "resposta": r, "inicio": inicio, "fim": fim,
                               "pct": p[r], "qtd": int(tab.loc[item, r]), "n": int(n[item])})
            inicio = fim
    return pd.DataFrame(linhas)


def dominio_x(seg: pd.DataFrame) -> list[int]:
    """Domínio assimétrico: o lado da discordância só cresce até onde os dados exigem.

    Evita desperdiçar metade do gráfico quando quase não há discordância, mas
    nunca corta barras (o limite esquerdo acompanha o maior segmento negativo).
    """
    esquerda = min(-25, math.floor(seg["inicio"].min() / 25) * 25)
    return [esquerda, 100]


def barra_divergente(seg: pd.DataFrame, chave: str, ordem: list[str], altura_linha: int,
                     largura: int, titulo: str | None, mostrar_eixo_x: bool,
                     rotulos_concordancia: pd.DataFrame, dominio: list[int]) -> alt.LayerChart:
    eixo_x = alt.Axis(values=list(range(dominio[0], 101, 25)), labelExpr="abs(datum.value) + '%'",
                      title="Percentual de respostas válidas" if mostrar_eixo_x else None,
                      labels=mostrar_eixo_x, ticks=mostrar_eixo_x, domain=False, grid=True)
    x = alt.X("inicio:Q", scale=alt.Scale(domain=dominio), axis=eixo_x)
    y = alt.Y(f"{chave}:N", sort=ordem, title=None,
              axis=alt.Axis(labelLimit=320, ticks=False, domain=False, labelPadding=8,
                            minExtent=LARGURA_ROTULOS, maxExtent=LARGURA_ROTULOS))

    base = alt.Chart(seg).properties(width=largura, height=altura_linha * len(ordem))
    barras = base.mark_bar(height=altura_linha * 0.62, stroke="#ffffff", strokeWidth=1).encode(
        x=x, x2="fim:Q", y=y,
        color=alt.Color("resposta:N", scale=ESCALA_COR, legend=LEGENDA_LIKERT, sort=ESCALA),
        order=alt.Order("ordem_resposta:Q"),
        tooltip=[alt.Tooltip(f"{chave}:N", title="Item"), alt.Tooltip("resposta:N", title="Resposta"),
                 alt.Tooltip("qtd:Q", title="Respostas"), alt.Tooltip("pct:Q", title="%", format=".1f"),
                 alt.Tooltip("n:Q", title="n válido")],
    ).transform_calculate(ordem_resposta=f"indexof({ESCALA!r}, datum.resposta)")

    zero = alt.Chart(pd.DataFrame({"x": [0]})).mark_rule(color=TEXTO_SECUNDARIO, strokeWidth=1).encode(x="x:Q")

    # Percentual de concordância (Concordo + Concordo totalmente) à direita da barra.
    texto = alt.Chart(rotulos_concordancia).mark_text(align="left", dx=6, fontSize=10,
                                                       color=TEXTO_SECUNDARIO).encode(
        x=alt.X("fim:Q"), y=alt.Y(f"{chave}:N", sort=ordem), text="texto:N")

    camadas = alt.layer(barras, zero, texto)
    if titulo:
        camadas = camadas.properties(title=titulo)
    return camadas


def rotulos_de_concordancia(seg: pd.DataFrame, chave: str) -> pd.DataFrame:
    fim = seg.groupby(chave)["fim"].max()
    concord = seg[seg["resposta"].isin(["Concordo", "Concordo totalmente"])].groupby(chave)["pct"].sum()
    n = seg.groupby(chave)["n"].first()
    out = pd.DataFrame({"fim": fim, "conc": concord.reindex(fim.index, fill_value=0), "n": n}).reset_index()
    out["texto"] = out.apply(lambda r: f"{r['conc']:.0f}%" + ("" if r["n"] == n.max() else f" (n={r['n']})"),
                             axis=1)
    return out


def grafico_likert(longo: pd.DataFrame, dimensoes: list[str], dominio: list[int],
                   com_titulo: bool = False) -> alt.VConcatChart:
    """Barras divergentes por afirmação, com as afirmações agrupadas por dimensão.

    Quando a figura reúne mais de uma dimensão, cada bloco recebe o nome da dimensão
    como rótulo; com uma única dimensão, a legenda da figura no LaTeX já a identifica.
    """
    seg = segmentos_divergentes(longo, "rotulo")
    rot = rotulos_de_concordancia(seg, "rotulo")
    blocos = []
    for i, dim in enumerate(dimensoes):
        ordem = [f"Q{q} · {ROTULOS[q]}" for q in DIMENSOES[dim]]
        blocos.append(barra_divergente(
            seg[seg["rotulo"].isin(ordem)], "rotulo", ordem, altura_linha=26, largura=420,
            titulo=dim if len(dimensoes) > 1 else None, mostrar_eixo_x=(i == len(dimensoes) - 1),
            rotulos_concordancia=rot[rot["rotulo"].isin(ordem)], dominio=dominio))
    grafico = alt.vconcat(*blocos, spacing=14).resolve_scale(color="shared")
    if com_titulo:
        grafico = grafico.properties(
            title=alt.Title("Distribuição das respostas por afirmação",
                            subtitle="Concordância à direita do zero; o neutro é dividido entre os lados. "
                                     "O número indica % de concordância.",
                            subtitleColor=TEXTO_SECUNDARIO, subtitleFontSize=11))
    return grafico


def grafico_mapa_respondentes(longo: pd.DataFrame) -> alt.LayerChart:
    df = longo.copy()
    df["cor"] = df["resposta"].where(df["resposta"].isin(ESCALA), "N/A")
    ordem_q = [f"Q{q}" for q in sorted(ROTULOS)]
    ordem_r = sorted(df["respondente"].unique())
    dominio = ESCALA + ["N/A"]
    faixa = [CORES[r] for r in ESCALA] + [COR_NA]

    base = alt.Chart(df).properties(width=26 * len(ordem_q), height=22 * len(ordem_r))
    x = alt.X("codigo:N", sort=ordem_q, title="Afirmação",
              axis=alt.Axis(labelAngle=0, ticks=False, domain=False, orient="top"))
    y = alt.Y("respondente:N", sort=ordem_r, title="Participante", axis=alt.Axis(ticks=False, domain=False))
    celulas = base.mark_rect(stroke="#ffffff", strokeWidth=2, cornerRadius=2).encode(
        x=x, y=y,
        color=alt.Color("cor:N", scale=alt.Scale(domain=dominio, range=faixa),
                        legend=alt.Legend(title=None, orient="bottom", direction="horizontal", columns=6,
                                          symbolStrokeColor=TEXTO_SECUNDARIO, symbolStrokeWidth=0.5)),
        tooltip=[alt.Tooltip("respondente:N", title="Participante"), alt.Tooltip("rotulo:N", title="Afirmação"),
                 alt.Tooltip("resposta:N", title="Resposta")])
    # Marca as células sem valor (não se aplica / sem resposta) com um traço.
    na = base.transform_filter("datum.cor == 'N/A'").mark_text(text="–", color=TEXTO_SECUNDARIO,
                                                               fontSize=12).encode(x=x, y=y)
    return alt.layer(celulas, na).properties(
        title=alt.Title("Respostas individuais por participante e afirmação",
                        subtitle="Células com traço: “Não se aplica” ou sem resposta.",
                        subtitleColor=TEXTO_SECUNDARIO, subtitleFontSize=11))


# ---------------------------------------------------------------------------
# Saídas
# ---------------------------------------------------------------------------


def salvar(grafico: alt.TopLevelMixin, nome: str, saida: Path) -> None:
    grafico = grafico.configure_view(stroke=None).properties(padding=12)
    for ext in ("pdf", "png", "html"):
        destino = saida / f"{nome}.{ext}"
        extras = {"scale_factor": 3} if ext == "png" else {}
        grafico.save(destino, **extras)
    print(f"  {nome}.{{pdf,png,html}}")


def fmt(v: float, casas: int = 2) -> str:
    return f"{v:.{casas}f}".replace(".", ",")


def tabela_latex(est: pd.DataFrame) -> str:
    linhas = [
        r"% Gerado automaticamente por graficos/gerar_graficos.py — não editar à mão.",
        r"\begin{table}[htbp]",
        r"    \centering",
        r"    \caption{Estatísticas descritivas por afirmação (escala de 1 a 5).}",
        r"    \label{tab:estatisticas_avaliacao}",
        r"    \small",
        r"    \renewcommand{\arraystretch}{1.15}",
        r"    \begin{tabular}{@{} l p{6.2cm} c c c c c @{}}",
        r"        \toprule",
        r"        \textbf{Item} & \textbf{Afirmação (resumo)} & \textbf{n} & \textbf{Média} & "
        r"\textbf{DP} & \textbf{Mediana} & \textbf{\% Conc.} \\",
        r"        \midrule",
    ]
    for dim in ORDEM_DIMENSOES:
        linhas.append(rf"        \multicolumn{{7}}{{@{{}}l}}{{\textit{{{dim}}}}} \\")
        for _, r in est[est["dimensao"] == dim].iterrows():
            linhas.append(
                f"        {r['codigo']} & {r['rotulo']} & {r['n']} & {fmt(r['media'])} & {fmt(r['dp'])} & "
                f"{fmt(r['mediana'], 1)} & {fmt(r['pct_concordancia'], 1)} \\\\")
    linhas += [
        r"        \bottomrule",
        r"    \end{tabular}",
        r"    \par\smallskip",
        r"    \footnotesize{n: respostas válidas (excluídas ``Não se aplica'' e respostas em branco). "
        r"\% Conc.: percentual de ``Concordo'' e ``Concordo totalmente''.}",
        r"\end{table}",
        "",
    ]
    return "\n".join(linhas)


def resumo(longo: pd.DataFrame, est: pd.DataFrame) -> str:
    validas = longo.dropna(subset=["valor"])
    total = len(longo)
    l = [
        f"Participantes: {longo['respondente'].nunique()}",
        f"Afirmações: {longo['pergunta'].nunique()}",
        f"Respostas totais: {total}",
        f"Respostas válidas: {len(validas)}",
        f"'Não se aplica': {(longo['resposta'] == NAO_SE_APLICA).sum()}  |  Sem resposta: "
        f"{(longo['resposta'] == SEM_RESPOSTA).sum()}",
    ]
    l += ["", "Por dimensão (média | % concordância | n respostas válidas):"]
    for dim in ORDEM_DIMENSOES:
        v = validas[validas["dimensao"] == dim]["valor"]
        l.append(f"  {dim:<26} {v.mean():.2f} | {(v >= 4).mean() * 100:5.1f}% | {len(v)}")
    l += ["", "Por afirmação (ordenado por média crescente):"]
    for _, r in est.sort_values(["media", "pct_concordancia"]).iterrows():
        l.append(f"  {r['codigo']:>4} média={r['media']:.2f} dp={r['dp']:.2f} med={r['mediana']:.1f} "
                 f"conc={r['pct_concordancia']:5.1f}% neutro={r['pct_neutro']:4.1f}% "
                 f"disc={r['pct_discordancia']:4.1f}% n={r['n']} N/A={r['nao_se_aplica']} "
                 f"branco={r['sem_resposta']}  {r['rotulo']}")
    return "\n".join(l) + "\n"


def main() -> None:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--csv", type=Path, default=CSV_PADRAO, help="CSV exportado do formulário")
    ap.add_argument("--saida", type=Path, default=SAIDA_PADRAO, help="pasta de saída dos gráficos")
    args = ap.parse_args()
    args.saida.mkdir(parents=True, exist_ok=True)

    longo, _ = carregar(args.csv)
    est = estatisticas_por_pergunta(longo)

    # Mesmo domínio do eixo x em todas as figuras Likert, para que sejam comparáveis.
    dominio = dominio_x(segmentos_divergentes(longo, "rotulo"))

    print(f"Gerando gráficos em {args.saida}")
    for nome, dimensoes in FIGURAS_POR_GRUPO.items():
        salvar(grafico_likert(longo, dimensoes, dominio), nome, args.saida)
    salvar(grafico_likert(longo, ORDEM_DIMENSOES, dominio, com_titulo=True), "likert_por_pergunta", args.saida)
    salvar(grafico_mapa_respondentes(longo), "mapa_respondentes", args.saida)

    est.to_csv(args.saida / "estatisticas.csv", index=False, float_format="%.3f")
    (args.saida / "tabela_estatisticas.tex").write_text(tabela_latex(est), encoding="utf-8")
    texto = resumo(longo, est)
    (args.saida / "resumo.txt").write_text(texto, encoding="utf-8")
    print("  estatisticas.csv, tabela_estatisticas.tex, resumo.txt\n")
    print(texto)


if __name__ == "__main__":
    main()
