# Urbanworks — Roadmap Oficial de Desenvolvimento

**Referência de produto** · v1.1. Adaptação de execução Unity de 13/12/2026.
**Status** · Os marcos da v1.1 foram aprovados. Esta adaptação local atualiza o estado da implementação e aguarda revisão. O original permanece na base anterior.
**Natureza:** organiza marcos, dependências, trilhas de trabalho e entregas. **Não redefine** decisões dos documentos superiores.
**Princípio central:** preservar a visão arquitetural completa enquanto se desenvolve e valida progressivamente uma experiência jogável, integrada e compreensível.

> **Hierarquia documental.** Em caso de divergência entre este roadmap e o Plano Estratégico, o Modelo de Produto, um ADR ou uma decisão arquitetural aprovada, **o roadmap é que deve ser corrigido**. Decisões de produto vêm do Modelo de Produto; decisões técnicas, do Plano Estratégico e dos ADRs. Os documentos dos [13 sistemas](sistemas/00-visao-geral.md), a [matriz de propriedade de dados](referencias/matriz-de-propriedade-de-dados.md), a [matriz de integração](referencias/matriz-de-integracao.md) e a [revisão integrada](referencias/revisao-integrada-dos-sistemas.md) detalham responsabilidades e pendências; o roadmap apenas as ordena no tempo.

**Natureza do conteúdo.** Este roadmap distingue: **decisão aprovada** (registrada num documento superior, citado); **diretriz de produto aprovada para este roadmap** (explicabilidade antecipada, seção 5.11); **proposta arquitetural** (por exemplo, D-R1, seção 5.11.1); e **dependência aberta** (seção 9).

---

## 0. SITUAÇÃO ATUAL DO PROJETO

| Item | Situação na Unity |
|---|---|
| Documentação | 13 sistemas registrados. O [catálogo](sistemas/00-visao-geral.md) separa documentos mestres de propostas. |
| Marco 0 | Revalidar os critérios do núcleo nesta implementação. Nenhum aceite, tag ou resultado anterior vale como prova. |
| Marco 1 | Fundação Territorial **C2 concluída** em `5513ce5e`. O aceite do quarteirão 3D jogável segue pendente. [Fechamento da C2](propostas/c2-fundacao-territorial/nota-fechamento-c2.md) |
| Catálogo | [Perfis USA](produto/infraestrutura/00-catalogo-mestre-infraestrutura.md) experimentais. O laboratório usa também as bandas da seção para compor acessos, calçadas e refúgios. |
| Próxima etapa | Checkpoint de planejamento da próxima fatia do Marco 1. As pendências territoriais e o acabamento visual separado estão registrados no [fechamento da C2](propostas/c2-fundacao-territorial/nota-fechamento-c2.md). |

O termo **Passo 12** nas condições de passagem designa a checagem final das capacidades da Fase 1. Para Unity, aplicar o [Plano §9](00-plano-estrategico.md). As pendências de produto e as demais condições continuam válidas.

---

## 1. VISÃO GERAL

Urbanworks é um simulador de governança municipal com construção e evolução urbana ([Modelo de Produto, §1](02-modelo-de-produto.md)). O projeto não pretende ser apenas um construtor de cidades baseado em posicionamento de edifícios, infraestrutura e crescimento populacional.

Sua proposta é permitir que o jogador compreenda, planeje, construa, administre e acompanhe a evolução de territórios urbanos, incluindo suas relações espaciais, econômicas, sociais, administrativas, ambientais e históricas.

A experiência poderá evoluir de uma cidade individual para um ambiente territorial mais amplo, composto por municípios, regiões, governos, agentes, sistemas de infraestrutura e relações entre unidades administrativas, conforme a [arquitetura territorial e integração regional](referencias/arquitetura-territorial-e-integracao-regional.md). Essa evolução é direção de produto em estudo para depois do Early Access; o EA é centrado em uma cidade com administração direta.

A arquitetura deve permitir essa evolução desde o início, sem exigir que toda a profundidade dos sistemas esteja implementada antes de existir uma experiência jogável.

### 1.1 Princípio fundamental do desenvolvimento

A arquitetura completa é preservada desde o início, mas sua profundidade é implementada conforme as necessidades do produto e as etapas de validação:

- A visão de longo prazo não é sacrificada para acelerar o primeiro protótipo.
- Os sistemas não são desenvolvidos como projetos independentes.
- As responsabilidades e fronteiras entre domínios são respeitadas desde o início.
- As integrações fundamentais são identificadas antes de sua implementação ([matriz de integração](referencias/matriz-de-integracao.md)).
- A profundidade de cada sistema é proporcional à necessidade da experiência atual.
- A implementação ocorre por fatias verticais jogáveis.
- As hipóteses centrais do produto são testadas antes de grandes investimentos em complexidade.

O objetivo não é construir toda a arquitetura antes do jogo, nem construir um jogo simples que precise ser refeito para acomodar a visão original. O objetivo é fazer os dois evoluírem juntos.

### 1.2 As três dimensões do Urbanworks

1. **Construção e simulação.** O jogador modifica o território, constrói, desenvolve infraestrutura, administra recursos e acompanha as consequências de suas decisões.
2. **Arquitetura e inteligência territorial.** O jogo representa relações espaciais, administrativas, econômicas, ambientais e sociais de maneira consistente, respeitando as responsabilidades de cada domínio.
3. **Explicabilidade.** O jogo permite compreender o que aconteceu, onde, por que e quais fatores contribuíram para um resultado. É parte da identidade do produto, coerente com o princípio do "realismo legível" ([Modelo de Produto, §4](02-modelo-de-produto.md)) e com as ferramentas de investigação a partir da Fase 3 ([Plano Estratégico, §5.9](00-plano-estrategico.md)).

---

## 2. PRINCÍPIOS DE DESENVOLVIMENTO

### 2.1 Arquitetura completa, profundidade progressiva

Os 13 sistemas constituem a visão funcional do produto. Devem possuir fronteiras de responsabilidade, conceitos, relações e contratos de integração coerentes desde as primeiras etapas, sem que todos os mecanismos sejam implementados imediatamente.

Cada sistema pode começar com modelos mínimos, contratos fundamentais, responsabilidades delimitadas, integrações essenciais, dados simplificados e regras provisórias explicitamente identificadas, evoluindo conforme os marcos. A ausência de uma funcionalidade avançada não deve impedir sua incorporação posterior.

### 2.2 Desenvolvimento por fatias verticais

O desenvolvimento produz experiências completas em pequenas etapas. Uma fatia vertical atravessa as camadas necessárias para demonstrar uma funcionalidade real.

Exemplo: Estrada → Lote → Implantação → Construção → Persistência → Carregamento.

