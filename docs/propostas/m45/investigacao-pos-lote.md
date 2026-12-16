# M4.5 · Investigação técnica posterior ao lote A/B/B′ (revisão 7)

> **Situação:** investigação documental (16/12/2026), **revisão 2**: acrescenta o achado da §2.1 (falta de pré-filtro em `NewContact`), reorganiza a §4 em três alavancas e registra o método da §5. **Não** reabre as séries, **não** reexecuta benchmarks e **não** implementa nada. É independente do [encerramento do M4.5](encerramento-m45.md).
>
> **Dados:** `auditoria/evidencias/series-ab/m45-r7-20261216T004624740Z/derivados/` (cópia de instrumentos, só leitura):
> - `estatisticas.json`;
> - `estatisticas-resumo.csv`;
> - `contadores-por-resultado.csv`;
> - `sumario.json`;
> - `relatorio-lote.md`.
>
> **Análise:** scripts próprios em Python sobre esses arquivos, guardados na pasta de rascunhos da sessão.
>
> **Código:** a cópia de instrumentos (com sondas) foi comparada com a árvore de desenvolvimento. `RoadFootprint.cs` é estruturalmente idêntico fora das chamadas de sonda.
>
> **Marcadores:** [Fato] · [Interp.] · [Hip.] · [Rec.] · [Limitação]
>
> **Ressalva de método:** as medianas são **por estágio**. A soma de medianas não é a mediana da soma. As decomposições abaixo são aproximações coerentes, não identidades.

## 0. Compatibilidade entre os dados e o código

**Não foi encontrada incompatibilidade.** Os contadores batem exatamente com o que o código faz:
- `PatchRoadBoxTests` = transições × vias;
- `PatchNodeEnvelopeTests` = transições × (nós − 1);
- `OverlapInvocations` e `ContactInvocations` = vias editadas × vias.

### Um achado que qualifica uma conclusão já registrada (não a contradiz)

- Em B-G e B-T, a maior parcela de `book.moveGroup` vem de `EditContacts` e `ChangeOverlap`, que também são **varreduras de todas as vias**: o mesmo tipo de custo que um índice espacial ataca (§2, §4.6).
- A conclusão registrada continua válida: a Alternativa 2 **como índice para `PlanConflict`** não resolve B-G e B-T.
- Não se afirma aqui que um índice resolva B-G e B-T: `PlanNodes` e o Bake não dependem dele.

## 1. Dispersões: robustez das métricas decisivas

### 1.1 Onde estão os 468 grupos sinalizados

`investigate = true` quando a dispersão relativa entre sessões é ≥ 15% (`estatisticas.json` → `repeatability`).

| Corte | Distribuição |
|---|---|
| Por cenário | A-40: 82 · A-144: 90 · A-287: 80 · A-544: 73 · **A-1057: 17** · B-P: 34 · B′-φ-1: 31 · B′-c-64: 11 · demais B′: 4–9 · B-T: 7 · B-G: 3 · B-M: 2 |
| Por estágio (mais frequentes) | `PlanRings` 41 · `MarkPieces`, `MarkDistribute`, `MarkPhases` 30 cada · `MarkChains` 29 · `BakePlan` 27 · `PlanConflict` 26 · `bake` 26 |
| Por operação | edição 131 · redo 81 · prévia 80 · undo 80 · frio 53 · ocioso 33 |

**[Interp.]** A maioria está nas **redes pequenas**, onde medianas de décimos de milissegundo (por exemplo, `MarkPhases` A-40 ≈ 0,03 ms) amplificam a dispersão relativa. `PlanRings` vale 0,00 ms em todas as redes sem rotatória.

### 1.2 Métricas decisivas

