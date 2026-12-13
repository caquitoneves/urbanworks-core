# URBANWORKS — CONEXÕES E INTERSEÇÕES

**Arquivo:** `03-conexoes-e-intersecoes.md`  
**Local:** `docs/produto/infraestrutura/`  
**Documento:** 03 — Catálogo de infraestrutura  
**Status:** Documento de especificação conceitual  
**Escopo:** Conexões viárias, interseções, cruzamentos, acessos, rampas, intercâmbios e transições entre infraestruturas.

---

# 1. OBJETIVO

Este documento especifica como o Urbanworks deverá representar as conexões entre diferentes infraestruturas de mobilidade.

O catálogo deverá contemplar desde cruzamentos urbanos simples até sistemas complexos de intercâmbio rodoviário, incluindo conexões entre:

- Ruas locais.
- Vias coletoras.
- Avenidas e arteriais.
- Rodovias e freeways.
- Ciclovias e caminhos compartilhados.
- Calçadas e rotas pedonais.
- Corredores de ônibus.
- Infraestrutura ferroviária e de light rail.
- Pontes, viadutos e túneis.
- Vias de serviço e acessos especializados.

O objetivo não é apenas permitir que duas vias se encontrem visualmente. É permitir que o jogador construa uma rede de infraestrutura geometricamente coerente, funcionalmente conectada e capaz de representar situações encontradas em cidades reais.

Uma conexão deverá ser compreendida como um conjunto de relações físicas, geométricas e operacionais.

## 1.1. Princípio central

**Uma interseção não é apenas um objeto visual colocado no encontro de duas ruas.**

Ela precisa representar:

1. Quais infraestruturas estão conectadas.
2. Como suas geometrias se encontram.
3. Quais movimentos são possíveis.
4. Quais movimentos são proibidos.
5. Como as faixas e os caminhos continuam.
6. Como os diferentes usuários atravessam o espaço.
7. Como os conflitos são controlados.
8. Quais restrições estruturais e geométricas existem.
9. Como a conexão se integra à rede de mobilidade.

## 1.2. Relação com os demais documentos

| Documento | Responsabilidade |
|---|---|
| `00-catalogo-mestre-infraestrutura.md` | Princípios, inventário e organização geral |
| `01-tipologias-e-referencias.md` | Tipologias reais e referências técnicas |
| `02-elementos-e-secoes-transversais.md` | Elementos físicos e composição transversal |
| `03-conexoes-e-intersecoes.md` | Geometria, conectividade e operação das conexões |
| `04-estruturas-especiais.md` | Pontes, viadutos, túneis e estruturas especializadas |
| `05-pacotes-regionais.md` | Variações regionais e configurações específicas |

Este documento não deverá duplicar o catálogo de elementos transversais nem especificar integralmente as estruturas especiais. Deverá definir como essas infraestruturas se conectam.

---

# 2. MODELO CONCEITUAL DE UMA CONEXÃO

O Urbanworks deverá separar conceitos que frequentemente aparecem misturados em editores simplificados.

Uma conexão pode possuir geometria, topologia, operação, controle de tráfego e estrutura física independentes.

## 2.1. Conceitos fundamentais

| Conceito | Responsabilidade |
|---|---|
| Nó de conexão | Representa um ponto de encontro ou conexão na rede |
| Segmento | Representa uma infraestrutura entre pontos de conexão |
| Conexão | Estabelece uma relação entre segmentos ou infraestruturas |
| Interseção | Representa uma área em que infraestruturas se cruzam ou encontram |
| Movimento | Representa uma trajetória permitida entre aproximações |
| Aproximação | Representa a chegada de uma infraestrutura à interseção |
| Travessia | Representa a passagem de um usuário por uma infraestrutura ou interseção |
| Conflito | Representa movimentos cujas trajetórias podem se interferir |
| Controle | Define prioridade, sinalização ou autorização de movimentos |
| Transição | Representa a mudança entre geometrias, perfis ou condições operacionais |
| Conexão especializada | Representa uma ligação com geometria ou comportamento específico |

Esses conceitos são uma organização funcional do domínio. Não determinam automaticamente nomes de classes, interfaces ou contratos de serialização.

## 2.2. Conectividade física e conectividade operacional

O sistema deverá distinguir duas situações:

**Conectividade física**

Duas infraestruturas possuem uma ligação geométrica ou estrutural.

Exemplo: uma rua termina em uma avenida.

**Conectividade operacional**

Os usuários podem efetivamente realizar determinados movimentos entre as infraestruturas.

Exemplo: uma rua encontra uma avenida, mas existe uma ilha física que impede a conversão à esquerda.

Uma conexão física não significa que todos os movimentos sejam permitidos.

Da mesma maneira, duas infraestruturas que se cruzam visualmente não necessariamente possuem conexão operacional.

Exemplo: uma via elevada cruza uma rua em nível inferior, sem qualquer ligação entre elas.

## 2.3. Cruzamento não significa conexão

O sistema deverá diferenciar:

- Encontro em nível.
- Cruzamento em níveis diferentes.
- Conexão física sem todos os movimentos permitidos.
- Cruzamento com passagem independente.
- Travessia de pedestres.
- Travessia cicloviária.
- Cruzamento ferroviário.
- Conexão estrutural entre segmentos.

Essa distinção é indispensável para evitar que o sistema crie conexões automáticas apenas porque duas geometrias se aproximam ou se cruzam.

---

# 3. INVENTÁRIO DE INTERSEÇÕES

As interseções deverão possuir um catálogo próprio de configurações geométricas.

As tipologias abaixo representam uma base de pesquisa e especificação. A existência de uma tipologia neste documento não significa que ela já esteja implementada.

## 3.1. Interseções convencionais

### A. Three-Leg Intersection

Interseção com três aproximações.

Variações:

- T-Intersection.
- Y-Intersection.
- Skewed T-Intersection.
- Skewed Y-Intersection.

