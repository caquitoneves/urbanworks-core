# Sistema 04 · Mobilidade — consolidação (segunda rodada)

> **Situação:** proposta para avaliação, **revisão 3**. Não aprova nenhuma das decisões M1–M10, não altera documentos oficiais e não autoriza implementação de C2, U09 ou U10.
> **Data:** 15/12/2026. **Árvore:** `C:/dev/urbanworks/desenvolvimento`.
> **Base:** [00-relatorio-investigacao.md](00-relatorio-investigacao.md) (preservado sem alteração; as correções estão na §4.0).
>
> **Natureza das afirmações:**
> - **[Fato]** consta em fonte do projeto ou em referência primária;
> - **[Código]** verificado na implementação;
> - **[Interp.]** leitura arquitetural das fontes;
> - **[Hip.]** hipótese não demonstrada;
> - **[Rec.]** recomendação;
> - **[Pend.]** depende do responsável pelo projeto.

**Revisão 3** (direção de produto do responsável sobre o M7, 15/12/2026):
- M7 deixa de ser pergunta de produto e passa a **direção de produto estabelecida pelo responsável**: o transporte coletivo é obrigatório no EA (§5.3);
- três níveis por modal (existência, operação, simulação avançada) e o que precisa estar pronto no EA (§5.3.2);
- investigação de viabilidade e escopo mínimo funcional por modal (§5.3.3);
- dependências com terreno, estruturas subterrâneas, rede viária, rede de pedestres e acessibilidade (§5.3.4);
- consequências documentais registradas como pendências, sem alterar os documentos (§5.3.5);
- C2 continua independente, com um quinto cuidado (§3);
- matriz, decisões e questões em aberto atualizadas.

A revisão 2 fica guardada fora da árvore, na pasta de rascunhos da sessão.

**Revisão 2** (avaliação do responsável sobre a revisão 1):
- D-05 separada em dependência técnica e dependência de governança (§5.1);
- M1 deixa de depender de M5;
- M3 separado em quatro dimensões (§5.0);
- M4 deixa de estar "pronta para decisão" e perde o critério arbitrário de "mais de três publicadores";
- M6 ganha mínimo concreto proposto (§5.5);
- M7 deixa de recomendar elementos de ônibus no grafo;
- K1, K4 e K5 ajustados;
- matriz final com dependência técnica e documental separadas;
- nomes de código em inglês, conforme o [ADR 0009](../../decisoes/0009-idioma-do-codigo.md).

A revisão 1 fica guardada fora da árvore, na pasta de rascunhos da sessão.

## 1. Resumo executivo

1. **Só uma decisão M toca C2: a M10, e só em parte.** Basta confirmar que o `Lot` de C2 **não** recebe `accessPoints[]`. **[Interp.]**
2. **Achado que afeta C2** (não é uma decisão M):
   - A proposta de C2 (§4.4) e o Plano Estratégico (§4) usam `SemAcesso` / `sem_acesso` para um estado que C2 só pode afirmar como **ausência de frente territorial válida**. O S02 §3.5 e o S03 §7.4 distinguem frente de acesso. **[Fato]**
   - A correção é **semântica, não só de nome** (§4.2).
   - Deve ser resolvida antes do U08.1, numa revisão documental autorizada da proposta C2 e do Plano. **[Rec.]**
3. **M2, M6, M7 e M8 não bloqueiam C2** (§3).
4. **D-05 tem duas dependências diferentes:**
   - tecnicamente, a acessibilidade estática do U09 não precisa do modelo temporal;
   - pela governança documental, a revisão integrada exige D-05 "antes da Fase 3".
   
   Enquanto essa exigência não for esclarecida ou revista, a **liberação formal do U09 depende de D-05** (§5.1).
5. **Antes do U09:**
   - dimensões de modo, classe de veículo e restrição no grafo (parte do M3);
   - mínimo estático de indicadores (M6);
   - revisão do S04 (M9);
   - situação formal de D-05.
6. **Antes do U10:** M1, M2, M4 e M8, e as partes de demanda do M3 e do M6. M8 depende de M2.
7. **M7 (revisão 3):** o responsável estabeleceu que **o transporte coletivo é obrigatório no EA** (ônibus, VLT, metrô e outros modais coletivos urbanos pertinentes).
   - A infraestrutura construível e a operação básica de cada modal escolhido para o EA não podem ser adiadas. A simulação avançada evolui depois.
   - O conjunto exato de modais e o mínimo funcional de cada um dependem de uma investigação de viabilidade (§5.3.3).
   - A direção não antecipa fases nem altera o roadmap por si só.
   - Não bloqueia C2.
8. **M5 fica para a Fase 5.**
9. **M4 tem princípio favorável** (responsabilidade distribuída e vocabulário comum), **mas uma lacuna aberta:** não há publicador identificado para os horários de escolas e saúde.
10. **Nomes:**
   - o Sistema 13 **não** é o dono da demografia (S13 §1.2); a composição da população pertence ao domínio Demografia (matriz de propriedade, linhas 72–76);
   - **Território** aparece como dono das células na matriz (linha 42), mas é um "domínio transversal sem documento próprio" (revisão integrada, linha 50).

## 2. Classificação de M1–M10 por fase

**Faixas:**
- **A:** antes de C2.
- **B:** antes do U09 (Fase 3).
- **C:** antes do U10.
- **D:** Fase 5 ou depois.

