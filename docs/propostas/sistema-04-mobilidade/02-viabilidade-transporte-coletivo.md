# Sistema 04 · Transporte coletivo no EA — investigação de viabilidade por modal

> **Situação:** relatório de investigação para avaliação (15/12/2026).
> - Não altera a [consolidação, revisão 3](01-consolidacao.md), nem documentos mestres, Modelo de Produto, Plano Estratégico ou ADRs.
> - Não autoriza implementação.
> - Não toma decisões de produto: as propostas de escopo são **evidência para a decisão do responsável**.
>
> **Premissas fixadas pelo responsável:**
> - ônibus, VLT e metrô são **fundamentais** no EA;
> - o BRT é investigado como modalidade de operação e infraestrutura do ônibus;
> - trem urbano e outros modais são avaliados quanto à pertinência, sem inclusão automática;
> - a conveniência do transporte coletivo **não** é reaberta.
>
> **Natureza das afirmações:**
> - **[Fato]** fonte do projeto ou referência primária;
> - **[Código]** verificado na implementação;
> - **[Interp.]** leitura arquitetural;
> - **[Hip.]** hipótese não demonstrada;
> - **[Rec.]** recomendação;
> - **[Pend.]** decisão do responsável.

## 1. Resumo executivo

1. **O que já serve:**
   - **[Código]** O núcleo de traçado já existe: eixo em planta (`Alignment`), greide gravado (`VerticalProfile`), identidades, transações, Undo/Redo e persistência da rede viária.
   - **[Código]** Existe também a faixa `BusLane` num perfil USA (`transit-avenue`).
   - **[Código]** Há geometria de travessias de pedestre nas junções (`Crosswalk`, sem semântica de permissão).
2. **O que não existe** **[Código]**:
   - paradas e estações;
   - rede ferroviária;
   - estruturas (pontes, túneis, elevados) como entidades;
   - rede de pedestres operacional;
   - grafo operacional;
   - linhas e serviços;
   - agendador de simulação.
3. **Lacuna documental** **[Fato]**: o catálogo de infraestrutura (INF-06) lista ônibus, BRT, *streetcar* e *light rail*, inclusive subterrâneo, mas **não tem tipologia de metrô pesado** (*heavy rail / subway*). Só as estruturas especiais (§6.6) citam "Metro" entre os túneis.
4. **Arquitetura recomendada [Rec.]:**
   - **Redes físicas guiadas**: a ferroviária é uma rede própria, ao lado da viária, com o mesmo núcleo de traçado e transações.
   - **Camada de estruturas** compartilhada: superfície, elevado, subterrâneo.
   - **Paradas e estações** como entidades de ligação com a rede de pedestres.
   - **Grafo operacional multimodal.**
   - **Oferta por linha e frequência**, com alocação agregada por estratégias de frequência (Spiess e Florian, 1989).
   - **Nada centrado no automóvel:** o ônibus é o único modal que circula na rede viária; os demais têm rede própria.
5. **Escopo mínimo funcional por modal (§9):**
   - existência e operação básica de ônibus (com BRT), VLT e metrô são viáveis **com simplificações declaradas** (§10);
   - nenhuma delas é "veículo visual sem operação".
6. **Custo [Hip.]:** cerca de **1.200 a 2.100 h** além do U09 e do U10 já estimados (§11). Ordem de grandeza sem medição.
7. **O metrô é o caminho crítico:** depende de estruturas subterrâneas e do terreno, hoje escalonados no U07 e na Fase 3.5 (§12).
8. **Decisões para o responsável (§13):**
   - pertinência do trem urbano;
   - mínimo do metrô (só subterrâneo, ou também elevado e em superfície);
   - VLT em rua compartilhada já no EA;
   - aceitação das simplificações;
   - acomodação no cronograma.

## 2. Linha de base: o que existe

