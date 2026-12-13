# URBANWORKS — SISTEMA 13: SIMULAÇÃO MULTIESCALA

> **Base Unity.** Este documento define o domínio e mantém seu status de aprovação. Consulte o [plano operacional](../plano-operacional-de-desenvolvimento.md) para verificar o que existe em código. Nomes de tipos e operações aqui descrevem o modelo pretendido.

**Caminho:** `docs/sistemas/13-simulacao-multiescala.md`
**Sistema:** 13 — Simulação multiescala
**Status:** Proposta arquitetural de documento mestre — sujeita a revisão e aprovação. Nenhuma diretriz deste documento constitui decisão aprovada ou autorização de implementação.
**Fase no catálogo:** 5+ (coordenação multiescala completa). A seção 23 propõe capacidades mínimas anteriores, sem alterar o catálogo.
**Prioridade:** Baixa, conforme o [catálogo dos sistemas](00-visao-geral.md).
**Escopo:** Regras de granularidade, representação simultânea do mundo em níveis de detalhe diferentes, transições entre resoluções, conservação, determinismo e coerência entre escalas.
**Natureza:** Diretriz de produto e arquitetura de longo prazo; não autoriza implementação antecipada.
**Pacote regional ativo no Early Access:** USA.
**Dependências principais:** Core (`SimulationClock`, `SimulationScheduler`, alocação de identificadores, persistência), Sistemas 01–12, Demografia, Ocupação Urbana, Economia, Governança e Território.

**Referências:**
- [Visão geral dos sistemas](00-visao-geral.md).
- [Arquitetura territorial e integração regional](../referencias/arquitetura-territorial-e-integracao-regional.md).
- [Matriz de propriedade de dados, responsabilidades e tempo](../referencias/matriz-de-propriedade-de-dados.md).
- [ADR 0002 — Terreno real](../decisoes/0002-terreno-real.md).
- [ADR 0003 — Desempenho e escalabilidade](../decisoes/0003-desempenho-e-escalabilidade.md).
- [ADR 0004 — Pacote regional USA](../decisoes/0004-pacote-usa.md).
- [Modelo de Produto](../02-modelo-de-produto.md) e [Plano Estratégico](../00-plano-estrategico.md).

> **Nome do arquivo.** A solicitação de elaboração indicou `13-simulacao-multiescalar.md`. Decisão registrada na revisão coordenada: o sistema mantém o nome "Simulação multiescala" e o arquivo `13-simulacao-multiescala.md`, usados pelo catálogo e por todas as referências (Q-01, encerrada).

### Registro de versões

| Versão | Conteúdo |
|---|---|
| Diretriz de planejamento (anterior) | Representação multiescala da população: *aggregate-first*, quatro níveis, população demográfica, computacional e visual, promoção, rebaixamento, chave de geração proposta e sete questões. |
| Proposta de documento mestre (12/12/2026) | Incorpora integralmente a diretriz anterior e a desenvolve nas 25 seções abaixo. Substitui, como proposta, a composição da chave de geração (Anexo A, S-01) e a interpretação de "orçamento computacional" (Anexo A, S-02). Os textos substituídos permanecem identificados no Anexo A. |
| Revisão coordenada (12/12/2026) | Após revisão externa: separa identidade, atividade e peso quantitativo das entidades; reativação por nível de informação disponível; mecanismo verificável de atomicidade; propriedade das células; carteiras de titularidade; vínculo de domicílios com capacidade agregada; contrato de conservação por domínio; alocação global de identificadores; política de prioridade do orçamento; unidade transacional mínima entre células; nível regional como projeção. A individualização pontual na Fase 3 passa a "a decidir", dependente da revisão do Sistema 09. |

**Classificação usada neste documento.** **Decisão aprovada** remete a documento fundamental ou ADR aceito. **Proposta** é diretriz arquitetural deste sistema, sujeita a aprovação. **Hipótese** é alternativa técnica a validar por teste. **Questão em aberto** está na seção 24. Nenhum componente citado como dependência (`SimulationClock`, `SimulationScheduler`, semente do mundo, derivação de fluxos, células) existe hoje no código do Core.

---

# 1. IDENTIDADE E PROPÓSITO

O Sistema 13 define como o mundo do Urbanworks pode ser representado e processado em níveis de detalhe diferentes ao mesmo tempo, sem perder a coerência do conjunto.

Uma região pode conter, simultaneamente:

- um bairro em que domicílios e famílias são acompanhados individualmente;
- o restante da mesma cidade representado por população agregada por zona;
- um município vizinho representado por indicadores de população, emprego e fluxos;
- o resto do mundo representado por séries externas de comércio, migração e tráfego;
- um proprietário específico individualizado porque o jogador precisa negociar com ele, enquanto os demais proprietários da zona continuam representados por distribuição.

Essas representações precisam somar o mesmo mundo. O total de habitantes, empregos, viagens, imóveis e direitos não pode depender de quantas entidades o computador está processando, de onde está a câmera ou da velocidade escolhida pelo jogador.

**Princípio central:**

> O mundo é um só; as representações são várias. O estado agregado é o fundamento permanente da simulação. O detalhe é uma partição desse estado, criada quando há necessidade funcional, conservando totais e identidades, sem inventar passado e sem depender da câmera, do hardware ou da velocidade.

## 1.1 Objetivos

O Sistema 13 deverá:

1. Permitir que diferentes áreas e domínios operem em resoluções diferentes ao mesmo tempo.
2. Manter o estado agregado como base permanente, capaz de sustentar sozinho a simulação de regiões inteiras.
3. Definir quando e por que uma representação deve ser detalhada ou consolidada.
4. Garantir conservação de totais e distribuições em todas as transições.
5. Garantir que o detalhe seja subconjunto do total, nunca uma soma adicional.
6. Preservar identidades persistentes através de mudanças de resolução.
7. Impedir a criação de histórico individual que nunca foi simulado.
8. Garantir determinismo: a mesma condição produz o mesmo mundo, em qualquer velocidade e em qualquer máquina.
9. Coordenar os domínios sem assumir a propriedade de seus dados.
10. Tornar a resolução observável, explicável e auditável.
11. Permitir crescimento territorial (vários municípios, região, exterior) sem crescimento proporcional do custo computacional.

## 1.2 O que o sistema não pretende fazer

O Sistema 13 não deve:

- Tornar-se proprietário de população, construções, propriedade, viagens, empregos ou qualquer dado de domínio.
- Controlar o tempo lógico ou a ordem de execução, que pertencem ao `SimulationClock` e ao `SimulationScheduler` do Core.
- Exigir que todos os habitantes existam como entidades individuais.
- Vincular a resolução à câmera, à distância visual, ao LOD, ao FPS, ao perfil gráfico ou à velocidade.
- Reduzir silenciosamente a resolução porque o computador é lento.
- Prometer reversibilidade sem perda entre resoluções.
- Gerar o mundo físico (lotes, parcelas, edifícios) como efeito colateral de uma mudança de resolução.
- Transformar mudanças de resolução em acontecimentos históricos do mundo.
- Criar um agendador, um relógio ou um barramento de eventos próprio.
- Antecipar a economia por morador ou a simulação individual da Fase 5.

---

# 2. ESCOPO E LIMITES DE RESPONSABILIDADE

## 2.1 Pertence ao Sistema 13

- Regras de granularidade: quais representações existem, para quais domínios e com quais invariantes.
- Mapa de resolução: qual representação cada domínio usa em cada célula territorial, e desde quando.
- Critérios e gatilhos de promoção, consolidação e individualização pontual.
- Contrato de transição que cada domínio participante implementa.
- Verificação de invariantes de conservação antes da publicação de uma transição.
- Registro de transições e registro de materialização (proveniência das entidades individualizadas).
- Regras de geração determinística de entidades a partir de estados agregados, em conjunto com o domínio dono da entidade.
- Contratos de coerência entre áreas de resoluções diferentes, inclusive fluxos que atravessam fronteiras.
- Orçamento de resolução do mundo, como configuração persistida (seção 4.6).
- Projeções reconciliadas para consulta multiescala.
- Diagnóstico de coerência entre escalas.

## 2.2 Não pertence ao Sistema 13

| Responsabilidade | Proprietário |
|---|---|
| Estado físico das construções | Sistema 01 |
| Organização territorial e parcelas | Sistema 02 |
| Implantação e layout dos lotes | Sistema 03 |
| Operação da mobilidade, viagens e fluxos | Sistema 04 |
| Licenciamento e atos administrativos de sua competência | Sistema 05 |
| Infraestrutura e serviços urbanos | Sistema 06 |
| Avaliação de impactos | Sistema 07 |
| Patrimônio e preservação | Sistema 08 |
| Propriedade, direitos e agentes | Sistema 09 |
| Riscos e recuperação | Sistema 10 |
| Memória histórica | Sistema 11 |
| Comunicação e integração | Sistema 12 |
| População residente, famílias e pessoas | Demografia (domínio transversal proposto) |
| Ocupação efetiva, domicílios e vínculos residenciais | Ocupação Urbana (domínio transversal, atribuição em aberto) |
| Emprego, renda, atividade e valores | Economia |
| Competências, governos e delegação | Governança (domínio transversal) |
| Partição espacial em células, identidade e linhagem das células | Território |
| Limites administrativos e jurisdições | Governança |
| Tempo lógico e agendamento | Core |
| Representação visual de pessoas e veículos | Apresentação |

**O Sistema 13 coordena; os domínios executam.** O 12 comunica. O 11 preserva. O Core controla tempo e execução. A Governança determina quem pode decidir.

## 2.3 Modelo de coordenação

Uma transição de resolução envolve dados de vários domínios. O Sistema 13 não os altera. Cada domínio participante implementa, para os seus dados, as operações de um contrato comum:

| Operação do contrato | Executada por | Finalidade |
|---|---|---|
| Declarar representações suportadas | Domínio | Informar os níveis que o domínio sabe manter |
| Preparar promoção | Domínio | Calcular, sem publicar, as entidades detalhadas compatíveis com o agregado |
| Preparar consolidação | Domínio | Calcular, sem publicar, o agregado resultante do estado detalhado atual |
| Informar totais de controle | Domínio | Fornecer as grandezas que o 13 verifica (contagens, somas, distribuições) |
| Confirmar ou descartar | Domínio | Publicar ou abandonar o resultado preparado |

O Sistema 13 seleciona a transição, convoca os domínios na ordem declarada, compara os totais de controle, e só então autoriza a publicação conjunta na fronteira de consolidação (seção 10.4). Se algum domínio falhar, nenhum publica. O mecanismo que torna essa garantia verificável está na seção 6.3. A responsabilidade pela correção do conteúdo permanece no domínio. A responsabilidade pela coerência entre domínios é do 13.

Esta coordenação é uma operação especial. As integrações comuns do Urbanworks continuam admitindo consistência eventual e recuperação por consumidor ([Sistema 12, §8.3 e §15.7](12-eventos-e-integracao-entre-sistemas.md)).

Esse modelo evita duas falhas opostas: o 13 transformado em dono de todos os dados, e cada domínio criando sua própria multiescala incompatível com os demais.

## 2.4 Dependências sem ciclo

- O 13 depende do Core (relógio, agendador, alocação de identificadores, persistência e derivação determinística).
- Os domínios dependem do 13 apenas para **consultar** a resolução vigente e para **implementar** o contrato de transição.
- O contrato é definido num ponto neutro (Core ou pacote de contratos), não dentro de um domínio, para que nenhum domínio dependa da implementação de outro.
- O 12 transporta as notificações de transição. O 11 consome metadados de granularidade. Nenhum deles comanda o 13, e o 13 não comanda o conteúdo deles.

---

# 3. CONCEITOS FUNDAMENTAIS

## 3.1 Resolução

Grau de detalhe com que um domínio representa o estado de uma área. Exemplos: população agregada por zona; domicílios; agentes individuais seletivos; indicadores regionais.

Resolução é **computacional**. Não é a quantidade de objetos desenhados na tela.

## 3.2 Perfil de resolução

Conjunto das resoluções vigentes numa célula territorial, um valor por domínio participante.

Exemplo: uma célula central pode ter construções individuais (01), população em domicílios (Demografia e Ocupação), propriedade identificada para os maiores titulares (09) e mobilidade agregada por zona (04).

Não existe um "nível único" de uma cidade.

## 3.3 Célula territorial de agregação

Unidade espacial estável usada como base das representações agregadas e como âncora das chaves de geração.

Requisitos:

- identidade estável, nunca reaproveitada;
- partição do território considerado (sem sobreposição e sem lacunas involuntárias);
- independente de tiles técnicos, de limites administrativos e de zonas de uso do solo;
- alterações de limite produzem linhagem (célula anterior → células sucessoras), como as parcelas do Sistema 02;
- correspondência explícita (*crosswalk*) com zonas de demanda do 04, zonas de uso do solo, bairros e unidades administrativas.

**Responsabilidades (proposta).**

| Aspecto | Responsável |
|---|---|
| Geometria da partição e criação das células | Território |
| Identidade estável das células | Território |
| Divisão, fusão e substituição de células, e sua linhagem | Território |
| Correspondência com jurisdições | Território, com os limites fornecidos pela Governança |
| Correspondência com zonas de demanda e de uso do solo | Território, com as zonas fornecidas pelo 04 e pelo planejamento |
| Mapa de resolução por célula e domínio | Sistema 13 |
| Quais domínios usam a célula como base agregada | Cada domínio, declarado no contrato de transição |

O Sistema 13 define os requisitos da partição, mas não a cria. A dimensão e a unidade mínima das células permanecem em aberto (matriz, questão 28; Q-07).

**Divisão, fusão e substituição.** Uma alteração da partição é operação do Território, executada como transição coordenada (seção 6.3) porque altera bases agregadas de vários domínios. Requisitos:

1. Cada grandeza conservada da célula anterior é repartida entre as sucessoras por regra declarada pelo domínio dono da grandeza (por exemplo, pela localização do estoque físico). A soma das partes é igual ao total anterior.
2. Distribuições são repartidas de modo que as margens declaradas fechem em cada sucessora. Distribuições conjuntas que não puderem ser repartidas com fundamento são marcadas como estimadas.
3. Entidades detalhadas são associadas à sucessora que contém sua localização. Entidades sem localização física individual seguem a regra de repartição do domínio.
4. Chaves de geração já usadas permanecem válidas: a proveniência continua apontando para a célula de origem. Materializações posteriores usam a célula sucessora.
5. Interfaces de fluxo com células vizinhas são recalculadas na mesma transição (seção 12.3).
6. Na fusão, as grandezas são somadas e as distribuições combinadas. A linhagem registra as células de origem.
7. A linhagem não é suficiente sozinha: a regra de repartição usada e sua versão ficam registradas para que a reconciliação seja reproduzível.

## 3.4 Representação particionada

Em cada célula e para cada grandeza conservada, o estado é dividido em duas partes:

```text
Total da célula = Residual agregado + Σ peso das relações e entidades na partição detalhada
```

A partição detalhada contém entidades **ativas** e **retidas** (seção 3.6). Entidades **adormecidas** não têm peso: suas quantidades estão no residual. O residual representa a parte do mundo não individualizada. **Nunca se soma o total com o detalhe.** A matriz ilustra: uma zona com 10.000 residentes, dos quais 2.000 detalhados, tem 8.000 representados apenas pelo agregado.