Características:

- Três aproximações.
- Movimentos de conversão.
- Possibilidade de controle por prioridade ou semáforo.
- Possibilidade de travessias pedonais.
- Possibilidade de travessias cicloviárias.
- Geometria variável conforme o ângulo entre as aproximações.

A interseção em T não deverá ser tratada como uma simples terminação visual de uma rua. Deve representar as relações de circulação entre as aproximações.

### B. Four-Leg Intersection

Interseção com quatro aproximações.

Variações:

- Conventional Four-Way Intersection.
- Skewed Four-Way Intersection.
- Offset Four-Way Intersection.
- Staggered Intersection.

Características:

- Quatro aproximações.
- Movimentos de conversão à esquerda e à direita, quando permitidos.
- Movimentos de passagem.
- Possibilidade de semaforização.
- Possibilidade de canalização.
- Travessias de pedestres.
- Travessias cicloviárias.
- Possibilidade de canteiros e ilhas de refúgio.

A geometria deverá permitir aproximações não necessariamente ortogonais.

### C. Multi-Leg Intersection

Interseções com cinco ou mais aproximações.

Características:

- Múltiplas aproximações.
- Maior quantidade de movimentos potenciais.
- Necessidade de organização de conflitos.
- Possibilidade de canalização.
- Possibilidade de semaforização.
- Geometria irregular.
- Necessidade de validação operacional.

Não deverá existir uma limitação artificial de quatro aproximações no modelo conceitual.

O sistema poderá impor limites técnicos por desempenho ou legibilidade da interface, mas esses limites deverão ser decisões explícitas.

## 3.2. Interseções canalizadas

Interseções que utilizam elementos físicos ou geométricos para organizar movimentos.

Tipologias:

- Channelized Intersection.
- Offset Channelized Intersection.
- Divided Intersection.
- Median-Controlled Intersection.
- Turn-Lane Intersection.
- Flared Intersection.

Elementos associados:

- Ilhas direcionais.
- Ilhas de separação.
- Ilhas de refúgio.
- Faixas de conversão.
- Faixas de desaceleração.
- Áreas de espera.
- Separadores físicos.
- Áreas de canalização.

A composição deverá ser compatível com os elementos definidos no documento `02-elementos-e-secoes-transversais.md`.

## 3.3. Roundabouts e rotatórias

O catálogo deverá distinguir rotatórias modernas de configurações circulares simplificadas.

Tipologias:

- Single-Lane Roundabout.
- Multi-Lane Roundabout.
- Mini-Roundabout.
- Compact Roundabout.
- Urban Roundabout.
- Rural Roundabout.
- Turbo Roundabout.
- Signalized Roundabout.
- Neighborhood Traffic Circle.

Características relevantes:

- Geometria circular ou elíptica.
- Ilha central.
- Faixas circulatórias.
- Aproximações.
- Áreas de entrada e saída.
- Regras de prioridade.
- Travessias de pedestres.
- Travessias cicloviárias.
- Separação de fluxos.
- Compatibilidade com veículos de projeto.

### 3.3.1. Elementos específicos

- Central Island.
- Circulatory Roadway.
- Entry Lane.
- Exit Lane.
- Entry Splitter Island.
- Pedestrian Crossing.
- Bicycle Crossing.
- Truck Apron.
- Deflection Geometry.

### 3.3.2. Regras conceituais

A geometria deverá considerar:

- Quantidade de aproximações.
- Quantidade de faixas.
- Deflexão dos veículos.
- Continuidade das trajetórias.
- Compatibilidade dos raios de giro.
- Prioridade de circulação.
- Separação de movimentos.
- Travessias acessíveis.

Uma rotatória não deverá ser apenas uma ilha circular com uma rua ao redor. Sua geometria e operação precisam ser reconhecidas pelo sistema.

## 3.4. Interseções especiais

Tipologias adicionais:

- Offset Intersection.
- Split Intersection.
- Paired Intersections.
- Continuous Green T Intersection.
- Median U-Turn Intersection.
- Restricted Crossing U-Turn.
- Jughandle Intersection.
- Superstreet.
- Boulevard Intersection.
- Access-Controlled Intersection.

Essas tipologias deverão ser pesquisadas individualmente antes de receberem especificações definitivas.

Algumas dependem de regras operacionais e geometrias próprias, não sendo adequadamente representadas por uma interseção convencional com elementos decorativos adicionais.

---

# 4. MOVIMENTOS E TRAJETÓRIAS

A geometria de uma interseção deverá permitir representar movimentos individuais entre suas aproximações.

## 4.1. Movimentos básicos

Para veículos motorizados:

- Through Movement.
- Left Turn.
- Right Turn.
- U-Turn.
- Merge.
- Diverge.
- Lane Change.
- Yield Movement.
- Restricted Movement.

Para pedestres:

- Straight Crossing.
- Diagonal Crossing.
- Corner-to-Corner Crossing.
- Median Refuge Crossing.
- Raised Crossing.
- Grade-Separated Crossing.

Para bicicletas:

- Through Bicycle Movement.
- Left-Turn Bicycle Movement.
- Right-Turn Bicycle Movement.
- Protected Bicycle Movement.
- Two-Stage Turn.
- Shared Crossing.
- Separated Crossing.

Para transporte ferroviário:

- Through Rail Movement.
- Rail Crossing.
- Track Junction.
- Track Merge.
- Track Divergence.
- Track Switching.

A lista é um inventário conceitual. Os movimentos disponíveis deverão depender dos usuários e das infraestruturas conectadas.

## 4.2. Continuidade das faixas

A interseção deverá preservar a relação entre as faixas de entrada e saída.

O sistema deverá identificar:

- Faixas que continuam diretamente.
- Faixas que terminam.
- Faixas que se incorporam a outras.
- Faixas que se dividem.
- Faixas de conversão.
- Faixas exclusivas.
- Faixas compartilhadas.
- Faixas com restrição de movimento.

