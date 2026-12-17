# C2 · Fundação territorial — kickoff: consolidação e decisões

> **Situação:** proposta para revisão (16/12/2026). É um documento de consolidação e decisão. Não altera ADRs, não autoriza implementação e não abre nenhum marco.
> **Base:** `main` em `5ce4386`. As frentes de otimização estão encerradas: M4.5, A4 (B+E) e A5 (V, validada pela verificação §6).
> **Legenda:** **[Fato]** verificado no documento ou no código · **[Interp.]** interpretação · **[Rec.]** recomendação · **[Pend.]** decisão do responsável.

**Fontes lidas:**

| Documento | Partes usadas |
|---|---|
| [Relatório consolidado C2, revisão 2](00-relatorio-consolidado.md) | todo |
| [Proposta de ADR de idade e condição](adr-proposta-idade-condicao-manutencao.md) | cabeçalho e relação com C2 |
| [ADR 0002](../../decisoes/0002-terreno-real.md) | todo |
| [ADR 0008](../../decisoes/0008-persistencia-territorial.md) | condição, §1, §4 e §5 |
| [Sistema 04 · consolidação, revisão 3](../sistema-04-mobilidade/01-consolidacao.md) | §1–§4 e §17 |
| [Sistema 04 · investigação arquitetural](../sistema-04-mobilidade/03-investigacao-arquitetural.md) | partes sobre C2 |
| [Sistema 04 · matriz de dependências](../sistema-04-mobilidade/04-matriz-dependencias-e-decisoes.md) | §2 e §5 |
| [Sistema 04 · fechamento de contratos](../sistema-04-mobilidade/05-fechamento-contratos.md) | partes sobre C2 |
| Código da `main` | verificação pontual |

Também foi consolidada a direção de produto discutida pelo responsável:
- ferramentas de criação de lotes;
- encaixe contínuo na frente;
- lotes de esquina;
- independência entre lote e rua;
- registro das edificações em `propostas/produto/edificacoes-e-evolucao-arquitetonica.md`, na pasta de trabalho, fora deste repositório.

## 0. Resumo

1. **A C2 pode começar pelo U08.0, que é documental.** Os primeiros marcos de código (U07.0 e U08.1) dependem de duas decisões:
   - a nota do greide no ADR 0002;
   - a adoção formal do Clipper2.
2. **Já existe muito decidido ou proposto com fundamento:**
   - entidade única `Lot`;
   - relação lote–rede em duas camadas (referência persistida e avaliação derivada);
   - `NetworkDelta` com linhagem;
   - persistência `UWS1`, já aceita no ADR 0008;
   - sequência U07.0/U08.x.
3. **O código não tem nada territorial ainda [Fato].** A busca em `Assets/` e `Tools/` não encontra `ITerrain`, `FlatTerrain`, `Lot`, `LotId`, `NetworkDelta`, `UWS1` nem Clipper2. O que existe e a C2 aproveita:
   - `Change` com `Before`, `After`, `Removed`, `Replaced` e `RetiredNodes`;
   - IDs monotônicos;
   - histórico linear;
   - persistência UWR1–UWR6 com SHA-256;
   - a compilação dupla Unity + `Tools/Urbanworks.Model` (`net10.0` e `netstandard2.1`), que inclui as fontes de Domain e Application.
4. **Três correções documentais precedem o U08.1:**
   - o estado `SemAcesso` vira ausência de frente válida;
   - `accessPoints[]` sai do `Lot`;
   - a frente passa a ser ancorada na aresta do lote, com nota no Plano §4.
5. **A A5 não antecipa o índice de lotes.** V é um vetor transitório por proposta dentro de `RoadFootprint`, não um índice reutilizável. O U08.2 continua condicional, como estava.

## 1. Consolidação do estado

### 1.1 Já decidido (aceito ou aprovado)