O peso é contado por **relação ou grandeza**, não só por entidade. Uma empresa retida por um contrato de aluguel mantém no detalhe apenas a relação ancorada; suas demais participações, sem âncora, voltam ao residual. Nenhuma quantidade pode estar ao mesmo tempo numa relação detalhada e no residual.

**Nível regional.** Quando o território é representado por células, os indicadores regionais (nível 4) são **projeções derivadas** delas e nunca são somados às grandezas das células. Só áreas sem células (o exterior genérico, territórios fora do recorte) têm estoque regional próprio. Fluxos exógenos que entram ou saem do território são séries separadas, contabilizadas nas interfaces (seção 12.3), e não se confundem com os indicadores derivados.

## 3.5 Entidade detalhada, materializada e individualizada

- **Entidade detalhada:** representada individualmente por seu domínio (domicílio, família, pessoa, agente, estabelecimento, contrato).
- **Entidade materializada:** entidade detalhada criada a partir de um estado agregado por uma transição. Possui registro de materialização.
- **Entidade individualizada pontualmente:** entidade materializada isoladamente, sem promover a área inteira (seção 6.2).

Entidades criadas por ação direta do jogador ou por simulação detalhada já em curso não são materializadas: nascem detalhadas.

## 3.6 Identidade, atividade e peso quantitativo

Três dimensões independentes descrevem uma entidade detalhada:

| Dimensão | Valores | Pergunta |
|---|---|---|
| **Identidade** | Persistente; encerrada pelo domínio; dissolvida | A entidade continua existindo como referência? |
| **Atividade** | Ativa; retida; adormecida | O domínio a processa individualmente? |
| **Peso quantitativo** | No detalhe; nenhum (quantidades no residual) | Suas quantidades contam na partição detalhada? |

Estados resultantes:

| Estado | Identidade | Processamento | Peso |
|---|---|---|---|
| **Ativa** | Persistente | Pleno, pelo domínio | No detalhe |
| **Retida** | Persistente | Apenas pelos vínculos que a ancoram e pelas regras mínimas que o domínio declarar | No detalhe, somente para as relações ancoradas |
| **Adormecida** | Persistente | Nenhum | Nenhum: suas quantidades estão no residual |
| **Dissolvida** | Encerrada por consolidação, sem âncoras (seção 7.4; não adotada antes da Fase 5) | Nenhum | Nenhum |
| **Encerrada pelo domínio** | Fim previsto pelo domínio (óbito, extinção de empresa, demolição) | Nenhum | Nenhum; não é decisão do 13 |

Regras:

- Uma entidade com âncora nunca fica adormecida: fica ativa ou retida. Seus direitos, obrigações e contratos continuam com identidade e com peso no detalhe.
- Uma entidade adormecida conserva identidade e referências históricas, mas não participa da conservação. Isso impede que a mesma quantidade seja contada no detalhe e no residual.
- Atributos de uma entidade retida que não foram processados durante a retenção ficam marcados como "não atualizados desde T". Não recebem valores inventados.
- Inatividade não é exclusão. Dissolução não é apagamento de registros. Os identificadores nunca são reaproveitados.

## 3.7 Âncora de persistência

Vínculo que obriga uma entidade a manter identidade individual e o peso da relação ancorada no detalhe, mesmo quando sua célula volta à representação agregada (estado retido, seção 3.6).

Exemplos:

- direito, contrato ou obrigação vigente (09);
- participação em processo em andamento (05, 09, 10);
- referência em registro histórico confirmado (11);
- papel institucional (Governança);
- menção em decisão ou avaliação preservada (05, 07).

## 3.8 Chave de geração

Composição determinística que define **o conteúdo** de uma entidade materializada (atributos sorteados ou distribuídos). Não define sua identidade (seção 9.1).

## 3.9 Registro de materialização

Registro que associa uma entidade materializada à sua origem: célula, distribuição de origem e versão, chave de geração, versão do gerador, instante efetivo, gatilho e transição. É a proveniência que impede confundir atributo inferido com fato histórico.

## 3.10 Atributo inferido e fato histórico

- **Fato histórico:** algo que a simulação efetivamente processou (uma mudança de residência registrada, uma transação concluída).
- **Atributo inferido:** valor atribuído na materialização a partir de uma distribuição (faixa etária, tempo de residência estimado, renda dentro de uma faixa).

Um atributo inferido nunca é apresentado como fato. Uma entidade materializada não possui histórico individual anterior ao seu instante de materialização.

## 3.11 Fronteira de consolidação

Instante lógico em que os domínios publicam juntos um estado coerente (matriz, seção II.5). Transições de resolução só ocorrem nessas fronteiras.

## 3.12 Orçamento de resolução

Configuração do mundo que limita o detalhe simultâneo. É expresso em **custo nominal**: cada tipo de entidade tem um custo nominal fixo, declarado numa tabela versionada, porque entidades diferentes custam diferente para processar. O orçamento é persistido no save, versionado e alterável apenas por ação explícita. Não é medida do hardware (seção 4.6). Os valores da tabela e do orçamento padrão dependem dos benchmarks do Core e nenhum é fixado neste documento (seção 19.3).

## 3.13 População demográfica, computacional e visual

**População demográfica**

- Quantidade de habitantes representada no mundo simulado.
- Composição demográfica e distribuição territorial.

**População computacional**

- Unidades efetivamente processadas pelo Core.
- Podem ser agregados, domicílios, grupos ou agentes individuais.

**População visual**

- Representação gráfica de pessoas no mundo renderizado.
- Não constitui fonte de verdade da simulação.
- Não precisa corresponder individualmente à população demográfica.

A posição da câmera não pode alterar a população demográfica ou a resolução computacional. A quantidade de entidades computacionais não pode alterar os indicadores demográficos. A quantidade de pessoas desenhadas não determina a quantidade simulada.

## 3.14 Residente e presente

População residente e população presente são visões diferentes da mesma população (matriz, seção V; Sistema 10, §17.4). Podem se sobrepor e não se somam. O Sistema 13 garante que ambas sejam derivadas da mesma representação, sem dupla contagem entre resoluções. O domínio consolidador da presença permanece em aberto na matriz.

---

# 4. MODELO DE GRANULARIDADE

## 4.1 Eixos independentes

| Eixo | Pergunta | Quem decide |
|---|---|---|
| Administração | Quem governa e com quais poderes? | Governança e arquitetura territorial |
| Resolução computacional | Com que detalhe cada domínio representa a área? | Sistema 13, com os domínios |
| Resolução temporal | Com que cadência a área é processada? | Domínios e agendador do Core, dentro dos requisitos do 13 |
| Detalhe visual | O que a câmera mostra? | Apresentação |

Os quatro eixos são independentes:

- A administração direta não exige simulação individualizada.
- Um município autônomo poderá receber detalhamento elevado quando sua importância operacional justificar.
- Detalhe visual alto não aumenta a resolução computacional; detalhe visual baixo não a reduz.

## 4.2 Dimensão administrativa

- Administração direta.
- Administração delegada.
- Governo autônomo.
- Território externo.

## 4.3 Dimensão de resolução computacional

- Individual seletiva.
- Domiciliar e familiar.
- Agregada por célula.
- Regional.

## 4.4 Camada física e camada de ocupação

A granularidade da **camada física** (lotes, parcelas, edifícios, redes) e a da **camada de ocupação e comportamento** (pessoas, domicílios, agentes, viagens) são distintas.

- A camada física é detalhada onde o mundo foi efetivamente construído ou gerado por processo próprio (02, 03, 01, Engenharia Viária, 06). Fora disso, o estoque construído é agregado (área construída por uso, unidades estimadas, densidade).
- A camada de ocupação pode ser agregada mesmo onde a camada física é detalhada. É o caso normal da Fase 3: edifícios e unidades individuais, população agregada.
- A camada de ocupação **pode** ser mais detalhada que a física. Não existe relação universal entre as duas granularidades. É preciso distinguir:

| Representação | Significado |
|---|---|
| Unidade física identificada | Unidade habitacional existente no Sistema 01, com identidade própria |
| Capacidade habitacional agregada | Estoque de unidades da célula, sem unidades individuais |
| Domicílio estatisticamente identificado | Domicílio com identidade, vinculado à capacidade agregada da célula, sem unidade física própria |
| Vínculo residencial individual | Vínculo de um domicílio com uma unidade física identificada |

Um domicílio detalhado pode estar vinculado só à capacidade agregada. A soma dos domicílios vinculados a uma capacidade agregada não pode ultrapassar essa capacidade, menos as unidades indisponíveis declaradas.

**Operações que exigem unidade física identificada (proposta):** despejo, realocação por demolição ou interdição de um edifício específico, dano a edifício específico num desastre, ligação individual a serviços quando o domínio a exigir, endereço usado num processo administrativo ou patrimonial. Quando uma dessas operações atinge um domicílio vinculado só à capacidade agregada, o domicílio é associado a uma unidade física identificada que exista, pela regra do domínio. Se não existir unidade física identificada, a operação não gera uma: a limitação é registrada e a operação segue pelas regras agregadas.

**Mudar a resolução da ocupação não gera a camada física.** Detalhar uma vizinha representada só por agregados exigiria gerar lotes e edifícios. Isso é um processo de geração territorial dos sistemas 02, 03 e 01, explícito, versionado e sujeito a decisão de produto (Q-04). O 13 apenas reconcilia o estoque gerado com o estoque agregado.

## 4.5 Dados normativos são invariantes de resolução

Designações patrimoniais, servidões, restrições ambientais, zoneamento, direitos registrados, atos administrativos e decisões preservadas não têm "versão agregada". Permanecem com identidade completa em qualquer resolução (Sistema 08, §14.12; Sistema 09, §15.12).

Uma região simulada de forma agregada continua sujeita a todas as restrições vigentes. Um bem protegido não deixa de ser protegido porque sua área está agregada.

## 4.6 Critérios de seleção da resolução

A resolução de uma célula e domínio considera:

- importância operacional;
- necessidade de decisão ou interação do jogador;
- processos em andamento que exigem entidades identificadas;
- densidade populacional e complexidade urbana;
- importância econômica e intensidade das intervenções;
- dependência funcional com áreas detalhadas (fluxos, redes, serviços);
- disponibilidade de dados;
- orçamento de resolução do mundo.

**Nunca são critérios:**

- posição, orientação, zoom ou enquadramento da câmera;
- objetos visíveis, LOD, perfil gráfico ou FPS;
- velocidade de jogo selecionada;
- desempenho medido da máquina durante a partida.

**Orçamento de resolução como configuração do mundo.** O [ADR 0003](../decisoes/0003-desempenho-e-escalabilidade.md) estabelece que o resultado da simulação é o mesmo em qualquer perfil, verificado por save byte-idêntico, e o Modelo de Produto (§16.7) proíbe remover sistemas nos perfis baixos. Por isso:

1. O orçamento é definido na criação do mundo (com valor padrão por escala de partida) e persistido no save.
2. Só muda por ação explícita do jogador ou do cenário, registrada como comando datado. A mudança produz transições na fronteira seguinte e é reproduzível.
3. Se a máquina não sustenta o orçamento na velocidade escolhida, a simulação avança mais devagar e sinaliza o atraso, sem descartar passos (matriz, seção 6.5). A resolução não é reduzida automaticamente.
4. O mesmo save, com os mesmos comandos nos mesmos instantes, produz o mesmo mundo em qualquer computador.

## 4.7 Intervenção do jogador

O jogador poderá influenciar a resolução quando isso fizer sentido para a experiência, por exemplo marcando uma área como foco de acompanhamento. As regras automáticas devem evitar a necessidade de administrar cada célula manualmente. Toda intervenção é um comando datado, sujeito ao orçamento, e não altera o mundo além da representação. Se a intervenção manual será oferecida e em que forma é questão de produto (Q-08).

## 4.8 Histerese

Gatilhos que oscilam (por exemplo, um proprietário que entra e sai da lista dos maiores da zona) não podem provocar promoções e consolidações alternadas. Toda regra de seleção define:

- limiar de entrada e limiar de saída distintos;
- permanência mínima na resolução, em tempo de jogo;
- desempate estável por chave ordenável.

## 4.9 Prioridade das solicitações e uso do orçamento (proposta)

Várias solicitações de detalhe podem disputar o mesmo orçamento numa fronteira. A política não é uma hierarquia rígida.

**Classes de solicitação**, com peso de prioridade declarado:

| Classe | Exemplos | Tratamento |
|---|---|---|
| Obrigatória | Âncoras, processos em andamento que exigem identidade, individualização pedida por um processo do 05 ou do 09 | Sempre atendida. Usa uma reserva do orçamento. Se a reserva for excedida, é atendida assim mesmo e o excesso é registrado como diagnóstico; o orçamento não é alterado silenciosamente |
| Ocorrência | Promoção temporária durante crise (seção 6.7) | Alta prioridade enquanto a ocorrência durar |
| Foco do jogador | Área marcada para acompanhamento, se oferecido (seção 4.7) | Prioridade declarada pelo produto |
| Importância estrutural | Configuração territorial, gatilhos de relevância dos domínios | Prioridade base |

**Regras:**

1. **Envelhecimento entre classes.** A prioridade efetiva de uma solicitação não obrigatória cresce a cada fronteira em que espera, e o crescimento não tem teto de classe: uma solicitação antiga de importância estrutural acaba superando solicitações novas de foco do jogador ou de ocorrência.
2. **Dependências.** Solicitações que dependem umas das outras (por exemplo, domicílios e as pessoas que os compõem, ou duas células ligadas por uma relação que muda de representação) formam um grupo atendido inteiro ou adiado inteiro. O grupo envelhece pela sua solicitação mais antiga. Um grupo bloqueado por dependência ainda não satisfeita não consome a reserva de progresso; quando a dependência é satisfeita, entra na fila com a idade acumulada.
3. **Limite por fronteira.** Cada fronteira tem um limite de custo nominal de transições. O excedente fica numa fila ordenada por prioridade efetiva e chave estável.
4. **Preempção.** Para liberar orçamento, uma área detalhada não obrigatória pode ser consolidada se já cumpriu a permanência mínima e não tem âncoras pendentes. A escolha é determinística.
5. **Custo nominal versionado.** O orçamento é medido em custo nominal por tipo de entidade (seção 3.12), não em contagem de entidades. A tabela é versionada; uma mudança de versão vale para as solicitações seguintes.
6. **Reserva de progresso.** Uma parte do orçamento e do limite por fronteira é reservada às solicitações não obrigatórias, atendidas em ordem de prioridade efetiva. Solicitações obrigatórias **nunca** consomem essa reserva: quando excedem a reserva obrigatória, ultrapassam o orçamento total, com diagnóstico (classe "Obrigatória"), em vez de tomar o espaço das demais.
7. **Controle de admissão das obrigatórias.** Só entram na classe obrigatória as solicitações cujo gatilho a seção 6.2 classifica como obrigatório, declarado pelo domínio no contrato. Um domínio não pode promover solicitações comuns a obrigatórias para furar a fila. Ultrapassagens recorrentes do orçamento por obrigatórias são diagnóstico de configuração, não comportamento normal.
8. **Garantia e sua condição.** Com reserva de progresso maior que zero e envelhecimento sem teto, toda solicitação não obrigatória é atendida em número finito de fronteiras **desde que** a demanda média de solicitações não obrigatórias não exceda, de forma sustentada, a capacidade da reserva. Se essa condição for violada (a fila cresce continuamente, ou uma solicitação ultrapassa uma espera máxima declarada), o sistema registra diagnóstico de "garantia de atendimento suspensa", identifica as solicitações afetadas e mantém a ordem por envelhecimento. Ele não descarta solicitações silenciosamente nem reduz a resolução de áreas obrigatórias.
9. **Calibração.** Pesos de classe, taxa de envelhecimento, reserva obrigatória, reserva de progresso, espera máxima declarada, limite por fronteira e custos nominais dependem de benchmark (seção 19.3). Nenhum valor é fixado neste documento.