| Item | Situação | Fonte |
|---|---|---|
| Eixo, greide, IDs de nós e vias, transações, Undo/Redo, UWR1–UWR6 | implementado (rede viária) | **[Código]** `Alignment.cs`, `VerticalProfile`, `Sketchbook`, `NetworkSnapshot.cs` |
| Conflito de greide entre vias (`GradeConflict`) | diagnóstico, sem estrutura física de ponte ou túnel | **[Código]** `RoadFootprint.cs` |
| Faixa de ônibus | elemento `BusLane` no perfil `transit-avenue` (2 ocorrências) | **[Código]** `packs/usa/roads.json` |
| Calçadas e travessias | `Sidewalk` em perfis; geometria de faixa de pedestres nas junções (`CrossingStatus`), "sem semântica de prioridade ou permissão" | **[Código]** `Crosswalk.cs` |
| Tipologias de transporte coletivo | INF-06: faixas de ônibus, BRT, *streetcar*, *light rail* (superfície, elevado, subterrâneo), trilhos, AMVs, plataformas, paradas; sem metrô pesado | **[Fato]** catálogo INF-06; tipologias §4.6 |
| Túneis ferroviários | "Metro" e "Light Rail" exigem seção, trilhos, eletrificação, plataforma, ventilação, acesso, evacuação, manutenção | **[Fato]** estruturas especiais §6.6 |
| Operação de transporte coletivo | separar existência da linha, itinerário, frota, frequência, capacidade, demanda e ocupação; a demanda excedente não desaparece | **[Fato]** S04 §10 |
| Trocas entre modos | "cada troca exige acesso real, tempo, oferta e capacidade" | **[Fato]** Engenharia Viária, linha 38 |
| Escopo inicial ferroviário, pontes e túneis | **em aberto** | **[Fato]** catálogo §17 |
| Princípio do roadmap | "arquitetura completa, profundidade progressiva" | **[Fato]** roadmap §2.1 |

## 3. Ônibus (incluindo BRT)

| # | Tema | Existência e construção | Operação básica | Simulação avançada |
|---|---|---|---|---|
| 1 | Infraestrutura | paradas na calçada (meio-fio, avanço de calçada); faixas de ônibus como elementos do perfil; **BRT:** corredor segregado (central ou canteiro), estações com plataforma, ultrapassagem opcional; terminal | — | prioridade semafórica, faixas por horário |
| 2 | Ferramentas | colocar parada numa via (a parada se prende à via e à calçada); trocar o perfil para um com faixa de ônibus ou corredor; colocar estação de BRT no canteiro; terminal como uso de lote | — | edição de plataforma |
| 3 | Operação | — | linha = sequência ordenada de paradas + caminho na rede viária; frequência por período; capacidade (veículo × frequência); velocidade pela via, com ganho em faixa exclusiva ou corredor | lotação, *bunching*, confiabilidade, custo por veículo-km |
| 4 | Terreno, redes, estruturas | — | usa a rede viária e suas estruturas; o greide da via vale para o ônibus | restrições de rampa por veículo |
| 5 | Pedestres e acessibilidade | parada ligada à calçada; estação de BRT exige travessia até o canteiro | tempo de acesso a pé até a parada; espera = f(frequência) | acessibilidade universal (rampas, plataforma em nível) |
| 6 | Linhas, frequência, capacidade, integração | — | validação topológica (rota contínua, sentidos permitidos, retorno possível); transferência entre linhas na mesma parada ou em paradas a pé | horários, integração tarifária |
| 7 | Persistência | paradas e estações (referência à via pelo ID e pela linhagem, como as frentes de C2) | linhas e serviços (seção própria) | — |
| 8 | Sistemas | S02 e S03 (terminal em lote); S04 | S04; S06 (operador e concessão: governança × prestação, S06 §3.2) | S07 (ruído e emissão), S09 (garagem e operador) |
| 9 | Plano | perfis (U04, já existem); paradas dependem da rede de pedestres (U09) | grafo multimodal (U09.1); alocação (U10) | — |
| 10 | Simplificável no EA | tipos de parada como modelos fixos do pacote; terminal sem layout interno | frequência por período sem horários; um tipo de veículo por modalidade; garagem e frota implícitas (frota = f(frequência, tempo de ciclo)) | — |

**Ponto de atenção [Interp.]:**
- O ônibus compartilha a rede viária, então mudanças na via (divisão, fusão, remoção) afetam as linhas.
- O itinerário precisa seguir a **linhagem** das vias (o mesmo contrato `NetworkDelta` de C2, com um segundo consumidor).
- A remoção de uma via que interrompe uma linha deve ser **recusada ou diagnosticada**, nunca resolvida apagando a linha. É a lição do patch 1.1 do Citystate.

