# Sistema 04 · Mobilidade — segunda rodada de investigação arquitetural

> **Situação:** investigação independente, somente leitura (16/12/2026). Não aprova o Sistema 04, não fecha o escopo de transporte coletivo do EA, não aprova M1–M10 e não autoriza implementação. Pode servir de base para uma futura revisão da [consolidação](01-consolidacao.md), que **não** foi alterada.
>
> **Classificação das afirmações:**
> - **[Fato]** confirmado em código, documento ou referência primária;
> - **[Interp.]** leitura técnica dos fatos;
> - **[Hip.]** precisa de validação;
> - **[Rec.]** recomendação;
> - **[Decisão do usuário]** tomada expressamente;
> - **[Pend.]** depende do usuário;
> - **[Limitação]** não foi possível confirmar.

## 1. Resumo executivo

**Fundações:**
1. **A rede de pedestres é fundação, não acessório.** O código já tem a geometria de calçadas por perfil, cantos de calçada nas junções e o estado geométrico das travessias. Falta o grafo pedonal, a semântica de travessia, as ligações com lotes e estações, os desníveis e os atributos de acessibilidade. **[Fato]**
2. **C2 não contém trabalho de rede de pedestres.** A sobreposição real fica nas fundações que a rede de pedestres **reutiliza**: terreno (U07.0), índice espacial (U08.2), referência de frente (U08.4/U08.5) e `NetworkDelta` (U08.4). Isso desconta parte do esforço, mas a estimativa anterior de 80–140 h para pedestres estava **subdimensionada** (§12). **[Fato]** + **[Interp.]**

**Compartilhamento entre modais:**
3. **Compartilhamento real de implementação:**
   - núcleo de traçado (eixo, greide, comprimento);
   - transações e Undo/Redo;
   - padrão de identidade e linhagem;
   - mecanismo de oferta por frequência;
   - alocação agregada;
   - cálculo de acessibilidade.
   
   **Componente comum com especializações:** estruturas, paradas e estações, grafo operacional, capacidade e ciclo de vida dos ativos.
   
   **Específico:** regras ferroviárias, AMVs, junção mista via × trilho, volume subterrâneo do metrô.
   
   **Prematuro** (criaria abstração artificial): uma "rede universal" única com tipos de aresta (§4).

**Metrô:**
4. **O metrô subterrâneo não exige antecipar a Fase 3.5** (terreno real), mas exige três fundações **antes** dele [Interp.]:
   - **(a)** o `ITerrain` (U07.0, já previsto em C2);
   - **(b)** a **revisão do ADR 0002** (terreno natural × greide de projeto), porque a profundidade de um túnel é um greide de projeto medido contra o terreno natural;
   - **(c)** uma camada de **posição vertical e estruturas** com envoltória subterrânea, que hoje está diluída no U07 ("escalonar estruturas … conforme os marcos").
   
   Isso altera a **ordem** dos marcos, não só as horas (§6, §7).

**Persistência:**
5. **O contêiner `UWS1` versão 1 é fechado** [Fato, ADR 0008 §3]: exatamente três seções obrigatórias; seção desconhecida é recusada; seções opcionais "só com versão nova do contêiner".
   - **Toda** persistência de mobilidade exige um **ADR próprio** e uma **nova versão do contêiner**.
   - O ADR 0008 não precisa mudar: ele já prevê essa via.
   - **[Rec.]** seções separadas por dono e ritmo de mudança (§8).

**Código e tempo:**
6. **O código assume chão em altura zero em pontos de conexão** [Fato]:
   - `RoadConnections.cs:44` e `AlignmentGuides.cs:63` só conectam ou guiam pontos de vias com altura 0; `RoadConnections.cs:86,111` exigem cotas iguais;
   - isso é compatível com `FlatTerrain(0)`, mas contraria a regra do ADR 0002 ("nenhum código do Core assume chão = 0") quando houver relevo;
   - é dívida a tratar no U07, com efeito direto em elevados, túneis e estações.
7. **A frequência típica antes de D-05 é viável**, desde que modelada como **um padrão de serviço com um único período** no mesmo esquema que terá vários. Não é um modelo temporal (§9).

**Ciclo de vida:**
8. **A mobilidade envelhece** [Decisão do usuário; S04 §4.4; S06 §6.3]. O fundamento que precisa existir desde o início é:
   - **identidade estável de cada ativo físico** (trecho de via, trecho de trilho, estrutura, parada, estação, travessia);
   - **separação entre condição física e estado operacional**;
   - intervenções como obras (S05) que geram restrições operacionais.
   
   A dinâmica de desgaste pode vir depois, sem reconstrução, se esse fundamento existir (§4, §11).
   
   **[Anexo A](03-anexo-a-ciclo-de-vida.md):**
   - o Sistema 01 não cobre ativos de mobilidade, mas fornece os princípios;
   - a "cidade que envelhece" usa **a mesma fundação**, com outra leitura;
   - há divergência de fase: S06 na Fase 3, S01 na Fase 5, S04 sem fase;
   - o envelhecimento da mobilidade no EA fica como decisão do usuário (opções A, B ou C).

**Estimativa:**
9. **Esforço revisado** (§12) [Hip.]:
   - incremental do transporte coletivo e da rede de pedestres, **sem** contar o que pertence a C2, U07.0, U09 e U10: **≈ 1.165–2.120 h**, incluindo pesquisa, validação e documentação;
   - a incerteza é **alta** e se concentra em: estruturas e metrô, VLT em rua compartilhada, escopo da rede de pedestres e interface.
   
   A soma anterior de 1.595–2.780 h misturava trabalho sobreposto e não deve ser usada.

**Caminho crítico:**
10. Revisão do ADR 0002 → `ITerrain` → posição vertical e estruturas → metrô.
    - A Fase 3.5 continua necessária para a validação final, mas não como pré-requisito do desenvolvimento.
    - Em paralelo: rede de pedestres → paradas e ônibus → rede ferroviária e VLT.

## 2. Contexto e premissas

| Premissa | Natureza | Fonte |
|---|---|---|
| "Urbanworks é um simulador de governança e evolução da vida urbana…" | **[Fato]** documento de visão | `docs/produto/visao-do-jogo.md` em `origin/main`, linha 11 (lido por `git show`, **não está na árvore de desenvolvimento**) |
| Quatro pilares: Construção, Economia, Sociedade, Política | **[Fato]** | Modelo de Produto §2.3; visão do jogo |
| Ciclo observar → investigar → intervir → acompanhar → replanejar | **[Fato]** | Modelo de Produto §5 |
| Ônibus, VLT e metrô são fundamentais no EA; existência e operação básica obrigatórias; simulação avançada progressiva; BRT como modalidade do ônibus; trem não incluído automaticamente | **[Decisão do usuário]** | consolidação, revisão 3, §5.3; mensagens de 15/12/2026 |
| A mobilidade envelhece e exige manutenção; conflito entre tempo, dinheiro e manutenção | **[Decisão do usuário]** (direção de produto) | pedido desta rodada |
| A qualidade e as fundações têm prioridade sobre a data do EA | **[Decisão do usuário]** | pedido desta rodada |
| Demanda agregada por grupos e faixas horárias, com detalhamento seletivo | **[Rec.]** anterior, não aprovada (M1) | relatório 00 §10; consolidação §4.1 |
| ADR 0008 aceito com condição; não autoriza implementação | **[Fato]** | ADR 0008, "Condição" e "Escopo da aprovação" |
| Nomes de código em inglês | **[Fato]** ADR 0009 | — |

**[Limitação]**
- A conversa com o ChatGPT e as contribuições do DeepSeek chegaram só pela síntese do pedido. Não li o histórico literal.
- A documentação oficial do MATSim não foi consultada.
- Os textos completos de Spiess e Florian (1989) e de Geurs e van Wee (2004) não foram lidos: só registros, resumos e fontes secundárias (§19).

## 3. Estado atual confirmado

