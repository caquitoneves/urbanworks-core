# Urbanworks — Arquitetura territorial e integração regional

> **Papel do documento** — visão de uma capacidade transversal para a Fase 3 em diante. Orienta os sistemas
> 04, 05, 06, 07, 09, 12 e 13 do [catálogo de sistemas](../sistemas/00-visao-geral.md).
> O [Modelo de Produto](../02-modelo-de-produto.md) define o escopo comercial. O [Plano Estratégico](../00-plano-estrategico.md)
> e os [ADRs](../decisoes/README.md) regem as decisões técnicas. Esta referência registra possibilidades para estudo.

**O território é contínuo, a administração é distribuída e a simulação tem diferentes níveis de detalhe.**

Imagine uma cidade que recebe trabalhadores de uma unidade vizinha e água de uma estação situada do outro lado
da divisa. O jogador pode operar a rede local, negociar o abastecimento e observar o fluxo de passageiros sem
governar a área de origem. No Early Access (EA), uma conexão externa genérica pode representar o tráfego que
entra e sai. A evolução futura permite investigar o que acontece do outro lado da fronteira.

## 1. Cinco camadas independentes

| Camada | O que representa | Exemplos |
|---|---|---|
| Mundo geográfico | Base física e dados de origem | Globo, relevo, rios, costa e dados de elevação |
| Territórios administrativos | Jurisdições e limites, inclusive sobrepostos | Cidade incorporada, condado, distrito |
| Estrutura urbana | Como o território é ocupado | Centros urbanos, bairros, indústria, áreas rurais |
| Administração e governança | Quem decide, financia e executa | Governo local, orçamento, autoridade regional, delegação |
| Simulação multiescala | Como se representa o estado de cada área | Lotes detalhados, empregos agregados, comércio externo |

Uma unidade pode conter vários centros urbanos. Uma região metropolitana pode abranger várias unidades. Um bloco
de terreno pode atravessar duas delas. Fechar uma quadra ou unir manchas urbanas preserva as jurisdições existentes.

## 2. Vocabulário e competências regionais

- **Território** é a extensão geográfica considerada na partida.
- **Unidade administrativa** tem identidade, governo, competências e jurisdição. O perfil regional fornece o termo
  aplicável, como *city*, *county*, *township* ou município. O cenário também pode incluir áreas não incorporadas.
- **Autoridade regional** coordena competências específicas entre unidades, como transporte metropolitano.
  Sua área de atuação pode abranger apenas parte de cada jurisdição.

Na estratégia US-First, o [ADR 0004](../decisoes/0004-pacote-usa.md) orienta o pacote ativo. Os dados regionais
definem tipos, atribuições, limites aplicáveis, relações entre governos, autonomia e condições de delegação.
O Core preserva conceitos genéricos. A [referência dos EUA](usa-regional-reference.md) contextualiza o cenário.

## 3. Quatro modalidades de relação administrativa

| Modalidade | O que muda | O que permanece |
|---|---|---|
| Administração delegada | O jogador recebe poderes delimitados, por exemplo operar o saneamento | Governo local, identidade e autonomia nas demais matérias |
| Assunção administrativa | O jogador passa a controlar diretamente o governo da unidade | Identidade, limites, instituições, propriedades, histórico e compromissos |
| Cooperação regional | Governos pactuam serviços, infraestrutura ou investimentos | Cada governo mantém sua autonomia e responde pelo acordo |
| Fusão ou anexação territorial | Um ato formal altera limites e a estrutura administrativa | O cenário define sucessão, continuidade ou extinção das entidades afetadas |

O jogador pode governar uma unidade, gerir competências delegadas em várias ou exercer um mandato metropolitano
específico. Mudar quem controla o governo preserva a jurisdição. Uma alteração territorial exige procedimento
próprio. Fusão e anexação são possibilidades para a Fase 5 ou posterior, sujeitas a decisão futura.

## 4. Blocos técnicos, limites e expansão

| Conceito | Pergunta que resolve |
|---|---|
| Recorte geográfico | Que parte do mundo foi selecionada no globo? |
| Bloco geográfico (*tile*) | Que dados carregar, processar e exibir? |
| Área disponível para desenvolvimento | Onde o jogador pode construir ou intervir? |
| Limite administrativo | Qual jurisdição abrange este ponto? |
| Área sob controle | Quais poderes o jogador exerce aqui, para qual serviço e por quanto tempo? |
| Célula de agregação | Em que unidade estável as grandezas agregadas são representadas e conservadas? |