---

# 5. NÍVEIS DE REPRESENTAÇÃO

## Representação multiescala da população

O estado agregado por célula é a base permanente da população. Famílias, domicílios e agentes individuais são camadas de detalhamento sobrepostas ao modelo agregado, não requisitos para que a simulação funcione. A população demográfica representada não depende da quantidade de entidades computacionais criadas (seção 3.13).

## 5.1 Quatro níveis

O nível 3 sustenta os demais. Ao detalhar uma parte da célula, seus habitantes continuam incluídos no total. Somar novamente os moradores detalhados duplicaria a população.

**Nível 1 — Agentes individuais seletivos**

- Pessoas, empresas ou instituições específicas com identidade e comportamento próprio.
- Uso seletivo, conforme necessidade funcional.
- Não representa toda a população.

**Nível 2 — Domicílios, famílias e residentes**

- Domicílios como unidades de ocupação residencial.
- Famílias como grupos de pessoas com relações familiares ou econômicas.
- Residentes como indivíduos associados aos domicílios.
- Diferentes arranjos de ocupação.

**Nível 3 — População agregada por célula (base permanente)**

- Habitantes.
- Faixas de renda.
- Emprego e desemprego.
- Composição demográfica.
- Consumo.
- Necessidades.
- Demanda por serviços e mobilidade.

Este é o nível fundamental da simulação populacional. A cidade continua funcionando mesmo quando não existem entidades individuais instanciadas para seus habitantes.

**Nível 4 — Indicadores regionais**

- População total.
- Distribuições agregadas.
- Atividade econômica.
- Relações e fluxos regionais.
- Representação de territórios externos com menor detalhamento.

Os níveis não são exclusivos por município. Uma mesma cidade poderá conter células em resoluções diferentes. Os níveis não são exclusivos por domínio: uma célula pode estar no nível 2 para população e no nível 3 para mobilidade.

## 5.2 Domicílio, família, residente e agente

- **Domicílio:** unidade de ocupação residencial.
- **Família:** grupo de pessoas com relações familiares ou econômicas.
- **Residente:** indivíduo que reside em determinado domicílio.
- **Agente individual:** entidade que participa de comportamentos e decisões próprias na simulação.

Um domicílio pode conter uma família, mais de uma família, pessoas sem parentesco ou outros arranjos de ocupação. Não assumir que toda residência corresponde a uma família nuclear.

Na Fase 3, não é necessário criar famílias como entidades individuais. Na Fase 5, o detalhamento pode introduzir domicílios, famílias e residentes onde necessário. Na economia detalhada, a renda pertence ao residente; a família soma as rendas e o prédio consolida os valores, conforme o [Plano Estratégico](../00-plano-estrategico.md).

## 5.3 Quando existe um agente individual

**Diretriz:** um agente individual existe quando toma decisões ou exerce influência que o jogador precisa compreender, acompanhar ou negociar.

Exemplos:

- Prefeito.
- Vereador.
- Empresário estratégico.
- Líder comunitário.
- Funcionário público relevante.
- Morador envolvido em evento ou decisão específica.
- Proprietário com quem o jogador negocia.

A população geral não precisa ser transformada em agentes individuais. O limite de agentes por cidade permanece em aberto e depende de requisitos de jogo, do orçamento de resolução e de medições de desempenho (Q-18).

O Sistema 09 distingue, para agentes patrimoniais, os níveis **identificado** (identidade persistente com direitos e obrigações, sem comportamento próprio) e **comportamental** (estratégias e decisões próprias). O Sistema 13 adota essa distinção para todos os agentes: ser identificado não implica ser processado como decisor.

## 5.4 Correspondência com as escalas declaradas pelos domínios

Os domínios já declaram escalas internas. O Sistema 13 não as substitui. Ele exige que cada escala declare a qual nível corresponde e quais grandezas conserva.

| Domínio | Escalas declaradas | Correspondência proposta |
|---|---|---|
| 04 Mobilidade (§16.1) | Agregado, intermediário, individual | Nível 3 / níveis 3 e 2 (grupos, linhas) / nível 1 |
| 05 Obras (§15) | Agregado, intermediário, detalhado | Contagem e investimento por célula / obra com etapas / empreendimento com agentes específicos |
| 07 Impacto (§18.1) | Lote, vizinhança, bairro, município, região | Escala de avaliação, não de representação: consome a resolução vigente e registra qual usou |
| 08 Patrimônio (§14.12) | Bem individual, conjunto agregado, área, paisagem, indicador regional | Dados normativos sempre individuais; indicadores de preservação agregáveis |
| 09 Propriedade (§15.12) | Agregado, identificado, comportamental | Nível 3 / nível 1 identificado / nível 1 comportamental |
| 10 Riscos (§17.4) | Agregado com lotes e edifícios identificados | Exposição agregada sobre camada física detalhada; detalhe temporário em crises |
| 11 Histórico (§12.1) | Individual, local, municipal, regional, suprarregional | Escala de registro: acompanha a resolução real dos dados, nunca a supera |
| 12 Eventos (§11.4) | Eventos compatíveis com resolução de origem e destino | Conversão sem inventar detalhes |

---

# 6. REGRAS DE PROMOÇÃO

## 6.1 Duas operações distintas

| Operação | Escopo | Exemplo | Efeito |
|---|---|---|---|
| **Individualização pontual** | Uma entidade ou um conjunto pequeno | Identificar o proprietário de um lote a desapropriar | A célula continua agregada; uma entidade sai do residual |
| **Promoção de área** | Um domínio inteiro numa célula | Representar todos os residentes de um bairro por domicílios | O residual da célula passa a ser representado por entidades detalhadas |

As duas usam o mesmo contrato e as mesmas invariantes. Diferem em escala, custo e gatilho. A individualização pontual é a operação de que os Sistemas 09 e 10 precisam primeiro.

## 6.2 Gatilhos funcionais

Uma promoção ou individualização só ocorre por um gatilho funcional registrado:

1. **Interação direta:** o jogador, a IA ou uma autoridade precisa interagir com uma entidade específica (compra, desapropriação, licenciamento, negociação, contestação). Fonte: Sistema 09, §15.12, gatilho 1.
2. **Relevância estrutural declarada pelo domínio:** por exemplo, os N maiores proprietários da zona, com N definido pelo pacote regional (Sistema 09, gatilho 2), aplicando histerese e desempate estável (seção 4.8).
3. **Menção em registro histórico ou decisão:** um registro confirmado precisa referenciar a entidade (Sistema 09, gatilho 3; Sistema 11).
4. **Processo em andamento:** uma ocorrência ou processo exige acompanhamento individual (evacuação com reassentamento no 10; processo de obra relevante no 05).
5. **Configuração territorial:** importância operacional da célula, dentro do orçamento de resolução.
6. **Escolha explícita do jogador**, se oferecida (seção 4.7).

Sem gatilho, a representação permanece como está.

## 6.3 Procedimento transacional

1. **Seleção.** Na fronteira de consolidação, o 13 reúne os gatilhos vigentes e determina as transições, em ordem estável (seção 4.9).
2. **Leitura.** Os domínios participantes leem o estado consolidado da fronteira (a mesma referência para todos).
3. **Preparação.** Cada domínio gera, sem publicar, as entidades compatíveis com o estado agregado (seção 9).
4. **Alocação de identidade.** O Core aloca os identificadores solicitados num estágio único (seção 9.1), ou devolve a entidade já existente.
5. **Verificação.** O 13 compara os totais de controle: antes e depois, total = residual + detalhe, distribuições dentro das regras.
6. **Publicação conjunta.** Domínios publicam juntos; o registro de transição e os registros de materialização são gravados.
7. **Falha.** Qualquer divergência ou falha descarta toda a preparação. Nada é publicado parcialmente.

### 6.3.1 Mecanismo de atomicidade (proposta)

A atomicidade precisa ser uma propriedade verificável, não uma promessa. Para um simulador local, a proposta não exige banco de dados distribuído nem protocolo de duas fases. Exige que o estado consolidado seja publicado como uma versão única.

1. **Estado de origem.** A transição parte da versão consolidada V da fronteira. V não é alterada durante a preparação.
2. **Preparação isolada.** Cada domínio produz um conjunto de alterações sobre V numa área de preparação, sem tocar V e sem efeitos visíveis a outros domínios.
3. **Identidade da transição.** A transição recebe um `TransitionId` determinístico, derivado da fronteira e da sua posição na ordem estável da seleção. O `TransitionId` é a identidade própria da transição: sustenta a idempotência (item 10) e acompanha todos os eventos técnicos que ela produz. Não se confunde com o `CorrelationId` do Sistema 12, que correlaciona mensagens de um processo mais amplo.
4. **Validação.** As invariantes (seção 21.1) e os totais de controle são verificados sobre V mais as alterações preparadas.
5. **Registro.** O registro de transição (identificador, participantes, totais de controle, identificadores alocados, registros de materialização) passa a fazer parte do estado candidato V+1.
6. **Publicação.** V+1 = V + todas as alterações + registro. Torna-se visível por uma única troca da referência raiz do estado consolidado. Qualquer leitura posterior vê V inteira ou V+1 inteira.
7. **Falha na preparação ou na validação.** As alterações são descartadas; V permanece; o conflito ou a falha é registrado como diagnóstico.
8. **Falha na publicação.** Antes da troca da raiz nada é visível. Se a montagem de V+1 falhar, V permanece.
9. **Interrupção do jogo.** O save contém apenas versões consolidadas (seção 18): V ou V+1, nunca um estado intermediário. Ao carregar V, os gatilhos pendentes persistidos reproduzem a mesma transição na mesma fronteira, com o mesmo resultado (seção 8).
10. **Idempotência.** Se V+1 já contém o registro da transição, uma nova tentativa com o mesmo identificador não reaplica nada.

**Dependência do Core.** O mecanismo pressupõe um estado consolidado com raiz única, que o Core ainda não possui (matriz, linha "Snapshot de leitura e estado consolidado", em investigação). Se a arquitetura final mantiver armazenamento separado por domínio, será necessário um diário de transição com marcador de confirmação, aplicado ou ignorado por inteiro na recuperação. A gravação do save também precisa ser atômica (por exemplo, escrever em arquivo temporário e substituir). Essas escolhas pertencem ao Core.

### 6.3.2 Transições que envolvem várias células (proposta)

Migração, fluxos de mobilidade, direitos compartilhados, carteiras de titularidade e redes intermunicipais podem ligar células. A unidade transacional é o **conjunto mínimo** de células e domínios cuja representação muda:

1. Entram no conjunto as células cuja representação de alguma grandeza conservada muda na transição.
2. Entram também as células ligadas a elas por relação que muda de representação junto (por exemplo, uma carteira de titularidade com imóveis em duas células).
3. Células vizinhas apenas ligadas por fluxos **não** entram no conjunto. Participam pela interface de fluxo (seção 12.3): o saldo da interface é recalculado e validado na mesma transição, sem alterar a representação da vizinha.
4. O fecho é calculado só sobre relações que mudam de representação. Cadeias de dependência que não mudam de representação não ampliam o conjunto.
5. Conjuntos sem grandeza conservada em comum são transições independentes.

**Conjunto acima do limite operacional da fronteira:**

- Se puder ser dividido em subconjuntos sem acoplamento de conservação, cada subconjunto segue separado.
- Se não puder, o grupo inteiro é adiado para a fronteira seguinte, com envelhecimento de prioridade (seção 4.9). Nunca é publicado em parte.
- Se o grupo não couber em nenhuma fronteira, ele é processado sozinho numa fronteira dedicada, e o avanço da simulação atrasa sem descartar passos (seção 4.6, item 3). O caso é registrado como diagnóstico de configuração.

## 6.4 Conservação

A promoção deverá preservar:

- totais;
- distribuições relevantes, inclusive conjuntas quando o domínio as declarar (por exemplo, renda × tamanho do domicílio);
- identidade das entidades que já existem;
- consistência entre domicílios, famílias, residentes e unidades habitacionais;
- consistência entre entidades relacionadas de domínios diferentes (um proprietário individualizado e o imóvel que ele detém);
- continuidade temporal: a transição ocorre num instante e não altera o calendário;
- persistência: o que é materializado passa a integrar o estado do mundo;
- determinismo.

A mudança de resolução, por si só, não cria nem remove habitantes, empregos, viagens, imóveis ou direitos.

## 6.5 Sem passado inventado

A promoção não pode inventar históricos individuais.

- Uma entidade materializada começa sua história individual no instante de materialização.
- Atributos necessários ao funcionamento podem ser inferidos das distribuições, marcados como inferidos.
- Atributos sem distribuição de origem ficam como desconhecidos, não como valores arbitrários.
- Registros agregados anteriores continuam válidos e não são decompostos em fatos individuais retroativos (Sistema 11, §12.3).
- A proveniência ("individualizado a partir da distribuição X da célula Y, versão V, em T") acompanha a entidade.

Exemplo: um residente materializado pode receber uma faixa de tempo de residência inferida da distribuição da célula. Esse valor nunca vira um registro "mudou-se para cá em 2031".

## 6.6 Reativação

**Princípio:** a simulação preserva o que sabe, reconhece o que estima e declara o que desconhece. A reativação nunca usa um sorteio para afirmar que uma pessoa, família ou empresa específica continuou existindo. Determinismo, sozinho, não garante ausência de viés nem fundamento para a continuidade.

Três níveis, conforme a informação disponível:

| Nível | Situação | O que se pode afirmar | O que não se pode afirmar |
|---|---|---|---|
| **Continuidade conhecida** | Entidade retida por âncora (seção 3.6) | A entidade permaneceu e mantém identidade, direitos, contratos e obrigações. Volta ao processamento pleno | Detalhes da trajetória não processados durante a retenção (por exemplo, se sua renda subiu ou caiu); esses atributos ficam "não atualizados desde T" |
| **Inferência de distribuição** | Célula agregada com saldos conhecidos (por exemplo, perdeu 3% por migração) | A nova distribuição da população (renda, idade, emprego) pode ser recalculada a partir do agregado e das taxas aplicadas | Quem são as pessoas que ficaram ou saíram |
| **Continuidade indeterminável** | Entidade adormecida, sem âncora | Nada sobre sua permanência individual | Que ela ficou ou que saiu |

Regras:

1. Entidades retidas retomam o processamento com a mesma identidade.
2. Entidades adormecidas **não são reativadas como continuação**. Se a área for promovida de novo, as entidades necessárias são materializadas como novas, com novos identificadores, a partir da distribuição atual, e marcadas como "materializadas após consolidação".
3. A identidade adormecida permanece persistida e referenciável pelos registros que a mencionam (seção 7.3), com a situação "continuidade indeterminada". Não é apagada nem reutilizada.
4. A limitação fica registrada na proveniência das novas entidades e no registro de transição. Não vira acontecimento histórico da cidade (seção 17.1).
5. A inferência de distribuição orienta a simulação agregada, mas não cria biografia, histórico, contratos ou direitos individuais.

