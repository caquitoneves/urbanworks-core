# Sistema 04 · Matriz de dependências e decisões, com rascunhos documentais

> **Situação:** investigação documental (16/12/2026). Nada aqui é aprovação.
> - As direções preferenciais do responsável são **orientações de investigação**.
> - As decisões formais ficam com ele: revisão do ADR 0002, situação de D-05, ADR de persistência de mobilidade, envelhecimento no EA, marco de estruturas e M1–M10.
> - Os rascunhos das §5 e §6 **não** alteram o ADR 0002 nem o ADR 0008.
>
> **Base:** [relatório 03](03-investigacao-arquitetural.md) e [Anexo A](03-anexo-a-ciclo-de-vida.md).
>
> **Marcadores:**
> - **[Fato]**;
> - **[Interp.]**;
> - **[Hip.]**;
> - **[Rec.]**;
> - **[Direção do responsável]** (orientação, não decisão);
> - **[Pend.]**;
> - **[Limitação]**.

## 1. Resumo

1. Das 16 pendências, **nenhuma bloqueia investigação documental**. Bloqueiam **implementação**:
   - revisão do ADR 0002;
   - D-05 (formalização do U09 e do U10);
   - ADR de persistência de mobilidade;
   - marco de estruturas;
   - dono da condição dos ativos (só para a dinâmica de desgaste).
   
   Cinco estão **prontas para decisão** com o material atual: itens 3 (direção), 7, 11 (parcial), 14 e 16 (§2).
2. **Correção ao relatório 03 sobre cotas** [Fato]. O código é mais matizado do que o relatório afirmou:
   - **(a)** a **identidade de conexão já é 3D**: ponto em planta + cota de projeto (`Sketchbook.cs:97,138`);
   - **(b)** um cruzamento em cotas diferentes é **recusado de propósito** ("Desnível sem estrutura validada", `RoadConnections.cs:86`);
   - **(c)** a suposição de chão = 0 está no **encaixe e nas guias da interação** (`RoadConnections.cs:22,44`; `AlignmentGuides.cs:63`) e nas **rotatórias** (`Sketchbook.cs:133`; `Roundabout.cs:96`).
   
   A dívida é menor e mais localizada. A dependência concreta continua: estruturas e conexões não coplanares exigem a semântica da §5 antes de implementar. (A linha 63 citada no pedido pertence a `AlignmentGuides.cs`, não a `RoadConnections.cs`.)
3. **D-05:** o contrato temporal mínimo tem cinco elementos (§4):
   - instante lógico;
   - passo;
   - calendário de tipos de dia;
   - conjunto de períodos;
   - cadência por sistema.
   
   O U09.1–U09.3 e a validação de linhas avançam sem eles; a demanda, a espera por período, a presença e o desgaste não.
