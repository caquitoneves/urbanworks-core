# 0010 — Lote territorial e contrato rua → lote

**Data:** 2026-12-16 · **Situação:** aceita pelo responsável no [kickoff da C2](../propostas/c2-fundacao-territorial/kickoff-c2.md) e na [nota de alinhamento](../propostas/c2-fundacao-territorial/nota-alinhamento-c2.md). Registro do marco U08.0. A redação está em revisão. **Não autoriza implementação:** cada marco U07.0 e U08.x tem autorização própria.

**Relacionado:**
- [relatório consolidado de C2](../propostas/c2-fundacao-territorial/00-relatorio-consolidado.md);
- [ADR 0002](0002-terreno-real.md), com a revisão de 16/12/2026;
- [ADR 0003](0003-desempenho-e-escalabilidade.md) §2;
- [ADR 0005](0005-validade-geometrica-e-viabilidade-viaria.md);
- [ADR 0008](0008-persistencia-territorial.md);
- [ADR 0009](0009-idioma-do-codigo.md);
- Sistema 02 §3–§6, §11 e §17; Sistema 03 §3–§7 e §11; Plano Estratégico §4 e §5.5.

## Contexto

- A C2 (Fundação territorial) introduz lotes em polígono livre ligados à rede viária. No código ainda não existe nada territorial [Fato, `main` em `5ce4386`].
- O ADR 0008 já fixa como os lotes são persistidos (`UWS1`, seção `LOTS`). Faltava registrar:
  - o que é o lote;
  - como ele se relaciona com a rede;
  - o que acontece quando a rede muda.
- **Diferencial de produto:** o lote é uma entidade com identidade e história. Não é uma célula de zoneamento recriada a cada edição.
- Decisões de responsabilidade de outros sistemas:
  - O acesso físico de veículos e pedestres pertence ao Sistema 03 (implantação).
  - A mobilidade, a rede de pedestres e o transporte coletivo pertencem ao Sistema 04.
  - A C2 fornece fundações a eles, sem implementá-los.

## Decisão

### 1. Entidade

- **`Lot` é a unidade territorial operacional única** no Early Access.
  - Tem identificador próprio `LotId`: monotônico, nunca reaproveitado e independente da geometria (ADR 0008 §6).
  - Não é parcela cadastral, propriedade, ocupação nem zona. Nenhum campo desses domínios é reservado.
- **Vocabulário:** "lote" é o `Lot`, que o jogador desenha. Uma futura propriedade ou parcela cadastral, se demonstrada, aponta para `LotId`s em vez de ter geometria própria.
- **Dividir e unir** encerram identidades e criam novas (Sistema 02 §4.3). São comandos sobre `Lot`.

### 2. Geometria

- **Contorno:** anel em metros, em `double`. Polígono simples, côncavo aceito, **sem furos**.
  - Em curvas, a geometria autoritativa nunca faz ida e volta por biblioteca geométrica.
  - Curvas na borda do lote ficam para a Fase 2.
  - A forma canônica e as validações estruturais seguem o ADR 0008 §5.
- **Área edificável (`BuildableArea`):** região **em planta**, derivada e nunca gravada.
  - Pode ser côncava, não ortogonal, ter **várias partes** (multipolígono) e **furos**.
  - É um limite, não uma implantação.
  - Nada no contrato supõe retângulo ou caixa.