Esta regra substitui a diretriz anterior de reativar entidades inativas com os mesmos identificadores após nova promoção (Anexo A, S-05).

## 6.7 Promoção temporária

Uma ocorrência pode exigir detalhe temporário (Sistema 10, §20.3: refinamento seletivo durante ocorrências relevantes). A promoção temporária:

- tem gatilho e término registrados (por exemplo, até a estabilização);
- consolida automaticamente ao término, pelas mesmas regras da seção 7;
- preserva como âncoras as entidades que adquiriram vínculos durante o período (reassentados, processos de indenização).

## 6.8 O que não é promoção

- Gerar lotes, parcelas ou edifícios numa área agregada (seção 4.4).
- Criar entidades para preencher a tela.
- Criar entidades porque o jogador aproximou a câmera.
- Criar agentes para dar narrativa a indicadores agregados.
- Executar um cenário hipotético (seção 8.6).

---

# 7. REGRAS DE CONSOLIDAÇÃO E REBAIXAMENTO

## 7.1 Consolidação não é restauração

Quando uma área passa de detalhada para agregada:

- Consolidar o estado atualizado: nascimentos, óbitos, migração, mudanças de renda, emprego, residência, titularidade e contratos ocorridos durante o detalhe.
- Recalcular os totais e atualizar as distribuições agregadas conforme as regras do domínio.
- Preservar totais e relações relevantes.
- Não restaurar os números anteriores à promoção.
- Manter disponíveis as informações relevantes à memória histórica.

**Agregação significa consolidar o estado atual, não restaurar o estado antigo.** A transição pode perder detalhes individuais que não serão mais processados. Não pode produzir contradições silenciosas nos dados agregados.

## 7.2 Procedimento

O procedimento é o mesmo da seção 6.3, em sentido inverso:

1. Seleção na fronteira de consolidação, por término de gatilho ou por decisão de orçamento.
2. Leitura do estado detalhado consolidado.
3. Preparação: cada domínio calcula o agregado resultante e classifica cada entidade como retida (com âncora) ou adormecida (sem âncora). As quantidades das adormecidas e as relações não ancoradas das retidas passam ao residual.
4. Verificação: total antes = total depois; distribuições somam os totais; nenhuma entidade com âncora ficou adormecida; nenhuma quantidade ficou no detalhe e no residual ao mesmo tempo.
5. Publicação conjunta e registro da transição.

## 7.3 Identidade após o rebaixamento

- Entidades com âncoras de persistência (seção 3.7) ficam **retidas**: mantêm identidade e o peso das relações ancoradas no detalhe. Se a âncora exigir processamento pleno (um processo em curso), permanecem ativas mesmo com a célula agregada.
- Entidades sem âncoras ficam **adormecidas**: mantêm identidade e referências, sem peso quantitativo (seção 3.6). Não são reativadas como continuação (seção 6.6).
- Registros históricos são preservados em qualquer caso.
- Separar persistência histórica de processamento ativo: preservar registros não significa manter entidades executando lógica continuamente.

## 7.4 Dissolução: política em aberto

Persistir indefinidamente toda entidade já materializada faz o save crescer sem limite em partidas longas. A alternativa é permitir a **dissolução** de entidades sem âncoras, com registro e sem reaproveitamento de identificador.

| Alternativa | Vantagem | Custo |
|---|---|---|
| Persistir sempre como adormecida | Identidade e referências históricas preservadas | Crescimento contínuo do save e da memória |
| Dissolver entidades sem âncoras | Memória limitada | Referências antigas apontam para identidades encerradas; a continuidade individual depende das âncoras |

**Decisão de planejamento:** persistir as entidades adormecidas até a Fase 5. Nenhuma política de dissolução é adotada antes de medir memória, desempenho e impacto histórico. Entidades com âncoras nunca são dissolvidas. A política definitiva permanece como Q-05.

## 7.5 Arredondamento e resíduos

A consolidação deve conservar totais. Distribuições em categorias inteiras exigem arredondamento.

Exemplo de saldo demográfico:

- População total: 10.000.
- Nascimentos: 12.
- Óbitos: 5.
- Migração líquida: -3.
- População final: 10.004.

As distribuições de renda, emprego e composição demográfica também precisam refletir o estado atualizado. A soma das categorias deve respeitar os totais correspondentes, conforme as regras de cada distribuição.

**Hipóteses técnicas a avaliar (não aprovadas):**

| Hipótese | Comportamento | Risco |
|---|---|---|
| Maior resto (Hamilton) com desempate por chave estável | Conserva o total; determinístico | Pequeno viés sistemático quando aplicado repetidamente nas mesmas categorias |
| Arredondamento estocástico com fluxo determinístico | Sem viés em valor esperado; conserva o total com correção final | Exige fluxo próprio e reprodutível; variância entre transições |
| Ajuste proporcional iterativo para distribuições conjuntas | Respeita várias margens ao mesmo tempo | Custo e convergência a medir |

Atribuir todo resíduo à faixa de renda mais próxima da média pode introduzir viés e é inadequado para outras categorias.

O algoritmo definitivo deverá considerar o tipo de distribuição, a unidade estatística, a conservação dos totais, os critérios de desempate, a reprodutibilidade e a ausência de viés sistemático. Ele deverá ser validado por teste de longa duração: muitas promoções e consolidações alternadas não podem deslocar sistematicamente nenhuma distribuição (CA-14).

## 7.6 Conflitos entre detalhe e agregado

Durante o detalhe, os domínios atualizam as entidades detalhadas e o residual separadamente. Se, numa verificação, o total detalhado e o total esperado divergirem além da tolerância declarada pelo domínio:

1. A transição não é publicada.
2. O conflito é registrado com as grandezas, a célula e o instante.
3. O domínio dono da grandeza aplica sua regra de reconciliação (a fonte autoritativa da grandeza é declarada no contrato).
4. Sem regra aplicável, o conflito é diagnosticado como defeito, não corrigido silenciosamente.

## 7.7 Contrato de conservação por domínio (proposta)

As invariantes só são verificáveis se cada domínio participante declarar o que conserva. Para cada grandeza:

| Campo | Conteúdo |
|---|---|
| Grandeza | O que é conservado (residentes, domicílios, postos de trabalho, viagens por período, renda, área de titularidade, unidades habitacionais, direitos) |
| Unidade | Unidade de medida e período, quando aplicável |
| Distribuições marginais | Categorias cuja soma deve fechar o total |
| Distribuições conjuntas | Combinações que precisam ser preservadas (por exemplo, renda × tamanho do domicílio; categoria de titular × concentração) |
| Restrições de compatibilidade | Combinações proibidas (por exemplo, domicílio sem capacidade habitacional disponível) |
| Tolerância | Divergência admitida na verificação, justificada pelo domínio; definida por teste, nunca neste documento |
| Fonte autoritativa | Domínio que decide em caso de conflito |
| Regra de reconciliação | Como o conflito é resolvido pela fonte autoritativa |
| Informação desconhecida | Como a grandeza é tratada quando não há dado: marcada como desconhecida ou estimada, nunca preenchida silenciosamente |

**Margens não conservam correlações.** Fechar os totais e as margens de cada categoria não garante que as combinações entre categorias sejam preservadas. Por isso o contrato declara explicitamente as distribuições conjuntas necessárias. Correlações não declaradas não são garantidas e não podem ser apresentadas como conservadas.

O contrato vale para todas as grandezas aplicáveis: população, renda, emprego, viagens, titularidade, direitos e unidades habitacionais. Os algoritmos de arredondamento e ajuste (seção 7.5) continuam hipóteses até os testes.

---

# 8. DETERMINISMO

## 8.1 Requisito

O mesmo estado inicial, intervalo lógico, regras e versões, sementes, entradas externas datadas, comandos nos mesmos instantes e ordenação determinística devem produzir resultados equivalentes, inclusive as mesmas transições de resolução, as mesmas entidades materializadas e os mesmos identificadores.

A equivalência deve valer:

- em qualquer velocidade (0x, 1x, 3x, 16x ou outras);
- com pausas e retomadas;
- com qualquer câmera, LOD e perfil gráfico;
- em qualquer computador;
- após salvar e carregar em qualquer fronteira consolidada.

**A velocidade escolhida pelo jogador não pode alterar a história da cidade.**

## 8.2 Independência de ordem

- As transições de uma fronteira são processadas em ordem estável (por tipo de transição, célula e chave), nunca na ordem acidental de chegada.
- A geração de uma célula não depende de outra célula ter sido gerada antes.
- Processamento paralelo só é admitido quando o resultado for idêntico ao sequencial (ADR 0003, §2).
- A ordem de processamento de municípios não altera resultados (Sistema 10, §20.8).

## 8.3 Fluxos aleatórios

- Não depender de uma sequência de chamadas a um gerador aleatório global.
- Cada processo usa um fluxo próprio, derivado de componentes estáveis (seção 9.3).
- Sorteios sucessivos no mesmo contexto se distinguem por sequência reproduzível.
- O estado necessário dos fluxos é persistido quando não puder ser derivado.

## 8.4 Decisões de seleção

A escolha de quais células promover, quando o orçamento não comporta todos os gatilhos, é determinística: prioridade efetiva com envelhecimento (seção 4.9), depois chave estável. Duas partidas iguais escolhem as mesmas células.

## 8.5 Reprodução de transições

Uma transição deve ser reproduzível a partir do estado da fronteira, das versões e do registro de transição. Isso permite verificar, em teste, que a mesma fronteira gera o mesmo resultado.

## 8.6 Cenários hipotéticos

Comparações de alternativas (Sistema 07, §14; Sistema 10, §21.6) executam em cenário isolado:

- não consomem fluxos aleatórios canônicos da partida;
- não materializam entidades persistentes;
- não alteram o mapa de resolução;
- podem usar resolução própria, declarada no resultado do cenário.

---

# 9. GERAÇÃO DE ENTIDADES

## 9.1 Identidade separada da chave de geração

O laboratório só atribui identificadores monotônicos aos estudos da sessão. A futura simulação deve definir alocação persistente por tipo e impedir reutilização. Uma identidade derivada apenas por hash pode colidir.

**Proposta:**

- **Identidade:** alocada pelo Core no momento da materialização, como qualquer entidade. Nunca reaproveitada.
- **Chave de geração:** determina o conteúdo da entidade e fica registrada como proveniência.
- **Idempotência:** o registro de materialização é indexado pela chave de geração. Se a chave já foi materializada, a operação devolve a entidade existente em vez de criar outra. Entidades adormecidas não são devolvidas como continuação (seção 6.6).

### 9.1.1 Alocação global de identificadores (proposta)

Ordenar as entidades dentro de uma transição não basta: se vários domínios chamassem o alocador na mesma fronteira, a sequência dependeria da ordem de execução. A alocação é centralizada no Core, num estágio único da fronteira:

1. **Solicitação identificada antes da alocação.** Na preparação, nenhum domínio chama o alocador. Cada domínio emite **solicitações de identidade**, cada uma com uma referência de solicitação composta só de valores que já existem antes da alocação: estágio da fronteira, posição do domínio na ordem declarada, `CellId`, tipo de entidade, chave de geração (ou referência estável do objeto que motivou a individualização) e índice local dentro da preparação.
2. **Reunião e deduplicação.** O Core reúne as solicitações de todas as transições do estágio. Se a chave de geração já consta do registro de materialização, devolve a entidade existente sem alocar. Solicitações com a mesma referência são uma só.
3. **Colisão.** Duas solicitações diferentes com a mesma referência indicam defeito do domínio. As transições envolvidas são descartadas, com diagnóstico.
4. **Ordenação global.** As solicitações restantes são ordenadas pela codificação canônica da referência, uma ordem total que não depende da ordem de chegada.
5. **Alocação.** O Core aloca sequencialmente pelo `IdAllocator`, um contador por tipo, preservando o modelo monotônico. A chave de geração nunca vira identificador.
6. **Registro.** O mapeamento referência → identificador entra no registro de transição, dentro de V+1 (seção 6.3.1). Os contadores avançam apenas em V+1.
7. **Recuperação.** Uma transição descartada ou interrompida não consome identificadores, porque os contadores fazem parte do estado consolidado. Isso é coerente com a regra já existente no Core de que uma recusa não consome IDs. Repetir a transição a partir de V gera os mesmos identificadores.
8. **Outras alocações.** Comandos do jogador e operações comuns dos domínios alocam nos seus próprios estágios, em posição fixa antes ou depois do estágio de transições na ordem do agendador. Nunca se intercalam com ele.

**Evolução exigida no Core (dependência, não implementação).** O `SaveModel` atual representa uma cidade e tem contadores só para os tipos existentes (rua, nó, lote, prédio, unidade, estabelecimento, estacionamento). Esta proposta exigirá, nas fases correspondentes: semente do mundo, contadores para os novos tipos (célula, domicílio, pessoa, agente, vaga de carteira, transição), partição em células, mapa de resolução, orçamento e tabela de custos nominais, registros de materialização e de transição, e migração dos saves existentes.

## 9.2 Composição da chave de geração

**Composição proposta:**

```text
WorldSeed
+ CellId estável (célula territorial de agregação)
+ Domínio e tipo de entidade
+ Versão do gerador
+ Sequência da entidade dentro da célula e do tipo
```

Para individualização pontual, a sequência é substituída pela referência estável do objeto que motivou a individualização. Exemplo: proprietário do lote L, ou ocupante da unidade U.

**Substituição proposta.** A diretriz anterior deste sistema registrava `WorldSeed + AdministrativeUnitId + ZoneId + GenerationVersion + HouseholdSequence`. A unidade administrativa sai da chave porque pode mudar por assunção, fusão, divisão ou anexação (arquitetura territorial, §3). Se fizesse parte da chave, uma mudança administrativa alteraria o conteúdo gerado para o mesmo lugar. `ZoneId` é substituído por `CellId` porque "zona" é ambíguo no projeto. A unidade administrativa vigente fica registrada como contexto na proveniência. Detalhes no Anexo A, S-01.

Essa composição é referência arquitetural, não assinatura técnica definitiva. A chave exata e a estratégia de geração deverão ser validadas contra a arquitetura real do Core antes da implementação.

## 9.3 Derivação comum de fluxos

O projeto já usa composições semelhantes:

- Sistema 03: sugestão de layout por estado, semente da cidade, versão do algoritmo e das regras regionais;
- Sistema 10, §20.8: eventos por semente, identidade espacial do fenômeno, período, tipo, processo e versão do modelo;
- Sistema 13: geração de entidades.

**Recomendação:** um único mecanismo de derivação de fluxos no Core, com componentes nomeados e combinação estável, usado por todos os geradores. Cada domínio continua dono do seu gerador; o Core oferece apenas a derivação. Proposto como ADR futuro (Anexo A, S-03).

## 9.4 Geração condicionada ao agregado

O gerador recebe o estado agregado da célula na fronteira e produz entidades cujas somas reproduzem exatamente os totais e as margens declaradas, com arredondamento pela regra vigente (seção 7.5).

Exemplo de promoção de área, população:

1. A célula C tem 1.240 residentes agregados, com distribuição por faixa etária, faixa de renda e tamanho de domicílio, e 480 unidades habitacionais detalhadas no Sistema 01 (estoque físico).
2. Ocupação Urbana e Demografia geram domicílios e residentes cujas somas por faixa reproduzem a distribuição da célula, vinculados às unidades existentes ou à capacidade agregada (seção 4.4). Nenhum domicílio é vinculado a unidade inexistente ou interditada, e nenhuma unidade física é criada.
3. O residual da célula passa a 0 para residentes. O total permanece 1.240.
4. Cada residente e domicílio recebe identidade alocada e registro de materialização.

Exemplo de individualização pontual (ver seção 16 para o procedimento completo):

1. O lote L está numa célula com titularidade agregada.
2. O Sistema 09 associa L a um titular conhecido, a uma vaga de carteira ou a uma participação sem carteira conhecida, conforme os dados disponíveis (seção 16.2).
3. A participação de L sai do residual de titularidade da célula. Outras participações do mesmo titular continuam agregadas até que haja fundamento para associá-las.

## 9.5 Versionamento e migração

- Toda entidade materializada registra a versão do gerador que a produziu.
- Uma versão nova do gerador vale apenas para materializações futuras. Entidades já persistidas nunca são regeneradas nem alteradas por mudança de versão (precedente do Sistema 03, §13).
- Reabrir um save não regenera entidades persistidas.
- Migração de saves trata dados de esquema, não reexecuta geradores.
- Uma reativação reutiliza a entidade persistida, qualquer que seja a versão atual do gerador.

## 9.6 Princípios obrigatórios

- Semente persistente do mundo.
- Identificadores estáveis para células, unidades administrativas e entidades.
- Versão do algoritmo de geração registrada.
- Geração independente da ordem global de execução.
- Persistência dos resultados que passam a integrar o mundo.
- Reabertura sem regeneração arbitrária.
- Idempotência por chave de geração.

---

# 10. MODELO TEMPORAL E INTEGRAÇÃO COM O CORE

## 10.1 Propriedade

| Componente | Responsabilidade |
|---|---|
| `SimulationClock` (Core) | Instante lógico e calendário |
| `SimulationScheduler` (Core) | Frequências, agenda, dependências e ordem de execução |
| Sistema 12 | Comunicação e entrega de contratos |
| Domínios | Validação e alteração dos respectivos estados |
| Sistema 11 | Memória histórica |
| Sistema 13 | Requisitos multiescala, seleção e verificação de transições |

O Sistema 13 não possui relógio nem agendador. Suas transições são tarefas que o agendador do Core executa nas fronteiras de consolidação.

Situação atual: nenhum desses componentes existe no código. O ADR 0003 prevê o agendador na Fase 3, na pasta `Simulation/`.

## 10.2 Cinco dimensões temporais separadas

| Dimensão | O que define | Requisito do Sistema 13 |
|---|---|---|
| Calendário simulado | Datas, meses, anos, prazos | Transições não alteram o calendário; registros datados em tempo de jogo |
| Passo fixo de processamento | Menor avanço lógico | Igual ou menor que a menor cadência de qualquer domínio ativo, em qualquer resolução |
| Frequência dos domínios | Cadência de cada rotina | Cadências agregadas são múltiplas do passo; áreas agregadas podem ter cadência mais longa (seção 10.5) |
| Ciclo visual de iluminação | Dia e noite na tela | Irrelevante para a simulação; não pode determinar resolução nem cadência |
| Velocidade percebida | Relação entre tempo real e tempo de jogo | Nunca altera resolução, transições ou resultados |

## 10.3 Propostas temporais divergentes

| Proposta | Conteúdo | Consequências multiescala |
|---|---|---|
| Anterior | Um ciclo visual de dia e noite representa uma semana; 52 ciclos por ano; mandato de quatro anos em 208 ciclos; obra de seis meses em 26 ciclos; 1x ≈ 2–3 min por ciclo; 10x ≈ 12–18 s | Compatível com cadências semanais (migração, economia). A hora mostrada na tela deixa de corresponder à hora simulada, o que afeta a leitura de picos de mobilidade (04), falhas horárias (06) e meteorologia horária (10). Exigiria declarar o ciclo visual como puramente estético |
| Posterior (matriz, seção VI) | Passo fixo de 1 minuto como base de trabalho; calendário hipotético de 360 dias; 0x, 1x, 3x e 16x | Comporta mobilidade por minuto e incêndio por minuto (10, §20.7). Um ano tem 518.400 passos: áreas agregadas precisam de cadência longa e de processamento em blocos equivalentes para regiões grandes |

**O Sistema 13 não escolhe entre elas.** A decisão pertence ao Core e ao produto, depois de análise de desempenho, determinismo e coerência temporal. Os requisitos do 13 (seções 10.2 e 10.4 a 10.7) valem para qualquer escolha. O ciclo visual e a velocidade nunca determinam resolução.

## 10.4 Transições em fronteira consolidada

- Toda transição ocorre numa fronteira de consolidação, nunca no meio de um passo.
- A transição lê o estado publicado na fronteira e publica o resultado junto com a próxima versão consolidada.
- Uma dependência no mesmo instante exige estágio explícito e ordenado (matriz, seção II.5). Por padrão, os demais domínios consomem a nova representação no próximo ciclo elegível.
- O contrato de transição declara a modalidade de consumo de cada efeito: na mesma fronteira lógica, na próxima execução elegível ou em consolidação periódica.
- Uma transição não dispara outra transição na mesma fronteira. Gatilhos produzidos por uma transição são avaliados na fronteira seguinte. Isso impede cadeias recursivas na mesma etapa temporal.

## 10.5 Resolução temporal

A cadência faz parte da resolução. Uma área agregada pode ser processada com frequência mais longa que uma área detalhada. Requisitos:

- Nas fronteiras em que áreas de cadências diferentes trocam fluxos, ambas estão consolidadas no mesmo instante.
- O resultado de uma área agregada processada a cada N passos deve ser equivalente, dentro da tolerância declarada pelo domínio, ao processamento passo a passo do mesmo modelo agregado.
- Durante uma ocorrência, o agendador pode refinar a cadência dos processos afetados (Sistema 10, §20.7). Esse refinamento é registrado e volta ao padrão no término.

## 10.6 Aceleração e avanço até o próximo evento

- Acelerar não muda resolução, gatilhos nem cadências lógicas.
- Processamento agregado em blocos para períodos longos só é admitido com equivalência demonstrada em relação à execução normal (matriz, seção 6.6). Sem equivalência demonstrada, o salto se limita à fronteira segura seguinte.
- Rotinas sem identidade, como a acumulação econômica, podem ser consolidadas num bloco. Acontecimentos com identidade e consequências (inundação, eleição, desapropriação, transição de resolução) nunca são absorvidos: o bloco termina antes deles.
- A comparação de equivalência inclui estado canônico, agenda, saldos, históricos, eventos, sequências aleatórias e mapa de resolução.

## 10.7 Save, pausa e relação com o CommandHistory

- Uma transição só pode estar concluída ou não iniciada no save. Não existe transição pela metade persistida.
- Pausar não executa transições pendentes.
- O `CommandHistory` reverte comandos do editor. Uma mudança de resolução não é comando do editor e não entra no Undo.
- Uma alteração de orçamento ou de foco feita pelo jogador é comando datado. A política de reversão depois do avanço do tempo permanece em aberto na matriz (questão 24) e não é definida aqui.

---

# 11. INTEGRAÇÃO COM OS SISTEMAS 01 A 12

| Sistema | O que o 13 consome | O que o 13 fornece | Regra multiescala principal |
|---|---|---|---|
| 01 Construções | Estoque físico, unidades, capacidade | Resolução vigente da ocupação sobre cada edifício | Ocupação nunca mais detalhada que a camada física; mudança de resolução não cria nem remove edifícios |
| 02 Parcelas | Parcelas, linhagem, correspondência parcela–célula | Requisito de célula estável com linhagem | Parcelas são camada física; não existem "parcelas agregadas" a promover |
| 03 Lot Layout | Capacidade construída e usos por lote | Nenhum dado de domínio | Geração de layout permanece uma solicitação por lote; o 13 não dispara geração em massa |
| 04 Mobilidade | Totais de viagens por par de células, demanda não atendida, presença | Representação vigente da população e das atividades por célula | Total de viagens conservado entre escalas; materialização não cria viagens adicionais |
| 05 Obras | Obras agregadas e detalhadas, processos em curso | Resolução vigente para decidir o nível de acompanhamento | Promover uma área não cria licenças retroativas; processos em curso são âncoras |
| 06 Infraestrutura | Demanda agregada por trecho e zona, dependências externas | Distribuição atualizada da demanda | Consumo total conservado; detalhe da Fase 5 é partição do agregado |
| 07 Impacto | Avaliações e receptores | Resolução usada em cada avaliação, para a fotografia | A fotografia registra a resolução; mudança posterior não invalida a avaliação histórica |
| 08 Patrimônio | Designações e restrições | Nenhuma alteração | Dados normativos são invariantes de resolução |
| 09 Propriedade | Titularidade agregada e identificada, gatilhos | Contrato de individualização pontual (seção 16) | Totais de titularidade conservados; identidade persistente reutilizada |
| 10 Riscos | Ocorrências, áreas afetadas, necessidades de detalhe | Promoção temporária e consolidação ao término | Residente e presente sem soma; detalhe temporário com âncoras preservadas |
| 11 Histórico | Critérios de relevância e consultas | Metadados de granularidade e proveniência | Promoção não preenche passado; consolidação não apaga memória |
| 12 Eventos | Contratos de comunicação | Eventos técnicos de transição | Agregado → detalhado sem inventar detalhes; detalhado → agregado com perda explícita |

Notas por sistema:

- **01.** Onde a camada física não existe (área agregada, vizinha, exterior), o estoque construído é representado por grandezas agregadas. Reconciliar o estoque físico gerado com o agregado é responsabilidade do 13 quando houver processo de geração territorial (seção 4.4).
- **04.** As zonas de demanda do 04 podem diferir das células. O 13 exige uma correspondência explícita e conservação de totais na conversão. Agentes de viagem na Fase 5 são subconjunto da demanda agregada, nunca adicionais. O 04 já exclui da Fase 5 a simulação contínua da rotina de cada pessoa.
- **05.** Obras pequenas agregadas e empreendimentos relevantes detalhados coexistem. Ao promover uma área, obras agregadas em curso viram, se o domínio exigir, processos detalhados com início no instante da promoção e proveniência registrada, sem histórico administrativo retroativo.
- **07.** O Sistema 07 avalia receptores que podem ser população agregada. O 13 fornece distribuições por grupo para que exposições diferenciadas sejam avaliadas sem antecipar a simulação individual (Sistema 07, questão 13).
- **10.** A promoção temporária durante crises (seção 6.7) é o principal caso de detalhe de curta duração. Reassentamentos e indenizações criam âncoras.
- **11.** As transições do 13 não são acontecimentos do mundo. O 11 recebe metadados de granularidade para indicar a resolução de cada registro e a proveniência das entidades individualizadas.
- **12.** As notificações de transição são eventos técnicos de integração (12, §4.4 e §13.12). Não são arquivadas como história.

---

# 12. INTEGRAÇÃO TERRITORIAL E ADMINISTRATIVA

## 12.1 Quatro partições que não coincidem

| Partição | Proprietário | Finalidade |
|---|---|---|
| Tile geográfico | Geografia ou apresentação | Carregar, processar e exibir terreno |
| Limite administrativo | Governança | Jurisdição e competência |
| Célula de agregação | Território | Base das representações agregadas e âncora das chaves de geração |
| Zona de uso do solo e zona de demanda | 02 e planejamento; 04 | Regras urbanísticas; modelo de viagens |

**Regra obrigatória:** nenhum sistema deve presumir que unidade administrativa = cidade = tile = administração única. A simulação é determinada pela configuração territorial, nunca pela câmera.

Uma célula pode estar inteira numa unidade administrativa ou, por exceção, atravessar um limite. O Território decide se as células respeitam limites administrativos. Se não respeitarem, cada grandeza da célula precisa declarar sua repartição por jurisdição para consultas fiscais e institucionais.

## 12.2 Mudanças administrativas não mudam a representação

- Delegação, assunção, cooperação, fusão ou anexação **não** mudam automaticamente a resolução nem as chaves de geração.
- Assumir o governo de uma vizinha não a promove automaticamente. A importância operacional pode crescer e disparar gatilhos, que seguem as regras normais.
- Uma alteração de limites administrativos não muda as células. Muda a correspondência célula–jurisdição, que é versionada.
- Uma divisão ou incorporação territorial preserva a história: registros anteriores continuam vinculados às unidades históricas, com relação de sucessão (Sistema 11, §11.4).

## 12.3 Fluxos entre áreas de resoluções diferentes

Fluxos que atravessam a fronteira entre uma área detalhada e uma área agregada (passageiros, cargas, migrantes, água, energia, renda) são contabilizados **uma única vez**:

- Cada fluxo tem um ponto de contabilização declarado: a interface entre as duas áreas.
- O que sai de uma área entra na outra no mesmo período, menos perdas declaradas pelo domínio.
- O lado detalhado pode representar o fluxo por entidades; o lado agregado, por saldo. A soma das entidades que atravessam no período é igual ao saldo registrado.
- Um fluxo externo (exterior genérico) é representado por séries exógenas datadas, com origem identificada, sem dupla contagem com fluxos internos.

## 12.4 Exterior genérico do Early Access

No Early Access, a experiência é centrada em uma cidade com administração direta. Conexões externas genéricas representam entradas e saídas. Para o 13, o exterior é uma área de nível 4, com séries externas e saldos nas conexões. Não há simulação de vizinhas autônomas.

## 12.5 Evolução regional

Na Fase 3.5 em diante, vizinhas podem ser representadas por agregados intermediários (nível 3 ou 4) e crescer por regras agregadas. Detalhar uma vizinha esbarra na camada física (seção 4.4). A evolução regional depende da decisão Q-04.

---

# 13. INTEGRAÇÃO DEMOGRÁFICA

- Demografia é o domínio proprietário proposto da população residente agregada, das coortes, da migração e, na Fase 5, de famílias e pessoas (matriz, seção I).
- Ocupação Urbana é o domínio dos domicílios e vínculos residenciais (atribuição institucional em aberto).
- O 13 coordena a partição residual + detalhe e verifica a conservação. Não calcula nascimentos, óbitos nem migração.

Regras:

1. Nascimentos, óbitos e migrações em entidades detalhadas atualizam o total da célula sem passar pelo residual. Os mesmos fenômenos no residual atualizam só o residual. O total da célula é sempre a soma das duas partes.
2. Uma pessoa detalhada que se muda para uma célula agregada leva o vínculo residencial ao destino. Se o destino não suporta detalhe, a pessoa fica adormecida (ou retida, se tiver âncora) e entra no residual do destino. Nunca é contada nas duas células.
3. Formação e separação de domicílios na Fase 3 alteram a procura sem criar pessoas (matriz, seção IV). Na Fase 5, reorganizam vínculos de entidades existentes.
4. A presença em T parte dos residentes, desconta ausentes e inclui não residentes uma vez (matriz, seção V). O 13 garante que residentes detalhados e agregados entrem nesse cálculo exatamente uma vez.
5. A escala populacional não usa fator universal. Um agente representativo, quando usado por um domínio, declara quantas pessoas representa, e esse peso pode variar por região, densidade e modelo (arquitetura territorial, §7).