| Métrica (A-1057) | Medianas s1 / s2 / s3 | Dispersão entre sessões | IQR/mediana dentro da sessão |
|---|---|---|---|
| `PlanConflict`, edição | 55,42 / 61,79 / 55,52 | 0,115 (não sinalizada) | 0,062 / 0,050 / 0,062 |
| `PlanConflict`, prévia | 54,59 / 61,50 / 58,67 | 0,118 | 0,083 / 0,040 / 0,130 |
| `PlanConflict`, frio | 53,37 / 62,32 / 53,64 | **0,167 (sinalizada)** | 0,060 / 0,044 / 0,081 |
| `book.moveGroup`, edição | 74,01 / 82,00 / 73,94 | 0,109 | 0,084 / 0,068 / 0,078 |
| `MarkPhases`, edição | 0,81 / 0,81 / 0,78 | 0,043 | 0,070 / 0,121 / 0,074 |
| Bake, edição | 8,38 / 9,07 / 8,40 | 0,082 | **0,230 / 0,269 / 0,299** |
| Bake, ocioso | 4,07 / 4,27 / 4,36 | 0,067 | **0,576 / 0,095 / 0,606** |
| Bake, frio | 514,8 / 590,8 / 524,9 | 0,145 | 0,077 / 0,044 / 0,060 |

**Conclusões:**

1. **Deslocamento da sessão 2 = ambiente [Interp.]**
   - A sessão 2 é ~10–15% mais alta em quase todas as métricas da Série A: frio, edição, prévia, Undo e Redo, de todas as redes.
   - Dentro dela, a dispersão é **pequena** (`PlanConflict` 0,04–0,05).
   - Uma s2 coerente por dentro e deslocada em bloco é compatível com uma condição de ambiente da sessão. Isso **não bloqueia** as decisões e fica registrado como **limitação de ambiente**.
2. **B-P, sessão 3:** cerca de 15% **mais baixa** (`PlanConflict` edição 47,28 contra 55,88 e 56,23), com dispersão interna mínima (0,032). É o mesmo padrão de deslocamento em bloco: ambiente.
3. **`PlanConflict` frio (0,167):** n = 30, com o mesmo deslocamento da s2. Não é instabilidade interna.
4. **Bake, edição e ocioso: dispersão alta dentro da sessão.**
   - IQR/mediana de 0,23–0,30 na edição e até 0,6 no ocioso; p95/mediana de 1,6–2,0.
   - **Não** é explicada por deslocamento entre sessões.
   - As medianas são robustas (IC estreito: 8,30–8,52 ms na s1) e sustentam a conclusão de incrementalidade do encerramento.
   - A **cauda** do Bake, porém, é instável.
   - **[Rec.]** Investigar separadamente. Hipóteses a testar, **[Hip.]**: coleta de lixo, cópia de malhas para a GPU dentro do estágio, bimodalidade entre amostras com e sem `BakePieces`.
   - **[Limitação]** Os arquivos por quadro (`quadros.csv`, `timing-bruto.csv`) não foram analisados pelo lote nem aqui.

### 1.3 As 8 comparações acima de 5% de instrumentação

**Critério do analisador:** mediana de *timing* ou de *counting* com sondas, comparada com a mediana de controle com sondas, acima de 5%.

| Sessão | Cenário | Δ timing | Δ counting |
|---|---|---|---|
| 1 | B′-c-64 edição | +7,1% | +4,2% |
| 2 | B-P par (Move / MoveGroup) | +5,6% / +5,7% | +7,2% / +7,3% |
| 3 | A-1057 edição | +14,1% | +11,9% |
| 3 | A-40 edição | −2,1% | +17,9% |
| 3 | B-G edição | +8,4% | +12,9% |
| 3 | B-P par (Move / MoveGroup) | +1,9% / +2,4% | +14,4% / +15,6% |

**[Interp.]**
- O controle é uma execução curta e separada.
- Na s3 do A-1057, o controle **com** sondas (72,7 ms) saiu **9% mais rápido** que o controle **sem** sondas (80,1 ms). Logo, a variação é do controle, não das sondas.
- O modo *counting* é o mais afetado, como esperado (contadores ligados).
- Não afetam as métricas decisivas de *timing* além do deslocamento de sessão.
- **Não bloqueia.**

## 2. Decomposição de B-G e B-T