Uma interseção não deverá conectar automaticamente todas as faixas de uma aproximação a todas as faixas da outra.

A relação entre faixas deverá ser representada de maneira coerente com a geometria e a operação.

## 4.3. Trajetórias geométricas

Cada movimento poderá exigir uma trajetória própria.

Aspectos relevantes:

- Ponto de origem.
- Ponto de destino.
- Direção inicial.
- Direção final.
- Curvatura.
- Raio de giro.
- Continuidade geométrica.
- Área ocupada.
- Interferência com outros movimentos.
- Compatibilidade com o veículo ou usuário.

O sistema deverá evitar trajetórias que produzam:

- Curvas abruptas incompatíveis com o movimento.
- Sobreposição indevida de faixas.
- Interseções impossíveis entre trajetórias.
- Descontinuidade geométrica.
- Mudanças de direção incompatíveis.
- Travessias sem ligação física.

Os valores dimensionais e os limites de cada situação deverão vir de referências técnicas apropriadas e não de constantes universais arbitrárias.

## 4.4. Conflitos entre movimentos

O modelo deverá reconhecer que trajetórias diferentes podem ocupar a mesma região da interseção.

Categorias conceituais:

- Crossing Conflict.
- Merging Conflict.
- Diverging Conflict.
- Pedestrian-Vehicle Conflict.
- Bicycle-Vehicle Conflict.
- Rail-Vehicle Conflict.
- Opposing Left-Turn Conflict.

A identificação geométrica de conflitos não deverá ser confundida com a resolução operacional deles.

A camada de tráfego será responsável por determinar o comportamento dos agentes e a autorização dos movimentos conforme as regras de controle aplicáveis.

---

# 5. CONTROLE E PRIORIDADE DE CIRCULAÇÃO

A geometria e o controle deverão ser independentes.

Uma mesma configuração geométrica poderá receber diferentes formas de controle, desde que sejam tecnicamente compatíveis.

## 5.1. Interseções sem semáforo

Tipologias de controle:

- Uncontrolled Intersection.
- Yield-Controlled Intersection.
- Stop-Controlled Intersection.
- All-Way Stop.
- Two-Way Stop.
- Priority-Controlled Intersection.

O sistema deverá representar:

- Aproximações prioritárias.
- Aproximações subordinadas.
- Movimentos com obrigação de parada.
- Movimentos com obrigação de ceder passagem.
- Regras de prioridade.
- Restrições de conversão.

## 5.2. Interseções semaforizadas

O catálogo deverá permitir configurações de controle semafórico.

Tipologias:

- Conventional Signalized Intersection.
- Protected Left-Turn Signal.
- Protected-Permissive Left-Turn.
- Permissive Left-Turn.
- Pedestrian Signal.
- Bicycle Signal.
- Transit Signal Priority.
- Fully Actuated Signal.
- Coordinated Signal.

Elementos associados:

- Traffic Signal Head.
- Signal Pole.
- Signal Controller.
- Pedestrian Signal Head.
- Bicycle Signal Head.
- Detection Zone.
- Stop Line.
- Signalized Movement.
- Signal Phase.

A configuração física do semáforo não deverá determinar sozinha o comportamento do tráfego.

O sistema de tráfego deverá controlar as fases, autorizações, tempos e comportamento dos agentes.

## 5.3. Fases e movimentos

A estrutura conceitual deverá permitir relacionar:

- Fases semafóricas.
- Movimentos autorizados.
- Movimentos bloqueados.
- Movimentos conflitantes.
- Travessias de pedestres.
- Travessias cicloviárias.
- Prioridade de transporte coletivo.

Não deverá ser presumido que toda interseção semaforizada possui uma única configuração universal de fases.

## 5.4. Controle temporário e adaptativo

Tipologias candidatas:

- Adaptive Traffic Signal.
- Transit Signal Priority.
- Emergency Vehicle Preemption.
- Time-of-Day Signal Control.
- Temporary Signal Control.
- Construction Traffic Control.

A implementação desses comportamentos dependerá da evolução do sistema de tráfego e de seus respectivos domínios.

---

# 6. TRAVESSIAS DE PEDESTRES E CICLISTAS

As travessias deverão ser tratadas como conexões próprias dentro da rede de mobilidade.

Não deverão existir apenas como marcas visuais na superfície.

## 6.1. Travessias de pedestres

Tipologias:

- Marked Crosswalk.
- Unmarked Crossing.
- Signalized Crosswalk.
- Unsignalized Crosswalk.
- Raised Crosswalk.
- Midblock Crossing.
- High-Visibility Crosswalk.
- Pedestrian Refuge Crossing.
- Pedestrian Scramble.
- Grade-Separated Pedestrian Crossing.

Elementos associados:

- Crosswalk Marking.
- Stop Line.
- Curb Ramp.
- Detectable Warning Surface.
- Pedestrian Refuge Island.
- Pedestrian Signal.
- Accessible Pedestrian Signal.
- Median Refuge.
- Raised Crossing Platform.

## 6.2. Travessias cicloviárias

Tipologias:

- Conventional Bicycle Crossing.
- Protected Bicycle Crossing.
- Signalized Bicycle Crossing.
- Two-Stage Bicycle Crossing.
- Shared-Use Crossing.
- Sidepath Crossing.
- Grade-Separated Bicycle Crossing.

Elementos associados:

- Bicycle Crossing Marking.
- Bicycle Signal.
- Bicycle Waiting Area.
- Bicycle Refuge.
- Protected Corner.
- Bicycle Turn Area.
- Conflict Marking.

## 6.3. Continuidade das rotas

O sistema deverá verificar se uma rota pedonal ou cicloviária continua de maneira funcional após a interseção.

Exemplos de problemas:

