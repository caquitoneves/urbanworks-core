# C2 · Fundação territorial: lotes em polígono livre — relatório consolidado de investigação

> **Situação:** proposta para revisão, **revisão 2**. Não é decisão aprovada, não altera ADRs oficiais e não autoriza implementação.
> **Revisão 2 (15/12/2026):** incorpora a primeira revisão do responsável:
> - continuidade das frentes pela linhagem das vias (§5.4);
> - avaliação com selo de dependências completo (§5.5);
> - sequência com varredura inicial atrás de `ILotCandidates` (§11);
> - restrições territoriais futuras fora do `Lot` (§14);
> - equivalência do Undo e do Redo como requisito obrigatório (§5.2, pergunta 6);
> - seção 13 reclassificada.
> 
> A versão 1 fica guardada fora do repositório, na pasta de rascunho da sessão.
>
> **Alinhamento do U08.0 (16/12/2026).** As decisões estão registradas no [ADR 0010](../../decisoes/0010-lote-territorial-e-contrato-rua-lote.md), no [kickoff](kickoff-c2.md) e na [nota de alinhamento](nota-alinhamento-c2.md). Onde este relatório divergir deles, eles prevalecem:
> - o estado `SemAcesso` (§4.4) passa a `NoValidFrontage`, com `RequiresOtherSystemAnalysis` quando couber, e os estados ganham identificadores em inglês;
> - o `Lot` não recebe `accessPoints[]`; acessos são do Sistema 03;
> - a frente não tem tipo, e `(LotId, edgeIndex, s0)` não é identificador estável;
> - revalidação não é recriação (regras do ADR 0010 §4);
> - `BuildableArea` é região em planta com várias partes e furos; o envelope 3D é futuro;
> - a linhagem persistida de lotes entra por emenda posterior ao ADR 0008;
> - o ADR 0002 foi revisado (§10.4 resolvida).
> **Data:** 15/12/2026. **Base investigada:** `C:/dev/urbanworks/desenvolvimento` (cópia da base `9542f5d` com as 18 alterações locais do M4.5) e o remoto `origin/main` (`a002e67`, visão do jogo).
> **Documentos irmãos:** [proposta de ADR de persistência territorial](adr-proposta-persistencia-territorial.md) · [proposta de ADR de idade, condição e manutenção](adr-proposta-idade-condicao-manutencao.md).

## 0. Resumo executivo

1. **Lot × Parcel:** uma única entidade, `Lot`, como unidade territorial operacional com identidade estável. Ela **não** é parcela cadastral, propriedade nem ocupação. Nenhum campo é reservado para esses domínios. A separação fica possível por regras de identidade e de fronteira, não por uma segunda entidade criada agora.
2. **Contrato rua → lote:** a revalidação é parte central da arquitetura.
   - A relação do lote com a rede tem duas camadas:
     - uma **referência** persistida: a geometria da frente muda só por comando de lote, e a via de apoio segue a linhagem da via ou a aceitação explícita do jogador (§5.4);
     - uma **avaliação** derivada, recalculada e nunca tratada como verdade.
   - Toda `Change` da rede publica uma **região suja** e um **conjunto de vias tocadas**.
   - Os lotes afetados saem de um índice espacial de lotes e de um índice reverso via → lotes.
   - A avaliação entra na mesma transação da `Change`, inclusive na prévia.
   - Uma referência integral comprova a equivalência.
