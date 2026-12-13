# Urbanworks — Matriz de integração entre sistemas

> Atualização Unity de 13/12/2026. As menções a CommandHistory e SaveModel descrevem precedentes da arquitetura anterior. A [estrutura atual](../01-estrutura-do-projeto.md) só prevê histórico de estudos em memória nesta entrega.

> **Papel do documento** — matriz de integração exigida pelo [Sistema 12, §23](../sistemas/12-eventos-e-integracao-entre-sistemas.md) e pelo [Modelo de Produto, §12.9](../02-modelo-de-produto.md). Complementa a [matriz de propriedade de dados](matriz-de-propriedade-de-dados.md): aquela diz **quem é dono** de cada dado; esta diz **como cada dado passa de um sistema a outro**. As relações foram levantadas na [revisão integrada](revisao-integrada-dos-sistemas.md), a partir do que os documentos declaram. **É um mapa arquitetural, não especificação de código.** Cada relação ganhará contrato técnico, testes e critérios de aceite na fase correspondente. Relações que dependem de decisão pendente estão marcadas como em aberto e não foram completadas por suposição.

| Versão | Data | Alterações |
|---|---|---|
| 0.1 | 12/12/2026 | Primeira versão: 85 relações, ciclos e verificações de cobertura (`1ef93e6`) |
| 0.2 | 12/12/2026 | Após auditoria externa: lote e parcela separados no escopo; `TR` restrito à modalidade; cadências e combinações definidas; solicitação e resultado de avaliação separados (I-061, I-062); persistência com códigos combináveis; contribuição do 01 distinguida da coordenação do 13 (I-030, I-111); transição de partição registrada como relação própria (I-018) |
| 0.3 | 12/12/2026 | I-023 atualizada pela decisão D-01 (preservação condicionada à compatibilidade) |
| 0.4 | 12/12/2026 | Cadências normalizadas (códigos PS, AG, FC e regra de qualificador); cobertura temporal completada; I-018 como operação territorial e I-111 como protocolo de execução; coordenação atômica da I-023 pelo Core (seção 4.1), com escopo `Lt (Pc)` |

---

## 1. Como ler

Cada linha é uma relação entre um produtor e um consumidor. A autoridade de escrita é sempre do dono do dado (matriz de propriedade, regra II.1): o consumidor lê, solicita ou reage, e escreve apenas os resultados do seu próprio domínio. Coordenar uma operação não transfere a propriedade dos dados envolvidos.

### 1.1 Comunicação

| Código | Modalidade | Significado |
|---|---|---|
| **EV** | Evento de domínio | Fato consolidado comunicado pelo produtor (12, §4.1) |
| **ET** | Evento técnico | Fato de execução ou de representação, não da cidade (12, §4.4) |
| **CM** | Comando | Solicitação que o dono valida, aceita, recusa ou condiciona (12, §4.2). O resultado, quando relevante, é relação própria |
| **CQ** | Consulta | Leitura sem efeito no domínio consultado (12, §4.3) |
| **ES** | Estado compartilhado | Leitura da versão consolidada publicada pelo dono (matriz de propriedade, II.5) |
| **TR** | Transição coordenada | Operação do Sistema 13 com publicação conjunta (13, §6.3.1). Só aparece como modalidade, nunca como cadência |

**Combinações.** `X + Y` indica um contrato com duas partes complementares sobre o mesmo dado, na ordem escrita (por exemplo, `ES + CQ`: estado publicado e consulta sob demanda do mesmo conteúdo). Quando a cadência também tem duas partes, elas seguem a mesma ordem (`F1 + SD`). Operações distintas, com responsáveis ou momentos diferentes, são relações separadas.

### 1.2 Cadência e consumo

| Código | Significado |
|---|---|
| **TX** | Dentro da mesma transação de um comando (editor ou operação atômica de domínio) |
| **F0** | Mesma fronteira lógica, em estágio explícito e ordenado. Só onde a consistência exige |
| **F1** | Próxima execução elegível do consumidor (padrão) |
| **FP** | Consolidação periódica (indicadores, balanços) |
| **SD** | Sob demanda, síncrono, sem alterar estado |
| **NF** | Próxima fronteira de consolidação: a solicitação entra na seleção daquela fronteira (por exemplo, fila de transições do 13) |
| **PR** | Segue as etapas de um processo coordenado, com prazos definidos pelo domínio dono do processo |
| **AP** | Após a publicação conjunta de uma transição, na mesma fronteira, sem alterar estado de domínio |
| **PS** | A cada passo do relógio lógico |
| **AG** | Pela cadência declarada pelo domínio ao agendador do Core |
| **FC** | Em cada fronteira de consolidação (publicação do estado consolidado) |