Não basta criar isoladamente uma ferramenta de estradas, um sistema de lotes e um sistema de construções; é preciso demonstrar que funcionam juntos. O mesmo vale para população, economia, mobilidade, infraestrutura, administração e explicabilidade.

### 2.3 Desenvolvimento paralelo coordenado

Três trilhas paralelas:

- **Trilha A** — Arquitetura e Core.
- **Trilha B** — Simulação e Gameplay.
- **Trilha C** — Inteligência e Explicabilidade.

As trilhas não são equipes nem projetos independentes. São perspectivas de desenvolvimento que compartilham contratos, decisões, dados e critérios de validação. **Nenhuma trilha é proprietária de dados**: a propriedade segue a [matriz de propriedade de dados](referencias/matriz-de-propriedade-de-dados.md). Uma funcionalidade só é considerada integrada quando as três dimensões necessárias estão coerentes.

### 2.4 Não antecipar complexidade sem necessidade

A arquitetura deve prever expansão sem criar complexidade sem justificativa funcional. Não implementar antecipadamente:

- sistemas completos de agentes quando uma representação agregada for suficiente;
- simulações individuais quando o nível agregado atender à experiência;
- processos administrativos completos antes de existir necessidade de gameplay;
- modelos históricos avançados antes de existir conteúdo relevante para preservar;
- mecanismos de multiescala completos antes de haver experiência regional que os justifique ([Sistema 13](sistemas/13-simulacao-multiescala.md), §23);
- campos no Core para domínios futuros sem modelo de dados aprovado (decisão D-04b, [revisão integrada, §4.1](referencias/revisao-integrada-dos-sistemas.md)).

Simplificações devem preservar contratos e possibilidades de evolução.

### 2.5 A experiência do jogador é critério de validação

A correção técnica não é suficiente. Uma funcionalidade também é avaliada por compreensão, clareza, feedback, previsibilidade, consistência, facilidade de uso e relação entre decisão e consequência. O jogador não precisa conhecer a arquitetura interna para compreender o funcionamento do jogo.

---

## 3. AS TRÊS TRILHAS DE DESENVOLVIMENTO

### Trilha A — Arquitetura e Core

Estabelece as fundações técnicas e os mecanismos compartilhados: Core; identidade e ciclo de vida das entidades; comandos e operações; persistência, versionamento e integridade do estado consolidado; histórico técnico de comandos (`CommandHistory`); controle de execução (relógio e agendador, Fase 3); determinismo; contratos entre domínios; coordenação de operações compostas; recuperação; escalabilidade ([ADR 0003](decisoes/0003-desempenho-e-escalabilidade.md)); preparação para simulação multiescala.

O Core **não** absorve responsabilidades dos sistemas de domínio nem se torna dono de seus dados. Sua função é oferecer mecanismos comuns, coordenar operações quando necessário (por exemplo, a operação fundiária composta da [matriz de integração, I-023](referencias/matriz-de-integracao.md)) e garantir a integridade da execução.

### Trilha B — Simulação e Gameplay

Responsável pela experiência de construção, desenvolvimento e administração urbana: território, ruas, lotes, parcelas, construções, ocupação, população, economia, mobilidade, infraestrutura, serviços, projetos e obras, agentes, administração, eventos e evolução temporal. Prioriza funcionalidades que produzam uma experiência jogável integrada.

### Trilha C — Inteligência e Explicabilidade

Torna a simulação compreensível: indicadores, diagnósticos, identificação de problemas, análise territorial, relações causais, evidências, explicações, consequências, apoio à decisão, rastreabilidade e comparação entre cenários.

A Trilha C é uma **camada transversal de consulta, composição, contextualização e apresentação**. Ela consome dados, indicadores, diagnósticos e relações causais publicados pelos domínios; não mantém modelos próprios de mobilidade, infraestrutura, economia ou impacto. Avaliações de impacto pertencem ao [Sistema 07](sistemas/07-impacto-de-vizinhanca.md); memória histórica, ao [Sistema 11](sistemas/11-historico-e-memoria-urbana.md). Ver D-R1 (seção 5.11.1).

A explicabilidade acompanha a simulação desde os primeiros protótipos e não é uma camada adicionada ao final.

---

## 4. OS 13 SISTEMAS DO URBANWORKS

Numeração e nomes do [catálogo oficial](sistemas/00-visao-geral.md):

1. Sistema 01 — Ciclo de vida das construções.
2. Sistema 02 — Gestão fundiária e parcelas.
3. Sistema 03 — Lot Layout e implantação.
4. Sistema 04 — Mobilidade e Transporte.
5. Sistema 05 — Obras e licenciamento.
6. Sistema 06 — Infraestrutura e serviços urbanos.
7. Sistema 07 — Impacto de vizinhança.
8. Sistema 08 — Patrimônio e preservação.
9. Sistema 09 — Propriedade e agentes urbanos.
10. Sistema 10 — Riscos, desastres e recuperação.
11. Sistema 11 — Histórico e memória urbana.
12. Sistema 12 — Eventos e integração entre sistemas.
13. Sistema 13 — Simulação multiescala.

Governança e política são dimensões transversais, não um sistema numerado. **Ocupação Urbana** também é domínio transversal (ocupação efetiva e disponibilidade habitacional), com dono institucional ainda a decidir (D-02). Demografia, Economia, Fiscal e Território são domínios transversais da [matriz de propriedade de dados](referencias/matriz-de-propriedade-de-dados.md).

A existência desses sistemas não significa que todos devam estar integralmente implementados para o Early Access. Cada um evolui conforme a fase do catálogo, sua contribuição para a experiência e suas dependências.

---

## 5. ROADMAP POR MARCOS

### 5.0 Correspondência entre marcos e fases

Os marcos organizam o trabalho; **as fases e seus critérios de aceite continuam sendo os do [Plano Estratégico, §6](00-plano-estrategico.md)**. Os marcos não são estritamente sequenciais: as Fases 3 e 3.5 podem avançar em paralelo quando uma não criar dependência prematura na outra (Plano, §6.1).

| Marco | Fases do Plano | Requisito do EA? |
|---|---|---|
| Marco 0 — Consolidação arquitetural | Fim da Fase 1 (inclui o Passo 12) e consolidação documental | Sim (fundação) |
| Marco 1 — Mundo construível | Fase 2 | Sim |
| Marco 2 — Cidade funcional | Fase 3 (simulação agregada e administração) | Sim |
| Marco 3 — Cidade explicável | Fase 3 (ferramentas de investigação, painéis, licenciamento simplificado do 05, demonstração mínima do 07) | Sim |
| Fase 3.5 — Globo e terreno real | Fase 3.5 | **Sim, inegociável** |
| Marco 4 — Mundo vivo | Fases 3+, 4 (durante o EA) e 5 (pós-lançamento) | Não |
| Marco 5 — Experiência regional | Fases 3+ e 5+ (direção em estudo) | **Não** |
| Marco 6 — Early Access | Marco de entrada do Plano, §6.3 | — |