3. **Persistência:** um contêiner de save com seções versionadas. A seção de rede carrega os bytes UWR atuais sem alteração, e a seção de lotes nasce na versão 1. Detalhes na proposta de ADR.
4. **Idade e envelhecimento:** não existe ADR de envelhecimento em nenhuma fonte (base, remoto, branch `docs/reestruturacao-documental`). Proponho um ADR separado e posterior. C2 não depende dele; a única dependência comum é o tempo de jogo e o histórico.
5. **Geometria:** Clipper2 (C#, Boost 1.0, `netstandard2.0`), atrás de uma fachada no Domain, com a geometria autoritativa em `double` e o Clipper2 só para produtos derivados. As tolerâncias de jogo ficam muito acima da quantização. NetTopologySuite é a alternativa se surgir necessidade de modelo GIS.
6. **`ITerrain`/`FlatTerrain`:** é obrigação do ADR 0002 na Fase 1, não um stub preventivo. Com `FlatTerrain` em altura 0,0, o comportamento atual se preserva bit a bit. Há uma tensão documental sobre o greide a resolver (seção 10.4).
7. **Marcos:** a série **U08 · Fundação territorial** (mais **U07.0** para o terreno), com nove entregas de 8 a 50 horas cada, revisadas e aprovadas uma a uma. A trilha M4.x fica reservada à sinalização.
8. **A1, A2 e A3:** C2 precisa do contrato incremental desde o início, mas não precisa que A1, A2 e A3 estejam prontos. A seção 6 traz os cenários de decisão. Nenhum resultado das séries foi presumido.

## 1. Decisões recomendadas

| # | Decisão recomendada | Fundamento |
|---|---|---|
| R1 | `Lot` como entidade territorial única no Early Access, com `LotId` próprio e monotônico | Sistema 02 §3.2 e §19 (itens 5–7); Sistema 03 §4.1.1; matriz de propriedade, linha 49 ("Lote, geometria e frentes · Editor do Core · Fase 1 · Aprovado") |
| R2 | Relação lote–rede em duas camadas: **referência** (persistida) e **avaliação** (derivada) | Sistema 02 §3.3 (derivados não são verdade); Plano §5.5 ("frente perdida" exige memória da frente anterior) |
| R3 | Avaliação síncrona dentro da transação da `Change`, prévia incluída | Sistema 02 §11.1–11.3; Plano §5.5 |
| R4 | Rua sobre lote: recusa; frente perdida: confirmação com aviso, sem bloqueio | Plano §5.5; Sistema 03 §11 ("perder acesso não destrói a ocupação") |
| R5 | Uma entrada de histórico composta: rede + resultados de lotes | Sistema 02 §11.4; Plano §5.5 ("o desfazer restaura rua e lotes exatamente") |
| R6 | Um índice espacial único no Core (`Spatial/`), usado primeiro pelos lotes | ADR 0003 §2 (Fase 1); Sistema 02 §17 (não criar segunda infraestrutura espacial) |
| R7 | Contêiner de save com seções; a UWR atual vira a seção de rede sem alteração de bytes | Restrição permanente (UWR1 intocado); `NetworkSnapshot` já tem seis variantes de *magic* |
| R8 | Clipper2 atrás de uma fachada; `double` como dado autoritativo; quantização fixa e documentada | Sistema 03 §5.1 e §5.3; Plano §5.2 |
| R9 | `ITerrain` no Domain e `FlatTerrain` como primeiro marco técnico, com equivalência bit a bit | ADR 0002 §1 e §5 (Fase 1); Plano §6.1 (Fase 1: "`ITerrain` plano") |
| R10 | Nomenclatura U07/U08 do plano operacional | Plano operacional §2; a trilha M4.x pertence ao USA P0 |

## 2. Alternativas consideradas e descartadas

| Tema | Alternativa | Motivo do descarte |
|---|---|---|
| Lot × Parcel | `Lot` e `Parcel` separados já | Nenhum requisito do pacote USA P0 demonstra a necessidade (Sistema 02 §3.2: "deve ser demonstrada pelos requisitos reais"). Criaria sincronização entre duas geometrias sem consumidor. |
| Lot × Parcel | Só `Parcel` | Contradiz o vocabulário aprovado ("lote operacional", Sistema 03 §3.1) e a matriz (linha 49). Mistura identidade cadastral (Fase 2+) com a ferramenta da Fase 1. |
| Frentes | Guardar só `roadId + [t0, t1]` da via (Plano §4) | A divisão reaproveita o ID no primeiro trecho e cria IDs novos para os demais; a fusão remapeia por `Replaced`. Uma referência só pela via exige remapeamento em toda `Change` e perde a ligação com a aresta do lote. Proposta: intervalo na **aresta do lote**, com a via como procedência (seção 4.3). |
| Frentes | Não guardar nada e recalcular tudo | Não permite reportar a **frente perdida** nem distinguir "nunca teve frente" de "perdeu a frente" (Plano §5.5). |
| Revalidação | Assíncrona, em segundo plano | Esconde consequências da prévia e da confirmação (Sistema 02 §11.2) e complica o Undo. Fica para escalas maiores, se as medições pedirem. |
| Revalidação | Sob demanda do jogador | Contraria o Plano §5.5 ("o jogo aponta exatamente os acessos a corrigir"). |
| Persistência | Estender a UWR com mais um *magic* (UWR7) | Aumenta a matriz de variantes já em seis e acopla rede e território num formato só. |
| Persistência | JSON | Exige cuidado com a ida e volta exata de `double`, ocupa mais espaço e não segue o binário com SHA-256 já adotado. Pode servir para dumps de diagnóstico. |
| Geometria | Implementação própria de operações booleanas | Alto risco de robustez (degenerescências, colinearidade, sobreposição de arestas) sem benefício de produto. |
| Geometria | LibTessDotNet | Triangulação e regras de enrolamento, sem *offset*. Licença SGI FSL B 2.0. Útil talvez para a malha do lote, não para validação. |
| Índice | Índice só para lotes, separado de um futuro índice de vias | Viola o Sistema 02 §17. Proposta: um componente genérico, consumido primeiro pelos lotes. |
| Envelhecimento | Unificar com a persistência | São responsabilidades e fases distintas (seção 8). |

## 3. Evidências documentais (referências exatas)

**Produto e visão**
- `origin/main:docs/produto/visao-do-jogo.md` §1, §2 e §4: construção e geometria são "a fundação física da cidade, não o objetivo final". As parcelas estão na "cidade física".
- `docs/02-modelo-de-produto.md` §12.9: o aceite mínimo do quarteirão inclui um lote irregular e a reedição da rua com efeito sobre lote e acesso.

**Plano Estratégico**
- §4 (entidade Lote): `frontages[]` com `roadId + [t0, t1]`, `buildableArea`, `accessPoints[]` e `status` (ok, sem_acesso, desatualizado); declividade calculada pelo terreno.
- §4 (Prédio): `lotId`.
- §5.2 (regras de lote): polígono simples, área mínima de 125 m², frente mínima de 5 m com tolerância de 0,5 m, invasão maior que 0,5 m² recusa, recuos 3/1,5/2 m (valores de teste de origem brasileira; o pacote USA traz os do EA).
- §5.5: edição não destrutiva, frente perdida, `SemAcesso`, recusa de rua sobre lote, equivalência entre revalidação seletiva e integral.
- §6.1: a Fase 1 inclui `ITerrain` plano e Command/Undo.
- §9 (item 2): lotes, recuos, frentes e revalidação de acesso.
- Modelo tributário americano: o *Property Tax* é municipal, arrecadado pelo condado.

**ADRs**
- 0002 §1: `ITerrain`, "nenhum código do Core assume chão = 0"; derivados do relevo são calculados, nunca guardados.
- 0002 §5: `FlatTerrain` na Fase 1.
- 0003 §2: marcação de sujo e índice espacial no Core desde a Fase 1.
- 0005: validade geométrica separada da viabilidade.

**Sistemas e especificações**
- Sistema 02: §3.2 (lote × parcela), §3.3 (derivados), §3.4 e §4.1–4.4 (identidade e linhagem), §3.5 (frente × acesso), §6.6 (estados de validação, "ausência de informação não significa aprovação"), §9.1 (vias), §11 (transação, Undo/Redo), §17 (incremental, índice único), §18 (editor de precisão), §19 (princípios).
- Sistema 03: §3.1–3.2, §4.1.1 (funcionar sem `Parcel`), §5.1–5.3 (Clipper2, curvas, precisão), §11 (perda de acesso), §12.1 (altura por `ITerrain`), §13 (persistência do layout).
- Especificação de ocupação de lotes §2 e §2.3; especificação de reconfiguração fundiária (linha 58: "não confundir lote, edifício e ocupação numa única entidade").
- Matriz de propriedade de dados: linhas 48–51 e 187–189.

**Código**
- `Application/Sketchbook.cs`:
  - `Change` com `Before`, `After`, `Removed`, `Replaced`, `RetiredNodes` e anéis;
  - histórico linear `List<Change>` com cursor;
  - IDs monotônicos que nunca são reutilizados (linhas 349–362).
- `Application/RoadConnections.cs`: a divisão reaproveita o ID original no primeiro trecho (`reuse ? original : id++`).
- `Application/NetworkSnapshot.cs`: `Magic` UWR1 a UWR6, binário com SHA-256 e limite de 64 MiB.
- `Domain/Alignment.cs`: `Point` 2D (X, Z).
- `Domain/VerticalProfile.cs`: o greide padrão é plano; as alturas entram na identidade das conexões (`Sketchbook.cs:97`).
- `Client/SketchView.cs:28`: projeção do cursor num plano fixo em y = 0.
- `Client/SurveyOverlay.cs:352, 385`: y = 0.

## 4. Contratos arquiteturais

### 4.1 Camadas

| Camada | Novos contratos |
|---|---|
| Domain | `ITerrain`, `FlatTerrain`; `LotPolygon` (validação e predicados); `PolygonOps` (fachada sobre a biblioteca); `Frontage`; `SetbackRules` (valores vindos de fora); `BuildableArea`; `LotEvaluation` (resultado puro e determinístico) |
| Application | `LotBook` (estado, IDs, revisão), comandos de lote, transação composta com a rede, histórico unificado, `SpatialIndex` genérico, `NetworkDelta` publicado pela `Change`, `LotRevalidator`, reconstrução de referência |
| Client | ferramenta de lote, prévia, diagnóstico (frente perdida tracejada em vermelho, área de conflito), malha do lote |
| Packs | regras de lote do pacote USA como dados, sem regra regional no Core (Sistema 02 §15) |

### 4.2 Estado do lote (proposta)

| Campo | Natureza | Observação |
|---|---|---|
| `LotId` | autoritativo, persistido | monotônico; nunca reaproveitado; independente de geometria (Sistema 02 §4.1) |
| `Boundary` | autoritativo, persistido | anel em metros (`double`); validado como polígono simples, côncavo aceito. Curvas na borda: Fase 2 (Sistema 03 §5.2) |
| `ReferenceFrontages[]` | autoritativo, persistido | intervalos `[s0, s1]` na **aresta do lote** (índice da aresta e parâmetro de comprimento) e o **`roadId` de apoio**. A geometria da frente muda só por comando de lote. A via de apoio muda só por comando de lote, por aceitação explícita do jogador ou pela linhagem da via (§5.4) |
| `Evaluation` | derivado, cache | frentes atuais, frentes perdidas, **frentes candidatas** (via nova sem linhagem sob a borda), classificação das arestas (frente, lateral, fundo), área edificável, estado, conjunto de dependências e **selo completo de dependências** (§5.5) |

**Não entram agora (D-04b):** zona, proprietário, valor, edifícios, *layout*, idade, condição.

### 4.3 Por que a frente é ancorada na aresta do lote

- A geometria do lote não muda quando a rua muda (Plano §5.5: "os vértices do lote ficam no lugar").
- O intervalo na aresta do lote é, portanto, estável sob qualquer `Change` da rede.
- A frente tem duas partes com regras diferentes:
  - **geometria da frente:** o trecho da borda do lote; estável e só alterado por comando de lote;
  - **via de apoio:** qual via sustenta a frente; segue a **identidade e a linhagem** da via (§5.4), nunca a mera proximidade.
- A exigência do Plano §5.5 ("cada frente é levada para o trecho novo que ela cobre") é atendida pela linhagem de divisão: o trecho novo herda a frente porque descende da via original, e não porque está perto.
- **Divergência com o Plano §4 (`roadId + [t0, t1]` na via):** a proposta troca o parâmetro da via pelo da aresta do lote e mantém o `roadId` de apoio. Se aprovada, exige uma nota no Plano.

### 4.4 Estados de avaliação (alinhados ao Sistema 02 §6.6)

`Válido` · `VálidoComFrentesPerdidas` · `SemAcesso` · `Inválido` (geometria, invasão, área) · `Pendente` · `Inconclusivo` · `RegraIndisponível`.

**Regra:** `Pendente` e `RegraIndisponível` nunca aparecem como `Válido`.

## 5. Contrato rua → lote (central em C2)

### 5.1 Fluxo

1. A rede abre a proposta e calcula a `Change`, como hoje.
2. A `Change` publica um **`NetworkDelta`**, produto da mesma transação:
   - vias tocadas: `Before`, `After`, `Removed`, mais o mapa `Replaced`;
   - peças de junção recriadas;
   - **região suja**: a união das caixas das pegadas antigas e novas, ampliada pela margem de avaliação, que é a soma da tolerância de frente (0,5 m), do maior recuo aplicável e da tolerância de discretização.
3. O `LotRevalidator`:
   - obtém os lotes candidatos;
   - avalia cada candidato contra a rede proposta;
   - aplica os vetos (rua sobre lote recusa a `Change` inteira);
   - produz um **`LotDelta`** com avaliações antes e depois.
4. Prévia: o cliente mostra a `Change` e o `LotDelta` (lotes afetados, frentes perdidas, conflitos) sem mudar o estado.
5. Confirmação: um único `Commit` aplica `Change` e `LotDelta` e registra uma entrada composta no histórico.

### 5.2 As oito perguntas

1. **Como identificar os lotes potencialmente afetados?** Pela união de dois conjuntos:
   - **geométrico:** a consulta do índice espacial de lotes com a região suja;
   - **referencial:** o índice reverso `roadId → lotes`, construído a partir das dependências registradas em cada avaliação.
   
   O conjunto referencial pega os lotes cuja via de apoio sumiu, foi dividida ou fundida, mesmo quando a nova geometria não toca o lote. O geométrico pega os lotes que ganham frente candidata ou passam a ser invadidos. Alterações de terreno e de regras também tornam lotes candidatos (§5.5).
2. **Como descobrir o que reavaliar?**
   - **Frentes:** só as arestas do lote cuja caixa cruza a região suja ou que tenham dependência numa via tocada.
   - **Acessos:** derivam das frentes; reavaliados quando alguma frente muda.
   - **Classificação das arestas e recuos:** reavaliados só se a classificação mudou (frente, lateral ou fundo), porque o recuo depende dela.
   - **Área edificável:** recalculada só quando a classificação ou as regras mudam.
   - Na primeira versão, pode-se reavaliar o lote inteiro: a granularidade por aresta é otimização, desde que a equivalência (pergunta 8) se mantenha.
3. **Que dados o lote mantém sobre a rede?** As frentes de referência (seção 4.2) e, no cache de avaliação, o conjunto de dependências (`roadId`s e peças de junção), o selo de revisão e os resultados. Nada da geometria da via é copiado para o lote.
4. **Inválido × pendente.**
   - **Inválido** é um resultado: uma avaliação concluída sobre a revisão vigente, com motivo e local.
   - **Pendente** é a ausência de avaliação válida para o estado vigente: algum componente do selo de dependências (§5.5) é mais antigo que o vigente, ou o lote está marcado como sujo e ainda não foi avaliado.
   - No desenho síncrono, não há pendentes depois do `Commit`. Eles existem durante a prévia, logo depois da abertura de um save (antes da revalidação inicial), quando uma regra regional está indisponível (`RegraIndisponível`) ou numa futura avaliação adiada por orçamento.
   - A interface nunca mostra um pendente como válido.
5. **Automática ou por ação do jogador?**
   - A **avaliação** é automática e faz parte da proposta: o jogador vê as consequências antes de confirmar.
   - A **correção** é sempre ação do jogador.
   - O **veto** de rua sobre lote é automático (recusa com a área em conflito).
   - A **perda de frente** não bloqueia: aparece na prévia e na confirmação como consequência.
   - Nada é demolido ou alterado nos lotes sem comando.
6. **Como Undo e Redo restauram vínculos e resultados?**
   - A entrada do histórico guarda a `Change` da rede e o `LotDelta` com as avaliações imutáveis antes e depois dos lotes afetados.
   - O Undo reaplica a rede antiga e **restaura** as avaliações anteriores sem recalcular. O Redo restaura as posteriores.
   - Como as referências só mudam por comandos de lote, um Undo de rua nunca as altera.
   - **Requisito obrigatório, não ferramenta de diagnóstico:**
     - toda a suíte automatizada verifica, em todo Undo e todo Redo, que o restaurado é byte a byte igual à reconstrução integral (I1 e I2);
     - as compilações de desenvolvimento também verificam isso em execução;
     - o restaurado inclui relações (via de apoio, linhagem aplicada), avaliações, estados e dependências, e não só números e geometrias;
     - uma divergência é defeito bloqueante do marco.
   - Na compilação de lançamento, a restauração não recalcula: a correção dela é garantida pelos testes acima.
7. **Como não percorrer todos os lotes?**
   - pelo índice espacial e pelo índice reverso (pergunta 1);
   - pela região suja limitada às pegadas tocadas;
   - pela publicação do `NetworkDelta` pela `Change`, em vez de descobrir as mudanças comparando a rede inteira (o mesmo princípio de A2).
   
   Os custos ficam proporcionais a lotes candidatos mais arestas, não ao total de lotes.
8. **Como garantir a equivalência?** Com uma **reconstrução de referência** que avalia todos os lotes do zero contra a rede vigente:
   - testes automáticos executam, depois de cada operação, a comparação bit a bit entre o estado incremental e a referência (avaliações, estados, áreas e dependências);
   - sequências aleatórias de criar, mover, dividir e fundir vias, com Undo e Redo intercalados;
   - os casos obrigatórios do Plano §5.5: esquina com divisão, avenida movida junto a três lotes, rua sobre lote;
   - uma chave de diagnóstico para rodar a referência em execução de desenvolvimento.
   
   É o mesmo padrão já aplicado no M4.5 (equivalência bit a bit entre o incremental e o cálculo do zero).

### 5.3 Invariantes verificáveis

- **I1:** para toda revisão confirmada, `Evaluation(lote) == Referência(lote, rede)` para todo lote.
- **I2:** o Undo seguido do Redo devolve avaliações byte a byte iguais.
- **I3:** um lote fora do conjunto candidato tem avaliação idêntica antes e depois da `Change`.
- **I4:** nenhuma `Change` confirmada deixa uma rua invadindo um lote acima do limite.
- **I5:** a ordem de avaliação não muda o resultado: os candidatos são processados por `LotId` crescente.
- **I6:** nenhuma via sem linhagem herda a via de apoio de uma frente de referência (§5.4).
- **I7:** nenhuma avaliação com algum componente de selo desatualizado é apresentada como `Válido` (§5.5).

### 5.4 Continuidade das frentes pela linhagem das vias

**Constatação no código:**
- a fusão registra a linhagem (`Change.Replaced`, removido → sobrevivente; `SegmentTopology.cs:189`);
- a divisão não registra: os trechos novos recebem IDs a partir de `firstNew` (`RoadConnections.cs:127`) sem indicar de que via vieram, e uma mesma `Change` pode dividir várias vias.

**Novo requisito do contrato:** o `NetworkDelta` publica um **mapa de linhagem** explícito para cada via de `After`:

| Tipo | Significado |
|---|---|
| `Mesma` | mesmo ID; geometria alterada (mover, remodelar) |
| `Divisão` | trecho novo que descende de uma via de `Before` |
| `Fusão` | sobrevivente que absorve uma ou mais vias |
| `Nova` | sem antecessora |

Mais a lista de vias **removidas** sem sucessora.

**Regras de continuidade da via de apoio:**

| Situação da via de apoio | Resultado na avaliação | Referência persistida |
|---|---|---|
| `Mesma`, e a geometria ainda sustenta o trecho | frente válida | inalterada |
| `Mesma`, mas a geometria deixou de sustentar | **frente perdida** | inalterada (a perda é mostrada; nada é apagado) |
| `Divisão`: os trechos descendentes cobrem o intervalo | frente válida, dividida em subintervalos se cruzar a emenda entre trechos | atualizada pela linhagem (via de apoio = descendente que cobre cada subintervalo) |
| `Fusão`: o sobrevivente absorve a via de apoio | frente válida se a geometria sustenta | atualizada pela linhagem (via de apoio = sobrevivente) |
| Removida sem sucessora | **frente perdida** | inalterada |
| Via `Nova` (sem linhagem) sob o mesmo trecho da borda | **frente candidata**, nunca válida automaticamente | inalterada até o jogador aceitar |

**Consequências:**
- O Undo de uma remoção devolve a mesma via (mesmo ID). A frente volta a valer sem ação do jogador, como pede o Plano §5.5 ("se a rua volta, a pendência some").
- Redesenhar uma rua parecida no lugar não restaura a frente sozinho: o jogo mostra a candidata e o jogador aceita com um comando, que entra no histórico.
- A atualização da referência pela linhagem faz parte do `LotDelta` da mesma transação e volta com o Undo.
- **A decidir:** se a aceitação da frente candidata é individual, por lote ou em lote (seção 13).

### 5.5 Dependências e selo de validade da avaliação

A avaliação de um lote depende de mais que a rede. O selo registra **revisões independentes** de cada fonte:

| Fonte | Revisão | O que invalida | Como os lotes afetados são achados |
|---|---|---|---|
| Geometria do próprio lote | revisão do lote | comando de lote | o próprio comando |
| Rede viária | revisão da rede, mais as vias usadas | `Change` | §5.2, pergunta 1 |
| Terreno (`ITerrain`) | revisão do terreno (por região quando houver blocos) | alteração de relevo, a partir do U07.1 | consulta espacial pela região alterada |
| Regras de lote (pacote regional, jurisdição) | versão das regras | troca ou atualização de regras | todos os lotes da jurisdição (operação rara e explícita) |
| Restrições territoriais (futuro, §14) | revisão das camadas de restrição | criar ou alterar uma restrição | consulta espacial pela área da restrição |
| Algoritmo de avaliação | versão do algoritmo | atualização do jogo | todos, na abertura do save |

**Regras:**
- A avaliação só é `Válido` quando **todos** os componentes do selo coincidem com o estado vigente. Caso contrário é `Pendente` (I7).
- Uma mudança de regras ou de algoritmo é onde o estado `Pendente` existe de forma legítima: a reavaliação pode ser feita em lote, com a interface sinalizando os lotes ainda não reavaliados.
- O selo é derivado e não é gravado no save (proposta de ADR de persistência, §3). Na abertura, todos os lotes são avaliados contra o estado carregado.

## 6. Relação com A1, A2 e A3 e as séries

**Princípio:** C2 define e cumpre o **contrato** incremental desde o primeiro marco. A estrutura que o atende pode começar simples, com a semântica fixada pelos testes de equivalência.

| Cenário observado nas séries (a confirmar; nenhum resultado foi presumido) | Leitura | Decisão sugerida |
|---|---|---|
| Os estágios 6.1–6.3 e os laços do `TryPlan` crescem com V em escopo fixo e já pesam nas redes do protocolo | A validação de vias é global; C2 acrescentaria o veto rua × lote, mais um teste global | **A1 antes de C2**, ou no mesmo marco do índice (U08.2): um único `SpatialIndex` para vias e lotes |
| A verificação do plano e o `Bake` sem edição (categoria 5) crescem com V e dominam a edição local; a B′ mostra propagação de fase cara | Falta a publicação de conjuntos sujos pela `Change` | **A2 junto com o U08.4:** o `NetworkDelta` do contrato rua → lote é a mesma publicação que A2 precisa |
| A prévia por quadro cresce com a rede (B-P e sessão P) | Avaliar lotes a cada quadro somaria custo | **A3 antes do U08.6** (prévia de lotes no arrasto), ou prévia de lotes só ao soltar o mouse |
| Os custos globais existem, mas são pequenos em termos absolutos nas redes da Fase 1 e do quarteirão | Não há gargalo que justifique infraestrutura antes | **C2 sem A1–A3**, mantendo o contrato e a equivalência; trocar a descoberta por índice depois, sem mudar a semântica |

**Riscos de fazer C2 sem infraestrutura incremental:**
1. Revalidar todos os lotes a cada edição e a cada quadro de prévia, o que fica proporcional ao território inteiro.
2. Fixar uma semântica que depende de "olhar tudo" e depois não ter equivalência ao introduzir índices.
3. O veto de rua sobre lote virar mais um laço global ao lado de `NewContact` e `Intersects` (H3).
4. Pressão por otimizar no meio de C2, misturando escopos.

**Mitigação:** a interface `ILotCandidates` e a reconstrução de referência desde o U08.4. A implementação por varredura só é aceitável com essa interface, como passo explícito e medido.

## 7. Persistência

Ver [proposta de ADR](adr-proposta-persistencia-territorial.md). Em resumo:
- um contêiner `UWS1` (*Urbanworks Save*) com seções versionadas e SHA-256 do arquivo;
- a seção `NETW` carrega a carga UWR atual **byte a byte** (o leitor atual é reaproveitado);
- a seção `LOTS` versão 1 traz `nextLotId`, contorno e frentes de referência;
- derivados não são gravados e são recalculados na abertura;
- os arquivos UWR1 a UWR6 continuam abertos como rede sem lotes.

## 8. Relação com o envelhecimento

Ver [proposta de ADR](adr-proposta-idade-condicao-manutencao.md).
- **Constatação:** não há ADR de envelhecimento pendente registrado. Existem só diretrizes: Sistema 01 §3.5 e §9–12, especificação do ciclo de vida item 3 (Fase 5), Sistema 06 §194 e a matriz de propriedade (linha 332, "registro silencioso").
- **O lote não envelhece fisicamente.** O solo não se desgasta como um edifício ou uma rede. O lote tem tempo de criação e linhagem (histórico), não condição física.
- **Responsabilidades comuns às duas propostas:** identidade estável, tempo de jogo como referência e registro de eventos (Sistemas 11 e 12).
- **Decisões que ficam independentes:**
  - o modelo de condição (fatores, taxas e manutenção) é dos Sistemas 01 e 06, nas Fases 3 a 5;
  - a persistência territorial é da Fase 1;
  - a persistência não reserva campo de idade nem de condição (D-04b); o contêiner aceita uma seção nova quando o modelo for aprovado.

## 9. Bibliotecas de geometria

### 9.1 Topologia × precisão numérica

- **Robustez topológica:** os predicados (orientação, interseção, inclusão) nunca se contradizem, então o resultado de uma operação booleana é um conjunto de anéis válido, sem fendas, lascas invertidas ou arestas cruzadas.
- **Precisão numérica:** é o quanto as coordenadas resultantes se aproximam das verdadeiras.
- **O Clipper2** trabalha internamente com inteiros de 64 bits (`Point64`): os predicados são exatos na grade quantizada, o que garante a topologia, ao preço de arredondar os vértices para a grade. Com escala de 10⁴ por metro (0,1 mm), o erro de posição fica abaixo de 0,05 mm. O alcance cobre com folga um recorte de dezenas de quilômetros. A escala precisa ser fixada e documentada.
- **NetTopologySuite** trabalha em `double`. O `OverlayNG` com modelo de precisão fixo usa *snap-rounding* (robusto). Com precisão flutuante, recorre a heurísticas de *snapping*.
- **No Urbanworks:**
  - a geometria autoritativa continua em `double` e nunca faz ida e volta pela biblioteca;
  - os produtos derivados (área edificável, interseções, verificação de invasão) podem ser quantizados;
  - as tolerâncias de jogo (0,5 m de frente, 0,5 m² de invasão, 2,5 cm de discretização) estão três ou mais ordens de grandeza acima da quantização. A quantização só pode decidir um resultado exatamente na fronteira de uma tolerância, e esses casos de fronteira precisam de teste próprio.

### 9.2 Comparação

| Critério | **Clipper2 (C#)** | **NetTopologySuite** | **LibTessDotNet** | **Implementação própria** |
|---|---|---|---|---|
| Licença | Boost Software License 1.0 (fontes secundárias e documentação oficial; **conferir o arquivo LICENSE do repositório**) | BSD-3-Clause segundo o NuGet; um agregador lista "other". **Conferir o LICENSE da versão adotada** | SGI Free Software License B 2.0 (README e NuGet) | não se aplica |
| Uso comercial | permitido pela Boost 1.0 | permitido pela BSD-3 | o texto da SGI B 2.0 precisa de leitura jurídica | — |
| Alvo | `netstandard2.0`, sem dependências (NuGet 1.2.4; a versão atual é a 2.0.0) | `netstandard2.0` (NuGet 2.6.0) | `netstandard` | — |
| Unity e IL2CPP | C# puro; **verificar** em IL2CPP | C# puro e grande; **verificar** IL2CPP e uso de reflexão | usado em pacote da própria Unity (SpriteShape) | — |
| Booleanas e interseção | sim, núcleo da biblioteca | sim (`OverlayNG`) | só por regras de enrolamento | alto custo e risco |
| *Offset* | `InflatePaths`, uniforme por caminho | *buffer* uniforme (há parâmetros de *buffer*; **verificar** o *buffer* de um lado só) | não | — |
| Côncavos | sim | sim | sim | — |
| Degenerados | limpeza e preenchimento por regra; o Urbanworks deve **recusar** antes, não corrigir em silêncio | `IsValid` e `MakeValid` | tolera | — |
| Estabilidade numérica | inteira, exata na grade | `double` com modelo de precisão | `double` | depende da implementação |
| Peso | pequeno | grande (modelo GIS completo) | pequeno | — |
| Manutenção | autor principal único (risco de continuidade); fontes vendáveis pela Boost | comunidade ativa (porta do JTS) | estável, pouco ativo | interna |

### 9.3 Recomendação

**Clipper2 em C#, fixado numa versão e atrás da fachada `PolygonOps` do Domain**, como **direção de investigação**. A adoção como dependência de produção exige três verificações, no U08.0 ou numa prova de conceito autorizada:
1. leitura do arquivo LICENSE oficial da versão escolhida;
2. compatibilidade com Unity e IL2CPP;
3. comportamento da quantização nos casos de fronteira das tolerâncias do jogo.

**Uso previsto:**
- **validação de lote:** a simplicidade, a área e as invasões são verificadas na fachada, e um polígono degenerado é recusado com motivo;
- **área edificável:** recuos diferentes por aresta, montados com faixas por aresta (polígonos de recuo de cada aresta classificada), união das faixas e diferença em relação ao lote.

O *offset* uniforme não atende a recuos por tipo de aresta, então a operação booleana é o mecanismo principal, e não o *offset*. A biblioteca é escolhida pela robustez das booleanas, não pelo *offset*.

**Riscos e mitigação:**
1. **Continuidade do mantenedor:** a licença Boost permite incorporar o código-fonte (*vendoring*), e a fachada limita a troca.
2. **Mudança de comportamento entre versões:** fixar a versão e manter testes de referência com resultados gravados.
3. **IL2CPP e *stripping*:** verificar antes de adotar, num marco documental com prova de conceito autorizada.
4. **Duas compilações:** a Unity e o `Tools/Urbanworks.Model` (`netstandard2.1`/`net10.0`) devem usar a mesma versão e as mesmas fontes.
5. **Licença:** conferir o LICENSE oficial e registrar a atribuição.

**Alternativa de reserva:** NetTopologySuite, se a Fase 2 exigir um modelo GIS (validação OGC, `MakeValid`, operações espaciais amplas) ou a Fase 3.5 trouxer dados vetoriais reais.

## 10. `ITerrain` e `FlatTerrain`

### 10.1 Justificativa

ADR 0002: "nenhum código do Core assume chão = 0"; `FlatTerrain` na Fase 1. Plano §6.1: "`ITerrain` plano" na Fase 1. Sistema 03 §12.1: o lote não tem terreno próprio. A abstração atende a um consumidor real de C2: a declividade do lote, que é calculada e não guardada (Plano §4).

### 10.2 Dependências atuais de altura

| Local | Uso hoje | Com `ITerrain` |
|---|---|---|
| `VerticalProfile` (greide) | padrão plano (0) e gravado na UWR | ver 10.4 |
| `Sketchbook` (conexões) | altura entra na identidade da conexão (mesma cota) | inalterado: compara alturas de projeto |
| `SketchView.cs:28` (`Plane` em y = 0) | projeção do cursor | consulta o terreno; plano equivalente com `FlatTerrain` |
| `SurveyOverlay` (y = 0) | sobreposições na tela | altura do terreno no ponto |
| Malha do chão (y = −0,1) | apresentação | gerada do terreno |
| Lotes (novo) | declividade e desnível | derivados de `HeightAt` sobre o contorno |

### 10.3 Contrato mínimo

- `ITerrain.HeightAt(Point p) → double`, em metros, com `Point` em planta (X, Z).
- `FlatTerrain(height = 0.0)`.
- A instância pertence ao estado da cidade (Application) e é persistida como seção `TERR` do contêiner, com o tipo e os parâmetros (ADR 0002 §3).

**Contratos futuros, adicionados só por necessidade demonstrada (ADR 0002 §1):**
- consulta em lote;
- normal ou declividade;
- máscara de água;
- versão e limites do domínio;
- blocos (ADR 0003 §3).

### 10.4 Tensão documental a decidir

- O ADR 0002 §1 e o Plano §4 (Rua) dizem que o perfil de altura da rua é **calculado** do terreno.
- O código grava o greide (`StartHeight`, `EndHeight`, inclinações) na UWR como dado da via.
- **Proposta:** distinguir **terreno natural** (`ITerrain`, dado do mundo), **greide de projeto** (decisão de engenharia da via, persistida) e **grandezas derivadas** (corte, aterro, declividade do lote, calculadas).
- Isso exige revisar o ADR 0002 oficial e registrar a decisão (nota de interpretação ou ADR novo), por decisão sua, antes do U07.0. Nenhuma interpretação é adotada sem esse registro.

### 10.5 Preservação do comportamento

Com `FlatTerrain(0.0)`, todo valor de altura consultado **deve** ser exatamente 0,0, como hoje. Isso é um **critério a demonstrar** pela implementação, não uma garantia antecipada.

**Aceitação do U07.0:**
- UWR salvo byte a byte igual;
- *dumps* de malhas e recortes iguais;
- equivalência do M4.5 preservada;
- projeção do cursor idêntica nos casos de regressão;
- suíte do modelo e compilação `netstandard2.1` com 0 avisos.

## 11. Sequência de marcos (nomenclatura do plano operacional)

| Marco | Tipo | Objetivo | Problema resolvido | Contratos | Camadas e arquivos | Dependências | Riscos | Aceitação | Testes | Esforço (h) |
|---|---|---|---|---|---|---|---|---|---|---|
| **U08.0 · Decisões documentais** | documental | aprovar as propostas deste relatório | a C2 começaria sem decisão sobre entidade, persistência e geometria | R1–R10; nota sobre o greide (10.4) | `docs/` (ADRs 0008 e 0009, especificação rua → lote) | sua revisão | decisões apressadas | ADRs aprovados; especificação do contrato aprovada | — | 8–16 |
| **U07.0 · `ITerrain`/`FlatTerrain`** | fundação | altura por interface | suposição de chão = 0 | 10.3 | Domain (novo), Application (estado da cidade), Client (projeção, sobreposição, chão) | U08.0 (nota do greide) | regressão sutil na projeção | equivalência bit a bit (10.5) | suíte do modelo, *dumps*, PlayMode | 15–25 |
| **U08.1 · Geometria de lote no Domain** | fundação | polígono de lote, validação e fachada `PolygonOps` | não há geometria de lote | `LotPolygon`, `PolygonOps` | Domain; dependência Clipper2; `Tools/Urbanworks.Model` | U08.0 (biblioteca) | IL2CPP; quantização na fronteira | lotes triangular, em L e estreito longo válidos; degenerados recusados com motivo; casos de fronteira de tolerância | casos do modelo; testes de referência da biblioteca | 20–30 |
| **U08.2 · Índice espacial do Core** (**condicional**) | desempenho e fundação | `SpatialIndex` genérico (grade) atrás de `ILotCandidates`, substituindo a varredura | descobrir candidatos sem varredura | `SpatialIndex`, `ILotCandidates` | Application/`Spatial` | U08.4 concluído e medido; resultados de A/B/B′ (seção 6) | perda na fronteira de célula; ordem | **comportamento idêntico ao da varredura** em toda a suíte do U08.4; consulta determinística; ganho medido | os do U08.4 com a implementação trocada; fronteira; aleatórios | 20–35 |
| **U08.3 · Lotes e histórico** | lotes, persistência e histórico | `LotBook`, comandos (criar, mover vértice, excluir, dividir, unir), entradas compostas no histórico | não existem lotes nem transação território–rede | `LotBook`, comando composto | Application (`Sketchbook` → histórico compartilhado) | U08.1 | mexer no histórico da rede | Undo e Redo exatos; IDs nunca reaproveitados; dividir e unir criam identidades novas (Sistema 02 §4.3) | sequências com Undo e Redo | 25–40 |
| **U08.4 · Contrato rua → lote** | integração viária | `NetworkDelta` com **mapa de linhagem** (§5.4), `ILotCandidates` com **varredura** como primeira implementação, `LotRevalidator`, veto, `LotDelta`, selo completo (§5.5), referência integral | edições de via não afetam o território | seção 5 | Application (`Change`), Domain (`LotEvaluation`) | U08.3; A2 conforme as séries | `Change` incompleta; linhagem incompleta; custo da varredura | I1–I7; casos do Plano §5.5 (esquina dividida, avenida com 3 lotes, rua sobre lote recusada); casos de linhagem (divisão, fusão, remoção, via nova); **custo da varredura medido** para decidir o U08.2 | equivalência integral obrigatória em todo passo e todo Undo/Redo; aleatórios | 35–50 |
| **U08.5 · Frentes, recuos e área edificável** | lotes | classificação de arestas, recuos por aresta, área edificável | não há regras de lote | `SetbackRules`, `BuildableArea` | Domain, packs (regras de lote do pacote USA) | U08.4; regras regionais | regra regional sem fonte | áreas conferidas analiticamente; esquina sem fundo; recuo arredondado no canto reentrante (Plano §5.2) | analíticos e de regressão | 20–30 |
| **U08.6 · Persistência territorial** | persistência | contêiner `UWS1`, seções `NETW`/`TERR`/`LOTS` | lotes e terreno não persistem | ADR de persistência | Application (snapshot) | U08.3, U07.0 | compatibilidade | UWR1–UWR6 abrem; ida e volta byte a byte; derivados recalculados iguais | ida e volta; arquivos antigos; corrompidos | 15–25 |
| **U08.7 · Ferramenta, prévia e diagnóstico** | cliente | desenhar e editar lotes; prévia de consequências; frente perdida e conflito | o jogador não vê o território | contrato de prévia | Client (ferramenta, malha, sobreposição, HUD) | U08.4–U08.6; A3 conforme as séries | custo por quadro; legibilidade | roteiro do Plano §5.5 em Play; casos B-xx novos | PlayMode e inspeção visual | 30–50 |

**Total:** cerca de 190 a 300 h, em nove entregas. **Cada marco é proposto, revisado e autorizado separadamente**; aprovar a direção não autoriza a série.

**Ordem revista:** U08.0 → (U07.0 ∥ U08.1) → U08.3 → U08.4 (com varredura) → medição → U08.2 só se justificado → U08.5 → U08.6 → U08.7.

A varredura atrás de `ILotCandidates` é aceitável com quatro condições:
1. a interface estar definida desde o U08.4;
2. a reconstrução integral continuar disponível;
3. a troca pela consulta indexada não mudar nenhum resultado;
4. o custo ser medido antes de decidir o índice.

**Separação pedida:**
- documentais: U08.0;
- fundações arquiteturais: U07.0, U08.1;
- infraestrutura de desempenho: U08.2 (e A1, A2 ou A3 conforme as séries);
- implementação de lotes: U08.3, U08.5;
- integração viária: U08.4;
- persistência e histórico: U08.3 (histórico), U08.6 (persistência);
- cliente: U08.7.

**Fora de C2:** sugestão automática por quadra (Fase 2), *Lot Layout*, edifícios, relevo procedural (U07.1), linhagem persistida, parcela cadastral, propriedade, zona, valor e tributação.

## 12. Estimativas e critérios de aceitação

- As estimativas incluem implementação, testes e registro, e excluem o tempo de revisão. São ordens de grandeza, não compromisso.
- O aceite de C2 inteiro é o item 2 do Plano §9 e os critérios do Plano §5.2 e §5.5:
  - lotes triangular, em L e estreito longo;
  - mover uma rua e ver exatamente as frentes e acessos inválidos;
  - esquina dividida que mantém as frentes válidas;
  - avenida movida junto a três lotes;
  - rua sobre lote recusada;
  - Undo exato;
  - salvar e reabrir com os mesmos vínculos;
  - tudo executável sem a Unity;
  - mais os invariantes I1–I5.

## 13. Decisões que dependem de você (reclassificadas)

| # | Decisão | Classe | Observação |
|---|---|---|---|
| 1 | `Lot` como entidade única no EA e o nome `LotId` | **necessária para começar** | parecer favorável do responsável como conceito |
| 2 | Frente ancorada na aresta do lote, com via de apoio pela linhagem (§4.3, §5.4); nota no Plano §4 | **necessária para começar** (antes do U08.3) | esclarecida na revisão 2 |
| 3 | Política de perda de frente: aviso (proposta) ou bloqueio | **definição de produto** | pode ser decidida até o U08.4 |
| 4 | Aceitação da frente candidata: individual, por lote ou em lote | **definição de produto** | até o U08.7 |
| 5 | Contêiner `UWS1` e a política de gravação | **pode esperar** (até o U08.6) | a proposta de ADR vai para revisão própria |
| 6 | Greide de projeto × terreno natural: revisão do ADR 0002 e registro | **necessária para começar o U07.0** | não bloqueia o U08.1 nem o U08.3 |
| 7 | Clipper2: licença, IL2CPP e quantização | **necessária para começar o U08.1** | direção de investigação aprovada; adoção pendente |
| 8 | Regras de lote do pacote USA: fonte e status | **definição de produto e regional** | necessária até o U08.5; até lá, valores de teste identificados como tais |
| 9 | U08.2 antes, junto ou depois do U08.4 | **depende dos resultados A/B/B′** e da medição da varredura no U08.4 | a ordem revista começa pela varredura |
| 10 | A1, A2 ou A3 antes de partes de C2 | **depende dos resultados A/B/B′** | seção 6 |
| 11 | Abrir agora ou depois o ADR de idade e condição | **pode esperar** (planejamento da Fase 3) | separado de C2 |
| 12 | Modelo das restrições territoriais (§14) | **definição de produto**, fora de C2 | conceito registrado |
| 13 | Nome da série e autorização marco a marco | **necessária para começar** (só o U08.0) | — |

**Para começar, só o U08.0 precisa de decisão:** as decisões 1, 2 e 13 e a autorização do próprio U08.0. As decisões 6 e 7 condicionam a abertura do U07.0 e do U08.1.

## 14. Restrições territoriais futuras (preservação ambiental e outras)

**Conceito registrado (ideia do responsável):** áreas de preservação ambiental que restringem a construção. Elas podem:
- proibir em absoluto;
- permitir só certas atividades;
- exigir licença, estudos e aprovação dos órgãos competentes.

Isso cria conflitos de governança entre desenvolvimento, legislação e interesse público. Outras restrições do mesmo tipo: proteção de mananciais, patrimônio histórico (Sistema 08), zonas com restrição de ocupação e faixas de servidão (Sistema 02 §3.6).

**Proposta arquitetural (não faz parte de C2):**
- A restrição é uma **entidade territorial própria, em camada**: geometria própria, dono próprio (Sistema 08 para patrimônio; ambiental e uso do solo conforme os Sistemas 02, 05 e 07 e o pacote regional), tipo e regras vindas do pacote regional. Uma área atravessa vários lotes e bairros.
- **O `Lot` não guarda nenhum campo de restrição.** A relação é calculada pela sobreposição espacial, usando o mesmo índice do Core (Sistema 02 §17).
- A avaliação do lote ganha, quando a camada existir, achados com origem identificada. Os estados já previstos no Sistema 02 §6.6 cobrem os casos: "válido com condicionantes", "requer aprovação externa" e "requer análise de outro sistema".
- A licença em si (pedido, estudo, decisão) pertence ao Sistema 05 (obras e licenciamento), e as consequências ao Sistema 07 e à camada política.

**O que C2 precisa deixar pronto, sem implementar restrições:**
- a avaliação do lote como lista de achados com origem (sistema e regra), não como um booleano;
- o selo de dependências com espaço para a revisão das camadas de restrição (§5.5);
- a consulta espacial genérica, aplicável a qualquer camada territorial.

## Fontes externas consultadas (bibliotecas)

- Clipper2 no NuGet (versões 2.0.0 e 1.2.4; `netstandard2.0`, sem dependências): https://www.nuget.org/packages/Clipper2 · https://www-1.nuget.org/packages/Clipper2/1.2.4
- Visão geral oficial do Clipper2: https://angusj.com/clipper2/Docs/Overview.htm
- Registro Gentoo do Clipper2 1.5.3 (licença Boost-1.0): https://ftp.kaist.ac.kr/gentoo-portage/sci-mathematics/clipper2/clipper2-1.5.3.ebuild
- NetTopologySuite no NuGet (2.6.0, `netstandard2.0`): https://www.nuget.org/packages/NetTopologySuite
- `OverlayNG` e modelo de precisão: https://nettopologysuite.github.io/NetTopologySuite/api/NetTopologySuite.Operation.OverlayNG.OverlayNG.html · https://nettopologysuite.github.io/NetTopologySuite/api/NetTopologySuite.Operation.OverlayNG.PrecisionUtility.html
- Licença do NTS (BSD-3-Clause, listagem de dependências): https://secure.software/nuget/packages/NetTopologySuite/dependencies
- LibTessDotNet (SGI FSL B 2.0): https://github.com/speps/libtessdotnet · https://docs.unity3d.com/Packages/com.unity.2d.spriteshape@14.0/license/Third%20Party%20Notices.html

Os arquivos LICENSE dos repositórios não foram lidos diretamente nesta investigação. A conferência fica como passo do U08.0.