### 3.1 Código (árvore de desenvolvimento = base `9542f5d` + M4.5 sem commit)

| Item | Situação | Evidência |
|---|---|---|
| Eixo em planta (Bézier quadrática), comprimento por arco, greide gravado | **operacional** (rede viária) | `Domain/Alignment.cs` (`Grade`, `HeightAt`) |
| Identidade monotônica, transações, Undo/Redo, linhagem de fusão | **operacional** | `Application/Sketchbook.cs`; `SegmentTopology.cs:189` |
| Linhagem de divisão | **ausente** (C2 propõe) | relatório C2 §5.4 |
| Persistência | **operacional**: UWR1–UWR6 (o gravador produz UWR1 ou UWR6) | `Application/NetworkSnapshot.cs:26` |
| `ITerrain` / `FlatTerrain` | **ausente no código** (só no ADR 0002 e na proposta C2) | busca sem resultados em `Assets/` e `Tools/` |
| Conexões e guias em altura 0 | **suposição de chão = 0** em `RoadConnections.cs:44` e `AlignmentGuides.cs:63`; cotas iguais exigidas em `RoadConnections.cs:86,111` | código citado |
| Conflito de greide entre vias | **diagnóstico**, sem ponte ou túnel como entidade | `RoadFootprint.cs` (`GradeConflict`) |
| Calçadas | **faixas (bandas) do perfil** (`"Sidewalk"`, só nas bordas) | `RoadSection.cs:23`; `packs/usa/roads.json` (26 ocorrências) |
| Cantos de calçada nas junções | **geometria de superfície** | `JunctionPatch.cs:96–115` |
| Travessias | **geometria e estado geométrico** (`NotJunction`, `NoSidewalk`, `Barrier`, `TooShort`, `TooNarrow`, `Ready`), "sem semântica de prioridade ou permissão" | `Crosswalk.cs:6,21,72` |
| Faixa de ônibus | elemento `BusLane` do perfil `transit-avenue` | `roads.json:429–473` |
| Velocidade e capacidade por faixa | **parâmetros provisórios sem fonte** | nota de `roads.json` |
| Relógio | HUD, 1 minuto de jogo por segundo real; **sem agendador** | `Application/SimulationClock.cs` |
| Paradas, estações, trilhos, estruturas, grafo, linhas, demanda, acessibilidade, condição de ativos | **ausentes** | buscas; relatórios 00 e 02 |

**Cuidado [Interp.]:** classes como `Crosswalk` ou `BusLane` **não** provam funcionalidade operacional. São geometria e dados de perfil.

### 3.2 Documentos

| Documento | O que sustenta | Divergência |
|---|---|---|
| S04 §4.4 | "construída, aberta, mantida, degradada, interditada, reformada e reconstruída"; condição física ≠ condição operacional | — |
| S04 §7.3 | conectividade pedonal própria; "destino próximo em linha reta pode ser inacessível" | — |
| S04 §10 | separar linha, itinerário, frota, frequência, capacidade, demanda e ocupação; a demanda excedente não desaparece | — |
| S04 §19 | Fase 3: "transporte coletivo simplificado, **se validado**" | **contraria a decisão do usuário** (registrado na consolidação, revisão 3, §5.3.5) |
| S04 §3.2 | cita tipos de `Urbanworks.Core/Network` inexistentes | já registrado (M9) |
| S06 §6.3 | "infraestrutura envelhece"; manutenção preventiva × corretiva | — |
| Matriz de propriedade, linha 122 | falha, manutenção e indisponibilidade: dono 06; "obra no 05" | dono da **condição** de vias e trilhos não definido |
| Proposta de ADR de idade e condição | condição por ativo; idade derivada; **dono da condição do pavimento em aberto** | proposta não aprovada |
| ADR 0002 §1 | "perfil da rua calculado a partir do `ITerrain`" | **diverge** do código (greide gravado) e do ADR 0008 (condição de revisão) |
| ADR 0002 (texto) | cita Godot e `CitySave` | anterior ao ADR 0006 (Unity); a atualização 0006 se aplica |
| ADR 0008 §3 | `UWS1` v1 fechado; seções opcionais só com contêiner novo | — |
| Catálogo INF-06 | ônibus, BRT, *streetcar*, *light rail*; trilhos, AMVs, plataformas | **sem metrô pesado** (lacuna registrada no relatório 02) |
| Estruturas especiais §6.6 | túneis de metrô com seção, ventilação, evacuação | — |
| Plano operacional, U07 | "escalonar estruturas elevadas e subterrâneas conforme os marcos" | sem marco explícito de estruturas |
| Roadmap, Marco 2 | "Mobilidade: rede operacional; demanda agregada…" | sem transporte coletivo |
| Roadmap, Fase 3.5 | terreno real "inegociável" para o EA | — |

## 4. Arquitetura compartilhada entre modais (Pergunta 1)

### 4.1 Camadas e a fronteira física × operacional

```mermaid
flowchart TB
  subgraph Fisico["Camada física (persistida, editável pelo jogador)"]
    RV[Rede viária]:::ex
    RF[Rede ferroviária]:::new
    PD[Elementos pedonais explícitos<br/>caminhos, passarelas, acessos]:::new
    ES[Posição vertical e estruturas<br/>superfície · elevado · subterrâneo]:::new
    PE[Paradas e estações<br/>plataformas, acessos]:::new
    TR[Terreno natural · ITerrain]:::c2
    LT[Lotes e frentes · C2]:::c2
  end
  subgraph Operacional["Camada operacional (derivada, recalculável)"]
    GP[Grafo pedonal derivado]
    GO[Grafo operacional multimodal<br/>modo · classe de veículo · restrição]
  end
  subgraph Servico["Oferta (persistida, decisão de política)"]
    LN[Linhas e itinerários]
    PS[Padrões de serviço<br/>frequência por período · tipo de veículo]
  end
  subgraph Resultado["Resultados (derivados)"]
    AL[Alocação agregada · capacidade · demanda não atendida]
    AC[Acessibilidade por grupo, bairro, modo e período]
  end
  RV --> GP
  PD --> GP
  PE --> GP
  LT --> GP
  RV --> GO
  RF --> GO
  ES --> RV
  ES --> RF
  TR --> ES
  GP --> GO
  PE --> GO
  LN --> PS
  GO --> LN
  PS --> AL
  GO --> AL
  AL --> AC
  classDef ex fill:#dfe,stroke:#393
  classDef new fill:#fed,stroke:#c63
  classDef c2 fill:#def,stroke:#36c
```

**Legenda:** verde = existe; laranja = novo; azul = proposto em C2.

**Fronteira [Rec.]:**
- **Física:** o que o jogador constrói e o que persiste (geometria, identidade, estruturas, ligações explícitas).
- **Operacional:** o que se **deriva** do físico e das regras (movimentos permitidos, custos, transferências). Nunca é editado diretamente nem persistido como verdade.
- **Oferta:** decisão de política (linhas, frequências), persistida, mas separada do físico, porque muda por outro motivo e com outro ritmo.

### 4.2 Classificação dos elementos

Categorias:
1. compartilhamento real de implementação;
2. compartilhamento apenas conceitual;
3. comum com especializações;
4. específico;
5. compartilhamento prematuro.

