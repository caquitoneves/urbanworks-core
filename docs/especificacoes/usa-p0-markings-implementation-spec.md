# Urbanworks — Especificação técnica de implementação das marcações USA P0

**Situação:** proposta para revisão (14/12/2026), **revisão técnica 1**. Nada aqui está implementado por este documento, e nenhuma decisão de persistência é tomada.

**Revisão técnica 1.** A estrutura, os marcos M0–M7, o reaproveitamento de `MarkingChains` e a manutenção do UWR1 foram aprovados como proposta. Esta revisão só torna os contratos precisos:
- referencial geométrico da divisa (§4.1);
- identidade da divisa (§4.2);
- fatos conhecidos, calculados e desconhecidos (§4.3);
- contratos separados para as marcas longitudinais e transversais (§5);
- inversão e invariância (§7.1);
- determinação dos quatro estados (§4.5).

Foram corrigidas também cinco inconsistências internas.

**Base aprovada:**
- [catálogo USA P0, v0.4](../produto/usa-p0-road-elements-catalog.md), com aprovação conceitual;
- [ADR 0007](../decisoes/0007-regras-regionais-e-jurisdicao.md), aceita com ressalva;
- [U04.3](u04.3-sinalizacao-horizontal.md), em proposta.

**Local do arquivo.** O repositório não tem `docs/arquitetura/`. As especificações técnicas ficam em `docs/especificacoes/`, onde já está a da U04.3, que trata do mesmo assunto. Por isso este documento fica aqui. O [índice das especificações](README.md) não foi alterado nesta rodada.

**Convenção.** Os nomes de tipos propostos (por exemplo `StrokeSpec` ou `MarkingResolver`) ilustram contratos futuros. A presença de um nome no texto não comprova que a classe exista. A [estrutura do projeto](../01-estrutura-do-projeto.md) adota a mesma convenção.

## 1. Contexto e objetivos

O catálogo v0.4 separa a sinalização em camadas:
- **definições visuais**, ou aparências;
- **funções semânticas**;
- **condições de aplicação**, regionais;
- **quatro estados de ausência de marcação.**

Esta especificação traduz essa separação para o código existente. Ela tem três objetivos:
1. começar pelas primitivas universais, sem regra regional no motor;
2. reaproveitar a U04.3a, com `MarkingChains` e as divisas das transições, sem implementação paralela;
3. avançar em marcos pequenos, cada um verificável e reversível, sem mudar o UWR1.

**Fora do escopo:** a camada de jurisdição (só os pontos de extensão são identificados), a persistência de dados de trecho, a U05 e qualquer regra normativa nova.

## 2. Diagnóstico da arquitetura atual

### 2.1. Fluxo atual

1. [`SketchView`](../../Assets/Urbanworks/Client/SketchView.cs) carrega `packs/usa/roads.json` com `JsonUtility` e `packs/usa/markings.json` com `MarkingCatalog.Load`, e constrói o `Sketchbook`.
2. A cada mudança da rede, `Bake` recalcula `MarkingChains.Build(layout)` e refaz as malhas das peças cuja fonte, recorte, travessia ou fase mudou.
3. Cada via passa por `StripBuffers.AppendRoad`. Cada transição passa por `StripBuffers.AppendPatch` e por `StripBuffers.TransitionLines`.
4. As duas rotinas chamam **no cliente** `RegionalRules.Resolve(profile, BoundaryContext)` para cada divisa e emitem faixas de malha (*ribbons*).
5. O shader `Urbanworks/Landscape` recorta o tracejado pela coordenada longitudinal gravada em UV.

As marcações são **derivadas** e nunca persistidas. Undo, Redo, divisão e inversão reconstroem tudo a partir da rede.

### 2.2. Componentes

| Componente | Responsabilidade atual | Recebe | Produz | Dependências | Limitações | Reutilização |
|---|---|---|---|---|---|---|
| [`Band` / `RoadSection`](../../Assets/Urbanworks/Domain/RoadSection.cs) (Domain) | Seção transversal: bandas da esquerda para a direita, olhando no sentido do eixo | `Band[]` (`kind`, `direction` = `Forward`/`Backward`/vazio, `width` em m), largura total | Cursor com intervalos laterais `From`/`To` | Nenhuma | `kind` é texto livre do catálogo; não há noção de pista nem de bordo | **Sim**, base dos fatos de contexto |
| `BoundaryContext` (Domain; removido no M3.5, substituído por [`BoundaryFacts`](../../Assets/Urbanworks/Domain/BoundaryFacts.cs)) | Fatos neutros de uma divisa entre duas bandas | Duas `Band` e um indicador de leitura invertida | `LeftKind`, `RightKind`, `Flow` (`Same`/`Opposed`/`Unspecified`) e `MedianEdge` | `Band` | Não diz de que lado de cada fluxo a divisa está, exceto junto ao canteiro. Não representa bordo externo (junto a calçada, acostamento ou estacionamento). `MedianEdge` mistura fato de contexto com regra de posicionamento. | **Sim**, a estender com o lado relativo a cada fluxo |
| `DividerMarking` (Domain, no mesmo arquivo) | Aparência resolvida de uma divisa | Cor (`bool Yellow`), largura, intervalo duplo, traço, vão (m), posição | Até dois traços, com ajuste à largura disponível (`Stroke`) | Nenhuma | **Acopla aparência, cor e posicionamento.** O booleano `Yellow` é uma cor regional dentro do domínio. Os dois traços compartilham o mesmo padrão, então **contínua com tracejada não é representável**. Não tem função nem estado. | **Parcial:** o ajuste de largura (`Stroke`) é reaproveitável |
| [`MarkingChains`](../../Assets/Urbanworks/Domain/MarkingChains.cs) (Domain, U04.3a) | Coordenada longitudinal contínua por cadeia de vias | `JunctionLayout` | Por via: deslocamento acumulado e sentido; `Coordinate(road, station)` | `JunctionLayout`, `PhysicalRoad` | A cadeia é **por via**, não por divisa. A coordenada é a **estaca do eixo**, e não o comprimento de arco de cada traço (curvas pendentes). Para em junções, esquinas em L e rotatórias. | **Sim, fonte única da coordenada.** Estender, não duplicar. |
| [`JunctionPatch` de transição](../../Assets/Urbanworks/Domain/ProfileTransition.cs) (Domain, U04.2 e U04.3a) | Superfície da transição entre perfis e divisas amostradas | Dois braços com perfis | `Strips` (banda de origem em cada via, ou −1 quando nasce ou some) e `Rows` (estaca, altura e `Edges` por amostra) | `RoadSection`, `Alignment` | Comprimento `dev-default` (max(6 m; 3 × deslocamento)). O pareamento usa tipo e fluxo. Uma faixa sem par não informa se é adição, redução ou *lane drop*. | **Sim**, polilinhas das divisas na transição |
| [`JunctionLayout` / `FillSections`](../../Assets/Urbanworks/Domain/JunctionLayout.cs) (Domain) | Recortes nas junções, braços, amostragem transversal das vias e travessias | Vias, perfis e `CrosswalkProfile` | Linhas transversais (bordas esquerda e direita por estaca), `Crossing(road, start)`, grupos e braços | `Alignment`, `Crosswalk` | As amostras levam só as bordas do eixo; a posição lateral de cada traço é recalculada no cliente | **Sim** |
| [`Crosswalk` / `CrosswalkProfile`](../../Assets/Urbanworks/Domain/Crosswalk.cs) (Domain) | Geometria de travessia: faixas e patamares laterais | Via, ponta, bandas e `CrosswalkProfile` | Intervalos `Stripes`/`Landings`, `From`/`To` longitudinais | `JunctionLayout` | `CrosswalkProfile.Default` é um valor no domínio (ADR 0007 §1.1). **Não há linha de retenção** no código: a busca por *stop line* e "retenção" não encontrou implementação. | **Sim**, base do papel `role.crosswalk` |
| [`MarkingCatalog`](../../Assets/Urbanworks/Application/MarkingCatalog.cs) (Application) | Carregar e validar `markings.json` (esquema 1) | JSON com `band`, `flow`, `color`, `profile`, `widthIn`, `dashFt`, `gapFt`, `doubleGapIn` e estados | `RegionalRules` com valores em metros | `DividerMarking`, `BoundaryFlow` | O esquema seleciona por **tipo de banda + fluxo + ID de perfil**, sem função, fonte estruturada ou estado de ausência. As cores são só `white`/`yellow`. | **Parcial**, padrão de validação e conversão de unidades |
| [`RegionalRules`](../../Assets/Urbanworks/Application/RegionalRules.cs) (Application) | Resolver a marcação de uma divisa | ID do perfil e `BoundaryContext` | `DividerMarking`, ou `default` (largura 0) quando não há regra | `DividerMarking` | "Sem marcação" é uma struct vazia, então **os quatro estados não se distinguem**. A seleção por ID de perfil é o caso da arterial (catálogo §2.5). Exige o mesmo tipo de banda dos dois lados, por isso **bordo direito e bordo externo não são resolvidos**. | **Parcial:** o contrato muda |
| [`StripBuffers`](../../Assets/Urbanworks/Client/StripBuffers.cs) (Client) | Malhas de vias e travessias; pintura longitudinal das vias | Via, bandas, layout, cadeias e regras | Vértices, UV0 (lado, coordenada ou coordenada/período), UV1 (estilo, razão de traço), cores | Domain, Application, Unity | **Resolve regras no cliente**, contra a ADR 0007 §2.1. A posição lateral é uma fração da largura do eixo, e a coordenada vem da estaca do eixo. A pintura termina antes da travessia. | **Sim** como renderizador, depois de deixar de resolver regras |
| [`JunctionSurface.TransitionLines`](../../Assets/Urbanworks/Client/JunctionSurface.cs) (Client, U04.3a) | Linhas sobre as divisas da transição | Transição, vias, bandas, cadeias | Faixas de malha por divisa, trocando de marcação conforme o lado | Domain, Application | **Também resolve no cliente**, com a regra "metade A / metade B" e o caso do canteiro nascendo codificados ali | **Sim** como renderizador |
| [`Landscape.shader`](../../Assets/Urbanworks/Client/Landscape.shader) (Client) | Superfície, tracejado e estilos de prévia | Cor do vértice, UV0, UV1 | `clip(razão − frac(coordenada/período))` para o tracejado; juntas de calçada | — | Um padrão por traço, sem pontilhado (P1) | **Sim** |
| [`Sketchbook` / `NetworkSnapshot`](../../Assets/Urbanworks/Application/NetworkSnapshot.cs) (Application) | Rede confirmada, histórico (`Change`, `Revision`, `Undo`/`Redo`) e UWR1 | Operações | Bytes UWR1: ID, `ProfileId`, largura, geometria, greide e nós por via; rotatórias | Domain | Nenhum campo de sinalização, regime de ultrapassagem ou dado operacional | **Sim, intocado:** marcação continua derivada |
| `SegmentTopology.Reverse` (Application) | Inverter o eixo de uma via | Via | Via invertida | Perfis | **Recusa perfis assimétricos ao espelhamento**, então a inversão de uma via só existe para seções simétricas | Base do teste de invariância |
| [Checagens do modelo](../../Tools/Urbanworks.Model.Checks/JunctionChecks.cs) (.NET, fora da Unity) | Verificações de domínio e pacote | — | Asserções em console | Domain, Application | Emendas, monotonia da coordenada, fase após divisão, Undo, Redo e inversão, carregamento e validação do pacote, bordos internos do canteiro. **Sem teste de renderização.** | **Sim**, lugar dos testes geométricos e de dados |
| [`Assets/Tests/Hub`](../../Assets/Tests/Hub/HubTests.cs) (Unity Test Framework) | Testes do HUD | — | — | `com.unity.ui.test-framework` | Não cobre marcações | Pode receber testes de integração Unity |