**Fatos medidos** (sessões 1 / 2 / 3, ms). Os estágios são sequenciais: `EditContacts` encerra antes de `CheckedChange` começar (`Sketchbook.cs:250–271`; `GroupMove.cs:48–64`); `ChangeCopy`, `ChangeTryPlan`, `ChangeOverlap` e `ChangeJunctions` são consecutivos em `CheckedChange` (`RoadConnections.cs:183–215`).

| Estágio | B-G | B-T | A-1057 local (referência) |
|---|---|---|---|
| `book.moveGroup` | 552,4 / 553,4 / 553,8 | 1.739,0 / 1.675,0 / 1.771,0 | 74,0 |
| `EditContacts` (fora de `CheckedChange`) | **308,1** / 312,6 / 311,6 | **923,1** / 887,8 / 943,1 | 8,6 |
| `ChangeCopy` | 0,01 | 0,03 | 0,00 |
| `ChangeTryPlan` | 192,6 / 193,4 / 195,8 | 588,4 / 579,9 / 609,9 | 62,9 |
| ↳ `PlanNodes` | **136,3** / 134,8 / 137,3 | **519,3** / 508,7 / 533,7 | 5,7 |
| ↳ `PlanConflict` | 51,9 / 53,3 / 53,5 | 55,4 / 54,5 / 56,7 | 55,4 |
| ↳ `PlanCrossings` | 4,2 | 14,1 | 0,6 |
| ↳ `PlanArms`, `PlanTrims`, `PlanRings` | 0,7 · 0,1 · 0 | 0,7 · 0,1 · 0 | 0,7 · 0,1 · 0 |
| `ChangeOverlap` | **36,4** / 36,6 / 36,9 | **165,8** / 159,6 / 170,0 | 1,2 |
| `ChangeJunctions` | 0,16 | 0,16 | 0,13 |
| **Resíduo não sondado** (s1) | ≈ 15 | ≈ 62 | ≈ 1 |

### Leitura das duas parcelas pedidas

1. **`ChangeTryPlan` sem `PlanConflict`** (140 ms em B-G; 533 ms em B-T): **≈ 97% é `PlanNodes`** (136 e 519 ms).
   - `PlanNodes` cresce com os **nós refeitos**: `NodesReused` = 613 de 618 no local (5 refeitos), 468 em B-G (150 refeitos) e 0 em B-T (618 refeitos).
   - Isso dá ≈ 0,9 ms por nó refeito em B-G, ≈ 0,84 ms em B-T e ≈ 1,1 ms no local. **[Fato]** os contadores; **[Interp.]** a taxa.
   - **[Interp.]** `PlanNodes` **já é incremental**: reaproveita nós intactos. O custo em B-G e B-T vem de muitos nós de fato alterados e de um custo **por nó** alto. Não é varredura.
2. **`book.moveGroup` − `ChangeTryPlan`** (361 ms em B-G; 1.151 ms em B-T), decomposto:
   - **`EditContacts`:** 308 e 923 ms. `NewContact` entre cada via movida e **todas** as vias. `ContactInvocations`: 227.250 em B-G e 630.003 em B-T (≈ todos os pares em B-T).
   - **`ChangeOverlap`:** 36 e 166 ms. `Intersects` entre cada via editada e **todas** as vias, com descarte por caixa. `OverlapInvocations`: 252.450 e 1,26 milhão.
   - **Resíduo não sondado:** ≈ 15 e ≈ 62 ms (cálculo das vias movidas, alocação de nós, vínculo de rotatórias, construção da `Change`). **[Hip.]** sem sonda, não decomposto.

**Correção da hipótese do pedido [Fato]:**
- Os 361 e 1.151 ms **não** são "recálculo de layout, arcos ou encadeamentos". Layout, arcos e encadeamentos (`BakePlan`, `MarkPieces`, `BakePieces`) estão no **Bake**, um estágio separado de `book.moveGroup`: B-G Bake ≈ 110 ms; B-T ≈ 500 ms.
- Os 361 e 1.151 ms são, em sua maior parte, **verificação de contatos e de sobreposição contra todas as vias**.

### Consequência