| M | Decisão proposta | Faixa | Dependências | Sustentação | Antecipar / postergar | Resp.? |
|---|---|---|---|---|---|---|
| M1 | resolução padrão agregada por segmento e célula, com individual seletivo | **C** | definição dos segmentos (Demografia); células (K5); M2 para a dimensão horária | S04 §16.1 e §19; S13 §5.1 e §5.3; Modelo de Produto §3.3 e §10.2 **[Fato]** | antecipar não custa nada (é direção); postergar além do U10 deixa a demanda sem unidade | sim |
| M2 | modelo temporal (D-05) | **C** técnica / **B** de governança (§5.1) | R-12; ADR 0003 | revisão integrada, D-05 "antes da Fase 3" **[Fato]**; o U09.3 estático não usa tempo **[Interp.]** | fechar agora força decisões de calendário sem consumidor; deixar a exigência documental sem resposta trava a liberação formal do U09 | sim |
| M3 | dimensões distintas: demanda, modo, classe de veículo, restrição (§5.0) | **B** (modo, classe de veículo e restrição no grafo) / **C** (classes de demanda) | U09.1; Economia (mercadorias) | S04 §6.1, §7 e §7.5–§7.6 **[Fato]** | um grafo que confunda quem se desloca com o meio usado teria de ser refeito | sim |
| M4 | quem publica horários e janelas | **C** | Economia, S01, 06, serviços; publicador de escolas e saúde (não identificado) | matriz de propriedade, linhas 89, 92 e 244 **[Fato]** | a acessibilidade estática não precisa de horários; a demanda por atividades precisa | sim |
| M5 | domicílio como dimensão do segmento | **D** | S13 §5.2; matriz, linha 75 | S13 §5.2 **[Fato]** | antecipar cria uma entidade sem consumidor | não agora |
| M6 | indicadores mínimos | **B** (estáticos) / **C** (horário, custo, segmento) | U09.3; K6 (oportunidades); M1, M2 e M4 para a parte C | Modelo de Produto §10.2 **[Fato]** | sem os modos e o limite de tempo T, o U09.3 não tem critério de aceite | sim |
| M7 | transporte coletivo **obrigatório no EA** (direção de produto do responsável, revisão 3) | produto: **definida**; conjunto de modais e mínimo funcional: antes de fixar o escopo do EA; grafo multimodal: **B**; operação: antes do EA | investigação de viabilidade (§5.3.3); M3; U09.1; terreno e estruturas (§5.3.4) | S04 §7.2 e §10; catálogo de infraestrutura INF-06 **[Fato]**; instrução do responsável **[Fato]** | descobrir tarde que um modal do EA não tem infraestrutura nem integração; ou prometer simulação avançada no lançamento | sim (conjunto de modais) |
| M8 | persistência: entradas × resultados | **C** | **M2** (reprodutibilidade) | ADR 0008 **[Fato]** | aprovar antes de M2 pode gerar indicadores que mudam ao reabrir o save | sim |
| M9 | revisão do S04 §3.2 e §20 | **B** (não bloqueia C2) | — | S04 §3.2 cita tipos inexistentes **[Código]** | se adiada, o U09 parte de uma fronteira de código errada | sim (autorizar o trabalho) |
| M10 | `accessPoints[]` | **A** (só: "não entra no `Lot` de C2") / **B ou posterior** (atribuição ao S03) | C2 §4.2; Plano §4; S03 §6.4 | §7 **[Fato]** | sem a confirmação, o U08.1 fica ambíguo diante do Plano | sim |

**Fora de M1–M10, também na faixa A:** a semântica do estado `SemAcesso` (§4.2) e os quatro cuidados da §3.

## 3. Decisões que não bloqueiam C2

| M | Por que não bloqueia | Quando decidir | Cuidado que C2 deve preservar |
|---|---|---|---|
| M2 | C2 avalia geometria e referências, sem tempo simulado; o Undo/Redo é reversão técnica do editor (S02 §11.4) **[Fato]** | técnica antes do U10; situação formal antes da liberação do U09 (§5.1) | nenhum dado temporal no lote; a avaliação depende só do estado, não do relógio |
| M6 | os indicadores são calculados pelo S04; C2 só fornece geometria e referências | estáticos antes do U09.3; o resto antes do U10 | **não** gravar acessibilidade nem "conectado" no `Lot` |
| M7 | linhas e paradas pertencem à oferta do S04; trilhos, estações e túneis são redes e estruturas próprias, não campos do lote | conjunto de modais e mínimo funcional antes de fixar o escopo do EA (§5.3.3) | não supor que acesso = via de automóvel; não supor que a rede viária é a única rede física (cuidado 5) |
| M8 | o ADR 0008 já cobre o que C2 persiste; a mobilidade acrescentará uma seção própria por ADR futuro | antes do U10, depois de M2 | C2 não grava nada derivado da mobilidade |

**Os quatro cuidados de C2:**
1. linhagem das vias;
2. `NetworkDelta` como produto da mesma transação;
3. nenhum campo de mobilidade no `Lot`;
4. nenhuma suposição de entrada única ou de via de mão dupla;
5. **(revisão 3)** não fechar a porta a outras redes físicas: estações e corredores ferroviários também ocupam ou cruzam terreno. O contrato rua → lote (`NetworkDelta`) deve poder ganhar equivalentes para essas redes depois, **sem** que C2 os implemente.

**Conclusão [Interp.]:** nenhuma das quatro decisões bloqueia C2.

## 4. Ressalvas arquiteturais

### 4.0 Correções ao relatório original (registradas aqui; o original fica como está)

| # | Seção do original | Problema | Correção proposta | Justificativa | Tipo |
|---|---|---|---|---|---|
| R1 | §3.2 e §10 (linha C) | atribui ao MATSim "não determinismo" e "determinismo difícil" | o motivo de não adotá-lo integralmente é **resolução, custo e complexidade** (§4.3) | as fontes consultadas não demonstram não determinismo | conceitual |
| R2 | §1 (item 2), §3.2, §10 | pode ser lido como se a resolução agregada proibisse a representação individual | agregado é a resolução **padrão**; o individual é **seletivo** (§4.1) | Modelo de Produto §3.3; S13 §5.3 | conceitual |
| R3 | §11, item 3 | "lote sem frente válida não gera nem atrai viagens por veículo" | separar frente, acesso físico, conexão operacional e acessibilidade (§4.2) | S02 §3.5; S03 §7.4 e §11 | conceitual |
| R4 | §5 ("Recorrência") | "uma consulta mensal é uma fração por dia útil" | a fração diária perde concentração temporal e correlações; é questão aberta da D-05 (§5.1) | — | conceitual |
| R5 | §6 | a conversão em "unidades equivalentes de veículo" pode ser lida como unidade única de demanda | as dimensões continuam distintas (§5.0); a equivalência vale só para a carga sobre a capacidade compartilhada | M3 | conceitual |
| R6 | §2.1 | os status dos S02 e S03 aparecem como "proposta / mestre" | os dois são **proposta de documento mestre** | cabeçalhos | editorial |
| R7 | §4 e §8 | composição dos segmentos atribuída a "Demografia e economia" ao lado do S13 | o dono é **Demografia** (matriz, linhas 72–76); o S13 coordena resoluções (S13 §1.2) | — | factual |
| R8 | §11, item 1 | não menciona que a proposta C2 usa o estado `SemAcesso` | ver §4.2 | proposta C2 §4.4; Plano §4 | conceitual |
| R9 | §6 e §12 | "classe" usada para demanda e para veículo indistintamente | quatro dimensões (§5.0) | — | conceitual |

### 4.1 Resolução padrão agregada × representação individual