**Regra de representação.** A coluna de cadência tem sempre **um código** deste catálogo. Um qualificador opcional entre parênteses pode precisar a condição, sem criar modalidade nova: por exemplo, `F0 (estágio de transição)` ou `PR (na conclusão da avaliação)`. Uma condição que não corresponda a nenhum código exige código novo neste catálogo antes de ser usada.

### 1.3 Tempo, escopo e granularidade

- **Tempo:** **I** instante (`OccurredAt`); **P** período; **V** com validade (`ValidFrom`/`ValidUntil`). Semântica no [Sistema 12, §5.3.1](../sistemas/12-eventos-e-integracao-entre-sistemas.md).
- **Escopo:**
  - **E** entidade individual (edifício, agente, processo, ativo);
  - **Lt** o lote operacional previsto no domínio;
  - **Pc** a parcela fundiária conceitual do Sistema 02, que ainda não existe como entidade;
  - **Lt (Pc)** a relação usa o `Lot` hoje e passará a usar a parcela se a separação for decidida (Sistema 02, questão 1). A matriz **não decide** se serão a mesma entidade;
  - **C** célula de agregação; **Z** zona de demanda ou zona de rede; **M** unidade administrativa; **R** região ou exterior; **W** mundo.
- **Granularidade:** **ind** individual; **dom** domiciliar; **agr** agregado; **reg** regional.

### 1.4 Persistência

Os códigos descrevem camadas diferentes e se combinam com `+`:

| Código | Camada | Significado |
|---|---|---|
| **S** | Estado de domínio | O dado faz parte do estado consolidado salvo do produtor |
| **P** | Retenção de mensagem | A mensagem é retida até o consumidor confirmar o processamento (12, §17) |
| **D** | Evidência de decisão | O dado é preservado junto com uma decisão (fotografia, justificativa) |
| **H** | Memória histórica | O fato pode ser preservado pelo 11 conforme seus critérios de relevância |
| **T** | Transitória | Reconstruível a partir do estado consolidado; não combina com as demais |

Exemplo: uma decisão administrativa é estado vigente do 05 (**S**), gera evento pendente de entrega (**P**) e pode virar registro histórico (**H**): `S + P + H`.

### 1.5 Falha

| Código | Política |
|---|---|
| **FR** | Integração comum: retentativa, idempotência e reconciliação pelo consumidor; os demais consumidores não desfazem operações válidas (12, §8.3) |
| **FB** | Bloqueio com motivo: a operação solicitante é recusada ou suspensa e nada muda |
| **FI** | Resultado parcial declarado: dimensão indisponível identificada, nunca preenchida com valor inventado (07, §19.3.3) |
| **FT** | Transação descartada inteira; nenhum participante publica (13, §6.3.1) |

### 1.6 Status

**Impl.** implementado no Core · **Aprov.** regra aprovada em documento fundamental ou ADR · **Prop.** proposta dos documentos · **Aberto** depende de decisão pendente da [revisão integrada, §4](revisao-integrada-dos-sistemas.md).

Todos os contratos estão na versão **v0** (conceitual). Uma versão numerada só existe quando o contrato for especificado para implementação.

---

## 2. Infraestrutura comum do Core

| ID | Produtor → Consumidor | Com. | Contrato e dados | Cad. | Tempo | Escopo/gran. | Pers. | Falha | Reconciliação e autoridade | Fase | Status |
|---|---|---|---|---|---|---|---|---|---|---|---|
| I-001 | Editor → `CommandHistory` | CM | Comandos aceitos; desfazer e refazer; comandos compostos | TX | I | E/ind | T (memória, fora do save) | FB (recusa não muda nada nem consome IDs) | Editor | 1 | Impl. |
| I-002 | Core viário → editor de lotes | ES | Geometria da rede; frentes perdidas e acessos a revalidar após comando viário | TX | I | Lt/ind | S | FB | Core viário escreve a rede; editor revalida lotes | 1 | Impl. |
| I-003 | Estado consolidado → persistência | ES | Estado completo; versões de esquema | FC | I | W | S | Gravação atômica pendente (matriz de propriedade, questão 41) | Core | 1+ | Impl. (formato atual); Prop. (extensões) |
| I-004 | `SimulationClock` → todos | ES | Instante lógico, calendário, passo | PS | I | W | S | — | Core | 3 | Prop.; modelo temporal **Aberto** (D-05) |
| I-005 | Domínios → `SimulationScheduler` | CM | Agendar ou cancelar vencimentos; cadências declaradas | SD | I + V | E | S | FB | Core guarda a agenda; o conteúdo do vencimento é do domínio | 3 | Prop. |
| I-006 | `SimulationScheduler` → domínios | CM | Execuções devidas, ordem e estágios | AG | I | W | S | Passo não publicado se um estágio falhar | Core | 3 | Prop. |
| I-007 | Domínios → Core (identificadores) | CM | Solicitações de identidade referenciadas; alocação global | F0 (estágio de alocação) | I | E | S | FT nas transições do 13; FB nos comandos | Core | 3 | Prop. (13, §9.1.1) |
| I-008 | Core → apresentação | CQ | Leituras do estado consolidado; a apresentação nunca escreve | SD | I | Qualquer | T | — | Core | 2–3 | Aprov. (ADR 0003) |
| I-009 | Jogador → Core | CM | Comandos datados; velocidade e pausa como preferência aplicada na fronteira | NF | I | Qualquer | S | FB | Domínio do comando | 1–3 | Prop. (matriz de propriedade, VI) |