### 2.3. Implementado e planejado

| Capacidade | Situação |
|---|---|
| Linha branca tracejada entre faixas de mesmo sentido (10/30 pés, 6 pol) | **Implementada** pelo esquema 1 |
| Dupla amarela contínua no perfil `four-lane-arterial` | **Implementada** por seletor de perfil; classificação **Unverified** no catálogo §2.5 |
| Bordo amarelo junto ao canteiro (lado esquerdo de cada pista) | **Implementado** (U04.3d parcial); inspeção visual pendente |
| Continuidade da fase em divisões, nós em linha e transições; independência do sentido de desenho | **Implementada** (U04.3a), com checagens |
| Linhas nas transições acompanhando as divisas | **Implementadas** (U04.3a) |
| Travessia com faixas transversais | **Implementada** em geometria (`Crosswalk`), com dimensões `dev-default` |
| Fase pelo comprimento de arco de cada traço em curva | **Planejada** (U04.3 §4.2, item 5) |
| Bordo direito e bordos externos | **Planejados** (U04.3d) |
| Contínua com tracejada; tracejada amarela simples | **Não representáveis** no modelo atual |
| Funções semânticas; quatro estados de ausência | **Inexistentes** no código |
| Linha de retenção | **Inexistente** |
| Sinalização de redução de faixa | **Planejada** (U04.3d); depende de declarar a operação (catálogo §4.1) |

### 2.4. Acoplamentos a remover

1. **Aparência e posicionamento fundidos.** `DividerMarking` guarda cor, largura, padrão e posição ao mesmo tempo, e o domínio conhece "amarelo".
2. **Função ausente.** A regra liga (banda, fluxo) diretamente a uma aparência. Não existem `role.lane-boundary`, `role.center-line` nem os papéis de bordo.
3. **Seleção por ID de perfil.** A regra da arterial usa o nome do perfil como condição de aplicação.
4. **Resolução no cliente.** `StripBuffers` e `TransitionLines` decidem a marcação; pela ADR 0007, o cliente só deveria renderizar.
5. **Sem estados.** Uma marcação ausente é indistinguível de falta de regra, falta de dado ou funcionalidade ausente.
6. **Um padrão por marcação.** As composições mistas não cabem no modelo.

## 3. Arquitetura proposta

| Camada | Assemblies existentes | Responsabilidade na proposta | Não contém |
|---|---|---|---|
| **1. Motor universal** | `Urbanworks.Domain` | Fatos das divisas; primitivas de traço (padrão, largura, deslocamento, *token* de cor); geração de polilinhas de traço com coordenada contínua; recortes; estados como enumeração neutra | Cores legais, larguras normativas, IDs `usa.*`, MUTCD, TxDOT |
| **2. Pacote regional** | `Urbanworks.Application` (carregador e resolvedor) + `packs/usa/` (dados) | Aparências, funções, condições de aplicação, unidades de origem, fontes, categorias e mão de circulação | Algoritmos geométricos |
| **3. Jurisdição** (futura) | `Urbanworks.Application` + `packs/usa/states/` | Sobreposição explícita de propriedades permitidas | Redefinição livre do catálogo |
| **Cliente** | `Urbanworks.Client` | Converter traços resolvidos em malha e o *token* de cor em material | Qualquer decisão de aplicação |

**Fluxo proposto.**
1. O motor (Domain) deriva as **divisas** e os seus fatos.
2. O resolvedor regional (Application) recebe os fatos, os dados declarados e o pacote, e devolve para cada divisa e função um **resultado resolvido**: traços ou um estado de ausência.
3. O motor gera as **polilinhas dos traços** com coordenada contínua.
4. O cliente renderiza.

O cliente deixa de chamar `RegionalRules`.

**Pontos de extensão para a jurisdição.** O plano não implementa esta camada; identifica só onde ela entraria.
- **(a) Composição do pacote:** o carregador compõe pacote nacional + jurisdição antes de criar o resolvedor, com os modos de composição da ADR 0007 §5, item 2.
- **(b) Propriedades sobreponíveis:** cada valor da aparência e da regra declara `allowedOverrides`.
- **(c) Contexto da jurisdição:** o resolvedor recebe a jurisdição ativa como contexto, sem que o motor a conheça.

## 4. Modelo de dados

Legenda da coluna **Vida:** **D** derivado em cada reconstrução; **C** carregado do pacote na inicialização; **E** declarado por cenário, em memória. Nada é persistido no UWR1.

### 4.1. Referencial geométrico da divisa

O referencial é **geométrico e independente do fluxo**. Ele segue a convenção que o código já usa: `RoadSection` mede da esquerda para a direita olhando no sentido do eixo, e `DividerMarking.Stroke` devolve deslocamentos negativos para o lado da banda esquerda.

| Elemento | Definição |
|---|---|
| **Linha de referência** | A polilinha da divisa entre as bandas *k−1* e *k*: numa via, a partir das linhas de `FillSections`; numa transição, a partir de `TransitionRow.Edges[k]`. |
| **Sentido do referencial** | Numa via, o sentido do eixo da via (do `StartId` para o `EndId`). Numa transição, do `RoadA` para o `RoadB`, que é a ordem das `Rows`. **Escolha canônica:** `JunctionPatch.Transition` recebe os dois braços na ordem de enumeração do nó e os troca se necessário (`if(a.Road.Id>b.Road.Id)(a,b)=(b,a)`). Assim, `RoadA` é **sempre a via de menor ID**, independentemente da ordem de criação ou de enumeração dos braços. Cada braço é lido em direção ao nó (`Oriented(arm, arm.Start)`), então a ordem física das faixas não depende do sentido de desenho de nenhuma das vias. |
| **Lado esquerdo e lado direito** | Os lados da linha de referência olhando no sentido do referencial. O lado esquerdo contém a banda *k−1*; o direito, a banda *k*. |
| **`Offset`** | Distância lateral **em metros**, medida a partir da linha de referência, **positiva para o lado direito** do referencial. Não depende de nenhum fluxo. |
| **`Anchor`** | Como o **grupo de traços** se apoia na linha antes de aplicar os `Offset`. `Centered`: o grupo fica centrado na linha. `InsideLeft`/`InsideRight`: a borda do grupo encosta na linha, por dentro da banda esquerda ou direita. Generaliza o `DividerPlacement` atual (bordo amarelo junto ao canteiro). |
| **`Governs`** | O lado geométrico **cujo tráfego** a mensagem do traço governa: `Left`, `Right` ou `Both`. É um rótulo semântico do traço; não move o traço. `Both` vale para traços simples sem associação a um lado (tracejada ou dupla contínua). |
| **Conversão lado ↔ fluxo** | O fluxo de um lado é o da banda de circulação adjacente desse lado. O seu `direction`, lido no sentido do referencial, dá o nó de destino desse fluxo (`FlowKey`, §4.2). É uma **leitura geométrica do perfil**: não usa a regra de circulação da região (§4.4, `RegionalFacts`). Sem banda de circulação adjacente, o lado não tem fluxo, e `Governs` nesse lado é inválido para regras que dependem de fluxo. |

**Contínua com tracejada.** A aparência `usa.marking.solid-broken-yellow` é declarada **numa orientação canônica**:
- traço tracejado em `Offset = −(w+g)/2`, `Governs = Left`;
- traço contínuo em `Offset = +(w+g)/2`, `Governs = Right`.

O resolvedor conhece o regime de cada fluxo e a conversão lado ↔ fluxo. Se o fluxo autorizado a ultrapassar estiver do lado direito, ele **espelha** a aparência: troca o sinal dos `Offset` e troca `Left` ↔ `Right` em `Governs`. O resultado é sempre o mesmo:
- **o tracejado fica do lado do fluxo autorizado a ultrapassar;**
- **o contínuo fica do lado do fluxo proibido.**

Esse é o significado aprovado no catálogo §2.4 (F3 §3B.01.04B). O espelhamento é uma operação geométrica pura e não cria nova aparência.

**Demonstração.**
- Via `R` entre os nós `S` e `E`, pista indivisa com uma faixa por sentido.
- Regime declarado: o fluxo que vai para `E` pode ultrapassar; o que vai para `S`, não.
- *w* é a largura do traço e *g* o intervalo.

| | Eixo original `S → E` | Somente o eixo invertido `E → S` |
|---|---|---|
| Banda esquerda / direita no referencial | Fluxo para `S` / fluxo para `E` | Fluxo para `E` / fluxo para `S` |
| Fluxo autorizado (para `E`) está do lado | Direito → espelhar | Esquerdo → orientação canônica |
| **Traço tracejado** | `Offset = +(w+g)/2`, `Governs = Right` | `Offset = −(w+g)/2`, `Governs = Left` |
| **Traço contínuo** | `Offset = −(w+g)/2`, `Governs = Left` | `Offset = +(w+g)/2`, `Governs = Right` |
| Fluxo governado pelo tracejado | Para `E` (autorizado) | Para `E` (autorizado) |
| Fluxo governado pelo contínuo | Para `S` (proibido) | Para `S` (proibido) |
| Posição física do tracejado | Junto à faixa que vai para `E` | Junto à faixa que vai para `E`: a esquerda do novo referencial é a direita do anterior, então −(w+g)/2 no novo referencial é o mesmo ponto que +(w+g)/2 no anterior |

A pintura é **fisicamente idêntica** nos dois casos. Só a orientação matemática mudou, e o regime declarado (ligado aos nós de destino) não foi tocado.

### 4.2. Identidade da divisa e dos fluxos