Os Marcos 4 e 5 não são pré-requisitos do EA. O Marco 6 depende dos Marcos 0 a 3 e da Fase 3.5. A entrada comercial exige também o cumprimento integral dos critérios da seção 5.25.

---

### MARCO 0 — CONSOLIDAÇÃO ARQUITETURAL

**Objetivo:** remover os bloqueios arquiteturais que impediriam o desenvolvimento integrado e paralelo, sem buscar perfeição arquitetural nem antecipar detalhes de implementação dos sistemas futuros.

#### 5.1 Trilha A — Arquitetura e Core

- Consolidar os limites de responsabilidade dos 13 sistemas.
- Identificar dependências e relações entre domínios.
- Estabelecer contratos fundamentais de integração.
- Definir a responsabilidade do Core.
- Preservar a identidade e o ciclo de vida das entidades.
- Consolidar o modelo de comandos e persistência.
- Definir princípios de determinismo.
- Identificar requisitos de execução temporal.
- Estabelecer regras de versionamento e compatibilidade.
- Identificar operações que exigem coordenação transacional entre domínios.
- Consolidar e validar a [matriz de integração](referencias/matriz-de-integracao.md).
- Registrar decisões arquiteturais aprovadas e pendentes.

#### 5.2 Trilha B — Simulação e Gameplay

- Concluir o Passo 12 da Fase 1.
- Identificar a primeira fatia vertical jogável da Fase 2.
- Definir os requisitos mínimos de construção.
- Identificar as dependências entre território, ruas, lotes e construções.
- Preparar os contratos necessários para o primeiro protótipo.
- Identificar quais sistemas participam da primeira experiência.

#### 5.3 Trilha C — Inteligência e Explicabilidade

- Definir os princípios de explicabilidade.
- Identificar quais informações precisam ser preservadas para explicar resultados.
- Identificar relações entre eventos, causas, consequências e território.
- Definir os requisitos mínimos de diagnóstico.
- Preparar os contratos para que a simulação produza informações rastreáveis.

#### 5.4 Critério de conclusão

O Marco 0 está concluído quando:

- o **Passo 12 da Fase 1** estiver concluído e registrado contra os critérios do Plano Estratégico (tag `fase1-aceite`);
- as responsabilidades fundamentais estiverem delimitadas;
- a matriz de integração estiver validada por revisão independente;
- os contratos necessários à primeira fatia vertical estiverem definidos;
- cada uma das seis [pendências do ADR 0003](decisoes/0003-pendencias-fase2.md) tiver especificação verificável, cenário de medição e critério de validação definidos antes do início da Fase 2;
- as principais ambiguidades arquiteturais bloqueadoras estiverem resolvidas;
- as dependências críticas estiverem identificadas;
- o Core possuir direção técnica coerente;
- as três trilhas puderem avançar sem depender da implementação integral dos 13 sistemas.

Não é necessário implementar toda a arquitetura para concluir este marco.

**Relação com o Modelo de Produto, §12.9.** O planejamento formal do Early Access só começa quando as quatro condições do §12.9 estiverem comprovadas: 13 sistemas documentados, integrações mapeadas (com a matriz de integração validada), Passo 12 concluído e primeiro quarteirão 3D jogável (Marco 1). O Marco 0 cobre as três primeiras; a quarta pertence ao Marco 1.

---

### MARCO 1 — MUNDO CONSTRUÍVEL (Fase 2)

**Objetivo:** demonstrar que o jogador consegue modificar o espaço físico e produzir uma cidade persistente. É o primeiro marco de gameplay.

#### 5.5 Trilha A — Arquitetura e Core

Implementar e consolidar o necessário para: identidade das entidades; operações de construção; comandos; persistência e carregamento; integridade dos dados; validação geométrica (com as cenas de cruzamentos agudos do [ADR 0005](decisoes/0005-validade-geometrica-e-viabilidade-viaria.md)); histórico técnico de operações; compatibilidade entre estruturas; primeiras operações coordenadas entre domínios (operação fundiária composta, I-023); terreno em blocos com LOD e seletor de perfil de qualidade ([ADR 0003](decisoes/0003-desempenho-e-escalabilidade.md) e suas [pendências da Fase 2](decisoes/0003-pendencias-fase2.md)).

Nenhum campo é reservado no Core para domínios futuros (D-04b).

#### 5.6 Trilha B — Simulação e Gameplay

Primeira experiência integrada:

1. Usar um **território de teste com relevo procedural** (morro e vale). A seleção de território real no globo pertence à Fase 3.5.
2. Construir ruas, inclusive avenida curva em terreno inclinado.
3. Criar e organizar lotes, inclusive desmembramento, remembramento e reparcelamento ([Sistema 02](sistemas/02-gestao-fundiaria-e-parcelas.md), Fase 2), com preservação condicionada das construções compatíveis (D-01; [Sistema 01, §4.2](sistemas/01-ciclo-de-vida-das-construcoes.md)).
4. Definir a implantação interna dos lotes ([Sistema 03](sistemas/03-lot-layout-e-implantacao.md)), com sugestão automática por lote.
5. Posicionar construções.
6. Visualizar construções e espaços urbanos em 3D.
7. **Modificar construções**. A terraplenagem, os cortes, aterros e contenções **não** pertencem a este marco: são da Fase 3.5 em diante ([Sistema 01, §3.1](sistemas/01-ciclo-de-vida-das-construcoes.md); [Sistema 03, §12.3](sistemas/03-lot-layout-e-implantacao.md)).
8. Demolir e reconstruir quando permitido (reconstrução cria nova identidade).
9. Salvar a cidade.
10. Carregar a cidade posteriormente.

O jogador controla a organização espacial do lote; o sistema não transforma o lote numa caixa padronizada com uma única implantação possível. A construção respeita as regras físicas e geométricas aplicáveis.

#### 5.7 Trilha C — Inteligência e Explicabilidade

Explicabilidade inicial simples: identificação de entidades; características dos lotes e das construções; restrições geométricas; feedback sobre operações inválidas; motivos pelos quais uma operação não pode ser realizada. Objetivo: o jogador compreende as regras espaciais e construtivas.

#### 5.8 Critério de conclusão

- O critério de aceite da Fase 2 do [Plano Estratégico, §6.1](00-plano-estrategico.md): quarteirão jogável **em terreno inclinado**, com avenida curva acompanhando o relevo, lotes sugeridos aceitos ou ajustados, prédio, mover rua, acesso inválido em vermelho, desfazer, salvar e reabrir; malhas e prévia de construção geradas a partir dos perfis de via.
- O **aceite mínimo do quarteirão** do [Modelo de Produto, §12.9](02-modelo-de-produto.md).
- A fatia vertical Estrada → Lote → Implantação → Construção → Modificação → Persistência → Carregamento completa e estável.