---

## 3. Território, geografia e governança

| ID | Produtor → Consumidor | Com. | Contrato e dados | Cad. | Tempo | Escopo/gran. | Pers. | Falha | Reconciliação e autoridade | Fase | Status |
|---|---|---|---|---|---|---|---|---|---|---|---|
| I-010 | Geografia (`ITerrain`) → 01, 02, 03, 06, 08, 10 | CQ | Elevação, declividade, cotas ao longo do contorno | SD | — | Lt (Pc), C | T | FI | Geografia | 2 (teste), 3.5 (real) | Aprov. (ADR 0002) |
| I-011 | Território → 13 e domínios agregados | ES | Partição vigente em células, identidade, linhagem, correspondências | F1 | V | C | S | FR | Território | 3 | Prop.; unidade mínima **Aberto** (D-09) |
| I-012 | Território → 04 | ES | Correspondência zona de demanda ↔ célula de agregação | F1 | V | C, Z | S | FR | Território | 3 | Prop.; contrato ainda não especificado (13, Q-17) |
| I-013 | Governança → 05, 06, 07, 09, 10, Central | CQ | Unidades administrativas, jurisdições, competências, delegações | SD | V | M | S | FB (sem competência, a decisão não é executável) | Governança | 3+ | Prop. |
| I-014 | Governança → todos | EV | Decisão administrativa, delegação, mandato, acordo | F1 | I + V | M | S + P + H | FR | Governança; cada domínio aplica no seu estado | 3+ | Prop. (12, §14.1) |
| I-015 | Domínios → Central de Decisões | ES | Pendência, prazo, alternativas, custo de não decidir | F1 | V | E, M | S | FR | Domínio dono do processo; a Central apenas projeta | 3 | Prop. (matriz de propriedade, 6.11) |
| I-016 | Central → autoridade → domínio de origem | CM | Deliberação da autoridade competente | PR | I | E | S + D | FB | Domínio de origem valida e registra | 3 | Prop. (12, §14.1.1; 05, §6.5) |
| I-017 | Central → `SimulationScheduler` | CM | Desaceleração ou pausa por proteção de prazo | NF | I | W | S | — | Core aplica; regra de proteção do produto | 3 | Prop. (matriz de propriedade, 6.12) |
| I-018 | Território → 13 | CM | **Operação territorial**: divisão, fusão ou substituição de células, com a regra de repartição de cada grandeza declarada pelo dono. Define o que muda e o que precisa ser redistribuído; a execução atômica é a transição I-111 | NF | I | C | S (fila de solicitações) | FB (solicitação inválida); a execução segue FT via I-111 | Território altera a partição; cada dono reparte sua grandeza | 3.5 | Prop. (13, §3.3); repartição **Aberto** (D-09) |

---

## 4. Construção, parcelas e implantação (01, 02, 03)