## 4. VLT (incluindo bonde)

| # | Tema | Existência e construção | Operação básica | Simulação avançada |
|---|---|---|---|---|
| 1 | Infraestrutura | **trilhos com geometria própria** (raios mínimos e rampas do pacote); em rua compartilhada, em faixa dedicada ou em corredor próprio; paradas com plataforma; AMVs nas bifurcações; pátio | — | eletrificação detalhada, sinalização |
| 2 | Ferramentas | desenhar via férrea (mesma ferramenta de traçado da rede viária, com regras ferroviárias); **embutir** trilho numa via existente (trilho no espaço da via) ou trilho independente; colocar parada | — | — |
| 3 | Operação | — | linha, frequência, capacidade; velocidade por trecho (menor na rua compartilhada) | interferência com o tráfego, prioridade semafórica |
| 4 | Terreno, redes, estruturas | greide próprio (rampas menores que as rodoviárias); **cruzamento em nível com a rede viária** (novo tipo de junção); elevado ou subterrâneo eventual | — | — |
| 5 | Pedestres | parada com plataforma ligada à calçada ou ao canteiro | acesso a pé e espera | — |
| 6 | Linhas | — | validação topológica na rede ferroviária (continuidade, AMVs que permitem o movimento, retorno por laço ou terminal com inversão) | — |
| 7 | Persistência | **rede ferroviária** (nova seção); relação trilho ↔ via quando embutido | linhas | — |
| 8 | Sistemas | S02 (faixa ferroviária fora de via ocupa terreno; desapropriação); S04; S06 (energia de tração, futura) | S04 | S07 (ruído), S09 (direito de passagem) |
| 9 | Plano | **não há marco** para a rede ferroviária **[Fato]**; cruzamentos dependem do modelo de junções (U05) | U09.1, U10 | — |
| 10 | Simplificável | AMV como nó com movimentos permitidos (sem geometria detalhada de agulha); pátio implícito; eletrificação não modelada | sem sinalização; frequência por período | — |

**Ponto de atenção:**
- O VLT em rua compartilhada é o caso de **maior acoplamento** com a rede viária: trilho e faixa ocupam o mesmo espaço, e o cruzamento é uma junção mista.
- **Riscos de representação:**
  - **(a)** se o trilho for só um elemento de perfil da via, viola o catálogo ("uma ferrovia não pode ser reduzida a uma faixa visualmente diferente", tipologias §4.6.8);
  - **(b)** se for uma rede independente sem relação com a via, a rua e o trilho podem divergir.
- **[Rec.]** Rede ferroviária própria **com relação explícita de embutimento** numa via (o trilho referencia a via hospedeira e o intervalo; a via reserva o espaço). É o mesmo padrão "referência + linhagem" das frentes de C2.

## 5. Metrô

| # | Tema | Existência e construção | Operação básica | Simulação avançada |
|---|---|---|---|---|
| 1 | Infraestrutura | via férrea **subterrânea** (túnel), eventualmente elevada ou em superfície; **estação**: plataforma em profundidade + acessos na superfície; portais de transição; pátio | — | ventilação, evacuação, manutenção (§6.6) |
| 2 | Ferramentas | desenhar a linha em planta com profundidade (greide abaixo do terreno); colocar estação num ponto da linha e definir os acessos na superfície (calçada, praça, lote); portal onde a linha sai à superfície | — | escavação volumétrica, método construtivo |
| 3 | Operação | — | linha, frequência, alta capacidade, velocidade alta e estável (segregação total) | lotação nas estações, confiabilidade |
| 4 | Terreno, redes, estruturas | **profundidade relativa ao terreno** (`ITerrain`): cobertura mínima, portais coerentes com o relevo; com o terreno real da Fase 3.5, a validação usa o terreno salvo (ADR 0008 `TERR`); interferência com fundações e garagens subterrâneas (Fase 4) | — | geologia, lençol |
| 5 | Pedestres | **a estação vale pelos acessos:** ligação com a rede de pedestres na superfície; tempo de acesso vertical | acesso a pé + tempo vertical + espera | acessibilidade universal (elevadores) |
| 6 | Linhas | — | validação topológica; transferência entre linhas de metrô e com ônibus e VLT por ligações a pé | — |
| 7 | Persistência | rede ferroviária (mesma seção do VLT) com camada estrutural; estações com acessos | linhas | — |
| 8 | Sistemas | S02 e S03 (acessos ocupam calçada, praça ou lote; servidão de subsolo); S05 (obra); S06 (energia, futura); S09 (desapropriação dos acessos) | S04 | S07 (impacto de obra), S06 (atração de comércio, §50) |
| 9 | Plano | estruturas subterrâneas no **U07** ("escalonar … conforme os marcos"); terreno real na **Fase 3.5**; garagens subterrâneas na **Fase 4** | U09.1, U10 | — |
| 10 | Simplificável | túnel como eixo em profundidade, **sem escavação volumétrica**; estação como **modelo parametrizado** (comprimento de plataforma, número de acessos) em vez de projeto livre; validação de cobertura mínima e de interferência com outros elementos subterrâneos por volume envolvente simples | frequência por período; capacidade por linha | — |