| Elemento | Categoria | Justificativa |
|---|---|---|
| Núcleo de traçado (eixo, comprimento por arco, projeção, greide) | **1** | o `Alignment` já é independente de "via" **[Fato]**; as regras (raio mínimo, rampa) são parâmetros |
| Geometria de ocupação (faixa de domínio, envoltória) | **3** | via por perfil de bandas; trilho por bitola e gabarito; o metrô por envoltória subterrânea |
| Identidade e versionamento | **1** (padrão) | IDs monotônicos não reutilizados, linhagem `Same`/`Split`/`Merge`/`New` (C2 §5.4); **um contador por tipo de rede** |
| Transações e histórico | **1** | um histórico único da cidade com entradas compostas (C2 já propõe o histórico compartilhado com a rede) |
| Undo/Redo | **1** | idem; derivados recalculados |
| Estruturas (elevado, subterrâneo, ponte, túnel, portal) | **3** | mesmo conceito de posição vertical e de estrutura que carrega; seções e regras por modal (estruturas especiais §2.1, §6.5–§6.6) |
| Rede de pedestres | **4 + 1** | rede própria (S04 §7.3); o grafo deriva das calçadas da rede viária + elementos explícitos; usa o mesmo núcleo de grafo e o mesmo cálculo de caminhos |
| Paradas e estações | **3** | um conceito (ponto de serviço + plataformas + acessos); parada de ônibus ≠ estação de BRT ≠ estação profunda de metrô em geometria e regras |
| Grafo operacional multimodal | **3** | um grafo com camadas por modo e arestas de transferência; regras de movimento por rede |
| Linhas e itinerários | **3** | linha = sequência de paradas + caminho numa rede; validação topológica específica (rede viária com sentidos × rede ferroviária com AMVs) |
| Oferta por frequência | **1** | modelo de padrão de serviço (períodos × intervalo) idêntico; GTFS separa serviço por frequência e por horário (`frequencies.txt`, `exact_times`) **[Fato]**, fonte em §19 |
| Capacidade | **3** | unidade comum na oferta (passageiros/h = capacidade do veículo × frequência); capacidade de infraestrutura específica (veículos/h por faixa × trens/h por via) |
| Alocação de demanda | **1** | estratégias por frequência (Spiess e Florian) para todos os modais coletivos; tráfego viário com modelo próprio (S04 §9) |
| Acessibilidade | **1** | mesmo cálculo sobre o grafo multimodal |
| Ciclo de vida do ativo (condição, intervenção) | **3** | modelo comum de condição e intervenção; desgaste, falha e efeito operacional por tipo de ativo |
| "Rede universal" (vias, trilhos e calçadas como um só grafo físico com tipos de aresta) | **5** | apagaria regras reais (AMV, gabarito, sentidos, travessias) e acoplaria a persistência; contraria o catálogo ("ferrovia não pode ser reduzida a uma faixa", tipologias §4.6.8) |
| "Veículo" genérico com subclasses para tudo | **5** | na resolução agregada não há veículo simulado; tipo de veículo é dado de capacidade e velocidade |

### 4.3 Exemplos por modal

| Componente | Ônibus | BRT | VLT | Metrô |
|---|---|---|---|---|
| Rede física | viária | viária (perfil com corredor) | ferroviária (dedicada; depois embutida na via) | ferroviária |
| Estrutura | a da via | a da via; estação no canteiro | superfície; eventual elevado | **subterrâneo**; portais |
| Parada ou estação | parada na calçada | estação no canteiro + travessia | parada com plataforma | estação profunda + acessos na superfície |
| Pedestres | calçada → parada | calçada → travessia → plataforma | calçada → plataforma | calçada → acesso → circulação vertical → plataforma |
| Validação de linha | sentidos, movimentos, retorno | idem, no corredor | continuidade, AMVs, retorno | idem |
| Oferta | frequência por período | idem | idem | idem |
| Regras próprias | velocidade da via; faixa exclusiva | ultrapassagem; prioridade (avançado) | rampa e raio ferroviários; cruzamento em nível | cobertura mínima; envoltória; tempo vertical |

## 5. Rede de pedestres mínima (Pergunta 2)

### 5.1 Quatro grandezas distintas

| Grandeza | Pergunta que responde | Pode enganar se usada sozinha |
|---|---|---|
| **Distância geométrica** | quão perto em linha reta | sim: atravessa barreiras |
| **Conectividade física** | existe caminho pedonal contínuo? | não diz quanto custa |
| **Custo generalizado de deslocamento** | tempo + espera + transferências + esforço (rampa, escada) + tarifa | depende do perfil de quem caminha |
| **Acessibilidade** | quantas oportunidades alcançáveis, por grupo e período | agregada demais esconde quem fica de fora |

### 5.2 Mínimo funcional para o EA [Rec.]

| Elemento | Representação | Origem |
|---|---|---|
| Calçadas ao longo das vias | **derivadas** das bandas `Sidewalk` de cada lado, com continuidade nas junções | rede viária **[Fato]** (bandas, `JunctionPatch`) |
| Travessias em junções | **derivadas** do `Crosswalk` com estado `Ready`; semântica de permissão (pedestre pode cruzar) a acrescentar | `Crosswalk.cs` **[Fato]** + regra nova |
| Travessias no meio da quadra | **explícitas** (o jogador coloca) | novo |
| Caminhos fora da via (praças, passagens) | **explícitos** | novo |
| Ligações lote → calçada | **derivadas** da **referência de frente** de C2 (o trecho da borda do lote que encosta na via) e, depois, dos acessos do layout (S03, K4 da consolidação) | C2 + regra nova |
| Acessos de parada e estação | **explícitos** (parte da entidade parada ou estação) | novo |
| Desníveis e circulação vertical (escadas, rampas, elevadores, passarelas) | **explícitos**, com atributos de acessibilidade | novo |
| Declividade das calçadas | **derivada** do greide da via (`VerticalProfile`) **[Fato]** e do terreno | rede viária + `ITerrain` |
| Barreiras | **derivadas**: via sem calçada (`NoSidewalk`), canteiro ou barreira (`Barrier`), trilho sem travessia | `Crosswalk` + rede ferroviária |
| Atributos de mobilidade reduzida por aresta | **derivados** (declividade, degraus) ou **explícitos** (elevador) | novo |

**Simplificações sem resultado falso [Rec.]:**
- velocidade de caminhada por grupo, como parâmetro de jogo declarado;
- calçada como aresta única por lado (sem largura útil detalhada);
- sem modelo de lotação de calçadas no EA;
- a capacidade de travessias e de acessos de estação fica para a simulação avançada.

**Não admissível:** inferir ligação por proximidade, ou considerar caminho onde não há calçada nem travessia.

### 5.3 Relação com C2 e responsabilidades

| Item | Dono | Observação |
|---|---|---|
| Geometria do lote, `LotId`, referência de frente, terreno (`ITerrain`), índice espacial, `NetworkDelta` | **C2** (S02 e fundação) | a rede de pedestres **consome**; não duplica |
| Calçadas como bandas do perfil | **rede viária** (Engenharia Viária) | geometria; a semântica pedonal é derivada |
| Grafo pedonal, travessias como permissão, ligações, acessibilidade | **S04** | derivado; não persistido, salvo os elementos explícitos |
| Acessos internos do lote ocupado | **S03** (§6.4) | substitui a aproximação pela frente quando existir layout |
| Servidões de passagem | **S02** (§3.6) | ligação pedonal por servidão |

### 5.4 Casos pedidos

| Caso | Como se representa [Rec.] |
|---|---|
| Parada próxima de um lote, sem acesso pedonal válido | distância geométrica pequena; **conectividade física ausente** (sem calçada, sem travessia, barreira). A acessibilidade do lote à parada é "não alcançável a pé" ou "alcançável com desvio de X m"; a interface mostra o caminho real e a barreira que impede o direto |
| Estação de metrô com acesso em superfície | entidade estação = plataformas (em profundidade) + **acessos** (pontos na superfície, cada um com ligação explícita à calçada ou praça e um tipo de circulação vertical); o tempo de acesso = caminhada até o acesso + tempo vertical |
| Pessoas com mobilidade reduzida | perfil de caminhada por grupo (velocidade, aceita escada?, declividade máxima); as arestas com degrau sem alternativa ficam fora do grafo desse grupo; a acessibilidade é calculada **por grupo** |
| Destino próximo mas inacessível | decomposição exibida: "120 m em linha reta; 1,4 km a pé, porque não há travessia na avenida; sem rota sem degraus" |

