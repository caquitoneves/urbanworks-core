# Urbanworks — Revisão integrada dos 13 sistemas

> **Papel do documento** — registro da revisão integrada da documentação dos 13 sistemas, feita antes do Passo 12 e da Fase 2. Identifica conflitos, lacunas de responsabilidade e decisões pendentes que só aparecem quando os sistemas são lidos em conjunto. **Não é decisão aprovada.** A seção 5 registra a situação de cada correção; a seção 4.1, as direções recomendadas ainda sujeitas a aprovação. As relações levantadas aqui alimentam a [matriz de integração](matriz-de-integracao.md).

**Base da revisão:** `main` em `1ef93e6` (12/12/2026), que contém esta revisão e a matriz de integração 0.1, sobre os Sistemas 11–13 já com os refinamentos de `baead2e` (`TransitionId`, garantia de atendimento, agente sintético, ordem temporal).

**Situação das correções e decisões:** C-01 a C-09 aplicadas. D-01, D-04b e D-06 aprovadas em 12/12/2026 e aplicadas aos documentos (seção 4.1). A matriz de integração está na versão 0.4.
**Documentos lidos integralmente:** Sistemas 01 a 13, [visão geral](../sistemas/00-visao-geral.md), [matriz de propriedade de dados](matriz-de-propriedade-de-dados.md), [arquitetura territorial](arquitetura-territorial-e-integracao-regional.md), [Modelo de Produto](../02-modelo-de-produto.md) (seções de produto, EA e desempenho) e [ADR 0003](../decisoes/0003-desempenho-e-escalabilidade.md).
**Contexto da revisão.** As evidências de código foram colhidas na base anterior. As decisões de produto permanecem registradas. Verificar o estado técnico na [estrutura Unity](../01-estrutura-do-projeto.md).

---

## 1. Critérios da revisão

Cada sistema foi conferido contra os demais nos oito eixos abaixo.

| Eixo | Pergunta |
|---|---|
| Propriedade | Cada dado tem um único dono de escrita? |
| Fronteiras | Um sistema assume responsabilidade de outro? |
| Temporalidade | Cadências, prazos e ordem de consumo são compatíveis? |
| Espacialidade | As unidades territoriais usadas são as mesmas ou têm correspondência? |
| Fases | As fases propostas nos documentos respeitam o catálogo? |
| Determinismo | Fontes de aleatoriedade e ordenação são compatíveis? |
| Persistência | O que precisa sobreviver ao save está identificado? |
| Responsabilidade | Domínios transversais citados têm dono? |

Classificação dos achados: **Conflito** (dois documentos dizem coisas incompatíveis); **Lacuna** (responsabilidade ou contrato sem dono); **Nomenclatura** (mesmo termo com sentidos diferentes, ou nomes diferentes para a mesma coisa); **Decisão pendente** (precisa de escolha de produto ou de arquitetura). Severidade: **Alta** bloqueia contratos da Fase 2 ou 3; **Média** gera retrabalho se não for resolvida antes da implementação; **Baixa** é ajuste de texto.

---

## 2. Visão de conjunto

| Sistema | Status declarado no documento | Catálogo | Fase | Observação da revisão |
|---|---|---|---|---|
| 01 | Documento mestre | Mestre | 2 | Coerente; divergência 01 × 02 resolvida por D-01 |
| 02 | Proposta | Proposta | 2 | Lot × Parcel em aberto |
| 03 | "Documento mestre proposto" | Proposta | 2 | Mesmo sentido, redação diferente (corrigido, C-07) |
| 04 | Documento mestre | Mestre | 2–5 | Coerente; ângulo de 10° decidido pelo ADR 0005 (D-06) |
| 05 | Documento mestre | Mestre | 3 | Não mencionava a Central de Decisões (corrigido, C-02) |
| 06 | "Documento mestre consolidado" | Mestre | 3 | Mais curto que os demais; nomes de domínios e `packs/brazil` corrigidos (C-03, C-07) |
| 07 | Documento mestre | Mestre | 3 | Coerente |
| 08 | Proposta | Proposta | 3+ | Reservas da Fase 2 não adotadas (D-04b) |
| 09 | Proposta | Proposta | 3–5 | Reservas da Fase 2 e enum de ocupação não adotados (D-04b) |
| 10 | Proposta | Proposta | 3+ | Ambiguidade de "interdição" no §17 (corrigido, C-01) |
| 11 | Proposta | Proposta | 5 | Harmonizado nesta etapa |
| 12 | Proposta | Proposta | 5+ | Harmonizado nesta etapa |
| 13 | Proposta | Proposta | 5+ (mínimo 3) | Revisado nesta etapa |

