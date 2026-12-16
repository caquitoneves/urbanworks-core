# Proposta de ADR — Idade, condição física, desgaste e manutenção das entidades urbanas

> **Situação:** proposta para revisão, **revisão 2** (16/12/2026). Não é ADR aceito e não autoriza implementação.
>
> **Revisão 2:** incorpora as decisões do responsável de 16/12/2026:
> - a execução do desgaste usa um **mecanismo comum no Core, sem dados próprios**, aplicado por cada dono aos seus ativos, começando pelo Core viário (opção (c); 30–60 h aceitas para o mecanismo, não para a dinâmica completa);
> - trilhos e estações pertencem à infraestrutura física (Core viário / Engenharia Viária);
> - veículos e frota são pendência explícita, com frota implícita no EA;
> - a divergência de fases S06 (3) × S01 (5) × S04 (sem fase) é legítima;
> - a aparência lê a condição física.
>
> Acrescenta a responsabilidade de **evolução**, que faltava, e a especificação conceitual do mecanismo (§4). A revisão 1 está guardada fora da árvore, na pasta de rascunhos da sessão.
>
> **Constatação mantida da revisão 1 (15/12/2026):**
> - não existe ADR de envelhecimento pendente na base local, no remoto nem no branch `docs/reestruturacao-documental`;
> - o tema aparece só como diretriz: Sistema 01 §3.5 e §9–12; especificação do ciclo de vida, item 3; Sistema 06 §6.3; matriz de propriedade, linha 332; visão do jogo, linha 31 (`origin/main`).

## Contexto

- A visão do jogo pede uma cidade que "funciona, muda e acumula história".
- O Sistema 01 §3.5 separa idade de condição.
- O Sistema 06 envelhece suas redes na Fase 3 ("falhas agregadas por idade, sobrecarga ou manutenção").
- O Sistema 04 §4.4 descreve a infraestrutura de mobilidade que é "mantida, degradada, interditada, reformada e reconstruída".
- A especificação do ciclo de vida e o S01 §11 proíbem implementar o envelhecimento de construções antes da Fase 5.
- **Direção do responsável:** a mobilidade envelhece e cria o dilema tempo × dinheiro × manutenção (opção B como direção preferencial de investigação para o EA).
- **Direção visual registrada:** "geometricamente precisa, visualmente imperfeita, historicamente viva". A aparência lê a condição, sem criar "condição visual" paralela.

## Problema

Definir, sem antecipar implementação:
- **(1)** os conceitos: idade, condição, desgaste, manutenção, depreciação, memória;
- **(2)** quais entidades têm cada um;
- **(3)** quem é dono, quem faz evoluir, quem traduz em efeito e quem intervém;
- **(4)** um mecanismo comum que sirva a três domínios em fases diferentes, sem classe universal e sem quebrar a regra de escritor único.

## Proposta

### 1. Conceitos separados

| Conceito | Natureza | Dono | Fase sugerida |
|---|---|---|---|
| Momento de criação | dado de identidade (tempo de jogo) | dono da entidade | quando houver tempo de jogo persistido (contrato temporal T1) |
| Idade | **derivada** (agora − criação), nunca gravada | consulta | idem |
| Condição física | estado gravado, por ativo | **dono do ativo** (§3) | por domínio (§5) |
| Desgaste | regra de evolução da condição, por passo, na cadência do dono (ADR 0003 §1) | dono do ativo, executada pelo **mecanismo comum** (§4) | por domínio |
| Manutenção | intervenção (preventiva, corretiva, modernização, substituição) | custo: Fiscal; execução: S05; decisão: jogador ou política | 3+ |
| Depreciação | econômica | Economia (Fase 3); por morador (Fase 5) | 3 e 5 |
| Memória e histórico | eventos | Sistema 11 | conforme o Sistema 11 |

### 2. Aplicação por entidade