| ID | Produtor → Consumidor | Com. | Contrato e dados | Cad. | Tempo | Escopo/gran. | Pers. | Falha | Reconciliação e autoridade | Fase | Status |
|---|---|---|---|---|---|---|---|---|---|---|---|
| I-020 | 02 → 03 | ES + CQ | Limites, frentes, acessos, área edificável, restrições fundiárias | F1 + SD | V | Lt (Pc)/ind | S | FB | 02; 03 escreve só o layout | 2 | Prop. |
| I-021 | 03 → 01 | CM | Footprint aceito → criar construção (`BuildingId`) | TX | I | E/ind | S | FB | 01 cria; 03 grava a referência | 2 | Prop. (03, §10.1) |
| I-022 | 01 → 03 | EV | Demolição → `BuildingReference = null` na mesma transação | TX | I | E/ind | S | FB (ambos ou nenhum) | 01 e 03, cada um no seu dado | 1–2 | Aprov. (deslocamento de lote); Prop. (layout) |
| I-023 | 02 ↔ 01, coordenado pelo Core | CM | Operação fundiária composta (D-01): 02 prepara parcelas sucessoras; 01 prepara preservações e demolições escolhidas; Core confirma tudo ou descarta tudo (seção 4.1) | TX | I | Lt (Pc)/ind | S | FB (atômica; nada aplicado se qualquer parte falhar) | 02 escreve parcelas; 01 escreve construções; Core apenas coordena | 2 | Prop. (D-01 decidida; 01 §4.2) |
| I-024 | 09 → 02 | CQ | Direitos e titulares afetados, consultados antes da operação | SD | V | Pc | T | FB | 09 | 3+ | Prop. |
| I-025 | 02 → 09 | EV | Parcelas encerradas e sucessoras (linhagem) | F1 | I | Pc | S + P | FR | 09 reconcilia direitos | 3+ | Prop. |
| I-026 | 08 → 01, 02, 03 | CQ | Restrições patrimoniais sobre demolição, reforma, divisão e implantação | SD | V | E, Lt (Pc) | T (D quando usada numa decisão) | FB; regra indisponível ≠ aprovação | 08 | 3+ | Prop. (08, §14.1–14.3) |
| I-027 | 02, 03 → 11 | EV | Linhagem fundiária; transformações relevantes de implantação | F1 | I | Pc, Lt | P + H | FR | 11 classifica | 3 (prelim.) / 5 | Prop. |
| I-028 | 01 → 11 | EV | Conclusão, reforma, ampliação, dano, demolição, reconstrução | F1 | I | E | P + H | FR (idempotente) | 11 | 3 (prelim.) / 5 | Prop. |
| I-029 | 01 → Ocupação | ES | Unidades, capacidade física, disponibilidade física | F1 | V | E, C | S | FR | 01 | 3 | **Aberto** (dono da Ocupação, D-02) |
| I-030 | 01 → 13 | CQ | Contribuição de dados à transição: estoque físico por célula, sob autoridade do 01. O 13 coordena (I-111), mas não passa a ser dono do estoque | F0 (estágio de transição) | I | C/agr | T | FT (via I-111) | 01 | 3 (mínimo) / 5 | Prop. |

### 4.1 Coordenação atômica da operação fundiária (I-023)

A operação fundiária composta é uma transação local do Core, não uma transição de representação do Sistema 13 e não uma integração com consistência eventual. O Core apenas coordena: não se torna dono de parcelas nem de construções.

1. **Prévia isolada.** O Sistema 02 prepara, sem publicar, as parcelas sucessoras e a linhagem. O Sistema 01 avalia a compatibilidade de cada construção com as sucessoras (01, §4.2) e apresenta à prévia as preservadas e as que exigem decisão.
2. **Escolhas do jogador.** Para cada construção incompatível, o jogador escolhe alterar a operação, demolir (quando permitido, inclusive pelo Sistema 08) ou cancelar. Sem escolha, nada é aplicado.
3. **Preparação física.** O Sistema 01 prepara as preservações (novo vínculo com a parcela sucessora, mesmo `BuildingId`) e as demolições escolhidas.
4. **Validação conjunta.** O Core verifica as invariantes do conjunto: toda construção preservada contida numa sucessora; nenhuma construção sem vínculo válido; identificadores alocados uma única vez.
5. **Execução.** O Core aplica as partes do 02 e do 01 como **um único comando composto**. Se qualquer parte for recusada, as partes já aplicadas são desfeitas e nada muda (padrão do `CompositeCommand` e da prévia transacional do editor).
6. **Desfazer.** Restaura parcelas, construções, vínculos e identificadores originais como uma só operação.
7. **Save.** Só ocorre entre comandos; nunca persiste a operação pela metade.

O escopo é `Lt (Pc)`: na Fase 2 a operação atua sobre o `Lot` operacional existente; a parcela fundiária conceitual só será entidade própria se o Sistema 02 decidir a separação (questão 1).
---

## 5. Mobilidade (04)