São duas identidades diferentes, com usos diferentes:
- **`BoundaryRef` (divisa):** contextual, vale numa revisão e serve ao resolvedor e ao renderizador.
- **`FlowKey` (fluxo):** física, serve a `DeclaredData`.

O regime de ultrapassagem é declarado **por fluxo**, e não por divisa.

| Identidade | Composição | Unicidade | Sobrevive a |
|---|---|---|---|
| **`BoundaryRef` numa via** | `RoadId` + ordinal *k* (0 … n) da divisa **no referencial canônico da via**: olhando do nó de **menor ID** entre `StartId` e `EndId` para o outro. *k* = 0 e *k* = n são as bordas externas da seção; 1 … n−1 são as divisas entre bandas. | Único por construção (§4.2.1) | Reconstrução, **inversão do eixo** (os dois IDs de nó persistem, então o referencial canônico não muda), Undo/Redo. **Não** sobrevive à divisão (nova via e novo nó podem mudar o referencial canônico da primeira parte) nem à troca de perfil. |
| **`BoundaryRef` numa transição** | ID do nó + ordinal *k* (0 … m) nas bordas dos `Strips`, no referencial `RoadA → RoadB` (§4.1); *m* = número de `Strips` | Único por nó (§4.2.1) | Reconstrução, inversão de qualquer das vias, enumeração dos braços em qualquer ordem, Undo/Redo. **Não** sobrevive à troca de perfil nem a uma divisão que mude qual via é o `RoadA`. |
| **`FlowKey`** | `RoadId` + nó de **destino** do fluxo | Uma via tem no máximo dois sentidos de circulação, e os destinos são as duas pontas, distintas (`PhysicalRoad` recusa nós repetidos) | Reconstrução, inversão do eixo, Undo/Redo. Na divisão, precisa de propagação para as duas partes (§10). |

O referencial **canônico** da `BoundaryRef` (do nó de menor ID) é diferente do **referencial de desenho** da §4.1 (do `StartId` para o `EndId`). O primeiro só nomeia as divisas; o segundo mede `Offset` e `Governs`. Converter um no outro é inverter o ordinal (*k* ↔ *n−k*) quando `StartId` > `EndId`.

**Verificação de unicidade.**
- Via `R` com bandas, no referencial canônico, `[TL↙ | TL↙ | Median | TL↗ | TL↗]`: duas faixas para `S`, canteiro, duas faixas para `E`, com `S < E`.
- Uma chave formada **só pelos nós de destino dos dois lados**, que é o que a revisão 1 sugeria para reconhecimento entre revisões, gera:

| Divisa | Lado esquerdo → destino | Lado direito → destino | Chave só por destinos | `BoundaryRef` (ordinal) |
|---|---|---|---|---|
| TL↙ \| TL↙ | `S` | `S` | (R, S, S) | (R, 1) |
| TL↙ \| Median | `S` | — | (R, S, —) | (R, 2) |
| Median \| TL↗ | — | `E` | (R, —, E) | (R, 3) |
| TL↗ \| TL↗ | `E` | `E` | (R, E, E) | (R, 4) |

As bordas externas (*k* = 0 e *k* = 5) ficam fora da tabela porque não têm fluxo de um dos lados. Com elas, o ordinal continua único.

**Para o caso pedido, não há colisão:** as quatro chaves por destino são distintas. A chave por destino, porém, **colide** em dois casos comuns:
- **três ou mais faixas por sentido:** duas divisas `(R, S, S)`;
- **divisas sem fluxo dos dois lados:** por exemplo `Sidewalk | Verge` nos dois lados da via, as duas `(R, —, —)`.

Por isso, a revisão adota o **ordinal no referencial canônico**, que é o menor refinamento sem colisão possível e não exige identificador persistente. A chave por destinos fica restrita ao seu papel correto, que é identificar **fluxos** (`FlowKey`).

Inverter o eixo de `R` não altera nenhuma das duas colunas da direita: os nós `S` e `E` e o referencial canônico permanecem.

#### 4.2.1. Reconstrução determinista do ordinal

**Numa via.** O ordinal é a **posição na ordenação das divisas pelo deslocamento lateral** a partir da borda esquerda do referencial canônico.
- As divisas vêm do cursor de `RoadSection` (`From`/`To` de cada banda) sobre as linhas de `FillSections`.
- Essas linhas ligam a borda esquerda à direita **ao longo da normal do eixo**, então a posição lateral de cada divisa é exata em retas e curvas.
- `RoadSection.TryCreate` recusa bandas com largura ≤ 0. Por isso os deslocamentos são **estritamente crescentes**: não há empate, e a ordenação não depende da ordem de nenhuma lista.

| Divisa | Representação existente | Exemplo de perfil |
|---|---|---|
| Faixa \| faixa (mesmo sentido ou opostos) | Cursor de `RoadSection` + `FillSections` | `four-lane-arterial` |
| Faixa \| canteiro | Idem | `avenida-canteiro` |
| Faixa \| ciclovia; ciclovia \| calçada | Idem | `bike-collector` |
| Faixa \| acostamento; acostamento \| barreira | Idem | `interstate-freeway` |
| Faixa \| calçada (face do meio-fio) | Idem. O meio-fio não é banda: `StripBuffers` o desenha como um friso dentro da calçada. | `avenida-canteiro` |
| Bordas externas da seção (*k* = 0 e *k* = n) | Bordas esquerda e direita de `FillSections` | Todos |
| Bordo de pista (bordo externo de circulação) | **Não é uma geometria à parte:** é a divisa entre a última faixa de circulação e a banda vizinha (acostamento, estacionamento, ciclovia, calçada), ou a borda externa quando a faixa encosta nela | — |

Todas as divisas relevantes estão representadas. **Nenhuma exige representação adicional.**

**Numa transição.**
- `Strips` contém **todas** as bandas das duas seções, pareadas ou não: as que não têm par aparecem com índice −1 do lado em que não existem.
- `TransitionRow.Edges` traz as *m*+1 bordas em cada linha amostrada. Os limites relevantes são, portanto, todos cobertos.
- **Banda nascendo ou sumindo:** a largura é zero na ponta onde ela não existe, e as suas duas divisas **coincidem** nas linhas dessa ponta. Nas linhas interiores, a largura interpolada é positiva, então a ordem é estrita.
- O ordinal é o índice nos `Strips`, igual à ordem geométrica de qualquer linha interior. Nas linhas de ponta, o empate é resolvido pela própria ordem dos `Strips`.
- Essa ordem é produzida por `Match`, uma programação dinâmica com desempate fixo sobre as bandas dos dois braços, lidas em direção ao nó, com `RoadA` = menor ID. Não depende de ordem de coleção.

**Conclusão:**
- não há necessidade de identificador próprio nem de persistência;
- `BoundaryRef` vale entre reconstruções da mesma topologia;
- `FlowKey` é a chave física dos dados declarados.

### 4.3. Fatos da divisa (`BoundaryFacts`)

A continuidade **física** de uma banda (ela tem par do outro lado da transição?) é calculável. A continuidade **operacional** (para onde vai o tráfego da faixa que some) não é representada. É essa diferença que separa a redução de faixa do *lane drop* (catálogo §4.1). Por isso, a operação continua sendo declarada.

Cada fato pertence a uma de três categorias. **Um fato desconhecido nunca é zero, falso ou vazio.**

| Categoria | Fatos | Representação |
|---|---|---|
| **Derivado diretamente da geometria e do perfil** | Tipos das bandas vizinhas; direção de cada banda no referencial; larguras; posição e ordinal da divisa (interior ou borda da seção) | Valores diretos |
| **Calculável pela análise da rede existente** | Relação de fluxo (`Same`/`Opposed`/sem fluxo); lado da divisa para cada fluxo adjacente; nó de destino de cada fluxo (`FlowKey`); adjacência a canteiro, calçada, ciclovia, acostamento ou barreira; **continuidade física** de cada banda numa transição (pareada, nascendo ou sumindo, pelo `Match`); número de faixas por sentido; coordenada da cadeia | Valores calculados, deterministas por revisão. Numa geometria degenerada (por exemplo, linha amostrada de comprimento zero), o cálculo pode falhar naquela instância: isso é o passo 4 da §4.5. |
| **Não representado pelo produto** | Classe funcional, volume, velocidade de projeto, regime de ultrapassagem, controle de parada e, sobre as faixas, **percurso, destino funcional e continuidade operacional**: se a faixa que some converge no mesmo percurso (redução) ou segue para outro percurso (*lane drop*) | Tipo de três estados: **conhecido com valor**, **desconhecido** ou **declarado** (com origem). Nunca zero, falso ou vazio. O valor "desconhecido" leva ao passo 5 da §4.5. |

### 4.4. Entidades