## 6. Mínimo funcional do metrô (Pergunta 3)

### 6.1 Eixo e parâmetros × geometria e volume explícitos

| Aspecto | Eixo + parâmetros basta | Precisa de geometria ou volume explícito |
|---|---|---|
| Alinhamento | sim: o mesmo núcleo (`Alignment` + greide) | — |
| Profundidade | sim: greide de projeto **relativo** ao terreno natural (cobertura = terreno − topo do túnel) | — |
| Seção do túnel | parâmetro por tipo (do pacote) | — |
| **Interferências** (outra linha, fundação, garagem subterrânea da Fase 4, túnel rodoviário) | — | **envoltória** simples (tubo ao longo do eixo; caixa da estação) para detectar conflito; sem escavação volumétrica |
| Portais | ponto de transição + rampa | geometria do portal na superfície (ocupa área, interage com vias e lotes) |
| Estação | modelo parametrizado (comprimento da plataforma, profundidade, número de acessos) | **caixa** da estação (envoltória) e **acessos** posicionados na superfície |
| Acessos | — | posição na superfície (calçada, praça ou lote) com ligação pedonal explícita |
| Geotecnia, lençol, ventilação, evacuação | não no EA (estruturas §6.6, avançado) | — |

**[Interp.]** O mínimo coerente é **eixo em profundidade + envoltórias simples + estações com acessos**. Uma "linha desenhada abaixo do terreno" sem envoltória nem acessos não atende: não detecta conflitos nem liga à cidade.

### 6.2 Construção, edição e remoção

- **Desenhar em planta com perfil de profundidade.** A ferramenta mostra a cobertura e os conflitos na prévia, no mesmo padrão de prévia e confirmação do editor viário.
- **Inserir estação num ponto da linha e posicionar os acessos.** Um acesso em lote exige a relação com o S02 e o S03 (uso do lote ou servidão).
- **Remover:**
  - um trecho com linha em operação é **recusado ou diagnosticado**, com as linhas afetadas mostradas, nunca apagadas;
  - uma estação removida suspende as linhas que a atendem, com diagnóstico.
- **Validação ao alterar o terreno** (edição de relevo; terreno real na Fase 3.5): pelo selo de dependências (C2 §5.5). Cobertura insuficiente → estado "inválido com diagnóstico", nunca correção silenciosa.

### 6.3 Subterrâneo, elevado e superfície (avaliação separada)

| Variante | Situação | Dependências | Observação |
|---|---|---|---|
| **Subterrâneo** | **[Decisão do usuário]** requisito | `ITerrain`, revisão do ADR 0002, posição vertical e estruturas, envoltória, estações profundas | caminho crítico |
| Elevado | possibilidade a avaliar | camada de estruturas compartilhada com viadutos rodoviários (estruturas especiais §3 e §5); apoios no solo interagem com vias e lotes | custo incremental moderado **se** a camada de estruturas existir [Hip.] |
| Superfície | possibilidade a avaliar | rede ferroviária do VLT; passagens em nível ou desnível com vias | custo incremental baixo sobre o VLT [Hip.] |

### 6.4 Dependências reais e efeito no caminho crítico

| Fundação | Por que o metrô precisa | Onde está hoje | Precisa antecipar? |
|---|---|---|---|
| `ITerrain` + `FlatTerrain` | cobertura = terreno − túnel | U07.0, dentro da sequência de C2 **[Fato]** | **não**: já vem cedo |
| **Revisão do ADR 0002** (terreno natural × greide de projeto) | a profundidade do túnel é greide de projeto; sem a distinção, o ADR 0002 manda "calcular o perfil a partir do terreno", o que não serve para túnel | condição do ADR 0008, sem data **[Fato]** | **sim, como decisão documental** antes das estruturas |
| Posição vertical e estruturas (camada) | túnel, portal, elevado, ponte | diluída no U07 ("conforme os marcos") **[Fato]** | **sim: precisa de marco próprio** antes do metrô; é compartilhada com pontes e viadutos rodoviários |
| Remover a suposição de chão = 0 em conexões e guias | túneis, portais e acessos em cotas diferentes | `RoadConnections`, `AlignmentGuides` **[Fato]** | junto do U07.0 ou do marco de estruturas |
| Envoltória subterrânea e conflitos | interferências | não existe | junto do metrô |
| Rede ferroviária | trilhos e AMVs | não existe; sem marco | antes do metrô (o VLT também precisa) |
| Rede de pedestres e acessos | estação útil | não existe | antes da operação do metrô |
| Terreno real (`HeightfieldTerrain`, Fase 3.5) | validação final em relevo real | Fase 3.5 **[Fato]** | **não**: o desenvolvimento usa `FlatTerrain` e `ProceduralTerrain`; a Fase 3.5 revalida pelo selo |

**Alternativas para o caminho crítico:**

| Alternativa | O que muda | Custo e risco |
|---|---|---|
| **A** · desenvolver o metrô sobre `ITerrain` plano e procedural; revalidar na Fase 3.5 **[Rec.]** | marco de estruturas antes do metrô; revisão do ADR 0002 antes desse marco | não antecipa a Fase 3.5; risco: casos de relevo real não vistos antes (mitigar com o terreno procedural do U07.1) |
| B · esperar a Fase 3.5 para começar o metrô | nada antecipado | o metrô entra tarde, com o EA no caminho crítico da Fase 3.5 e do metrô em série |
| C · antecipar todo o U07 (relevo, cortes, aterros, contenções) | o U07 inteiro antes do metrô | trabalho que o metrô não exige (cortes, aterros, contenções são Fase 3.5+, roadmap Marco 1, item 7) |

## 7. Caminho crítico e dependências (Pergunta 4)

### 7.1 Grafo de dependências

```mermaid
flowchart LR
  D0[Revisão do ADR 0002<br/>terreno × greide]:::doc --> E[Marco de estruturas<br/>posição vertical, elevado, subterrâneo]
  D5[D-05 · modelo temporal]:::doc --> U10[Demanda por períodos · U10]
  DP[ADR de persistência de mobilidade]:::doc --> PS[Persistência de redes e oferta]
  DA[ADR de idade e condição]:::doc --> CV[Ciclo de vida de ativos]
  T[U07.0 ITerrain]:::c2 --> E
  C2[C2 · lotes, frentes, NetworkDelta, índice]:::c2 --> PED
  T --> PED[Rede de pedestres]
  U091[U09.1 grafo multimodal]:::impl --> PED
  PED --> STOP[Paradas e estações]
  STOP --> BUS[Ônibus e BRT]
  U091 --> BUS
  RF[Rede ferroviária]:::impl --> VLT[VLT dedicado]
  U05[Junções U05]:::ex --> VLTS[VLT em rua compartilhada]
  VLT --> VLTS
  E --> MET[Metrô]
  RF --> MET
  STOP --> MET
  BUS --> OF[Oferta por frequência · serviço típico]
  OF --> AC[Acessibilidade U09.3]
  OF --> U10
  PS --> BUS
  PS --> RF
  CV --> U10
  F35[Fase 3.5 terreno real]:::ex -.revalida.-> MET
  classDef doc fill:#ffd,stroke:#cc3
  classDef c2 fill:#def,stroke:#36c
  classDef impl fill:#fed,stroke:#c63
  classDef ex fill:#dfe,stroke:#393
```

### 7.2 Classificação das dependências