**Ponto de atenção:**
- **Hoje** o metrô é o modal **mais distante** do código (não há estruturas, terreno com consulta de profundidade nem rede ferroviária). Também é o mais exigente em validação vertical.
- **[Interp.]** O mínimo funcional exige pelo menos:
  - consulta da altura do terreno (`ITerrain`, previsto em C2 como `FlatTerrain`) para garantir a cobertura;
  - uma noção de volume subterrâneo ocupado, para detectar conflito entre linhas e com outros elementos.
- O terreno plano basta para desenvolver. O terreno real (Fase 3.5) exige revalidar as linhas existentes quando o relevo muda, o que segue a mesma lógica do selo de dependências de C2 §5.5.

## 6. Trem urbano e outros modais (pertinência, sem inclusão automática)

| Modal | Pertinência para o EA (evidência) | Custo incremental se a rede ferroviária existir |
|---|---|---|
| **Trem urbano / regional** | **a favor:** compartilha a rede ferroviária e as estações com o metrô; trilhos em superfície usam o terreno real (Fase 3.5); as referências do catálogo incluem "agências de transporte" para "infraestrutura de ônibus e sistemas ferroviários" (tipologias, tabela de fontes) **[Fato]**. **Contra:** o EA tem uma cidade com conexões externas genéricas (S13, linha 1040) **[Fato]**, e o valor principal do trem é regional; passagens em nível e desnível com a rede viária pesam | **baixo a médio** sobre o núcleo ferroviário (tipo de veículo, parâmetros, passagens em nível) **[Hip.]** |
| Bonde histórico | variante do VLT (*streetcar*) | baixo |
| Monotrilho, teleférico, balsa | sem menção nos documentos do EA; dependências próprias (cabos, água) | alto; sem evidência de pertinência |

**[Pend.]** A inclusão do trem é decisão do responsável. A evidência: custo incremental baixo **se** a rede ferroviária for construída para o metrô e o VLT; valor de jogo limitado pela ausência de região no EA.

## 7. Infraestrutura compartilhável × específica

| Camada | Compartilhável entre modais | Específica |
|---|---|---|
| **Núcleo de traçado** (eixo, greide, comprimento por arco, IDs, transações, Undo/Redo, linhagem) | **todos** (viária e ferroviária) **[Código]**, já existe para vias | parâmetros por rede (raios, rampas, larguras) vêm do pacote |
| **Camada de estruturas** (superfície, elevado, subterrâneo; portais; apoios) | viária e ferroviária | seção do túnel e dos apoios por modal; ventilação e evacuação do metrô (avançado) |
| **Paradas e estações** (ponto de serviço na rede + plataformas + acessos a pé) | **todos**: um único conceito, com modelos por modal | plataforma em profundidade e acessos verticais (metrô); estação no canteiro (BRT) |
| **Rede de pedestres** (calçadas, travessias, acessos de estação) | **todos**: é a "última milha" de qualquer modal | — |
| **Grafo operacional multimodal** | todos (modo, classe de veículo, restrição: consolidação §5.0) | restrições por rede |
| **Oferta** (linha, padrão de serviço, frequência, capacidade) | **todos**: mesmo modelo | tipo de veículo e capacidade por modal |
| **Alocação** (estratégias por frequência; capacidade; demanda não atendida) | **todos** | velocidade e penalidades por modal |
| **Rede viária** | ônibus e BRT circulam; VLT embutido compartilha o espaço | — |
| **Rede ferroviária** | VLT, metrô, trem | AMVs, pátios, eletrificação |