- **Fachada geométrica (`PolygonOps`, Domain):** aceita regiões com várias partes e furos. Curvas entram discretizadas, com tolerância documentada.
  - A biblioteca por trás da fachada é o **Clipper2** (Boost 1.0, versão C# 2.0.0, fontes incorporadas).
  - **Contrato da fachada `PolygonOps`** (obrigatório; base: PoC do U08.0, `experimentos/c2-poc-clipper2/relatorio-poc.md`):
    1. **Precisão obrigatória de 4 casas decimais do metro (0,1 mm)** em toda operação. Ela é sempre passada explicitamente.
    2. **Nenhuma operação sem precisão explícita é exposta.** Em particular, `Clipper.Union(PathsD, FillRule)` não é usada nem exposta, porque assume 2 casas (1 cm). A precisão padrão das funções `PathsD` do Clipper2 também é 2.
    3. **A validação do `Lot` recusa, antes de chegar ao Clipper2:**
       - contorno autointersectado;
       - vértices repetidos ou consecutivos coincidentes;
       - área nula.

       Todos com motivo. A biblioteca nunca é usada para reparar um contorno, já que o Clipper2 reparte uma gravata em dois anéis sem aviso.
    4. **Decisões de limite** (invasão, frente mínima) têm regra de fronteira documentada e testes nos dois lados. Com 4 casas, o arredondamento só decide casos a menos de cerca de 2 × 10⁻⁴ m² do limite de 0,5 m².
    5. As fontes do Clipper2 compilam com `Nullable enable` no `Tools/Urbanworks.Model` e na Unity (`csc.rsp`), mantendo 0 avisos.
  - **Limitação conhecida — IL2CPP:** a compilação e a execução em IL2CPP **não foram verificadas**, porque o módulo não está instalado. A análise estática indica risco baixo (C# puro, sem reflexão nem `unsafe`), mas não substitui a verificação. Ela é condição de aceite antes do primeiro *build* de jogador em IL2CPP. Até lá, o suporte vale para Mono e .NET.
- **Fora da C2:** o envelope edificável 3D (alturas, recuos por pavimento, contornos por pavimento, escalonamento) é contrato futuro do sistema de edificações e do pacote regional. A C2 não reserva nome nem campo para ele.

**Nota aprovada no U08.3 — sobreposição entre lotes.** Lotes podem compartilhar bordas ou vértices. Sobreposição de área entre lotes é recusada quando supera a tolerância estrutural de **10⁻⁴ m² por metro de perímetro**, derivada da quantização de 0,1 mm do `PolygonOps`. Na comparação entre um contorno proposto e outro lote existente, o limite é calculado pela **soma dos perímetros dos dois contornos**. Na verificação de cobertura e sobreposição entre as peças de uma divisão, a referência é a soma dos perímetros do lote original e de todas as peças. O veto rua → lote segue o contrato da seção 4.

### 3. Frentes

- Um lote tem uma **lista ordenada de frentes independentes**: N frentes, em N vias, várias numa mesma aresta, sem sobreposição. Cada frente tem:
  - **geometria:** intervalo `[s0, s1]` em metros sobre a aresta `edgeIndex` do contorno canônico. Muda só por comando de lote. A edição de vértices remapeia as frentes no mesmo comando (ADR 0008 §5);
  - **via de apoio:** `roadId`. Muda por comando de lote, por aceitação explícita do jogador ou pela **linhagem** da via (§4).
- **A frente não tem tipo.**
  - Pedestre, veículo, principal e secundária são **acesso** e endereçamento, do Sistema 03, que referencia frentes.
  - O `Lot` não recebe `accessPoints[]`.
  - A C2 não supõe entrada única, frente principal nem via de mão dupla.
- **`(LotId, edgeIndex, s0)` não é identificador estável de frente:** muda com a edição do contorno. Um consumidor futuro que precise de referência estável escolhe entre:
  - ancorar por posição na borda do lote;
  - pedir um identificador de frente numa versão futura da `LOTS`, por emenda ao ADR 0008.

### 4. Contrato rua → lote

**Duas camadas:**
- **referência**, persistida: contorno e frentes;
- **avaliação**, derivada, recalculada e nunca tratada como verdade.

**`NetworkDelta`:** produto **da mesma transação** da `Change` da rede, inclusive na prévia. Publica:
- vias `Before`, `After` e `Removed`, mais o mapa `Replaced`;
- **mapa de linhagem** de cada via de `After`: `Same`, `Split`, `Merge` ou `New`, mais as removidas sem sucessora. A linhagem de divisão é trabalho novo: hoje os trechos novos nascem sem antecessora;
- peças de junção recriadas;
- **região suja:** caixas das pegadas antigas e novas, ampliadas pela margem de avaliação.

O `NetworkDelta` é **viário**. Outras redes publicam deltas próprios no mesmo padrão: elementos tocados, linhagem e região suja.

**Continuidade das frentes pela linhagem** (relatório C2 §5.4):

| Linhagem da via de apoio | Resultado |
|---|---|
| `Same` | mantém a frente |
| `Split` | a frente passa ao descendente que cobre cada subintervalo |
| `Merge` | a frente passa ao sobrevivente |
| Removida sem sucessora | **frente perdida**; a referência é mantida |
| Via `New` sob a borda | **frente candidata**, nunca válida automaticamente |

**Revalidação não é recriação.** São regras de contrato:
1. Uma `Change` da rede só pode alterar:
   - a avaliação dos lotes;
   - a via de apoio das frentes, pela linhagem.

   Nunca altera `LotId`, contorno nem intervalos das frentes. Nunca exclui, recria nem substitui um lote.
2. **Invasão:** uma `Change` que faria uma via invadir um lote além do limite é **recusada inteira**, com diagnóstico (lote, área, local). O lote fica intacto.
3. **Perda de frente:** a `Change` é aceita com **aviso** na prévia e na confirmação. O lote mantém identidade e referência. O Undo restaura a frente.
4. Avisos e estados são derivados. Um registro persistente de eventos pertence aos Sistemas 11 e 12.
5. Desapropriação, demolição e indenização, quando existirem, serão comandos explícitos de outros sistemas. Nunca efeito colateral de editar uma rua.

**Avaliação síncrona** dentro da transação da `Change`:
- uma entrada de histórico composta (rede + `LotDelta`);
- o Undo e o Redo restauram as avaliações sem recalcular.

**Estados de avaliação**, com identificadores em inglês conforme o ADR 0009:

| Estado | Observação |
|---|---|
| `Valid` | |
| `ValidWithLostFrontages` | |
| `NoValidFrontage` | substitui `SemAcesso` / `sem_acesso`. A C2 afirma só a ausência de frente territorial válida, não o acesso físico |
| `Invalid` | geometria, invasão, área |
| `Pending` | |
| `Inconclusive` | |
| `RuleUnavailable` | |
| `RequiresOtherSystemAnalysis` | quando a conclusão depende de outro sistema |

A avaliação é uma **lista de achados com origem** (sistema e regra), não um booleano.

**Selo de dependências:**
- revisões do lote, da rede, do terreno, das regras, do algoritmo e, no futuro, das camadas de restrição;
- uma avaliação com algum componente desatualizado nunca aparece como `Valid`.

**Invariantes obrigatórios** (relatório C2 §5.3):
- I1 a I7;
- equivalência byte a byte entre o estado incremental e a reconstrução integral, em toda operação e em todo Undo e Redo, verificada pela suíte automatizada.

### 5. Descoberta de candidatos

- `ILotCandidates` é a interface de descoberta dos lotes afetados. O conjunto vem da união de:
  - a região suja;
  - o índice reverso via → lotes.
- A primeira implementação é **varredura**, com custo medido no U08.4.
- Um índice espacial genérico no Core (U08.2) só entra se a medição justificar. Ele precisa ter comportamento idêntico ao da varredura e seguir o método da A5: oráculo, ganho na operação completa e validação Unity.
- Esse índice é **separado** do vetor de candidatos de `RoadFootprint` (A5, transitório por proposta).

### 6. História do lote

- O lote é uma entidade com **história de transformação territorial**, que a C2 não pode destruir. São precondições obrigatórias:
  - nenhuma operação apaga e recria um lote;
  - toda transformação (criar, editar contorno, dividir, unir, encerrar) é um comando identificável, com antecessores e sucessores conhecidos no histórico da sessão.
- **A persistência da linhagem de lotes entra depois**, numa seção própria do `UWS1`, por emenda ao ADR 0008, num marco posterior à C2. Até lá vale o ADR 0008 §6 (linhagem só na sessão).
  - **Trade-off aceito pelo responsável:** saves gravados entre a C2 e essa emenda não terão a história anterior.
- Ocupação, valorização, abandono e uso pertencem a outros sistemas e se ligam ao `LotId`.

### 7. Persistência

O ADR 0008 cobre a C2 sem emenda. A condição dele é satisfeita pela revisão do ADR 0002 de 16/12/2026.

## Consequências

- **O U08.1 pode ser autorizado com:**
  - geometria de lote;
  - `PolygonOps` com furos e várias partes;
  - os estados acima;

  depois da PoC do Clipper2.
- **O U07.0 pode ser autorizado com:**
  - a revisão do ADR 0002;
  - as alterações restritas ao "chão natural = 0".
- **O U08.4 inclui:**
  - linhagem de divisão no `NetworkDelta`;
  - `ILotCandidates` por varredura;
  - regras de revalidação;
  - medição do custo.
- **O Plano Estratégico §4 e o relatório C2** recebem notas de alinhamento (frente na aresta, `accessPoints` fora do `Lot`, `NoValidFrontage`).
- **O Sistema 04** consome:
  - `ITerrain`;
  - referência de frente;
  - `NetworkDelta`;
  - índice, se existir.

  Não duplica nenhum deles.

## Fora de escopo

- Mobilidade, rede de pedestres e acessos (Sistemas 03 e 04).
- Envelhecimento (proposta de ADR própria): o lote não envelhece fisicamente.
- Geração de edificações e envelope 3D.
- Validação regional, restrições territoriais, propriedade, zona, valor e tributação.
- Terreno procedural e terreno real.
- Linhagem persistida (emenda futura ao ADR 0008).