| ID | Produtor → Consumidor | Com. | Contrato e dados | Cad. | Tempo | Escopo/gran. | Pers. | Falha | Reconciliação e autoridade | Fase | Status |
|---|---|---|---|---|---|---|---|---|---|---|---|
| I-040 | Engenharia viária → 04 | ES | Rede física, perfis, junções, restrições físicas | F1 | V | E | S | FR | Core viário; 04 deriva o grafo operacional | 2–3 | Prop. (04, §3) |
| I-041 | 02, 03 → 04 | ES | Acessos de parcelas e lotes, acessos internos, estacionamento físico | F1 | V | Lt (Pc) | S | FR | 02 e 03 | 3 / 4 | Prop. |
| I-042 | Demografia, Economia, 01 → 04 | ES | Residentes, empregos, atividades e usos por célula ou zona | FP | P | C, Z/agr | S | FR | Donos de origem; 04 calcula viagens | 3 | Prop.; Economia **Aberto** (D-04) |
| I-043 | 04 → Economia | CQ + ES | Tempo e custo de viagem entre zonas; acessibilidade | SD + F1 | P | Z/agr | T | FI | 04 | 3 | Prop. (04, §17.1) |
| I-044 | 04 → 07 | ES + CQ | Fluxos, velocidades, composição, emissão e ruído na fonte | F1 + SD | P | Trecho, Z | S (D quando usado numa avaliação decisória) | FI | 04; 07 avalia exposição | 3 / 3+ | Prop. (07, §6.3.1) |
| I-045 | 04 → consolidador de presença | ES | Saldo de presença derivado de viagens | FP | P | C/agr | S | FR | **Aberto** (D-03) | 3 | Aberto |
| I-046 | 05 → 04 | EV | Interdição de via (ato), obra, desvio, capacidade temporária | F1 | V | Trecho | S + P | FR | 05 detém o ato; 04 aplica a restrição operacional | 3 | Prop. |
| I-047 | 10 → 04 | EV | Bloqueios e áreas isoladas por ocorrência | F1 | V | Área | S + P | FR | 10 detém a necessidade; 04 aplica | 5 | Prop. |
| I-048 | 04 → 10 | CQ | Rotas alternativas e acessibilidade de resposta | SD | I | Área | T | FI | 04 | 5 | Prop. |
| I-049 | 06 → 04 | EV | Falha de energia, drenagem ou iluminação que afeta circulação | F1 | V | Trecho, Z | S + P | FR | 06; 04 aplica efeitos | 3+ | Prop. |
| I-050 | 04 → 06 | ES | Demanda energética do transporte | FP | P | Z/agr | S | FR | 04 | 3+ | Prop. |
| I-051 | 04 → 11 | EV | Trecho aberto, serviço iniciado ou interrompido, rede reorganizada | F1 | I | E | P + H | FR | 11 classifica | 3 (prelim.) / 5 | Prop. |

---

## 6. Obras e licenciamento (05)

| ID | Produtor → Consumidor | Com. | Contrato e dados | Cad. | Tempo | Escopo/gran. | Pers. | Falha | Reconciliação e autoridade | Fase | Status |
|---|---|---|---|---|---|---|---|---|---|---|---|
| I-060 | 03 → 05 | CQ | Implantação proposta, com versão | SD | I | Lt (Pc) | T (D quando usada na decisão) | FB | 03 | 3 | Prop. |
| I-061 | 05 → 07 | CM | Solicitação de avaliação de uma versão identificada do projeto | PR | I | E, área de influência | S | FB | 05 solicita; 07 aceita ou recusa a solicitação | 3 | Prop. (07, §15) |
| I-062 | 07 → 05 | ES | Resultado da avaliação, com referência à fotografia imutável usada na decisão (proveniência, versões e granularidade das entradas) | PR (na conclusão da avaliação) | I | E | S + D | FI (avaliação parcial declarada) | 07 calcula e detém o resultado; 05 decide; nova avaliação é nova versão | 3 | Prop. (07, §15.1.1) |
| I-063 | 08, 09, 02, 06, Governança → 05 | CQ | Regime patrimonial, titulares, parcelas, redes, autoridade competente | SD | V | E, Pc, M | T (D quando usado na decisão) | FB | Donos de origem | 3 / 3+ | Prop. |
| I-064 | 05 → Central de Decisões | ES | Pendências de licenciamento, embargo, condicionantes e regularização | F1 | V | E | S | FR | 05 | 3 | Prop. (05, §6.5) |
| I-065 | 05 → 01 | CM | Conclusão de obra → criação ou alteração física; demolição autorizada | F0 (estágio ordenado de entrega) | I | E | S | FB | 01 valida e escreve | 3 | Prop.; ordem com Ocupação **Aberto** (D-11) |
| I-066 | 05 → Ocupação | EV | Entrega de unidades; interdição administrativa | F1 | I + V | E | S + P | FR | Ocupação | 3 | **Aberto** (D-02) |
| I-067 | 05 → 06 | EV | Interferência temporária; ligação de novo empreendimento | F1 | V | E, Z | S + P | FR | 06 | 3+ | Prop. |
| I-068 | 05 → 11 | EV | Licenças, decisões, fiscalizações, conclusão, desfechos | F1 | I | E | P + H | FR | 11 classifica | 3 (prelim.) / 5 | Prop. |