**Domínios transversais sem documento próprio:** Território, Geografia, Demografia, Ocupação Urbana, Economia, Fiscal e Governança (com a Central de Decisões). Eles aparecem como produtores e consumidores em quase todos os sistemas, mas existem apenas como linhas da matriz de propriedade. Isso é aceitável nesta etapa, desde que a matriz de integração os trate explicitamente como produtores sem contrato documentado.

---

## 3. Achados

### 3.1 Propriedade e responsabilidade

| ID | Tipo | Sev. | Sistemas | Achado | Recomendação |
|---|---|---|---|---|---|
| R-01 | Conflito | Média | 10, 01, 05, matriz | A tabela do 10, §17, atribui ao 01 "condição física, **interdição**, reparação...". A matriz atribui o ato de interdição ao 05; o 10, §12.6, registra a necessidade de isolamento; o 01 representa a condição física | Corrigir a linha do 01 no 10, §17: "condição física, reparação, demolição e reconstrução"; incluir a separação ameaça (10) × isolamento (10) × condição física (01) × ato (05) × restrição de circulação (04) × disponibilidade de serviço (06) × direitos (09) × disponibilidade habitacional (Ocupação) |
| R-02 | Lacuna | **Alta** | 01, 04, 05, 06, 09, 10, 13, matriz | Ocupação Urbana é consumida por sete sistemas e não tem dono institucional ("a definir" na matriz). Unidades vagas, domicílios, vínculos residenciais e desocupação dependem disso | Decidir o dono antes dos contratos da Fase 3 (D-02) |
| R-03 | Lacuna | Média | 04, 07, 10, matriz | População presente consolidada não tem consolidador (matriz, questão 1) | Decidir antes da Fase 3 (D-03) |
| R-04 | Lacuna | Média | Matriz, 07, 09, 10 | A matriz marca "Qual domínio é proprietário dos dados econômicos?" como aberta, mas várias linhas já atribuem dados à Economia | Registrar a decisão ou manter as linhas como propostas condicionadas (D-04) |
| R-05 | Lacuna | Média | 05, 01–08 | A Central de Decisões aparece nos Sistemas 09, 10, 12 e na matriz, mas não no 05, que é o principal produtor de decisões administrativas (licenças, embargos, condicionantes) | Acrescentar ao 05 o fluxo processo → pendência na Central → deliberação → registro no 05 |
| R-06 | Conflito | Média | 09, Ocupação, matriz | O 09, §19.0, propõe `Unit.OccupancyStatus` (Owned, Leased, Vacant) e `OccupancyContractId`. A ocupação efetiva pertence à Ocupação Urbana; o próprio 09 registra que o enum mistura dimensões | Retirar o campo de ocupação da proposta do 09; manter apenas referências patrimoniais e contratuais |

### 3.2 Fronteiras e nomenclatura

