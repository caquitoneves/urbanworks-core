# USA P0 · M4.5 · Registro formal de encerramento

> **Situação:** **M4.5 aprovado** pelo responsável (16/12/2026) como marco de **implementação incremental e equivalência**.
> - Este registro fixa o escopo exato da aprovação e o que permanece aberto.
> - **Não** declara que o editor está rápido.
> - **Não** condiciona a aprovação a nenhuma investigação posterior.
> - **Não** reabre o gate de 0,71 ms, que está encerrado.
>
> **Fonte dos números:** relatório de resultados em lote A/B/B′, revisão 7, `auditoria/evidencias/series-ab/m45-r7-20261216T004624740Z/derivados/relatorio-lote.md`, na cópia de instrumentos (lida sem alteração). Os valores são medianas de sessão (ms), com o IC 95% da mediana dentro da sessão.
> **Investigação posterior (independente):** [investigacao-pos-lote.md](investigacao-pos-lote.md).

## 1. O que está aprovado

### 1.1 Equivalência

Equivalência **bit a bit** entre o resultado incremental e a preparação do zero:
- malhas, recortes, ligações, coordenadas, arcos e fases idênticos;
- comprovada em edição local, edição global, Undo/Redo, alongamento, inversão, anéis (inclusive o anel misto) e reabertura do UWR1.

| Evidência | Fonte |
|---|---|
| 25 passos na Unity | plano operacional, M4.5d–f ("25 passos de equivalência bit a bit; malhas e recortes inalterados"); proposta de continuidade M4, §M4.5d/e |
| suíte do modelo (.NET) | `Tools/Urbanworks.Model.Checks/JunctionChecks.cs`: asserções M4.5, M4.5d e M4.5e ("mesmos cortes", "mesmas ligações", "mesmas fases", "reabertura do UWR1"; resumo "inversão, Undo/Redo, reabertura, anel e anel misto idênticos à preparação do zero") |
| equivalência do par B-P (Move × MoveGroup) | lote, revisão 7: dentro do intervalo de equivalência nas três sessões; 0 pares incompletos |

Na suíte do modelo, a equivalência é sustentada pelas **asserções M4.5, M4.5d e M4.5e** de `JunctionChecks.cs`, sem contagem de passos atribuída. O número "17 passos", que circulou nas redações de aprovação, não tem fonte documental e foi retirado.

### 1.2 Incrementalidade do Bake

> O Bake apresentou crescimento observado inferior à proporção de crescimento do número de vias nos extremos comparados da Série A (A-40 → A-1057: Bake de edição local 2,50 ms → 8,38 ms, diante de 44 → 1.123 vias — 26× de crescimento em vias, 3,35× em tempo). O resultado é favorável à estratégia incremental, mas não estabelece uma lei de escala independente da topologia — a composição das redes muda ao longo da Série A (mais junções, cadeias mais curtas).

**Conferência:**
- Os valores são da sessão 1. As outras sessões dão a mesma leitura: s2 2,95 → 9,07 ms (3,07×); s3 2,34 → 8,40 ms (3,59×).
- O número de vias vem de `redes-v1/cenarios.json` (44 e 1.123).

### 1.3 Propagação de fase

Custo aceito como **inerente à continuidade por arco**.
- Na profundidade máxima medida (64 ligações a jusante), `MarkPhases` fica em 1,07–1,12 ms (B′-φ-64) e 1,31–1,34 ms (B′-c-64) nas três sessões.
- Custo pequeno mesmo no extremo.

### 1.4 Gate de 0,71 ms

**Encerrado** como número absoluto. Substituído pelos critérios definidos pelo responsável:
- alarme **relativo e pareado** contra uma referência congelada;
- métrica de **cauda**;
- **orçamento de produto** em ambiente fixado.

Esses critérios surgiram na **sessão de medição de 15/12/2026** e serão formalizados em ADR próprio, se o responsável decidir.

**Origem do valor [Limitação]:** segundo o responsável, os 0,71 ms foram derivados em conversa (0,59 ms × 1,2 ≈ 0,71) e nunca registrados em documento. Ficam documentados aqui só como histórico do gate encerrado.

### 1.5 Itens do protocolo não executados (não são gate do M4.5)

- **A-2112:** opcional pelo protocolo. Os cenários menores estão validados (480 casos admissíveis, estabilidade entre sessões).
- **Sessão interativa (arrasto):** etapa posterior prevista pelo protocolo, para medir o resultado real depois das investigações da prévia.

## 2. O que NÃO está aprovado (frentes independentes)

| Frente | Situação medida (sessão 1) | Observação |
|---|---|---|
| Desempenho da prévia em rede grande | A-1057: `book.moveGroup` 74,0 ms; `PlanConflict` 55,4 ms (≈75%); `renderProposal` 8,2 ms | a prévia **não** está rápida, e não era o escopo do M4.5 |
| Edição global e alongamento | B-G: `book.moveGroup` 552–554 ms; B-T: 1.675–1.771 ms | custo dominante **fora** de `PlanConflict` (52–57 ms nos dois) |
| Construção a frio | A-1057: Bake 515 ms | fora do escopo do M4.5 |
| Desempenho percebido pelo jogador | tempo de quadro real, GPU, `DrawMesh`, `Resolve`: **não medidos** | — |

**Aprovar o M4.5 não é aprovar "o editor está rápido".** É aprovar a implementação incremental e a equivalência.

## 3. Achados reconhecidos (registro, não decisão)

1. `PlanConflict` é o maior componente da prévia local. A **Alternativa 2** (índice espacial) é a próxima investigação prioritária. É **decisão independente** deste encerramento.
2. A **Alternativa 1** (orientada pela `Change`) ataca o Bake ocioso (4,07 ms) e as varreduras; prioridade posterior para a prévia.
3. A **Alternativa 3** (prévia encadeada) é complementar (`renderProposal` 8,2 ms, ≈11% da prévia).
4. Em B-G e B-T, o custo dominante está fora de `PlanConflict`; a Alternativa 2, como índice para `PlanConflict`, não resolve essas operações.
5. 468 grupos com dispersão ≥ 15% e 8 comparações acima de 5% de instrumentação: verificação de robustez em [investigacao-pos-lote.md](investigacao-pos-lote.md) §1.

## 4. Consequências e próximos passos (fora deste registro)

- **Commit do M4.5:**
  - depende de autorização própria;
  - a renomeação `Trecho` → `Run` (ADR 0009) tem plano pronto, mas **não** foi autorizada por esta aprovação;
  - a ordem planejada é: integração Git e push → atualização das árvores → commit do M4.5.
- A integração Git está preparada no clone isolado (`f3cf66d`, com `a002e67` como primeiro pai) e **aguarda autorização de push**.
- O registro deste encerramento no plano operacional é edição de documento oficial e depende de autorização.