**Conclusão [Interp.]:**
- O núcleo compartilhado (traçado, estruturas, estações, pedestres, grafo, oferta e alocação) representa a maior parte do esforço e serve aos três modais.
- O específico se concentra em:
  - regras ferroviárias;
  - embutimento do VLT na rua;
  - volume subterrâneo e estações em profundidade do metrô.

## 8. Implementação progressiva e risco da arquitetura centrada no automóvel

**Ordem progressiva** (cada passo jogável) **[Rec.]:**
1. Rede de pedestres operacional e paradas de ônibus.
2. Linhas de ônibus com frequência e efeito na acessibilidade.
3. Faixas e corredores de ônibus (BRT).
4. Rede ferroviária em superfície e VLT (corredor dedicado; depois a rua compartilhada).
5. Camada de estruturas: elevado e subterrâneo.
6. Metrô com estações e acessos.
7. Simulação avançada progressiva (lotação, confiabilidade, custos).

Cada passo usa as mesmas abstrações, nunca soluções provisórias por modal.

**Riscos de construir primeiro para automóveis e "encaixar" o transporte coletivo depois [Interp.]:**

| Risco | Como aparece | Custo de corrigir depois |
|---|---|---|
| Grafo só viário | movimentos e custos definidos para veículos; pedestres e transferências viram exceções | refazer o grafo e a alocação |
| Pedestre inferido da proximidade | paradas "acessíveis" por linha reta, contra o S04 §7.3 | criar a rede de pedestres e revalidar a acessibilidade |
| Trilho como faixa de via | AMVs, rampas e raios ferroviários impossíveis; contraria o catálogo | migrar o save e reescrever a edição |
| Estruturas só para vias | ponte e túnel rodoviários sem reaproveitamento para trilhos | duplicação |
| Persistência sem lugar para redes e oferta | linhas gravadas como anexo do save viário | migração de formato |
| Acessibilidade calibrada só por automóvel | indicadores e equilíbrio econômico ajustados sem coletivo | recalibrar tudo |
| Alocação por equilíbrio de tráfego | o transporte coletivo exige alocação por frequência e transferências | segundo modelo paralelo |

## 9. Proposta de escopo mínimo funcional para o EA (evidência para decisão)

| Modal | Existência e construção no EA | Operação básica no EA | Fica para depois (avançado) |
|---|---|---|---|
| **Ônibus** | paradas (2–3 modelos), perfis com faixa de ônibus, terminal como uso de lote | linhas sobre a rede viária, validação topológica, frequência por período, capacidade agregada, transferências a pé, efeito na acessibilidade e na demanda modal | horários, *bunching*, custos detalhados, prioridade semafórica |
| **BRT** (modalidade do ônibus) | corredor segregado em perfis do pacote, estação no canteiro com travessia | idem, com velocidade de corredor; linhas expressas e paradoras como linhas distintas | ultrapassagem nas estações, tarifa integrada |
| **VLT** | rede ferroviária em superfície; corredor dedicado e **[Pend.]** rua compartilhada; paradas; AMVs como nós | linhas, frequência, capacidade, cruzamento em nível com redução de velocidade | sinalização, prioridade, eletrificação |
| **Metrô** | linha subterrânea com profundidade validada contra o terreno; estações parametrizadas com acessos na superfície; portais; **[Pend.]** trechos elevados e em superfície | linhas, frequência, alta capacidade, transferências | escavação volumétrica, ventilação, evacuação, lotação por estação |
| **Comum** | rede de pedestres operacional; estruturas (elevado, subterrâneo) mínimas; persistência por ADR | grafo multimodal; alocação por estratégias de frequência (Spiess e Florian); demanda não atendida explícita (S04 §10); veículos visíveis **amostrados dos fluxos** | — |

**Dependência temporal:**
- A espera depende da frequência, e "frequência por período" exige períodos do dia (**D-05**).
- **Alternativa mínima [Hip.]:** uma frequência típica única no U09.3 estático, e períodos só no U10.
- A escolha depende da decisão de D-05 (consolidação §5.1).

## 10. Simplificações admissíveis (sem perder a função básica)

