# Urbanworks — Visão geral dos sistemas urbanos

> Unity · 13/12/2026. O catálogo indica maturidade documental. O laboratório ainda não implementa os sistemas completos. Ver [estado do código](../01-estrutura-do-projeto.md) e [sequência de execução](../plano-operacional-de-desenvolvimento.md).

> **Papel deste documento:** índice, bússola e referência conceitual para a evolução dos sistemas urbanos. É **visão
> de produto**, não decisão técnica: documentar uma possibilidade aqui **não aprova a sua implementação**. Decisões
> técnicas ficam no [Plano Estratégico](../00-plano-estrategico.md) e nos [ADRs](../decisoes/); decisões de produto,
> no [Modelo de Produto](../02-modelo-de-produto.md). Em conflito, valem esses documentos.

**Referência transversal.** A [matriz de propriedade de dados](../referencias/matriz-de-propriedade-de-dados.md) distingue os sistemas responsáveis pelos dados dos domínios transversais, entre eles Governança. A Central de Decisões reúne pendências de cada autoridade.

**Princípio central:** o Urbanworks é um simulador de cidade que nasce, funciona, envelhece, enfrenta crises, se
transforma e preserva a memória de sua evolução. Terrenos, construções, infraestrutura, atividades econômicas,
sociedade e instituições têm ciclos de vida e responsabilidades diferentes, e toda intervenção pode ter consequências
em várias escalas.

**Capacidade transversal.** A visão de [Arquitetura territorial e integração regional](../referencias/arquitetura-territorial-e-integracao-regional.md)
orienta os sistemas 04, 05, 06, 07, 09, 12 e 13 a partir da Fase 3. O catálogo mantém 13 sistemas.

> **Regra arquitetural obrigatória.** Nenhum sistema deve presumir que unidade administrativa = cidade = tile = administração única. A simulação é determinada pela configuração territorial, nunca pela câmera.

## 1. Definições fundamentais

| Conceito | Definição | Modelo conceitual inicial |
|---|---|---|
| **Lote** | Parcela fundiária identificada individualmente, com geometria, regras de ocupação e histórico de transformações | `Lot`: polígono, frentes, área edificável, status. Sem histórico |
| **Construção** | Estrutura implantada sobre um lote, com `BuildingId`, footprint, unidades e ciclo de vida próprio | `Building`. Não acompanha o lote: deslocar um lote construído exige confirmar a demolição ([Ciclo de vida da construção](../especificacoes/ciclo-de-vida-da-construcao.md)) |
| **Unidade** | Subdivisão interna de uma construção: apartamento, sala comercial, loja | `Unit` no `UnitStore`, sem famílias nem estabelecimentos associados |
| **Ocupação** | Quem ou o que usa as unidades e construções. Fase 3: atividades econômicas agregadas. Fase 5: famílias, moradores, renda, aluguel, ocupação individual | Não existe |

**Rua** é entidade de infraestrutura, não um objeto elástico: ver a seção 1.1.

**Regra fundamental:** lote, construção, unidade e ocupação são conceitos diferentes e não se tratam como uma única
entidade.

### 1.1 A rua não é elástica

> **Uma rua é uma entidade de infraestrutura, não um objeto elástico.** Mover uma rua inteira sem mover seus
> cruzamentos é fisicamente impossível. O deslocamento simples de ruas conectadas é bloqueado. Alterações na rede
> exigem operações explícitas: mover o nó do cruzamento, reajustar o traçado, estender a ponta (Fase 2) ou demolir uma
> seção (Fase 2). O sistema nunca deforma ruas vizinhas silenciosamente para acomodar um movimento.

| Situação | Comportamento previsto no editor |
|---|---|
| Rua isolada (sem nós compartilhados) | Pode ser deslocada inteira |
| Rua conectada | Deslocar é recusado: prévia vermelha, nós compartilhados destacados, "Rua conectada. Mova o cruzamento ou edite o traçado." Nada muda |
| Mover o nó do cruzamento | As pontas das ruas ligadas acompanham o nó; o meio de cada rua não estica |
| Reajustar a curva | Muda o traçado local (ponto de controle) |