| Entidade proposta | Camada | Responsabilidade | Propriedades (tipo, unidade) | Referências e dependências | Vida |
|---|---|---|---|---|---|
| `BoundaryRef` | Domain | Identidade contextual da divisa (§4.2) | Via: `RoadId` (long) e ordinal `k` (int) no referencial canônico (do nó de menor ID). Transição: `NodeId` (long) e `k` (int, índice em `Strips` no referencial `RoadA → RoadB`). | `PhysicalRoad`, `JunctionPatch` | D |
| `BoundaryFacts` (extensão de `BoundaryContext`) | Domain | Fatos da divisa nas três categorias (§4.3) | Ver §4.3; fatos desconhecidos em três estados | `Band`, `RoadSection`, `TransitionStrip` | D |
| `StrokePattern` | Domain | Padrão longitudinal universal | `Kind` (`Continuous`/`Dashed`), `Segment` e `Gap` (double, m). O pontilhado fica para P1. | — | C (convertido) |
| `StrokeSpec` | Domain | Um traço **longitudinal** universal | `Offset` (double, m, §4.1), `Width` (m), `ColorToken` (string opaca), `Pattern`, `Governs` (`Left`/`Right`/`Both`) | `StrokePattern` | C ou D |
| `StrokeGroup` | Domain | Os traços de uma aparência aplicados a uma divisa | `Anchor` (`Centered`/`InsideLeft`/`InsideRight`), `Strokes` (`StrokeSpec[]`) | `StrokeSpec` | D |
| `PavementRect` | Domain | Uma marca **transversal ou de área** num retângulo do referencial da via (§5) | `RoadId` (long), `From`/`To` longitudinais (m, estaca no eixo), `Left`/`Right` laterais (m, a partir da borda esquerda), `ColorToken` | `PhysicalRoad`, `Crosswalk` | D |
| `MarkingState` | Domain | Estado neutro do resultado | `Drawn`, `PendingData`, `Disabled`, `NotApplicable`, `Unsupported` | — | D |
| `ResolvedMarking` | Domain (contrato) | Resultado para uma divisa (ou aproximação) e uma função | `Target` (`BoundaryRef` ou aproximação), `Role` (string), `State`, `Group` (`StrokeGroup`, longitudinal) ou `Rects` (`PavementRect[]`, transversal), `Missing` (itens tipados), `Origin` (string), `RuleRef` (string), `Capability` (string). Invariantes na §4.5. | `BoundaryRef`, `StrokeGroup`, `PavementRect` | D |
| `ResolvedStroke` | Domain | Polilinha pronta para renderizar | Pontos (`Point[]`, m), alturas (m), coordenada longitudinal por ponto (m, contínua), largura, `ColorToken`, padrão | `MarkingChains`, `TransitionRow`, `FillSections` | D |
| `AppearanceDefinition` | Application + pack | Aparência regional (catálogo §2.3) | `id` (`usa.marking.*`); **longitudinal**: `anchor` e `strokes[]` com deslocamento e largura em **unidades de origem**, `colorToken`, `pattern` (`segmentFt`, `gapFt`), `governs`, na orientação canônica; **transversal**: largura na direção da via, cor; categorias por valor; `sources[]` | `StrokeSpec` ou `PavementRect` (destino da conversão) | C |
| `RoleDefinition` | **Localização pendente** (§10, decisão 2). Proposta: esquema comum dos pacotes, carregado pela Application. | Função semântica (catálogo §2.2) e **candidatura geométrica** | `id` (`role.*`); geometria (`longitudinal`/`transversal`); `candidacy`: predicado **só sobre fatos derivados e calculáveis** (§4.3) que diz em que divisas a função é candidata, por exemplo "borda direita de um fluxo de faixa de circulação cuja banda vizinha não é faixa de circulação do mesmo fluxo" para `role.right-edge`; nenhuma regra regional | — | C |
| `ApplicationRule` | Application + pack | Duas decisões separadas: **se a função se aplica** e **qual aparência** recebe | `role`; `applies` (predicados sobre `BoundaryFacts` e dados declarados exigidos: decide aplicar, não aplicar validado ou dados ausentes); `appearance` (ID de aparência ou mapa por regime); `priority`; `source` (referência, seção); `status` (`standard`/`guidance`/`option`/`engineering-proposal`/`dev-default`/`unverified`) | `AppearanceDefinition`, `RoleDefinition` | C |
| `RegionalFacts` | Pack | Fatos regionais que não são marcação | **`trafficKeepsRight` (bool): fonte única da regra de circulação da região**, declarada uma vez no pacote USA. **Só isso:** larguras, intervalos e padrões são parâmetros da aparência e ficam em `AppearanceDefinition`, cada um com a sua categoria. | Carregador do pacote | C |
| `DeclaredData` | Application | Dados que o produto não deduz | Chave: `FlowKey` (§4.2) para dados por fluxo (`passing`: `Permitted`/`Prohibited`; operação de faixa declarada: `addition`/`reduction`/`drop`; controle de parada na aproximação); `BoundaryRef` + função para `disabled`, com origem | `PhysicalRoad.Id`, IDs de nó | **E**, só cenários (catálogo §7.1, alternativa 4). Persistir exige ADR de formato. |
| `MarkingResolver` | Application | Aplica as regras de forma determinista (§4.5) | Entrada: `BoundaryFacts`, `DeclaredData`, pacote, jurisdição (futuro). Saída: `ResolvedMarking[]` | Todas acima | D |

**Origem de `trafficKeepsRight`.**

| | |
|---|---|
| **Hoje** | A regra existe **só como texto**, na nota do [`roads.json`](../../packs/usa/roads.json) ("traffic keeps right, so right-side lanes are Forward"). Não é um dado lido pelo código. As direções das faixas de cada perfil (`Forward`/`Backward`) são dados do perfil. |
| **Fonte única proposta** | Uma declaração **única por pacote**: `RegionalFacts.trafficKeepsRight` no pacote USA, carregada uma vez pela Application. Não existe por via, não é gravada no UWR1 e não entra no Domain. |
| **Uso** | Só no **carregador**, para validar a coerência dos perfis do pacote: numa pista de mão dupla, as faixas de um sentido ficam do lado que a regra determina. Uma incoerência é erro de carregamento. |
| **O que não a usa** | O resolvedor e a conversão lado ↔ fluxo (§4.1), que leem as **direções das faixas**. Isso é orientação geométrica do perfil, não regra de circulação. As direções são dados de seção; a regra de circulação é um fato da região. Um vale contra o outro, mas um não substitui o outro. |
| **Pendência** | Enquanto o formato dos dados do pacote não for decidido (§10, decisão 1), a declaração não existe como dado, e a nota continua sendo documentação. Nada a duplica. |

**Decisão de aplicar e aparência, separadas.** No bordo externo, `role.right-edge` tem duas perguntas:
1. **O bordo é marcado nesta via?** Responde `applies`, que depende dos dados de F4 §3B.10, hoje desconhecidos. Resultado atual: `PendingData`.
2. **Se for marcado, com que aparência?** Responde `appearance`: `usa.marking.solid-white`.

Uma resposta não implica a outra.

### 4.5. Determinação dos quatro estados

**Função candidata.** A máquina de estados só roda para pares (alvo, função) em que a função é **candidata** pela `candidacy` da sua `RoleDefinition`. Uma divisa sem nenhuma função candidata, como ciclovia \| calçada no P0, **não produz `ResolvedMarking`**: não há o que diagnosticar, e isso não é um quinto estado. Sem `RoleDefinition` (antes do M3) não há candidatos, e o resolvedor não emite `PendingData`, `NotApplicable` nem `Unsupported` (§9, M2).

O resolvedor avalia cada par (divisa ou aproximação, função candidata) **nesta ordem fixa**. O primeiro passo que conclui define o resultado. Não há quinto estado.

| Passo | Situação | Condição determinista | Resultado |
|---|---|---|---|
| 1 | **Desativação declarada** | Existe `DeclaredData.disabled` para esta função e este alvo | `Disabled`, com `Origin`. Tem precedência sobre tudo: é uma intenção explícita e não depende de regra nem de capacidade. |
| 2 | **Ausência de regra**, com fatos completos ou não | O pacote não tem nenhuma `ApplicationRule` para esta função neste contexto | `Unsupported`, com `Capability = pack:<função>`. A ausência de regra **não** é falta de dados: é uma lacuna de cobertura do produto. O catálogo v0.4 classifica assim o caso das marcas de ciclofaixa da Parte 9 (estado 4). |
| 3 | **Capacidade ausente independente dos dados** | Há regra, mas **todos** os resultados possíveis da regra exigem uma primitiva que o motor declara não ter | `Unsupported`, com `Capability = engine:<capacidade>` e `RuleRef`. Fornecer os dados faltantes não mudaria o resultado. |
| 4 | **Regra existente com fato calculável que falhou nesta instância** | `applies` depende de um fato da segunda categoria da §4.3 que não pôde ser calculado aqui, por geometria degenerada | `PendingData`, com `Missing = geometry:<fato>` e `RuleRef` |
| 5 | **Regra existente com informação não representada ou dado não declarado** | `applies` depende de um fato da terceira categoria (classe, volume, velocidade, percurso ou destino funcional da faixa) ou de um dado declarado ausente (regime, operação, controle) | `PendingData`, com `Missing = fact:<fato>` ou `declared:<dado>@<chave>` e `RuleRef` |
| 6 | **Não aplicabilidade validada** | `applies` conclui "não se aplica", e a regra tem status `standard`, `guidance` ou `option` com fonte conferida | `NotApplicable`, com `RuleRef` |
| 7 | **Capacidade ausente para o resultado obtido** | `applies` conclui "se aplica", mas a aparência resultante exige uma primitiva que o motor declara não ter | `Unsupported`, com `Capability = engine:<capacidade>` e `RuleRef` |
| 8 | Caso contrário | — | `Drawn`, com `Group` ou `Rects` e `RuleRef`; `Origin` quando a escolha dependeu de dado declarado |

`applies` é avaliado em **lógica de três valores**: verdadeiro, falso ou indeterminado. Se o resultado já for determinado apesar de um fato desconhecido (porque outra condição o decide), o fato desconhecido não gera `PendingData`.

**Precedência entre `Unsupported` e falta de dados.** Quando faltam dados e uma capacidade ao mesmo tempo, decide-se assim:
- se a falta de capacidade **independe** dos dados, vence `Unsupported` (passo 3), porque os dados não mudariam o resultado;
- se a capacidade só seria necessária para **alguns** dos resultados possíveis, vence `PendingData` (passos 4 e 5), porque, sem os dados, não se sabe qual resultado vale;
- quando os dados forem fornecidos, o passo 7 detecta a capacidade ausente, se for o caso.

**Regras de carga que garantem o determinismo.**
- Duas regras com a mesma prioridade para a mesma função e contexto são **erro de carregamento** (ADR 0007: conflito não declarado é erro).
- Uma regra que conclua "não se aplica" com status `unverified`, `dev-default` ou `engineering-proposal` é **recusada** pelo carregador, porque não pode fundamentar o estado `NotApplicable`.

**Invariantes de `ResolvedMarking`.**
- `Group`/`Rects` **não vazio se e somente se** `State = Drawn`.
- `Missing` **não vazio se e somente se** `State = PendingData`. Cada item é tipado: `geometry:` (passo 4), `fact:` ou `declared:` (passo 5). Não existe item `rule:`, porque a ausência de regra é `Unsupported`.
- `Origin` **obrigatório** em `Disabled` e em todo resultado que dependeu de dado declarado.
- `RuleRef` **obrigatório** em `PendingData`, `NotApplicable` e `Drawn`, e em `Unsupported` com `engine:`. **Ausente** em `Unsupported` com `pack:`, porque não há regra.
- `Capability` **obrigatório se e somente se** `State = Unsupported`, com um de dois prefixos:
  - `engine:`: um item de uma **lista fechada mantida pelo motor**, por exemplo `engine:pattern.dotted` ou `engine:transverse.stop-line`. Cada item é uma primitiva ou geração que o código não executa;
  - `pack:<função>`: a função não tem nenhuma regra no pacote carregado.

  Um dado ausente **nunca** produz `Unsupported`.

**Cor.** O domínio só conhece `ColorToken`, por exemplo `marking.yellow`. O pacote declara os *tokens* válidos. O cliente mapeia cada *token* para cor e material: hoje, o `DividerColor` do `StripBuffers`.

## 5. Primitivas universais

Longitudinais e transversais **não compartilham o mesmo contrato**. Um traço longitudinal tem padrão, fase e continuidade ao longo de uma cadeia. Uma barra transversal é um retângulo fixo numa estaca, sem fase. Forçar a barra em `StrokeSpec` exigiria um padrão e uma coordenada que não significam nada para ela.