| Item | Onde | Situação |
|---|---|---|
| `ITerrain` e `FlatTerrain` na Fase 1; "nenhum código do Core assume chão = 0"; altura em planta 2D + perfil | ADR 0002 §1 e §5 | aceito **[Fato]** |
| Terreno salvo no save, em blocos a partir da Fase 3.5 | ADR 0002 §3 | aceito **[Fato]** |
| Contêiner `UWS1`: seções `NETW`, `TERR` e `LOTS`; UWR intacta dentro de `NETW`; `LOTS` v1 com `nextLotId`, contorno e frentes canônicas (aresta, intervalo em metros, `roadId`); derivados não gravados; legados abrem como `FlatTerrain(0)` sem lotes | ADR 0008 | **aceito com condição** (revisão do ADR 0002) **[Fato]** |
| Não alterar a UWR1; nenhuma persistência nova sem ADR | restrição permanente | vigente |
| Código em inglês e documentação em pt-BR | ADR 0009 | aceito |
| `Lot` como conceito de entidade única | relatório C2 §13, decisão 1 | parecer favorável do responsável, ainda sem registro formal |
| Clipper2 como direção de investigação | relatório C2 §9.3 e §13, decisão 7 | direção aprovada; adoção pendente |
| Restrições territoriais (preservação ambiental e outras) como camada própria, fora do `Lot` | relatório C2 §14 | conceito registrado |
| Direção de produto das edificações (geometria livre, estilos, identidade histórica, envelhecimento, patrimônio) | registro de produto da A5 | aprovada como intenção, sem especificação técnica |

### 1.2 Proposto, sem decisão formal

- Duas camadas (referência e avaliação), avaliação síncrona na transação, veto de rua sobre lote, aviso de frente perdida e histórico composto (relatório R2 a R5).
- `NetworkDelta` com mapa de linhagem `Same`, `Split`, `Merge` e `New` (§5.4); selo de dependências (§5.5); invariantes I1 a I7.
- Sequência U08.0 → (U07.0 ∥ U08.1) → U08.3 → U08.4 com varredura → medição → U08.2 só se justificado → U08.5 → U08.6 → U08.7. Total estimado: 190–300 h.
- Os cinco cuidados de C2 vindos do Sistema 04 (consolidação §3):
  1. linhagem das vias;
  2. `NetworkDelta` na mesma transação;
  3. nenhum campo de mobilidade no `Lot`;
  4. nenhuma suposição de entrada única ou mão dupla;
  5. não fechar a porta a outras redes físicas.

### 1.3 Pendente e bloqueante

| Pendência | Bloqueia |
|---|---|
| Revisão do ADR 0002 (greide de projeto × terreno natural; as quatro perguntas) | U07.0 e a condição do ADR 0008 |
| Adoção do Clipper2 (licença conferida, falta IL2CPP e quantização) | U08.1 |
| Semântica de `SemAcesso` e saída de `accessPoints[]` (M10, parte A) | U08.1, pela revisão documental do relatório e do Plano |
| Frente ancorada na aresta do lote, com nota no Plano §4 | U08.3 |

### 1.4 Pode começar já

U08.0, que é documental. Ele inclui:
- registrar as decisões 1, 4, 5 e 6 deste documento;
- redigir a nota do ADR 0002 para sua aprovação;
- revisar o relatório C2 e o Plano §4 (`SemAcesso`, `accessPoints`, frente).

Uma prova de conceito do Clipper2 (decisão 2) também pode começar, com autorização própria.

## 2. Decisões

### Decisão 1 — `Lot` × `Parcel`

**Proposta vigente [Fato]:** uma única entidade, `Lot`, como **unidade territorial operacional** com `LotId` próprio e monotônico. Não é cadastro, propriedade nem ocupação, e não reserva campos para esses domínios. Fundamentos:
- Sistema 02 §3.2 ("deve ser demonstrada pelos requisitos reais");
- Sistema 03 §3.1 ("lote operacional");
- matriz de propriedade, linha 49.