**Frente separada, confirmada.**
- Para B-G e B-T contam três partes:
  - `EditContacts` e `ChangeOverlap` (varreduras O(editadas × vias));
  - `PlanNodes` (custo por nó refeito);
  - o Bake de escopo grande.
- A Alternativa 2, **enquanto índice para `PlanConflict`**, não as alcança.

**[Interp.]** Um índice espacial **de vias** (o mesmo, se for compartilhado) reduziria os candidatos de `EditContacts` e de `ChangeOverlap`.
- Fica registrado como **possibilidade a investigar**, sem afirmar que resolve B-G e B-T: `PlanNodes` (136 e 519 ms) e o Bake continuam.
- No local do A-1057, `EditContacts` + `ChangeOverlap` ≈ 9,8 ms (≈ 13% de `book.moveGroup`) têm a mesma natureza.

### 2.1 Achado: `NewContact` não tem pré-filtro por caixa

**Fatos:**
- **[Fato]** `NewContact` (`Application/RoadConnections.cs:151`), usado por `EditContacts`, chama direto `Alignment.Crossings` e depois as projeções de contato (`Touch`), **sem** testar antes se as caixas das duas vias se tocam.
- **[Fato]** `Alignment.Crossings` (`Domain/Crossings.cs:46`) percorre **todos os pares de segmentos** dos eixos amostrados das duas vias (laço duplo) e refina cada candidato por Newton. Para cada par de vias, mesmo distantes, o custo é proporcional a (amostras de A × amostras de B), mais duas projeções.
- **[Fato]** `ChangeOverlap` (`RoadFootprint.Intersects`, `Domain/RoadFootprint.cs:184`) **já** descarta por caixa (`Bounds.Of(...).Meets(...)`) antes de qualquer cálculo.

**Dados do lote** (sessão 1):

| Etapa | B-G | B-T | Custo por par |
|---|---|---|---|
| `EditContacts` (sem pré-filtro) | 308 ms / 227.250 pares | 923 ms / 630.003 pares | **≈ 1,4–1,5 µs** |
| `ChangeOverlap` (com pré-filtro) | 36 ms / 252.450 pares | 166 ms / 1,26 milhão | **≈ 0,13–0,14 µs** |

**Interpretação e recomendação:**
- **[Interp.]** A diferença de ~10× por par é coerente com o cálculo exato feito sobre pares que nem se aproximam. Boa parte de `EditContacts` deve ser esse trabalho, que um pré-filtro conservador eliminaria **antes de qualquer índice**.
- A parcela exata **não foi medida**.
- **Natureza:** é uma **inconsistência de implementação** entre duas verificações semelhantes, não uma alternativa arquitetural.
- **[Rec.] Equivalência:**
  - o pré-filtro precisa ser **conservador**, para que nenhum contato aceito hoje seja descartado:
    - `NewContact` trabalha sobre os **eixos**;
    - um contato só é aceito a menos de `1e-6` m entre os eixos (`Crossings`, linha 71, e `Touch`), e a margem `±0,001` do parâmetro em `Crossings` é relativa ao segmento amostrado e é refinada até essa distância;
    - como a Bézier quadrática fica dentro do triângulo dos pontos de controle, basta a caixa de `Start`, `Control` e `End` ampliada por `1e-6` m;
    - `Bounds.Of` já inclui meia largura e é ainda mais conservadora;
  - **verificação:** executar o caminho antigo e o filtrado lado a lado nos cenários A, B e B′ e na suíte, comparando resultado, mensagem e diagnóstico (ponto e vias).

**Também no local do A-1057:** `EditContacts` custa 8,56 ms (≈ 4.482 pares, ≈ 1,9 µs por par), ≈ 12% de `book.moveGroup`. O mesmo pré-filtro se aplica.

## 3. Recortes H1 a H8

### H2 (prioridade máxima): `PatchRoadBoxTests` e `PlanConflict` por rede e por transições

