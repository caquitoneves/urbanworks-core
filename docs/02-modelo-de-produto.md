# Urbanworks — Modelo de Produto v1.7

> **Papel deste documento:** visão, experiência, pilares, escopo de lançamento, estratégia de Early Access, evolução contínua e questões de produto em aberto. É a fonte das decisões **de produto**.
>
> **Direção superior de identidade:** [Visão do Jogo](produto/visao-do-jogo.md), que define a identidade e a coerência central do simulador. Este Modelo de Produto traduz essa visão em experiência, escopo e estratégia de lançamento.
>
> **Documentos irmãos:** [00-plano-estrategico.md](00-plano-estrategico.md) (decisões técnicas, fases, critérios de aceite), [01-estrutura-do-projeto.md](01-estrutura-do-projeto.md) (organização do código) e [decisoes/](decisoes/) (ADRs).
>
> **Regra:** decisões técnicas e arquiteturais são formalizadas no Plano Estratégico e nos ADRs. Este documento não altera nenhuma delas em silêncio.
>
> **Data:** dezembro de 2026.

### Changelog
- **v1.2:** globo global e terreno real como requisito da v1; economia agregada obrigatória e economia por morador pós-lançamento; evolução contínua.
- **v1.3:** lançamento em **Early Access**, com marco de entrada, projeção interna de calendário e critérios verificáveis para a Fase 6; Fase 5 como atualização **gratuita**; Plano Estratégico e ADR 0002 já atualizados para refletir o globo na v1. Identidade visual, verificação de nome e posicionamento interno passaram a morar aqui.
- **v1.4 (11/12/2026):**
  1. **Mudança de escopo registrada:** a Fase 4 (garagens) saiu do escopo mínimo de entrada no Early Access, onde estava na v1.2, e passou para o período de desenvolvimento do próprio EA (seção 12.3). Não foi cancelada.
  2. **Fase 4 ampliada:** de "garagem subterrânea" para **soluções de estacionamento escolhidas pelo jogador**: subterrânea, lateral, integrada e independente (seção 6.4).
  3. **Fase 3.5 inegociável:** se atrasar, o Early Access é adiado. O lançamento não sai sem globo, sem seleção geográfica ou com terreno só procedural (seção 12.2).
  4. **Revisão pública a cada 12 meses** dos critérios de saída do EA (seção 12.6).
  5. **Estratégia de compatibilidade "B + adaptativa":** prioridade para computadores modestos e intermediários, três perfis de qualidade, 30 FPS como mínimo e 60 FPS como objetivo preferencial, simulação otimizada desde a arquitetura (seção 16).
  6. **Critérios de desempenho da Fase 6 verificáveis:** hardware de referência documentado antes da validação, condições de teste e métricas definidas (seção 16.5).