Estender a rua, demolir uma seção e reconstruir um trecho ficam para a Fase 2.

## 2. Catálogo de sistemas

As fases e prioridades são o planejamento atual, não compromissos: podem mudar conforme dependências, testes e
evolução do produto.

Numeração oficial e definitiva para a organização atual: um número não é reaproveitado nem renumerado sem decisão
explícita.

| Nº | Sistema | O que cobre | Fase | Prioridade | Documento | Referências hoje |
|---|---|---|---|---|---|---|
| 01 | Ciclo de vida das construções | Construir, envelhecer, manter, reformar, demolir e reconstruir; reconstrução é entidade nova | 2 | Alta | **[documento mestre](01-ciclo-de-vida-das-construcoes.md)** | [Ciclo de vida da construção](../especificacoes/ciclo-de-vida-da-construcao.md) |
| 02 | Gestão fundiária e parcelas | Identidade da parcela separada da geometria; desmembramento, remembramento, reparcelamento | 2 | Alta | [proposta em revisão](02-gestao-fundiaria-e-parcelas.md) | [Reconfiguração fundiária](../especificacoes/reconfiguracao-fundiaria.md) |
| 03 | Lot Layout e implantação | Como o lote é ocupado: footprints, pátios, estacionamentos e jardins; sugestão com variação | 2 | Alta | [proposta em revisão](03-lot-layout-e-implantacao.md) | [Ocupação de lotes](../especificacoes/ocupacao-de-lotes.md) |
| 04 | Mobilidade e Transporte | Rede viária, cruzamentos e movimentos, modalidades (a pé, bicicleta, coletivo, carro, carga), demanda, tráfego agregado, transporte coletivo e acessibilidade, estacionamento e políticas | 2–5 | Alta | **[documento mestre](04-mobilidade-e-transporte.md)** | [Mobilidade e trânsito](../referencias/mobilidade-e-transito.md) |
| 05 | Obras e licenciamento | Construção como processo no tempo: projeto, licença, canteiro, conclusão | 3 | Média | **[documento mestre](05-obras-e-licenciamento.md)** | — |
| 06 | Infraestrutura e serviços urbanos | Redes (água, esgoto, drenagem, energia, resíduos) e serviços com área atendida; governança e prestação de serviço separadas | 3 | Alta | **[documento mestre](06-infraestrutura-e-servicos-urbanos.md)** | [Plano, Fase 3](../00-plano-estrategico.md); [referência dos EUA](../referencias/usa-regional-reference.md) |
| 07 | Impacto de vizinhança | Efeitos de uma construção ou atividade no entorno: tráfego, ruído, sombra, valor do solo | 3 | Média | **[documento mestre](07-impacto-de-vizinhanca.md)** | [Arquitetura territorial](../referencias/arquitetura-territorial-e-integracao-regional.md) |
| 08 | Patrimônio e preservação | Proteção de edifícios, conjuntos e áreas; restrições de demolição e volumetria vindas do pacote regional | 3+ | Média | [proposta em revisão](08-patrimonio-e-preservacao.md) | [Reconfiguração fundiária](../especificacoes/reconfiguracao-fundiaria.md), seção 5 |
| 09 | Propriedade e agentes urbanos | Proprietários, incorporadores, inquilinos e o poder público como agentes com interesses | 3–5 | Baixa | [proposta em revisão](09-propriedade-e-agentes-urbanos.md) | [Reconfiguração fundiária](../especificacoes/reconfiguracao-fundiaria.md), seções 5 e 7 |
| 10 | Riscos, desastres e recuperação | Inundação, incêndio, deslizamento, terremoto; dano, resposta e reconstrução | 3+ | Baixa | [proposta em revisão](10-riscos-desastres-e-recuperacao.md) | — |
| 11 | Histórico e memória urbana | O que passou por cada lote e bairro ("casa 1970–2026, demolida"), consultável e auditável | 5 | Média | [proposta em revisão](11-historico-e-memoria-urbana.md) | [Ciclo de vida da construção](../especificacoes/ciclo-de-vida-da-construcao.md), regra 5 |
| 12 | Eventos e integração entre sistemas | Como um acontecimento num sistema chega aos outros sem acoplamento direto | 5+ | Baixa | [proposta em revisão](12-eventos-e-integracao-entre-sistemas.md) | [Mobilidade e trânsito](../referencias/mobilidade-e-transito.md), seção 15 |
| 13 | Simulação multiescala | Lote, quarteirão, bairro e cidade em níveis de detalhe diferentes, coerentes entre si | 5+ | Baixa | [proposta em revisão](13-simulacao-multiescala.md) | [ADR 0003](../decisoes/0003-desempenho-e-escalabilidade.md) |