| Rede | Vias | Transições | `PatchRoadBoxTests` | Aprovados | Taxa de aprovação | `PatchNodeEnvelopeTests` | `PatchCellBoxTests` | `PlanConflict` (s1/s2/s3) |
|---|---|---|---|---|---|---|---|---|
| A-40 | 44 | 4 | 176 | 8 | 4,5% | 112 | 4.424 | 0,50 / 0,61 / 0,49 |
| A-144 | 156 | 12 | 1.872 | 24 | 1,3% | 1.104 | 15.168 | 2,31 / 2,97 / 2,24 |
| A-287 | 307 | 20 | 6.140 | 40 | 0,65% | 3.500 | 30.652 | 5,72 / 7,19 / 5,69 |
| A-544 | 584 | 40 | 23.360 | 80 | 0,34% | 13.120 | 59.408 | 16,84 / 21,38 / 17,71 |
| A-1057 | 1.123 | 66 | **74.118** | 132 | **0,18%** | **40.722** | 104.280 | 55,42 / 61,79 / 55,52 |
| B′ (8 redes) | 372 | 20 | 7.440 | 40 | 0,54% | 3.500 | 30.652 | 5,4–6,4 (constante em D) |

**Fatos:**
- **[Fato]** `PatchRoadBoxTests` = **transições × vias**, exatamente, em todas as redes.
- **[Fato]** `PatchNodeEnvelopeTests` = transições × (nós − 1).
- **[Fato]** Rotatórias: `PatchVisitsRing` = 0 em todas as redes do lote; a família de rotatórias fica fora, como pedido.
- **[Fato]** `PlanConflict` **não depende do escopo da edição**: local, B-M, B-G e B-T ficam todos em 52–57 ms no A-1057. O laço percorre **todas** as transições a cada planejamento (`RoadFootprint.PatchConflict`).

**Interpretações:**
- **[Interp.]** O tempo acompanha transições × (vias + nós): de A-544 para A-1057, o produto cresce 3,2× e o tempo 3,3×. É uma varredura **quadrática** na prática (transições e vias crescem juntas).
- **[Interp.]** Mais de 99,8% dos testes de caixa contra vias (A-1057) são rejeições, que um índice evitaria.
- **[Limitação]** O lote não separa o tempo entre os testes de caixa (vias e nós), o cálculo dos envelopes (`Envelope(neighbor)` é recalculado por nó em cada transição) e o recorte de células (`PatchCellBoxTests`, já local). A divisão do ganho entre "índice" e "envelopes em cache" exige medição.

### H1: `PlanArms`, `PlanNodes`, `PlanTrims` e nós (edição local, Série A)

| Rede | `PlanArms` | `PlanNodes` | `PlanTrims` | `PlanCrossings` | Nós visitados / reaproveitados |
|---|---|---|---|---|---|
| A-40 | 0,03 | 2,53 | 0,00 | 0,20 | 29 / 24 |
| A-144 | 0,09 | 4,48 | 0,01 | 0,25 | 93 / 88 |
| A-287 | 0,17 | 3,55 | 0,02 | 0,29 | 176 / 171 |
| A-544 | 0,32 | 4,91 | 0,04 | 0,37 | 329 / 324 |
| A-1057 | 0,73 | 5,70 | 0,08 | 0,62 | 618 / 613 |

- **[Interp.]** Na edição local, refazem-se sempre 5 nós. `PlanNodes` cresce pouco (2,5 → 5,7 ms com 14× mais nós), o que indica uma parcela de varredura pequena mais o custo fixo dos nós refeitos.
- `PlanArms` cresce linearmente com as vias, mas é pequeno.
- O recorte de composição da Série A (mais junções e cadeias mais curtas) se mantém: A-144 → A-287 tem `PlanNodes` **menor** (4,48 → 3,55).

### H3: fora de `ChangeTryPlan` na edição local fixa

| Rede | `book.moveGroup` | `EditContacts` | `ChangeCopy` | `ChangeOverlap` | `ChangeJunctions` |
|---|---|---|---|---|---|
| A-40 | 4,29 | 0,16 | 0,00 | 0,73 | 0,01 |
| A-544 | 29,45 | 5,44 | 0,00 | 0,90 | 0,06 |
| A-1057 | 74,01 | 8,56 | 0,00 | 1,22 | 0,13 |