---

### MARCO 2 — CIDADE FUNCIONAL (Fase 3)

**Objetivo:** transformar o mundo construível numa cidade que funciona, evolui e produz consequências. Introduz a simulação urbana agregada.

#### 5.9 Trilha A — Arquitetura e Core

Implementar progressivamente: execução temporal da simulação (`SimulationClock` e `SimulationScheduler` do Core); controle de etapas; agendamento; persistência do estado temporal; determinismo entre execuções equivalentes; integração entre domínios por contratos diretos de estado, indicador e consulta; **processamento interno simples de eventos no Core, sem antecipar o [Sistema 12](sistemas/12-eventos-e-integracao-entre-sistemas.md)** (Fase 5+ no catálogo; capacidades preliminares na seção 21 do próprio 12); recuperação de operações; controle de versões das regras; diferentes frequências de simulação; benchmarks do Core e testes de independência 1 e 2 do ADR 0003.

O tempo é separado da renderização. A velocidade escolhida não altera a lógica dos domínios ([ADR 0003](decisoes/0003-desempenho-e-escalabilidade.md); [matriz de propriedade, seção VI](referencias/matriz-de-propriedade-de-dados.md)). A definição final do modelo temporal, das frequências e das granularidades depende da decisão D-05 e da validação por cenários de gameplay e desempenho.

#### 5.10 Trilha B — Simulação e Gameplay

**Ocupação e população:** ocupação das construções; disponibilidade habitacional; população agregada por zona; distribuição territorial; necessidades urbanas básicas. Depende de D-02 e D-03.

**Economia:** representação **agregada**: atividade econômica, empregos, consumo, produção, receitas e despesas. Não fazem parte do EA nem da 1.0: classes A–E individuais, renda por morador, renda familiar detalhada e aluguel por unidade e família ([Modelo de Produto, §10.3](02-modelo-de-produto.md)). Depende de D-04.

**Finanças públicas:** receitas, despesas, caixa e orçamento; **tributação básica e repasses previstos no pacote regional**; **orçamento municipal separado do orçamento escolar e dos demais entes** (distrito escolar, condado, distritos especiais), com cada receita indo aos beneficiários que o pacote declara ([Plano Estratégico, Fase 3](00-plano-estrategico.md); [Modelo de Produto, §11.4](02-modelo-de-produto.md)).

**Mobilidade:** rede operacional; demanda agregada; deslocamentos; congestionamento; acessibilidade; relação entre localização e atividade ([Sistema 04](sistemas/04-mobilidade-e-transporte.md), Fase 3).

**Infraestrutura:** redes e serviços; capacidade; consumo; disponibilidade; falhas agregadas ([Sistema 06](sistemas/06-infraestrutura-e-servicos-urbanos.md), Fase 3).

**Administração e governança:** indicadores; receitas e despesas; capacidade de intervenção; **políticas configuráveis com aprovação popular, apoio do conselho e legitimidade institucional em forma simplificada** ([Modelo de Produto, §7.5 e §12.2](02-modelo-de-produto.md)). A Central de Decisões é a solução proposta para organizar e apresentar pendências institucionais. Sua formalização e validação cabem ao planejamento da Fase 3, considerando a delegação e a proteção de prazos descritas na [matriz de propriedade, seções 6.10 a 6.12](referencias/matriz-de-propriedade-de-dados.md).

**Tempo:** evolução da cidade; ciclos de atividade; mudanças de demanda; consequências acumuladas; processos com duração.

A implementação prioriza os mecanismos que produzem interações significativas.

#### 5.11 Trilha C — Inteligência e Explicabilidade

> **Diretriz de produto aprovada para este roadmap:** a explicabilidade deve ser validada **antes da conclusão formal do Marco 2**. Durante o Marco 2 existe um protótipo funcional de explicabilidade simplificada; sua consolidação pertence ao Marco 3.

**Funcionalidades mínimas do protótipo:**

1. **Diagnóstico.** Identificar problemas relevantes: congestionamento, falta de serviços, insuficiência de infraestrutura, baixa acessibilidade, problemas de ocupação, desequilíbrios econômicos básicos. Os diagnósticos são produzidos pelos domínios responsáveis (04, 06, Economia, Ocupação) a partir de seus próprios indicadores.
2. **Contexto territorial.** Localizar onde o problema acontece e sua distribuição, não apenas um indicador geral da cidade.
3. **Causalidade.** Apresentar relações causais **declaradas e sustentadas pelo domínio responsável**. Exemplo: o Sistema 04 declara que o tempo de viagem num trecho aumentou por congestionamento; a Economia declara que usa a acessibilidade para a atividade local. A relação só aparece quando está efetivamente representada pelos dados e mecanismos disponíveis.
4. **Explicação.** O que aconteceu; onde; quando (instantes de origem, `OccurredAt`, sem exigir o Sistema 11); quais fatores contribuíram; quais consequências foram observadas; quais informações ainda são desconhecidas (qualidade de dados da [matriz de propriedade, regra II.3](referencias/matriz-de-propriedade-de-dados.md)).
5. **Possibilidades de intervenção.** Quais elementos da cidade podem ser modificados para enfrentar o problema. O protótipo não precisa recomendar a melhor solução.

**Diagnóstico urbano não é avaliação de impacto.** O protótipo do Marco 2 trata do diagnóstico de problemas da cidade. A avaliação de impacto de uma intervenção (fonte, receptor, área de influência, cenário sem intervenção, fotografia da decisão) pertence ao Sistema 07 e entra no Marco 3. O protótipo **não antecipa** o Sistema 07 nem os processos do Sistema 05.

**Limites do protótipo.** Não é necessário implementar integralmente: avaliações completas de impacto; processos administrativos complexos; fotografias decisórias completas; toda a estrutura de evidências; modelos avançados de causalidade; ferramentas completas de auditoria.

**Teste obrigatório de compreensão.** Um problema real da simulação é apresentado a uma pessoa que não participou do desenvolvimento. Ela deve identificar o problema, sua localização, suas principais causas conhecidas, suas consequências e as possibilidades básicas de intervenção. O teste avalia a compreensão do jogador, não apenas a correção técnica.

##### 5.11.1 D-R1 — Diagnóstico urbano (proposta arquitetural)

**Natureza:** proposta arquitetural adotada por este roadmap. **Dependência a formalizar antes da implementação do protótipo de explicabilidade do Marco 2**, em documento superior (ADR ou atualização da matriz de propriedade e da matriz de integração).