| ID | Tipo | Sev. | Sistemas | Achado | Recomendação |
|---|---|---|---|---|---|
| R-07 | Nomenclatura | Média | 04, 13 | "Célula" tem dois sentidos: **célula de tráfego** do modelo de fluxo do 04 (§5.2, unidade computacional do CTM) e **célula territorial de agregação** do 13. A zona de demanda do 04 é uma terceira partição | Usar sempre "célula de tráfego" no 04 e "célula de agregação" no 13; correspondência explícita zona de demanda ↔ célula de agregação (13, Q-17) |
| R-08 | Nomenclatura | Baixa | 06, matriz | O 06 usa "Sociedade", "Política", "Economia" e "Meio ambiente" como sistemas consumidores. A matriz usa Demografia, Ocupação, Governança, Economia, Fiscal e Sistema 07 | Alinhar a tabela do 06, §7, aos nomes da matriz |
| R-09 | Conflito | Baixa | 06, futuras expansões | O 06, §11, ainda diz "O `packs/usa` e o `packs/brazil` definem". O Brasil é futura expansão | Redigir como "o pacote regional define", com o `packs/usa` ativo |
| R-10 | Nomenclatura | Baixa | 01 §5, 02 §13, 13 §4.4 | 01 e 02 dizem que o 13 "define como a construção/parcela é representada em diferentes escalas". O 13 estabelece que a camada física não é agregada nem promovida por mudança de resolução | Ajustar as linhas: "o 13 coordena a resolução da ocupação sobre a camada física; a camada física não muda de resolução" |
| R-11 | Nomenclatura | Baixa | 03, 05, 06 | Status no cabeçalho com redações diferentes do catálogo ("Documento mestre proposto", "Documento-mestre de referência arquitetural", "Documento mestre consolidado") | Padronizar com o catálogo: "Documento mestre" ou "Proposta em revisão" |

### 3.3 Temporalidade e determinismo

| ID | Tipo | Sev. | Sistemas | Achado | Recomendação |
|---|---|---|---|---|---|
| R-12 | Decisão pendente | **Alta** | 01, 05, 06, 09, 10, 12, 13, matriz | Prazos (05, 09), cadências (06, 10) e transições (13) dependem do modelo temporal ainda divergente (ciclo semanal × passo de 1 minuto) | Decisão do Core e do produto antes da Fase 3 (D-05) |
| R-13 | Lacuna | Média | 03, 09, 10, 13, Core | Quatro geradores determinísticos com composições próprias (sugestão de layout, heterogeneidade de agentes, eventos, entidades). O Core não tem semente nem gerador | ADR de derivação comum de fluxos (13, Anexo A, S-03) |
| R-14 | Decisão pendente | Média | 01, 02, 03, 05, matriz | A política de Undo depois do avanço do tempo está aberta (matriz, questão 24). O editor da Fase 1 desfaz livremente porque não há relógio | Decidir antes de a Fase 3 introduzir o relógio (D-07) |
| R-15 | Decisão pendente | Média | 05, 01, Ocupação, matriz IX | Na entrega de obra, a ordem entre "entrega" (05 → 01) e "busca de moradia" (Ocupação) no mesmo instante está aberta | Definir estágio ordenado ou consumo no ciclo seguinte (D-11) |

### 3.4 Espacialidade

| ID | Tipo | Sev. | Sistemas | Achado | Recomendação |
|---|---|---|---|---|---|
| R-16 | Lacuna | Média | Território, 04, 06, 07, 10, 13 | Unidades espaciais em uso: lote, parcela, célula de agregação, zona de demanda, trecho e zona de rede (06), área de influência (07), área de ameaça (10), tile, unidade administrativa. Só a célula tem requisitos de correspondência definidos | Toda relação da matriz de integração declara seu escopo espacial; correspondências registradas como contratos de Território |
| R-17 | Decisão pendente | Média | 02, 13, matriz | Unidade mínima e dimensão das células; regra de repartição ao dividir (matriz, questões 28 e 39) | D-09 |

### 3.5 Fases e reservas antecipadas

| ID | Tipo | Sev. | Sistemas | Achado | Recomendação |
|---|---|---|---|---|---|
| R-18 | Conflito | **Alta** | 01, 08, 09, 10, 13 | Política incoerente sobre reservar campos no Core durante a Fase 2: o 08 (§19.0) reserva três campos, o 09 (§19.0) quatro; o 10 (§21.0) e o 13 não reservam nenhum; o 01 (§7) proíbe adicionar campos sem responsável, finalidade e fase. O 08 já registra que o campo singular de designação não representa regimes múltiplos | Uma decisão única sobre reservas da Fase 2 (D-04b), preferencialmente em ADR, antes de a Fase 2 tocar o modelo de dados |
| R-19 | Decisão pendente | **Alta** | 01, 02, 03, 08 | Demolição ou preservação em desmembramento, remembramento e reparcelamento (01 §4.2 × 02 §7.3), com a prevalência patrimonial proposta pelo 08 | Decisão de produto antes da Fase 2 (D-01) |
| R-20 | Decisão pendente | Média | 04, Engenharia Viária | Semântica do ângulo mínimo de 10° (integridade geométrica ou viabilidade viária) | ADR antes da Fase 2 (D-06) |
| R-21 | Decisão pendente | Média | 09, 13 | Individualização pontual na Fase 3 depende da revisão do 09, inclusive da estrutura de carteiras | D-08 |