**Células de agregação (proposta do [Sistema 13](../sistemas/13-simulacao-multiescala.md), §3.3).** Território é proprietário da partição em células, de sua identidade estável e de sua linhagem (divisão, fusão e substituição). O Sistema 13 é responsável apenas pelo mapa de resolução aplicado a cada célula e domínio. A célula é uma unidade **territorial de representação**: não é bloco técnico, não é limite administrativo, não é zona de uso do solo nem zona de demanda, e mantém correspondência explícita com cada uma dessas partições. Dimensão, unidade mínima e regras de repartição permanecem em aberto.

Os blocos técnicos são invisíveis ao jogador. Uma unidade pode ocupar muitos blocos e um bloco pode conter partes
de várias unidades. Dentro da área habilitada, a expansão respeita propriedade, zoneamento, proteção ambiental e
competências. Ampliar o recorte exige avaliar disponibilidade de dados e condições de jogo. As regras de origem,
projeção e persistência do terreno seguem o [ADR 0002](../decisoes/0002-terreno-real.md).

## 5. Cidades vizinhas

**Crescimento autônomo.** Um governo vizinho poderá investir e reagir à demanda, às condições econômicas e à
infraestrutura compartilhada.

**Simulação agregada.** Empregos, população e produção podem evoluir por zona. Essa resolução comporta decisões
autônomas mesmo quando o jogo dispensa a representação de cada edifício.

**Assunção administrativa.** Quando o cenário permitir, uma transição institucional poderá transferir o controle.
Preservar a identidade da unidade e reconciliar orçamento, serviços, propriedades, histórico e responsabilidades.
Avaliar separadamente se a troca de controle exige mudar a resolução.

## 6. Cinco redes que atravessam divisas

| Rede | Fluxos e relações | Questão de projeto |
|---|---|---|
| Mobilidade | Rodovias, ferrovias, linhas coletivas, passageiros e cargas | Onde começa e termina uma viagem entre jurisdições? |
| Infraestrutura | Água, esgoto, energia, drenagem e resíduos | Quem fornece o serviço e qual trecho limita a capacidade? |
| Economia | Empregos, produção, comércio e consumo | Onde ocorre a atividade e a quem cabe a receita? |
| Sociedade | Migração, deslocamento e acesso a serviços | Que comunidades dependem de um serviço em outra unidade? |
| Governança | Acordos, competências, investimentos e conflitos | Quem autoriza a obra, assume o custo e responde pela manutenção? |

Uma obra que atravessa uma divisa liga [mobilidade](../sistemas/04-mobilidade-e-transporte.md) e
[infraestrutura](../sistemas/06-infraestrutura-e-servicos-urbanos.md) a questões de
[licenciamento](../sistemas/05-obras-e-licenciamento.md), [impacto de vizinhança](../sistemas/07-impacto-de-vizinhanca.md) e [propriedade](../sistemas/09-propriedade-e-agentes-urbanos.md).
Uma interdição pode repercutir em várias unidades. O estudo de [eventos](../sistemas/12-eventos-e-integracao-entre-sistemas.md)
e de [simulação multiescala](../sistemas/13-simulacao-multiescala.md) deverá considerar como comunicar o efeito
e contabilizar cada fluxo uma única vez.

## 7. Resolução da simulação

| Resolução | Estado representado | Uso possível |
|---|---|---|
| Detalhada | Lotes, edifícios, unidades e redes locais | Área de intervenção direta |
| Intermediária | Zonas, população, empregos e fluxos agregados | Vizinha com forte relação operacional |
| Macroscópica | Produção, comércio, migração e fluxos externos | Região distante ou exterior ao recorte |

A configuração territorial orienta a resolução conforme a importância operacional e as necessidades dos sistemas.
O limite de detalhe simultâneo é o **orçamento de resolução do mundo**: configuração persistida no save, expressa em
custo nominal versionado e alterável só por ação explícita. Ele não é medido na máquina do jogador: um computador
mais lento faz a simulação avançar mais devagar, sem reduzir o detalhe. Os valores dependem dos benchmarks do Core
([Sistema 13](../sistemas/13-simulacao-multiescala.md), §4.6 e §19.3). Mover a câmera, mudar o zoom ou reduzir a qualidade
gráfica preserva o estado e os resultados da partida, conforme o [ADR 0003](../decisoes/0003-desempenho-e-escalabilidade.md).

**Mudança de resolução.** Antes de implementar a passagem entre níveis, definir quais dados persistem, quais podem
ser agregados e como gerar e reconciliar os detalhes que faltam. Uma área com empregos agregados, ao ganhar
estabelecimentos detalhados, deve distribuir os empregos já contabilizados. Somar ambas as representações duplicaria
a oferta. Conferir população, empregos, fluxos, saldos e compromissos nas duas direções. A agregação pode perder
detalhes e a reconstrução exata depende dos dados preservados.