- **[Fato]** O Modelo de Produto §3.3 exclui o simulador de rotina individual e "cada veículo individualmente como unidade de decisão". O S04 §19 exclui a "simulação contínua da rotina de cada pessoa e de cada veículo como agente de decisão".
- **[Fato]** O S13 prevê o nível 3 (agregado por célula) como base permanente e o nível 1 (agentes individuais seletivos) "conforme necessidade funcional". Ser identificado não implica ser processado como decisor (S13 §5.1 e §5.3).
- **[Rec.]** A mobilidade calcula sempre no nível agregado. A representação individual serve para **explicar** ("uma moradora deste segmento sai às 6h40, deixa o filho na escola e chega ao trabalho às 8h10").
  - Ela é **derivada** do estado agregado e não realimenta a demanda.
  - Se precisar persistir (personagem de um evento), segue o S13 §6 (promoção, conservação, "sem passado inventado"), como materialização e não como segunda simulação.
- **Limite:** um individual não pode contradizer o agregado (S04 §16.3).

### 4.2 Frente, acesso físico, conexão operacional e acessibilidade

| Conceito | Definição | Dono | Persistido? |
|---|---|---|---|
| **Frente do lote** | relação geométrica e referencial entre um trecho da borda do lote e uma via de apoio | S02 (C2) | a referência (aresta, `[s0, s1]`, `roadId` de apoio); a avaliação é derivada |
| **Acesso físico** | possibilidade concreta de entrar ou sair, por uma ou mais frentes, passagem compartilhada, servidão, circulação interna, acesso de pedestre ou de serviço | S02 (relação fundiária: §3.5 e §3.6) + S03 (acessos de implantação: §6.4 e §7.4) | o que for decisão de projeto (S03), quando existir; não em C2 |
| **Conexão operacional** | possibilidade de alcançar a rede operacional por um modo, a partir de um acesso | S04 (U09.2) | não: derivada |
| **Acessibilidade urbana** | oportunidades alcançáveis por modo, tempo, custo, horário e segmento | S04 (U09.3 / U10) | não no lote |

**Regras [Rec.]:**
- Uma frente válida não prova acesso operacional (via proibida ao modo, canteiro, mão única, interdição do S05).
- A perda de uma frente não prova a perda de acesso (outra frente, passagem compartilhada, servidão, acesso só de pedestre).
- Um lote sem acesso de veículo pode continuar gerando e atraindo viagens a pé e de bicicleta. A demanda não atendida não desaparece (S04 §4.3).
- O diagnóstico geométrico de C2 não é decisão de jogo. As consequências cabem aos donos: S03 §11 ("perder acesso não destrói a ocupação"), S04, S01 e Economia.

**Semântica do estado de C2 [Rec.]** (nomes conforme o ADR 0009):

| Estado proposto | Significado exato | O que **não** significa |
|---|---|---|
| `NoValidFrontage` | nenhuma frente territorial válida foi encontrada segundo as referências que C2 conhece | que o lote não tenha acesso físico; que não gere viagens |
| `RequiresOtherSystemAnalysis` | a situação ultrapassa C2: por exemplo, servidão ou acesso pelo layout (S02 §6.6, "requer análise de outro sistema") | aprovação ou reprovação |

- Trocar só o nome do enum não basta. A interface, as mensagens e qualquer bloqueio de operação ligado ao estado precisam seguir esse significado.
- A mesma observação vale para `status (sem_acesso)` no Plano §4.
- Fica registrada como recomendação, sem alterar a proposta C2 nem o Plano.

**O que evitar:**
- inferir acesso por proximidade;
- tratar `roadId + intervalo` como prova de continuidade (a continuidade vem da linhagem: C2 §5.4);
- gravar acessibilidade no `Lot`;
- bloquear todas as viagens por ausência de frente;
- confundir diagnóstico com decisão.

### 4.3 MATSim

| Categoria | Conteúdo |
|---|---|
| **Conceitos aproveitáveis** | cadeias de atividades; janelas temporais; escolha modal; custo generalizado; a demanda como consequência das atividades **[Externa]** |
| **Arquitetura de referência** | o ciclo execução → pontuação → replanejamento como referência para a retroalimentação entre custo e escolha (S04 §21.3, questão 2) |
| **Não justifica adoção integral** | agentes para toda a população e iteração até o equilíbrio: resolução e custo desproporcionais ao produto (Modelo de Produto §3.3 e §10.2), e explicação mais difícil ao jogador **[Interp.]** |
| **Não afirmado** | que o MATSim seja não determinístico. Simulações por agentes podem ser reproduzíveis (sementes, ordem estável, entradas equivalentes). A documentação oficial não foi consultada |

## 5. Análise de M3, M2, M4, M7, M8 e M6

### 5.0 M3 — quatro dimensões distintas

| Dimensão | Exemplos | Quem a define | Onde aparece |
|---|---|---|---|
| **Classe de demanda** | pessoas, mercadorias, serviços, emergência | quem gera a necessidade (atividades, Economia, 06) | demanda (U10) |
| **Modo de transporte** | a pé, bicicleta, automóvel, transporte coletivo | S04 (oferta) | escolha modal (U10); acessibilidade por modo (U09.3) |
| **Classe de veículo** | automóvel, ônibus, caminhão por porte, veículo de serviço | S04 e pacote regional (dimensões e restrições) | capacidade e permissões do grafo (U09.1) |
| **Restrição da rede** | permitido ou proibido, capacidade, sentido, horário | Engenharia Viária (física) + S04 (operação) + 05 (interdições) | grafo operacional (U09.1) |

- Uma viagem de pessoa pode combinar modos (a pé, ônibus, a pé). Uma entrega (mercadorias) pode usar caminhões de portes diferentes.
- **[Rec.]** O grafo operacional do U09.1 trabalha com **modo, classe de veículo e restrição**. Não conhece classes de demanda; essas são dimensão da demanda no U10.
- A permissão é dada por classe de veículo ou modo, nunca por "quem viaja".

### 5.1 M2 — modelo temporal (D-05): dependência técnica × de governança

| Tipo | Situação |
|---|---|
| **Técnica** | C2 não depende de D-05. U09.1–U09.3 (grafo, conectores, acessibilidade estática por tempo de percurso sem horário) também não **[Interp.]**. O U10 depende totalmente |
| **Governança documental** | a revisão integrada coloca D-05 entre as decisões "antes da Fase 3" (D-05 e item 6 da sequência) e marca R-12 como prioridade **alta** **[Fato]**. O U09 é da Fase 3 (plano operacional) **[Fato]** |

**Conclusão provisória:**
- M2 não bloqueia C2;
- o U09 estático é tecnicamente independente de M2;
- **a liberação formal do U09 depende de esclarecer ou revisar a exigência documental de D-05.**

Há dois caminhos, e a escolha é do responsável:
1. resolver D-05 antes do U09;
2. revisar a revisão integrada para dizer que D-05 é exigida antes do U10, com a justificativa técnica acima.