**Sistema 13 em proposta.** A [representação multiescala da população](13-simulacao-multiescala.md#representação-multiescala-da-população) inclui indicadores regionais, população agregada por célula, domicílios, famílias e agentes individuais seletivos, com transições determinísticas entre resoluções.
Administração e resolução computacional são dimensões independentes. A resolução depende de importância operacional, densidade, complexidade, disponibilidade de dados e do orçamento de resolução do mundo (configuração persistida, nunca medida do hardware), e nunca da câmera.

**Dependência pendente — individualização pontual na Fase 3.** A antecipação da individualização pontual do Sistema 13 para a Fase 3 depende da revisão do [Sistema 09](09-propriedade-e-agentes-urbanos.md), que prevê identificação persistente por gatilhos nessa fase. Enquanto o 09 não for revisado, os contratos e invariantes mínimos do 13 ficam documentados como dependências arquiteturais da Fase 3, e a individualização pontual fica **a decidir**: não aprovada nem recusada. Resultados possíveis da revisão: o 09 precisa da capacidade na Fase 3 (a antecipação é proposta para aprovação) ou não precisa (a capacidade permanece na Fase 5). O catálogo mantém o Sistema 13 na Fase 5+ em qualquer caso.

## 3. Documentação incremental

- **Documento mestre** existe para os **Sistemas 01, 04, 05, 06 e 07**. Os Sistemas 02, 03, 08, 09, 10, 11, 12 e 13 são propostas completas em revisão: não são documentos mestres aprovados nem autorizam implementação. As capacidades preliminares que 11, 12 e 13 descrevem para fases anteriores às do catálogo são propostas e não alteram a coluna Fase.
- Cada um deve ser revisto quando sua fase estiver próxima, a partir de:
  - a implementação existente;
  - as decisões já aprovadas e os ADRs;
  - as dependências reais entre sistemas;
  - os requisitos da fase.
- O [Sistema 01](01-ciclo-de-vida-das-construcoes.md) consolida as regras físicas das construções. A especificação complementar mantém os detalhes do editor do Editor de precisão.
- As **especificações** (`../especificacoes/`) e **referências** (`../referencias/`) citadas acima são material de
  partida, não o documento mestre do sistema.

## 4. Limites do editor inicial

O editor inicial deverá permitir seleção, edição, prévia, encaixes, confirmação e desfazer. Para lotes construídos vale a regra aprovada:
deslocar exige confirmar a demolição, o lote fica vazio e reconstruir cria uma entidade nova.

Ficam fora do editor inicial:
- envelhecimento, manutenção, reforma e retrofit;
- mudança de uso;
- patrimônio;
- obras e licenciamento;
- propriedade;
- ocupação individual e realocação;
- histórico urbano persistente;
- eventos urbanos complexos;
- riscos e desastres;
- economia ou consequências políticas adicionais.