- **v1.5 (12/12/2026)** — Governança municipal, participação política gradual, políticas configuráveis na Fase 3 e revisão da base regional.
- **v1.6 (12/12/2026)** — USA-first: o `packs/usa` é a experiência regional do Early Access e o pacote validado nos testes da Fase 1; Brazil vira o primeiro DLC pós-EA (seção 11.2, [ADR 0004](decisoes/0004-pacote-usa.md)). Sistema escolar americano e o ciclo imposto predial ↔ escola ↔ imóvel (seção 11.4). Disponibilidade regional no EA e Global Baseline condicional (seção 12.8). Referência funcional dos EUA em [referencias/usa-regional-reference.md](referencias/usa-regional-reference.md). Intervenções urbanas: reconfiguração fundiária e ciclo de vida da construção (seção 7.8).
- **v1.7 (16/12/2026)** — Direção visual "cidade que envelhece" (seção 15.5), com referência à [Visão do Jogo](produto/visao-do-jogo.md#a-cidade-que-envelhece); o subtítulo passa a 15.6.

---

## 1. Resumo executivo

> **Decisão de produto:** o Urbanworks permite explorar o globo, selecionar uma localização em qualquer região do planeta e gerar um terreno jogável baseado em dados geográficos reais. Mapas curados são complementares, não substitutos dessa capacidade.
>
> **Decisão de lançamento:** o jogo chega primeiro em **Early Access**. O globo, a geração de terreno real e a simulação econômica agregada são obrigatórios já na entrada do EA; se o globo atrasar, o EA espera. As soluções de estacionamento (Fase 4) chegam durante o EA. A economia detalhada por morador e família vem depois do lançamento, como atualização gratuita.
>
> **Decisão de compatibilidade:** o Urbanworks prioriza computadores modestos e intermediários, com qualidade visual que escala conforme o hardware, sem remover sistemas essenciais nos perfis mais baixos.
>
> **Decisão de longo prazo:** o lançamento não encerra o desenvolvimento. O Urbanworks será mantido e evoluído continuamente, com correções, melhorias, otimizações e novas funcionalidades.

**Urbanworks é um simulador de governança municipal com construção e evolução urbana, em 3D para PC e single-player.** O jogador funda uma cidade e, conforme ela cresce, assume responsabilidades de governo.

A experiência combina:

- liberdade de desenho urbano, com ruas curvas, lotes poligonais e edifícios adaptáveis;
- simulação urbana e econômica legível;
- gestão municipal conectada às decisões de construção;
- um globo interativo como porta de entrada para escolher uma localização e gerar um terreno baseado em geografia real;
- mapas curados como seleções, desafios e experiências preparadas;
- regras institucionais e urbanísticas ajustadas ao cenário por pacotes de dados;
- acessibilidade de hardware, com desempenho que se adapta ao computador do jogador;
- evolução contínua após o lançamento, com manutenção e ampliação progressiva do jogo.

O ciclo central é:

**Fundar → construir → observar a economia e ouvir a população → decidir e negociar → aplicar políticas → reavaliar a cidade.**

Uma obra muda a vida de bairros específicos. Os moradores e comerciantes podem reagir de maneiras diferentes, e o jogador acompanha no mapa como essas reações e as decisões públicas transformam o território.

O Urbanworks deve nascer com um núcleo consistente e evoluir ao longo do tempo, sem depender de promessas irreais de conteúdo ou de atualizações em ritmo insustentável.

---

## 2. Visão do produto

### 2.1 Visão

Permitir que jogadores criem cidades com liberdade de desenho e descubram como suas decisões espaciais, econômicas e administrativas transformam a vida urbana.

### 2.2 Proposta de valor

**Desenhe a cidade que imaginar. Entenda a cidade que suas decisões produzem.**

O Urbanworks oferece duas satisfações complementares:

1. **Criativa:** desenhar ruas, quadras, lotes, bairros e edifícios sem ficar limitado a uma grade rígida.
2. **Estratégica:** observar como a cidade responde e decidir como administrar crescimento, serviços, infraestrutura, receitas e despesas.

A experiência começa com a escolha de uma localização real no planeta e a geração de um terreno jogável correspondente. O jogador não precisa construir apenas em mapas previamente preparados pela equipe.

### 2.3 Identidade

Quatro pilares definem a experiência de longo prazo.

- **Construção** dá forma ao território, aos lotes e à infraestrutura.
- **Economia** traduz essas escolhas em empregos, demanda e contas municipais.
- **Sociedade** revela como benefícios e custos se distribuem entre bairros e grupos.
- **Política** permite representar interesses, negociar e decidir sobre mudanças estruturais.

No jogo com eleições, o mandato é temporário. A derrota transfere a prefeitura a um governante autônomo controlado pela IA. A cidade continua a evoluir e o jogador passa à oposição ativa. As ferramentas de influência e as condições de retorno estão descritas na seção 7.

### 2.4 Princípio de diversão

**Consequência e descoberta.** O jogador percebe que uma decisão produziu um resultado, investiga por que isso aconteceu e experimenta uma nova solução.

### 2.5 Princípio de evolução

O Urbanworks é um produto vivo. A primeira versão entrega uma experiência sólida e jogável. Depois dela, o desenvolvimento continua com correções, otimizações, melhorias e ampliação gradual dos sistemas. O jogo não é um produto descartável após o lançamento, mas uma plataforma que pode amadurecer durante anos.

---

## 3. Público e experiência pretendida

### 3.1 Público principal — hipótese de produto

Jogadores de city builders e simuladores de gestão que gostam de:

- criar e personalizar o desenho de cidades;
- observar sistemas urbanos interagindo;
- resolver problemas de crescimento, mobilidade, infraestrutura e orçamento;
- experimentar diferentes estratégias e comparar resultados;
- construir tanto por objetivos próprios quanto por desafios definidos pelo mapa;
- escolher locais reais e transformar seu relevo em uma cidade própria.

Esta definição é uma hipótese inicial. Não representa pesquisa de mercado concluída.

### 3.2 Experiência desejada

O jogador deve sentir que:

- tem liberdade suficiente para expressar uma visão urbana própria;
- pode escolher uma localização real para começar;
- entende as regras essenciais sem consultar documentação externa;
- consegue identificar problemas e suas causas;
- suas decisões têm efeitos observáveis;
- pode aprofundar a gestão sem ser obrigado a microgerenciar cada detalhe;
- pode jogar de forma criativa ou estratégica, sem que uma abordagem invalide a outra;
- o jogo recebe melhorias e continua sendo cuidado depois do lançamento.

### 3.3 O que Urbanworks não pretende ser

- não é um simulador de rotina individual como The Sims;
- não simula cada veículo individualmente como unidade de decisão;
- não é multiplayer;
- não é jogo mobile;
- não é uma simulação de economia nacional ou macroeconomia;
- não terá campanha narrativa na v1;
- não terá editor de mods dentro do jogo na v1;
- não reproduz automaticamente cidades existentes com seus edifícios, ruas e habitantes;
- não promete resolução geográfica idêntica em todos os pontos do planeta.

---

## 4. Princípios de design do produto

### Princípio 1 — Liberdade de desenho urbano
O jogador cria uma malha urbana própria, com ruas curvas, interseções, quadras e lotes em polígonos livres. Os edifícios se adaptam aos lotes, em vez de obrigar o jogador a encaixar tudo numa grade fixa.

**Experiência percebida:** o jogador desenha a cidade, não apenas posiciona peças pré-definidas.

### Princípio 2 — Realismo legível
A cidade parece e funciona de maneira coerente, mas a simulação é compreensível. Indicadores, painéis e ferramentas de investigação ajudam o jogador a entender o que está acontecendo.

**Experiência percebida:** a cidade parece viva, mas seus sistemas não são uma caixa-preta.

### Princípio 3 — Economia conectada à cidade e aos moradores
A economia conecta ocupação, atividade econômica, demanda, crescimento, receitas, despesas e orçamento municipal. No lançamento, os cálculos são agregados, com profundidade suficiente para gerar consequências e decisões relevantes. O desenho preserva a possibilidade de aprofundar depois a economia por morador e família.

**Experiência percebida:** decisões urbanas têm consequências econômicas reconhecíveis.

### Princípio 4 — Administração com profundidade progressiva
A gestão começa com um conjunto essencial de responsabilidades e ganha camadas conforme a cidade se desenvolve. A profundidade é mista: evolução por escala, personalização e delegação (seção 7).

**Experiência percebida:** o jogador administra uma cidade pequena sem a carga de uma metrópole, mas encontra profundidade quando quer avançar.

### Princípio 5 — O planeta como espaço de jogo
O globo interativo é parte central da identidade. A promessa é **selecionar uma localização em qualquer região do planeta e gerar um terreno jogável baseado em geografia real**. Isso não significa reproduzir a cidade existente: o jogador recebe um terreno real para construir a sua própria cidade. Mapas curados continuam existindo como descoberta e conveniência.

**Experiência percebida:** o jogador abre o Urbanworks, vê o planeta, escolhe um lugar que conhece ou quer explorar e começa a construir ali.

### Princípio 6 — Identidade regional
O jogador identifica o perfil de regras em vigor. A localização geográfica determina o terreno e o perfil regional define as competências, os parâmetros e as tipologias disponíveis (seção 11).

**Experiência percebida:** contexto urbano, econômico e arquitetônico influencia a experiência, em vez de ser apenas troca cosmética.

### Princípio 7 — Evolução contínua
O jogo recebe manutenção e melhorias depois do lançamento: correções, estabilidade, desempenho, acessibilidade, melhorias de sistemas e novas funcionalidades quando houver capacidade e justificativa. A evolução não compromete a estabilidade do jogo base nem transforma cada atualização numa reescrita.

**Experiência percebida:** o Urbanworks continua melhorando depois de chegar aos jogadores.

---

## 5. Loop principal de jogo

1. **Planejar:** observar terreno, necessidades e oportunidades.
2. **Construir:** desenhar ruas, lotes, zonas e edifícios.
3. **Desenvolver:** permitir ocupação, atividade econômica e crescimento.
4. **Observar:** acompanhar demanda, ocupação, mobilidade, receitas e despesas.
5. **Investigar:** identificar a origem de problemas e oportunidades.
6. **Governar** — executar ações permitidas e, conforme a intensidade escolhida, negociar propostas estruturais com os grupos e representantes afetados.
7. **Replanejar:** adaptar a cidade às consequências das decisões anteriores.

O loop é contínuo. A gestão não pode ser um conjunto de telas desconectadas da construção, e a construção não pode ser indiferente aos resultados da simulação.

### 5.1 Exemplo de cadeia de consequências

O jogador cria um bairro residencial próximo a uma avenida.

- Novos lotes recebem edifícios.
- A população e a ocupação da região aumentam.
- A atividade econômica cresce.
- O deslocamento pressiona a capacidade viária.
- O crescimento altera a demanda por serviços e infraestrutura.
- A atividade econômica e a ocupação afetam receitas e despesas.
- O jogador investiga o problema e escolhe entre alternativas de planejamento, mobilidade ou gestão.

O exemplo ilustra a experiência pretendida. A disponibilidade de cada sistema depende do escopo da versão.

---

## 6. Os dois eixos de experiência

### 6.1 Eixo criativo — construir
Desenhar ruas e conexões; criar quadras e lotes; trabalhar com polígonos irregulares; definir usos e ocupação do solo; desenvolver edifícios adaptáveis aos lotes; compor bairros e paisagens; adaptar a construção ao terreno natural. A liberdade geométrica é característica central do produto, não ferramenta auxiliar.

### 6.2 Eixo estratégico — administrar
Compreender e influenciar orçamento, receitas, tributos e repasses, despesas e investimentos, crescimento e ocupação, mobilidade e capacidade da infraestrutura, demanda por serviços e equipamentos, condições econômicas. A lista representa domínios possíveis: o lançamento tem um conjunto mínimo obrigatório, e o resto pode ser aprofundado depois.

### 6.3 Integração obrigatória
Os eixos criativo e estratégico conectam os quatro pilares da seção 2.3. As relações abaixo orientam o desenho dos sistemas.

- zoneamento influencia o que pode ser construído e o desenvolvimento urbano;
- tributação se relaciona à atividade econômica e ao orçamento;
- transporte responde à organização espacial e influencia acessibilidade;
- habitação conecta oferta de edifícios, ocupação e demanda;
- relevo influencia construção, acessibilidade e custos urbanos;
- estacionamento influencia ocupação do lote, fluxo viário e custo (seção 6.4).

### 6.4 Estacionamento como decisão urbanística (Fase 4)
A Fase 4 não é um sistema limitado à garagem subterrânea convencional. O objetivo é o jogador **escolher como e onde** implantar soluções de estacionamento na cidade.

Modalidades previstas:

| Modalidade | Descrição |
|---|---|
| **Subterrânea** | Abaixo do próprio edifício. |
| **Lateral** | Ao lado do edifício, ocupando um terreno adjacente. |
| **Integrada** | Incorporada à estrutura do edifício, como um pavimento inferior ou embasamento. |
| **Independente** | Construção separada, em terreno próprio, que pode atender a um ou mais edifícios. |

As modalidades são **diretrizes de produto, não especificação técnica fechada**. Implementação, limites e regras de cada uma são detalhados no planejamento da Fase 4. O jogador escolhe a solução respeitando as condições do terreno, o espaço disponível e as regras de construção do jogo.

**Diferencial pretendido:** o estacionamento vira uma decisão urbanística e arquitetônica do jogador, em vez de uma funcionalidade fixa ou automática dos edifícios.

**Quando:** durante o Early Access (seção 12.3).

---

## 7. Administração evolutiva — modelo misto

**Decisão aprovada:** modelo misto, combinando:

1. **Evolução por escala:** novas responsabilidades passam a fazer sentido conforme a cidade cresce.
2. **Personalização:** o jogador ajusta o nível de complexidade administrativa, dentro dos limites que o jogo oferecer.
3. **Delegação:** funções podem ser entregues a estruturas ou agentes administrativos, reduzindo o microgerenciamento.

### 7.1 Exemplo conceitual de progressão
| Escala da cidade | Possíveis temas de gestão |
|---|---|
| Pequena | orçamento, tributação básica e serviços essenciais |
| Em crescimento | habitação, transporte e infraestrutura |
| Consolidada | educação, saúde e políticas urbanas |
| Grande centro | integração de sistemas, desigualdade, pressão imobiliária e planejamento avançado |

A tabela é ilustrativa. Não define gatilhos, níveis, desbloqueios ou funcionalidades aprovadas.

### 7.2 Princípios de desenho
- Não apresentar todos os sistemas de uma só vez.
- Não confundir profundidade com quantidade de menus.
- Explicar por que uma nova responsabilidade se tornou relevante.
- Permitir que o jogador compreenda o efeito de delegar uma função.
- Evitar que a delegação transforme sistemas importantes em caixas-pretas.
- Ajustar a complexidade ao estágio da cidade e à intensidade política escolhida.

### 7.3 Questões abertas
- Quais sistemas serão delegáveis?
- A delegação será automática, configurável ou baseada em prioridades?
- O jogador poderá desligar camadas administrativas?
- Quais responsabilidades são liberadas por escala e quais são opcionais?
- Como o jogo ensina cada nova camada sem interromper o fluxo?

Essas questões são resolvidas por desenho de experiência e prototipagem, não antecipadas na arquitetura.


### 7.4 Do fundador ao governo municipal

**Decisão de produto.** O jogador funda a cidade. Desde os primeiros quarteirões, moradores e comerciantes expressam necessidades. Uma nova avenida pode melhorar o acesso ao comércio e tornar mais difícil a travessia de alunos até a escola. O jogador investiga os interesses no mapa e pode ajustar o traçado, negociar contrapartidas ou rever prioridades. A evolução das instituições acompanha esses conflitos.

**Hipótese de progressão para playtest.** As faixas são referências configuráveis. A transição depende da intensidade escolhida e deve ser gradual.

| Estágio | População de referência | Experiência a testar |
|---|---:|---|
| Vila | 0–5 mil | Reclamações e interesses locais |
| Pequena cidade | 5–20 mil | Representação inicial e conselho simplificado |
| Cidade média | 20–100 mil | Conselho formal e facções |
| Grande cidade | 100 mil ou mais | Eleições, mídia e opinião pública detalhada |

### 7.5 Decisões e apoio político

Construir uma rua ou ocupar um lote conforme as permissões vigentes é uma decisão operacional. Executar uma obra dentro do orçamento aprovado é uma decisão administrativa. Reformas tributárias, mudanças estruturais de zoneamento e políticas públicas seguem as competências e os processos de aprovação do cenário. A fiscalização e a destituição têm procedimentos próprios. A interface explica qual requisito bloqueou uma proposta.

Três dimensões independentes orientam as decisões. Uma proposta popular pode perder no conselho, e uma votação favorável pode comprometer a confiança nas instituições.

- **Aprovação popular** acompanha a satisfação com serviços, moradia, empregos, segurança, tributos e mobilidade. Varia entre bairros e grupos.
- **Apoio no conselho** reflete interesses representados, prioridades, histórico de decisões, alianças, compromissos e atuação da oposição em cada proposta.
- **Legitimidade institucional** decorre da estabilidade, do cumprimento de compromissos e do respeito aos procedimentos. O jogador constrói confiança ao longo do tempo.

A política aparece no mapa. Uma proposta de adensamento, por exemplo, identifica lotes, bairros, serviços e grupos afetados. O jogador consulta benefícios, custos, apoio e resistência, investiga os motivos e compara as previsões com os resultados das ações do governo e da oposição.

Cada política parte de um modelo predefinido com identificação, descrição, categoria, parâmetros ajustáveis, limites regionais, condições de disponibilidade e requisitos de aprovação. O jogo distingue efeitos previstos e resultados econômicos, sociais e espaciais observados, incluindo quem ganha e quem arca com os custos. Tributação, estacionamento, habitação inclusiva, prioridade ao transporte público e cobrança por congestionamento são exemplos de modelos a explorar.

### 7.6 Continuidade, oposição ativa e sucessão

**Direção confirmada para a experiência eleitoral.** O jogador controla a prefeitura durante o mandato. Ao perder, cede a administração a um prefeito escolhido pela sociedade e controlado pela IA. A cidade segue em simulação. Projetos podem mudar de prioridade e decisões do sucessor podem contrariar o jogador. A participação política continua mesmo se houver restrições a futuras candidaturas.

O prefeito tem objetivos e critérios próprios, negocia com o conselho e reage à economia e aos grupos locais. Seus erros devem surgir de escolhas e limitações plausíveis. O jogador precisa entender as decisões e seus efeitos. A IA deve ser capaz de governar bem, inclusive quando isso dificulta o retorno do jogador.

Na **oposição ativa**, o jogador perde a execução direta das obras municipais e conserva influência. Pode fiscalizar, contestar decisões, apoiar bons projetos do governo, mobilizar moradores, negociar alianças, influenciar representantes e preparar uma candidatura quando elegível. Algumas estratégias podem funcionar melhor na oposição. A experiência precisa oferecer escolhas relevantes durante todo o período.

**Impeachment** é uma possibilidade institucional prevista. Exige fundamento verificável na simulação, articulação de apoio, abertura segundo os requisitos locais, votação e aplicação das consequências. Articular a destituição pode desgastar alianças e confiança pública. O jogador pesa esses custos contra esperar outra eleição. O processo pode alterar a estabilidade, o apoio e as relações entre grupos por vários mandatos. O perfil regional determina a sucessão ou nova eleição. A destituição por si só não devolve a prefeitura ao jogador.

### 7.7 Questões para protótipos a partir da Fase 3

- Testar mandatos, reeleição, duração da oposição, possibilidade de acelerar o tempo, frequência e impacto das ações por mês simulado. Avaliar se a oposição oferece escolhas mesmo longe da eleição.
- Calibrar derrotas consecutivas, elegibilidade, eventual impedimento permanente de reassumir e condições de retorno, sempre preservando a participação na cidade.
- Verificar se a IA age de forma autônoma e compreensível. Observar frequência e gravidade de erros, capacidade de contestação e efeitos distintos sobre aprovação, conselho e legitimidade.
- Testar fundamentos, custos, requisitos de abertura e votação, sucessão e efeitos duradouros da destituição. Avaliar tanto o risco de banalização quanto o de tornar o processo impraticável.

---

### 7.8 Intervenções urbanas: reconfiguração fundiária e ciclo de vida da construção
*(Adendos de 12/12/2026, registrados como "§19.2". Este documento não tem seção 19, e esse número já foi usado para a disponibilidade regional, seção 12.8; por isso entram aqui, junto da administração. Texto completo em [Reconfiguração fundiária](especificacoes/reconfiguracao-fundiaria.md) e [Ciclo de vida da construção](especificacoes/ciclo-de-vida-da-construcao.md).)*

**Reconfiguração fundiária e realocação (Fase 3+).** O adendo `reconfiguracao-fundiaria.md` separa planejamento e execução de intervenções urbanas. Alterar lotes construídos pode exigir preservação, aquisição, demolição e reconstrução. Com ocupação, também pode exigir negociação, indenização e realocação, conforme as regras regionais e os sistemas implementados.

O escopo inicial prevê a camada geométrica e transacional:
- detecção de edifícios afetados;
- validação da nova área edificável;
- aviso de incompatibilidade;
- autorização explícita para demolir;
- confirmação ou cancelamento atômico.

As consequências econômicas e políticas evoluem na Fase 3. A ocupação por famílias, a negociação individual e a realocação residencial evoluem na Fase 5.

**Princípio obrigatório:** planejamento não equivale a execução. O `EditSession` apresenta a prévia sem modificar o estado definitivo; o comando confirmado executa a operação; desfazer restaura integralmente o estado anterior.

**Ciclo de vida da construção (editor de precisão+).** A construção é fixa no lote. Mover o lote sempre demole a construção, com aviso e confirmação, mesmo que o footprint antigo coubesse na área nova. O lote fica vazio, e o jogador pode construir um prédio novo (`AddBuildingCommand`, `BuildingId` novo, unidades vazias). Desfazer não é reconstrução: desfazer reverte a operação e recupera o prédio; reconstruir cria uma entidade nova.

Nas fases seguintes:
- **Fase 2:** o jogo pode sugerir um `LotLayout` novo e reconstruir com um clique.
- **Fase 3:** demolir custa dinheiro e afeta a aprovação.
- **Fase 5:** demolir prédio ocupado exige realocação.

A justificativa é de projeto: o Urbanworks não simula transporte de edificações, fundações móveis nem religação de infraestrutura. **Lote é terreno; edificação é entidade independente; reconstrução é construção nova.**

## 8. Globo, mundo real e geração de terreno

**Decisão aprovada:** globo global com geração de terreno real, obrigatório para a entrada no Early Access (Fase 3.5). Se atrasar, o EA é adiado (seção 12.2). Detalhes técnicos no [ADR 0002](decisoes/0002-terreno-real.md).

### 8.1 Experiência principal
1. O jogador abre o Urbanworks e encontra um globo interativo.
2. Explora o planeta, aproxima e escolhe uma localização.
3. Define a área de jogo dentro dos limites oferecidos.
4. O jogo obtém e prepara os dados geográficos disponíveis para aquele local.
5. O terreno é gerado com relevo e elementos naturais relevantes.
6. O jogador começa a construir a sua própria cidade.

A escolha de local não depende de uma lista fechada de cidades ou de mapas produzidos pela equipe.

### 8.2 O que significa "qualquer lugar do planeta"
"Qualquer lugar" é o compromisso de produto: não existe lista de regiões autorizadas. Isso não significa dados de qualidade idêntica em todo ponto: disponibilidade, resolução, atualidade e precisão das fontes variam.

O produto deve:
- aceitar uma localização em qualquer região do globo;
- consultar as fontes disponíveis para aquele local;
- comunicar limitações de resolução ou qualidade quando existirem;
- responder de forma previsível quando uma fonte estiver indisponível;
- não apresentar dado aproximado como se fosse medição precisa.

A solução conta com uma fonte-base de elevação de cobertura global, ou uma combinação de fontes, complementada por fontes de maior resolução onde existirem. A falta de uma fonte detalhada não impede a geração se outra permitir um terreno real de resolução menor, desde que a limitação seja informada.

**Nenhuma porcentagem de cobertura global será divulgada sem medição e validação técnica.**

### 8.3 Conteúdo geográfico do terreno
A primeira entrega prioriza: elevação e relevo; inclinações; linha costeira; corpos d'água relevantes, quando houver dados; conversão correta entre coordenadas geográficas e o espaço local do jogo.

Não exige reproduzir: edifícios, ruas e estradas existentes; zoneamento ou limites administrativos; população ou atividade econômica real; vegetação e cobertura do solo em detalhe; infraestrutura existente.

O princípio é gerar o suporte geográfico natural para uma cidade nova, não importar uma cidade pronta.

### 8.4 Limites que tornam a promessa executável
A seleção é global, mas cada partida tem limites técnicos claros, definidos e validados antes de a funcionalidade ser considerada pronta: tamanho máximo do recorte; resolução mínima aceitável e comportamento em regiões com dados piores; orçamento de memória e tempo de geração; download, cache e armazenamento local; falhas de rede e indisponibilidade de fontes; licenças, atribuição e condições de uso; conversão de altitude, escala, projeção e curvatura.

Esses limites restringem o tamanho e a qualidade técnica de cada área, nunca o planeta a regiões pré-aprovadas.

**Regra de produto:** se o local escolhido não puder ser gerado com a qualidade esperada, o jogo explica a limitação e oferece alternativas de resolução ou tamanho. Nunca troca em silêncio o local escolhido por um mapa genérico.

### 8.5 Mapas curados
Servem para apresentar locais interessantes, oferecer desafios com objetivos e condições iniciais, ensinar mecânicas, recomendar áreas com boa variedade de relevo, água e espaço edificável, e permitir começar rápido sem explorar o globo. São seleções ou configurações preparadas sobre a mesma capacidade geográfica. Não podem ser o único caminho para iniciar uma partida.

### 8.6 Globo e geração de terreno
| Capacidade | Papel no produto |
|---|---|
| Globo interativo | Explorar o planeta e escolher coordenadas |
| Seleção da área | Definir o recorte e a escala da partida |
| Aquisição de dados | Obter dados geográficos da localização |
| Preparação geográfica | Converter, validar e combinar os dados |
| Geração do terreno | Criar a superfície jogável no mundo do jogo |
| Mapas curados | Oferecer pontos de partida e desafios recomendados |

Uma tela de globo sem geração real de terreno não completa a promessa. Um importador de terreno sem seleção geográfica integrada também não.

### 8.7 Questões abertas
- Qual será o tamanho padrão e máximo de uma área jogável?
- O jogador escolhe a resolução ou o jogo decide?
- Como são apresentados indicadores de qualidade e limitações dos dados?
- O jogo permite preparar uma área para jogar offline depois de baixá-la?
- Como recomendar locais interessantes sem restringir a escolha livre?
- Quais elementos naturais além de relevo e água entram em versões posteriores?

### 8.8 Armazenamento, cache geográfico e resiliência do save

**Estimativa preliminar de armazenamento:** 15 a 25 GB no Early Access (jogo base + um pacote regional). É referência de planejamento, **não meta nem limite**. O tamanho é consequência dos assets, texturas, engine e pacotes entregues, e será medido a partir do conteúdo produzido (primeiros assets 3D na Fase 2). Se a experiência pedir 30 GB, o jogo terá 30 GB; a qualidade visual e a variedade arquitetônica não são cortadas para caber num número escolhido antes.

**Instalação × cache geográfico:**
- A instalação traz o motor, os assets principais e o pacote regional inicial.
- Os dados de terreno real (relevo, água) são **baixados sob demanda** quando o jogador escolhe um lugar no globo e ficam num **cache local** separado da instalação (ex.: `%AppData%\Urbanworks\cache\terrain\`).
- O jogador pode limpar o cache sem desinstalar o jogo e sem perder saves.

**Resiliência do save:**
- O save guarda o **terreno já processado** (anexo binário no `.uwsave`), então reabre sem depender do cache nem da rede.
- O save registra também os **metadados da origem geográfica**: fonte, versão, coordenadas, tamanho do recorte e checksum. Com o cache apagado, o jogo pode baixar de novo pelas coordenadas (com rede) ou avisar o jogador (sem rede); a geometria da cidade continua no save.

**Resolução do terreno:** se adapta à fonte disponível para o lugar escolhido. Fontes globais (como o Copernicus GLO-30) têm ~30 m; resoluções de 10 m ou 5 m só existem em algumas regiões ou exigem interpolação. O jogo informa ao jogador a qualidade do dado usado (seções 8.2 e 8.4).

---

## 9. Intensidade política e modos de jogo

A direção aprovada prevê a escolha de intensidade na fundação. **Criativo / Sandbox** dá liberdade de construção sem barreiras políticas. **Padrão** usa aprovação simplificada e apoio básico para mudanças estruturais. **Completo** prevê conselho, negociação, eleições, oposição ativa e processos institucionais. A troca durante a partida depende de testes de continuidade. A disponibilidade de cada nível no EA segue em aberto.

Os formatos de partida abaixo são hipóteses de organização da experiência.

- **Cidade:** experiência principal de construção e administração ao longo do tempo.
- **Sandbox:** liberdade ampliada, menos restrições ou objetivos obrigatórios.
- **Desafios:** mapas ou cenários com condições iniciais e objetivos (restrições geográficas, orçamento limitado, demandas específicas).
- **Projeto urbano:** criação de áreas e bairros com ênfase na construção. A necessidade como modo separado ainda será avaliada.

**Diretriz:** não criar modos só para multiplicar opções no menu. Cada modo precisa de uma experiência claramente diferente e justificável.

---

## 10. Economia e simulação

### 10.1 Princípio
A simulação faz a cidade reagir às decisões do jogador e produz consequências legíveis para construção e administração. A profundidade é progressiva: o lançamento traz sistemas agregados; a economia por morador e família evolui depois.

### 10.2 Escopo econômico obrigatório no lançamento
- demanda por zona e ocupação em nível agregado;
- crescimento e desenvolvimento urbano;
- atividade econômica simplificada;
- trânsito e acessibilidade em nível agregado;
- receitas e despesas municipais;
- caixa e orçamento;
- tributação básica e repasses previstos no pacote regional.

Esses sistemas não podem sair do escopo de lançamento, e precisam estar integrados à construção e à administração, não como indicadores decorativos.

### 10.3 O que o lançamento não terá
No Early Access e na primeira versão comercial, o jogador **não** encontra:
- classes sociais A–E individuais;
- renda armazenada e apresentada por morador;
- acompanhamento detalhado de renda familiar;
- aluguel detalhado por unidade e família.

É uma decisão consciente de escopo, não uma promessa implícita de que o sistema já estará presente.

### 10.4 Economia detalhada — evolução pós-lançamento
A economia por morador e família continua sendo uma direção importante. Ela será desenvolvida **depois do lançamento, como atualização gratuita, não como DLC pago**, em etapas testáveis. A visão inclui: renda no morador; família como soma dos moradores; consolidação por edifício e agregação por cidade; classes A–E; renda, aluguel e tributos; `buildingStandard` ≠ `residentClass`; campos calculados (`class`, `totalIncome`); cálculos agregados sem descartar dados individuais relevantes.

As definições do Plano Estratégico continuam sendo a referência. Adiar a implementação não autoriza descartar o trabalho conceitual já feito.

### 10.5 O que o jogador precisa compreender
No lançamento, a interface ajuda a responder:
- Onde há demanda por moradia ou atividade econômica?
- Quais regiões estão crescendo ou perdendo ocupação?
- Quais atividades sustentam as receitas municipais?
- Por que o orçamento está crescendo ou entrando em déficit?
- Como mobilidade, relevo, infraestrutura e zoneamento influenciam o desenvolvimento?
- Como uma mudança de tributação ou investimento pode alterar os resultados?

Com a economia detalhada, perguntas sobre renda, aluguel, famílias e classes entram aos poucos. Indicadores partem das decisões que o jogador precisa tomar, não apenas dos dados disponíveis no Core.

---

## 11. Identidade regional e perfis de regras

### 11.1 Jogo base
O sistema de políticas configuráveis pertence ao Core e é reutilizável entre países. Cada pacote fornece catálogos, regras fiscais, competências, restrições, aprovação, efeitos, eleições, destituição e sucessão conforme a hierarquia institucional local. O perfil comercial inicial segue em avaliação.

### 11.2 Expansão regional
**USA-first.** O USA Pack é a experiência regional do Early Access (seção 12.8); o Brazil Pack é o primeiro DLC planejado depois do EA. O primeiro combina tipologias americanas, regras federais essenciais e cobertura estadual progressiva. Selecionar os estados conforme os sistemas a demonstrar. Quantidade, datas, preço e distribuição permanecem em aberto. **Desde o passo 9 da Fase 1, os testes validam o `packs/usa`** ([ADR 0004](decisoes/0004-pacote-usa.md)); `packs/brazil` existe só como marcador `future`, sem dados.

### 11.3 Cuidado de produto
**Generic US State** é um perfil fictício com premissas próprias. Na primeira seleção de um estado sem regras específicas, informar o uso do perfil genérico. Manter um indicador acessível e explicar quais regras são genéricas e quais são específicas. Evitar atribuir suas regras a um estado real ou apresentá-las como média estatística. Tributação, distritos escolares, zoneamento e competências são hipóteses para definir a personalidade do perfil.

### 11.4 Sistema escolar americano: distritos, zonas de matrícula e o ciclo do imposto predial
*(Adendo de 12/12/2026. O pedido era registrar no pilar de "Sociedade"; este documento não tem uma seção com esse nome, então a mecânica mora aqui, na identidade regional.)*

Nos EUA, a educação pública é organizada em **distritos escolares**: entidades de governo muitas vezes independentes da prefeitura, com orçamento próprio, poder de tributar via imposto predial e regras de matrícula. Isso dá uma das mecânicas mais ricas do jogo: **o ciclo entre qualidade da escola, valor do imóvel, arrecadação e segregação socioespacial.**

- **Distrito escolar independente.** O orçamento da escola não pertence ao caixa da prefeitura. O distrito é beneficiário direto de parte do imposto predial e dos repasses estaduais e federais.
- **Zonas de matrícula (*attendance zones*).** A criança estuda na escola pública da sua zona. Cada escola tem uma área de cobertura; o lote residencial aponta para a escola da sua zona, e a qualidade dela afeta a atratividade do lote.
- **O ciclo:**
  1. escolas boas valorizam os imóveis do bairro;
  2. o imóvel valorizado aumenta a arrecadação do imposto predial local;
  3. mais arrecadação financia uma escola melhor;
  4. a escola melhor atrai famílias de renda mais alta;
  5. a pobreza é empurrada para bairros com escolas piores.
- **Matrícula aberta (*open enrollment*)** como política do jogador:
  - **Fechada (padrão):** alunos só vão para a escola da sua zona. A segregação é máxima, mas previsível.
  - **Aberta:** alunos podem se inscrever em outras escolas, com prioridade para os da zona. Isso alivia a superlotação e mistura classes sociais, mas gera custo de transporte e pode tirar alunos de escolas já fragilizadas.

**Por fase:**
- **Passo 9 (Fase 1):** só os dados. O imposto predial tem o distrito escolar entre os beneficiários (50% no `packs/usa`), e o perfil estadual declara o financiamento escolar. Não há classes `School` nem `SchoolDistrict` no Core, nem zonas, nem qualidade.
- **Fase 3:** escolas e distritos no modelo agregado, cada escola com:
  - capacidade;
  - qualidade;
  - zona de matrícula;
  - orçamento vindo da parte do imposto predial e dos repasses.

  A qualidade (orçamento recebido × alunos) altera o valor do solo e a demanda residencial da área. A matrícula aberta entra como política.
- **Fase 5:** a escolha de moradia usa a qualidade da escola. Famílias com crianças dão peso alto a ela. A matrícula aberta ou as escolas *magnet* deixam o jogador quebrar o ciclo de segregação, ou agravá-lo.

---

## 12. Estratégia de lançamento — Early Access

### 12.1 Modelo escolhido
O Urbanworks é lançado comercialmente primeiro em **Early Access**, não como uma 1.0 que precise estar completamente polida antes de chegar aos jogadores.

O motivo é financiar a continuidade: o EA disponibiliza uma experiência funcional e comercialmente apresentável, traz feedback real e financia melhorias e expansões. **O EA não justifica um produto incompleto ou sem ciclo de jogo consistente.**

### 12.2 Requisitos obrigatórios para entrada no Early Access
- **Fase 1:** Core geométrico 2D.
- **Fase 2** — construção 3D e geometria em relevo. A Ocupação Configurável de Lotes (*Lot Layout*) tem especificação própria em [Ocupação de lotes](especificacoes/ocupacao-de-lotes.md): subdivisão do lote em edifícios, pátios, estacionamentos e jardins, com edifícios não ortogonais (paredes diagonais e curvas) e fachada orientável, inspirada no Citystate Metropolis. Consulte as [referências visuais de construção](referencias/referencias-de-construcao.md).
- **Fase 3** — simulação agregada, administração e políticas configuráveis com aprovação popular, apoio do conselho e legitimidade em forma simplificada.
- **Fase 3.5:** globo e geração de terreno geográfico real.
- Ciclo principal de jogo completo e funcional: escolher localização, gerar terreno, construir, simular, administrar e investigar consequências.
- Sistema de salvamento e carregamento estável.
- Onboarding suficiente para orientar novos jogadores.
- Qualidade técnica e visual mínima adequada para uma primeira versão comercial.
- Verificação de nome concluída (seção 15.4), porque o EA é o primeiro anúncio público.

**A Fase 3.5 é inegociável para o EA.** Se ela atrasar, a entrada no Early Access é adiada. Não é permitido antecipar o lançamento comercial removendo o globo, eliminando a seleção geográfica ou substituindo o terreno real por mapas só procedurais. O globo e os terrenos geográficos reais são centrais para a identidade e a proposta de valor, e o projeto não compromete essa identidade para antecipar receita.

A geração de terreno real precisa funcionar onde houver dados utilizáveis e licenciamento adequado, sem prometer cobertura ou qualidade uniforme em todo o planeta (seção 8.2).

### 12.3 Evoluções previstas durante o Early Access
- **Fase 4:** garagens e soluções de estacionamento (seção 6.4).
- Conclusão e aprimoramento dos critérios restantes da Fase 6.
- Melhorias visuais e de interface.
- Otimização de desempenho.
- Correções de bugs.
- Balanceamento da simulação.
- Evolução e manutenção do sistema geográfico.

A **Fase 5** (economia detalhada por moradores e famílias) continua planejada como **atualização gratuita pós-lançamento** (seção 10.4).

### 12.4 Mudança de escopo registrada: Fase 4
| Versão | Onde estava a Fase 4 |
|---|---|
| v1.2 | Dentro do escopo previsto para o lançamento. |
| v1.3 | Fora dos requisitos de entrada no EA; listada entre as evoluções durante o EA. |
| **v1.4** | **Decisão explícita:** em 11/12/2026, a Fase 4 foi transferida do escopo mínimo de entrada no Early Access para o período de desenvolvimento do próprio EA. |

**Motivo:** priorizar a entrega e a validação do ciclo central: globo, seleção geográfica, geração de terreno real, construção e simulação agregada.

A Fase 4 **não foi cancelada**. Continua prevista e será desenvolvida durante o Early Access, já com o escopo ampliado da seção 6.4.

### 12.5 Saída do Early Access (1.0)
A 1.0 acontece quando os critérios de saída forem cumpridos: Fase 4 aprovada e os quatro grupos de critérios da Fase 6 (visual, experiência, estabilidade e desempenho), detalhados no Plano Estratégico, seção 6.4, com o desempenho validado nas condições da seção 16.5. **Não há data artificial para encerrar o EA.** A Fase 5 não é requisito da 1.0.

### 12.6 Revisão formal a cada 12 meses
A cada 12 meses de permanência no Early Access, o projeto faz uma **avaliação formal dos critérios de saída para a 1.0**, registrando:
- avanços desde a revisão anterior;
- critérios de saída já atendidos;
- critérios ainda pendentes;
- problemas técnicos e riscos relevantes;
- avaliação da proximidade da 1.0;
- prioridades do próximo ciclo.

O resultado é **comunicado publicamente aos jogadores**.

A revisão anual não obriga o encerramento do Early Access nem cria uma data automática para a 1.0. Seu objetivo é transparência, acompanhamento e responsabilidade perante quem comprou o jogo durante o desenvolvimento.

### 12.7 Calendário
**Projeção interna inicial:** Early Access entre 2028 e 2029. É estimativa de planejamento, não compromisso público, e será revista conforme o progresso real, os riscos técnicos e os testes. Nenhuma fase tem data de entrega. A 1.0 não tem data definida.

### 12.8 Disponibilidade regional no Early Access (decisão condicional)
*(Registrada como "§19.2" no adendo de 12/12/2026; este documento não tem seção 19, então ela mora aqui, junto da estratégia do EA.)*

**Decisão atual:** o pacote `packs/usa` será a experiência regional completa e oficialmente suportada no lançamento do Early Access. O globo, a navegação geográfica e o sistema de terreno permanecem globais. A disponibilidade de uma região jogável não deve ser confundida com a disponibilidade de sua geografia.

**Global Baseline — decisão condicionada.** Regiões sem pacote regional próprio poderão oferecer uma experiência opcional baseada no Global Baseline, desde que ele alcance um nível mínimo de jogabilidade, estabilidade e consistência. A possibilidade será avaliada durante a Fase 3:

| Critério | Mínimo exigido |
|---|---|
| Localização | Iniciar uma cidade em região sem pacote próprio |
| Terreno | Carregar terreno real e permitir construção |
| Zoneamento | Regras genéricas coerentes e funcionais |
| Construção | Criar lotes e construir edifícios compatíveis |
| Economia | Executar o ciclo econômico básico sem inconsistências |
| Administração | Ajustar tributos, alocar orçamento e serviços, ver consequência na simulação agregada |
| Persistência | Salvar e reabrir a cidade corretamente |
| Transparência | Identificar claramente o uso do Global Baseline |

**Regra adicional:** o Global Baseline não pode produzir uma experiência que pareça representar as leis e instituições locais. O aviso acompanha a experiência, não aparece apenas na tela de seleção.

**Se os critérios forem atendidos:** o jogador poderá escolher entre usar o Global Baseline ou selecionar uma localização com pacote regional completo.

**Se não forem atendidos:** regiões sem pacote permanecerão visíveis no globo, mas indisponíveis para iniciar cidades no Early Access, com indicação de expansão futura.

**Impacto no marketing:** a afirmação "Build anywhere on Earth" como funcionalidade disponível no Early Access dependerá da aprovação do Global Baseline. Caso contrário, a comunicação apresenta a disponibilidade regional efetiva e a expansão progressiva dos pacotes.

**Restrição de escopo:** esta decisão não altera o passo 9 da Fase 1. O Global Baseline não é antecipado.

**Princípio permanente:** a arquitetura geográfica do Urbanworks será global, mesmo quando a disponibilidade de regras regionais for limitada.

### 12.9 Planejamento após a documentação dos 13 sistemas

**Diretriz de planejamento futuro.** Os [13 sistemas](sistemas/00-visao-geral.md) descrevem a arquitetura e a visão de longo prazo. O Early Access entrega um recorte jogável que cumpre a seção 12.2. A versão 1.0 deve oferecer uma experiência comercialmente completa e coerente dentro do escopo definido, conforme a seção 12.5. Documentar um sistema não exige implementá-lo integralmente no EA nem o transforma em produto comercial separado.

**Ordem de trabalho.** Os 13 sistemas estão documentados. Revisar as integrações, cumprir os critérios de fechamento do núcleo na Unity e validar o primeiro quarteirão jogável.

#### Condições para iniciar o planejamento formal

Reservar **2 a 4 semanas** para o planejamento formal do EA a partir da comprovação das quatro condições abaixo. Se qualquer condição atrasar, adiar o início até registrar a evidência que falta. Essa estimativa de duração não fixa uma data de lançamento.

| Condição | Evidência necessária |
|---|---|
| 13 sistemas documentados | Cada sistema tem documento mestre ou proposta completa identificada como tal no catálogo. Uma proposta completa documenta o sistema, mas não é decisão aprovada nem autoriza implementação. |
| Integrações mapeadas | A [matriz de propriedade de dados](referencias/matriz-de-propriedade-de-dados.md) registra responsáveis, dependências e pendências encontradas na consolidação, inclusive conflitos entre sistemas. A [**matriz de integração**](referencias/matriz-de-integracao.md) exigida pelo [Sistema 12, §23](sistemas/12-eventos-e-integracao-entre-sistemas.md) é evidência própria: produtor, consumidor, modalidade, contrato e versão, contextos temporal e territorial, granularidade, persistência, política de falha, reconciliação e autoridade de escrita. Referências cruzadas entre documentos não substituem essa matriz. |
| Fundação geométrica validada | Checagem final da Fase 1 registrada contra os critérios do [Plano Estratégico](00-plano-estrategico.md). |
| Primeiro quarteirão 3D jogável | Demonstração reproduzível na Fase 2 com registro dos resultados do ciclo abaixo. |

**Aceite mínimo do quarteirão.** Na câmera do jogo, o jogador deve conseguir:

1. Traçar uma avenida curva com canteiro em terreno inclinado e conectá-la às ruas que delimitam o quarteirão.
2. Delimitar um lote irregular sem grade obrigatória, configurar a implantação e visualizar em 3D o edifício, sua frente, o acesso e os espaços livres.
3. Reeditar a rua, identificar o efeito sobre o lote e o acesso e, se houver incompatibilidade, entender o aviso e corrigir ou cancelar a alteração.
4. Conferir, na câmera de jogo e de perto, a continuidade de calçadas e meios-fios, as faixas acompanhando a curva e os térreos reconhecíveis antes e depois de uma edição válida.

O teste avalia construção e interação. A cena do quarteirão também serve de cena de medição da apresentação (renderização, memória, carregamento), conforme o [ADR 0003](decisoes/0003-desempenho-e-escalabilidade.md). Os valores de capacidade da simulação, como o orçamento de resolução padrão do [Sistema 13](sistemas/13-simulacao-multiescala.md), vêm dos benchmarks do Core e são registrados em ADR próprio antes de a Fase 3 adotar um valor padrão. Nenhum valor é fixado antes dessas medições. A escolha visual do cenário US-First permanece no planejamento da Fase 2. Aprovar o quarteirão permite iniciar o planejamento, sem dispensar os requisitos posteriores de entrada no EA, inclusive globo e terreno real.

#### Resultado esperado da avaliação

Para cada capacidade, registrar valor para o jogador, dependências técnicas, custo e complexidade, maturidade dos sistemas envolvidos, necessidade de simulação agregada ou individual, impacto na estabilidade e no desempenho e potencial de evolução. Confrontar as prioridades com a capacidade real de desenvolvimento.

O plano deve distinguir o que entra no EA em versão completa, simplificada ou agregada, o que pode aguardar a 1.0 e o que pode evoluir depois. Para cada simplificação, registrar qual experiência precisa continuar jogável e como validá-la. Identificar atualizações gratuitas e hipóteses de expansão sem definir preços, calendário comercial ou escopo de DLC. A avaliação comercial específica fica para depois da 1.0 jogável e consolidada.

---

## 13. Expansões e DLCs — estratégia não decidida

**Decisão atual:** não definir agora a estratégia comercial de DLCs. As categorias abaixo são possibilidades, não promessa de conteúdo nem decisão de monetização.

### 13.1 Três categorias para avaliação futura

| Categoria | O que acrescenta | Exemplos para investigação |
|---|---|---|
| Regional | Regras, instituições, características territoriais e conteúdo de um país ou região na arquitetura de `packs/` | Brazil Pack com regras e arquitetura locais |
| Sistema | Mecânica substancial integrada aos sistemas existentes | Turismo e sazonalidade, governança privada de condomínios, megaeventos, logística especializada e renovação urbana |
| Conteúdo | Variedade visual ou geográfica compatível com as mecânicas existentes | Arquitetura modernista, edifícios, elementos visuais, mapas e biomas |

O condomínio residencial comum integra o jogo base. Uma expansão de governança privada poderia acrescentar associações de moradores, taxas, manutenção coletiva, restrições de uso e conflitos municipais. De modo semelhante, uma proposta de renovação urbana precisaria ir além da reforma básica de um edifício.

Um hotel, isoladamente, é uma tipologia comercial. Avaliar sua presença junto à mecânica de turismo, que poderia integrar hospedagem, atrações, fluxo de visitantes, sazonalidade, receitas e efeitos no trânsito e no comércio. O exemplo não determina que hotéis ou turismo serão pagos.

### 13.2 Critérios para avaliar uma expansão
1. Acrescenta uma experiência clara para o jogador.
2. Tem escopo e dependências compreensíveis.
3. Não fragmenta artificialmente uma experiência essencial do jogo base.
4. Justifica seu custo de produção e manutenção.
5. Tem qualidade, balanceamento e testes próprios.
6. Não exige reescrever o Core para cada novo conteúdo regional.
7. Permite verificar integração com o jogo existente e avaliar se o jogador consideraria justa a separação comercial.

### 13.3 Regras travadas
- **Nenhum desenvolvimento ou lançamento de DLC antes de uma versão 1.0 jogável e consolidada.**
- **A economia por morador (Fase 5) é atualização gratuita, não DLC.**
- Correções, manutenção e melhorias do jogo base não se confundem com DLC. O compromisso de manter o jogo saudável é independente de expansões comerciais.
- Preservar o Early Access US-First com `packs/usa`, a arquitetura modular de `packs/` e o Brazil Pack (`packs/brazil`) como primeiro DLC regional, conforme a seção 11.2. A ordem dos demais pacotes permanece aberta.

### 13.4 Conteúdo essencial e evolução gratuita

Conteúdo essencial abrange o que o jogador razoavelmente espera de um city builder completo e as capacidades necessárias à identidade e à coerência do Urbanworks. O piso inclui construção livre, zonas residenciais, comerciais e industriais, residências de baixa, média e alta densidade, condomínios residenciais, serviços públicos essenciais, lazer, transporte básico, orçamento, impostos, crescimento, demanda e salvamento e carregamento.

A lista é aberta. Avaliar também gestão territorial, governos municipais, planejamento urbano, regras regionais e relações entre municípios conforme a promessa da experiência-base. Uma capacidade essencial permanece no jogo base mesmo quando a arquitetura permite separá-la. A ausência na lista não torna uma funcionalidade automaticamente elegível para DLC. Aplicar os critérios da seção 13.2.

| Entrega | Tratamento previsto |
|---|---|
| Correções, estabilidade, segurança, manutenção, balanceamento e melhorias de qualidade | Gratuito |
| Capacidades necessárias para completar a experiência-base, inclusive funcionalidades novas | Gratuito |
| Economia por morador e família da Fase 5 | Atualização gratuita |
| Expansões substanciais de sistemas, pacotes regionais adicionais e pacotes visuais | Candidatos a conteúdo pago, sujeitos a avaliação individual |

Uma atualização gratuita também pode ampliar a experiência com mecânicas inéditas. Após a 1.0, avaliar demanda, prioridades, custos de produção e manutenção e viabilidade de cada expansão. Preços, cadência, plataformas comerciais e escopo de cada oferta permanecem indefinidos.

---

## 14. Evolução contínua e suporte pós-lançamento

O lançamento não encerra o desenvolvimento. A referência é a **filosofia** de evolução contínua de produtos como o Microsoft Flight Simulator, sem promessa de reproduzir sua escala, frequência, orçamento, volume de conteúdo ou estrutura de produção.

### 14.1 Objetivos permanentes
1. **Confiabilidade:** corrigir bugs, falhas de salvamento, travamentos, problemas de compatibilidade e regressões.
2. **Qualidade:** desempenho, estabilidade, interface, acessibilidade, clareza e experiência de construção.
3. **Profundidade:** simulação, economia, mobilidade, administração e interação com o terreno.
4. **Expansão:** funcionalidades, conteúdos e ferramentas que ampliem o jogo sem comprometer sua coerência.

### 14.2 Categorias de atualização
| Categoria | Finalidade | Exemplos |
|---|---|---|
| Correções emergenciais (hotfixes) | Problemas críticos ou urgentes | Travamentos, corrupção de save, bloqueios de progressão |
| Manutenção | Bugs e regressões em conjunto | Construção, UI, simulação, compatibilidade |
| Qualidade | Melhorar sistemas existentes | Desempenho, usabilidade, acessibilidade, ferramentas |
| Simulação | Aprofundar sistemas lançados | Balanceamento, demanda, trânsito, orçamento, economia |
| Conteúdo | Ampliar opções de jogo | Edifícios, estilos, equipamentos, cenários |
| Geográficas | Melhorar a experiência de terreno | Fontes, resolução, cache, qualidade de geração |
| Grandes atualizações | Conjuntos relevantes de mudanças | Economia por morador, novos sistemas, revisão de ferramentas |

As categorias descrevem tipos de entrega, não calendário fixo.

### 14.3 Economia detalhada como evolução planejada
Uma das evoluções prioritárias depois do lançamento. Entra em etapas: protótipos e validação de desempenho; testes de balanceamento; integração com a simulação agregada; avaliação do impacto em cidades salvas; apresentação clara das novas informações. Compatibilidade com saves é preservada sempre que viável; quando exigir migração, ela é documentada, testada e protegida.

### 14.4 Atualização geográfica contínua
O jogo pode melhorar, conforme viabilidade e licenças: qualidade e resolução dos dados; combinação e prioridade de fontes; tratamento de falhas e lacunas; desempenho de download, processamento e cache; precisão de conversão; transparência sobre origem, resolução e limitações.

**Atualizar uma fonte não altera em silêncio o terreno de uma cidade já salva.** O save guarda o terreno usado na partida (ADR 0002).

### 14.5 Qualidade e governança das atualizações
Critérios proporcionais ao risco: testes automatizados e de regressão; validação de saves novos e antigos; desempenho e memória; compatibilidade nas configurações suportadas; licenças e atribuições de novos dados e conteúdos; notas de versão claras; plano de reversão ou mitigação para atualizações críticas. Uma atualização de conteúdo que introduz instabilidade grave não é bem-sucedida.

### 14.6 Cadência
Definida pela capacidade real, pela gravidade dos problemas e pela maturidade do produto. Nenhuma frequência fixa neste documento. Problemas críticos têm prioridade; melhorias podem ser agrupadas; grandes funcionalidades só são anunciadas com escopo e viabilidade definidos; não prometer datas ou conteúdos não validados; comunicar quando uma correção depender de atualização maior ou de fornecedor externo de dados.

### 14.7 Princípio de longo prazo
Lançar com núcleo sólido, manter com responsabilidade e aprimorar a partir de testes, problemas observados e prioridades reais dos jogadores, sem transformar a intenção de evoluir por anos em promessa de conteúdo ilimitado ou ritmo insustentável.

---

## 15. Identidade visual e nome

O nome "Urbanworks" tem vizinhança com produtos corporativos e software de engenharia (CAD/GIS). A identidade visual precisa desfazer essa associação.

### 15.1 Tipografia e logo
- Não usar: fontes finas, minimalistas e frias (Helvetica, Roboto) em azul/cinza corporativo.
- Usar: tipografia com peso, personalidade tátil e calor humano.

### 15.2 Capsule art
- Não mostrar: gráficos, tabelas, wireframes, plantas baixas.
- Mostrar: esquina vibrante ao entardecer, com avenida curva arborizada, carros, prédio residencial com varandas em lote irregular, cafés e lojas iluminados no térreo.

### 15.3 Paleta da UI
- Evitar: cinza-escuro padrão de AutoCAD/Revit.
- Usar: tons quentes, ícones claros, feedbacks orgânicos.

### 15.4 Verificação de nome (antes de qualquer anúncio público)
Antes de loja na Steam, logo ou comunicação pública:
- pesquisar INPI (Brasil) e USPTO (EUA) por "Urbanworks";
- verificar disponibilidade de domínio;
- verificar se já existe jogo com o nome na Steam;
- verificar marca registrada em categorias relevantes (software, jogos, entretenimento).

### 15.5 Direção visual: a cidade que envelhece
Cidade **geometricamente precisa, visualmente imperfeita, historicamente viva**: a aparência mostra idade, desgaste, uso e manutenção, e sempre lê a condição física, sem criar uma condição visual paralela. A direção está na [Visão do Jogo, §4](produto/visao-do-jogo.md#a-cidade-que-envelhece). O escopo do envelhecimento no Early Access segue em decisão.

### 15.6 Subtítulo (em aberto)
- Urbanworks: Living Cities (Cidades Vivas) — recomendação principal.
- Urbanworks: Civic Sim.
- Urbanworks: Streets & Citizens.

---

## 16. Desempenho, compatibilidade e escalabilidade

### 16.1 Decisão de posicionamento
**Decisão aprovada: estratégia B + desempenho adaptativo.**

O Urbanworks prioriza **computadores modestos e intermediários**, buscando a maior base de jogadores possível sem comprometer a identidade visual, a profundidade da simulação ou a estabilidade.

- **Computadores modestos:** executam o jogo com qualidade visual reduzida e desempenho aceitável, dentro de requisitos mínimos que serão definidos por testes.
- **Computadores intermediários:** oferecem a **experiência de referência** do Urbanworks.
- **Computadores potentes:** aproveitam configurações superiores, maior distância de visualização e maior densidade de elementos visuais.

O objetivo é evitar que o jogo seja acessível só a quem tem hardware de alto desempenho.

### 16.2 Referência de filosofia
O Microsoft Flight Simulator é referência de **filosofia de escalabilidade**: uma experiência que se adapta à capacidade do computador, com diferentes níveis de qualidade visual e de processamento. Isso não significa reproduzir seus requisitos de hardware, sua infraestrutura ou sua complexidade técnica.

A estratégia do Urbanworks é própria e considera suas características: mundo geográfico baseado em dados reais; terreno tridimensional; construção urbana livre; grande quantidade de edifícios e elementos visuais; simulação econômica e urbana; rede viária e tráfego; cidades que podem crescer muito durante a partida.

### 16.3 Perfis de qualidade
O jogo oferece, inicialmente, três perfis. Os recursos de cada um serão definidos conforme a evolução técnica; as listas abaixo são possibilidades.

| Perfil | Para quem | Possíveis características |
|---|---|---|
| **Baixo — acessibilidade** | Computadores modestos | Sombras simplificadas ou desligadas; menor distância de renderização; menos vegetação e objetos decorativos; texturas reduzidas; menor detalhe geométrico; menor resolução de terreno, quando viável; efeitos simplificados; otimizações para cidades grandes. |
| **Médio — experiência de referência** | Computadores intermediários | Sombras e iluminação equilibradas; texturas intermediárias; distância de renderização adequada; densidade visual equilibrada; detalhe apropriado para terreno e edifícios; visual que representa a identidade pretendida. **Perfil prioritário durante a validação do produto.** |
| **Alto/Ultra — qualidade ampliada** | Computadores potentes | Sombras de maior qualidade; iluminação e efeitos aprimorados; maior distância de renderização; mais detalhe geométrico; texturas de maior resolução; mais vegetação e decoração; terreno com mais qualidade. |

### 16.4 Metas de fluidez
- **30 FPS:** meta **mínima**, nas condições de hardware de referência definidas para a validação.
- **60 FPS ou mais:** objetivo **preferencial** em computadores intermediários e superiores, quando a complexidade da cidade e as condições de teste permitirem.

Não se exige 60 FPS em todos os computadores, e 30 FPS não é garantia universal para qualquer configuração. Os testes consideram tamanhos de cidade, densidades de construção, condições geográficas e perfis de qualidade diferentes.

**Meta não é garantia:** um número só é comunicado como requisito depois de validado nas condições documentadas.

### 16.5 Critérios de desempenho da Fase 6
**Hardware de referência**
- A especificação definitiva é documentada **antes** da validação de desempenho: processador, placa de vídeo, memória RAM e demais condições relevantes.
- RTX 3060, Ryzen 5 5600 e 16 GB de RAM podem ser avaliados como **configuração candidata**, mas não são registrados como requisito definitivo sem validação.

**Condições de teste**
- Resolução de referência: 1920 × 1080.
- Configuração gráfica documentada e reproduzível, em cada perfil de qualidade.
- Cenas representativas de cidades pequenas, médias e grandes.
- Terrenos planos e inclinados.
- Densidades diferentes de edifícios, vias e elementos urbanos.
- Configurações de hardware diferentes.

**Métricas**
- FPS médio.
- Quedas de desempenho e estabilidade dos frames.
- Consumo de memória RAM e VRAM.
- Tempo de carregamento de cidades e de regiões geográficas.

**Critério mínimo:** pelo menos 30 FPS nas cenas de referência, com o hardware e as configurações documentadas.

**O critério de desempenho não está concluído enquanto o hardware de referência e as cenas de teste não estiverem formalmente definidos.** Os requisitos mínimos e recomendados só são publicados depois de testes representativos. Não se fixam especificações mínimas arbitrárias.

### 16.6 Otimização da simulação é prioridade arquitetural
A escalabilidade não depende só de reduzir a qualidade gráfica: a simulação pode exigir muita CPU em cidades grandes. A arquitetura considera desde o início:

- **Simulação independente da renderização:** a simulação não depende da taxa de quadros; sua frequência é controlada à parte; nem todos os sistemas são recalculados a cada quadro.
- **Atualização eficiente:** processamento por lotes quando apropriado, incremental, sem cálculos redundantes; paralelismo onde houver benefício comprovado.
- **Níveis de detalhe:** LOD para edifícios, vegetação e elementos urbanos; geometria simplificada à distância; menos detalhe fora da área de observação.
- **Renderização:** instanciamento de objetos repetidos; gestão eficiente de materiais e chamadas de desenho; carregamento e descarregamento de regiões conforme a necessidade; nada mantido em qualidade máxima sem necessidade.
- **Terreno geográfico:** resolução adaptativa, carregamento por regiões, cache local dos dados, gestão de memória e níveis de detalhe conforme a distância da câmera.

Essas diretrizes respeitam a arquitetura definida: Core independente da Unity, simulação e apresentação separadas. A tradução técnica está no [ADR 0003](decisoes/0003-desempenho-e-escalabilidade.md).

### 16.7 Princípio comercial
A acessibilidade de hardware é um **diferencial estratégico**. Jogadores com computadores intermediários participam da experiência completa; computadores modestos têm acesso com limitações visuais aceitáveis.

A qualidade gráfica escala conforme o hardware, mas **os sistemas fundamentais não são removidos dos perfis mais baixos**. Não existem versões simplificadas que eliminem funcionalidades essenciais de construção, administração ou simulação para alcançar requisitos menores.

---

## 17. Princípios de UX e legibilidade

1. **Ação antes de formulário:** interagir com a cidade sempre que possível, em vez de menus extensos.
2. **Consequência explicável:** quando um indicador muda, o jogo oferece meios de investigar os fatores.
3. **Complexidade progressiva:** novas camadas aparecem de forma compreensível.
4. **Visão geral e detalhe:** indicadores agregados com investigação mais profunda quando relevante.
5. **Feedback espacial:** problemas de acesso, capacidade, zoneamento ou infraestrutura visíveis no próprio espaço urbano.
6. **Identidade de jogo:** não parecer software de CAD nem ferramenta administrativa corporativa.
7. **Qualidade geográfica visível:** o jogador entende quando uma área usa dados de menor resolução ou tem limitações conhecidas.
8. **Atualizações transparentes:** mudanças relevantes comunicadas por notas de versão claras.

Componentes e fluxos específicos serão definidos depois.

---

## 18. Riscos de produto

| Risco | Consequência | Direção de mitigação |
|---|---|---|
| Política desconectada da cidade | Decisões opacas | Mostrar áreas, grupos e resultados afetados no mapa e testar a experiência de oposição |
| Gestão complexa cedo demais | Sobrecarga e abandono | Progressão mista, explicação gradual e delegação |
| Gestão simplificada demais | O eixo estratégico perde relevância | Garantir decisões com impacto observável |
| Geração global dominar o escopo | Atraso e dependência de dados externos | Fase 3.5 dedicada; área limitada por partida; medir cobertura, resolução, memória e tempo |
| Dados geográficos desiguais | Qualidade inconsistente entre localidades | Exibir qualidade/resolução, validar fontes, oferecer alternativas transparentes |
| Terreno real pouco jogável | Declividades, água ou geometrias difíceis | Ferramentas de leitura do terreno e regras de jogabilidade sem falsificar os dados |
| Dependência de rede ou provedor | Jogador não consegue iniciar ou reabrir uma partida | Cache local e terreno guardado no save |
| Globo virar só elemento visual | A promessa central não se concretiza | Critério de aceite exige coordenadas reais e terreno correspondente |
| Early Access percebido como inacabado | Avaliações negativas e perda de confiança | Marco de entrada exige loop completo, estabilidade, onboarding e qualidade mínima; revisão pública anual |
| Fase 3.5 atrasar o Early Access | Receita chega mais tarde | Aceito conscientemente: o EA espera. Mitigar com Fase 3.5 dedicada, paralela à Fase 3 quando seguro, e critérios medidos cedo |
| EA se arrastar sem rumo | Perda de confiança de quem comprou | Revisão formal e pública a cada 12 meses dos critérios de saída |
| Jogo exigir hardware caro | Base de jogadores menor | Estratégia B + adaptativa; perfil Médio como referência; perfil Baixo para computadores modestos |
| Simulação pesar na CPU em cidades grandes | Queda de fluidez independente do perfil gráfico | Simulação desacoplada do FPS, incremental e por lotes desde a arquitetura (ADR 0003) |
| Perfis baixos virarem "outro jogo" | Experiência fragmentada | Sistemas essenciais nunca removidos dos perfis baixos; só a qualidade visual escala |
| Estacionamento virar só enfeite | Fase 4 sem consequência | Modalidades ligadas a ocupação do lote, fluxo viário e custo |
| Economia detalhada atrasar o lançamento | Escopo e prazo crescem sem necessidade | Economia agregada no lançamento; detalhada como atualização gratuita |
| Atualizações causarem regressões | Perda de confiança e saves quebrados | Testes de regressão, validação de saves, plano de mitigação |
| Evolução contínua virar escopo ilimitado | Funcionalidades inacabadas acumuladas | Priorizar por impacto, capacidade e critérios de aceite |
| Expansões fragmentarem o jogo | Conteúdo essencial parecer bloqueado | Avaliar DLC só depois de validar o jogo base |
| Realismo ficar opaco | Jogador não entende as causas | Ferramentas de investigação e indicadores explicáveis |
| Escopo crescer sem validação | Atraso e protótipos incompletos | Priorizar o loop principal e respeitar critérios por fase |

---

## 19. Decisões consolidadas e questões em aberto

### 19.1 Decisões consolidadas
| Tema | Decisão |
|---|---|
| Identidade | Governança municipal com construção, economia, sociedade e política |
| Mundo | Globo interativo, seleção global e geração de terreno real |
| Mapas curados | Atalhos, recomendações e desafios; não substituem o globo |
| Administração | Modelo misto: escala, personalização e delegação |
| Jogo base | Regras regionais por dados e Core independente de país |
| Continuidade | Nos cenários eleitorais, a cidade continua após a derrota e o jogador atua na oposição |
| Loop de diversão | Consequência e descoberta |
| Lançamento | Early Access primeiro; 1.0 por critérios de saída, sem data artificial |
| Entrada no EA | Fases 1, 2, 3 e 3.5 + loop completo, save estável, onboarding, qualidade mínima e verificação de nome |
| Fase 3.5 | Inegociável para o EA; se atrasar, o EA é adiado |
| Fase 4 | Transferida para o período do EA em 11/12/2026; ampliada para soluções de estacionamento (subterrânea, lateral, integrada, independente) |
| Transparência do EA | Revisão formal e pública dos critérios de saída a cada 12 meses |
| Calendário | EA projetado internamente para 2028–2029; não é compromisso público; fases sem data |
| Compatibilidade | Estratégia B + adaptativa: prioridade para computadores modestos e intermediários |
| Perfis de qualidade | Baixo, Médio (referência e prioridade na validação) e Alto/Ultra |
| Fluidez | 30 FPS mínimo nas condições de referência; 60 FPS preferencial em intermediários e superiores |
| Simulação | Desacoplada do FPS, incremental e otimizada desde a arquitetura |
| Perfis baixos | Mesmas funcionalidades essenciais; só a qualidade visual escala |
| Economia no lançamento | Simulação agregada obrigatória |
| Economia detalhada | Pós-lançamento, atualização gratuita |
| Atualizações | Manutenção e evolução contínuas |
| Referência de evolução | Filosofia de atualização contínua do Microsoft Flight Simulator, sem promessa de escala ou cadência |
| DLCs | Estratégia comercial em aberto. Nenhuma antes da 1.0 jogável e consolidada (§13) |

### 19.2 Questões em aberto
- Tamanho e resolução de cada área jogável.
- Como comunicar qualidade e limitações dos dados geográficos.
- Experiência visual de navegação e confirmação no globo.
- Quais modos e intensidades entram no Early Access. Testar os parâmetros da oposição, sucessão, duração dos mandatos e custos institucionais conforme a seção 7.7.
- Quais camadas administrativas entram no Early Access.
- Como funcionam personalização e delegação na prática.
- Quais decisões administrativas são frequentes e quais são ocasionais.
- Quais ferramentas de investigação são indispensáveis.
- Conjunto mínimo de objetivos ou incentivos no modo principal.
- Direção de arte e subtítulo.
- Hardware de referência (a configuração RTX 3060 + Ryzen 5 5600 + 16 GB é só candidata).
- Requisitos mínimos e recomendados (só depois de testes representativos).
- Recursos exatos de cada perfil de qualidade.
- Limites e regras de cada modalidade de estacionamento (planejamento da Fase 4).
- Formato e canal da revisão pública anual do EA.
- Estratégia de DLC depois da validação do jogo base.
- Política de compatibilidade e migração de saves.
- Como priorizar problemas relatados pelos jogadores.
- Processo de testes e publicação das atualizações.
- Sistemas prioritários nas primeiras atualizações pós-lançamento.

Essas perguntas não precisam ser respondidas antes do desenvolvimento técnico atual. São priorizadas conforme protótipos e testes revelarem necessidades reais.

---

## 20. Relação com os documentos existentes

- `00-plano-estrategico.md`: decisões técnicas travadas, arquitetura, modelo de dados, fases, critérios de aceite e não-objetivos.
- `01-estrutura-do-projeto.md`: organização do repositório e fronteiras entre Core, apresentação e dados.
- `02-modelo-de-produto.md` (este): visão, experiência, pilares, lançamento, evolução e questões de produto.
- `03-engenharia-viaria.md`: visão de engenharia viária (traçado, perfis, cruzamentos, desníveis, estruturas, custos).

Em caso de conflito com uma decisão técnica travada, este documento não a altera em silêncio: a divergência vira revisão explícita do plano ou um ADR.

A evolução contínua descrita aqui não significa que toda funcionalidade futura esteja aprovada. Cada atualização passa por avaliação de escopo, viabilidade, impacto e qualidade.

**Princípio final:** primeiro definir e validar a experiência que o jogador terá; depois decidir quais estruturas técnicas são necessárias para entregá-la.

---

## Anexo A — Posicionamento interno (não usar publicamente)

> Documento interno. Não usar em loja, trailer, marketing ou comunicação pública. Os comparativos são **hipóteses competitivas**, não fatos verificados. O que orienta o desenvolvimento é o critério verificável.

### Hipóteses contra Cities: Skylines
| Hipótese | Critério verificável |
|---|---|
| Lotes em polígono livre (triângulo, estreito, curvo) | Criar lote triangular com frente para curva e prédio funcional. |
| Ruas curvas com lotes coerentes | Calçada contínua em curva sem emenda visível a 10 m de câmera. |
| Prédios procedurais adaptáveis | Encaixar prédio em lote estreito curvo com rampa válida. |
| Estacionamento como decisão do jogador (subterrâneo, lateral, integrado, independente) | Trocar a modalidade ou mover a rampa altera fluxo, ocupação do lote e custo mensuravelmente no painel. |
| Edição não destrutiva | Mover avenida → marcar exatamente os acessos inválidos → desfazer. |

### Hipóteses contra CityState Metropolis
| Hipótese | Critério verificável |
|---|---|
| Qualidade 3D | 5 tipos de térreo reconhecíveis a 50 m; calçadas contínuas em curvas. |
| buildingStandard ≠ residentClass | Prédio de alto padrão ocupado por classe B, e vice-versa (após a Fase 5). |
| Mods como dados + regras | Carregar definição de prédio de JSON externo sem tocar no Core. |

### Hipóteses de diferencial próprio
| Hipótese | Critério verificável |
|---|---|
| Globo + terreno real integrado | Escolher qualquer ponto no globo e jogar no terreno gerado, sem ferramenta externa. (Importar relevo real já existe em outros jogos via editor e ferramentas da comunidade; o diferencial está na integração e na água/costa.) |
| Identidade regional | O jogador reconhece o perfil ativo e distingue regras genéricas de regras estaduais específicas. |
| Plataforma regional orientada a dados | Core não conhece país. Nenhum valor regional hardcoded. |
| Economia por morador (pós-lançamento) | Painel mostra renda individual, aluguel e classe por unidade. |

### Composto (hipótese)
**Hipótese de posicionamento.** A combinação de terreno real, construção livre e editável, governança ligada ao mapa e desempenho acessível pode diferenciar o jogo. Avaliar em testes se o jogador consegue explicar quem uma obra beneficia e como as consequências afetam sua próxima decisão.