**Propriedade compartilhada:** só o `ColorToken`.

| Primitiva | Contrato | Definição universal | Origem no código atual |
|---|---|---|---|
| Traço contínuo | `StrokeSpec` | `Pattern=Continuous` | Estilo 2 de `StripBuffers` |
| Traço tracejado | `StrokeSpec` | `Pattern=Dashed(segment, gap)`, fase pela coordenada contínua | Estilo 1 + `clip` no shader |
| Composição paralela | `StrokeGroup` | N traços com `Offset` e padrões independentes, com `Governs` por traço | Substitui `DoubleGap` + padrão único |
| Ancoragem interna | `StrokeGroup.Anchor` | Grupo encostado na divisa, por dentro de uma banda | `DividerPlacement.InLeftBand`/`InRightBand` |
| Ajuste à largura | `StrokeGroup` | Reduzir os deslocamentos quando a banda vizinha é estreita (canteiro nascendo) | `DividerMarking.Stroke` (escala) |
| Recorte longitudinal | `ResolvedStroke` | Interromper traços em intervalos (travessia, boca de junção) | `Crosswalk.From/To` e `mouth` em `StripBuffers` |
| Retângulo no pavimento | `PavementRect` | Intervalo longitudinal × intervalo lateral no referencial da via | Faixas de `Crosswalk` (`Stripes` × `From`/`To`); **linha de retenção a criar** |

`PavementRect` é o menor modelo que serve às duas marcas transversais do P0 e à geometria existente:
- **linha de retenção:** um retângulo cuja profundidade é a largura da linha;
- **travessia com linhas transversais:** dois retângulos;
- **travessia atual do laboratório:** vários retângulos.

**Achado da revisão.** A travessia renderizada hoje é formada por **barras paralelas ao eixo**, repetidas lateralmente (`Stripe` 0,45 m, `Gap` 0,45 m, dimensões `dev-default`). Visualmente, ela se aproxima de uma variante de alta visibilidade (P1), e **não** da travessia de duas linhas transversais do P0. O M6 decide como a aparência P0 passa a ser gerada; esta especificação não altera o visual atual.

Nenhuma primitiva carrega significado regional. "Linha central", "bordo", "retenção" e "travessia" são funções resolvidas pelo pacote.

## 6. Definições regionais (USA Pack P0)

Os elementos são só os aprovados no catálogo. As categorias seguem o catálogo; esta especificação não acrescenta fonte.

| Aparência | Traços (unidades de origem) | Funções que podem usá-la |
|---|---|---|
| `usa.marking.solid-white` | 1 contínuo, largura normal | `role.lane-boundary`, `role.right-edge` |
| `usa.marking.broken-white` | 1 tracejado, 10/30 pés (**G**) | `role.lane-boundary` |
| `usa.marking.solid-yellow` | 1 contínuo | `role.left-edge` |
| `usa.marking.broken-yellow` | 1 tracejado, `Governs = Both` | `role.center-line` |
| `usa.marking.solid-broken-yellow` | 2 traços na orientação canônica (§4.1): tracejado em −(w+g)/2 com `Governs = Left`; contínuo em +(w+g)/2 com `Governs = Right`. O resolvedor espelha a aparência para que **o tracejado fique do lado do fluxo autorizado a ultrapassar e o contínuo do lado do fluxo proibido**. | `role.center-line` |
| `usa.marking.double-solid-yellow` | 2 contínuos com intervalo (**P** 6 pol), `Governs = Both` | `role.center-line` |
| `usa.marking.stop-line` | Transversal | `role.stop-line` |
| `usa.marking.crosswalk.transverse` | Duas linhas transversais | `role.crosswalk` |

**Regras P0 a declarar no pacote** (catálogo §2.2 e §2.4):

| Função | Resultado |
|---|---|
| `role.lane-boundary` | Tracejada ou contínua branca, conforme a autorização de cruzar. O dado não existe hoje: o padrão atual é a tracejada, `guidance`. |
| `role.right-edge` | **Aplicação** (`applies`): depende dos dados de F4 §3B.10, hoje desconhecidos → `PendingData`. **Aparência**, quando aplicada: `solid-white`. As duas decisões são separadas (§4.4). |
| `role.left-edge` | `solid-yellow`, **só no contexto junto ao canteiro**: regra existente em `markings.json` (seletor `Median`), com fonte F4 §3B.09.03 (**S condicionado**, observada §3E.04) e F7 §3J.05.02, conforme o catálogo §2.2. Os outros contextos de bordo esquerdo (pista de mão única sem canteiro) ficam **sem regra** no P0: `Unsupported` (`pack:role.left-edge`). |
| `role.center-line` | Mapa por regime declarado de cada fluxo (chave física, §4.4): permitido/permitido → `broken-yellow`; misto → `solid-broken-yellow`, espelhada conforme o lado do fluxo autorizado; proibido/proibido → `double-solid-yellow`. Sem regime: `PendingData` com `Missing = declared:passing@…`. |
| Arterial indivisa | A seleção atual por perfil migra como **configuração de cenário** com status `unverified` (catálogo §2.5), e não como regra geral. A reclassificação depende da revisão do pacote. |

**Formato dos dados.** As novas entidades não cabem no esquema 1 do `markings.json`. Há três opções, e cada uma exige aprovação antes de mexer em `packs/usa/`:
- esquema 2 no mesmo arquivo;
- arquivos separados (`appearances`, `roles`, `rules`);
- a subpasta `traffic-control/markings`.

A ADR 0007 §5, item 1, já registra essa pendência. O carregador do esquema 1 deve continuar funcionando até a migração.

## 7. Continuidade e geometria

| Requisito | Situação | Proposta |
|---|---|---|
| Continuidade entre segmentos | **Existe:** `MarkingChains` atravessa nós em linha; a fase não muda com divisão, Undo, Redo ou inversão (checagens U04.3a) | Manter `MarkingChains` como fonte única |
| Curvas | **Pendente:** a coordenada é a estaca do eixo, então um traço deslocado tem traços e vãos distorcidos (o arco do traço é a estaca × (1 − deslocamento × curvatura)) | M4: derivar, na mesma travessia de cadeia, a coordenada **ao longo de cada traço** (arco acumulado da polilinha deslocada), ancorada na origem da cadeia. É uma extensão de `MarkingChains`, não uma segunda cadeia. Decisão: âncora por cadeia ou por via (U04.3 §4.3). |
| Fase consistente | **Existe (U04.3a), pela estaca do eixo:** a via e a transição usam `MarkingChains.Coordinate(via, estaca)`, e a linha da transição no recorte tem a mesma estaca e a mesma posição da última linha da via (emenda < 10⁻⁶ m nas checagens) | M4: o arco por traço precisa ser contínuo entre as peças de malha (via e transição, construídas separadamente). Pré-calcular o arco acumulado **por divisa encadeada**, numa única passagem antes de gerar as malhas, e fazer as duas peças lerem o mesmo valor no ponto de emenda |
| Transições de largura | **Existe:** `TransitionRow.Edges` dá as divisas; `TransitionLines` troca a marcação no nó | Mover a decisão "metade A/B" e o caso do canteiro nascendo para o resolvedor; o cliente só desenha |
| Interseções | **Existe:** a cadeia termina na boca da junção e a pintura termina antes da travessia | Recorte como primitiva (§5). **Linha de retenção:** a posição longitudinal vem de uma regra do pacote, com status e fonte (F6 §3B.19: **G** de recuo em relação à travessia, nas condições da fonte), mais o controle de parada **declarado**. O recuo `Setback` do `CrosswalkProfile` é só uma referência geométrica do laboratório (`dev-default`) e **não basta** para determinar a posição normativa. Sem regra no pacote: `Unsupported` (`pack:role.stop-line`). Com regra, mas sem controle declarado: `PendingData`. Sem a primitiva implementada: `Unsupported` (`transverse.stop-line`). |
| Junções e rotatórias | Cadeia termina; sem pintura interna | Sem mudança no P0; extensões pontilhadas são P1 |
| Canteiros | **Existe:** bordo amarelo ancorado no asfalto, inclusive com o canteiro de largura zero | Generalizar `DividerPlacement` como `Anchor` do traço |
| Ciclovias | Sem regra: nenhuma marcação na divisa ciclovia–faixa | Na divisa **faixa de circulação \| ciclovia**, a função candidata vem só da geometria (§4.5): `role.right-edge` (ou `role.left-edge`, se a ciclovia estiver à esquerda do fluxo), porque é o bordo do fluxo motorizado junto a uma banda que não é faixa do mesmo fluxo. A regra USA P0 de bordo não cobre o contexto "vizinho = ciclovia", e o catálogo registra que a ciclovia pode alterar a decisão (§2.2). Resultado: **`Unsupported` com `Capability = pack:role.right-edge`** (ou `left-edge`), **sem pintura**. Não é `NotApplicable` (não há regra validada dizendo que não se aplica) nem `PendingData` (não falta um dado de uma regra existente). Não autoriza deixar a divisa sem sinalização: só registra a lacuna. As funções próprias da Parte 9 não são introduzidas no P0. A divisa ciclovia \| calçada não tem função candidata no P0 e não produz resultado. |
| Dois sentidos | Fluxos lidos por `direction` e pela leitura invertida dos braços | `BoundaryFacts` diz o fluxo de cada lado geométrico; a conversão lado ↔ fluxo segue a §4.1 |
| Inversão do eixo | **Existe** para perfis simétricos, que são os únicos inversíveis por `SegmentTopology.Reverse`; braços de transição são lidos nos dois sentidos | Ver §7.1 |

### 7.1. Inversão e invariância

Quatro operações diferentes. Só a primeira é uma mudança de referencial.

| Operação | Exemplo no código | Coordenadas no mundo | Associação traço ↔ fluxo | Efeito no referencial |
|---|---|---|---|---|
| **Inversão da orientação do eixo** | `SegmentTopology.Reverse` (perfis simétricos); leitura de um braço a partir da outra ponta (`arm.Start`, sentido `forward` de `MarkingChains`) | **Preservadas:** todos os traços resolvidos ficam idênticos | **Preservada:** cada traço continua governando o mesmo fluxo físico | Esquerda ↔ direita, sinal dos `Offset` e `Governs` trocados de forma consistente; as direções das bandas também se invertem, então a conversão lado ↔ fluxo produz o mesmo resultado físico |
| **Mudança real do sentido de circulação** | Trocar o perfil por outro com direções diferentes (por exemplo, mão única no sentido oposto) | Podem mudar | Muda: é outra rede | Nenhum; é uma edição. O regime declarado precisa ser declarado de novo. |
| **Espelhamento da seção transversal** | Trocar um perfil assimétrico pelo seu espelho (ciclovia do outro lado). Hoje `Reverse` recusa perfis assimétricos justamente porque espelharia a seção. | Mudam: as bandas mudam de lugar | Segue as bandas | Nenhum; é uma edição |
| **Mudança da posição física das marcações** | Consequência de mudar geometria, perfil, regra ou dado declarado | Mudam | Recalculada | — |