- Ciclovia que termina sem conexão.
- Calçada interrompida por uma infraestrutura incompatível.
- Travessia que não alcança a calçada oposta.
- Rota acessível que termina em um obstáculo.
- Caminho compartilhado que se conecta a uma infraestrutura sem continuidade.
- Travessia cicloviária incompatível com o sentido permitido.

Uma conexão deverá ser avaliada pela continuidade real da rota, e não apenas pela proximidade entre seus elementos.

## 6.4. Acessibilidade

A acessibilidade deverá ser considerada desde o desenho da conexão.

Aspectos a verificar:

- Continuidade da rota acessível.
- Largura livre.
- Rampas de meio-fio.
- Inclinações.
- Superfícies.
- Áreas de espera.
- Ilhas de refúgio.
- Sinalização acessível.
- Travessias sem obstáculos.
- Conexão com paradas de transporte coletivo.

As especificações normativas e dimensionais deverão ser vinculadas ao pacote regional e às referências técnicas aplicáveis.

---

# 7. CONEXÕES ENTRE INFRAESTRUTURAS DE TRANSPORTE COLETIVO

O catálogo deverá representar conexões entre vias convencionais e infraestrutura de transporte coletivo.

## 7.1. Conexões de ônibus

Tipologias:

- Bus Lane Intersection.
- Bus-Only Movement.
- Queue Jump.
- Bus Gate.
- Busway Crossing.
- Median Busway Intersection.
- Curbside Busway Intersection.
- Bus Terminal Access.
- Bus Stop Access.

O sistema deverá considerar:

- Faixas exclusivas.
- Movimentos permitidos.
- Prioridade semafórica.
- Áreas de aproximação.
- Transições entre faixas.
- Conexões com terminais e estações.
- Interferência com pedestres e ciclistas.

## 7.2. Conexões ferroviárias

Tipologias:

- At-Grade Rail Crossing.
- Streetcar Intersection.
- Light Rail Intersection.
- Rail Junction.
- Rail-to-Road Crossing.
- Rail-to-Rail Crossing.
- Grade-Separated Rail Crossing.
- Rail Station Access.

Elementos e regras:

- Trilhos contínuos.
- Geometria de cruzamento.
- Aparelhos de mudança de via.
- Separação física.
- Sinalização ferroviária.
- Barreiras.
- Prioridade operacional.
- Plataformas.
- Áreas de embarque.
- Restrições de circulação.

## 7.3. Compatibilidade entre trilhos e vias

O encontro de trilhos com vias rodoviárias deverá ser tratado de acordo com o tipo de infraestrutura ferroviária.

O sistema deverá distinguir:

- Streetcar em tráfego misto.
- Streetcar em faixa exclusiva.
- Light rail em corredor segregado.
- Light rail em cruzamento em nível.
- Light rail em estrutura elevada.
- Light rail em túnel.
- Ferrovia convencional segregada.

Não se deverá aplicar a mesma regra de cruzamento a todos esses casos.

---

# 8. RAMPAS E CONEXÕES RODOVIÁRIAS ESPECIALIZADAS

Rampas e alças constituem sistemas de conexão especializados.

Não devem ser tratadas como simples segmentos de rua com sentido único.

## 8.1. Tipologias de rampas

Inventário inicial:

- On-Ramp.
- Off-Ramp.
- Entrance Ramp.
- Exit Ramp.
- Direct Connector Ramp.
- Semi-Direct Connector Ramp.
- Loop Ramp.
- Directional Ramp.
- Semi-Directional Ramp.
- Slip Ramp.
- Service Interchange Ramp.
- Collector-Distributor Connection.
- Frontage Road Connection.

Essas denominações podem representar funções ou configurações geométricas diferentes. A ficha definitiva de cada tipologia deverá esclarecer sua finalidade e evitar duplicidade conceitual.

## 8.2. Componentes de uma conexão por rampa

Uma conexão poderá envolver:

1. Via de origem.
2. Área de divergência.
3. Faixa de desaceleração, quando aplicável.
4. Rampa.
5. Trecho de transição.
6. Área de convergência.
7. Faixa de aceleração, quando aplicável.
8. Via de destino.

A composição exata dependerá do tipo de conexão.

## 8.3. Regras geométricas

A geometria deverá considerar:

- Curvatura horizontal.
- Geometria vertical.
- Inclinação.
- Transição de largura.
- Continuidade das faixas.
- Distância de visibilidade.
- Velocidade de projeto.
- Veículo de projeto.
- Espaço disponível.
- Compatibilidade com estruturas.
- Transições entre níveis.

Os parâmetros não deverão ser fixados por uma única configuração universal.

## 8.4. Acesso controlado

Freeways e outras infraestruturas de acesso controlado não deverão permitir acesso convencional direto a lotes.

Suas conexões deverão ocorrer por sistemas apropriados, como:

- Rampas de entrada.
- Rampas de saída.
- Intercâmbios.
- Vias coletoras-distribuidoras.
- Vias de serviço, quando aplicáveis.

A regra de acesso controlado deverá ser preservada mesmo quando o jogador personalizar a geometria.

---

# 9. INTERCÂMBIOS RODOVIÁRIOS

Os intercâmbios deverão possuir uma classificação própria, pois representam sistemas de conexão entre vias com fluxos, hierarquias e geometrias específicas.

O catálogo deverá contemplar configurações urbanas e rurais.

## 9.1. Diamond Interchange

Características:

- Rampas conectando a via principal à via secundária.
- Interseções nas extremidades das rampas.
- Configuração relativamente compacta.
- Possibilidade de diferentes controles nas interseções terminais.

Variações candidatas:

- Conventional Diamond.
- Tight Diamond.
- Compressed Diamond.
- Diverging Diamond.

## 9.2. Single-Point Urban Interchange

Características:

- Interseção central concentrando movimentos.
- Rampas conectadas à via principal.
- Operação coordenada dos movimentos.
- Geometria própria para o espaço urbano.

## 9.3. Cloverleaf Interchange

Características:

- Rampas em laço.
- Conexões entre vias em diferentes níveis.
- Grande área ocupada.
- Possibilidade de trechos de entrelaçamento.

Variações:

- Full Cloverleaf.
- Partial Cloverleaf.

## 9.4. Trumpet Interchange

Características:

- Configuração de três aproximações principais.
- Rampa em laço.
- Conexão adequada a determinados encontros entre rodovias.
- Possibilidade de diferentes orientações.

## 9.5. Directional Interchange

Características:

- Rampas direcionais.
- Conexões de maior fluidez geométrica.
- Estruturas em diferentes níveis.
- Ocupação e complexidade variáveis.

## 9.6. Semi-Directional Interchange

Características:

- Combinação de rampas direcionais e não direcionais.
- Curvaturas intermediárias.
- Geometria dependente dos movimentos principais.

## 9.7. Stack Interchange

Características:

- Múltiplos níveis.
- Rampas direcionais.
- Estruturas elevadas.
- Alta complexidade geométrica.
- Grande número de conexões especializadas.

## 9.8. Outros intercâmbios

O catálogo deverá manter espaço para:

- Three-Level Interchange.
- Four-Level Interchange.
- Urban Interchange.
- Rural Interchange.
- Hybrid Interchange.
- Diverging Diamond Interchange.
- Partial Cloverleaf.
- Single-Point Urban Interchange.

A classificação deverá evitar duplicar um mesmo conceito com nomes diferentes. Quando duas denominações representarem variações da mesma família, essa relação deverá ser documentada.

## 9.9. Componentes de um intercâmbio

Um intercâmbio poderá combinar:

- Rampas direcionais.
- Rampas em laço.
- Rampas semidirecionais.
- Rampas de entrada.
- Rampas de saída.
- Terminais de rampa.
- Viadutos.
- Pontes.
- Muros de contenção.
- Vias coletoras-distribuidoras.
- Trechos de entrelaçamento.
- Transições de faixa.
- Sinalização.

O intercâmbio deverá ser reconhecido como uma composição de componentes conectados, e não como um único objeto rígido e indivisível.

---

# 10. CONEXÕES E TRANSIÇÕES ENTRE FAIXAS

Além das interseções, o catálogo deverá representar transições que ocorrem ao longo de uma infraestrutura.

## 10.1. Transições de faixa

Inventário:

- Lane Merge.
- Lane Drop.
- Lane Addition.
- Auxiliary Lane.
- Lane Split.
- Lane Shift.
- Lane Transition.
- Lane Reduction.
- Lane Expansion.

Cada transição deverá preservar a continuidade operacional da via.

## 10.2. Áreas de convergência e divergência

Elementos:

- Merge Area.
- Diverge Area.
- Entrance Gore.
- Exit Gore.
- Ramp Terminal.
- Weaving Section.
- Auxiliary Lane Connection.

O sistema deverá distinguir a área geométrica de convergência ou divergência da regra operacional que determina como os veículos utilizam o espaço.

## 10.3. Weaving Sections

Trechos de entrelaçamento ocorrem quando movimentos de entrada e saída exigem mudanças de faixa em uma região compartilhada.

O catálogo deverá contemplar:

- Weaving Section.
- Collector-Distributor Road.
- Parallel Ramp Configuration.
- Lane Separation.
- Lane Continuity.

A simulação deverá considerar os conflitos e a interação entre os movimentos.

## 10.4. Aberturas e interrupções de separadores

Inventário:

- Median Opening.
- Median U-Turn Opening.
- Emergency Crossover.
- Access Opening.
- Restricted Median Opening.

Essas configurações deverão respeitar a função do separador e as regras de acesso da infraestrutura.

---

# 11. CONEXÕES COM VIAS LOCAIS, ACESSOS E PROPRIEDADES

O catálogo deverá contemplar conexões entre a rede viária e os acessos a propriedades.

## 11.1. Tipologias

- Driveway Connection.
- Residential Driveway.
- Commercial Driveway.
- Industrial Driveway.
- Shared Driveway.
- Service Access.
- Alley Connection.
- Frontage Road Access.
- Parking Access.
- Loading Access.
- Emergency Access.
- Restricted Access.

## 11.2. Regras de acesso

Cada infraestrutura deverá declarar as condições de acesso permitidas.

Possíveis condições:

- Acesso direto permitido.
- Acesso direto restrito.
- Acesso somente por via local.
- Acesso somente por via de serviço.
- Acesso somente para veículos autorizados.
- Acesso de emergência.
- Ausência de acesso direto.

## 11.3. Acessos em vias de maior hierarquia

Vias de acesso controlado não deverão receber entradas convencionais de propriedades.

Vias arteriais poderão possuir diferentes condições de acesso conforme a tipologia, o pacote regional e as regras aplicáveis.

A hierarquia funcional, isoladamente, não deverá determinar todas as regras de acesso.

## 11.4. Integração com lotes

A conexão com um lote deverá considerar:

- Ponto de acesso.
- Lado da via.
- Continuidade do acesso.
- Compatibilidade geométrica.
- Restrição de entrada e saída.
- Compatibilidade com a infraestrutura frontal.
- Necessidade de via de serviço.
- Regras de acesso da tipologia.

A relação entre lotes e infraestrutura deverá permanecer consistente com os sistemas territoriais e de construção do Urbanworks.

---

# 12. CRUZAMENTOS EM NÍVEIS DIFERENTES

O sistema deverá distinguir cruzamentos em nível de conexões em níveis diferentes.

## 12.1. Grade Separation

Uma infraestrutura pode atravessar outra sem conexão operacional.

Exemplos:

- Avenida sob ferrovia.
- Freeway sobre rua local.
- Ciclovia sobre rodovia.
- Caminho pedonal sob avenida.
- Linha ferroviária sobre via urbana.

O cruzamento deverá preservar a independência dos fluxos quando não existir ligação física entre eles.

## 12.2. Conexões entre níveis

Quando houver conexão entre níveis, ela deverá ser representada por uma estrutura de transição apropriada.

Exemplos:

- Rampas de acesso.
- Rampas de saída.
- Aproximações de ponte.
- Acessos a túneis.
- Conexões de viadutos.
- Transições de infraestrutura elevada.

## 12.3. Independência entre conectividade e elevação

A diferença de elevação não deverá ser utilizada como único critério para determinar se duas infraestruturas estão conectadas.

A conectividade deverá ser explícita.

O sistema deverá evitar:

- Conexões acidentais entre vias em níveis diferentes.
- Colisões visuais entre superfícies independentes.
- Travessias de faixas sem ligação geométrica.
- Continuidade de tráfego através de estruturas que não possuem conexão.

A representação estrutural detalhada deverá ser especificada em `04-estruturas-especiais.md`.

---

# 13. COMPATIBILIDADE ENTRE CONEXÕES E INFRAESTRUTURAS

Nem toda conexão deverá ser permitida entre quaisquer tipologias.

O sistema deverá avaliar a compatibilidade considerando diferentes dimensões.

## 13.1. Compatibilidade física

Verificar:

- Geometria.
- Largura.
- Curvatura.
- Elevação.
- Inclinação.
- Continuidade.
- Espaço disponível.
- Estrutura física.

## 13.2. Compatibilidade operacional

Verificar:

- Sentido de circulação.
- Usuários permitidos.
- Hierarquia funcional.
- Restrições de acesso.
- Movimentos autorizados.
- Velocidade operacional.
- Prioridade.
- Tipo de controle.

## 13.3. Compatibilidade de mobilidade

Verificar:

- Continuidade pedonal.
- Continuidade cicloviária.
- Compatibilidade ferroviária.
- Conexão com transporte coletivo.
- Compatibilidade de veículos.
- Travessias.
- Acessibilidade.

## 13.4. Compatibilidade estrutural

Verificar:

- Níveis.
- Apoios.
- Estruturas de transição.
- Muros de contenção.
- Tabuleiros.
- Portais.
- Limitações físicas.
- Compatibilidade entre estruturas.

## 13.5. Resultado da validação

A validação deverá produzir resultados compreensíveis.

Exemplos:

- Conexão válida.
- Conexão válida com restrições.
- Conexão incompleta.
- Movimento incompatível.
- Geometria inválida.
- Continuidade interrompida.
- Estrutura necessária.
- Conexão não permitida.

O jogador deverá receber explicações que identifiquem a causa do problema e, quando possível, indiquem como corrigi-lo.

---

# 14. EXPERIÊNCIA DO JOGADOR

A construção e edição de conexões deverão seguir o princípio mouse-first do Urbanworks.

O jogador não deverá precisar memorizar comandos de teclado para realizar operações essenciais.

## 14.1. Construção automática assistida

Ao aproximar uma infraestrutura de outra, o editor poderá identificar possibilidades de conexão.

Possibilidades:

- Conectar ao segmento existente.
- Criar uma interseção.
- Criar uma terminação.
- Criar uma conexão especializada.
- Manter o cruzamento independente.
- Criar uma transição entre níveis.

A sugestão automática não deverá confirmar conexões incompatíveis sem validação.

## 14.2. Edição direta

O jogador deverá poder:

- Selecionar uma conexão.
- Alterar sua geometria.
- Ajustar aproximações.
- Editar movimentos.
- Adicionar ou remover conexões.
- Alterar o tipo de interseção.
- Ajustar travessias.
- Configurar prioridades.
- Editar rampas.
- Ajustar transições.
- Desfazer e refazer alterações.

## 14.3. Feedback visual

A interface deverá distinguir visualmente:

- Conexão válida.
- Conexão incompleta.
- Conexão inválida.
- Movimento permitido.
- Movimento proibido.
- Conflito geométrico.
- Travessia interrompida.
- Estrutura necessária.
- Conexão em nível diferente.

A apresentação visual deverá respeitar a direção de arte geral do Urbanworks, sem substituir a clareza funcional por efeitos visuais.

## 14.4. Complexidade progressiva

O sistema deverá permitir que o jogador comece com conexões simples e avance para configurações mais complexas.

Exemplo de progressão:

1. Conexão entre duas vias.
2. Interseção em T.
3. Interseção de quatro aproximações.
4. Interseção canalizada.
5. Interseção semaforizada.
6. Rotatória.
7. Conexão de via expressa.
8. Intercâmbio rodoviário.
9. Sistema complexo de múltiplos níveis.

A interface deverá apresentar opções compatíveis com o contexto selecionado, evitando expor todas as configurações especializadas de uma vez.

---

# 15. REQUISITOS DE ARQUITETURA

Esta seção define responsabilidades conceituais. Não determina a criação imediata de classes, sistemas ou serviços sem auditoria da arquitetura existente.

## 15.1. Core

O Core deverá ser responsável pelas regras de domínio relacionadas a:

- Conectividade.
- Validade das conexões.
- Relações entre segmentos.
- Continuidade de faixas.
- Movimentos permitidos.
- Restrições geométricas.
- Compatibilidade entre infraestruturas.
- Relações entre níveis.
- Regras de acesso.

As regras de domínio não deverão depender da interface Unity ou de elementos visuais.

## 15.2. Domínio de tráfego

O domínio de tráfego deverá ser responsável pelos comportamentos dinâmicos relacionados a:

- Fluxos.
- Prioridade.
- Semáforos.
- Movimentos autorizados.
- Conflitos entre agentes.
- Filas.
- Convergências.
- Divergências.
- Comportamento de veículos e usuários.