| Item | Tipo | Precisa estar | Pode evoluir em paralelo com | Simplificação temporária | Adiar gera retrabalho? |
|---|---|---|---|---|---|
| Revisão do ADR 0002 | **documental** | decidida antes do marco de estruturas | C2 (exceto U07.0, que depende da nota do greide) | — | **sim** (estruturas sem semântica vertical) |
| D-05 | **documental + produto** | antes do U10; situação formal antes do U09 (consolidação §5.1) | grafo, pedestres, estruturas | serviço típico (§9) | não, se o serviço típico seguir o esquema de períodos |
| ADR de persistência de mobilidade | **documental + arquitetural** | antes da primeira entidade de mobilidade persistida (paradas ou linhas) | grafo e pedestres derivados | — | **sim** (formato) |
| ADR de idade e condição | **documental** | antes da primeira dinâmica de desgaste | tudo | identidade de ativos sem condição | não, se a identidade dos ativos existir |
| `ITerrain` (U07.0) | **implementação** | antes de pedestres (declividade) e estruturas | U08.1 | `FlatTerrain` | — |
| Marco de estruturas | **arquitetural + implementação** | antes do metrô e de elevados | rede ferroviária, ônibus | sem cortes, aterros nem contenções | **sim** para o metrô |
| Rede de pedestres | **implementação** | antes de paradas úteis e da acessibilidade | rede ferroviária | §5.2 | **sim** (a acessibilidade calibrada sem ela seria falsa) |
| Grafo multimodal (U09.1) | **arquitetural** | antes de pedestres e de linhas | C2 | sem demanda | **sim**, se nascer só viário (relatório 02 §8) |
| Rede ferroviária | **implementação** | antes do VLT e do metrô | ônibus, pedestres | AMV como nó | — |
| Ônibus e BRT | **implementação** | depois de paradas e do grafo | rede ferroviária | serviço típico | — |
| VLT compartilhado | **implementação** + **[Pend.]** produto | depois do VLT dedicado e de junções mistas | metrô | — | — |
| Oferta e frequência | **arquitetural** | antes da acessibilidade com transporte coletivo | — | um período | não, com o esquema de períodos |
| Demanda agregada (U10) | **implementação** | depois de D-05 e dos publicadores de atividades (M4) | — | — | — |
| Sistemas 02, 03, 06, 07, 09, 13 | **contratos** | ver §11 | — | — | — |

**Distinções pedidas:**
- **Ordem de investigação:** documentos → contratos → protótipos.
- **Ordem de implementação:** §15.
- **Dependência técnica obrigatória:** setas do grafo da §7.1.

Não são a mesma coisa: por exemplo, a rede ferroviária não depende tecnicamente do ônibus, mas pode vir depois por prioridade.

### 7.3 O ciclo de vida exige fundamento desde o início?

**[Interp.] Sim, mas só o fundamento:**
- **Identidade estável de cada ativo físico.** Vias e nós já têm. Trechos ferroviários, estruturas, paradas, estações, travessias explícitas e acessos precisam nascer com identidade e linhagem.
- **Separação** entre:
  - **condição física** (do ativo);
  - **estado operacional** (aberto, restrito, interditado), que o S04 aplica;
  - **confiabilidade do serviço** (da oferta);
  - **necessidade de manutenção** (diagnóstico).
- **Intervenção como obra** (S05), que gera restrição operacional (matriz I-046) e custo (orçamento).
- **Propagação:** a condição de uma estrutura afeta o trecho que ela carrega (ponte → via ou trilho), e a do trecho afeta as linhas que o usam. Esse grafo de "quem carrega quem" já está nas relações físicas propostas (estrutura → rede → linha).

**O que pode vir depois sem reconstrução:**
- curvas de desgaste;
- probabilidade de falha;
- custos;
- manutenção preventiva, corretiva, modernização e substituição como tipos de intervenção.

**Informação ao jogador:**
- mapa de condição por ativo;
- efeito operacional ("velocidade reduzida no trecho X por desgaste");
- consequência social ("−N empregos acessíveis em 45 min no bairro Y");
- custo de intervir agora × adiar, como estimativa declarada.

## 8. Persistência e compatibilidade (Pergunta 5)

### 8.1 O que persistir

| Entidade | Persistida? | Identidade estável? | Observação |
|---|---|---|---|
| Rede viária (vias, nós, anéis, greide) | sim (`NETW` = carga UWR) | sim | inalterada |
| Rede ferroviária (trechos, nós, AMVs com movimentos, greide, embutimento na via) | **sim** | **sim** (contador próprio) | o embutimento referencia `roadId` + intervalo + linhagem |
| Posição vertical e estruturas | **sim**, como atributos dos trechos que carregam + entidades de estrutura (ponte, túnel, portal) | **sim** (ativo de ciclo de vida) | — |
| Elementos pedonais explícitos (caminhos, travessias no meio da quadra, passarelas, circulação vertical) | **sim** | **sim** | as calçadas derivadas **não** |
| Paradas e estações (plataformas, acessos, modelo, referência à rede) | **sim** | **sim** | referência à via ou trilho pelo ID + linhagem |
| Linhas e itinerários | **sim** | **sim** | sequência de `StopId` + caminho (por IDs) |
| Padrões de serviço (períodos, intervalo, tipo de veículo) | **sim** | por linha | separado do físico |
| Estado de linha (ativa, suspensa com motivo) | **sim** | — | **nunca apagar**: lição do Citystate 1.1 |
| Condição de ativos | **depois** (ADR de idade) | — | não reservar campos agora (D-04b) |
| Grafo pedonal, grafo operacional, alocação, acessibilidade, filas | **não** (derivados) | — | recalculados na abertura, como as avaliações de lote (ADR 0008 §7) |

### 8.2 Seções: agrupar ou dividir?

| Opção | Prós | Contras |
|---|---|---|
| Tudo na rede viária (UWR7) | um só leitor | acopla domínios; contraria o ADR 0008 ("não acoplar a versão da rede à versão de cada domínio") |
| Uma seção `MOBL` única | simples | mistura físico com oferta; uma mudança de esquema de linhas força a versão das redes |
| **Seções por dono e ritmo de mudança [Rec.]** | cada uma versiona sozinha (ADR 0008 §9) | mais entradas na tabela |

**Seções propostas (nomes ilustrativos, a decidir no ADR):**
- `RAIL`: rede ferroviária;
- `STRC`: estruturas;
- `PEDX`: elementos pedonais explícitos;
- `STOP`: paradas e estações;
- `SERV`: linhas e serviços.

Os nomes dos campos seguem o ADR 0009.

### 8.3 Contêiner e compatibilidade

- **[Fato]** O `UWS1` v1 aceita exatamente `NETW`, `TERR` e `LOTS`, recusa o desconhecido e não tem seções opcionais (ADR 0008 §1 e §3).
- **[Rec.]** Um ADR próprio de **persistência de mobilidade** define a **versão 2 do contêiner**. **Não** é emenda ao ADR 0008, que já prevê "versão nova do contêiner".
- **Duas opções a decidir nesse ADR:**
  - **(a)** todas as seções obrigatórias, gravadas vazias quando não há transporte coletivo. Segue o espírito do P1 e do `LOTS` com `lotCount = 0`: "ausência" só existe em arquivos antigos, o que torna a validação simples;
  - **(b)** classificação de seções obrigatórias e opcionais. É mais flexível, mas exige definir o que é "ignorável" sem perder dados.
  
  **[Rec.] (a)**, com a mesma lógica do ADR 0008.

**Abertura de arquivos antigos [Rec.]:**

| Arquivo | Abertura | Ao salvar |
|---|---|---|
| UWR1–UWR6 | como no ADR 0008: terreno plano, sem lotes **e sem redes de mobilidade** | contêiner v2 com seções vazias |
| `UWS1` v1 | rede + terreno + lotes; mobilidade vazia | contêiner v2 |
| contêiner v2 | tudo | idem |

**Regras:**
- O arquivo antigo nunca é alterado na leitura (ADR 0008 §10.1).
- A migração só ocorre ao salvar e não muda o que já existia: equivalência semântica obrigatória das seções antigas.
- Um arquivo **mais novo** que o leitor (versão desconhecida) é **recusado** com mensagem, nunca aberto parcialmente.