**Invariância exigida.** Para a inversão da orientação do eixo, a saída do resolvedor em coordenadas do mundo é igual antes e depois. Isso vale para posições, larguras, padrões, fase e cores.

**A contínua com tracejada continua governando os mesmos lados físicos:**
- o regime de ultrapassagem está ligado ao **nó de destino de cada fluxo**, que não muda com a inversão (`TryReverse` preserva os IDs de nó);
- o espelhamento da §4.1 é recalculado a partir das direções invertidas.

**A inversão nunca altera o regime de circulação nem o regime declarado.** Uma mudança de regime só acontece pela segunda operação da tabela, que é uma edição da rede.

**Transições: troca da ordem dos braços.** O `RoadA` é sempre a via de menor ID (§4.1). Por isso, a ordem de criação ou de enumeração dos braços não altera o referencial. O referencial só se inverte quando muda qual via tem o menor ID, o que acontece depois de uma divisão. Esse caso é uma inversão de orientação da primeira linha da tabela:
- a geometria física é a mesma, porque as `Rows` amostram as mesmas posições;
- os `Offset` trocam de sinal;
- `Governs` troca `Left` ↔ `Right`;
- a coordenada longitudinal não muda: vem de `MarkingChains` por estaca de cada via, independente do referencial da transição e do sentido de desenho.

**Fase: o que já é garantido e o que depende de M4.**

| Garantia | U04.3a (hoje) | Depois de M4 |
|---|---|---|
| Fase contínua entre vias, nós em linha e transições | **Sim**, medida pela estaca do eixo | Sim, medida pelo arco do traço |
| Fase independente do sentido de desenho, da inversão do eixo e da ordem dos braços | **Sim**: origem no nó de menor ID da cadeia; nada depende do referencial | Sim, com a mesma origem |
| Fase igual num mesmo ponto do eixo após divisão, Undo e Redo | **Sim** (checagens U04.3a) | Sim, por divisa |
| Comprimento de traço e vão medido **no próprio traço** em curva | **Não**: distorcido pelo fator (1 − deslocamento × curvatura) | Sim |
| Comprimento de traço e vão numa divisa que **se desloca** na transição | **Não**: o traço inclinado é mais longo que a estaca percorrida | Sim |

**Como evitar que uma divisa deslocada mude a fase (M4).**
1. A coordenada de cada traço é o arco acumulado da sua polilinha, calculado **numa única passagem por divisa encadeada**: via → transição → via. Nunca por peça de malha.
2. Nas emendas, as duas peças usam **o mesmo ponto amostrado**: a linha da transição no recorte coincide com a última linha da via. Assim, as duas leem o mesmo valor acumulado.
3. A origem continua sendo a da cadeia, no nó de menor ID. Inverter o eixo ou trocar a ordem dos braços não muda nem a origem nem o percurso da soma, então a fase em cada ponto do mundo fica igual.
4. Um deslocamento lateral altera o **ritmo** dos traços em relação ao eixo, que é o efeito desejado, mas não cria salto de fase, porque a soma é contínua.

Nada nesta tabela marcado "depois de M4" pode ser afirmado como implementado antes do M4.

**Teste conceitual (cenário 6, nos dois sentidos).** Via local 1+1 (`L`) ligada a uma avenida 2+2 com canteiro (`V`) num nó `N`, com o mesmo regime declarado por `FlowKey`.

| Montagem | Referencial | Esperado |
|---|---|---|
| a) `L` criada antes de `V` (ID de `L` menor) | `L → V` | Referência |
| b) `V` criada antes de `L` (ID de `V` menor) | `V → L` | Traços resolvidos iguais a (a) em coordenadas do mundo, com tolerância de corda; fase igual em cada ponto; cada traço governando o mesmo fluxo físico; `Strips` na ordem inversa (*k* ↔ *n−k*) |
| c) (a) com `L` e depois `V` invertidas, só os perfis simétricos | `L → V` | Igual a (a): `Oriented` lê cada braço em direção ao nó |
| d) A mesma rede percorrida de `L` para `V` e de `V` para `L` | — | Para o fluxo que segue para `V`, a faixa é adicionada; para o que segue para `L`, a faixa é reduzida. As duas operações são declaradas por `FlowKey` (catálogo §4.1), e não inferidas. |


## 8. Cenários de validação

**Tipos de teste:**
- **G:** geométrico, nas checagens .NET;
- **D:** dados, carregador e resolvedor;
- **R:** renderização, com captura em Play;
- **I:** integração, Unity e pacote;
- **N:** normativo, conferência de regra contra a fonte, sem execução.

| # | Cenário | O que verificar | Tipos | Cobertura existente |
|---|---|---|---|---|
| 1 | Rua local de duas faixas, sentidos opostos | Linha central depende de regime declarado; sem regime → `PendingData` | D, G, R | Nenhuma para estados |
| 2 | Linhas brancas entre faixas | Tracejada 10/30 pés; contínua só com dado de autorização | D, G, R | Regra e conversão (U04.3c) |
| 3 | Três configurações de linha central | Traços, padrões e lado governado por regime | D, G, R, N | Nenhuma |
| 4 | Arterial indivisa de quatro faixas | Dupla contínua como configuração de cenário `unverified`; nenhum perfil novo herda | D, N | Seletor por perfil (U04.3c) |
| 5 | Arterial com canteiro | Bordos esquerdos amarelos ancorados no asfalto; sem traço no canteiro | G, R | Bordos internos (U04.3d parcial) |
| 6 | Transição simétrica 2 → 4 faixas | Emendas; adição e redução declaradas por sentido; montagens (a)–(d) da §7.1. **Fase comparada ponto a ponto em coordenadas do mundo** em todas as montagens, incluindo uma divisa que **se desloca** na transição (a linha de faixa da pista que se alarga): hoje, igualdade da coordenada da cadeia em cada ponto; depois de M4, também traço e vão medidos no traço dentro da tolerância de corda | G, R, I | Emendas e coordenada pela estaca (U04.3a) |
| 7 | Transição com ciclovia unilateral | Pistas e canteiro simétricos ao datum. A divisa **faixa \| ciclovia** deve dar **`Unsupported` com `Capability = pack:role.right-edge`** e **nenhuma pintura**; ciclovia \| calçada não produz resultado (§7, Ciclovias) | G, D | Par local → `bike-collector` (U04.3a), só geometria |
| 8 | Interseção controlada com retenção e travessia | Recuo, ordem travessia/retenção, recorte das longitudinais; controle declarado | G, R, I | Travessia geométrica; sem retenção |
| 9 | Curvas e transições entre perfis | Traço e vão medidos no próprio traço; fase contínua entre peças | G, R | Coordenada monótona (eixo) |
| 10 | Inversão do eixo | Traços iguais no mundo; **fase comparada ponto a ponto em coordenadas do mundo**, em reta, em curva e numa divisa deslocada de transição (hoje pela estaca do eixo; depois de M4, pelo arco do traço); o tracejado da mista no mesmo fluxo físico; o regime declarado intacto (§7.1) | G | Fase após inversão no eixo (U04.3a) |
| 11 | Dados insuficientes | `PendingData` com o dado ausente; nada desenhado; distinguível de `Disabled` | D, I | Nenhuma |
| 12 | Decisão explícita de não desenhar | `Disabled` com origem; sem diagnóstico de falta | D, I | Nenhuma |

**Resultados.** Esta especificação não executou nenhum teste. A coluna "cobertura existente" só identifica checagens que já existem no código, sem afirmar o resultado atual delas.

## 9. Marcos de implementação

A sequência sugerida no pedido foi ajustada. Antes de introduzir a composição, a investigação mostrou dois problemas a tratar com **paridade visual**: a resolução no cliente e a falta de estados. Assim, cada mudança de estrutura fica separada de cada mudança de comportamento.

| Marco | Objetivo e escopo | Arquivos prováveis | Dependências | Aceite e testes | Riscos | Fora do escopo |
|---|---|---|---|---|---|---|
| **M0 · Arquitetura** | Aprovar este documento e as decisões da §10 | Este documento | Catálogo v0.4 | Aprovação do responsável | Decidir formato de dados cedo demais | Código |
| **M1 · Primitivas com paridade** | Introduzir `StrokePattern`, `StrokeSpec` e `ColorToken` no Domain; converter `DividerMarking` em traços; o cliente desenha traços | `Domain/BoundaryContext.cs` ou um arquivo novo, `Client/StripBuffers.cs`, `Client/JunctionSurface.cs` | M0 | Checagens: mesmas posições, larguras e padrões para os 17 perfis e as seis transições da U04.3a; capturas iguais às atuais | Regressão visual sutil; arredondamento | Regras novas, mista, arco por traço |
| **M2 · Resolvedor de compatibilidade** | Introduzir `ResolvedMarking` e `MarkingState` (os quatro estados e os invariantes da §4.5); `MarkingResolver` na Application, com um **adaptador temporário** sobre `RegionalRules` e o esquema 1; mover para o resolvedor as decisões que hoje estão no cliente (incluindo "metade A/B" e canteiro nascendo de `TransitionLines`). O adaptador só produz `Drawn` (com `RuleRef` apontando a entrada do esquema 1) e "sem resultado" onde a regra legada não pinta. **Não inventa funções** para gerar diagnósticos. | `Application/RegionalRules.cs`, `Client/StripBuffers.cs`, `Client/JunctionSurface.cs`, checagens | M1 | Paridade visual total; o cliente não chama mais `RegionalRules`; invariantes da §4.5 testados com entradas sintéticas | Mover a lógica de `TransitionLines` sem regressão | Catálogo semântico, funções, estados além de `Drawn` em uso real, interface dos diagnósticos |
| **M3 · Resolvedor semântico** | `AppearanceDefinition`, `RoleDefinition` (com `candidacy`) e `ApplicationRule`; `BoundaryFacts` nas três categorias; mapa de regime; `DeclaredData` em memória para cenários. O resolvedor passa a decidir por função, aparência, regra, contexto e dados declarados, substituindo **progressivamente** o adaptador do M2. Só a partir daqui há funções candidatas e, portanto, `PendingData`, `NotApplicable`, `Unsupported` e `Disabled`. | `Application/*`, `Domain/BoundaryContext.cs`, novo carregador | M2, decisão do formato de dados e da localização de `RoleDefinition` | Testes D: uma aparência e várias funções; uma função e várias aparências; seleção sem ID de perfil; cada passo da §4.5 com o seu estado | Esquema de dados mal definido | Persistência de `DeclaredData` |
| **M4 · Continuidade** | Arco por traço ancorado na cadeia; continuidade entre peças; invariância de inversão; ancoragem generalizada | `Domain/MarkingChains.cs`, `Domain/ProfileTransition.cs` (só leitura das linhas), cliente | M1 (usa `ResolvedStroke`); independe de M2 e M3 | Cenários 6, 9 e 10: traço e vão medidos no traço; fase contínua; mundo igual após inversão | Custo de reconstrução; fase "andando" durante a edição (U04.3 §4.3) | Junções internas |
| **M5 · USA Pack P0** | Aparências e regras P0 com fontes e status; regime declarado nos cenários; arterial como configuração `unverified` | `packs/usa/*` (com aprovação), `RoadExamples`/cenários | M3 | Cenários 1–5, 11 e 12; revisão normativa N | Status normativo incorreto | Jurisdição, P1 |
| **M6 · Transversais** | `role.crosswalk` sobre o `Crosswalk` existente; linha de retenção com controle declarado | `Domain/Crosswalk.cs`, cliente | M2, M3 | Cenário 8 | Recuo e dimensões sem fonte → `dev-default` isolado | Meio de quadra, alta visibilidade |
| **M7 · Validação** | Cenários de aceitação, capturas, regressões | Checagens .NET, `Assets/Tests`, lançador de vias | M4–M6 | Todos os cenários da §8, com evidência registrada no plano operacional | Cobertura de renderização manual | — |