---

## 7. Infraestrutura (06)

| ID | Produtor → Consumidor | Com. | Contrato e dados | Cad. | Tempo | Escopo/gran. | Pers. | Falha | Reconciliação e autoridade | Fase | Status |
|---|---|---|---|---|---|---|---|---|---|---|---|
| I-070 | Ocupação, Demografia, Economia, 01 → 06 | ES | Demanda por serviço por zona ou trecho | FP | P | Z/agr | S | FR | Donos de origem; 06 calcula atendimento | 3 | Prop.; Ocupação **Aberto** (D-02) |
| I-071 | 06 → 07 | ES + CQ | Capacidade, cobertura, déficit, falhas | F1 + SD | P | Z, trecho | S (D quando usado numa avaliação decisória) | FI | 06 | 3 | Prop. |
| I-072 | 06 → 10 | ES | Condição dos ativos, dependências, drenagem | F1 | V | Ativo, bacia | S | FR | 06 | 3 / 3+ | Prop. |
| I-073 | 10 → 06 | EV | Dano avaliado em ativo de infraestrutura | F1 | I | Ativo | S + P | FR | 06 registra dano no próprio ativo | 5 | Prop. |
| I-074 | 06 → Fiscal | ES | Custos operacionais, tarifas | FP | P | M | S | FR | Fiscal | 3 | Prop. |
| I-075 | 06 → 05 | CQ | Redes existentes e capacidade de conexão | SD | I | E, Z | T (D quando usado na decisão) | FB | 06 | 3 | Prop. |
| I-076 | 06 → 11 | EV | Implantação, ampliação, interrupção relevante | F1 | I | Ativo | P + H | FR | 11 | 3 (prelim.) / 5 | Prop. |

---

## 8. Impacto, patrimônio, propriedade e riscos (07, 08, 09, 10)

| ID | Produtor → Consumidor | Com. | Contrato e dados | Cad. | Tempo | Escopo/gran. | Pers. | Falha | Reconciliação e autoridade | Fase | Status |
|---|---|---|---|---|---|---|---|---|---|---|---|
| I-080 | 01, 02, 03, 08, 09, Demografia → 07 | CQ | Receptores, características, implantação, bens protegidos, agentes, população por grupo | SD | I | E, C | T (D quando usado numa avaliação decisória) | FI | Donos de origem | 3 | Prop. |
| I-081 | 07 → Governança | ES | Avaliações e impactos críticos aprovados | FP | I | E, M | S + D | FR | 07 | 3+ | Prop. |
| I-082 | 07 → 11 | EV | Avaliação usada em decisão, revisões, monitoramento | F1 | I | E | P + H | FR | 11 | 3 (prelim.) / 5 | Prop. |
| I-083 | 08 → 07 | CQ | Bens e áreas como receptores sensíveis | SD | V | E, área | T (D quando usado numa avaliação decisória) | FI | 08 | 3+ | Prop. |
| I-084 | 08 → 11 | EV | Designação, alteração, dano, perda patrimonial | F1 | I + V | E | P + H | FR | 11 | 3+ / 5 | Prop. |
| I-085 | 09 → Fiscal | ES | Titular, imóvel tributável, valor cadastral recebido | FP | V | E/ind | S | FR | Fiscal determina base e alíquota | 3 | Prop. (09, §16.3) |
| I-086 | Economia → 09 | ES | Valores de mercado e de aluguel ofertado | FP | P | C | S | FR | Economia; 09 guarda o preço contratado | 3–5 | Prop.; **Aberto** (D-04) |
| I-087 | 09 → Ocupação | ES | Contratos e titularidade (nunca ocupação) | F1 | V | E | S | FR | 09 | 5 | **Aberto** (D-02) |
| I-088 | 09 → Central de Decisões | ES | Aquisições, desapropriações e contestações pendentes | F1 | V | E | S | FR | 09 | 3+ | Prop. (09, §12.5) |
| I-089 | 09 → 13 | CM | Solicitação de individualização por gatilho. A execução é a transição I-111 | NF | I | E, C | S (fila de solicitações) | FB (solicitação inválida); a transição segue FT | 13 aceita e agenda; 09 escreve na transição | 3 / 5 | **Aberto** (D-08) |
| I-090 | 09 → 11 | EV | Transferências, desapropriações, disputas, encerramentos | F1 | I | E | P + H | FR | 11 | 3+ / 5 | Prop. |
| I-091 | 06, 01, Geografia, Demografia → 10 | ES + CQ | Exposição: ativos, tipologias, relevo, população residente e presente | FP + SD | P | Área, C | T | FI | Donos de origem | 3 | Prop. |
| I-092 | 10 → 01 | EV | Dano físico avaliado | F1 | I | E | S + P | FR | 01 aplica à condição física | 5 | Prop. |
| I-093 | 10 → 05 | EV | Necessidade de isolamento → ato administrativo de interdição | F1 | V | E, área | S + P | FR | 05 decide o ato; 10 detém a necessidade | 5 | Prop. (10, §12.6) |
| I-094 | 10 → Ocupação, Demografia | EV | Evacuação, deslocamento, reassentamento | F1 | V | Área, C | S + P | FR | Ocupação e Demografia | 5 | **Aberto** (D-02) |
| I-095 | 10 → 13 | CM | Solicitação de promoção temporária durante ocorrência. A execução é a transição I-111 | NF | V | C | S (fila de solicitações) | FB (solicitação inválida); a transição segue FT | 13 | 3+ | Prop. |
| I-096 | 10 → Central de Decisões | ES | Decisões extraordinárias e pausas obrigatórias | F1 | V | Área, M | S | FR | 10; Governança verifica competência | 5 | Prop. (10, §12.7) |
| I-097 | 10 → 11 | EV | Ocorrências, danos, resposta, recuperação | F1 | I | Área | P + H | FR | 11 | 3+ / 5 | Prop. |