1. Cada domínio é proprietário dos seus próprios dados, indicadores, diagnósticos e relações causais.
2. A Trilha C é uma camada transversal de consulta, composição, contextualização e apresentação.
3. A Trilha C não se torna proprietária dos dados dos domínios e não mantém modelo paralelo de nenhum deles.
4. Relações causais só podem ser apresentadas quando declaradas e sustentadas pelo domínio responsável.
5. Correlações e hipóteses não verificadas são identificadas como tais e nunca apresentadas como causalidade.

Esta proposta segue o mesmo padrão da Central de Decisões (projeção que não é dona das decisões) e não antecipa a implementação do Sistema 07.

#### 5.12 Critério de conclusão

- O critério de aceite da Fase 3 do [Plano Estratégico](00-plano-estrategico.md): cidade pequena que cresce, gera trânsito e fecha contas; o jogador entende o porquê pelos painéis.
- Funcionamento sistêmico: os principais domínios interagem de maneira consistente.
- O tempo produz consequências compreensíveis.
- Simulação persistente e reproduzível conforme as regras de determinismo (testes do ADR 0003).
- Camada política mínima e finanças públicas por ente funcionando.
- Problemas urbanos identificáveis, e o jogador compreende suas principais causas e consequências pelo protótipo de explicabilidade, com o teste de compreensão aprovado.

Uma cidade tecnicamente funcional, mas incompreensível para o jogador, não é considerada uma experiência validada.

---

### MARCO 3 — CIDADE EXPLICÁVEL (Fase 3)

**Objetivo:** transformar a explicabilidade numa capacidade estruturada e integrada. O Marco 2 prova que a explicabilidade funciona na forma simplificada; o Marco 3 a aprofunda e consolida. Este marco é um dos principais diferenciais do produto.

#### 5.13 Trilha A — Arquitetura e Core

Aprofundar: rastreabilidade; proveniência dos dados; versionamento de avaliações; persistência de evidências; relações causais declaradas; integração entre diagnósticos e eventos; contexto temporal e territorial; recuperação e consulta de resultados; consistência entre dados utilizados e explicações apresentadas.

#### 5.14 Trilha B — Simulação e Gameplay

Aprofundar as relações entre uso do solo, construções, mobilidade, infraestrutura, ocupação, economia, serviços, atividade urbana, administração e decisões do jogador, para que a explicabilidade produza análises úteis.

A Trilha B implementa os mecanismos funcionais dos Sistemas 05 e 07 previstos para a Fase 3. O 05 conduz os processos administrativos de obras e licenciamento e decide sobre o projeto. O 07 produz e mantém as avaliações de impacto. A [matriz de integração](referencias/matriz-de-integracao.md) distingue a solicitação do 05 ao 07 (I-061) do retorno da avaliação ao 05 (I-062).

- **Sistema 05:** registro simplificado de projetos e obras, estados administrativos básicos, licenciamento simplificado e registro de decisões vinculadas às avaliações do 07 ([Sistema 05, §17](sistemas/05-obras-e-licenciamento.md)). Fiscalização, embargos e processos complexos ficam no Marco 4.
- **Sistema 07:** avaliação agregada inicial e a demonstração mínima da Fase 3 (cenário sem intervenção e duas alternativas, receptores sensíveis, dados vindos do 04 e do 06, fotografia da avaliação vinculada à decisão do 05) ([Sistema 07, §21](sistemas/07-impacto-de-vizinhanca.md)).

#### 5.15 Trilha C — Inteligência e Explicabilidade

A Trilha C apresenta e contextualiza os resultados publicados pelos domínios. O jogador pode investigar diagnósticos, relacionar fontes, exposição e receptores no território, comparar cenários e consultar as evidências, consequências, limitações e incertezas de cada decisão. Os dados, cálculos e processos permanecem nos domínios de origem.

A explicação respeita o conhecimento efetivamente disponível na simulação. Não inventa causalidades, detalhes individuais ou evidências.

#### 5.16 Critério de conclusão

A explicabilidade deixa de ser um conjunto de indicadores e se torna capacidade integrada: o jogador investiga problemas, compreende relações territoriais e analisa consequências de decisões. Inclui o critério das ferramentas de investigação do [Plano Estratégico, §5.9](00-plano-estrategico.md): toda decisão tem painel que mostra o porquê.

A demonstração mínima do [Sistema 07, §21](sistemas/07-impacto-de-vizinhanca.md) deve comprovar que o Sistema 05 registra e conduz o licenciamento simplificado e que o 07 avalia os impactos antes da decisão. O jogador compara o cenário sem intervenção com pelo menos duas alternativas de implantação e identifica os impactos relevantes, as evidências, as limitações e as incertezas apresentadas. O 07 preserva a fotografia da avaliação utilizada e o 05 mantém o vínculo com a decisão administrativa.

A demonstração usa os resultados básicos dos Sistemas 04 e 06 disponíveis na Fase 3. Sem esses dados, as dimensões independentes podem avançar, mas as avaliações de mobilidade ou infraestrutura afetadas permanecem incompletas. A demonstração não exige a implementação integral dos quatro sistemas.

---

### FASE 3.5 — GLOBO E TERRENO REAL

A Fase 3.5 é **requisito obrigatório e inegociável para o Early Access** ([Modelo de Produto, §12.2](02-modelo-de-produto.md); [Plano Estratégico, §6.3](00-plano-estrategico.md)). Se atrasar, o EA é adiado; não se lança sem globo, sem seleção geográfica ou com terreno só procedural.

**Posição:** pode avançar **em paralelo** aos Marcos 2 e 3 quando uma frente não criar dependência prematura na outra (Plano, §6.1). Não precisa esperar a conclusão da cidade explicável.

Não se confunde com a simulação regional (Marco 5). Seu objetivo é que o jogador inicie a experiência num território geográfico real.

#### Fase 3.5 — Objetivos e critérios de aceite

Os critérios são os do [Plano Estratégico, §6.2](00-plano-estrategico.md), e as regras técnicas as do [ADR 0002](decisoes/0002-terreno-real.md):

- abrir o globo e selecionar coordenadas em **diferentes regiões do planeta**;
- gerar áreas a partir de dados reais, sem mapa preparado à mão para cada local;
- validar as localidades e condições geográficas listadas no Plano, §6.2 (ver divergência V-1 na seção 10);
- relevo coerente com a fonte de dados; **água e costa** representadas quando os dados existirem;
- construir ruas e lotes sobre o terreno gerado;
- salvar origem geográfica, recorte, parâmetros e terreno processado; **reabrir sem conexão à internet** com o mesmo terreno;
- informar falha, baixa resolução ou ausência de dados sem trocar o local escolhido em silêncio;
- tamanho máximo do recorte, resolução, tempo de geração e memória medidos e documentados;
- teste de independência 3 do ADR 0003 (carregamento geográfico assíncrono).