Depois de M1, o M4 pode andar em paralelo ao M2 e ao M3; ele depende do M1, porque usa o contrato de traço. U04.3d (bordos externos e redução) se encaixa em M5, condicionada aos dados declarados.

### 9.1. Registro do M1 (14/12/2026)

**Implementado.**
- **Domain:** [MarkingStrokes.cs](../../Assets/Urbanworks/Domain/MarkingStrokes.cs) com `StrokePattern`, `StrokeSpec` (`Offset`, `Width`, `ColorToken`, `Pattern`, `Governs`), `StrokeAnchor` e `StrokeGroup`. O grupo tem âncora, traços independentes, envoltória, `Extent` com o ajuste à largura e igualdade estrutural.
- **`DividerMarking` foi removido.** O Domain não tem mais cor nem booleano "amarelo".
- **Application:** `MarkingCatalog` monta grupos a partir do esquema 1, que não muda. `RegionalRules.Resolve` devolve um `StrokeGroup` ou `null`.
- **Client:** `StripBuffers` e `TransitionLines` desenham cada traço do grupo, cada um com o seu padrão, e convertem o *token* em cor.

**Desvios e limitações registrados.**
1. **Tokens derivados, não declarados:** o carregador do esquema 1 deriva o *token* da cor (`marking.` + `white`/`yellow`). A declaração de *tokens* pelo pacote fica para o M3. No cliente, um *token* desconhecido aparece em magenta.
2. **O cliente ainda chama `RegionalRules`:** a mudança é só de tipo. A remoção é o M2, como planejado.
3. **`ResolvedStroke` não foi introduzido:** o cliente continua montando as polilinhas a partir de `FillSections` e `TransitionRow`, e a coordenada continua sendo a estaca do eixo. Isso fica para o M4.
4. **`Governs` sempre `Both`:** todos os traços atuais usam esse valor, porque não há semântica antes do M3.
5. **Linha mista sem dado real:** a composição contínua + tracejada foi verificada como geometria (`Extent`, padrões e lados independentes). Nenhum dado do pacote a usa ainda, então ela não foi renderizada.
6. **`DividerPlacement` continua no Domain** como fato de contexto (`MedianEdge`). A Application o converte em `StrokeAnchor`.

**Evidência.**
- **Checagens .NET:** toda a suíte do modelo passa. A checagem nova do M1 compara as extensões laterais com um oráculo congelado do antigo `DividerMarking.Stroke` em 64 pares de larguras, com desvio máximo de 0 m.
- **Malhas na cópia isolada:** as malhas de 102 peças (5 estágios: construída, dividida, desfeita, refeita e invertida; transições, curvas e junção com travessias) são **idênticas byte a byte** antes e depois do M1.
- **Sem captura de tela:** o editor rodou sem gráficos. Como o shader não mudou e os dados de vértice são idênticos, a imagem também é.

**Revisão final e conclusão do M1 (14/12/2026).** O M1 está **concluído**.

- **Renderização de grupo misto:** na cópia isolada, um `StrokeGroup` sintético passou pelo caminho real do cliente (`RegionalRules` → `StripBuffers` → shader `Urbanworks/Landscape`), com GPU. A regra sintética foi montada só no teste: sem `markings.json` e sem regra regional. O grupo tinha:
  - um traço contínuo de 0,10 m, deslocado −0,25 m, governando a esquerda;
  - um traço tracejado de 0,20 m, deslocado +0,20 m, padrão 3/9 m, governando a direita.

  Resultados:
  - **malha:** cada traço com posição lateral, estilo, razão do traço e coordenada de textura próprios;
  - **pixels:** contínuo em 2000/2000 px ao longo de 20 m; tracejado só entre 48,00 e 50,99 m (fase pela estaca); larguras de 10 px e 20 px (1 cm/px); nenhuma tinta no intervalo entre eles.
- **Ancoragem:**
  - `StrokeAnchor` é geométrico (centrado ou encostado por dentro de um lado) e `MarkingStrokes.cs` não conhece canteiro, cor nem norma;
  - a conversão do fato de contexto em âncora está na Application (`RegionalRules`);
  - o comportamento anterior foi preservado: oráculo congelado com desvio 0 e malhas idênticas.
- **Acoplamento remanescente, anterior ao M1 e fora do escopo:** `BoundaryContext.MedianEdge` (`DividerPlacement`) ainda decide no Domain que o bordo junto ao canteiro fica por dentro da faixa. É uma decisão de posicionamento misturada aos fatos (§2.2). A correção proposta é para o M3: substituir `MedianEdge` por fatos neutros (adjacência a canteiro e lado do fluxo, §4.3) e deixar a regra do pacote escolher a âncora. Não foi alterado agora.
- **Escopo:**
  - mudaram só `MarkingStrokes.cs`, `BoundaryContext.cs`, `MarkingCatalog.cs`, `RegionalRules.cs`, `StripBuffers.cs`, `JunctionSurface.cs` e `JunctionChecks.cs`, além desta seção e do plano operacional;
  - UWR1, `roads.json`, `markings.json`, `MarkingChains`, `ProfileTransition`, `SketchView` e o shader não mudaram;
  - nenhum elemento do M2, M3 ou M4 foi implementado; o esquema 1 continua carregado como antes.

### 9.2. Registro do M2 (14/12/2026)

O M2 está **concluído**.

**Implementado.**
- **Domain:** [MarkingResolution.cs](../../Assets/Urbanworks/Domain/MarkingResolution.cs) com `MarkingState`, `BoundaryRef` e `ResolvedMarking`.
  - `BoundaryRef` usa o ordinal canônico pelo nó de menor ID numa via e o índice dos `Strips` numa transição.
  - `ResolvedMarking` tem fábricas por estado que impõem os invariantes da §4.5. Um `Drawn` exige grupo e `RuleRef`. Um `PendingData` exige itens `geometry:`/`fact:`/`declared:`, `RuleRef` e função. Um `Disabled` exige `Origin`. Um `NotApplicable` exige `RuleRef`. Um `Unsupported` exige o prefixo `pack:` (sem regra) ou `engine:` (com regra).
- **Application:** [MarkingResolver.cs](../../Assets/Urbanworks/Application/MarkingResolver.cs), o adaptador do esquema 1.
  - `ResolveRoad` devolve um resultado por divisa (índice 0…n).
  - `ResolveTransition` devolve um resultado por borda e por metade, e aplica ele mesmo o caso do canteiro que nasce, que antes estava em `TransitionLines`.
  - Só produz `Drawn`, sem função, com `RuleRef = markings.json#rules[i]`, ou "sem resultado".
  - `RegionalRules` ganhou `TryResolve`, que informa a referência da entrada; `Resolve` continua como antes.
- **Client:** `StripBuffers` recebe o resolvedor e desenha só resultados `Drawn`. `TransitionLines` consome o resultado da transição. `SketchView` e `ProposalSurface` mudaram apenas a construção. O cliente não chama mais `RegionalRules` nem `BoundaryContext`. Continuam no cliente só os recortes geométricos (boca da junção, travessia) e o início, no nó, da linha que só existe do lado B.

**Desvios em relação à especificação.**
1. **`Role` opcional só em `Drawn`:** o esquema 1 não tem funções, e o adaptador não as inventa. Nos demais estados, a função é obrigatória.
2. **Resultado das transições por metade (A/B):** a regra legada difere de um lado para o outro da transição. As duas metades compartilham a mesma `BoundaryRef`.
3. **Sem `Rects`/`PavementRect`:** as marcas transversais pertencem ao M6.
4. **`RuleRef` derivado do nome do arquivo e do índice da entrada:** o esquema 1 não tem IDs de regra.

**Evidência.**
- **Checagens .NET:** toda a suíte do modelo passou, e as demais linhas da saída são iguais às do M1. Para o M2, a suíte verificou:
  - os invariantes dos cinco estados;
  - o adaptador igual ao esquema 1 em 29 divisas pintadas e 69 sem resultado;
  - o ordinal canônico, estável na inversão;
  - seis transições iguais ao oráculo do comportamento anterior do cliente, com 31 metades pintadas.
- **`netstandard2.1`:** 0 avisos e 0 erros.
- **Malhas na cópia isolada:** as 102 peças nos cinco estágios (construída, dividida, desfeita, refeita e invertida) são **idênticas byte a byte** às da linha de base **anterior ao M1**.
- **Grupo misto sintético com GPU real:** renderizado de novo pelo caminho do resolvedor, com as 11 verificações aprovadas e **PNG idêntico** ao do M1.

**Dívidas preservadas, sem antecipação.**
- `BoundaryContext.MedianEdge`;
- a localização das funções semânticas;
- o formato do pacote USA;
- a persistência de `DeclaredData`;
- a identidade semântica das funções;
- a continuidade pelo arco de cada traço (M4).

**Revisão final e encerramento do M2 (14/12/2026).** O M2 está **encerrado**. A aprovação do M2 não antecipa a arquitetura semântica do M3.