Nenhum dos dois é executado nesta rodada.

**Questões a resolver antes do U10** (registradas, não fechadas):
1. dia típico por tipo de dia;
2. dias úteis, sábados, domingos e feriados (calendário do pacote regional);
3. sazonalidade e eventos excepcionais;
4. recorrência semanal e mensal, **sem supor** que a fração diária preserve a concentração e as correlações (R4);
5. janelas rígidas e flexíveis;
6. duração e encadeamento de atividades;
7. relação entre o relógio de jogo (`SimulationClock`, 1 minuto por segundo **[Código]**), o passo do Core (ADR 0003) e a cadência dos cálculos (R-12);
8. horários fora do dia típico (turno noturno, plantão, eventos);
9. determinismo e reprodutibilidade (ligação com M8).

### 5.2 M4 — quem publica os horários (lacuna arquitetural)

**[Fato] O que existe:**
- a matriz atribui empregos e estabelecimentos à Economia (linhas 89 e 92);
- a matriz diz que "eventos e estabelecimentos informam frequência e duração" (linha 244);
- o S06 tem "regras de funcionamento" (§6).

| Tipo de horário | Publicador candidato | Situação |
|---|---|---|
| estabelecimentos comerciais e de serviços privados | Economia (estabelecimentos) | coberto pela matriz (linhas 92 e 244) **[Fato]** |
| jornadas de trabalho | Economia (trabalho) | parcialmente: a matriz cobre empregos, não jornadas **[Interp.]** |
| serviços urbanos (coleta, manutenção) | 06 | parcialmente (§6, regras de funcionamento) **[Interp.]** |
| escolas e instituições de ensino | **não identificado** | lacuna |
| clínicas e hospitais | **não identificado** | lacuna |
| lazer e eventos | Economia / eventos | parcial (linha 244) |

| Critério | A · Distribuída | B · Descritor comum de atividades |
|---|---|---|
| Propriedade | quem decide o horário o publica | as entidades e decisões continuam nos donos; o descritor só padroniza a forma |
| Atualização | cada dono | o dono; o descritor não decide |
| Conflitos de horário | cada consumidor concilia | o vocabulário comum facilita detectar; a resolução continua nos donos |
| Consumo pelo S04 | contratos heterogêneos | um formato |
| Dependência do S09 | baixa | igual |
| Evolução para o S13 | sem impedimento | facilita a agregação por célula |
| Custo | baixo agora, cresce com cada publicador | um documento a mais; risco de virar "simulador de rotinas" |

**Direção favorável [Rec.]:** alternativa A, com **vocabulário comum** (tipo de atividade, janela, duração, capacidade, recorrência) como parte do contrato de entrada do S04, sem criar domínio.

**Quando reavaliar a alternativa B:**
- se os contratos de horário começarem a se duplicar entre publicadores;
- se surgirem conflitos que nenhum dono consegue resolver;
- se o custo de manter as variações superar o de um descritor comum.

Não há limiar numérico com fundamento.

**Pendente antes do U10:** identificar os publicadores de escolas e saúde, e confirmar jornadas e serviços urbanos. **[Pend.]**

### 5.3 M7 — transporte coletivo obrigatório no EA (direção de produto, revisão 3)

#### 5.3.1 Direção registrada

**[Fato]** Direção de produto estabelecida pelo responsável em 15/12/2026:

> O transporte coletivo integra obrigatoriamente o Early Access do Urbanworks. O jogo deverá contemplar ônibus, VLT, metrô e outros modais coletivos urbanos pertinentes. Esses modais não serão tratados como expansões futuras da mobilidade, mas como parte da experiência urbana inicial. A profundidade de simulação poderá evoluir progressivamente, mas cada modal incluído no escopo inicial deverá ter infraestrutura construível e operação funcional básica.

- Colocar veículos na tela não basta. O jogador precisa **criar o serviço e usá-lo** para melhorar a mobilidade da população.
- **Limites desta direção:**
  - não aprova a arquitetura;
  - não antecipa fases;
  - não reorganiza o roadmap nem o U07;
  - não autoriza implementação;
  - não altera os documentos de produto (§5.3.5).
- **Análise da revisão 2:** continua válida como fundamentação. Sem transporte coletivo, a desigualdade de acesso seria observável, mas pouco acionável, e a arquitetura correria o risco de nascer centrada no automóvel.

#### 5.3.2 Três níveis por modal: o que precisa estar pronto no EA

| Nível | Conteúdo | No EA? |
|---|---|---|
| **Existência** | infraestrutura construível: paradas, faixas e corredores, trilhos, estações, túneis e elevados quando o modal exigir; validação geométrica própria; persistência | **sim**, para cada modal escolhido |
| **Operação** | linhas e itinerários, paradas atendidas, frequência, capacidade agregada, integração com a rede de pedestres e entre modais, validação topológica da linha (lição do Citystate 1.1: recusar com diagnóstico, nunca apagar em silêncio), efeito na acessibilidade | **sim**, na forma básica |
| **Simulação avançada** | lotação detalhada, atrasos e confiabilidade, custos operacionais detalhados, transferências com penalidades calibradas, demanda variável por horário, frota | **progressiva**; não é exigida no lançamento |

**[Rec.]** Sobre a operação básica:
- É agregada, por linha e intervalo: frequência e capacidade, sem ônibus nem passageiros individuais (Modelo de Produto §3.3; S04 §19).
- Os veículos visíveis são amostras da apresentação, coerentes com os fluxos.
- A operação básica precisa de alguma noção de tempo: a espera depende da frequência. Isso a liga a D-05 (§5.1, §5.3.4).

#### 5.3.3 Investigação de viabilidade e mínimo funcional por modal (a fazer)

A tabela é **hipótese de partida para a investigação**, não escopo decidido.