**Referências administrativas.** Limites e nomes de unidades administrativas podem contextualizar a área escolhida **quando houver dados adequados**. Isso é identificação contextual, opcional, e **não** exige cartografia completa de limites municipais, reprodução de zoneamento, nem simulação de múltiplos governos ([Modelo de Produto, §8.2](02-modelo-de-produto.md); [arquitetura territorial, §11](referencias/arquitetura-territorial-e-integracao-regional.md)). A elevação do terreno sozinha não identifica divisas. A preservação da distinção entre geografia e administração segue a arquitetura territorial.

#### Fase 3.5 — Pacotes regionais

O pacote regional fornece **regras, instituições, competências, tipologias e parâmetros**: regras territoriais e de construção, referências administrativas, parâmetros regionais, normas e particularidades locais, configurações da experiência. **A geografia vem dos dados globais** do pipeline de terreno ([ADR 0002](decisoes/0002-terreno-real.md)), não do pacote.

- A experiência inicial do EA exige o pacote regional mínimo dos **Estados Unidos** (`packs/usa`, [ADR 0004](decisoes/0004-pacote-usa.md), Modelo de Produto, §§11.2 e 12.8). Esse requisito independe do Marco 5 e dispensa antecipar múltiplos municípios simulados, governos autônomos, delegação regional ou administração territorial avançada.
- O **Brasil** permanece como [expansão regional futura](futuras-expansoes/brasil/README.md) — primeiro DLC regional, depois de uma 1.0 jogável e consolidada (Modelo de Produto, §13.3) —, sem incorporar regras brasileiras ao modelo-base.
- Regiões sem pacote próprio podem oferecer experiência baseada no **Global Baseline**, decisão **condicional** avaliada na Fase 3 (Modelo de Produto, §12.8). O globo e o terreno permanecem globais mesmo quando a disponibilidade de regras é limitada.
- O Core não é condicionado às particularidades de nenhum país.

#### Fase 3.5 — Critério de conclusão

Os critérios do Plano, §6.2, cumpridos e registrados.

---

### MARCO 4 — MUNDO VIVO

**Objetivo:** aprofundar a cidade como ambiente dinâmico, social, econômico, administrativo e histórico. **Não é requisito do EA.** Parte relevante ocorre durante o EA (Fase 4) e parte depois do lançamento (Fase 5).

#### 5.17 Trilha A — Arquitetura e Core

Aprofundar: persistência de relações complexas; ciclos de vida de entidades; eventos históricos; relações entre agentes; operações administrativas; recuperação após eventos; integração entre domínios; evolução de estruturas persistentes.

#### 5.18 Trilha B — Simulação e Gameplay

- **Propriedade e agentes** ([Sistema 09](sistemas/09-propriedade-e-agentes-urbanos.md)): proprietários, agentes urbanos, relações de propriedade, decisões econômicas, interesses e conflitos.
- **Patrimônio** ([Sistema 08](sistemas/08-patrimonio-e-preservacao.md)): bens protegidos, designações, restrições, conflitos entre desenvolvimento e conservação.
- **Riscos e desastres** ([Sistema 10](sistemas/10-riscos-desastres-e-recuperacao.md)): ameaças, ocorrências, exposição, vulnerabilidade, resposta, recuperação.
- **Histórico e memória** ([Sistema 11](sistemas/11-historico-e-memoria-urbana.md)): eventos relevantes, mudanças territoriais, decisões, consulta ao passado.
- **Obras e licenciamento** ([Sistema 05](sistemas/05-obras-e-licenciamento.md), Fase 3+): etapas de execução, cronogramas, fiscalização, irregularidades, embargos, processos complexos.
- **Garagens e estacionamento (Fase 4, durante o EA):** o jogador escolhe e configura soluções subterrâneas, laterais, integradas e independentes conforme as condições de implantação, a circulação e as regras regionais aplicáveis ([Modelo de Produto, §6.4 e §12.4](02-modelo-de-produto.md)). A Fase 4 é critério da 1.0.
- **Economia por morador e família (Fase 5):** **atualização gratuita posterior ao lançamento**, fora do EA e da 1.0 ([Modelo de Produto, §10.4 e §12.3](02-modelo-de-produto.md)).

#### 5.19 Trilha C — Inteligência e Explicabilidade

Aprofundar: análises históricas; explicação de decisões; avaliação de consequências; comparação de períodos; análise de riscos e de patrimônio; relações entre agentes e território; avaliação de resultados administrativos; conflitos e efeitos indiretos.

#### 5.20 Critério de conclusão

Concluído progressivamente, conforme cada capacidade seja integrada e validada pelos critérios de sua fase no Plano. Não é requisito para a entrada no EA.

---

### MARCO 5 — EXPERIÊNCIA REGIONAL

**Objetivo:** evoluir de uma cidade individual para uma experiência territorial integrada. **Não é requisito do EA.** O conteúdo deste marco é **direção de produto em estudo** ([arquitetura territorial](referencias/arquitetura-territorial-e-integracao-regional.md), que é referência e não decisão aprovada); cada capacidade depende de decisão futura.

#### 5.21 Trilha A — Arquitetura e Core

Aprofundar: representação geográfica; unidades administrativas; relações entre territórios; governança distribuída; delegação administrativa; simulação em diferentes escalas ([Sistema 13](sistemas/13-simulacao-multiescala.md)); carregamento territorial; grandes extensões geográficas; agregação e refinamento de dados; integração entre municípios; persistência de contexto territorial.

Tiles são unidades técnicas de carregamento, processamento e renderização, não unidades administrativas. Geografia, divisões administrativas, estrutura urbana, governança e resolução da simulação permanecem conceitualmente distintas. Nenhum sistema presume que unidade administrativa = cidade = tile = administração única.

#### 5.22 Trilha B — Simulação e Gameplay

Possibilidades a desenvolver progressivamente, sujeitas a decisão: territórios com múltiplas unidades administrativas; municípios identificáveis; crescimento urbano autônomo de vizinhas; interdependência econômica; infraestrutura regional; mobilidade intermunicipal; cooperação; delegação administrativa; governos municipais; administração regional; expansão territorial.

As cidades vizinhas poderão crescer autonomamente, ser simuladas de forma agregada, ser administradas diretamente, receber competências delegadas ou participar de cooperação. Assumir o governo de uma vizinha não a promove automaticamente a outra resolução, e detalhar uma área agregada não gera lotes e edifícios por si só ([Sistema 13, §4.4](sistemas/13-simulacao-multiescala.md); questão aberta D-10). A ampliação do recorte depende de disponibilidade de dados e condições de jogo (arquitetura territorial, §4).