A geometria da conexão deverá fornecer informações ao sistema de tráfego, mas não assumir a responsabilidade por simular todos esses comportamentos.

## 15.3. Presentation

A camada de apresentação deverá:

- Exibir conexões.
- Representar aproximações.
- Apresentar movimentos.
- Exibir travessias.
- Mostrar problemas de validação.
- Disponibilizar ferramentas de edição.
- Comunicar o estado da operação.

A apresentação não deverá manter regras de conectividade paralelas às regras do Core.

## 15.4. Unity

A integração com Unity deverá cuidar de:

- Entrada do mouse.
- Seleção visual.
- Pré-visualização geométrica.
- Manipulação de alças.
- Renderização de conexões.
- Gizmos.
- Feedback visual.
- Atualização da cena.

A Unity não deverá se tornar proprietária das regras de conectividade.

## 15.5. Dados e extensibilidade

O catálogo deverá permitir que novas configurações sejam adicionadas por dados quando utilizarem comportamentos já suportados.

Entretanto, novas conexões poderão exigir evolução do Core.

Exemplos:

| Evolução | Necessidade provável |
|---|---|
| Nova configuração de interseção com regras existentes | Dados e apresentação |
| Nova combinação de movimentos existentes | Dados e validação |
| Novo tipo de rampa com geometria suportada | Dados e configuração |
| Nova regra de conectividade | Evolução do Core |
| Novo comportamento de tráfego | Evolução do domínio de tráfego |
| Nova estrutura de conexão em níveis diferentes | Evolução do sistema estrutural |
| Novo mecanismo de mudança de via ferroviária | Evolução do sistema ferroviário |

Não deverá ser prometida extensibilidade exclusivamente por JSON para comportamentos que ainda não existem no motor.

---

# 16. PERSISTÊNCIA E COMPATIBILIDADE

As conexões deverão ser persistidas de maneira consistente com a arquitetura de dados existente.

A especificação definitiva deverá considerar:

- Identidade estável.
- Referências aos segmentos conectados.
- Relações entre aproximações.
- Movimentos e restrições.
- Tipo de conexão.
- Informações geométricas necessárias.
- Controle associado, quando aplicável.
- Relações estruturais.
- Versão do formato persistido.

## 16.1. Integridade referencial

O sistema deverá impedir referências inválidas a segmentos inexistentes ou removidos.

Também deverá tratar corretamente:

- Remoção de um segmento conectado.
- Divisão de um segmento.
- União de segmentos.
- Alteração de geometria.
- Alteração de perfil.
- Alteração de nível.
- Remoção de uma interseção.

As consequências de cada operação deverão ser explícitas e testáveis.

## 16.2. Compatibilidade de versões

A evolução do catálogo não deverá invalidar silenciosamente conexões de cidades já salvas.

Os testes deverão contemplar:

- Carregamento de cidades antigas.
- Persistência de conexões novas.
- Referências ausentes.
- Tipologias desconhecidas.
- Conexões incompletas.
- Migrações de formato.
- Preservação de dados não modificados.

Os detalhes de serialização e migração deverão respeitar os ADRs e os contratos já existentes.

---

# 17. TESTES E VALIDAÇÃO

A qualidade das conexões não poderá ser avaliada apenas pela existência de objetos na cena.

Deverão existir verificações de domínio, geometria, operação e apresentação.

## 17.1. Testes de conectividade

- Conexão entre dois segmentos compatíveis.
- Rejeição de conexão incompatível.
- Cruzamento sem conexão operacional.
- Conexão entre níveis diferentes.
- Remoção de segmento conectado.
- Alteração de geometria.
- Preservação de referências.

## 17.2. Testes geométricos

- Continuidade de trajetórias.
- Curvatura.
- Aproximações.
- Transições.
- Sobreposição indevida.
- Faixas interrompidas.
- Movimentos incompatíveis.
- Compatibilidade de largura.
- Geometria de rampas.
- Conexões de múltiplas aproximações.

## 17.3. Testes operacionais

- Movimentos permitidos.
- Movimentos proibidos.
- Prioridade.
- Controle semafórico.
- Travessias.
- Acesso controlado.
- Continuidade cicloviária.
- Continuidade pedonal.
- Conexões ferroviárias.

## 17.4. Testes de apresentação

A validação visual deverá contemplar cenas representativas de:

1. Interseção em T.
2. Interseção de quatro aproximações.
3. Interseção oblíqua.
4. Interseção canalizada.
5. Rotatória.
6. Travessia pedonal.
7. Travessia cicloviária.
8. Cruzamento ferroviário.
9. Entrada e saída de freeway.
10. Diamond Interchange.
11. Cloverleaf Interchange.
12. Conexão em níveis diferentes.

A validação deverá verificar:

- Continuidade visual.
- Ausência de lacunas.
- Ausência de sobreposições indevidas.
- Qualidade das transições.
- Alinhamento das faixas.
- Clareza dos movimentos.
- Legibilidade da sinalização.
- Integração com o terreno.
- Qualidade da experiência de edição.

Uma conexão não deverá ser considerada validada apenas porque passou em testes automatizados.

---

# 18. CLASSIFICAÇÃO E MATURIDADE DO CATÁLOGO

Cada tipologia de conexão deverá possuir uma classificação de maturidade.

## 18.1. Classificação de implementação

| Classificação | Significado |
|---|---|
| Perfil de conexão | Configuração predefinida de uma conexão |
| Variação geométrica | Alteração de uma configuração existente |
| Elemento de conexão | Componente reutilizável |
| Sistema especializado | Conexão com geometria ou comportamento próprio |
| Controle especializado | Sistema próprio de autorização ou prioridade |
| Pesquisa pendente | Tipologia identificada, mas ainda sem especificação suficiente |

## 18.2. Níveis de maturidade