- **[Interp.]** `EditContacts` cresce com as vias: 0,16 → 8,56 ms, ≈ 4 vias editadas × todas as vias.
- `ChangeCopy` é desprezível.

### H4: propagação de fase (B′-c e B′-φ separados)

| D | `MarkPhases` c / φ | Bake c / φ | Fatias de fase | Peças com coordenada alterada c / φ |
|---|---|---|---|---|
| 1 | 0,27 / 0,31 | 4,69 / 4,94 | 8 | 1 / 0 |
| 4 | 0,34 / 0,32 | 5,02 / 4,81 | 20 | 4 / 0 |
| 16 | 0,60 / 0,49 | 6,85 / 5,28 | 68 | 16 / 0 |
| 64 | 1,32 / 1,11 | 12,62 / 7,36 | 260 | 64 / 0 |

(sessão 1; as outras sessões são equivalentes)

- **[Interp.]** `MarkPhases` cresce linearmente com as fatias recalculadas.
- O Bake de B′-c cresce mais que o de B′-φ porque B′-c altera **coordenadas** de peças a jusante (64 peças em D = 64), e B′-φ só fases.
- `arcs_reused` = 736 e `integrated_strokes` = 4 em todos os casos: o arco é reaproveitado e a fase propaga.
- D = 64 é condição de fronteira.

### H5: Bake ocioso (sem edição)

| Rede | Bake | `BakePlan` | `BakePieces` | Malhas mantidas / novas | Peças de plano reaproveitadas |
|---|---|---|---|---|---|
| A-40 | 0,19 | 0,17 | 0,01 | 73 / 0 | 48 |
| A-1057 | 4,07 | **3,68** | 0,34 | 1.741 / 0 | 1.189 |

- **[Fato]** Sem edição, nenhuma malha nova e nenhuma peça de plano refeita.
- **[Interp.]** O Bake ocioso (4,07 ms) é ≈ 90% **preparo do plano** (`BakePlan`): verificar que cada uma das 1.189 peças pode ser reaproveitada.
- É exatamente o alvo da Alternativa 1 (orientada pela `Change`: sem `Change`, não há o que verificar). O preparo do plano é estágio separado, como pedido.

### H6: `book.move` e `renderProposal`

- O lote separa os dois: `renderProposal` 8,2 ms, ≈ 11% da prévia no A-1057.
- A contribuição em quadros reais depende da sessão interativa. **Não executado.**

### H7: frio por família de rede

| Rede | Abertura | Bake | `BakePieces` | `PlanConflict` | `MarkPhases` | Avaliações de arco |
|---|---|---|---|---|---|---|
| A-40 | 19,3 | 25,1 | 6,8 | 0,51 | 0,23 | 2.336 |
| A-287 | 137,7 | 141,5 | 41,5 | 5,83 | 1,18 | 11.680 |
| A-1057 | 580,1 | 514,8 | 157,2 | 53,37 | 4,14 | 38.664 |

(sessão 1)

- **[Interp.]** Abertura e Bake a frio crescem perto do linear com as vias (expoente de ajuste ≈ 0,93 para o Bake na s1, `scale.fits_by_session`).
- `BakePieces` é ≈ 30% do Bake a frio.
- A rodada a bateria não é usada como controle.

### H8

Nenhum custo de CPU ou GPU de quadro é atribuído a partir do lote. O desenho em enquadramentos autorizados continua como requisito separado.

## 4. Alternativa 2 reorganizada: três alavancas (investigação, não implementação)

A "Alternativa 2" deixa de ser "um índice para `PlanConflict`" e passa a ser **três alavancas independentes**, com custos, riscos e alvos diferentes:

| # | Alavanca | Alvo | Tamanho e risco | Ordem |
|---|---|---|---|---|
| 1 | **Pré-filtro por caixa em `NewContact`** (§2.1) | `EditContacts` (local e B-G/B-T) | pequeno; mesmo molde do `ChangeOverlap`; equivalência simples | **primeira**: testar e medir sozinha |
| 2 | **Índice espacial de vias compartilhado** (§4.2–§4.6) | a varredura de caixas que sobrar em `PlanConflict`, `EditContacts` e `ChangeOverlap` (todas O(consultas × vias)) | médio; manutenção pela `Change` e vista de proposta | depois da medição da alavanca 1 e da instrumentação de `PlanConflict` |
| 3 | **Cache de envelopes** de retalhos e nós | o recálculo de `Envelope(neighbor)` em cada transição dentro de `PlanConflict` (§4.1, passo 3) | pequeno a médio; invalidar por nó alterado | complementar; pode ter peso comparável ao do índice |

**Sem projeção de ganho:**
- um índice elimina **candidatos distantes**; os pares próximos continuam no teste exato;
- na prévia, há o custo de manter o índice sobre a proposta;
- as magnitudes só depois de medir.

### 4.1 Algoritmo atual de `PlanConflict` [Fato]

- **Onde:** `JunctionLayout.TryPlan` cria um `RoadFootprint(plan)` e chama `PatchConflict(roads)`.
- **Laço externo:** **todas** as rotatórias (`layout.Rings`) e **todos** os nós com retalho de **transição** (`patch.IsTransition`).
- **Para cada retalho, `Conflict(id, patch, roads)`:**
  1. calcula o envelope do retalho;
  2. **testa a caixa de todas as vias** (`Bounds.Of(road.Path)`, recalculada a cada teste) e guarda as próximas;
  3. percorre **todos os nós isolados e todos os nós com retalho**, recalculando `Envelope(neighbor)` (percorre o contorno) e testando a caixa;
  4. para as próximas, testa células da via (`Cells(road)`, em cache por instância de `RoadFootprint`) e dos vizinhos contra cada face do retalho; o primeiro recorte com área encerra com diagnóstico.
- **Custo:** O(T × (R + N)) testes de caixa e de envelope, mais o trabalho local de células (T = transições e rotatórias; R = vias; N = nós).
- O resultado depende da **ordem**: o primeiro conflito encontrado vira o diagnóstico (rotatórias antes de nós; nós na ordem de `layout.Nodes`; vias na ordem de `roads`).

### 4.2 O que um índice mudaria

| Candidato | Consulta | Manutenção | Adequação |
|---|---|---|---|
| **Grade uniforme** (células fixas; cada via em todas as células da sua caixa) | O(células tocadas + candidatos) | inserção e remoção por via, proporcionais às células da caixa | simples e determinística; **risco:** vias longas e diagonais ocupam muitas células; escolha do tamanho da célula |
| **R-tree / BVH** de caixas | O(log n + candidatos) | inserção e remoção com rebalanceamento; ou reconstrução em lote | melhor para tamanhos heterogêneos; mais complexa; determinismo exige ordem estável |
| Híbrido (grade para nós e retalhos, árvore para vias longas) | — | duas estruturas | só se a medição mostrar necessidade |
| **Cache de envelopes** (sem índice) | — | invalidar por nó alterado | ataca o passo 3 sem estrutura nova; complementar |

**Precedente no código:** `Sketchbook.SpatialWindow` já faz "janela conservadora da sessão. **Só filtra candidatos, nunca a validação**". É o mesmo princípio exigido do índice.

**Também a avaliar:** se o laço externo pode visitar só os retalhos **cuja vizinhança mudou** (pela `Change`). Isso é incrementalidade, não índice, e se aproxima da Alternativa 1.

### 4.3 Critério de sucesso mensurável (a fixar depois da medição)

- **Direção:** reduzir `PlanConflict` na edição local do A-1057.
- **Proxies verificáveis sem cronômetro:**
  - reduzir `PatchRoadBoxTests` + `PatchNodeEnvelopeTests` em pelo menos uma ordem de grandeza **[Rec.]** (hoje 114.840 no A-1057, com 132 aprovações úteis);
  - `PatchCellBoxTests` e `PatchClips` **inalterados** (equivalência).
- **Em tempo:** a meta numérica só depois de medir a divisão entre testes de caixa, envelopes e células (H2, limitação). **Nenhum ganho final é projetado.**