| Modal | Existência mínima (hipótese) | Operação mínima (hipótese) | Infraestrutura que exige | Risco principal |
|---|---|---|---|---|
| Ônibus | paradas na rede viária; faixas de ônibus como elementos do perfil (catálogo INF-06) | linhas sobre a rede viária, frequência, capacidade | rede viária existente; paradas ligadas à calçada | baixo na infraestrutura; a operação exige o grafo multimodal (U09.1) |
| BRT / corredor | corredor segregado no perfil; estações em canteiro com acesso de pedestre | idem, com velocidade própria do corredor | perfis INF-06; travessias de pedestre até a estação | médio: estação no canteiro e acessos |
| VLT / bonde | trilhos com geometria própria, na via ou em faixa dedicada; paradas | linhas sobre a rede de trilhos | **rede ferroviária própria**, que pode compartilhar o espaço da via ("uma ferrovia não pode ser reduzida a uma faixa visualmente diferente", tipologias §4.6.8); cruzamentos com a rede viária | alto: a rede de trilhos não existe; integração com junções |
| Metrô | trilhos subterrâneos, estações com acessos à superfície | linhas, frequência, capacidade, integração com a superfície | **túneis e estruturas subterrâneas** (estruturas especiais §6.6); terreno; estações que ocupam o subsolo e pontos da superfície | **alto**: depende de estruturas subterrâneas e de terreno ainda não escalonados para o EA |
| Trem urbano | via férrea em superfície ou elevada; estações | linhas, frequência, capacidade | rede ferroviária; estruturas elevadas; travessias | alto: rede ferroviária e estruturas |

**Perguntas da investigação** (cada uma com resposta fundamentada antes de fixar o escopo):
1. Qual é o conjunto mínimo de modais do EA? A direção cita ônibus, VLT e metrô. Trem e BRT estão "entre os pertinentes"?
2. Qual é o mínimo funcional de cada modal nos níveis de existência e operação?
3. Que capacidades compartilhadas servem a vários modais? Por exemplo: uma única rede ferroviária para VLT, metrô e trem; estações como entidade comum; integração com pedestres comum a todos.
4. Quais dependências já estão no plano e quais não têm marco? A rede ferroviária não tem marco no plano operacional **[Fato]**; o catálogo lista "escopo inicial de infraestrutura ferroviária" e "de pontes e túneis" como questões pendentes (catálogo §17) **[Fato]**.
5. Qual é o custo de cada modal e o risco para a qualidade do lançamento? Ordem de grandeza, sem números inventados.
6. Em que ordem desenvolver, para que cada etapa seja jogável?

#### 5.3.4 Dependências

| Dependência | Ônibus / BRT | VLT | Metrô | Trem | Fonte |
|---|---|---|---|---|---|
| **Rede viária** (Engenharia Viária) | sim (circula nela) | compartilha espaço e cruzamentos | só nos acessos de superfície | cruzamentos e passagens | S04 §3; catálogo INF-06 |
| **Rede ferroviária própria** (não existe) | — | sim | sim | sim | tipologias §4.6.8; catálogo §8.4 |
| **Estruturas subterrâneas e túneis** | — | eventual | **sim** | eventual | estruturas especiais §6.6; plano operacional U07 ("escalonar estruturas elevadas e subterrâneas conforme os marcos") |
| **Estruturas elevadas** | eventual (BRT) | eventual | eventual | frequente | estruturas especiais §3 e §5 |
| **Terreno** (`ITerrain`, ADR 0002; seção `TERR` do ADR 0008) | greide da via | greide da via e dos trilhos | profundidade, portais, acessos | greide e taludes | ADR 0002; ADR 0008 |
| **Rede de pedestres** | acesso às paradas | acesso às paradas | **acessos às estações** | acesso às estações | S04 §7.3; consolidação §4.2 |
| **Grafo operacional multimodal** (U09.1) | sim | sim | sim | sim | §5.0 (M3) |
| **Acessibilidade** (U09.3 / M6) | sim; espera depende da frequência (D-05) | idem | idem | idem | §5.1, §5.5 |
| **Lotes e ocupação** (S02, S03) | — | — | estações e acessos ocupam lotes ou áreas públicas | estações, pátios | S02, S03 |
| **Persistência** | seção nova para oferta e linhas | redes e oferta | redes, estruturas e oferta | idem | ADR 0008 (contêiner extensível); ADR próprio |

**Interpretações [Interp.]:**
- **Metrô e terreno:** o terreno real está escalonado para a Fase 3.5 e as estruturas subterrâneas para o U07, "conforme os marcos". Incluir o metrô no EA cria uma dependência que o plano atual não ordena. **Não** se propõe antecipar o U07. A investigação (§5.3.3, pergunta 4) deve dizer o que o metrô precisa do terreno e das estruturas no mínimo funcional.
- **M6 (mínimo estático):** ao propor "a pé e automóvel", a revisão 2 deixou o coletivo fora do U09.3. Com o coletivo obrigatório no EA, a acessibilidade por coletivo passa a ser exigida antes do lançamento. Como ela depende da espera e da frequência, isto é, do tempo, aproxima o M6 do D-05. Fica registrado para a decisão do M6; não altero aqui o mínimo do U09.3.
- **M3:** as quatro dimensões já comportam vários modos. A revisão 3 acrescenta que o grafo operacional precisa de **várias redes físicas** (viária, pedestre, ciclo, ferroviária), com pontos de transferência (paradas e estações), e não de uma rede viária com atributos de modo.

#### 5.3.5 Consequências documentais (pendências; nenhum documento alterado)

| Documento | Situação atual | Consequência |
|---|---|---|
| Modelo de Produto §10.2 | o escopo do lançamento cita "trânsito e acessibilidade em nível agregado", sem transporte coletivo **[Fato]** | incluir o transporte coletivo no escopo obrigatório do EA, com os três níveis |
| Plano Estratégico | não cita transporte coletivo no escopo; usa Cities: Skylines como referência de "transporte" (linha 24) **[Fato]** | registrar a direção e os marcos necessários |
| S04 §19 | Fase 3: "transporte coletivo simplificado, **se validado**"; Fase 3+: "transporte coletivo mais completo" **[Fato]** | o "se validado" contraria a direção; a evolução progressiva da Fase 3+ é compatível |
| Plano operacional (U07, U09, U10) | U07 escalona estruturas; U10 cita "transferências" **[Fato]**; não há marco para a rede ferroviária | criar marcos para as redes de transporte coletivo **depois** da investigação, sem antecipar o U07 automaticamente |
| Catálogo mestre §17 | "escopo inicial de infraestrutura ferroviária" e "de pontes e túneis" em aberto **[Fato]** | passam a ter prazo: antes de fixar o escopo do EA |
| ADR 0008 | contêiner `UWS1` com `NETW`, `TERR` e `LOTS` | redes e oferta de transporte coletivo exigirão seções novas por ADR próprio; o ADR 0008 não muda |

**[Rec.]** Atualizar esses documentos **depois** da investigação de viabilidade, para registrar um conjunto de modais fundamentado, e não apenas a intenção.


### 5.4 M8 — persistência e reprodutibilidade

**[Interp.]** Persistir entradas e recalcular só preserva a confiança se o recálculo for **reproduzível**. O caso "7/10 salvo, 6/10 ao reabrir sem mudança" seria perda de confiança.