**Validação na leitura:**
- **Integridade** (referência a ID inexistente, ordem, limites): **recusa do arquivo**, sem estado parcial.
- **Semântica** (linha interrompida, estação sem acesso): não ocorre em save consistente, porque as edições que quebram linhas são recusadas ou marcam a linha como suspensa. Se ocorrer por mudança de versão do algoritmo, a linha abre **suspensa com diagnóstico**.

**Testes:**
- ida e volta byte a byte;
- derivados recalculados iguais;
- arquivos antigos abrindo;
- arquivo mais novo recusado;
- abrir e salvar sem mudança = mesmos bytes;
- invariantes de referência entre seções.

**[Interp.] É necessário um ADR específico.** A fronteira:
- **persistência territorial** (ADR 0008): o que existe no chão e quem é dono do território;
- **persistência de mobilidade**: redes guiadas, elementos pedonais, estruturas de transporte, paradas e estações, oferta.

As estruturas compartilhadas com vias (pontes rodoviárias) podem justificar que `STRC` seja território ou rede, e não mobilidade. **[Pend.]**

## 9. Temporalidade e D-05

**Cruzamento:**
- **D-05** (modelo temporal) e **R-12** (ciclo semanal × passo de 1 minuto, prioridade alta) continuam abertos **[Fato]**.
- **D-03** (consolidador da população presente) também **[Fato]**, e o transporte coletivo o alimenta: viagens realizadas → presença por intervalo (matriz I-045).

**Frequência típica antes de D-05 [Interp.]:**
- **Viável se:**
  - **(1)** o padrão de serviço já tiver a forma "lista de períodos × intervalo", com **um** período "típico";
  - **(2)** a interface rotular "serviço típico";
  - **(3)** a acessibilidade com transporte coletivo for rotulada "em serviço típico", sem afirmar horário;
  - **(4)** nenhum cálculo depender de haver um único período.
- **Limite técnico:** a espera = f(intervalo) supõe chegadas aleatórias de passageiros. As próprias fontes do modelo de Spiess e Florian dizem que, com frequências baixas e serviço confiável, **o horário passa a importar** (§19). O serviço típico é aceitável para frequências altas; para linhas pouco frequentes, a espera fica imprecisa, e isso deve aparecer como limitação.

**O que precisa estar resolvido antes do EA** (oferta por período exige D-05):
- dia típico por tipo de dia (úteis, sábados, domingos, feriados);
- frequência por período;
- espera e transferência por período;
- janelas de escolas, saúde, trabalho e comércio (dependem do M4, com publicadores não identificados para escolas e saúde);
- cadência dos cálculos × relógio (R-12).

**O que pode vir depois:**
- sazonalidade e eventos;
- horários exatos (*timetable*);
- recorrência mensal com concentração (sem converter em média diária, consolidação R4).

**`SimulationClock`** continua sendo só o relógio do HUD **[Fato]**. Não é arquitetura temporal.

## 10. Capacidade, demanda e acessibilidade

### 10.1 Unidades (não misturar)

| Grandeza | Unidade | Onde |
|---|---|---|
| Demanda de pessoas | viagens-pessoa por período, por propósito e grupo | demanda (U10) |
| Demanda de mercadorias | entregas ou toneladas por período | demanda (classe mercadorias) |
| Capacidade de serviço (oferta) | passageiros/h = capacidade do veículo × veículos/h | oferta |
| Capacidade de infraestrutura viária | veículos/h por faixa (UEV para a carga compartilhada) | via |
| Capacidade de infraestrutura ferroviária | trens/h por via (cabeceira de bloqueio) | via férrea (avançado) |
| Capacidade de estação, plataforma e acesso | passageiros/h | estação (avançado) |
| Capacidade de travessia e calçada | pedestres/h | rede pedonal (avançado) |

Infraestrutura, serviço e demanda são três coisas diferentes. Um corredor de ônibus pode ter capacidade de infraestrutura sobrando e capacidade de serviço esgotada.

### 10.2 Resultados de viagem (distinção obrigatória)

| Resultado | Causa | Dono da causa | Consequência de governança |
|---|---|---|---|
| Realizada | — | — | — |
| Possível, não escolhida | outra alternativa mais barata | escolha modal (S04) | nenhuma falha; mostra preferência |
| Inviável por conectividade | não há caminho (pedonal ou de rede) | rede física | construir ligação |
| Inviável por falta de oferta | não há serviço que ligue, ou não no período | oferta (política) | criar ou ajustar linha |
| Inviável por capacidade | serviço lotado | oferta | aumentar frequência ou capacidade |
| Inviável por custo ou tempo | acima do limite aceitável do grupo | custo generalizado | tarifa, velocidade, localização |
| Destino inacessível | combinação das anteriores para todos os modos | — | diagnóstico por grupo e bairro |

**[Rec.]** Validada a proposta de demanda não atendida **explícita e classificada**. O S04 §4.3 e §10 a exigem; sem classificação, o jogador não sabe se o remédio é obra, linha, frequência ou tarifa.

### 10.3 Acessibilidade

- **[Externa]** Geurs e van Wee (2004) distinguem quatro componentes da acessibilidade: uso do solo, transporte, temporal e individual. Eles mostram que medidas simples são mais comunicáveis, mas teoricamente fracas, e que as desagregadas são mais corretas, porém mais difíceis de interpretar (§19).
- **[Rec.]** Seguir os quatro componentes:
  - **oportunidades** por categoria: trabalho, educação, saúde, comércio, serviços públicos;
  - **por modo:** a pé, automóvel, transporte coletivo (+ a pé);
  - **por período** (depois de D-05; antes, serviço típico);
  - **por grupo**, incluindo idosos, sem automóvel e mobilidade reduzida.
- Mostrar a **distribuição**, não só a média: bairros e grupos no pior quintil.
- **Explicação:** decompor (acesso a pé, espera, viagem, transferência, barreira) e apontar a causa dominante.
- **Envelhecimento da população:** a composição dos grupos muda (Demografia), e a acessibilidade por grupo mostra o desajuste sem o S04 decidir nada (consolidação §8).

## 11. Responsabilidades entre sistemas

| Informação | Dono | Consumidores | Contrato necessário |
|---|---|---|---|
| Geometria de lote, frentes, servidões, desapropriação, restrições territoriais | **S02** | S03, S04 | frente (K2); servidão pedonal; acessos de estação em lote |
| Implantação, acessos internos, terminais e pátios como uso de lote | **S03** | S04 | acessos (K4) |
| Redes de transporte (físico operacional), grafo, oferta, demanda, alocação, acessibilidade | **S04** | Economia, 07, 13, interface | K3, K7; oferta; resultados de viagem |
| Operadores, concessões, energia de tração, falhas e manutenção operacional | **S06** (§3.2, §6.3; matriz 122) | S04 | indisponibilidade e restrição; custo de operação |
| Obras de implantação e intervenções de manutenção | **S05** | S04 | interdição e capacidade temporária (I-046) |
| Ruído, emissões, impacto de obra e de operação | **S07** | governança | fluxos e emissão na fonte (I-044) |
| Direito de passagem, operadores como agentes, regulação | **S09** | S04, governança | — (antes do U10, nada) |
| Grupos populacionais, células, conexões externas | **Demografia, Território, S13** | S04 | K5; segmentos |
| Horários e janelas de atividade | **donos das atividades** (Economia, serviços; escolas e saúde **sem dono identificado**) | S04 | vocabulário comum (consolidação §5.2) |
| **Condição física dos ativos de mobilidade** (via, trilho, estrutura, parada, estação) | **[Pend.]** S04 ou S06 (a proposta de ADR de idade deixa aberto para o pavimento) | S04 (efeito operacional), orçamento | ativo + condição + intervenção |
| Custos, orçamento e prioridades | **Economia e Fiscal** | todos | custo de intervenção e de operação |

**[Interp.]** O ciclo de vida não pertence ao S04. O S04 aplica as **consequências operacionais**:
- velocidade;
- capacidade;
- interdição;
- confiabilidade.

A condição é do dono do ativo, a intervenção é do S05 e o custo é da Economia.