4. **Persistência:** o `UWS1` v1 já tem um campo de **versão do contêiner** (ADR 0008 §1). A "UWS2" pode ser a **mesma assinatura com versão 2** ou uma assinatura nova (decisão do ADR). As seções candidatas seguem o dono do dado. A estrutura física (ponte, túnel) é da **infraestrutura física** (Core viário, matriz, linha 50), não do S04 (§6).
5. **Auditoria documental:** **não há uma árvore canônica única** hoje (§7).
   - O `main` local e o `origin/main` divergiram a partir de `cdfb803`. O local tem o M4.3 (`9542f5d`), que nunca foi enviado; o remoto tem a visão do jogo (PR #1, 13 commits).
   - A diferença não é perda nem desgovernança: o PR foi aceito. O que falta é a integração entre as duas linhas.
   - A direção "cidade que envelhece" não tem registro.
6. **Ciclo de vida, opção B:** a evidência aponta a **infraestrutura física (Engenharia Viária / Core viário)** como dona dos dados físicos das vias e estruturas (matriz, linha 50, **aprovada**). Mas a Engenharia Viária não é sistema simulado. Quem executa o desgaste fica entre três alternativas (§8).

## 2. Matriz de dependências e decisões (as 16 pendências)

**Legenda:**
- **Impl.:** bloqueia implementação, e de quê.
- **Inv.:** bloqueia investigação.
- **Paralelo:** o que pode ser investigado já.
- **Decidir agora?:** se há material suficiente para decidir (não se decide nesta rodada).

| # | Pendência | Impl. (domínio) | Inv. | Paralelo | Decidir agora? |
|---|---|---|---|---|---|
| 1 | Revisão do ADR 0002 (terreno natural × greide × conexão) | **sim**: U07.0 (nota do greide), estruturas, conexões não coplanares, metrô, elevados | não | semântica (§5); inventário de código; casos de teste | **quase**: rascunho na §5; falta a escolha do responsável sobre o greide padrão na criação (§5.4) |
| 2 | D-05 (modelo temporal) | **sim**: formalização do U09 (governança) e do U10; oferta por período; desgaste; orçamento por ciclo | não | contrato mínimo (§4); vocabulário de períodos; impacto por sistema | **parcial**: os cinco elementos podem ser decididos; as granularidades precisam de protótipo |
| 3 | ADR de persistência de mobilidade | **sim**: qualquer entidade de mobilidade persistida | não | rascunho (§6) | **direção** sim (o responsável já indicou); o texto do ADR ainda não |
| 4 | Dono da condição física dos ativos de mobilidade | **sim**: só a dinâmica de desgaste (opção B) | não | §8.1 | **não**: depende do item 15 e da posição da Engenharia Viária |
| 5 | VLT em rua compartilhada no EA | **sim**: junção mista e embutimento | não | requisitos de junção mista (marco de estruturas e U05) | **não**: falta estimar a junção mista com mais detalhe |
| 6 | Elevado e superfície do metrô no EA | sim: escopo do metrô | não | requisitos no marco de estruturas | **não**: depende do marco de estruturas |
| 7 | Trem urbano no EA | sim: escopo | não | — | **sim**: a evidência do relatório 02 §6 é suficiente para uma decisão de produto |
| 8 | Marco de estruturas no plano | **sim**: elevados, túneis, metrô, pontes rodoviárias | não | requisitos (§3, linha 1) | **não**: precisa do levantamento de requisitos |
| 9 | Publicadores de horários de escolas e saúde (M4) | **sim**: U10 | não | levantar donos candidatos (Economia, serviços públicos, governança) | **não**: falta o dono documental |
| 10 | Dono formal da partição em células | **sim**: U09.3 com agregação por célula | não | o Território ainda não tem documento (revisão integrada, linha 50) | **não** |
| 11 | Perfis de mobilidade reduzida no EA | sim: rede de pedestres e acessibilidade | não | lista de perfis candidatos e atributos de aresta | **parcial**: dá para decidir "pelo menos um perfil sem degraus" |
| 12 | M1–M10 | por item (consolidação, revisão 3, §8) | não | — | por item; nenhuma aprovada |
| 13 | Envelhecimento da mobilidade no EA (A/B/C) | sim: escopo do EA | não | §8 | **não**: o responsável pediu esclarecer os cinco pontos antes |
| 14 | Registro da "cidade que envelhece" | não | não | — | **sim**: só falta escolher o documento de destino (§7.3) |
| 15 | Fundamento comum de ciclo de vida (S01, S06, S04) | sim: ADR de idade e condição | não | vocabulário comum sem classe universal (§8.2) | **não** |
| 16 | Divergência de fase S06 (3) × S01 (5) × S04 (sem fase) | não diretamente | não | — | **sim**: as fases podem divergir legitimamente, se o fundamento comum servir à mais cedo (Anexo A §A.1) |

## 3. Sequência de investigação paralela

**Três ordens diferentes:**
- **Investigação:** o que estudar primeiro (abaixo).
- **Implementação:** o que codificar primeiro (relatório 03 §15).
- **Dependência técnica obrigatória:** sem A, B não funciona (relatório 03 §7.1).

Uma investigação pode vir antes da sua dependência técnica; uma implementação, não.

| Pode começar já | Espera decisão formal | Só depois de outra investigação |
|---|---|---|
| 1. Requisitos do marco de estruturas: posição vertical, elevado, subterrâneo, portais, estações, conexões em cotas diferentes, envoltórias | implementação de estruturas → revisão do ADR 0002 | estimativa do marco de estruturas → requisitos (1) |
| 2. Proposta de ADR de persistência de mobilidade (§6) | escrita final do ADR → direção do responsável (já dada) + item 4 para a condição | campos de condição → ADR de idade e condição |
| 3. Contrato temporal mínimo (§4) | formalização do U09 e do U10 → D-05 | granularidade dos períodos → protótipo de medição |
| 4. Semântica do ADR 0002 (§5) | alteração do ADR → responsável | estimativa do U07.0 revisado → semântica (4) |
| 5. Auditoria documental (§7) | integração das linhas do git → responsável | — |
| 6. Ciclo de vida, cinco pontos (§8) | escopo do envelhecimento no EA → item 13 | custo da opção B → itens 4 e 15 |
| 7. Rede de pedestres: modelo derivado das calçadas + elementos explícitos, **independente de C2** para investigação e protótipo | persistência dos elementos pedonais explícitos → ADR de persistência | ligação lote → calçada definitiva → referência de frente de C2 (U08.4/U08.5) |

**Discriminação para pedestres** [Direção do responsável: não bloquear por C2]:
- **Do S04:** grafo pedonal, semântica de travessia, perfis de caminhada, acessibilidade.
- **De C2:** lote, frente, `NetworkDelta` viário, índice.
- **Compartilhado:** `ITerrain` (U07.0) e o padrão de delta.

A rede derivada das calçadas e das travessias (`JunctionPatch`, `Crosswalk`) **não depende de C2** e pode ser investigada e prototipada antes. Só a ligação lote → rede usa a frente de C2.

## 4. Esclarecimento de D-05: contrato temporal mínimo

### 4.1 O que existe

- **[Fato]** O D-05 (Produto e Core, Fase 3) e o R-12 (prioridade alta) registram a divergência "ciclo semanal × passo de 1 minuto". Prazos (05, 09), cadências (06, 10) e transições (13) dependem dele.
- **[Fato]** A matriz de propriedade (linha 252) propõe um "passo fixo de 1 minuto de jogo"; o S04 "ainda precisa validar estabilidade e subpassos".
- **[Fato]** O ADR 0003 §1: passos fixos de tempo de jogo, agendador na Fase 3, **frequência própria por sistema**.
- **[Fato]** O `SimulationClock` atual é só o relógio do HUD.
- **[Fato]** A matriz de integração (§12): todas as relações periódicas e de fronteira "dependem da decisão D-05".

### 4.2 Contrato temporal mínimo (proposta)

| Elemento | Conteúdo | Dono |
|---|---|---|
| **T1 · Instante lógico** | tempo de jogo persistido, monotônico, independente do FPS | Core (`SimulationClock`) |
| **T2 · Passo** | unidade mínima do relógio (1 minuto proposto); os domínios **não** recalculam a cada passo | Core |
| **T3 · Calendário** | data, dia da semana e **tipo de dia** (útil, sábado, domingo, feriado do pacote regional) | Core + pacote regional (feriados) |
| **T4 · Conjunto de períodos** | intervalos nomeados do dia por tipo de dia (por exemplo, pico manhã, entrepico, pico tarde, noite), **vocabulário comum** usado pela oferta, pela demanda e pelos horários de atividades | Core (vocabulário); o pacote ou a configuração define os valores |
| **T5 · Cadência por sistema** | cada sistema declara sua frequência (ADR 0003) como múltiplo do passo; o agendador distribui | agendador (Fase 3) |

**Resolução proposta do R-12 [Interp.]:** "ciclo semanal" e "passo de 1 minuto" não competem.
- O passo é a **granularidade** do relógio (T2).
- O ciclo semanal é uma **cadência** de domínio (T5).
- O dia típico por tipo de dia (T3 + T4) é a **base de cálculo agregado** da mobilidade.

Os resultados são recalculados na cadência do S04 ou quando a rede ou a oferta mudam, e lidos no horário corrente.

### 4.3 O que avança sem D-05 completo e o que precisa dele

| Avança sem D-05 | Precisa de D-05 completo |
|---|---|
| U09.1 grafo multimodal; U09.2 conectores; U09.3 acessibilidade estática (sem período) | demanda por período (U10); escolha modal com horário |
| rede de pedestres; paradas e estações (geometria e acessos) | espera e transferência **por período** |
| validação topológica de linhas | horários de atividades (M4) e janelas |
| padrão de serviço com **um período "típico"**, já no esquema T4 (relatório 03 §9) | presença por intervalo (D-03) |
| persistência do padrão de serviço, se ele referenciar um conjunto de períodos (o "típico" é um conjunto de tamanho 1) | desgaste e manutenção (cadência T5); orçamento por ciclo |

**[Limitação]** A formalização do U09 continua dependendo da situação de D-05 por **governança**: a revisão integrada põe o D-05 "antes da Fase 3". A tabela mostra só a independência **técnica**.

## 5. Rascunho de semântica para a revisão do ADR 0002 (sem alterar o ADR)

### 5.1 Conceitos

| Conceito | Definição | Persistido? | Quem altera |
|---|---|---|---|
| **Terreno natural** | superfície do mundo, `ITerrain.HeightAt(p)` | sim (`TERR`, ADR 0008 §4) | só operações de terreno (terraplenagem, Fase 3.5+) |
| **Greide de projeto** | cota de projeto ao longo do eixo de cada elemento linear (via, trilho, caminho) | sim, com o elemento (`VerticalProfile`, gravado na UWR **[Fato]**) | só comandos do elemento; **nunca** recalculado do terreno |
| **Relação vertical** (derivada) | em nível (greide ≈ terreno, dentro de tolerância), elevado (greide > terreno + folga) ou subterrâneo (greide < terreno − cobertura) | **não**: derivada | — |
| **Estrutura** | entidade que sustenta ou envolve o elemento quando a relação não é "em nível" (viaduto, ponte, túnel, portal) | sim, quando existir | comandos de estrutura |
| **Conexão entre elementos** | coincidência em **planta e cota de projeto** no mesmo ponto; cruzar em planta com cotas diferentes **não** conecta | sim (topologia) | comandos de rede |
| **Grandezas derivadas** | declividade, corte, aterro, cobertura, altura livre | **não** | — |

**Regra proposta para o texto do ADR 0002 §1:**
- Onde hoje se lê "perfil da rua … calculado a partir do `ITerrain`", passa a valer: o terreno **informa** a proposta (sugestão de greide na criação) e a **validação** (cobertura, altura livre, corte e aterro).
- O greide de projeto **é dado do elemento**.

Isso alinha o ADR 0002 ao código e à condição do ADR 0008.

### 5.2 O que o código já faz certo [Fato]

- **Identidade de conexão 3D:** `Sketchbook.NearestEndpoint` compara a cota (`:97`); `ConnectionId` exige a mesma elevação (`:138`).
- **Recusa de desnível sem estrutura:** `RoadConnections.cs:86–90` ("Desnível sem estrutura validada", `GradeConflict`). É coerente com a semântica; o que falta é a estrutura que tornaria o desnível válido.

### 5.3 O que muda no código quando autorizado (inventário, sem implementar)

| Local | Hoje | Com a semântica |
|---|---|---|
| `RoadConnections.cs:22` (`SnapToRoad` → `NearestEndpoint(input, 0, …)`) | encaixa só em pontas na cota 0 | encaixa na cota do **nível de trabalho** ou do candidato |
| `RoadConnections.cs:44` (`FindAxis`) | ignora eixos fora da cota 0 | considera a cota de projeto do eixo |
| `AlignmentGuides.cs:63` | guias só na cota 0 | guias por nível |
| `Sketchbook.cs:133` e `Roundabout.cs:96` | rotatória só na cota 0 e greide 0 | rotatória "em nível" relativa ao terreno, **ou** restrição mantida e documentada como escopo atual |
| `RoadConnections.cs:86` | recusa todo desnível | aceita desnível com estrutura validada (marco de estruturas) |
| `SketchView.cs:28` (plano em y = 0), `SurveyOverlay`, malha do chão | chão plano | projeção e sobreposição sobre o terreno (C2 U07.0) |
| `VerticalProfile` padrão 0 na criação | greide 0 | greide sugerido = terreno no traçado (**[Pend.]**: decisão de interação) |

**Equivalência exigida:** com `FlatTerrain(0)`, todo comportamento acima deve ser **idêntico** ao atual. É o mesmo critério do U07.0 em C2 §10.5.

### 5.4 Pontos que o responsável decide

1. O greide padrão na criação segue o terreno ou começa em 0?
2. "Em nível" tem tolerância fixa ou por tipo de elemento?
3. Rotatórias fora do nível do terreno ficam fora do escopo do EA?
4. O conceito de **nível de trabalho** na interação (para encaixe e guias em cotas diferentes) pertence ao ADR ou a uma especificação de interface?

## 6. Rascunho de proposta de ADR: persistência de mobilidade (sem alterar o ADR 0008)

**Título proposto:** "Persistência de mobilidade e infraestrutura física adicional: contêiner versão 2".

**Situação:** rascunho de investigação; nomes de seção são candidatos.

### 6.1 Contexto (fatos do ADR 0008)

- O `UWS1` tem cabeçalho com assinatura, **versão do contêiner** (`uint16` = 1) e `flags` (§1).
- A versão 1 aceita exatamente `NETW`, `TERR` e `LOTS`, todas obrigatórias, em ordem canônica. Seção desconhecida ou duplicada é recusada. Não há seções opcionais (§1, §3).
- Seções opcionais "podem ser introduzidas no futuro, com versão nova do contêiner" (§3).
- Política P1: sempre gravar a versão vigente; o arquivo antigo nunca muda na leitura; a migração só ao salvar (§10).
- Cada seção tem versão de esquema própria (§9). O `NETW` carrega a UWR intacta.

### 6.2 Decisões a propor

**D1 · Versão do contêiner.**
- Opções: **(a)** mesma assinatura `UWS1` com `versão = 2`; **(b)** assinatura nova `UWS2`.
- **[Rec.] (a):** o ADR 0008 criou o campo para isso; a assinatura identifica a família, a versão identifica a estrutura.
- "UWS2" passa a ser o apelido da versão 2.

**D2 · Seções candidatas e donos**:

| Candidata | Conteúdo | Dono do dado | Ritmo de mudança |
|---|---|---|---|
| `NETW` | rede viária (UWR) | Core viário | inalterada |
| `TERR` | terreno natural | Território / Core | inalterada |
| `LOTS` | lotes | S02 (C2) | inalterada |
| `STRC` | estruturas (pontes, viadutos, túneis, portais) e suas relações "carrega" | **infraestrutura física** (Engenharia Viária / Core viário, matriz, linha 50) | edição da rede |
| `RAIL` | rede ferroviária: trechos, nós, AMVs com movimentos, greide, embutimento numa via (`roadId` + intervalo + linhagem) | infraestrutura física; o S04 opera | edição da rede |
| `PEDX` | elementos pedonais **explícitos**: caminhos, travessias no meio da quadra, passarelas, circulação vertical | infraestrutura física (geometria) | edição |
| `STOP` | paradas e estações: plataformas, acessos, modelo, referência à rede | S04 (ponto de serviço) com geometria física | edição |
| `SERV` | linhas, itinerários, padrões de serviço (referência a um conjunto de períodos T4), estado da linha (ativa ou suspensa com motivo) | **S04** (oferta) | política, frequente |

**Alternativas de agrupamento a avaliar:**
- `PEDX` dentro de `STRC` ou de uma seção de "infraestrutura física adicional";
- `STOP` dividido em geometria física × ponto de serviço.

**[Interp.]** A divisão física × oferta é a mais importante: muda por motivos e ritmos diferentes.

**D3 · Obrigatórias × opcionais.**
- Opções: **(a)** todas obrigatórias, gravadas vazias quando não há conteúdo; **(b)** classificação opcional ou ignorável.
- **[Rec.] (a):** mantém a semântica do ADR 0008 ("ausência" = arquivo antigo) e a validação simples.

**D4 · Identidade:**
- um contador monotônico por seção (`nextRailId`, `nextStopId`, `nextLineId`, `nextStructureId`…), nunca reutilizado, gravado mesmo sem entidades (como `nextLotId`, ADR 0008 §5);
- propostas não consomem IDs.

**D5 · Referências entre seções:**
- por ID estável;
- referências à rede viária ou ferroviária seguem a linhagem (padrão de C2 §5.4);
- na leitura, referência a ID inexistente = **recusa do arquivo** (integridade).
- A invalidade **semântica** (linha interrompida) não acontece em save consistente; se surgir por mudança de algoritmo, a linha abre **suspensa com diagnóstico**, nunca é apagada.

**D6 · Ordem canônica e determinismo:** `NETW`, `TERR`, `LOTS`, `STRC`, `RAIL`, `PEDX`, `STOP`, `SERV`. Serialização determinística por ID crescente, como no ADR 0008.

**D7 · Compatibilidade:**

| Arquivo | Abertura | Ao salvar |
|---|---|---|
| UWR1–UWR6 | como no ADR 0008 + mobilidade vazia | versão 2 com seções vazias |
| `UWS1` v1 | rede, terreno e lotes + mobilidade vazia | versão 2 |
| `UWS1` v2 | completo | versão 2 (idempotente) |
| versão > suportada | **recusa** com mensagem | — |

A migração nunca altera as seções antigas: **equivalência semântica** de `NETW`, `TERR` e `LOTS` depois de salvar.

**D8 · Condição de ativos (ciclo de vida):**
- **não** reservar campos (D-04b; proposta de ADR de idade);
- quando aprovada, entra como **versão nova do esquema** da seção do dono do ativo.

**D9 · Integridade e gravação:** as mesmas do ADR 0008 (SHA-256 sobre o conteúdo, gravação atômica com flush e verificação do temporário).

**D10 · Ferramentas:** o extrator de `NETW` (pré-requisito do P1) passa a extrair também as seções novas para *dumps*.

### 6.3 Critérios de aceitação candidatos

- ida e volta byte a byte;
- abrir e salvar sem alteração = mesmos bytes;
- UWR1–UWR6 e `UWS1` v1 abrem e salvam como v2 com equivalência semântica;
- versão desconhecida recusada;
- referência quebrada recusada sem estado parcial;
- derivados (grafos, acessibilidade) recalculados iguais depois da reabertura;
- uma linha suspensa permanece suspensa e com o mesmo motivo.

### 6.4 Pontos abertos do rascunho

1. Se `STRC` e `PEDX` pertencem à infraestrutura física (território) ou à mobilidade: a fronteira entre persistência territorial e de mobilidade (relatório 03 §8.3).
2. Se o ADR cobre também pontes e viadutos **rodoviários** (que usam `STRC`). Se sim, o título deixa de ser só "mobilidade".
3. Limites numéricos provisórios, por seção.
4. Relação com o ADR de idade e condição (D8).

## 7. Auditoria de consistência documental

### 7.1 Situação do git (somente leitura)

| Referência | Commit | Conteúdo exclusivo |
|---|---|---|
| `main` local (base e cópia de desenvolvimento) | `9542f5d` (14/12, 11:47) | sinalização M4.3, HUD, ADR 0007, especificações de marcações, plano operacional (12 arquivos de docs) |
| `origin/main` | `a002e67` (14/12, 20:16), merge do PR #1 | `docs/produto/visao-do-jogo.md`, `docs/produto/README.md`, links em `docs/README.md` e `docs/02-modelo-de-produto.md` |
| `docs/reestruturacao-documental` | `a002e67` (igual ao `origin/main`) | aberto num worktree do Codex em `C:/Users/Dinho/.codex/worktrees/…`, não tocado |
| Ancestral comum | `cdfb803` (13/12) | — |

**Fatos:**
- **[Fato]** Nenhum lado é ancestral do outro: as linhas **divergiram**.
- **[Fato]** O único arquivo alterado pelos dois lados é `docs/README.md`.
- **[Fato]** O M4.5 (18 alterações sem commit) está só nas árvores locais.

**Conclusão [Interp.]:**
- A visão do jogo **está sob governança**: foi aceita por PR no repositório.
- A árvore de desenvolvimento não a tem porque copiou o `main` local, que não integrou o `origin/main`.
- O commit do M4.3 também **não está no remoto**.
- Não há árvore canônica única; há duas linhas a reunir.
- A diferença é consequência do fluxo (trabalho local sem push + PR remoto), não da reorganização documental.

**[Rec.]** Quando o responsável autorizar (fora desta rodada):
- integrar o `origin/main` no `main` local (o conflito provável é só em `docs/README.md`);
- enviar o `main` local;
- fazer isso **antes** de consolidar o M4.5, para que a consolidação parta de uma linha única.

Nenhuma ação de git foi executada.

### 7.2 Rastreabilidade das fontes usadas nesta sequência

| Fonte | Onde está | Situação |
|---|---|---|
| Visão do jogo | só `origin/main` | sob governança, não integrada ao `main` local |
| ADR 0008, ADR 0009 | só na árvore de desenvolvimento | registrados ali, não na base nem no remoto |
| Propostas do Sistema 04 e de C2 | só na árvore de desenvolvimento | propostas |
| "Cidade que envelhece" | **nenhum documento** | só no histórico de conversa |

**[Interp.]** Os ADRs 0008 e 0009 existem **só** na pasta de desenvolvimento. Para virarem fonte do projeto, precisam chegar à linha principal por decisão do responsável. O mesmo vale para os relatórios do Sistema 04.

### 7.3 Registro da "cidade que envelhece"

**[Direção do responsável]** Registrada para tratamento documental: "geometricamente precisa, visualmente imperfeita, historicamente viva". A aparência **lê** a condição física; não existe "condição visual" paralela.

**Destinos candidatos** (escolha do responsável):
- **(a)** `docs/produto/visao-do-jogo.md`, depois da integração das linhas;
- **(b)** Modelo de Produto (direção visual e de experiência);
- **(c)** especificação de apresentação.

**[Rec.] (a) + referência no (b):** é direção de identidade, não especificação técnica.

## 8. Consolidação do ciclo de vida (opção B como direção de investigação)

**[Direção do responsável]** A opção B é a preferencial para investigar. **Não** estão aprovados o modelo técnico, o escopo nem as +120–240 h. Uma classe universal "Asset" **não** deve ser criada.

### 8.1 Ponto 1: quem é dono da condição física de cada ativo

| Ativo | Dono do dado físico (evidência) | Candidatos para o desgaste |
|---|---|---|
| Via, pavimento, junção | **Engenharia Viária / Core viário** (matriz, linha 50, "Aprovado"; S04 §2.2 e §3) **[Fato]** | (i) Core viário com mecanismo comum; (ii) S06 estendido; (iii) S04 |
| Ponte, viaduto, túnel, portal | Engenharia Viária ("pontes, túneis e acessos como estruturas", S04 §3) **[Fato]** | idem |
| Trilho, AMV | **não definido**; a Engenharia Viária diz que "ferrovia e terminais usam os contratos comuns de ligação" (linha 38) **[Fato]** | idem; precisa de registro |
| Parada, estação (estrutura física) | não definido; a geometria é física, o ponto de serviço é do S04 | idem |
| Veículos e frota (confiabilidade) | operador: S06 §3.2 (prestação × governança) ou oferta do S04 | **[Pend.]** |
| Calçada, travessia, passarela | Engenharia Viária ("calçadas … físicas", S04 §3) | idem |
| Redes de água, energia, drenagem | **S06** (§1) **[Fato]** | S06 (Fase 3) |
| Edifícios | **S01** **[Fato]** | S01 (Fase 5) |

**Problema [Interp.]:**
- O dono documental dos ativos físicos de transporte é a **Engenharia Viária**, que é "disciplina transversal", não sistema simulado. Ela não tem agendador nem orçamento.
- **Alternativas:**
  - **(i)** condição como dado do Core viário, com regra de desgaste executada pela simulação na cadência própria (ADR 0003), usando **vocabulário e mecanismos comuns** com o S06, sem unificar domínios;
  - **(ii)** estender o S06 aos ativos de transporte (o S06 já modela envelhecimento na Fase 3, mas o S04 §2.2 tira dele a "geometria e engenharia física das vias");
  - **(iii)** S04 dono (contraria o S04 §2.2).
- **[Rec.] (i)**, a validar: mantém o dono do dado, evita a classe universal e deixa o S04 com os efeitos. **[Pend.]**

### 8.2 Ponto 2: quem calcula os efeitos operacionais

**S04**, coerente com o S04 §2.1 ("efeitos operacionais de obras, interdições e incidentes").

| Condição (faixa) | Efeito operacional possível no EA [Hip.] |
|---|---|
| boa | nenhum |
| regular | redução de velocidade no trecho; para o transporte coletivo, perda de confiabilidade (frequência efetiva menor) |
| ruim | redução de capacidade; restrição por classe de veículo (peso, em pontes) |
| crítica | interdição, com desvio calculado e linhas suspensas com diagnóstico |

O mesmo vocabulário vale para todos os ativos; o **significado** de cada faixa é por tipo. Não é uma classe universal.

### 8.3 Ponto 3: manutenção no orçamento

- **[Fato]** O orçamento é do Fiscal (matriz, linha 96, "Aprovado"). As obras são do S05 (matriz, linha 122, "obra no 05").
- **Proposta [Rec.]:**
  - **Preventiva:** linha de despesa **programada** por classe de ativo (política do jogador: nível de conservação), executada pelo dono na cadência.
  - **Corretiva:** **obra** (S05) disparada por condição crítica ou falha, com custo maior (S06 §6.3) e duração, gerando restrição operacional (I-046).
  - **Modernização e substituição:** obras de investimento decididas pelo jogador.
  - **Adiamento:** reduz a despesa agora e acelera a degradação. O custo futuro é **estimado e exibido** (não prometido).
  - **Concessão** (S06 §3.2): define quem paga e quem executa, e pode transferir a responsabilidade a um operador.
- **Contrato necessário:** o dono do ativo publica a estimativa de custo de cada tipo de intervenção; o Fiscal aprova no orçamento; o S05 executa.

### 8.4 Ponto 4: como o jogador identifica problemas e decide prioridades

- **Mapa de condição** por classe de ativo.
- **Efeito operacional** visível no mapa de mobilidade ("velocidade reduzida: desgaste").
- **Consequência social** pela acessibilidade: "−N empregos alcançáveis em 45 min para o bairro Y por causa da interdição da ponte Z".
- **Lista de prioridades** ordenável por condição, consequência social, custo de agir agora e custo estimado de adiar.

Tudo dentro do protótipo de explicabilidade do Marco 2 e da sua consolidação no Marco 3 (roadmap §5.11).

### 8.5 Ponto 5: consequências relevantes para o EA

**Proposta para avaliação:**
- **Incluir:**
  - redução de velocidade;
  - redução de capacidade;
  - interdição com desvio;
  - perda de confiabilidade do transporte coletivo;
  - perda de acessibilidade por grupo e bairro;
  - custo crescente do adiamento.
- **Deixar para depois:**
  - falhas por componente;
  - materiais;
  - vida útil por material;
  - modernização tecnológica detalhada;
  - aparência envelhecida além do que a condição já informa.

**Dependências da opção B:**
- agendador e tempo persistido (T1–T5);
- ADR de idade e condição;
- dono da condição (ponto 1);
- Fiscal;
- S05 simplificado.

## 9. O que não foi alterado

Nesta rodada **não** foram alterados:
- código de produção;
- ADR 0002, ADR 0008 e ADR 0009;
- C2 e seus documentos;
- U07, U09 e U10;
- Modelo de Produto e Plano Estratégico;
- consolidação, revisão 3;
- documentos oficiais dos sistemas;
- relatório 03 e Anexo A (este documento registra correções, sem editá-los).

Também não houve:
- commits, push ou merge;
- operações de git de escrita (só leitura: `log`, `merge-base`, `diff --stat`, `branch -vv`, `grep`);
- builds, testes, benchmarks ou Unity.

## 10. Fontes

**Do projeto** (em `C:/dev/urbanworks/desenvolvimento/docs`):
- `referencias/revisao-integrada-dos-sistemas.md` (linhas 50, 62, 81, 129, 132, 177)
- `referencias/matriz-de-propriedade-de-dados.md` (linhas 50, 59, 96, 122, 206, 252)
- `referencias/matriz-de-integracao.md` §12
- `decisoes/0002`, `0003` (§1, Fases), `0008` (§1, §3, §5, §9, §10)
- `sistemas/04-mobilidade-e-transporte.md` §2.1, §2.2, §3, §3.1, §4.4
- `sistemas/06-infraestrutura-e-servicos-urbanos.md` §1, §3.2, §6.3
- `sistemas/01-ciclo-de-vida-das-construcoes.md` (via Anexo A)
- `03-engenharia-viaria.md` (linhas 1–38)
- `roadmap-de-desenvolvimento.md` §5.11
- propostas C2 §5.4, §10

**Código:**
- `Assets/Urbanworks/Application/RoadConnections.cs` (linhas 20–46, 78–115)
- `Assets/Urbanworks/Application/Sketchbook.cs` (linhas 57–59, 85–97, 130–153)
- `Assets/Urbanworks/Application/AlignmentGuides.cs` (linhas 58–64)
- `Assets/Urbanworks/Domain/Roundabout.cs:96`
- `Assets/Urbanworks/Client/SketchView.cs:28`

**Git** (somente leitura, em `C:/dev/urbanworks/base`): `main`, `origin/main`, `docs/reestruturacao-documental`; ancestral comum `cdfb803`.