**Atenção ao vocabulário [Interp.]:** na conversa anterior, o termo aparece invertido: `Parcel` como unidade territorial e `Lot` como unidade de cadastro ou propriedade. Os documentos aprovados usam o contrário:
- `Lot` é o lote operacional, que o jogador desenha;
- uma parcela cadastral ou propriedade, se vier a existir, seria uma entidade futura (Fase 2+).

| Alternativa | Prós | Contras |
|---|---|---|
| **A. `Lot` único, territorial (proposta)** | coerente com os documentos aprovados e com o ADR 0008 (`LOTS`, `LotId`); nenhuma sincronização entre duas geometrias | o nome em inglês não diferencia "lote" de "parcela" para quem lê só o código |
| B. Renomear para `Parcel` como unidade territorial | segue o vocabulário de GIS e cadastro | contradiz o ADR 0008, o Sistema 03 e a matriz; exigiria emendas |
| C. Duas entidades já (`Parcel` territorial + `Lot` cadastral) | separa os domínios desde cedo | nenhum requisito do pacote USA P0 a demanda; duplica geometria e invalidação |

**[Rec.] A.** A separação futura continua possível pelas regras de identidade (dividir e unir criam identidades novas, Sistema 02 §4.3). A propriedade, quando existir, aponta para `LotId`s em vez de ter geometria própria. Na ferramenta, "Dividir" (o *parcel split* da conversa) é um comando sobre `Lot`.

### Decisão 2 — Biblioteca geométrica

Situação dos dados externos, conferida em 16/12/2026 nas fontes oficiais:

| Critério | **Clipper2 (C#)** | **NetTopologySuite** | LibTessDotNet | Implementação própria |
|---|---|---|---|---|
| Licença | **Boost Software License 1.0** (arquivo LICENSE do repositório) **[Fato]** | **BSD-3-Clause** (License.md; trechos herdados do JTS sob EPL 1.0 ou EDL 1.0) **[Fato]** | SGI FSL B 2.0 | — |
| Uso comercial | permitido; o site oficial declara uso comercial livre **[Fato]** | permitido (BSD-3) | exige leitura jurídica | — |
| Versão e alvo | 2.0.0, de 17/12/2025; `netstandard2.0`, sem dependências **[Fato]** | 2.6.0, de 12/03/2025; `netstandard2.0` (depende de `System.Memory`) e `netstandard2.1` **[Fato]** | `netstandard` | — |
| Precisão | aritmética inteira interna (`Path64`); `ClipperD` escala `double` por precisão decimal; folga recomendada até cerca de ±10¹⁵ **[Fato]** | `double` com modelo de precisão; `OverlayNG` com *snap-rounding* | `double` | — |
| Booleanas e interseção | núcleo da biblioteca | `OverlayNG` | só por regras de enrolamento | alto risco |
| *Offset* | `ClipperOffset`/`InflatePaths`, positivo e negativo, com tipos de junção **[Fato]** | *buffer* | não | — |
| Côncavos e furos | sim | sim | sim | — |
| Degenerados | limpa; o Urbanworks deve **recusar antes** | `IsValid`/`MakeValid` | tolera | — |
| Peso | pequeno | grande (modelo GIS) | pequeno | — |
| Unity e IL2CPP | C# puro; **não verificado** | C# puro e grande; **não verificado** | usado em pacote da Unity | — |
| Mantenedor | autor principal único | comunidade ativa | pouco ativo | interno |

**[Rec.] Clipper2 2.0.0, atrás da fachada `PolygonOps` no Domain.** A geometria autoritativa fica em `double`, e o Clipper2 só produz derivados. Integração proposta:
- fontes incorporadas (*vendoring*, permitido pela Boost 1.0), com LICENSE e atribuição;
- compiladas pela Unity e pelo `Tools/Urbanworks.Model` a partir das mesmas fontes, como já acontece com Domain e Application [Fato: `Compile Include="../../Assets/Urbanworks/Domain/**/*.cs"`];
- assim a versão fica idêntica nas duas compilações e não há dependência de NuGet na Unity.

O que ainda falta para a adoção formal, numa prova de conceito autorizada:
1. compilação e execução em IL2CPP (o projeto não fixa o *scripting backend* hoje [Fato]);
2. testes de quantização nas fronteiras das tolerâncias de jogo (0,5 m, 0,5 m², 2,5 cm);
3. compilação `netstandard2.1` com 0 avisos.

**Reserva:** NetTopologySuite, se surgir necessidade de modelo GIS (Fase 2 ou dados vetoriais reais na Fase 3.5).

**Uso previsto na C2:**
- validação de contorno, área e invasão;
- área edificável por faixas de recuo por aresta, com união e diferença (o *offset* uniforme não atende recuos por tipo de aresta).

**Para o futuro das edificações [Interp.]:** a fachada deve aceitar polígonos com furos, para pátios. O Clipper2 trabalha com caminhos poligonais e não com curvas: curvas (fachadas, Art Déco) entram discretizadas, com tolerância documentada. Essa é uma limitação conhecida, não um bloqueio.

### Decisão 3 — `ITerrain` / `FlatTerrain`: escopo mínimo

**Proposta vigente:** contrato `HeightAt(Point) → double`. O U07.0 é aceito por equivalência bit a bit com `FlatTerrain(0.0)`:
- UWR byte a byte;
- *dumps*;
- equivalência do M4.5;
- projeção do cursor;
- 0 avisos.

**O U07.0 elimina a suposição de chão = 0? Parcialmente, e isso precisa ficar explícito [Interp.].** Há dois tipos de "zero" no código:

| Tipo de zero | Exemplos | Quem resolve |
|---|---|---|
| **Chão natural = 0** | `SketchView.cs:28` (`new Plane(Vector3.up, Vector3.zero)`) [Fato], `SurveyOverlay`, malha do chão, futura declividade do lote | **U07.0**, passando a consultar `ITerrain` |
| **Cota de projeto = 0** | encaixe só em pontas na cota 0 (`RoadConnections.cs:22`), `FindAxis` (`:44`), guias (`AlignmentGuides.cs:63`), rotatória só na cota 0 (`Sketchbook.cs:133`, `Roundabout.cs:96`) [Fato, inventário da matriz do Sistema 04 §5.3] | **revisão do ADR 0002 + especificação do nível de trabalho + marco de estruturas**, fora do U07.0 |

O segundo tipo não é "assumir chão = 0": é o editor trabalhar num único nível de projeto.

**[Rec.]** Confirmar o U07.0 como abstração sem mudança de comportamento, cobrindo só os zeros do primeiro tipo. Os do segundo tipo ficam registrados como dívida explícita, ligada à pergunta (d) da decisão 7.

### Decisão 4 — `NetworkDelta`

**Proposta vigente:** um produto da mesma transação da `Change`, inclusive na prévia, com:
- vias `Before`, `After` e `Removed`, mais o mapa `Replaced`;
- **mapa de linhagem** `Same`, `Split`, `Merge` e `New`, mais as removidas sem sucessora;
- peças de junção recriadas;
- **região suja**: as caixas das pegadas antigas e novas, ampliadas pela margem de avaliação.

**Fato de código:** a fusão já registra a linhagem (`Change.Replaced`). A divisão **não**: os trechos novos recebem IDs a partir de `firstNew` (`RoadConnections.cs:127`) sem antecessora. O mapa de linhagem de divisão é trabalho novo do U08.4.

**Consumidores:**

| Consumidor | Quando | Uso |
|---|---|---|
| `LotRevalidator` | C2, U08.4 | candidatos (região suja ∪ índice reverso via → lotes), linhagem das frentes, veto |
| Ligação lote → calçada, pedestres | Sistema 04 / U09 | consome o mesmo delta e a referência de frente |
| Estações, linhas, estruturas | Sistema 04 / U10 e estruturas | cada rede publica **o seu** delta, no mesmo padrão |

**Invalidação:** o delta aponta os candidatos. A validade fica com o **selo de dependências** (rede, terreno, regras, algoritmo e, no futuro, restrições): nenhuma avaliação com algum componente desatualizado aparece como `Válido` (I7).

**[Rec.]** Confirmar, com duas ressalvas da investigação do Sistema 04:
- o `NetworkDelta` é **viário**, não universal; o comum entre as redes é o **padrão**;
- a equivalência incremental contra a reconstrução integral é obrigatória desde o U08.4.

### Decisão 5 — Frente → rede

**Proposta vigente (relatório §4.3 e §5.4, ADR 0008 §5):**
- **Geometria da frente:** intervalo `[s0, s1]` em metros na **aresta do lote**. Muda só por comando de lote, e uma edição de vértice remapeia as frentes no mesmo comando.
- **Via de apoio:** `roadId`. Segue a **linhagem** (`Same` mantém; `Split` passa para o descendente que cobre cada subintervalo; `Merge` passa para o sobrevivente). Também muda por comando de lote ou por aceitação explícita do jogador.
- **Via `New` sob a borda:** gera uma **frente candidata**, nunca válida automaticamente.
- **Removida sem sucessora:** gera uma **frente perdida**. A referência é mantida, e o Undo da remoção restaura a frente.
- **Revalidação incremental:** pelo `NetworkDelta` (decisão 4) e pelo selo.

**[Rec.]** Confirmar, com nota no Plano §4: a frente passa de `roadId + [t0, t1]` na via para o intervalo na aresta do lote com `roadId` de apoio.

Isso atende as ideias de produto:
- **Encaixe contínuo na frente:** é a projeção do cursor sobre a borda da pegada viária para criar o vértice do lote. Isso é ferramenta (U08.7) sobre a geometria existente e não muda o modelo.
- **Lote de esquina com várias frentes:** o modelo já aceita **várias frentes por lote**, em arestas diferentes e com vias de apoio diferentes [Fato: `LOTS` v1 lista frentes por aresta].
- **Frente principal × secundária, entrada de pedestres × de veículos:** são **acesso** e endereçamento, não frente. Pertencem ao Sistema 03 e ao Sistema 04 (decisão 6).

### Decisão 6 — `accessPoints[]`

**[Fato]** O Plano §4 lista `accessPoints[]` no Lote. A consolidação do Sistema 04 (M10, parte A) recomenda confirmar que o `Lot` de C2 **não** recebe `accessPoints[]`. O S02 §3.5 e o S03 §7.4 distinguem frente (relação territorial) de acesso (relação física e operacional).

**[Rec.]** O `Lot` não recebe `accessPoints[]`. O acesso vai para o Sistema 03 (implantação, *layout* do lote) e é consumido pelo Sistema 04. Também é preciso corrigir o estado `SemAcesso`: ele passa a `NoValidFrontage` (sem frente válida), com `RequiresOtherSystemAnalysis` quando couber, porque a C2 não pode afirmar acesso físico. As duas correções precisam de revisão documental autorizada do relatório C2 e do Plano antes do U08.1.

### Decisão 7 — ADR 0002: as quatro perguntas

O contexto é a semântica proposta na matriz do Sistema 04 §5.1:
- terreno natural (`ITerrain`, `TERR`);
- greide de projeto (dado do elemento, nunca recalculado);
- relação vertical derivada.

| Pergunta | Alternativas | [Rec.] |
|---|---|---|
| **(a)** O greide na criação segue o terreno ou começa em 0? | 1. sugerido = terreno no traçado, persistido como projeto; 2. sempre 0; 3. último nível de trabalho | **1.** O terreno *informa* a proposta, e o greide gravado é decisão de projeto. Com `FlatTerrain(0)` o resultado é idêntico ao de hoje, então nada muda até existir relevo (Fase 2). O detalhe de interação fica na especificação de interface. |
| **(b)** "Em nível" tem tolerância fixa ou por tipo de elemento? | 1. fixa no Core; 2. por tipo, nos dados do pacote; 3. por tipo com padrão no Core | **3.** O Core define o conceito e um padrão conservador; o catálogo ou pacote pode especificar por tipo (via, trilho, caminho). Valores provisórios marcados como teste, como já se faz com as regras de lote. |
| **(c)** Rotatórias fora do nível do terreno ficam fora do EA? | 1. fora do EA (restrição atual documentada); 2. dentro, relativas ao terreno | **1.** Mantém o código atual (`Sketchbook.cs:133`, `Roundabout.cs:96`) e o escopo. Rotatórias "em nível" passam a ser relativas ao terreno quando houver relevo. Rotatória elevada ou rebaixada só com o marco de estruturas. |
| **(d)** O nível de trabalho na interação vai no ADR ou numa especificação de interface? | 1. no ADR; 2. especificação de interface | **2.** O ADR fixa só a regra de domínio: **conexão = coincidência em planta e em cota de projeto**. O nível de trabalho (encaixe e guias em cotas diferentes) é interação e fica numa especificação própria, ligada ao marco de estruturas. |

**[Rec.]** Registrar como nota de interpretação ou revisão do ADR 0002, com sua aprovação. Isso também satisfaz a condição do ADR 0008. Este documento não altera o ADR.

### Decisão 8 — Índice espacial para lotes

**Fatos:**
- V (A5) é um `Candidate[]` montado por chamada de `PatchConflict` e descartado ao fim. Não é persistente, não aceita atualização incremental e serve só às peças de junção.
- O relatório C2 (R6) e o Sistema 02 §17 pedem **um** índice genérico no Core, consumido primeiro pelos lotes.

**[Rec.] Manter a direção do relatório:**
- U08.4 com **varredura atrás de `ILotCandidates`**, com reconstrução integral e custo medido;
- U08.2 (índice genérico em `Application/Spatial`, grade uniforme com ordem estável por `LotId`) **só se a medição justificar**.

O método da A5 vale como modelo: oráculo independente, comparação com varredura, ganho mínimo de 5% sobre a operação completa e validação Unity.

O índice de lotes é **separado** de V. V continua sendo detalhe interno de `RoadFootprint`. O índice de lotes, se vier, é um componente persistente entre revisões, atualizado pelo `NetworkDelta` e pelos comandos de lote. O mesmo componente atenderia depois às restrições territoriais (§14 do relatório) e à seleção por cursor (ponto em polígono).

### Decisão 9 — Persistência do `Lot` (ADR 0008)

**[Fato]** O ADR 0008 já define `LOTS` v1 por completo:
- `nextLotId`;
- `lotId`, contorno canônico e frentes com `edgeIndex`, `s0`, `s1` e `roadId`;
- validação estrutural;
- `roadId` inexistente abre como frente perdida;
- a linhagem de lotes não é persistida;
- a linhagem das vias é aplicada antes de salvar.

**O que muda com a C2:** nada no formato, se as decisões 1 e 5 forem confirmadas, porque o ADR já usa frente ancorada na aresta e `LotId`. A C2 implementa o ADR no U08.6, com autorização própria. A condição pendente é só a revisão do ADR 0002 (decisão 7).

**[Rec.]** Não há emenda necessária agora. Só será preciso propor uma emenda separada se alguma decisão deste kickoff mudar o modelo, por exemplo uma rejeição da decisão 1 ou 5, ou a necessidade de furos no contorno do lote.

## 3. O que a C2 publica para o Sistema 04

| Contrato | Marco | Consumidor no Sistema 04 | Confirmação |
|---|---|---|---|
| `ITerrain` (+ `FlatTerrain`) | U07.0 | declividade de calçadas, cobertura de túnel, estruturas | sim **[Fato]** (investigação S04 §5.3; matriz) |
| Referência de frente (aresta, intervalo, via de apoio por linhagem) | U08.3 a U08.5 | ligação lote → calçada | sim; o **acesso** é do S03 e do S04, não da C2 |
| `NetworkDelta` viário com linhagem e região suja | U08.4 | revalidação das ligações pedonais e das paradas | sim; outras redes publicam deltas próprios no mesmo padrão |
| Índice espacial genérico | U08.2 (condicional) | consultas por região | sim, se existir; senão, `ILotCandidates` por varredura |
| `LotId` e geometria do lote | U08.1 e U08.3 | origem e destino agregados | sim |

**[Fato]** A rede de pedestres não é escopo da C2. A rede derivada das calçadas e travessias pode ser investigada antes, sem a C2 (matriz do S04 §3). Só a ligação lote → rede usa a frente.

## 4. Bloqueios e sequência

### 4.1 O que bloqueia o quê

| Decisão ou pendência | Bloqueia | Não bloqueia |
|---|---|---|
| 1 (`Lot`), 5 (frente), 6 (`accessPoints`, `SemAcesso`) | U08.1 (documental) e U08.3 | U07.0 |
| 7 (ADR 0002) | U07.0; condição do ADR 0008; marco de estruturas | U08.1, U08.3, U08.4 |
| 2 (Clipper2) | U08.1 e, por consequência, U08.3 a U08.5 | U07.0 |
| 4 (`NetworkDelta`) | U08.4 | U07.0, U08.1, U08.3 |
| 8 (índice) | U08.2, que já é condicional | o restante, pela varredura |
| 9 (ADR 0008) | U08.6, que tem autorização própria | o restante |
| Regras de lote do pacote USA (fonte e status) | U08.5 | até lá, valores de teste identificados |

### 4.2 Antes da revisão do ADR 0002

Pode começar:
- U08.0 (documental);
- a prova de conceito do Clipper2;
- U08.1 (geometria de lote, 100% em planta);
- U08.3 (lotes e histórico);
- U08.4 (contrato rua → lote).

Nenhum desses consulta altura. Só o U07.0 e a semântica do `TERR` esperam o ADR 0002.

### 4.3 Sequência proposta (marcos menores)

| # | Marco | Conteúdo resumido | Esforço (h) |
|---|---|---|---|
| 0 | **U08.0 · Decisões documentais** | registro das decisões 1, 4, 5, 6 e 8; nota do ADR 0002 (decisão 7) para aprovação; revisão do relatório C2 e do Plano §4 | 8–16 |
| 0b | **PoC Clipper2** (pode ser parte do U08.0) | *vendoring*, IL2CPP, `netstandard2.1`, quantização nas fronteiras | 6–12 |
| 1 | **U07.0 · `ITerrain`/`FlatTerrain`** | interface, estado da cidade, projeção e sobreposição; equivalência bit a bit | 15–25 |
| 2 | **U08.1 · Geometria de lote** | `LotPolygon`, `PolygonOps`; triangular, em L e estreito longo; degenerados recusados | 20–30 |
| 3 | **U08.3 · Lotes e histórico** | `LotBook`, comandos (criar, mover vértice, excluir, dividir, unir), histórico composto | 25–40 |
| 4 | **U08.4 · Contrato rua → lote** | `NetworkDelta` com linhagem de divisão, `ILotCandidates` por varredura, `LotRevalidator`, veto, selo, I1–I7, custo medido | 35–50 |
| 5 | **U08.2 · Índice** (condicional) | só se a medição do U08.4 justificar | 20–35 |
| 6 | **U08.5 · Frentes, recuos e área edificável** | classificação de arestas, recuos por aresta, área edificável | 20–30 |
| 7 | **U08.6 · Persistência** | `UWS1` conforme o ADR 0008 | 15–25 |
| 8 | **U08.7 · Ferramenta e cliente** | ver 4.4 | 30–50 |

**Total:** cerca de 195–315 h com a PoC, ou 175–280 h sem o U08.2. A estimativa do relatório (190–300 h) se mantém na ordem de grandeza. Os valores são ordens de grandeza, não compromisso.

Ordem: 0 → (1 ∥ 2) → 3 → 4 → medição → (5 se justificado) → 6 → 7 → 8. **Cada marco é autorizado separadamente.**

### 4.4 Cliente (U08.7) e a direção de produto das ferramentas

As ideias discutidas cabem no modelo sem mudar contratos, porque todas geram contornos `Lot` pelo mesmo Domain. **[Rec.]** Escalonar assim:

| Etapa | Ferramentas | Situação |
|---|---|---|
| **C2 (U08.7)** | polígono livre e lote individual; **encaixe contínuo na borda viária** (projeção do cursor na pegada, com medida em metros); detecção de sobreposição; frentes visíveis, perdidas e candidatas; Undo/Redo | dentro da C2 |
| Produtividade (depois da C2) | sequência ao longo da rua com largura e profundidade; dividir e unir com interface dedicada (o comando já existe no U08.3); seleção múltipla; guias | proposta de produto |
| Planejamento territorial | subdivisão automática de quadra; regulamentações; potencial construtivo; múltiplos acessos | Fase 2+ (sugestão por quadra já está fora da C2) |

**Diferencial registrado [Interp.]:**
- lote com identidade e histórico, independente da rua;
- a rua que invade um lote é recusada (veto), e a perda de frente é um aviso;
- desapropriação, indenização e consequências políticas ficam para sistemas posteriores, sobre esse mesmo veto.

## 5. Riscos

| Risco | Efeito | Mitigação |
|---|---|---|
| Linhagem de divisão incompleta no `NetworkDelta` | frentes perdidas falsas ou herdadas indevidamente | casos de divisão, fusão, remoção e via nova obrigatórios no U08.4; I6 |
| Histórico composto mexe no `Sketchbook` | regressão do Undo da rede | equivalência byte a byte em todo Undo/Redo (I1, I2); suíte atual inalterada |
| Quantização do Clipper2 na fronteira das tolerâncias | resultado de jogo decidido pelo arredondamento | testes de fronteira na PoC; escala fixa documentada |
| IL2CPP ou *stripping* | falha só no build do jogador | PoC antes da adoção |
| Varredura cara em territórios grandes | prévia lenta | `ILotCandidates` desde o U08.4, medição, U08.2 condicional; prévia de lotes ao soltar o mouse, se preciso |
| ADR 0002 sem revisão | U07.0 parado; ADR 0008 condicionado | U08.1 a U08.4 independentes do terreno |
| Escopo de produto crescer (ferramentas, edificações) | C2 gigante | escalonamento da §4.4; edificações fora |
| Vocabulário `Lot`/`Parcel` divergente | confusão em documentos e código | decisão 1 registrada no U08.0 |
| Estimativa | ±50% plausível | revisar por marco com medição |

## 6. O que a C2 não faz

- Não implementa mobilidade nem rede de pedestres (Sistema 04). Só fornece as fundações da §3.
- Não implementa acesso, `accessPoints` nem *layout* do lote (Sistema 03).
- Não implementa envelhecimento (proposta de ADR própria). O lote não envelhece fisicamente.
- Não gera edificações, procedurais ou não. Só preserva a possibilidade delas: contorno em `double`, fachada que aceita furos, envelope edificável derivado.
- Não implementa validação regional, restrições territoriais, propriedade, zona, valor nem tributação.
- Não implementa terreno procedural (U07.1) nem real (Fase 3.5).
- Não reabre A4, A5 nem M4.5. Não amplia o índice V.
- Não altera o ADR 0008. Uma emenda, se necessária, seria proposta à parte.

## 7. Próximo passo proposto

Autorizar o **U08.0** com estas decisões:
- 1: `Lot` único;
- 4: `NetworkDelta`;
- 5: frente na aresta;
- 6: `accessPoints` fora e `NoValidFrontage`;
- 8: varredura com U08.2 condicional;
- 9: sem emenda ao ADR 0008.

E, em paralelo:
- a redação da nota do ADR 0002 com as respostas (a) a (d) da decisão 7;
- a PoC do Clipper2 (decisão 2).