---

## 9. Domínios transversais

| ID | Produtor → Consumidor | Com. | Contrato e dados | Cad. | Tempo | Escopo/gran. | Pers. | Falha | Reconciliação e autoridade | Fase | Status |
|---|---|---|---|---|---|---|---|---|---|---|---|
| I-100 | Demografia → Ocupação | ES | Residentes e procura de moradia | FP | P | C/agr | S | FR | Demografia | 3 | **Aberto** (D-02) |
| I-101 | Ocupação → Demografia | EV | Mudança de residência, alocação, desocupação | F1 | I | C, E | S + P | FR | Demografia registra residência | 3 / 5 | **Aberto** (D-02) |
| I-102 | Economia → Fiscal | ES | Bases econômicas por ente | FP | P | M | S | FR | Fiscal | 3 | Prop.; **Aberto** (D-04) |
| I-103 | Fiscal → Governança | ES | Saldos, receitas e despesas por ente | FP | P | M | S | FR | Fiscal | 3 | Prop. |
| I-104 | Consolidador de presença → 06, 07, 10, Economia | ES | População presente por intervalo | FP | P | C/agr | S | FR | **Aberto** (D-03) | 3+ | Aberto |

---

## 10. Memória, eventos e multiescala (11, 12, 13)

| ID | Produtor → Consumidor | Com. | Contrato e dados | Cad. | Tempo | Escopo/gran. | Pers. | Falha | Reconciliação e autoridade | Fase | Status |
|---|---|---|---|---|---|---|---|---|---|---|---|
| I-110 | Produtores → 12 → assinantes | EV + ET | Distribuição de eventos de domínio e técnicos, com identidade e versão | F1 | I | Qualquer | P | FR | 12 entrega; o produtor detém o conteúdo | 5+ (prelim. 3, interno ao Core) | Prop. |
| I-111 | 13 ↔ domínios participantes | TR | **Protocolo de execução atômica** de toda transição de representação: preparar, totais de controle, confirmar ou descartar (13, §6.3.1). Executa as solicitações I-018, I-089 e I-095 e as transições de seleção do próprio 13; não define o conteúdo da operação | F0 (estágio de transição) | I | C | S (registro de transição) | FT | Cada domínio escreve seus dados; 13 seleciona, verifica e registra; Core publica | 3 (mínimo) / 5+ | Prop. |
| I-112 | 13 → domínios | CQ | Resolução vigente por célula e domínio | SD | V | C | T | — | 13 | 3 | Prop. |
| I-113 | 13 → 12 | ET | Resolução alterada, individualização, materialização, consolidação, conflito; com `TransitionId` | AP | I | C | P | FR | 13 | 5+ | Prop. |
| I-114 | 13 → 11 | ES | Metadados de granularidade e proveniência | F1 | I | C, E | S | FR | 13; o 11 só referencia | 3 / 5 | Prop. |
| I-115 | 11 → consultas | CQ | Linha do tempo, histórico de entidades, consultas multiescala | SD | P | Qualquer | T | FI (granularidade indicada) | 11 | 3 (prelim.) / 5 | Prop. |