| Alternativa | A favor | Contra |
|---|---|---|
| 1. Modelo determinístico; recalcular ao abrir | save pequeno; coerente com o ADR 0008 | exige determinismo de ponta a ponta e a mesma versão do modelo |
| 2. Persistir resultados com as entradas | o valor sobrevive à reabertura | duplica a verdade; risco de divergência |
| 3. Resultados com a versão do modelo; recálculo ou migração controlados | explica mudanças de versão | mais complexidade; precisa de política de migração |

- M8 **depende de M2** e de requisitos de reprodutibilidade (ver o selo de dependências de C2 §5.5, que inclui a versão do algoritmo).
- Não deve ser aprovado antes disso.
- **Observação [Interp.]:** os resultados do U09 dependem só de rede, regras e versão do algoritmo. A alternativa 1 se aplica a eles sem esperar M2. O problema real está no U10.
- O ADR 0008 não é alterado.

### 5.5 M6 — mínimo estático para o U09.3 (proposta para decisão)

| Item | Proposta | Natureza |
|---|---|---|
| Modos | **a pé** e **automóvel**; bicicleta só se o U09.1 tiver a rede cicloviária operacional | **[Rec.]** |
| Indicador 1 | oportunidades alcançáveis por célula, modo e limite de tempo T | **[Rec.]** |
| Indicador 2 | tempo mínimo de percurso entre células por modo (rede livre, sem congestionamento) | **[Rec.]** |
| Indicador 3 | diferença territorial: distribuição do indicador 1 entre células (por exemplo, a razão entre as células de maior e menor acesso) | **[Rec.]** |
| Valores de T | **decisão de produto**. Sugestão para avaliar em cenas de teste: um valor curto e um longo por modo (por exemplo, 15 e 30 minutos). **Sem fonte**: é ponto de partida, não referência | **[Hip.]** + **[Pend.]** |
| Oportunidades | enquanto não houver o K6 (empregos e matrículas publicados), usar **lotes ou área por uso do solo** como aproximação declarada, identificada na interface | **[Rec.]** |
| Critério de aceite | o resultado incremental é igual à reconstrução integral; o indicador muda de forma coerente ao abrir ou remover uma via de teste; a interface decompõe o valor (distância, rede, modo) | **[Rec.]** |

## 6. Contratos conceituais (somente C2 e U09)

Descrições de responsabilidade. **Não** são interfaces, classes, métodos nem eventos.

| # | Publicador → consumidor | Informação | Significado | Persistido | Derivado | Invalida | Atualização conceitual | Se atribuído a outro | Fase |
|---|---|---|---|---|---|---|---|---|---|
| K1 | rede física → S02 | `NetworkDelta` **proposto**: vias tocadas (antes, depois, removidas), linhagem (`Same`, `Split`, `Merge`, `New`), região suja | a rede declara o que mudou e de onde veio cada via; não declara efeitos em lotes | não | sim | toda `Change` confirmada, desfeita ou refeita | publicado na mesma transação; no Undo e no Redo, publica o **necessário para os consumidores chegarem ao estado de destino**, incluindo a linhagem, sem ser obrigatoriamente a inversão matemática do delta original. **Requisito:** o resultado incremental é igual à reconstrução integral (C2 I1–I3) | se o S02 comparasse a rede inteira: custo proporcional à cidade e perda da linhagem | **C2** (U08.4) |
| K2 | S02 → S03 e S04 | referência de frente e avaliação (válida, perdida, candidata; `NoValidFrontage`) | onde o lote encosta em qual via; **não** diz se há acesso nem conexão | a referência | a avaliação (com selo) | K1, comando de lote, regras, terreno | revalidação dos candidatos da região suja | se o S04 calculasse frente: duplicação da geometria territorial | **C2** (consumo pelo S04 no U09.2) |
| K3 | rede física → S04 | `NetworkDelta` (o mesmo K1, segundo consumidor) | idem | não | sim | idem | atualiza só os elementos tocados do grafo | reconstrução total só como referência de teste | **U09.1** |
| K4 | S03 → S04 | acessos de implantação (entradas de veículo, pedestre e serviço do lote ocupado) | decisão de projeto da ocupação (S03 §6.4); **não** é a frente | sim, quando existir layout | — | edição do layout | o S04 refaz os conectores do lote | se ficasse no `Lot`: um lote vazio teria acessos sem ocupação | **U09.2**; antes disso, o conector usa a frente como aproximação declarada **[Rec.]** |
| K5 | dono da partição → S04 | células de agregação e correspondência lote → célula | partição estável (S13 §3.3) | sim, pelo dono da partição | correspondência lote → célula | alteração da partição; criação ou edição de lote | transição coordenada (S13 §3.3) | se o S04 criasse a sua partição: zonas incompatíveis com Demografia e Economia | **U09.3** |
| K6 | Economia, S01 e serviços → S04 | oportunidades por local: quantidade e tipo, **sem horário** | o dono da atividade publica quanto e onde | no dono | — | abertura, fechamento, mudança de capacidade | recálculo das células dependentes | — | **U09.3** na forma mínima, ou aproximação (§5.5) |
| K7 | S04 → consumidores | acessibilidade estática por célula e modo; tempo entre células | o S04 publica; não escreve em outros domínios (S04 §2.2) | não | sim | K3, K5, K6 | recálculo incremental | — | **U09.3** |

**K4, gatilho × resultado:** a perda de uma frente (K2) ou a alteração de uma via **dispara a reavaliação** dos acessos e conectores do lote. Não os invalida automaticamente. O resultado pode ser:
- acesso mantido (por outra frente ou por servidão);
- acesso reduzido (só pedestre);
- acesso comprometido (S03 §11).

**K5, proprietário da partição:**
- **[Fato]** A matriz de propriedade atribui ao Território a geometria, a identidade e a linhagem das células (linha 42, "Proposto"). A arquitetura territorial repete isso. A revisão integrada lista o Território entre os "domínios transversais sem documento próprio" (linha 50). A unidade espacial mínima segue em aberto (matriz, questão 28; R-16).
- **Conclusão:** o responsável pela partição é **proposto, não formalmente definido**. Antes do U09.3, é preciso definir quem define, persiste e versiona a partição e quem calcula a correspondência lote → célula.
- **[Rec.]** A correspondência lote → célula é derivada (consulta espacial) e não precisa de dono persistente.
- **[Pend.]** Esta consolidação não cria o proprietário.

**Fora desta rodada:** contratos de demanda, segmentos, horários, presença (D-03) e carga (U10). Os contratos das **redes físicas de transporte coletivo** (trilhos, estações, corredores) e da oferta operacional também ficam fora: dependem da investigação da §5.3.3. Com a revisão 3, eles deixam de ser "U10 ou depois" e passam a ser **necessários antes do EA**.