| Nível | Critério |
|---|---|
| L0 — Identificada | Nome e finalidade conhecidos |
| L1 — Pesquisada | Referências reais e fontes identificadas |
| L2 — Especificada | Geometria, movimentos e regras documentados |
| L3 — Modelada | Representação conceitual validada |
| L4 — Implementada | Disponível no Urbanworks |
| L5 — Validada | Testes técnicos e validação visual concluídos |

A inclusão de uma tipologia no catálogo não significa que ela esteja disponível no jogo.

Um modelo visual sem conectividade funcional não deverá ser classificado como implementação completa.

---

# 19. REFERÊNCIAS TÉCNICAS PRIORITÁRIAS

A pesquisa das conexões deverá utilizar referências técnicas compatíveis com a tipologia e com o contexto regional.

Fontes prioritárias já identificadas no catálogo mestre:

## 19.1. NACTO — Urban Street Design Guide

https://nacto.org/publication/urban-street-design-guide/

Referência para:

- Interseções urbanas.
- Ruas compartilhadas.
- Desenho de travessias.
- Rotatórias e configurações urbanas.
- Canalização.
- Infraestrutura pedonal e cicloviária.

## 19.2. NACTO — Urban Bikeway Design Guide

https://nacto.org/publication/urban-bikeway-design-guide/

Referência para:

- Travessias cicloviárias.
- Interseções protegidas.
- Continuidade de ciclovias.
- Transições.
- Movimentos de bicicletas.

## 19.3. NACTO — Transit Street Design Guide

https://nacto.org/publication/transit-street-design-guide/

Referência para:

- Interseções de corredores de ônibus.
- Prioridade de transporte coletivo.
- Streetcars.
- Light Rail.
- Conexões entre infraestrutura de transporte coletivo e vias urbanas.

## 19.4. FHWA — Manual on Uniform Traffic Control Devices

https://mutcd.fhwa.dot.gov/

Referência para:

- Sinalização.
- Marcação viária.
- Semáforos.
- Travessias.
- Controle de tráfego.
- Sinalização ferroviária.

## 19.5. FHWA — Highway Design

https://highways.fhwa.dot.gov/federal-lands/pddm/highway-design

Referência para:

- Geometria horizontal.
- Geometria vertical.
- Interseções.
- Rampas.
- Distância de visibilidade.
- Projeto rodoviário.

## 19.6. FHWA — Highway Functional Classification

https://www.fhwa.dot.gov/Policyinformation/hpms/fieldmanual/page07.cfm

Referência para compreender a hierarquia funcional das vias conectadas.

A classificação funcional não deverá ser utilizada isoladamente para determinar a geometria de uma conexão.

## 19.7. U.S. Access Board — PROWAG

https://www.access-board.gov/prowag/

Referência para:

- Rotas acessíveis.
- Travessias.
- Rampas.
- Sinais acessíveis.
- Áreas de espera.
- Continuidade pedonal.

## 19.8. Pesquisa específica de intercâmbios

A pesquisa de intercâmbios deverá priorizar manuais e desenhos técnicos oficiais de departamentos estaduais de transporte dos Estados Unidos, além de publicações federais aplicáveis.

Deverão ser reunidas referências para:

- Diamond.
- Partial Cloverleaf.
- Full Cloverleaf.
- Trumpet.
- Directional.
- Semi-Directional.
- Single-Point Urban Interchange.
- Diverging Diamond.
- Stack Interchange.

Fotografias aéreas e imagens de cidades reais poderão complementar o material, mas não substituir desenhos técnicos e referências geométricas.

---

# 20. PENDÊNCIAS E DECISÕES FUTURAS

Os pontos abaixo deverão ser aprofundados antes de serem tratados como especificações definitivas.

1. Definir o modelo geométrico definitivo de aproximações e movimentos.
2. Definir como a continuidade de faixas será representada na arquitetura existente.
3. Definir os critérios de identificação de conflitos entre movimentos.
4. Definir o relacionamento entre conexões e o sistema de tráfego.
5. Definir como interseções serão criadas automaticamente durante a construção.
6. Definir quais conexões poderão ser editadas livremente pelo jogador.
7. Definir o comportamento de conexões após a divisão ou união de segmentos.
8. Definir a representação de rotatórias com múltiplas faixas.
9. Definir a estratégia de construção de intercâmbios complexos.
10. Definir como a conectividade entre níveis será validada.
11. Definir a integração entre travessias e rotas acessíveis.
12. Definir a integração entre conexões ferroviárias e o sistema de trilhos.
13. Definir os critérios de compatibilidade regional.
14. Definir a estratégia de persistência e migração.
15. Definir quais tipologias serão priorizadas na primeira implementação.

Essas pendências não representam decisões aprovadas nem exigem a implementação imediata de todos os sistemas descritos.

---

# 21. DIRETRIZ FINAL

O sistema de conexões deverá permitir que o Urbanworks represente redes de mobilidade reais com profundidade geométrica e funcional.

O catálogo não deverá limitar-se a interseções convencionais ou a alguns modelos predefinidos.

Deverá contemplar conexões urbanas, rodoviárias, pedonais, cicloviárias, ferroviárias e estruturais, mantendo espaço para expansão regional e evolução tecnológica.

O jogador deverá conseguir construir desde uma pequena rua residencial até redes viárias complexas, com rotatórias, vias arteriais, rampas, intercâmbios e estruturas em diferentes níveis.

A precisão deverá ser construída a partir da combinação de:

- Geometria coerente.
- Conectividade explícita.
- Continuidade de circulação.
- Movimentos corretamente definidos.
- Restrições operacionais.
- Acessibilidade.
- Compatibilidade estrutural.
- Referências técnicas.
- Validação visual.

**O Urbanworks não deverá apenas permitir que duas ruas se encontrem. Deverá permitir que o jogador construa, compreenda e controle como uma rede urbana inteira se conecta e funciona.**