### 3.6 Persistência

| ID | Tipo | Sev. | Sistemas | Achado | Recomendação |
|---|---|---|---|---|---|
| R-22 | Lacuna | Média | 03, 05, 07, 09, 10, 11, 12, 13, Core | Cada sistema lista o que precisa sobreviver ao save (layouts versionados, processos e prazos, fotografias de avaliação, negociações, ocorrências, registros históricos, pendências de entrega, registros de transição). O `SaveModel` atual guarda uma cidade com os tipos da Fase 1. Não há inventário consolidado de persistência nem estratégia de versão por domínio | Inventário de persistência por domínio na matriz de integração (coluna "Pers.") e ADR de evolução do save antes da Fase 3 |
| R-23 | Lacuna | Média | 07, 11, 13 | A fotografia de avaliação do 07 (§15.1.1 e §18.4) lista dados, método, parâmetros e período, mas não a **granularidade** dos dados usados. O 11 e o 13 exigem saber o que a autoridade sabia, inclusive se o dado era agregado | Acrescentar "resolução e granularidade dos dados de entrada" ao conteúdo da fotografia no 07 |

### 3.7 Pares que foram verificados sem defeito

| Par | Verificação | Resultado |
|---|---|---|
| 08 × 13 | Designações e restrições invariantes em qualquer resolução | Coerente (08 §14.12; 13 §4.5) |
| 07 × 05 | Avaliação × decisão; fotografia imutável | Coerente (07 §15.1; 05 §16) |
| 04 × 07 | Emissão na fonte × exposição territorial | Coerente (07 §6.3.1) |
| 06 × 10 | Falha de infraestrutura × desastre | Coerente (10 §3.4); ciclo tratado na matriz de integração |
| 11 × 12 × 13 | Evento técnico × acontecimento × registro | Coerente após os refinamentos desta etapa |
| 01 × 03 | Footprint planejado × construção existente | Coerente (03 §10) |
| Todos × ADR 0003 | Câmera, perfil e velocidade não alteram resultado | Coerente em todos os documentos que tratam de simulação |

---

## 4. Decisões pendentes consolidadas

| ID | Decisão | Natureza | Antes de | Origem |
|---|---|---|---|---|
| D-01 | Demolição ou preservação em operações fundiárias | Produto | **Decidida** (12/12/2026) | R-19 |
| D-02 | Dono institucional da Ocupação Urbana | Arquitetura | Contratos da Fase 3 | R-02 |
| D-03 | Consolidador da população presente | Arquitetura | Fase 3 | R-03 |
| D-04 | Dono dos dados econômicos | Arquitetura | Fase 3 | R-04 |
| D-04b | Política de reserva de campos na Fase 2 | Arquitetura | **Decidida** (12/12/2026) | R-18 |
| D-05 | Modelo temporal | Produto e Core | Fase 3 | R-12 |
| D-06 | Semântica do ângulo de 10° | Arquitetura | **Decidida** (ADR 0005) | R-20 |
| D-07 | Undo depois do avanço do tempo | Produto e arquitetura | Fase 3 | R-14 |
| D-08 | Individualização pontual na Fase 3 | Produto | Revisão do 09 | R-21 |
| D-09 | Unidade mínima e repartição das células | Arquitetura | Fase 3 / 3.5 | R-17 |
| D-10 | Materialização física de áreas agregadas | Produto | Fase 3.5 | 13, Q-04 |
| D-11 | Ordem entre entrega de obra e busca de moradia | Arquitetura | Fase 3 | R-15 |

### 4.1 Decisões que bloqueavam a Fase 2

Direções recomendadas pela auditoria externa e **aprovadas em 12/12/2026**. Aplicadas aos documentos listados na última coluna.