---

## 11. Ciclos e dependências indiretas

Ciclos são legítimos quando não executam recursivamente na mesma fronteira (12, §15.6 e §16.2). Regra desta matriz: **em cada ciclo, no máximo um sentido pode ser F0 ou TX; o outro é F1, FP ou NF.**

| Ciclo | Relações | Como é quebrado | Situação |
|---|---|---|---|
| Mobilidade ↔ Economia e Demografia | I-042 (FP) ↔ I-043 (SD + F1) | Viagens usam atividades do ciclo anterior; economia lê tempos publicados | Coerente |
| Infraestrutura ↔ Riscos | I-072 (F1) ↔ I-073 (F1) | Dano comunicado é aplicado pelo 06 na próxima execução | Coerente |
| Obras ↔ Impacto | I-061 (CM, PR) → I-062 (ES, PR) | Processo coordenado: solicitação e resultado são relações distintas, sem dependência de dados no mesmo instante | Coerente |
| Obras ↔ Construções ↔ Ocupação | I-065 (F0) → I-029 (F1) e I-066 (F1) | Entrega em estágio ordenado; busca na execução seguinte | Ordem **Aberta** (D-11) |
| Ocupação ↔ Demografia | I-100 (FP) ↔ I-101 (F1) | Procura agregada × mudança individual | Dono **Aberto** (D-02) |
| 13 ↔ domínios | I-018, I-089, I-095 (NF) → I-111 (TR) ↔ I-112 (SD) | Solicitação entra na fronteira seguinte; contrato em ponto neutro; transição não dispara outra na mesma fronteira | Coerente (13, §10.4) |
| Riscos → Obras → Mobilidade | I-093 → I-046 | Necessidade de isolamento → ato → restrição operacional, cada passo F1 | Coerente (10, §12.6 corrigido) |

**Dependências críticas indiretas.** Os contratos de Fase 3 de 01, 04, 05, 06 e 10 convergem em Ocupação Urbana (I-029, I-066, I-070, I-094, I-100, I-101). Enquanto D-02 estiver aberta, nenhuma dessas relações pode ser especificada para implementação.

---

## 12. Verificações de cobertura

| Verificação | Resultado |
|---|---|
| Relação sem dono de escrita | Nenhuma, exceto as marcadas **Aberto** (Ocupação, presença, dados econômicos) |
| Produtor sem consumidor | Eventos técnicos de execução do 12 (§4.4) não têm consumidor definido além do diagnóstico |
| Consumidor sem produtor | Exposição por grupos no 07 (07, Q-13) depende de distribuições do 13 e da Demografia ainda não contratadas |
| Processo sem autoridade definida | Nenhum após a correção do 10, §12.6 e §17 |
| Relações que dependem do modelo temporal | Periódicas: FP, PS, AG. Próxima fronteira ou execução: F1, NF, FC. Etapas de processo: PR (prazos do domínio, em tempo de jogo). Após publicação de transição: AP. Nenhuma tem frequência numérica fixada; todas dependem da decisão D-05 |
| Relações com consistência imediata (F0 ou TX) | I-001, I-002, I-007, I-021, I-022, I-023, I-030, I-065, I-111. Todas são transações locais ou etapas de transições do 13 |
| Relações sobre `Lot` × parcela | Marcadas `Lt`, `Pc` ou `Lt (Pc)`; a matriz não decide a separação (Sistema 02, questão 1) |

---

## 13. Manutenção

- Uma relação nova entra nesta matriz antes de ser especificada em código.
- Mudança de modalidade, cadência ou autoridade exige revisar os documentos dos sistemas envolvidos.
- Quando uma decisão pendente for tomada, as linhas marcadas **Aberto** que dependem dela são atualizadas na mesma revisão.
- A versão desta matriz sobe a cada revisão aprovada. Contratos individuais recebem versão própria quando forem especificados para implementação.
- A matriz não é especificação de código: cada relação ganha contrato técnico, testes e critérios de aceite na fase correspondente.