### 6.1 Rede → lote → acesso → conexão → acessibilidade

| Mudança na rede | Afeta lotes (S02) | Afeta acessos (S03) | Afeta o grafo operacional (S04) |
|---|---|---|---|
| mover ou remodelar via (`Same`) | se a geometria deixar de sustentar a frente | reavaliação, se a entrada deixar de tocar a via | geometria, comprimentos, movimentos nas junções tocadas |
| dividir via (`Split`) | frentes passam aos descendentes pela linhagem | acessos seguem o descendente | nós e trechos novos |
| fundir vias (`Merge`) | a frente segue o sobrevivente | idem | trechos e nós removidos |
| remover via | frente perdida (referência preservada) | reavaliação; possível acesso comprometido (S03 §11) | trechos removidos; conectores reavaliados |
| via nova (`New`) | frente **candidata** (nunca automática) | — | trechos novos |
| mudar perfil (sentido, faixas, modos) | nenhum efeito geométrico **[Interp.]** | reavaliação (acesso de veículo numa via só de pedestres) | permissões e capacidades |

**Sem reavaliação total [Rec.]:**
- **lotes:** candidatos pela região suja (K1) e pelo índice espacial (C2 §5.1);
- **grafo:** só os elementos do K1;
- **acessibilidade:** só as células cujo tempo passa por elementos tocados; a primeira versão pode ser recálculo integral **medido**.

**A preservar para revalidação incremental:**
- linhagem;
- referências de frente;
- revisões do selo;
- correspondência elemento → célula.

**Undo/Redo:**
- restaura referências de frente e avaliações (C2 I2);
- grafo e acessibilidade são derivados e voltam por recálculo, com o mesmo resultado.

**Equivalência:** para cada revisão, o resultado incremental é igual à construção do zero (grafo, conectores, acessibilidade), como C2 I1 e I3.

## 7. Relação com os Sistemas 02, 03, 09 e 13

**Nomes oficiais:**
- 02 · Gestão fundiária e parcelas;
- 03 · Lot Layout e implantação;
- 09 · Propriedade e agentes urbanos;
- 13 · Simulação multiescala.

**Demografia** e **Território** são domínios transversais sem documento próprio (revisão integrada, linha 50).

- **S02:** dono da frente e da relação fundiária de acesso (servidão, passagem). Não recebe campos de mobilidade. **[Fato]** §3.5 e §3.6.
- **S03, `accessPoints[]`:**
  - **[Fato]** O S03 §6.4 trata de "acessos internos" (rua–construção, rua–estacionamento, carga). O S03 §11 diz que "o Sistema 03 registra a organização espacial e fornece informações sobre os acessos internos". O S03 já se declara publicador.
  - **[Rec.]** O `accessPoints[]` do Plano §4 pertence ao layout do S03, não ao `Lot` (M10).
  - **Distinções:**
    - frente (S02);
    - acesso físico de uma ocupação (S03, com servidões do S02);
    - entrada de edificação (S03 / S01);
    - conexão com a rede (S04);
    - acessibilidade (S04).
- **S09:**
  - **[Interp.]** A restrição do S09 §15.4 (patrimônio e direitos de passagem) é **compatível**: as atividades e os horários vêm da Economia, do S01 e dos serviços (matriz, linhas 89 e 92), não do S09.
  - **Separação:**
    - entidades e agentes (S09 e outros) existem;
    - decisões e horários são publicados pelo dono da atividade, por meio da Economia quando a decisão for de um agente;
    - atividades geram a necessidade de deslocamento;
    - a demanda é calculada pelo S04;
    - as consequências retornam aos donos.
  - **Mínimo antes do U09:** nada do S09. Servidões chegam pelo S02.
  - **No U10:** reavaliar sem ampliar o S09.
- **S13 e domicílios:**
  - domicílio, família, residente e agente não se equivalem (S13 §5.2);
  - **segmento** (termo desta proposta, não do S13) é a partição da população agregada de uma célula;
  - **célula** é a partição territorial (S13 §3.3).
  
  **[Rec.]** O S04 consome segmentos por célula, publicados pela Demografia, sem domicílios como entidades (M5). O individual é exceção explicativa (§4.1).

## 8. Matriz final M1–M10

**Legenda das colunas:**
- **Direção:** orientação arquitetural consolidada (não é aprovação).
- **Produto:** decisão de produto ainda necessária.
- **Dep. doc.:** dependência documental.
- **Dep. téc.:** dependência técnica.
- **Aprovação:** precisa de aprovação do responsável.

| Decisão | Orientação consolidada | Fase limite | Direção | Produto | Dep. doc. | Dep. téc. | Aprovação | Situação | Pergunta pendente |
|---|---|---|---|---|---|---|---|---|---|
| M1 | agregado por segmento e célula; individual seletivo derivado | U10 | sim | não | S13 §5 | segmentos (Demografia), K5 | sim | **Direção favorável** | definição dos segmentos |
| M2 | dia típico por tipo de dia, em intervalos, desacoplado do relógio | téc.: U10 / gov.: U09 | parcial | sim (calendário) | **D-05 "antes da Fase 3"** | — | sim | **Em investigação** | as nove questões da §5.1; qual dos dois caminhos de governança |
| M3 | quatro dimensões distintas (§5.0) | grafo: U09.1; demanda: U10 | sim | não | S04 §6.1 e §7 | — | sim | **Direção favorável** | quais classes de veículo o U09.1 precisa |
| M4 | distribuída + vocabulário comum | U10 | sim (princípio) | não | matriz, linhas 89, 92 e 244 | publicadores de escolas e saúde | sim | **Em investigação** | quem publica horários de escolas e saúde |
| M5 | domicílio como dimensão do segmento | Fase 5 | sim | não | S13 §5.2 | — | depois | **Adiada** | — |
| M6 | mínimo estático da §5.5; o resto no U10 | estático: U09.3 | sim | **sim (valores de T)** | Modelo de Produto §10.2 | K5, K6 (ou aproximação) | sim | **Direção favorável**; pronta quando T e os modos forem escolhidos | valores de T; bicicleta no U09 |
| M7 | **transporte coletivo obrigatório no EA**; existência e operação básica no EA; simulação avançada progressiva (§5.3) | conjunto de modais: antes de fixar o escopo do EA | sim | **definida pelo responsável** (presença); pendente (conjunto de modais) | Modelo de Produto §10.2, Plano Estratégico, S04 §19, U07, catálogo §17 (§5.3.5) | M3, U09.1, terreno, estruturas, rede de pedestres (§5.3.4) | sim, para o conjunto de modais e o mínimo funcional | **Direção de produto estabelecida pelo responsável**; escopo por modal **em investigação** | quais modais entram no EA e com que mínimo funcional |
| M8 | determinismo + versão do modelo; sem formato nesta rodada | U10 | parcial | não | ADR 0008 | **M2** | sim | **Dependente** | requisitos de reprodutibilidade |
| M9 | revisar o S04 §3.2 e §20 em trabalho separado | U09.0 | sim | não | — | — | sim (autorizar) | **Direção favorável** | quando autorizar |
| M10 | `Lot` de C2 sem `accessPoints[]`; S03 como dono | parte A: U08.1; resto: U09.2 | sim | não | Plano §4 | — | sim | **Pronta para decisão** (parte A) / **Direção favorável** (S03) | — |