---

# 14. INTEGRAÇÃO ECONÔMICA

- A economia do lançamento é agregada (Modelo de Produto, §10.2). A economia por residente e família é atualização gratuita da Fase 5 (§10.4).
- Na Fase 5, a renda detalhada reside no residente. Família, prédio, célula e cidade consolidam os valores **sem somar novamente a parcela já detalhada** (matriz, seção V).
- Totais monetários seguem a mesma partição: total da célula = residual agregado + Σ valores detalhados.
- Empregos (postos) e trabalhadores (pessoas) são grandezas distintas, cada uma conservada no seu domínio.
- Valores fiscais lançados por ente não mudam por mudança de resolução. Uma transição nunca cria nem destrói arrecadação.
- Estabelecimentos individualizados (por licenciamento, impacto ou interação) seguem as mesmas regras de materialização e proveniência.

---

# 15. INTEGRAÇÃO DE MOBILIDADE

- O Sistema 04 possui seus níveis agregado, intermediário e individual e é dono de demanda, rotas e fluxos.
- O 13 exige:
  1. **Conservação de viagens:** a demanda entre células, convertida para as zonas de demanda do 04 pela correspondência explícita, preserva os totais por período, motivo e modo quando declarados.
  2. **Sem viagens adicionais:** materializar residentes não cria viagens. As viagens individuais da Fase 5 são partição da demanda agregada.
  3. **Demanda não atendida não some** ao mudar de resolução (Sistema 04, §4.3).
  4. **Fronteiras:** viagens entre áreas de resoluções diferentes são contabilizadas uma vez (seção 12.3).
  5. **Presença derivada de viagens** é calculada sobre a mesma população, sem dupla contagem.
- Pedestres e veículos desenhados são população visual. Derivam das grandezas simuladas e nunca as alimentam.

---

# 16. INTEGRAÇÃO DE PROPRIEDADE

## 16.1 Representação

O Sistema 09 representa titularidade agregada por zona, agentes identificados e agentes comportamentais, com relações muitos-para-muitos entre bens e direitos. Não existe `OwnerId` singular em `Lot` ou `Building`, e `Lot`, `Parcel` e `Building` não formam hierarquia rígida (Sistema 09, §17.5).

## 16.2 Questão central: individualizar um proprietário a partir de uma distribuição agregada

Situação: uma aquisição ou desapropriação exige identificar o titular do bem B, numa célula cuja titularidade é representada por distribuição (por exemplo, participação de pessoas físicas, empresas, entidades públicas e institucionais, com concentração).

**Limite da informação agregada.** Uma distribuição de titularidade (por exemplo, "40% dos imóveis pertencem a grandes proprietários") informa participações por categoria. Ela **não revela** quais imóveis pertencem ao mesmo titular. Individualizar cada imóvel isoladamente, com uma chave por imóvel, criaria agentes distintos para o que poderia ser um único proprietário com vários imóveis. Margens estatísticas não revelam identidades nem correlações entre imóveis.

**Situações de titularidade a distinguir:**

| Situação | Significado |
|---|---|
| Titular individual conhecido | Agente identificado, com identidade e relações persistentes |
| Vaga de carteira | Titular agregado ou anonimizado: posição numa estrutura de concentração declarada nos dados. Tem identidade persistente própria no seu escopo (célula ou região) e na versão da distribuição. Não é uma pessoa ou empresa conhecida |
| Carteira regional | Estrutura de concentração cujo escopo abrange várias células |
| Participação sem carteira conhecida | Participação agregada sem estrutura que permita correlacioná-la a outros imóveis |
| Participação sem titular identificável | Ausência de dado de titularidade para o bem |

**Procedimento proposto:**

1. **Gatilho.** A operação do 05 ou do 09 registra a necessidade de identificar o titular de B (gatilho de interação direta).
2. **Titular existente.** Se B já tem titular conhecido ou vaga de carteira associada, a associação existente é usada. Nada é gerado.
3. **Com estrutura de carteiras.** Se os dados da célula (ou da região) declaram a estrutura de concentração (quantidade de titulares por classe de tamanho e suas participações), B é associado a uma **vaga de carteira**, condicionado às vagas ainda com capacidade não atribuída. A chave da vaga é `WorldSeed + escopo (CellId ou região) + domínio 09 / carteira + versão da distribuição + classe de tamanho + índice da vaga`. Como a identidade pertence à vaga, e não ao imóvel, um segundo imóvel individualizado depois pode ser associado à mesma vaga, e portanto ao mesmo titular. A associação de cada imóvel à vaga é **atribuição inferida** e fica marcada como tal.
4. **Sem estrutura de carteiras.** B recebe um titular de "participação sem carteira conhecida", com a marca "relação com outros imóveis desconhecida". Um imóvel individualizado depois **não** é associado a ele, e o sistema também não afirma que os titulares sejam diferentes. Indicadores de concentração da célula passam a ser marcados como parciais.
5. **Titular conhecido a partir de uma vaga.** Quando uma operação exigir a identidade de quem detém a vaga (negociar com o proprietário), a vaga passa a ser representada por um agente identificado do 09, com identificador alocado pelo Core (seção 9.1.1). As associações já existentes da vaga passam ao agente. Se o domínio de origem da pessoa ou empresa exigir entidade própria (Demografia, Economia), a referência é criada pelo domínio correspondente, sem duplicar identidade (Sistema 09, §17.1 e questão 5).
6. **Conservação.** A participação de B sai do residual da célula e passa à relação com a vaga ou com o titular. A capacidade não atribuída da vaga diminui na mesma proporção. Totais por categoria e por classe de concentração permanecem iguais.
7. **Proveniência.** O registro de materialização guarda a distribuição de origem e sua versão, o instante, o gatilho e se a associação é conhecida ou inferida. O titular não recebe histórico anterior: não há "adquiriu B em 2019". Há "titularidade de B individualizada em T a partir da distribuição da célula".
8. **Persistência.** Vagas, titulares e relações passam a integrar o mundo. O processo em curso é âncora: o titular permanece retido enquanto houver direito, obrigação, contrato ou processo.
9. **Rastreabilidade.** A transição gera evento técnico de integração (12) e metadado para o 11. A operação que motivou a individualização segue o fluxo próprio do 05 e do 09, com seus registros.

### 16.2.1 Capacidade, escopo e conversão das vagas de carteira (proposta)

**Capacidade da vaga.** A capacidade de uma vaga é a participação que a estrutura de concentração atribui a ela, na grandeza declarada (quantidade de imóveis, área ou valor). Se os dados declaram a participação de cada titular, essa é a capacidade. Se declaram apenas o total da classe e o número de titulares, a capacidade por vaga é **inferida** por regra declarada pelo domínio (por exemplo, divisão do total da classe entre suas vagas, com o arredondamento da seção 7.5) e marcada como inferida. A capacidade não atribuída é a capacidade menos as participações já associadas.

**Capacidade esgotada.** Se nenhuma vaga da classe compatível tem capacidade não atribuída suficiente para B:

1. Não se cria vaga nova para acomodar B. Uma vaga só existe se a estrutura declarada a prevê.
2. A estrutura é registrada como inconsistente para aquela classe e escopo, com diagnóstico.
3. B segue pelo passo 4: titular de "participação sem carteira conhecida", sem afirmar relação com outros imóveis. A operação do 05 ou do 09 não é bloqueada por falta de vaga; segue com essa limitação explícita.

**Vaga de escopo regional.** Uma vaga regional tem capacidade definida pela estrutura regional e pode receber imóveis de várias células. A conservação continua **sempre local**: quando um imóvel de uma célula é associado à vaga, a participação sai do residual de titularidade **dessa célula**, e a capacidade não atribuída da vaga diminui na mesma medida. A vaga é recipiente de identidade; a soma por célula (residual + participações individualizadas) fecha em cada célula, e a soma das associações da vaga nunca ultrapassa sua capacidade regional. Uma transição que associa um imóvel a uma vaga regional não inclui as demais células da vaga no conjunto transacional (seção 6.3.2), pois a representação delas não muda; apenas a capacidade não atribuída da vaga é atualizada.

**Conversão da vaga em titular identificado.** Quando uma operação exige a identidade de quem detém a vaga (passo 5):

1. O Core aloca um identificador para o agente do 09 (seção 9.1.1). A vaga **não** reutiliza seu identificador como identificador do agente, porque são tipos distintos.
2. **Natureza do agente.** O agente resultante é de um de dois tipos, registrados explicitamente e nunca confundidos:
   - **agente com identidade de origem**: a vaga foi associada a uma pessoa ou empresa que já existe com identidade própria no domínio de origem (Demografia, Economia ou dados do pacote regional). O agente referencia essa entidade;
   - **agente sintético de carteira**: não há identidade civil ou empresarial conhecida. O agente é uma representação simulada da posição de titularidade, válida para negociar, desapropriar e registrar direitos, mas apresentada ao jogador e aos demais sistemas como representação sintética. Ele não ganha nome civil, biografia ou vínculos empresariais inventados.
   
   Um agente sintético só passa a ter identidade de origem se uma entidade correspondente surgir com fundamento no domínio de origem. A mudança é registrada e não reescreve os registros anteriores.
3. Todas as associações da vaga, em todas as células, passam a referenciar o agente na mesma transição. Cada célula mantém exatamente a mesma participação individualizada; só muda a referência. A conservação de cada célula é revalidada antes da publicação.
4. **Participação atribuída não vinculada.** A capacidade não atribuída da vaga passa ao agente como **participação atribuída não vinculada**: uma quantidade, no escopo da vaga, que pertence ao agente mas ainda não está associada a imóveis específicos. Ela é distinta do **residual anônimo**, que é a parte do residual sem nenhum titular atribuído. A participação não vinculada não é localizada por célula: continua contada nos residuais das células do escopo, sem segunda contagem. Invariante: em cada categoria, a soma das participações atribuídas não vinculadas de todos os agentes e vagas do escopo não excede o residual dessa categoria nas células do escopo. Ela só se torna relação identificada quando um imóvel específico for associado com fundamento. O agente não ganha imóveis inventados.
5. A vaga é encerrada com referência de sucessão para o agente. Não é apagada: permanece consultável na proveniência e em registros que a mencionem.
6. As associações que eram inferidas continuam marcadas como inferidas depois da conversão.

**Garantias:**

| Requisito | Como é atendido |
|---|---|
| Identidade | Alocada uma vez pelo Core; a vaga de carteira mantém a identidade entre imóveis; nunca reaproveitada |
| Totais agregados | Participação transferida do residual para a relação individualizada, verificada antes da publicação |
| Concentração | Preservada pela estrutura de carteiras quando declarada; marcada como parcial quando não há estrutura |
| Correlação entre imóveis | Afirmada só com estrutura de carteiras e sempre como inferência; nunca inventada |
| Save e load | Vagas, titulares, relações e registro de materialização persistidos; reabrir não regenera |
| Sem histórico inventado | Proveniência marcada como origem, não como transação passada |

**Dependência.** A estrutura de carteiras é dado que o Sistema 09 e o pacote regional precisariam fornecer. A compatibilidade com o 09 faz parte da revisão que condiciona a individualização pontual na Fase 3 (seção 23).

## 16.3 Gatilho top-N determinístico

O gatilho "N maiores proprietários da célula" depende de uma ordenação que muda com o tempo e pode ter empates. Requisitos:

- ordenação por grandeza declarada (área, valor ou número de bens) com desempate por chave estável;
- avaliação somente nas fronteiras de consolidação;
- histerese (seção 4.8): sair do top-N não desfaz a identificação; a identidade persiste e apenas a atividade pode mudar.

A incorporação desses requisitos ao Sistema 09 fica registrada como observação para a revisão do 09 e não altera aquele documento neste pacote.

## 16.4 Rebaixamento de propriedade

- Relações identificadas com direitos vigentes nunca voltam a ser agregadas enquanto durarem. São âncoras.
- Um agente identificado sem direitos, contratos, processos ou menções pode ficar adormecido. A dissolução segue a seção 7.4 e não é adotada antes da Fase 5.
- A simulação agregada não duplica agentes, propriedades ou relações (Sistema 09, critério de aceite).

## 16.5 Atomicidade e idempotência

A conclusão de transferências segue o Sistema 09, §18: conclusão atômica e idempotência. Uma individualização repetida pela mesma chave devolve o mesmo titular. Uma individualização nunca liquida pagamentos nem transfere direitos. Ela apenas identifica quem já detém o direito no mundo simulado.

---

# 17. INTEGRAÇÃO COM EVENTOS E MEMÓRIA HISTÓRICA

## 17.1 Transições são técnicas

Uma mudança de resolução não é acontecimento do mundo. É mudança de representação. Por isso:

- as notificações de transição são eventos técnicos de integração (Sistema 12, §4.4 e §13.12);
- não geram registros históricos da cidade;
- o 11 recebe metadados de granularidade e proveniência para qualificar seus registros e consultas (Sistema 11, §12.5 e CA-18).

Eventos técnicos propostos, registrados como proposta no [Sistema 12, §13.12](12-eventos-e-integracao-entre-sistemas.md):

Todos levam o `TransitionId` da transição que os produziu ([Sistema 12, §13.12](12-eventos-e-integracao-entre-sistemas.md)).

- resolução alterada (célula, domínio, de, para, instante efetivo, motivo);
- individualização concluída (entidade, referência de materialização, distribuição de origem);
- materialização de entidade (entidade, chave de geração, versão do gerador);
- consolidação concluída (entidades adormecidas e entidades retidas por âncora);
- conflito de reconciliação detectado.

## 17.2 Requisitos de memória

1. **Divisão, incorporação ou reorganização territorial:** células e unidades históricas mantêm linhagem. Registros anteriores continuam consultáveis no contexto original.
2. **Conhecimento disponível no momento da decisão:** decisões e avaliações preservadas registram a resolução e as fontes da época, inclusive se o dado era agregado ou individualizado, para investigar o que a autoridade sabia.
3. **Compactação:** entidades e registros referenciados por decisões, obrigações, disputas, investigações ou avaliações históricas são âncoras e não podem ser dissolvidos nem compactados com perda dessa evidência.
4. **Consulta histórica ≠ reconstrução integral:** o 13 não garante reconstruir em 3D nem reexecutar o passado. Uma consulta a um período agregado mostra agregados, indicando a granularidade.

## 17.3 Comandos, Undo e histórico

- O `CommandHistory` reverte comandos do editor e não é história.
- Nem todo comando executado vira acontecimento histórico (Sistema 12, correções recebidas).
- Uma transição de resolução não é comando reversível pelo Undo.
- Promoção e consolidação nunca reescrevem registros históricos.

## 17.4 Consumo de eventos entre resoluções

- Evento detalhado → consumidor agregado: consolida, preservando o significado e explicitando a perda de granularidade.
- Evento agregado → consumidor detalhado: não inventa detalhes. O consumidor trata o evento como agregado ou solicita individualização por gatilho próprio.
- A modalidade de consumo (mesma fronteira, próxima execução elegível ou consolidação periódica) é declarada no contrato correspondente.

---

# 18. PERSISTÊNCIA E SAVE/LOAD

O save deve preservar:

| Item | Motivo |
|---|---|
| Semente do mundo e versões dos geradores | Reprodutibilidade |
| Orçamento de resolução e suas alterações datadas | Mesmo mundo em qualquer máquina |
| Mapa de resolução por célula e domínio, com instante efetivo | Retomada exata |
| Partição de células e versão da correspondência com jurisdições e zonas | Conservação e consultas |
| Residuais agregados por célula | Representação particionada |
| Entidades detalhadas ativas, retidas e adormecidas, com estados e situação de continuidade | Identidade, conservação e reativação |
| Vagas de carteira e suas associações, marcadas como conhecidas ou inferidas | Concentração patrimonial sem duplicar titulares |
| Orçamento, tabela de custos nominais e fila de solicitações com prioridade efetiva | Seleção reproduzível após carregar |
| Contadores de identificadores, inclusive dos novos tipos | Alocação global determinística (seção 9.1.1) |
| Registros de materialização | Proveniência e idempotência |
| Estados de histerese e permanência mínima | Evitar oscilação após carregar |
| Gatilhos pendentes para a próxima fronteira | Não perder nem duplicar transições |
| Registro recente de transições | Diagnóstico; retenção limitada por política |
| Estados de fluxos aleatórios não deriváveis | Determinismo |

Regras:

- Salvar somente em fronteira consolidada ou em estado de retomada equivalente (matriz, seção 6.7). Nenhuma transição é persistida pela metade.
- Carregar não regenera entidades persistidas e não reexecuta transições concluídas.
- Um save de versão anterior mantém as entidades geradas pela versão anterior. Migração de esquema não reexecuta geradores.
- O carregamento não altera o mapa de resolução. Câmera, perfil e máquina de quem carrega não influem.
- O teste de independência do ADR 0003 (save byte-idêntico) se estende ao mapa de resolução e aos registros de materialização.

---

# 19. DESEMPENHO E ESCALABILIDADE

## 19.1 Princípios

- O agregado permite que regiões inteiras funcionem sem agentes individuais.
- O custo deve crescer com o detalhe ativo, não com a população demográfica.
- O detalhe é limitado pelo orçamento de resolução, nunca reduzido silenciosamente.
- Simulação, persistência e renderização são separadas.
- Nenhuma dependência da posição da câmera.
- A redução de frequência ou resolução não pode comprometer silenciosamente a coerência dos resultados.

## 19.2 Técnicas admitidas, sujeitas a medição

- Atualização agregada por célula.
- Processamento orientado a eventos quando apropriado.
- Atualização seletiva dos indicadores afetados.
- Frequências distintas por domínio e por resolução.
- Processamento em lotes e dados compactos para entidades numerosas (ADR 0003, §2 e pendências).
- Entidades retidas com processamento mínimo; entidades adormecidas fora dos caminhos de processamento.
- Transições distribuídas entre fronteiras quando o orçamento de uma fronteira for excedido, em ordem determinística.

## 19.3 Medições necessárias

Com os benchmarks do Core (ADR 0003, §5):

- custo por passo em função de entidades ativas, por domínio;
- custo de uma promoção e de uma consolidação por tamanho de célula;
- custo de verificação de invariantes;
- crescimento do save em partidas longas, com entidades adormecidas persistidas (base para decidir a Q-05);
- custo nominal por tipo de entidade, para compor a tabela versionada (seção 3.12);
- regiões com várias unidades administrativas e resoluções diferentes;
- picos de transições numa mesma fronteira (por exemplo, durante desastre).

Nenhum número de capacidade (agentes por cidade, células detalhadas simultâneas), de custo nominal, de orçamento padrão, de reserva obrigatória ou de limite por fronteira é fixado antes dessas medições. Os valores resultantes são registrados em ADR próprio antes de a Fase 3 adotar um orçamento padrão. A cena do quarteirão da Fase 2 mede a apresentação; os valores da simulação vêm dos benchmarks do Core (ADR 0003, §5).

---

# 20. OBSERVABILIDADE E DIAGNÓSTICO

## 20.1 Para desenvolvimento e testes

- Mapa de resolução por célula e domínio, com histórico recente de transições.
- Verificador de invariantes executável a qualquer fronteira: total = residual + detalhe por grandeza e célula.
- Rastreamento de uma entidade materializada até sua chave, distribuição e gatilho.
- Comparação de duas execuções (velocidades, câmeras, máquinas) por mapa de resolução, registros de materialização e totais.
- Detecção de oscilação (transições repetidas na mesma célula em pouco tempo).
- Conflitos de reconciliação registrados e consultáveis.

## 20.2 Para o jogador

- Consultas e painéis indicam a granularidade dos dados exibidos (agregado, individualizado, estimado).
- Uma entidade individualizada informa que sua origem é uma distribuição agregada e desde quando é acompanhada.
- Se o jogador puder influenciar o foco (seção 4.7), a interface explica o efeito e o custo no orçamento.
- O mapa de resolução não é exibido como informação do mundo simulado. É informação de representação, opcional.

## 20.3 Métricas

Entidades ativas, retidas e adormecidas por domínio, fila de solicitações, transições por fronteira, custo de transição, conflitos de reconciliação, crescimento do save. Essas métricas não são indicadores urbanos.

---

# 21. SEGURANÇA E INTEGRIDADE

## 21.1 Invariantes

1. Total da célula = residual agregado + Σ peso das relações e entidades na partição detalhada (ativas e retidas), para toda grandeza conservada.
2. Nenhuma entidade ou relação é contada em duas células ou em duas representações; nenhuma quantidade está ao mesmo tempo no detalhe e no residual.
3. Uma mudança de resolução não cria nem remove habitantes, empregos, viagens, imóveis, direitos ou valores.
4. Dados normativos não mudam por mudança de resolução.
5. Entidades com âncora não ficam adormecidas nem são dissolvidas; seus direitos e relações permanecem identificados.
6. Identificadores nunca são reaproveitados.
7. Uma chave de geração corresponde a no máximo uma entidade.
8. Entidades persistidas nunca são regeneradas.
9. Transições são atômicas entre todos os domínios participantes.
10. Transições ocorrem apenas em fronteiras consolidadas.
11. Câmera, perfil, hardware e velocidade não influem em resolução nem em resultados.
12. O 13 não escreve dados de domínio; os domínios publicam seus resultados.
13. Entidades adormecidas não são reativadas como continuação sem fundamento.
14. Identificadores são alocados num estágio único pelo Core, em ordem global independente da execução.
15. Associações entre imóveis e titulares só são afirmadas com dados que as sustentem e, quando inferidas, ficam marcadas.

## 21.2 Validação e falhas

- Toda transição verifica as invariantes antes de publicar.
- Divergência = transição não publicada, conflito registrado.
- Repetição de uma transição já concluída não produz efeito.
- Um domínio indisponível impede as transições que dependem dele, sem bloquear a simulação agregada.

## 21.3 Acesso a informações

- Dados pessoais, financeiros, contratuais (Sistema 09, §16.6) e patrimoniais sensíveis (Sistema 08, §15.4) mantêm suas regras de acesso em qualquer resolução.
- Ferramentas de diagnóstico e registros de materialização não expõem ao jogador dados restritos.
- Indicadores agregados podem ser apresentados sem revelar informações individuais desnecessárias.

---

# 22. CRITÉRIOS DE ACEITAÇÃO

Critérios verificáveis para as fases correspondentes. Não autorizam implementação antecipada.

| # | Critério | Verificação |
|---|---|---|
| CA-01 | A simulação agregada funciona sem nenhuma entidade individual instanciada | Executar N dias de jogo sem entidades detalhadas; indicadores evoluem e o save é válido |
| CA-02 | Câmera e perfil gráfico não alteram resolução nem resultado | Teste 1 do ADR 0003 estendido: saves byte-idênticos, incluindo mapa de resolução e registros de materialização |
| CA-03 | A velocidade não altera resultado | Mesmos comandos nos mesmos instantes em 1x, 3x e 16x: estados, transições e identificadores idênticos nas mesmas fronteiras |
| CA-04 | O hardware não altera resultado | Mesmo save simulado em máquinas diferentes: resultados idênticos; máquina lenta apenas atrasa |
| CA-05 | Promoção conserva totais | Antes e depois da promoção, totais e margens declaradas idênticos por célula |
| CA-06 | O detalhe é subconjunto do total | Em qualquer fronteira: total = residual + detalhe; nenhuma soma dupla nos indicadores |
| CA-07 | Promoção não cria passado | Entidade materializada sem registros históricos anteriores ao instante de materialização; atributos inferidos marcados |
| CA-08 | Consolidação não restaura valores antigos | Promover, simular alterações, consolidar: o agregado reflete as alterações |
| CA-09 | Reativação conforme a informação | Promover, consolidar, promover de novo: entidades retidas voltam com os mesmos identificadores; entidades adormecidas não são reaproveitadas como continuação e as novas são marcadas "materializadas após consolidação" |
| CA-10 | Idempotência | Repetir uma transição concluída ou uma individualização com a mesma chave não cria entidades |
| CA-11 | Independência de ordem | Processar as mesmas transições em ordens de chegada diferentes produz o mesmo resultado |
| CA-12 | Save/load no meio de detalhe | Salvar e carregar com entidades ativas, retidas e adormecidas: nada regenerado, nada duplicado, continuidade idêntica à execução sem salvar |
| CA-13 | Versão nova do gerador não altera saves | Carregar save gerado pela versão V com gerador V+1: entidades persistidas inalteradas |
| CA-14 | Sem viés acumulado | Milhares de ciclos promoção–consolidação: nenhuma distribuição se desloca sistematicamente além da tolerância declarada |
| CA-15 | Individualização de proprietário | Desapropriação em célula agregada identifica titular ou vaga de carteira, conserva a titularidade e a concentração agregadas, persiste e reutiliza a identidade; dois imóveis da mesma vaga levam ao mesmo titular; sem estrutura de carteiras, nenhuma correlação é afirmada |
| CA-16 | Top-N estável | Oscilação de participação em torno do limiar não gera transições alternadas |
| CA-17 | Dados normativos invariantes | Bem protegido e servidão permanecem idênticos após consolidar e promover a área |
| CA-18 | Fluxos de fronteira contados uma vez | Viagens e migração entre área detalhada e agregada: saída = entrada no mesmo período |
| CA-19 | Residente e presente sem soma | Indicadores de exposição e presença não somam as duas populações |
| CA-20 | Mudança administrativa não muda chaves | Assumir ou fundir unidades administrativas não altera chaves de geração nem resolução por si só |
| CA-21 | Promoção temporária encerra | Ocorrência termina: área consolida; reassentados e processos permanecem identificados |
| CA-22 | Cenário hipotético isolado | Comparar alternativas não altera fluxos aleatórios canônicos, mapa de resolução nem entidades persistidas |
| CA-23 | Transição atômica | Falha simulada num domínio durante transição: nenhum domínio publica |
| CA-24 | Sem recursão na mesma fronteira | Uma transição que gera novo gatilho só é avaliada na fronteira seguinte |
| CA-25 | Avanço acelerado preserva transições | Avanço em blocos ou até o próximo evento produz as mesmas transições que a execução normal |
| CA-26 | Orçamento como configuração | Alterar o orçamento por comando produz transições reproduzíveis; não alterá-lo nunca produz transições por desempenho |
| CA-27 | Proveniência consultável | Qualquer entidade materializada informa célula, distribuição, versão, gatilho e instante |
| CA-28 | Memória preservada | Consolidar uma área não apaga registros históricos nem evidências referenciadas por decisões |
| CA-29 | Conflito não corrigido silenciosamente | Divergência entre detalhe e agregado gera conflito registrado e bloqueia a publicação |
| CA-30 | Acesso respeitado | Ferramentas de diagnóstico não expõem dados restritos ao jogador |
| CA-31 | Âncora sem dupla contagem | Consolidar uma célula com entidade retida por contrato: a relação ancorada permanece no detalhe e não aparece no residual |
| CA-32 | Alocação global de identificadores | Duas execuções com domínios preparando em ordens diferentes geram os mesmos identificadores; transição descartada não consome identificadores |
| CA-33 | Recuperação após interrupção | Interromper durante uma transição e carregar o último save: a transição é repetida com o mesmo resultado, sem estado intermediário |
| CA-34 | Sem espera indefinida | Com reserva de progresso e demanda dentro da sua capacidade, solicitação de baixa prioridade sob orçamento saturado por obrigatórias é atendida em número finito de fronteiras; com demanda acima da capacidade, o diagnóstico de garantia suspensa é emitido |
| CA-35 | Unidade transacional mínima | Transição com fluxo para célula vizinha recalcula a interface sem alterar a representação da vizinha |
| CA-36 | Nível regional sem dupla soma | Indicadores regionais derivados das células não se somam às grandezas das células |
| CA-37 | Domicílio sem unidade física | Domicílio vinculado à capacidade agregada não gera unidade física; capacidade não é ultrapassada |
| CA-38 | Capacidade de vaga | Esgotada a capacidade de uma classe, nenhuma vaga é criada; o imóvel segue como participação sem carteira conhecida, com diagnóstico |
| CA-39 | Vaga regional com conservação local | Associar imóveis de duas células à mesma vaga regional: cada célula fecha seu total; a soma das associações não ultrapassa a capacidade da vaga |
| CA-40 | Conversão de vaga | Converter uma vaga em agente: todas as associações passam ao agente na mesma transição, os totais por célula não mudam e a vaga fica encerrada com referência de sucessão |
| CA-41 | Agente sintético distinguível | Converter vaga sem identidade de origem: o agente aparece como sintético, sem nome civil ou biografia inventados; nenhum sistema o trata como pessoa ou empresa conhecida |
| CA-42 | TransitionId próprio | Dois eventos técnicos da mesma transição têm o mesmo `TransitionId`; duas transições do mesmo processo têm `TransitionId` diferentes e podem compartilhar o `CorrelationId` |

---

# 23. EVOLUÇÃO POR FASES

O catálogo prevê o Sistema 13 na Fase 5+ como coordenação multiescala completa. Fases anteriores dependem de agregados e de contratos que precisam existir antes do sistema completo, como já ocorre na proposta de fases do Sistema 11. A tabela é **proposta de compatibilização**, não autorização para antecipar a implementação integral.

| Etapa | Capacidade proposta | Condição |
|---|---|---|
| Fase 1 (Passo 12) | Nenhuma | O Passo 12 permanece focado no aceite da geometria |
| Fase 2 | Nenhuma implementação. Preservar identificadores estáveis e não acoplar população à camada física | Nenhum campo reservado por este documento |
| Fase 3 | Fundamento agregado: população agregada por célula (Demografia); partição de células (Território); invariantes de conservação verificáveis; independência de câmera, perfil e velocidade (testes do ADR 0003); exterior genérico como área de nível 4. Contratos e invariantes mínimos documentados como dependências arquiteturais | Requisito do EA via Sistema de Tempo, Demografia e Economia; o 13 contribui com invariantes e testes |
| Fase 3 (a decidir) | Individualização pontual com contrato, chave, vagas de carteira, registro de materialização e conservação | **A decidir:** não aprovada nem recusada. Depende da revisão do Sistema 09. Se o 09 precisar da capacidade na Fase 3, a antecipação é proposta para aprovação; se não precisar, a capacidade permanece na Fase 5 |
| Fase 3.5 | Unidades administrativas identificadas no recorte; células independentes das jurisdições; fluxos de fronteira contados uma vez; vizinhança como origem e destino agregados | Sem ampliar o aceite do EA |
| Fase 3+ | Promoção temporária em ocorrências (Sistema 10); processamento agregado em blocos com equivalência demonstrada | Depende do Sistema de Tempo |
| Fase 5 | Domicílios, famílias e residentes por promoção de área; retenção e reativação conforme a informação; consolidação; renda por residente sem dupla soma; entidades adormecidas persistidas | Atualização gratuita pós-lançamento |
| Fase 5+ | Coordenação multiescala completa; agentes comportamentais seletivos; vizinhas autônomas agregadas; política de dissolução, se adotada | Conforme medições |
| Pós-EA | Relações sociais complexas e maior profundidade individual, conforme evolução do produto | — |