#### 5.23 Trilha C — Inteligência e Explicabilidade

Diagnósticos regionais; comparações entre municípios; fluxos intermunicipais; dependências territoriais; distribuição regional de serviços; impactos que atravessam fronteiras administrativas; análise de políticas regionais; consequências da delegação; explicações em diferentes escalas.

#### 5.24 Critério de conclusão

Experiência regional integrada, com coerência entre escalas de simulação e administração. Os critérios serão definidos quando o marco for planejado.

---

### MARCO 6 — EARLY ACCESS

**Objetivo:** disponibilizar uma experiência principal jogável, consistente e capaz de validar a identidade do Urbanworks com jogadores reais. Early Access não significa metade da visão final nem os 13 sistemas completos.

#### 5.25 Requisitos obrigatórios para entrada no Early Access

Integralmente os do [Modelo de Produto, §12.2](02-modelo-de-produto.md), e do [Plano Estratégico, §6.3](00-plano-estrategico.md):

- **Fase 1** — Core geométrico 2D (Marco 0, com o Passo 12).
- **Fase 2** — construção 3D e geometria em relevo, com Lot Layout (Marco 1).
- **Fase 3** — simulação agregada, administração e **políticas configuráveis com aprovação popular, apoio do conselho e legitimidade em forma simplificada**; **tributação básica e repasses** previstos no pacote regional; **orçamento municipal separado do orçamento escolar** e dos demais entes (Marcos 2 e 3).
- **Fase 3.5** — globo e geração de terreno geográfico real, com os critérios do Plano, §6.2 (água e costa, várias regiões do planeta, reabrir sem rede). **Inegociável.**
- Ciclo principal completo e funcional: escolher localização → gerar terreno → construir → simular → administrar → investigar consequências.
- Sistema de salvamento e carregamento estável; estabilidade adequada para uso comercial.
- Onboarding suficiente para orientar novos jogadores.
- Qualidade técnica e visual mínima adequada para uma primeira versão comercial.
- **Verificação de nome concluída** ([Modelo de Produto, §15.4](02-modelo-de-produto.md)), porque o EA é o primeiro anúncio público.

**Explicabilidade** (diretriz de produto deste roadmap): diagnósticos, contexto territorial, relações causais declaradas pelos domínios, explicações, consequências e ferramentas básicas de compreensão, validadas pelo teste do Marco 2 e consolidadas no Marco 3. O registro desta exigência no Modelo de Produto, §12.2, está pendente (V-2).

A experiência apresenta, de forma integrada:

- **Construção:** território geográfico real; ruas; lotes; implantação; construções; modificação e demolição; persistência.
- **Simulação:** ocupação; população agregada; economia agregada; finanças públicas por ente; mobilidade; infraestrutura; serviços; evolução temporal.
- **Administração:** políticas configuráveis e camada política mínima. A Central de Decisões (§5.10) é uma solução proposta, sem exigência de adoção específica para entrar no EA.
- **Explicabilidade:** como acima.
- **Experiência:** interface utilizável; feedback adequado; desempenho aceitável; estabilidade; salvamento e carregamento; tutorial ou mecanismos de aprendizagem; ausência de bloqueios críticos de gameplay.

#### 5.26 O que evolui durante o Early Access e o que vem depois

**Durante o EA** (Modelo de Produto, §12.3): Fase 4 (garagens e estacionamento); critérios restantes da Fase 6; melhorias visuais e de interface; desempenho; correções; balanceamento; evolução do sistema geográfico. Podem continuar em desenvolvimento: patrimônio, histórico, agentes avançados, riscos e desastres avançados, processos administrativos complexos, ferramentas avançadas de análise, governança regional e multiescala.

**Depois do lançamento:** **economia por morador e família (Fase 5), como atualização gratuita, fora do EA e da 1.0** (Modelo de Produto, §10.3 e §10.4).

A ausência desses mecanismos não compromete a experiência principal.

#### 5.27 Estratégia de Early Access

O EA é um período ativo de validação e evolução: validar a construção, a qualidade da simulação, a compreensão do jogador, a interface, o desempenho e a estabilidade; identificar prioridades; ajustar sistemas conforme o comportamento real dos jogadores.

A cada 12 meses de EA há uma **revisão formal dos critérios de saída para a 1.0**, com avanços, critérios atendidos e pendentes, riscos, proximidade da 1.0 e prioridades do próximo ciclo, **com resultado comunicado publicamente aos jogadores** ([Modelo de Produto, §12.6](02-modelo-de-produto.md)). A revisão não cria data automática para a 1.0.

---

## 6. RELAÇÃO ENTRE EARLY ACCESS E VERSÃO 1.0

**A definição da 1.0 é a do [Modelo de Produto, §12.5](02-modelo-de-produto.md), e do [Plano Estratégico, §6.4](00-plano-estrategico.md):** a 1.0 acontece quando a **Fase 4** estiver aprovada e os **quatro grupos de critérios da Fase 6** (visual, experiência, estabilidade e desempenho, com hardware de referência documentado e as condições do Modelo, §16.5) forem cumpridos. Não há data artificial para encerrar o EA. A Fase 5 não é requisito da 1.0.

Objetivos de evolução como maior variedade de conteúdo, explicabilidade mais sofisticada, administração avançada e experiência regional mais completa orientam o desenvolvimento, mas **não são critérios da 1.0**, salvo nova decisão de produto registrada no Modelo.

O EA prioriza: experiência principal funcional; construção; cidade viva; simulação integrada; explicabilidade validada; geografia real; estabilidade suficiente; evolução orientada pelo feedback.

Nenhuma DLC é desenvolvida ou lançada antes de uma versão 1.0 jogável e consolidada (Modelo de Produto, §13.3).

---

## 7. REGRAS DE VALIDAÇÃO ENTRE MARCOS

Cada marco tem critérios objetivos de conclusão, ancorados nos critérios de aceite das fases do Plano. A conclusão técnica de uma funcionalidade não é automaticamente sua validação como experiência de produto. Cada entrega é avaliada em três dimensões:

1. **Correção arquitetural:** responsabilidades respeitadas; contratos preservados (matriz de integração); domínios integrados; persistência consistente; compatibilidade com a arquitetura.
2. **Funcionamento da simulação:** regras executadas corretamente; consequências produzidas; dados consistentes; interações funcionando; desempenho aceitável.
3. **Compreensão do jogador:** interface compreensível; feedback suficiente; causas e consequências identificáveis; diagnósticos úteis; decisões compreensíveis.

Uma entrega não é concluída apenas porque compila ou passa nos testes unitários. Quando aplicável, há teste integrado e validação de gameplay.

---