**Contrato e responsabilidades (conferidos por inspeção).**
- **`MarkingState`:** tem os cinco valores da §4.5.
- **Fábricas de `ResolvedMarking`:** são a única forma de construção e recusam as combinações inválidas, como mostram as checagens.
- **Campos por estado:** correspondem à §4.5. Um único invariante não é estrutural: "`Origin` em todo resultado que dependeu de dado declarado". A fábrica não tem como saber se houve dado declarado, então esse invariante é responsabilidade do resolvedor semântico do M3.
- **Adaptador:** só cria `Drawn`, e o código não tem outro caminho.
- **Domain:** só tem tipos neutros.
- **Application:** concentra a resolução.
- **Client:** não referencia `RegionalRules` nem `BoundaryContext`. O que resta no cliente é construção de malha:
  - o recorte na boca da junção (`mouth`);
  - a partição da travessia;
  - o início, no nó, da linha que só existe do lado B;
  - o filtro "desenhar se `Drawn`".

  O carregamento do pacote em `SketchView` é só a montagem dos objetos.

**Defeito encontrado e corrigido.**
- **O problema:** `ResolveTransition` deduzia o nó da transição pela "ponta comum às duas vias". Isso é ambíguo quando as duas vias compartilham as duas pontas, e duas transições ficariam com a mesma `BoundaryRef`.
- **A correção, local, sem mudança de arquitetura:** o nó passa a ser deduzido pela última linha da via A na própria transição, que fica sempre no nó.
- **Teste:** uma checagem nova confirma o nó com a via A direta e invertida.
- **Reprodução:** o laço de duas vias montado no teste não gerou transições (o motor fez outro tipo de junção), então o caso ambíguo **não foi reproduzido**. A correção é preventiva.

**Decisões sobre as divergências.**

| Divergência | Adaptação legítima ao M2? | Decisão registrada | Risco para M3/M6 |
|---|---|---|---|
| 1. Função opcional em `Drawn` | Sim: o esquema 1 não tem funções, e inventá-las violaria a §4.5 | Aceita **só para o adaptador legado**. No M3, todo `Drawn` do resolvedor semântico leva função. Quando o adaptador for removido, a fábrica deve passar a exigir a função. | Baixo, se a fábrica for restringida junto com a remoção do adaptador. Sem isso, um `Drawn` sem função poderia escapar do M3. |
| 2. Resultado por metade da transição, com identidade compartilhada | Sim: a regra legada pode diferir de cada lado; a identidade é da divisa (§4.2) e o resultado é por metade | Aceita. Uma divisa de transição pode ter dois resultados, um por metade, com a mesma `BoundaryRef`, sem contradição: a identidade não inclui o lado. | O M3 precisa manter a resolução por metade, ou um equivalente, enquanto a aplicação puder mudar dentro da transição |
| 3. Sem `Rects` no resultado | Sim: as marcas transversais são do M6 | Aceita | O M6 precisa estender `ResolvedMarking` com `Rects` **e** com um alvo de aproximação: `BoundaryRef` não representa aproximações (a §4.4 prevê "`BoundaryRef` ou aproximação") |
| 4. `RuleRef` = arquivo + índice | Sim: o esquema 1 não tem IDs de regra | Aceita **só para o esquema 1** | A referência muda se as entradas forem reordenadas. É aceitável porque é derivada e não persistida. O formato do pacote do M3 deve dar ID estável a cada regra. |

**Evidência anterior (rodada de implementação do M2), não repetida:** a renderização do grupo misto com GPU real (11 verificações e PNG idêntico ao do M1).

**Repetido nesta revisão, depois da correção:**
- **Checagens .NET:** toda a suíte do modelo passou, inclusive as checagens do M2 (29 divisas pintadas e 69 sem resultado; seis transições e 31 metades), e a checagem nova do nó em 4 divisas. A única linha nova na saída é essa checagem.
- **`netstandard2.1`:** 0 avisos e 0 erros.
- **Malhas na cópia isolada:** as 102 peças são de novo **idênticas byte a byte** à linha de base anterior ao M1.

## 10. Riscos e decisões pendentes

| Tema | Risco ou conflito | Encaminhamento |
|---|---|---|
| Arquitetura universal | O domínio já tem `Yellow` e `CrosswalkProfile.Default` | M1 troca por *token*; o default de travessia fica marcado `dev-default` (ADR 0007 §4) |
| USA Pack | Esquema 1 insuficiente; status `standard` da arterial sem fundamentação completa | Decisão do formato (ADR 0007 §5, item 1); revisão do pacote (catálogo §8.2, dúvida 7) |
| Jurisdição | Os modos de composição não estão definidos | ADR 0007 §5, item 2; só pontos de extensão |
| UWR1 | `DeclaredData` (regime, operação, desativação, controle) não tem onde morar | Só cenários (alternativa 4); redes do jogador com estado pendente (alternativa 5). Persistir exige ADR de formato. |
| U04.3a | Duplicar a lógica de cadeia | Estender `MarkingChains`; proibir uma segunda travessia de cadeia |
| Identidade da divisa | `BoundaryRef` sobrevive à inversão (referencial canônico pelo nó de menor ID), mas não à divisão nem à troca de perfil (§4.2); a `FlowKey` de `DeclaredData` precisa ser propagada às duas partes numa divisão | Escopo entre reconstruções da mesma topologia; no P0, os cenários não dividem vias com dados declarados. A propagação entra na ADR de persistência, se houver. |
| U04.3d | Bordo externo depende de §3B.10 (dados ausentes); redução depende de operação declarada | Estados `PendingData`; só cenários declaram |
| U05 | *Lane drop*, percursos e destinos de faixa não existem | Fora do P0; o resolvedor não infere |
| Undo/Redo | Nenhum, enquanto tudo for derivado | Manter derivado; `DeclaredData` de cenário não entra no histórico |
| Renderização | A mista exige padrões distintos no mesmo divisor; arco por traço muda o UV | Um *ribbon* por traço (já é assim); UV recalculado |
| Desempenho | O arco por traço e a resolução por divisa aumentam o trabalho do `Bake` | Pré-cálculo por cadeia; cache por fase (já existe em `Piece.Phase`); medir antes de otimizar |

**Decisões que exigem o responsável ou uma ADR.**
1. **Formato dos dados do pacote:** esquema 2, arquivos separados ou subpasta (ADR 0007 §5).
2. **Onde vivem as funções (`RoleDefinition`):** esquema comum dos pacotes (proposta usada nesta especificação, carregado pela Application) ou vocabulário do motor (catálogo §8.2, dúvida 1). Até a decisão, a especificação trata a localização como **provisória**: nenhum marco grava `role.*` no Domain.
3. **Âncora da fase:** por cadeia ou pela via de menor ID (U04.3 §4.3).
4. **Persistência de `DeclaredData`:** exige ADR de formato; não decidir agora.
5. **Interface dos diagnósticos de estado.**
6. **Reclassificação da regra da arterial no pacote.**
7. **Classificação da ausência de regra:** `Unsupported` com `pack:` (§4.5, passo 2), coerente com o exemplo da Parte 9 no catálogo v0.4. Confirmar no aceite do M0.
8. **Referencial canônico da `BoundaryRef`:** a partir do nó de menor ID (§4.2). Confirmar no aceite do M0.

## 11. Critérios gerais de aceite

- O motor (`Urbanworks.Domain`) não contém cor legal, ID `usa.*`, referência normativa nem condição regional.
- O cliente não decide aplicação: recebe só traços resolvidos e estados.
- Toda marcação desenhada é rastreável até a aparência, a função, a regra, a fonte e o status. Toda ausência tem um dos quatro estados.
- Nenhum campo novo no UWR1. Para as marcações que **não dependem de dado declarado**, Undo, Redo, divisão, inversão e reabertura reproduzem os mesmos traços **no mundo**; a `BoundaryRef` pode mudar na divisão (§4.2), mas a pintura não. As marcações que dependem de dado declarado se mantêm com Undo, Redo e inversão dentro da sessão. Ao **reabrir** um arquivo, voltam a `PendingData`, porque os dados declarados não são persistidos. A divisão de vias com dados declarados fica fora dos cenários P0 (§10).
- Cada marco preserva as checagens existentes e acrescenta as suas próprias. Nada é declarado conforme MUTCD ou TxDOT sem fonte conferida.

## 12. Referências

- **Catálogo:** [usa-p0-road-elements-catalog.md](../produto/usa-p0-road-elements-catalog.md) — §2.1–2.5 (camadas, funções, aparências, linha central, arterial), §4.1 (operações), §7.1 (alternativas de persistência), §8.2 (dúvidas).
- **Decisões e especificações:** [ADR 0007](../decisoes/0007-regras-regionais-e-jurisdicao.md); [U04.3](u04.3-sinalizacao-horizontal.md); [matriz de referências](../referencias/usa-referencias-viarias.md).
- **Domain:**
  - [RoadSection.cs](../../Assets/Urbanworks/Domain/RoadSection.cs)
  - [BoundaryFacts.cs](../../Assets/Urbanworks/Domain/BoundaryFacts.cs) (o `BoundaryContext.cs` foi removido no M3.5)
  - [MarkingChains.cs](../../Assets/Urbanworks/Domain/MarkingChains.cs)
  - [ProfileTransition.cs](../../Assets/Urbanworks/Domain/ProfileTransition.cs)
  - [JunctionLayout.cs](../../Assets/Urbanworks/Domain/JunctionLayout.cs)
  - [Crosswalk.cs](../../Assets/Urbanworks/Domain/Crosswalk.cs)
- **Application:**
  - [MarkingCatalog.cs](../../Assets/Urbanworks/Application/MarkingCatalog.cs)
  - [RegionalRules.cs](../../Assets/Urbanworks/Application/RegionalRules.cs)
  - [NetworkSnapshot.cs](../../Assets/Urbanworks/Application/NetworkSnapshot.cs)
  - [SegmentTopology.cs](../../Assets/Urbanworks/Application/SegmentTopology.cs)
- **Client:**
  - [SketchView.cs](../../Assets/Urbanworks/Client/SketchView.cs)
  - [StripBuffers.cs](../../Assets/Urbanworks/Client/StripBuffers.cs)
  - [JunctionSurface.cs](../../Assets/Urbanworks/Client/JunctionSurface.cs)
  - [Landscape.shader](../../Assets/Urbanworks/Client/Landscape.shader)
- **Dados:** [roads.json](../../packs/usa/roads.json); [markings.json](../../packs/usa/markings.json).
- **Testes:** [JunctionChecks.cs](../../Tools/Urbanworks.Model.Checks/JunctionChecks.cs); [HubTests.cs](../../Assets/Tests/Hub/HubTests.cs).