| Simplificação | Mantém a função? | Não é admissível |
|---|---|---|
| Frequência por período, sem horários | sim: espera, capacidade e acessibilidade funcionam | veículos visuais sem oferta calculada |
| Frota implícita (frequência × tempo de ciclo) | sim | — |
| Estações e paradas por modelos parametrizados | sim | estação sem acesso de pedestre |
| Túnel como eixo em profundidade, sem escavação volumétrica | sim, com cobertura e conflitos validados | túnel sem validação contra o terreno |
| AMV como nó com movimentos permitidos | sim | rede sem topologia ferroviária |
| Pátio e garagem implícitos | sim | — |
| Um tipo de veículo por modal no pacote USA | sim | — |
| Transferência com penalidade fixa por estação | sim | transferência "gratuita" sem caminho a pé |
| Sem sinalização ferroviária nem prioridade semafórica | sim | — |

## 11. Estimativas (ordem de grandeza, sem medição) **[Hip.]**

Somam-se às estimativas do U09 e do U10 do relatório original (§12: 425–710 h), que cobrem o grafo, a acessibilidade estática e a demanda.

| Bloco | Horas |
|---|---|
| Rede de pedestres operacional (calçadas, travessias, conectores) | 80–140 |
| Paradas e estações (entidade comum, modelos, acessos) | 100–180 |
| Linhas e serviços (editor, validação topológica, linhagem das vias) | 120–200 |
| Faixas, corredores e estações de BRT (perfis, canteiro) | 40–80 |
| Rede ferroviária (núcleo, regras, AMVs, edição) | 150–250 |
| Embutimento do VLT e cruzamentos em nível | 100–180 |
| Camada de estruturas (elevado, subterrâneo, portais), compartilhada com vias | 150–300 |
| Metrô: profundidade × terreno, volume subterrâneo, estações em profundidade | 120–220 |
| Alocação por frequência, capacidade e demanda não atendida (além do U10) | 120–200 |
| Interface e apresentação (mapas, linhas, veículos amostrados) | 150–250 |
| Persistência (ADR, seções novas no `UWS1`) e migração | 40–70 |
| **Total** | **≈ 1.170–2.070** |

Trem urbano, se incluído: cerca de 60–120 h adicionais sobre o núcleo ferroviário. **[Hip.]**

## 12. Dependências e impacto no cronograma

**Por sistema:**

| Sistema | Dependência |
|---|---|
| 02 | faixas ferroviárias e acessos de estação ocupam terreno: relação com parcelas, servidões de subsolo, desapropriação (S02 §3.6; questão 10, limites por ferrovias) |
| 03 | terminais, pátios e acessos de estação como implantação em lote; acessos internos (S03 §6.4) |
| 04 | dono da oferta, do grafo, da alocação e da acessibilidade |
| 06 | operador e concessão (S06 §3.2); energia de tração (futuro); "metrô atrai comércio" (S06, linha 50) |
| 07 | ruído, emissão, impacto de obra; benefícios × impactos concentrados (S07, linhas 293 e 577) |
| 09 | direito de passagem, desapropriação, operadores como agentes (S09 §4.8, linha 301) |
| 13 | oferta e demanda agregadas por célula; conexões externas genéricas no EA (S13, linha 1040) |
| 05 | construção de estações e túneis como obras (futuro; licenciamento simplificado no Marco 3) |

**No plano operacional e no roadmap:**

| Item | Situação | Impacto [Interp.] |
|---|---|---|
| U04 (seções) | faixas de ônibus já são elementos | BRT sobre o mecanismo existente |
| U05 (junções) | junções viárias | precisa de **junção mista** via × trilho (VLT) |
| U07 (terreno e estruturas) | "escalonar estruturas … conforme os marcos" | **metrô e elevados dependem dele**; não antecipar, mas exigir um marco de estruturas **antes do EA** |
| U08 (quarteirão) | C2 | sem bloqueio; o cuidado 5 da consolidação já preserva outras redes |
| U09 / U10 | grafo e demanda | passam a ser multimodais desde a primeira versão |
| Fase 3.5 | terreno real, inegociável | o metrô revalida a profundidade contra o terreno real |
| Rede ferroviária | **sem marco** | criar marco (decisão de plano) |
| Marco 2 do roadmap | "Mobilidade: rede operacional; demanda agregada…" sem transporte coletivo | o escopo do Marco 2 cresce |