| Entidade | Idade e criação | Condição física | Observação |
|---|---|---|---|
| Lote | sim (criação e linhagem) | **não** | o solo não se desgasta como uma construção; a degradação urbana resulta de outros sistemas |
| Edifício | sim | sim (S01, Fase 5) | a reforma preserva o `BuildingId`; a reconstrução cria identidade nova |
| Via, pavimento, junção, calçada | sim | sim, **dono: Core viário / Engenharia Viária** | matriz de propriedade, linha 50 |
| Ponte, viaduto, túnel, portal | sim | sim, dono: Core viário | S04 §3 |
| Trilho, AMV | sim | sim, dono: Core viário [Decisão do responsável] | — |
| Parada, estação (estrutura física) | sim | sim, dono: Core viário [Decisão do responsável] | o ponto de serviço é do S04 e não tem condição física |
| Redes de água, esgoto, energia, drenagem | sim | sim, dono: S06 (Fase 3) | S06 §1, §6.3 |
| Veículos e frota | — | **pendência explícita** | no EA, a frota é implícita (frequência × tempo de ciclo); a confiabilidade do veículo entra como parâmetro de confiabilidade do serviço na oferta do S04 |

### 3. As quatro responsabilidades

| Responsabilidade | Pergunta | Quem |
|---|---|---|
| **Propriedade** | quem é dono do estado físico persistido? | o dono do ativo: Core viário (transporte), S06 (redes), S01 (edifícios) |
| **Evolução** | quem calcula a degradação e a recuperação? | **o próprio dono, aplicando o mecanismo comum** (§4) aos seus ativos, na sua cadência; o dono é o **único escritor** da condição |
| **Operação** | quem traduz a condição em efeito? | o domínio que **usa** o ativo: S04 (velocidade, capacidade, confiabilidade, interdição); S06 (capacidade do serviço); S01 (uso e interdição do edifício) |
| **Intervenção** | quem financia e executa? | Fiscal (custo, orçamento); S05 (obra, prazo, interdição temporária, I-046); o jogador ou a política decide |

### 4. Mecanismo comum de ciclo de vida (especificação conceitual)

**Natureza:**
- **mecanismo do Core**, sem dados próprios: não guarda ativos, não tem seção no save, não é dono de nada;
- **não** é uma classe universal "Asset";
- cada dono mantém seus tipos e seus dados, e usa o mecanismo como **vocabulário e rotina**.

#### 4.1 Vocabulário comum

| Termo | Significado |
|---|---|
| **Faixa de condição** | escala ordinal comum (proposta: boa, regular, ruim, crítica), com significado definido **por tipo de ativo** |
| **Valor de condição** | grandeza contínua opcional por trás da faixa, quando o tipo precisar (escala e unidade do dono) |
| **Fator de desgaste** | causa declarada: idade, uso acumulado, ambiente, carga, dano |
| **Regra de desgaste** | função declarada pelo dono para cada tipo de ativo: (condição atual, fatores, intervalo de tempo) → nova condição. Os parâmetros vêm do pacote ou das regras do dono e ficam marcados como de jogo enquanto não tiverem fonte |
| **Intervenção** | tipos comuns: preventiva, corretiva, modernização, substituição. Custo, duração e efeito na condição são definidos pelo dono por tipo de ativo |
| **Evento de mudança de faixa** | notificação silenciosa na rotina; notificável na mudança para "crítica" (matriz de propriedade, linha 332; Sistema 12) |
| **Relação "carrega"** | o ativo A sustenta o ativo B (ponte → trecho de via; estação → plataforma); a propagação é regra do dono, não do mecanismo |

#### 4.2 Interfaces conceituais

Descrevem responsabilidades. **Não** são contratos de código.
- **Registro de tipo:** o dono declara ao mecanismo cada tipo de ativo que gerencia, com a regra de desgaste, os fatores consumidos e os tipos de intervenção aceitos.
- **Avaliação periódica:** o mecanismo, chamado pelo dono na cadência do dono, aplica a regra a um **conjunto de ativos que o dono fornece** e devolve as novas condições **ao dono**, que as grava.
- **Fatores de uso:** dados de uso vêm de quem os mede e são lidos pelo dono **como entrada**, sem que o mecanismo os guarde. Por exemplo, o S04 publica o tráfego acumulado por trecho.
- **Intervenção concluída:** o S05 informa o dono, que aplica o efeito na condição pela regra do tipo.
- **Consulta de condição:** os domínios de operação (S04, S06) e a apresentação **leem** a condição do dono. A aparência deriva dela e não grava nada.