## 8. PRINCÍPIOS DE ESCOPO E PRIORIZAÇÃO

1. Nenhum sistema é desenvolvido ignorando seus contratos de integração.
2. Nenhum domínio assume responsabilidades de outro.
3. O Core não se torna repositório de regras de domínio nem dono de seus dados.
4. A profundidade de implementação acompanha as necessidades do produto.
5. Funcionalidades avançadas não bloqueiam experiências fundamentais.
6. Simplificações preservam caminhos de evolução.
7. A implementação prioriza fatias verticais.
8. As três trilhas avançam coordenadamente.
9. A explicabilidade acompanha a simulação desde o Marco 2.
10. A arquitetura territorial é preservada mesmo com a experiência inicial concentrada em uma cidade.
11. Decisões arquiteturais aprovadas não são reabertas sem justificativa concreta.
12. Novas funcionalidades demonstram seu valor para a experiência ou para a arquitetura.
13. O roadmap orienta prioridades; não justifica complexidade prematura nem redefine documentos superiores.

---

## 9. DEPENDÊNCIAS ABERTAS

| ID | Dependência | Necessária para | Origem |
|---|---|---|---|
| ADR 0003 | Especificar instanciamento com culling espacial, divisão CPU/GPU e transições LOD/HLOD. Definir como validar a organização dos dados e o processamento em lote. Calibrar orçamentos de materiais e texturas e parâmetros dos perfis de qualidade com benchmarks | Preparação no Marco 0, antes da Fase 2 (§5.4). A calibração depende dos resultados medidos | [Seis pendências do ADR 0003](decisoes/0003-pendencias-fase2.md) |
| D-R1 | Formalizar a divisão do diagnóstico urbano (seção 5.11.1) em documento superior | Protótipo de explicabilidade do Marco 2 | Este roadmap |
| D-R4 | Validação independente da matriz de integração | Marco 0 | Sequência acordada |
| D-R5 | Passo 12 da Fase 1 | Marco 0 | Plano Estratégico |
| D-02 | Dono institucional da Ocupação Urbana | Marco 2 | [Revisão integrada](referencias/revisao-integrada-dos-sistemas.md) |
| D-03 | Consolidador da população presente | Marco 2 | Revisão integrada |
| D-04 | Dono dos dados econômicos | Marco 2 | Revisão integrada |
| D-05 | Modelo temporal (passo, calendário, velocidades) | Marco 2 | Revisão integrada; matriz de propriedade, VI |
| D-07 | Undo depois do avanço do tempo | Marco 2 | Revisão integrada |
| D-09 | Unidade mínima e repartição das células | Multiescala (Marco 5; mínimo no Marco 2) | Revisão integrada |
| D-10 | Materialização física de áreas agregadas | Marco 5 | Sistema 13, Q-04 |
| D-11 | Ordem entre entrega de obra e busca de moradia | Marco 2 | Revisão integrada |
| D-08 | Individualização pontual na Fase 3 (depende da revisão do Sistema 09) | Marco 2, se adotada | Revisão integrada |

---

## 10. DIVERGÊNCIAS REGISTRADAS PARA VALIDAÇÃO

As divergências entre as diretrizes registradas nesta versão e os documentos superiores permanecem abertas até decisão explícita. A aprovação do roadmap por si só não as encerra.

| ID | Divergência | Situação |
|---|---|---|
| V-1 | O [Plano Estratégico, §6.2](00-plano-estrategico.md), ainda lista a validação de dez cidades brasileiras como critério da Fase 3.5. Com a estratégia US-First (ADR 0004) e o Brasil como expansão futura, esse critério pode precisar de revisão. O roadmap preserva o Plano e não altera a lista | Decisão de produto pendente; altera o Plano |
| V-2 | A explicabilidade validada (protótipo no Marco 2, consolidação no Marco 3) é diretriz de produto aprovada para este roadmap, mas não consta como requisito explícito do [Modelo de Produto, §12.2](02-modelo-de-produto.md). Até o Modelo ser atualizado, o requisito existe neste roadmap, coerente com o Plano, §5.9 (ferramentas de investigação) e §6.4 (painéis explicam resultados) | Aberta. Encerrar mediante atualização aprovada do Modelo §12.2 que exija expressamente a explicabilidade na entrada do EA, com validação inicial no Marco 2 e consolidação no Marco 3, ou mediante decisão explícita de produto que revise a exigência e determine a atualização correspondente do roadmap |
| V-3 | A correspondência Marco ↔ Fase (seção 5.0) é proposta deste roadmap. O Plano Estratégico ainda organiza o trabalho só por fases | Atualização do Plano opcional; até lá, o Plano prevalece |

---

## 11. INDICADORES DE SUCESSO DO PRODUTO

- **Construção:** o jogador constrói e organiza o espaço urbano com liberdade e previsibilidade?
- **Simulação:** a cidade funciona como sistema integrado, em que decisões produzem consequências?
- **Explicabilidade:** o jogador compreende o que aconteceu, onde e por quê?
- **Administração:** o jogador toma decisões e compreende seus efeitos?
- **Território:** a arquitetura permite evoluir de uma cidade para uma região sem reconstruir o produto?
- **Evolução:** o jogo recebe novos sistemas, regras e pacotes regionais sem comprometer a consistência das experiências anteriores?

---

## 12. ESTRATÉGIA DE EXECUÇÃO

O desenvolvimento é orientado por entregáveis e critérios de validação, não por datas artificiais ([Modelo de Produto, §12.7](02-modelo-de-produto.md): nenhuma fase tem data de entrega).

Ferramentas de desenvolvimento assistido por IA podem acelerar implementação, documentação e testes. A velocidade de produção de código não elimina revisão arquitetural, integração, testes, validação de gameplay, avaliação de desempenho, testes de compreensão e revisão de decisões.

O trabalho avança em paralelo sempre que contratos e dependências estiverem suficientemente claros.

---

## 13. DIRETRIZ FINAL

O Urbanworks é desenvolvido preservando três objetivos:

1. Uma arquitetura capaz de sustentar a visão completa do produto.
2. Uma experiência jogável, funcional e integrada, entregue progressivamente.
3. Um jogador que compreende a cidade e as consequências de suas decisões.

O projeto não sacrifica a visão de longo prazo por uma entrega rápida, nem a existência de um produto jogável por uma arquitetura teoricamente completa.

A explicabilidade evolui junto com a simulação: diagnósticos e relações causais simplificadas no Marco 2, maturidade no Marco 3.

O Early Access é a primeira experiência principal validada do Urbanworks: uma cidade construível, funcional, geograficamente contextualizada e explicável.

A ambição do Urbanworks não é apenas permitir que o jogador construa uma cidade. É permitir que ele compreenda como ela funciona, como evolui e por que se transforma.