## 12. Estimativas revisadas e sobreposições

### 12.1 O que mudou e por quê

| Bloco anterior (relatório 02) | Problema | Revisão |
|---|---|---|
| Rede de pedestres 80–140 h | **subdimensionada**: tratada como acessório; não incluía circulação vertical, mobilidade reduzida, ligações nem travessias como permissão | 160–300 h **menos** 20–50 h que C2 já entrega (`ITerrain`, índice, frente, `NetworkDelta`) → **140–250 h** incrementais |
| Estruturas 150–300 h | **sobreposta**: parte é estrutura rodoviária que o U07 faria de qualquer modo | separar: núcleo de estruturas compartilhado (**marco de estruturas**, 150–300 h, **não** atribuível só ao transporte) + extras ferroviários e metrô (abaixo) |
| Alocação 120–200 h | **sobreposta** ao U10 | só o incremento do transporte coletivo (estratégias por frequência, transferências, resultados classificados): 100–180 h |
| Interface 150–250 h | **sobreposta** às ferramentas de cada bloco | ferramentas dentro de cada bloco; aqui só mapas e explicação de acessibilidade e linhas: 100–180 h |
| U09/U10 425–710 h somados | contam grafo e demanda que existiriam sem transporte coletivo | **não somar**; só o incremento multimodal |

### 12.2 Estimativa incremental do transporte coletivo e da rede de pedestres [Hip.]

| Bloco | Pesquisa e arquitetura | Implementação | Validação e integração | Documentação | Total |
|---|---|---|---|---|---|
| Rede de pedestres (incremento) | 15–25 | 90–160 | 30–55 | 5–10 | 140–250 |
| Paradas e estações (entidade comum) | 10–20 | 60–110 | 25–40 | 5–10 | 100–180 |
| Linhas, serviços, validação topológica, linhagem | 15–25 | 70–120 | 25–45 | 5–10 | 115–200 |
| BRT | 5–10 | 25–50 | 10–15 | 0–5 | 40–80 |
| Rede ferroviária | 20–30 | 90–150 | 30–55 | 10–15 | 150–250 |
| VLT dedicado (sobre a rede ferroviária) | 5–10 | 20–40 | 10–20 | 0–5 | 35–75 |
| VLT compartilhado e junção mista **[Pend.]** | 15–25 | 50–100 | 25–45 | 5–10 | 95–180 |
| Metrô: envoltória, estações profundas, acessos, portais | 15–30 | 70–130 | 25–50 | 5–10 | 115–220 |
| Extras ferroviários e de túnel sobre o marco de estruturas | 10–15 | 30–60 | 10–20 | 0–5 | 50–100 |
| Alocação de transporte coletivo e resultados de viagem (incremento sobre o U10) | 15–25 | 55–100 | 25–45 | 5–10 | 100–180 |
| Mapas e explicação (acessibilidade, linhas, condição) | 10–15 | 60–110 | 25–45 | 5–10 | 100–180 |
| ADR e implementação da persistência de mobilidade (contêiner v2) | 15–25 | 40–70 | 20–35 | 5–10 | 80–140 |
| Fundamento de ciclo de vida (identidade de ativos, estado operacional) | 10–15 | 20–40 | 10–20 | 5–10 | 45–85 |
| **Total incremental** | | | | | **≈ 1.165–2.120** |

**Fora desse total** (pertencem a outros planos):
- C2 (190–300 h);
- U07.0;
- **marco de estruturas** (150–300 h, compartilhado com vias);
- revisão do ADR 0002;
- U09.1 e U09.3;
- U10 (demanda);
- D-05;
- dinâmica de desgaste e manutenção (depois do ADR de idade).

**Premissas que podem alterar muito o esforço:**
1. VLT compartilhado no EA (+95–180 h ou zero).
2. Elevado e superfície do metrô.
3. Escopo de mobilidade reduzida.
4. Fidelidade das estações profundas.
5. Desempenho das matrizes multimodais com períodos (pode exigir otimização não prevista).
6. Revisão do ADR 0002, que pode mudar contratos de altura.
7. Interface, a parte mais incerta para um projeto sem designer dedicado. **[Limitação]**: não há dado de produtividade medido.

## 13. Alternativas arquiteturais consideradas

| Alternativa | Resultado |
|---|---|
| Rede física universal com tipos de aresta | descartada (§4.2, categoria 5) |
| Trilho como elemento de perfil da via | descartada (catálogo; relatório 02 §8) |
| Pilha separada por modal (ônibus, VLT e metrô com modelos próprios) | descartada: duplica oferta, alocação e acessibilidade |
| Agentes individuais para passageiros e veículos | descartada como fundamento: resolução e custo (Modelo de Produto §3.3); útil só para explicação seletiva |
| Operação por horários (*timetable*) no EA | adiada: exige D-05 completo e edição de horários; a frequência por período cobre a operação básica |
| **Redes físicas próprias + camadas comuns (estruturas, estações, pedestres, grafo, oferta, alocação, acessibilidade)** | **recomendada** |
| Persistência em UWR7 / seção única / seções por dono | seções por dono (§8.2) |

## 14. Riscos e consequências

| Risco | Efeito | Mitigação |
|---|---|---|
| Revisão do ADR 0002 atrasar | estruturas e metrô sem semântica vertical | tratar como decisão documental prioritária |
| Suposição de chão = 0 no código | conexões erradas com relevo, túneis e elevados | eliminar no U07.0 ou no marco de estruturas, com testes |
| O U09.1 nascer só viário | retrabalho do grafo e da alocação | exigir camadas de modo e transferência na primeira versão |
| Rede de pedestres simplificada demais | acessibilidade falsa | mínimo da §5.2; proibir a proximidade como prova |
| Desempenho multimodal com períodos | recálculo lento | medir no U09.3; incremental pelo `NetworkDelta` e pelos deltas próprios de cada rede |
| Persistência sem ADR | formato improvisado | ADR antes da primeira entidade persistida |
| Ciclo de vida virar barra de condição | decisões sem consequência | fundamento da §7.3; efeitos operacionais e sociais explícitos |
| Estimativa | ±50% plausível | revisar por marco com medição |
| Interface | o transporte coletivo exige muitas telas novas | priorizar a explicação da acessibilidade |

**Contrato de invalidação:**
- O `NetworkDelta` viário **não** é universal.
- **[Rec.]** Cada rede publica o **seu** delta com o mesmo **padrão** (elementos tocados, linhagem, região suja), para que consumidores como lotes, estações e linhas tenham um mecanismo uniforme.
- Comum é o padrão; os conteúdos são específicos.

## 15. Sequência progressiva recomendada (implementação, não dependência)

| Etapa | Conteúdo | Pré-requisitos | Jogável ao final |
|---|---|---|---|
| 0 · Documental | revisão do ADR 0002; posição sobre D-05 (consolidação §5.1); ADR de persistência de mobilidade; tipologia de metrô no catálogo; ADR de idade e condição (proposta existente); revisão do S04 §19 | decisões do usuário | — |
| 1 · Fundação territorial | C2 (U07.0, U08.x) | etapa 0 parcial (nota do greide) | lotes |
| 2 · Grafo e pedestres | U09.1 multimodal (viário + pedonal derivado); rede de pedestres mínima; acessibilidade estática a pé e de automóvel (U09.3) | 1 | "quem chega a pé e de carro" |
| 3 · Ônibus e BRT | paradas; linhas; serviço típico; persistência (contêiner v2); acessibilidade com transporte coletivo | 2; ADR de persistência | primeira rede de ônibus útil |
| 4 · Rede ferroviária e VLT dedicado | rede ferroviária; VLT em corredor | 2 (paralela à 3) | VLT |
| 5 · Estruturas e metrô | marco de estruturas (compartilhado); metrô com estações e acessos | revisão do ADR 0002; U07.0; 4 | metrô |
| 6 · Tempo e demanda | D-05 → períodos; U10; resultados de viagem; capacidade | D-05; M4 | operação por período, lotação agregada |
| 7 · Ciclo de vida (primeira versão) | condição, efeito operacional, intervenção como obra | ADR de idade; 3–5 | dilema expandir × conservar |
| 8 · Aprofundamento | VLT compartilhado **[Pend.]**; elevado e superfície do metrô **[Pend.]**; simulação avançada | — | — |