### 4.4 Equivalência com a implementação atual

- **Mesmo conjunto de candidatos aprovados:** o índice é **conservador** (superconjunto das caixas que se tocam). A filtragem fina continua igual.
- **Mesmo diagnóstico:** o candidato precisa ser visitado **na mesma ordem** que hoje (rotatórias, nós na ordem do layout, vias na ordem de `roads`). Basta ordenar os candidatos do índice pela posição original.
- **Validação:**
  - modo de verificação que executa o laço atual e o indexado e compara resultado, diagnóstico (nó, via, ponto) e os contadores de células e recortes, nos 25 passos de equivalência e na suíte;
  - casos de fronteira: via longa e diagonal, caixa tocando a borda de célula, `Epsilon` de `Bounds.Meets`.

### 4.5 Custo de manutenção

- **Construção:** na abertura, junto com o layout.
- **Atualização por `Change`:** remover e inserir as vias e os nós tocados. A `Change` já traz `Before`, `After`, `Removed` e `RetiredNodes`. O `NetworkDelta` proposto em C2 (vias tocadas, linhagem, região suja) cobre isso **se for implementado**: hoje é proposta.
- **Prévia:** o plano roda sobre uma lista proposta (`ChangeCopy`). O índice precisa de uma **vista de proposta** (índice vigente + sobreposição das vias alteradas) para não reconstruir a cada quadro. Esse é o ponto de maior risco de custo.
- **Undo/Redo:** reaplicar a `Change` inversa ao índice; o resultado precisa ser igual à reconstrução do zero (mesmo princípio dos invariantes de C2).
- **Compartilhamento:** o mesmo índice de vias atenderia `EditContacts` e `ChangeOverlap` (§2) e o índice espacial de C2 (U08.2). **[Rec.]** desenhar um índice de vias único, com consultas por caixa.

### 4.6 Riscos

| Risco | Mitigação |
|---|---|
| Vias longas e diagonais em muitas células | árvore, ou grade com caixa por segmento de via |
| Manutenção na prévia mais cara que a economia | vista de proposta, sem reconstrução; medir antes de adotar |
| Mudar o diagnóstico (ordem) | ordenar os candidatos pela ordem original; teste de equivalência |
| Ganho limitado se o custo dominante for o cálculo de envelopes | medir a divisão antes; cache de envelopes como passo independente |
| Complexidade sem ganho | adotar só com o critério da §4.3 cumprido |
| Confundir com a solução de B-G e B-T | registrado: `PlanNodes` e o Bake ficam fora |

### 4.7 Sequência recomendada (cada passo autorizado separadamente)

1. **Pré-filtro em `NewContact`**, com verificação de equivalência lado a lado.
2. **Medir** o que sobra de `EditContacts` depois do pré-filtro.
3. **Investigação instrumentada curta de `PlanConflict`**, sem mudar o comportamento, para separar o tempo em:
   - testes de caixa de vias;
   - envelopes de nós;
   - células e recortes.
4. Com essas medições, decidir a **alavanca 3** (cache de envelopes) e a **alavanca 2** (índice: estrutura, consumidores e meta).

## 5. Método registrado

**Diferenças grandes de custo por par entre etapas semelhantes são pistas de inconsistência de implementação.** Neste caso, `EditContacts` ficou ≈ 10× acima de `ChangeOverlap`, embora as duas testem cada via editada contra todas as vias.
- Os contadores, sozinhos, só diriam "`EditContacts` custa 308 ms".
- A **comparação entre contadores e código** é que mostrou o pré-filtro ausente.
- **[Rec.]** Nas próximas investigações, calcular o custo por invocação das etapas com contadores de invocação e confrontar as que fazem trabalho parecido.

## 6. O que não foi feito

- Séries não reabertas.
- Nenhum benchmark, build, teste nem Unity.
- Nenhuma implementação (o pré-filtro está só proposto).
- A Alternativa 2 não foi declarada solução de B-G e B-T.
- Nenhum ganho numérico projetado.