**Escala populacional.** Calibrar o peso dos agentes representativos por região, densidade e modelo. Uma proporção
fixa universal distorceria a comparação entre territórios distintos.

## 8. Vocabulário técnico proposto

Os nomes abaixo organizam a discussão futura. Classes, APIs e formatos de persistência ficam em aberto.

| Conceito | Responsabilidade em estudo |
|---|---|
| `TerritoryModel` | Organização territorial e relações entre as camadas |
| `AdministrativeUnit` | Identidade, jurisdição e competências da unidade |
| `UrbanCenter` | Núcleo de ocupação dentro do território |
| `GeographicTile` | Bloco técnico de processamento geográfico |
| `AggregationCell` | Célula territorial de agregação: identidade estável e linhagem (Território) |
| `SimulationRegion` | Área e resolução de cálculo; o mapa de resolução por célula e domínio pertence ao Sistema 13 |
| `Government` | Governo e instituições em exercício |
| `AdministrativeArrangement` | Controle direto, autonomia, delegação ou cooperação |
| `RegionalConnection` | Ligação física ou funcional entre áreas |
| `RegionalRelationship` | Relação econômica, social ou institucional |

## 9. Decisões abertas para a Fase 3 em diante

| Questão | Hipótese a avaliar |
|---|---|
| Qual é o papel inicial do jogador? | Preservar a progressão de fundador a governante e avaliar cenários regionais futuros com papéis diferentes. |
| Como substituir uma gestão delegada? | Aplicar competências, custos e procedimentos do cenário. |
| Como assumir outra unidade? | Exigir autorização institucional e continuidade de serviços, orçamento e obrigações. |
| Uma vizinha pode recusar um acordo? | Permitir recusa conforme interesses e autonomia. |
| Como tratar um bloco dividido entre jurisdições? | Consultar a competência de cada área independentemente da divisão técnica. |
| Como ampliar o território inicial? | Avaliar cobertura geográfica, desempenho e permissões de desenvolvimento. |
| Quando detalhar uma vizinha? | Medir dependência operacional e testar a reconciliação entre escalas. |
| Como definir o território inicial? | Distinguir recorte, área jogável, limites e poderes concedidos. |
| Como cresce uma vizinha? | Combinar autonomia, investimentos regionais, infraestrutura e efeitos das ações do jogador. |
| O que acompanha uma mudança de gestão? | Identificar serviços, contratos, histórico e responsabilidades antes de transferir o controle. |

## 10. Horizonte por fase

| Etapa | Relação com a visão territorial |
|---|---|
| Fase 1 | O editor de precisão foi aprovado. O passo 12 verifica o aceite da geometria. A visão territorial fica fora dessa entrega. |
| Fase 2 | Construção, lotes e organização espacial sobre relevo de teste. |
| Fase 3 | Simulação agregada e primeiras relações econômicas e de mobilidade com o exterior. |
| Fase 3.5 | Globo, recorte real, preparação e persistência do terreno. |
| Fase 3+ | Estudar vizinhas autônomas, redes compartilhadas e relações entre unidades conforme a maturidade da simulação. |
| Fase 5+ | Explorar delegação regional, agentes individuais, transições multiescala e eventuais alterações territoriais. |

A referência acompanha o planejamento a partir da Fase 3. O Sistema 13 mantém a previsão de Fase 5+ no catálogo.

## 11. Recorte do Early Access

A experiência é centrada em **uma cidade, com administração direta de uma unidade**. O jogador escolhe uma área
real no globo. O recorte pode atravessar várias jurisdições. Quando houver dados administrativos adequados, esses
limites podem contextualizar a área escolhida. A elevação do terreno sozinha não identifica divisas. A reprodução
exata delas continua opcional conforme a seção 8 do [Modelo de Produto](../02-modelo-de-produto.md).

Conexões externas genéricas representam entradas e saídas de tráfego. A vizinhança pode aparecer como origem ou
destino externo. Ficam fora da oferta prevista para o EA a administração delegada de várias unidades, a assunção de
governos vizinhos, sua evolução autônoma detalhada e a simulação regional aprofundada de redes, migração e comércio.
A visão preserva o limite de uma cidade jogável previsto na seção 8 do [Plano Estratégico](../00-plano-estrategico.md).

## 12. Cinco princípios da visão

1. **Território contínuo.** A divisão técnica em blocos mantém a continuidade geográfica.
2. **Administração distribuída.** Diferentes governos podem exercer competências distintas sobre uma área.
3. **Simulação adaptativa.** A configuração territorial determina a resolução, independentemente da câmera.
4. **Integração regional.** Fluxos e serviços podem atravessar divisas administrativas.
5. **Evolução institucional.** Acordos, autonomia e formas de gestão podem mudar ao longo da história da cidade.