| ID | Decisão aprovada | Onde foi aplicada |
|---|---|---|
| D-01 | **Preservação condicionada à compatibilidade.** A mudança de limite fundiário não provoca demolição por si só. Identificar as construções afetadas; verificar se cada uma permanece integralmente compatível com uma parcela sucessora (implantação, acesso, recuos, restrições); se sim, preservar o `BuildingId` e atualizar os vínculos fundiários na mesma transação; se não, exigir solução explícita (alterar a operação, demolir quando permitido, cancelar). Nunca deslocar ou redimensionar a construção automaticamente. Compatibilidade física não equivale a autorização jurídica | 01 §4.2 adota a regra; 02 §7.3 encerra a pendência; especificação de reconfiguração fundiária §§5 e 11 alinhada; 03 §14.2 e 08 §14.2 atualizados. O deslocamento integral do lote (Editor de precisão) não muda |
| D-04b | **Nenhum campo reservado no Core na Fase 2.** Cada domínio apresenta seu modelo de dados e relações (inclusive múltiplas e versionadas) antes da incorporação ao Core | 08 §19.0 e 09 §19.0 deixam de propor reservas; C-08 e C-09 se resolvem por consequência |
| D-06 | **Validade geométrica separada de viabilidade viária.** A geometria da interseção é validada por suas propriedades reais (sem polígonos degenerados nem topologia quebrada). A viabilidade viária avalia ângulo, raio, largura, velocidade de projeto e movimentos permitidos, com limites vindos de perfis e regras regionais. Os 10° permanecem provisórios até validação por cenas e testes | [ADR 0005](../decisoes/0005-validade-geometrica-e-viabilidade-viaria.md); 04 §20.3 encerra a pendência; Plano Estratégico §5.1 registra a distinção. A constante atual do código não muda nesta etapa |

---

## 5. Correções nos documentos

C-01 a C-07 foram aplicadas depois da auditoria externa. C-08 e C-09 foram resolvidas por consequência da decisão D-04b. Todas as correções desta revisão estão aplicadas.

| ID | Documento | Correção | Situação |
|---|---|---|---|
| C-01 | 10 §12.6 e §17 | Linha do 01 sem "interdição"; tabela de responsabilidades da interdição (R-01) | Aplicada |
| C-02 | 05 §6.5, §6.1 e §9.2 | Central de Decisões como projeção; o 05 detém processos e atos (R-05) | Aplicada |
| C-03 | 06 §2, §7 e §11 | Nomes dos domínios da matriz; tabela de interações completada; `packs/usa` ativo e Brasil como futura expansão; tabelas do documento corrigidas para renderizar (R-08, R-09) | Aplicada |
| C-04 | 07 §15.1.1 e §18.4 | Proveniência, versões e granularidade dos dados de entrada na fotografia (R-23) | Aplicada |
| C-05 | 04 §5.2 | Células de tráfego, células de agregação e zonas de demanda distinguidas; correspondência sem contrato registrada (R-07) | Aplicada |
| C-06 | 01 §5 e 02 §13 | O 13 coordena a resolução da ocupação sobre a camada física, sem alterar identidade nem geometria (R-10) | Aplicada |
| C-07 | 03, 05, 06 (cabeçalhos) | Status padronizado com o catálogo (R-11) | Aplicada |
| C-08 | 09 §19.0 | Retirar `OccupancyStatus` e `OccupancyContractId` da proposta (R-06) | Aplicada por D-04b (09 §19.0: proposta não adotada; ocupação pertence à Ocupação Urbana) |
| C-09 | 08 §19.0 e 09 §19.0 | Condicionar ou retirar as reservas da Fase 2 | Aplicada por D-04b (reservas registradas como proposta não adotada) |

---

## 6. Sequência recomendada

1. ~~Autorizar as correções objetivas C-01 a C-07.~~ Concluído.
2. ~~Aprovar e aplicar as decisões que bloqueiam a Fase 2 (D-01, D-04b, D-06).~~ Concluído.
3. Validar a [matriz de integração](matriz-de-integracao.md) com uma revisão independente (Codex), confrontando cada relação com os documentos.
4. Passo 12 da Fase 1.
5. Planejamento da Fase 2, sem antecipar sistemas não aprovados.
6. Antes da Fase 3: D-02, D-03, D-04, D-05, D-07, D-09 e D-11, e o ADR de evolução do save.