**Paralelismos possíveis:**
- 3 ∥ 4;
- marco de estruturas ∥ trabalho da Fase 3.5;
- a etapa 7 pode começar pelo fundamento (identidade de ativos) ainda nas etapas 3–5.

## 16. Decisões já tomadas pelo usuário

1. Identidade: simulador de governança e evolução da vida urbana; quatro pilares.
2. Transporte coletivo obrigatório no EA: ônibus, VLT e metrô; existência e operação básica no EA; simulação avançada progressiva.
3. BRT como modalidade do ônibus.
4. Trem urbano não incluído automaticamente.
5. Metrô subterrâneo é requisito; elevado e superfície a avaliar.
6. A mobilidade envelhece e exige manutenção (tempo × dinheiro × manutenção).
7. A qualidade e as fundações têm prioridade sobre a data do EA.
8. ADR 0008 aceito com condição, sem autorizar implementação.
9. ADR 0009: código em inglês. A renomeação de `Trecho` espera a consolidação do M4.5.

## 17. Decisões ainda pendentes

| # | Decisão | Bloqueia |
|---|---|---|
| 1 | Revisão do ADR 0002 (terreno natural × greide de projeto) | U07.0 (nota), marco de estruturas, metrô |
| 2 | Situação de D-05 (resolver antes do U09 ou revisar a exigência) e o modelo temporal | U09 (formal), U10, oferta por período |
| 3 | ADR de persistência de mobilidade: contêiner v2; seções obrigatórias vazias × opcionais; `STRC` em território ou mobilidade | primeira entidade persistida |
| 4 | Dono da condição física dos ativos de mobilidade (S04 × S06) | ciclo de vida |
| 5 | VLT em rua compartilhada no EA | escopo e estimativa |
| 6 | Elevado e superfície do metrô no EA | escopo |
| 7 | Trem urbano | escopo |
| 8 | Marco de estruturas próprio no plano operacional | caminho crítico do metrô |
| 9 | Publicadores de horários de escolas e saúde (M4) | U10 |
| 10 | Dono formal da partição em células (Território) | U09.3 |
| 11 | Perfis de mobilidade reduzida a suportar no EA | pedestres, acessibilidade |
| 12 | M1–M10 (nenhuma aprovada) | — |
| 13–16 | Envelhecimento da mobilidade no EA; registro da "cidade que envelhece"; fundamento comum de ciclo de vida; divergência de fase S06 × S01 × S04 | ver [Anexo A](03-anexo-a-ciclo-de-vida.md), §A.5 |

## 18. Recomendações para a próxima rodada

1. Decidir os itens 1, 2 e 3 da §17: são os que mudam a ordem dos marcos.
2. Autorizar uma investigação curta do **marco de estruturas**:
   - escopo compartilhado com pontes e viadutos rodoviários;
   - remoção da suposição de chão = 0 em `RoadConnections` e `AlignmentGuides`;
   - envoltória subterrânea mínima.
3. Preparar a **proposta de ADR de persistência de mobilidade** (contêiner v2), para revisão.
4. Decidir se a consolidação ganha uma revisão 4 com as conclusões deste relatório que forem aceitas.
5. Protótipo de medição (quando autorizado): grafo multimodal com pedestres em uma cena média, para medir o custo das matrizes antes de fixar os períodos.

## 19. Fontes e documentos consultados

**Do projeto** (em `C:/dev/urbanworks/desenvolvimento`, salvo indicação):
- `docs/02-modelo-de-produto.md` §2.3, §3.3, §5, §10.2
- `docs/00-plano-estrategico.md` (linha 24, §4, §5.8, §8)
- `docs/roadmap-de-desenvolvimento.md` §2.1, §5.0, Marcos 1 e 2, Fase 3.5
- `docs/plano-operacional-de-desenvolvimento.md` (U01–U11)
- `docs/sistemas/04-mobilidade-e-transporte.md` §3, §4.4, §7.2, §7.3, §10, §16, §17, §19, §21
- sistemas 02 (§3.5, §3.6, §11.4, questão 10), 03 (§6.4, §7.4, §11), 05 (linha 639), 06 (§3.2, §6.3, §7, §8), 07 (linhas 293 e 577), 09 (§4.8, §15.4), 13 (§3.3, §5, linha 1040)
- `docs/referencias/matriz-de-propriedade-de-dados.md` (linhas 59, 61, 122, 332), `matriz-de-integracao.md` (I-004, I-044 a I-046), `revisao-integrada-dos-sistemas.md` (D-03, D-05, R-12)
- `docs/produto/infraestrutura/00-catalogo-mestre-infraestrutura.md` (INF-06, §8.3, §8.4, §17), `01-tipologias-e-referencias.md` §4.6, `04-estruturas-especiais.md` §2, §3, §5, §6
- `docs/decisoes/0002-terreno-real.md`, `0003`, `0008-persistencia-territorial.md`, `0009-idioma-do-codigo.md`
- `docs/propostas/c2-fundacao-territorial/00-relatorio-consolidado.md` §5, §10, §11; `adr-proposta-idade-condicao-manutencao.md`
- `docs/propostas/sistema-04-mobilidade/00`, `01` (revisão 3) e `02`
- `docs/produto/visao-do-jogo.md`: **só em `origin/main`**, lido por `git show`

**Anexo:** [Anexo A: ciclo de vida, Sistema 01, "cidade que envelhece" e escopo do EA](03-anexo-a-ciclo-de-vida.md).

**Código:**
- `Assets/Urbanworks/Domain/`: `Alignment.cs`, `Crosswalk.cs`, `JunctionPatch.cs`, `RoadSection.cs`, `RoadFootprint.cs`, `Roundabout.cs`, `ProfileTransition.cs`
- `Assets/Urbanworks/Application/`: `NetworkSnapshot.cs`, `RoadConnections.cs`, `AlignmentGuides.cs`, `SegmentTopology.cs`, `SimulationClock.cs`
- `packs/usa/roads.json`

**Externas** (o que cada uma sustenta):
- Spiess, H.; Florian, M. (1989). "Optimal strategies: A new assignment model for transit networks". *Transportation Research B* 23(2):83–102 ([registro](https://ideas.repec.org/a/eee/transb/v23y1989i2p83-102.html)). Sustenta: alocação por estratégias, com espera dependente da frequência combinada. A limitação com baixa frequência vem de fontes secundárias da mesma busca. Texto completo **não lido**.
- Cominetti, R.; Correa, J. (2001), extensão com congestionamento ([PDF](https://www.dii.uchile.cl/~jcorrea/papers/Journals/CC2001.pdf)). Sustenta: a capacidade pode entrar no modelo. **Não lido integralmente.**
- Geurs, K.; van Wee, B. (2004). "Accessibility evaluation of land-use and transport strategies". *Journal of Transport Geography* 12:127–140 ([registro TU Delft](https://repository.tudelft.nl/record/uuid:fe262bb1-c968-4840-b2c6-ac85fbf39e14)). Sustenta: os quatro componentes e o dilema entre simplicidade e correção. Texto completo **não disponível** no registro; base em resumos.
- GTFS, `frequencies.txt` ([exemplos em gtfs.org](https://www.gtfs.org/schedule/examples/frequencies); [guia do Google Transit](https://support.google.com/transitpartners/answer/6388474)). Sustenta: a separação entre serviço por frequência e por horário (`exact_times`). A página de referência oficial não veio na busca.
- Citystate Metropolis, notas do patch 1.1 (relatório 00): validação de linhas sem apagar dados.