**Impacto no cronograma [Interp.]:**
- O acréscimo de 1.200 a 2.100 h fica no caminho para o EA.
- O metrô fica no caminho crítico por causa das estruturas e do terreno.
- O ônibus e o BRT podem avançar logo depois do U09.1. O VLT depende da rede ferroviária e das junções mistas.

## 13. Decisões que dependem do responsável (com a evidência deste relatório)

| # | Decisão | Alternativas | Evidência |
|---|---|---|---|
| 1 | Trem urbano no EA | incluir / avaliar depois | §6: custo incremental baixo se a rede ferroviária existir; valor regional limitado no EA |
| 2 | Mínimo do metrô | só subterrâneo / também elevado e em superfície | §5: elevado e superfície reaproveitam a camada de estruturas; o subterrâneo é o mais caro |
| 3 | VLT em rua compartilhada no EA | sim / só corredor dedicado no EA | §4: maior acoplamento com a rede viária; corredor dedicado é mais simples |
| 4 | Simplificações da §10 | aceitar / rever item a item | nenhuma reduz o modal a efeito visual |
| 5 | Acomodação no cronograma | marcos novos (rede ferroviária, estruturas, transporte coletivo) | §11 e §12 |
| 6 | Frequência no U09.3 | frequência típica única / por período (depende de D-05) | §9 |
| 7 | Tipologia de metrô no catálogo | registrar metrô pesado no INF-06 | §2: lacuna documental |

## 14. Riscos

- **Escopo:** três redes, estruturas e oferta multiplicam a superfície de testes. Mitigação: núcleo compartilhado e ordem progressiva (§8).
- **Desempenho:** as matrizes de tempo multimodais com transferências crescem com paradas × períodos. Medir no U09.3, com as séries A/B/B′ como referência de método.
- **Validação vertical:** o metrô em terreno real pode invalidar linhas quando o relevo é editado. Aplicar o selo de dependências (C2 §5.5).
- **Explicabilidade:** a alocação por estratégias é menos intuitiva. Decompor o tempo (acesso, espera, viagem, transferência) na interface.
- **Calibração:** capacidade, velocidade e penalidades sem dados verificados no pacote USA ficam marcadas como parâmetros de jogo.

## 15. Fontes

**Do projeto** (em `C:/dev/urbanworks/desenvolvimento`):
- `docs/sistemas/04-mobilidade-e-transporte.md` §3, §7.2, §7.3, §10, §19
- `docs/03-engenharia-viaria.md` (linha 38)
- `docs/produto/infraestrutura/00-catalogo-mestre-infraestrutura.md` INF-06, §8.3, §8.4, §17
- `docs/produto/infraestrutura/01-tipologias-e-referencias.md` §4.6
- `docs/produto/infraestrutura/04-estruturas-especiais.md` §3, §5, §6.6
- `docs/roadmap-de-desenvolvimento.md` §2.1, §5.0, Marco 1, Marco 2, Fase 3.5
- `docs/plano-operacional-de-desenvolvimento.md` (U04–U10)
- sistemas 02 (§3.6, questão 10), 03 (§6.4), 05, 06 (§3.2, linha 50), 07 (linhas 293 e 577), 09 (linha 301), 13 (linha 1040)
- ADRs 0002 e 0008
- consolidação, revisão 3

**Código:**
- `Assets/Urbanworks/Domain/Alignment.cs`, `Crosswalk.cs`, `RoadFootprint.cs`
- `Assets/Urbanworks/Application/NetworkSnapshot.cs`
- `packs/usa/roads.json`

**Externas:**
- Spiess, H.; Florian, M. "Optimal strategies: A new assignment model for transit networks". *Transportation Research Part B* 23(2), 1989, p. 83–102 ([registro](https://ideas.repec.org/a/eee/transb/v23y1989i2p83-102.html)). Texto completo não consultado; base: resumo e fontes secundárias.
- Cominetti, R.; Correa, J. (2001), extensão com congestionamento ([PDF](https://www.dii.uchile.cl/~jcorrea/papers/Journals/CC2001.pdf)). Não lido integralmente.
- Citystate Metropolis, notas do patch 1.1 (já citadas no relatório original).