**Escopo do Early Access.** O EA usa uma cidade com administração direta, conexões externas genéricas e simulação agregada. Do Sistema 13, o EA precisa apenas do fundamento agregado e das invariantes da Fase 3. A individualização pontual depende da decisão pendente sobre o Sistema 09. Promoção de área, agentes comportamentais e vizinhas autônomas não são requisitos do EA nem da 1.0.

A Fase 5 não significa transformar toda a população em agentes individuais. O modelo agregado continua sendo o fundamento permanente.

---

# 24. QUESTÕES ARQUITETURAIS EM ABERTO

Classificação: **P** — produto; **A** — arquitetura; **T** — técnica; **C** — calibração e medição.

| Nº | Questão | Classe | Fase | Justificativa |
|---:|---|:---:|---|---|
| Q-01 | ~~Nome do sistema e do arquivo~~ — **decidido:** "Simulação multiescala", arquivo `13-simulacao-multiescala.md` | P | Encerrada | Mantém o catálogo e as referências existentes |
| Q-02 | A individualização pontual será antecipada para a Fase 3? | P | 3 | **A decidir** após a revisão do Sistema 09. Os contratos mínimos já ficam documentados como dependências; o sistema completo permanece em 5+ |
| Q-03 | O orçamento de resolução como configuração do mundo será aprovado como interpretação do ADR 0003? | A | 3 | Única forma compatível com save byte-idêntico entre perfis e máquinas |
| Q-04 | Detalhar ou assumir uma área só agregada gera lotes e edifícios? Por qual processo e com que dados? | P | 3.5 / 5+ | Define o que o jogador vê ao assumir uma vizinha; exige geração territorial pelos sistemas 02, 03 e 01 |
| Q-05 | Entidades adormecidas serão persistidas sempre ou dissolvidas com registro? | A / C | 5+ | Persistidas até a Fase 5 (decisão de planejamento); a política definitiva depende de medição de memória, desempenho e impacto histórico |
| Q-06 | Qual modelo temporal será adotado (seção 10.3)? | P / A | 3 | Pertence ao Core; define cadências mínimas e custo das áreas agregadas |
| Q-07 | Quem define a partição em células, com qual unidade mínima e se as células respeitam limites administrativos? | A | 3 | A matriz deixa "Território e 13", unidade pendente (questão 28) |
| Q-08 | O jogador poderá influenciar o foco de resolução? Em que forma? | P | 5 | O texto anterior do 13 admite a intervenção; precisa de desenho de experiência |
| Q-09 | Qual será a composição definitiva da chave de geração após validação no Core? | T | 3 a decidir / 5 | Depende do mecanismo comum de derivação (Anexo A, S-03) |
| Q-10 | Qual algoritmo de arredondamento e de ajuste de distribuições conjuntas será usado sem viés? | T | 5 | Afeta conservação e o critério CA-14 |
| Q-11 | Qual é o critério operacional definitivo para criação, retenção e adormecimento de agentes individuais? | A | 5 | A diretriz da seção 5.3 precisa virar regras por domínio |
| Q-12 | Quais grandezas cada domínio declara como conservadas e com qual tolerância? | A | 3 | Sem essa declaração, as invariantes não são verificáveis |
| Q-13 | Qual domínio é a fonte autoritativa em cada conflito entre detalhe e agregado? | A | 5 | A reconciliação precisa de dono declarado por grandeza |
| Q-14 | Quais regras mínimas de processamento o domínio aplica a entidades retidas, e quais atributos ficam "não atualizados"? | A | 5 | A reativação em três níveis (seção 6.6) precisa de regras por domínio |
| Q-15 | Onde fica definido o contrato de transição para evitar dependência circular entre domínios? | A | 3 | Precisa ficar em ponto neutro (Core ou pacote de contratos) |
| Q-16 | Como representar a camada física agregada (estoque construído) de vizinhas e do exterior? | A | 3.5 | Necessário para fluxos, emprego e moradia regionais sem gerar edifícios |
| Q-17 | Como converter zonas de demanda do 04 em células e vice-versa preservando totais? | T | 3 | Correspondência explícita exigida pela seção 15 |
| Q-18 | Qual é a capacidade de agentes e entidades ativas por região? | C | 5 | Depende de medições e do orçamento |
| Q-19 | Quais cadências as áreas agregadas usam e como se demonstra a equivalência? | T / C | 3+ | Requisito de processamento em blocos e de regiões grandes |
| Q-20 | Como limitar transições por fronteira sem gerar atrasos perceptíveis em situações de crise? | T / C | 3+ | Picos de gatilhos em desastres |
| Q-21 | Quais metadados de granularidade o Sistema 11 precisa por registro? | A | 3 | Consultas multiescala indicam limitações (11, CA-18) |
| Q-22 | Os eventos técnicos de transição propostos (seção 17.1) serão contratos do Sistema 12? | A | 5+ | Comunicação de transições sem confundir com acontecimentos |
| Q-23 | Quais entidades e registros serão persistidos em cada nível de resolução? | A | 5 | Herdada da diretriz anterior; detalhada na seção 18 |
| Q-24 | Como versionar e migrar entidades geradas por versões anteriores do algoritmo? | T | 5 | Herdada da diretriz anterior; proposta na seção 9.5 |
| Q-25 | Um agente representativo pode ser usado por algum domínio e com qual peso? | A / C | 5 | A escala populacional não admite fator universal |
| Q-26 | Como garantir que uma decisão preservada registre a resolução e as fontes da época? | A | 3 | Investigação de "o que a autoridade sabia" |
| Q-27 | Os dados regionais do pacote USA e o Sistema 09 fornecerão estrutura de carteiras de titularidade? Em que escopo? | A / P | 3 a decidir / 5 | Sem ela, a concentração patrimonial fica parcial e nenhuma correlação entre imóveis pode ser afirmada (seção 16.2) |
| Q-28 | Quais pesos de classe, taxa de envelhecimento, reserva obrigatória, limite por fronteira e custos nominais serão usados? | C | 3 | Política da seção 4.9; valores só por benchmark, registrados em ADR |
| Q-29 | Qual será a regra de repartição de cada grandeza quando uma célula for dividida? | A | 3.5 | Requisito da seção 3.3; a linhagem sozinha não garante a reconciliação |
| Q-30 | Qual mecanismo o Core adotará para o estado consolidado com raiz única ou diário de transição? | A / T | 3 | Base do mecanismo de atomicidade (seção 6.3.1); pertence ao Core |

---

# 25. RISCOS E DEPENDÊNCIAS

## 25.1 Riscos

| Risco | Consequência | Mitigação |
|---|---|---|
| Dupla contagem entre detalhe e agregado | Indicadores inflados, economia incoerente | Representação particionada e verificador de invariantes (CA-06) |
| Resolução dependente de hardware ou câmera | Histórias diferentes por máquina; viola ADR 0003 | Orçamento como configuração; testes byte-idênticos (CA-02, CA-04) |
| Oscilação de resolução | Custo alto, entidades instáveis | Histerese e permanência mínima (CA-16) |
| Viés de arredondamento acumulado | Distribuições derivam ao longo de anos | Algoritmo sem viés e teste de longa duração (CA-14) |
| Passado inventado | Narrativas falsas e perda de confiança no histórico | Proveniência e atributos inferidos marcados (CA-07) |
| Crescimento ilimitado do save | Saves grandes e lentos em partidas longas | Medição e política de dissolução (Q-05) |
| Multiescala própria em cada domínio | Mecanismos incompatíveis | Contrato comum e capacidades mínimas na Fase 3 (Q-02) |
| 13 transformado em dono de dados | Acoplamento e duplicação | Modelo de coordenação (seção 2.3) |
| Geração física implícita ao assumir vizinha | Edifícios que nunca existiram aparecem sem processo | Separação camada física × ocupação (seção 4.4; Q-04) |
| Cadências agregadas não equivalentes | Resultado depende do tamanho do bloco | Equivalência demonstrada antes de usar blocos (seção 10.6) |
| Chave dependente da administração | Conteúdo muda com assunção ou fusão | Chave ancorada em célula (Anexo A, S-01) |

## 25.2 Dependências

| Dependência | Responsável | Necessária para |
|---|---|---|
| `SimulationClock` e `SimulationScheduler` | Core | Fronteiras de consolidação e agendamento das transições |
| Mecanismo comum de derivação de fluxos | Core (ADR proposto) | Chaves de geração e determinismo |
| Partição em células com linhagem | Território | Base agregada e chaves |
| População agregada e coortes | Demografia | Fundamento populacional |
| Domicílios e vínculos | Ocupação Urbana (em aberto) | Promoção de área na Fase 5 |
| Identificação por gatilhos | Sistema 09 | Individualização pontual |
| Contratos de transição em ponto neutro | Core e domínios | Coordenação sem ciclo |
| Eventos técnicos | Sistema 12 | Comunicar transições |
| Metadados de granularidade | Sistema 11 | Consultas multiescala |
| Modelo temporal decidido | Core e produto | Cadências e custos |
| Benchmarks | ADR 0003 | Capacidades e orçamento padrão |

---

# ANEXO A — SUBSTITUIÇÕES TÉCNICAS PROPOSTAS

As substituições abaixo seguem o critério de rastreabilidade: decisão original, motivo, nova proposta, efeitos e forma de descontinuação. Nenhuma é aprovada por este documento. Alterações em outros documentos estão listadas como recomendação e não foram aplicadas.

## S-01 — Chave de geração ancorada em célula estável

| Item | Conteúdo |
|---|---|
| Decisão original | `WorldSeed + AdministrativeUnitId + ZoneId + GenerationVersion + HouseholdSequence` (diretriz anterior deste sistema; repetida na solicitação de elaboração) |
| Problema | A unidade administrativa muda por assunção, fusão, divisão ou anexação; "zona" é ambíguo no projeto (uso do solo, demanda, agregação) |
| Nova proposta | `WorldSeed + CellId + domínio e tipo + versão do gerador + sequência ou referência estável` (seção 9.2); unidade administrativa como contexto da proveniência |
| Benefícios | Conteúdo gerado estável sob mudanças administrativas; alinhado ao Sistema 10, §20.8, que já exclui `CityId` |
| Custos | Exige partição em células com linhagem (Q-07) |
| Afetados | Sistemas 09 e 10; arquitetura territorial; matriz |
| Descontinuação | A composição anterior fica registrada aqui e no registro de versões; não deve ser usada em implementação |

## S-02 — Orçamento computacional como configuração do mundo

| Item | Conteúdo |
|---|---|
| Decisão original | "Orçamento computacional" (diretriz anterior) e "a capacidade de processamento informa o planejamento das escalas" (arquitetura territorial, §7) como fatores de resolução, sem definição |
| Problema | Se interpretado como medida do hardware, contraria o ADR 0003 (resultado idêntico em qualquer perfil) e o Modelo de Produto §16.7 |
| Nova proposta | Orçamento de resolução persistido no save, alterável só por comando; máquina lenta atrasa, não reduz detalhe (seção 4.6) |
| Benefícios | Determinismo entre máquinas; saves portáveis |
| Custos | Máquinas modestas podem rodar mais devagar em mundos com orçamento alto; exige orçamento padrão calibrado por benchmark |
| Afetados | Arquitetura territorial §7 e §10; ADR 0003 (esclarecimento, não substituição) |
| Descontinuação | Recomendada a correção da frase da referência territorial na consolidação |

## S-03 — Derivação comum de fluxos determinísticos (ADR proposto)

| Item | Conteúdo |
|---|---|
| Situação atual | Três composições independentes: Sistema 03 (sugestão de layout), Sistema 10 (eventos), Sistema 13 (geração); nenhum gerador no Core |
| Problema | Sem mecanismo comum, cada domínio pode combinar componentes de forma diferente, com colisões e dependência de ordem |
| Nova proposta | Um ADR que defina, no Core, a derivação de fluxos por componentes nomeados e combinação estável, com fluxos independentes por processo |
| Afetados | Core; Sistemas 03, 10 e 13; matriz (linha "Determinismo e geração") |

## S-04 — Recomendações de consolidação em outros documentos

| Documento | Recomendação | Situação |
|---|---|---|
| `00-visao-geral.md` | Nome do sistema; status de proposta; dependência da individualização pontual | Aplicada na revisão coordenada |
| Arquitetura territorial §7 e §10 | Aplicar S-02; responsabilidades das células | Aplicada na revisão coordenada |
| Matriz de propriedade | Proprietário da célula; linhas para mapa de resolução, registro de materialização e orçamento | Aplicada na revisão coordenada |
| Sistema 11 §7 e §12 | Contrato temporal comum; proveniência como origem; continuidade indeterminada | Aplicada na revisão coordenada |
| Sistema 12 §5.3, §8.3, §13.12, §15.7 | Contrato temporal; exceção da transição coordenada; eventos técnicos | Aplicada na revisão coordenada |
| Sistema 09 §15.12 | Desempate estável e histerese no gatilho top-N; identidade não dissolvida enquanto houver direitos; estrutura de carteiras (Q-27) | **Adiada** para a revisão do 09 |
| Sistema 10 §20.8 | Harmonizar a chave de eventos com S-03 | **Adiada** para a revisão do 10 |

## S-05 — Reativação conforme a informação disponível

| Item | Conteúdo |
|---|---|
| Decisão original | "Se a área for promovida novamente, entidades preservadas poderão ser reativadas com os mesmos IDs e histórico" (diretriz anterior); "o domínio decide deterministicamente se a família está entre os que saíram" (primeira versão desta proposta) |
| Problema | Sem informação individual sobre o período agregado, escolher quais entidades permaneceram fabrica continuidade e pode introduzir viés sistemático. Determinismo não é ausência de viés |
| Nova proposta | Três níveis: continuidade conhecida (entidades retidas por âncora); inferência de distribuição (sem identidade); continuidade indeterminável (entidades adormecidas não são reativadas como continuação) — seção 6.6 |
| Benefícios | Nenhuma biografia, contrato ou direito inventado; sem viés por regra estável de escolha |
| Custos | Uma área repromovida recebe entidades novas onde não havia âncoras; a continuidade individual depende das âncoras |
| Descontinuação | A regra anterior fica registrada aqui e não deve ser usada em implementação |

---

# PRINCÍPIO FINAL

> O Urbanworks não precisa simular cada pessoa para ser coerente. Precisa garantir que toda pessoa, todo emprego, toda viagem e todo direito estejam contados exatamente uma vez, na representação adequada, pelo tempo necessário. O agregado sustenta o mundo; o detalhe aparece quando há uma razão; a identidade sobrevive às mudanças de escala; e nenhuma câmera, máquina ou velocidade muda a história da cidade.