#### 4.3 Frequência e tempo (ADR 0003)

- O mecanismo **não** roda por quadro nem por passo. Cada dono declara a cadência (T5 do contrato temporal) e o agendador da Fase 3 a cumpre.
- A avaliação é **incremental**: só os ativos cujo intervalo venceu, ou cujos fatores mudaram.
- A aceleração do tempo não altera o resultado lógico (S01 §8). Para a mesma sequência de passos e entradas, o resultado é determinístico.
- O Undo e o Redo do editor não envelhecem nem rejuvenescem o mundo (S02 §11.4).

#### 4.4 Primeiro consumidor

- **Core viário:** vias, junções, calçadas, estruturas, trilhos, AMVs, paradas e estações físicas.
- **S06:** adota o mecanismo quando implementar o envelhecimento das redes (Fase 3).
- **S01:** adota na Fase 5.
- **Estimativa aceita:** 30–60 h **para o mecanismo** (desenho e documentação); a dinâmica completa, a calibração e a interface **não** estão incluídas nem aprovadas.

### 5. Fases (divergência legítima)

| Domínio | Fase | Uso do mecanismo |
|---|---|---|
| S06 (redes) | 3 | falhas agregadas por idade, sobrecarga e manutenção |
| Core viário e S04 (transporte) | a decidir: opção B como direção de investigação para o EA | condição por faixas; efeitos de velocidade, capacidade, confiabilidade e interdição |
| S01 (edifícios) | 5 | envelhecimento, depreciação, conservação |

O mecanismo precisa estar disponível para o domínio **mais cedo** que o adotar. Ele não obriga nenhum domínio a antecipar a sua fase.

### 6. Princípios

1. A idade nunca substitui a condição.
2. A condição não muda por quadro: muda na cadência do dono (ADR 0003 §1).
3. **Escritor único:** só o dono do ativo grava a condição.
4. Nenhuma entidade ganha campo de idade ou condição antes da aprovação do modelo do seu domínio (D-04b). Na persistência, a condição entra como versão nova do esquema da seção do dono (proposta de ADR `UWS1` versão 2, §10).
5. O registro do envelhecimento rotineiro é silencioso; a mudança para "crítica" pode ser notificável.
6. A aparência lê a condição e a idade; não existe condição visual.
7. O Undo e o Redo não alteram idade nem condição.

## Relação com outras propostas

| Proposta | Relação |
|---|---|
| Persistência territorial (ADR 0008) | não depende desta; o `UWS1` versão 1 não reserva campos |
| `UWS1` versão 2 (proposta) | não reserva campos de condição; quando esta for aceita, a condição entra como versão nova do esquema da seção do dono |
| Sistema 04 (consolidação, relatórios 03 e 05, Anexo A) | o S04 é consumidor (efeitos operacionais) e fornecedor de fatores de uso, não dono |

## Recomendação de calendário

- Não bloqueia C2.
- Abrir o ADR junto do planejamento da Fase 3 (agendador e tempo de jogo).
- O mecanismo deve estar especificado antes do primeiro ativo de transporte persistido com identidade de ciclo de vida.

## Pontos para decisão

1. ~~A quem pertence a condição do pavimento.~~ **Resolvido (16/12/2026):** Core viário / Engenharia Viária, executado pelo mecanismo comum.
2. Confirmar que o lote não tem condição física.
3. Quando persistir o tempo de jogo e o momento de criação das entidades (depende de D-05 e T1).
4. Escopo do envelhecimento da mobilidade no EA (opção B como direção; modelo, horas e escopo ainda não aprovados).
5. Faixas de condição: confirmar as quatro faixas propostas ou outra escala.
6. Dono dos veículos como ativos (pendência explícita).
7. Como registrar na documentação da Engenharia Viária que ela passa a ter ativos com condição gerida pelo mecanismo, sem virar um sistema.