Nenhuma decisão está aprovada.

## 9. Decisões que dependem do responsável

| # | Decisão | Alternativas | Recomendação | Decidir agora | Adiar | Bloqueia |
|---|---|---|---|---|---|---|
| 1 | M10 (parte A): `Lot` de C2 sem `accessPoints[]` | incluir no `Lot` / deixar no S03 | deixar no S03 | o U08.1 fica sem ambiguidade diante do Plano §4 | a ambiguidade chega à implementação | **C2** |
| 2 | Semântica do estado de C2 (não é M) | manter `SemAcesso` / `NoValidFrontage` + `RequiresOtherSystemAnalysis` com o significado da §4.2 | adotar, com revisão documental autorizada da proposta C2 e do Plano antes do U08.1 | coerência desde o primeiro save | o significado entra no formato e na interface | **C2** |
| 3 | M7: **registrada** (revisão 3). Pendente: autorizar a investigação de viabilidade por modal (§5.3.3) | agora / junto do U09.0 | **agora**, porque define o escopo do EA e as dependências de terreno e estruturas | evita descobrir tarde a falta de infraestrutura | o escopo do EA fica sem base | escopo do EA; não bloqueia C2 |
| 7 | Atualizar Modelo de Produto, Plano Estratégico e S04 §19 com a direção do M7 | agora / depois da investigação de viabilidade | depois da investigação, para registrar um conjunto de modais fundamentado | — | os documentos continuam sem o transporte coletivo no EA | documental |
| 4 | Situação de D-05 diante do U09 | resolver D-05 antes do U09 / revisar a exigência para "antes do U10" | segunda opção, com a justificativa técnica da §5.1, se o responsável concordar | define a liberação formal do U09 | o U09 fica formalmente bloqueado | **U09** (formal) |
| 5 | M9: autorizar a revisão do S04 | agora / junto do U09.0 | junto do U09.0 | — | sem efeito em C2 | U09 (documental) |
| 6 | M6: valores de T e modos | §5.5 | a pé e automóvel; T a escolher após cenas de teste | dá critério de aceite ao U09.3 | sem efeito em C2 | U09.3 |

**Não incluídas por falta de evidência:**
- M4 (falta identificar publicadores);
- M2 (questões abertas);
- M8 (depende de M2);
- M1, M3 e M5 (direção favorável sem urgência).

## 10. Questões em aberto

1. As nove questões temporais (§5.1) e a situação de governança de D-05.
2. Publicadores dos horários de escolas e saúde; jornadas e serviços urbanos a confirmar.
3. Dono formal da partição em células (Território sem documento próprio; R-16).
4. Consolidador da população presente (D-03).
5. Contrato de geração da demanda de mercadorias (S04 §7.5).
6. Conjunto de modais do EA e mínimo funcional de cada um (§5.3.3).
7. Conector lote → rede antes do layout do S03 (frente como aproximação declarada).
8. Requisitos de reprodutibilidade para M8.
9. Transporte acessível como oferta e restrição de rede.
10. Valores de T e presença da bicicleta no U09.3.
11. Organização das estruturas subterrâneas e do terreno real diante do metrô e do trem, sem antecipar o U07 automaticamente (§5.3.4).
12. Acessibilidade com transporte coletivo: a espera depende da frequência e, portanto, do tempo (D-05). O mínimo estático do U09.3 (M6) pode precisar de revisão (§5.3.4).
13. Persistência das redes de transporte coletivo e da oferta: seções novas no `UWS1` por ADR próprio.

## 11. Fontes e rastreabilidade

**Do projeto** (em `C:/dev/urbanworks/desenvolvimento/docs`):
- `sistemas/04-mobilidade-e-transporte.md` §2.2, §3.1, §3.2, §4.3, §6.1, §7, §8.5, §8.6, §10, §11, §16, §17.1, §19, §21.3, §22
- `sistemas/02-gestao-fundiaria-e-parcelas.md` §3.5, §3.6, §6.6, §11.4
- `sistemas/03-lot-layout-e-implantacao.md` §6.4, §7.4, §11
- `sistemas/09-propriedade-e-agentes-urbanos.md` §5.1, §10, §15.4
- `sistemas/13-simulacao-multiescala.md` §1.2, §3.3, §5.1–§5.4, §6
- `02-modelo-de-produto.md` §3.3, §5.1, §10.2
- `00-plano-estrategico.md` §4 (Lote), §5.8, §8
- `referencias/matriz-de-propriedade-de-dados.md`, linhas 42, 63, 72–76, 79, 89, 92, 104, 244, questão 28
- `referencias/matriz-de-integracao.md` (I-004, I-012, I-040 a I-051)
- `referencias/revisao-integrada-dos-sistemas.md` (linha 50; R-03, R-12, R-16; D-03, D-05; sequência, item 6)
- `referencias/arquitetura-territorial-e-integracao-regional.md` (células)
- `decisoes/0003`, `decisoes/0008`, `decisoes/0009`
- `propostas/c2-fundacao-territorial/00-relatorio-consolidado.md` §4.2, §4.4, §5.1, §5.3–§5.5
- `propostas/sistema-04-mobilidade/00-relatorio-investigacao.md`
- `produto/infraestrutura/00-catalogo-mestre-infraestrutura.md` (INF-06; §8.3, §8.4; §17, questões pendentes)
- `produto/infraestrutura/01-tipologias-e-referencias.md` §4.6
- `produto/infraestrutura/04-estruturas-especiais.md` §6.6
- `plano-operacional-de-desenvolvimento.md` (U07, U09, U10)
- `sistemas/04-mobilidade-e-transporte.md` §7.2, §7.3, §10, §19

**Código:**
- `Application/SimulationClock.cs`
- `packs/usa/roads.json`
- ausência de `Urbanworks.Core/Network` e de código de demanda ou operação

**Externas:** as do relatório original. Nada novo foi pesquisado.
