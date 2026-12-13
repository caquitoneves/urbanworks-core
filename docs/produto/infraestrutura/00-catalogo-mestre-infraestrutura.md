# URBANWORKS — CATÁLOGO MESTRE DE INFRAESTRUTURA VIÁRIA E MOBILIDADE

**Identificador:** `DOC-URB-INFRA-001`  
**Versão:** 0.1 — Inventário e diretrizes de produto  
**Data:** 13/12/2026  
**Escopo inicial:** US-First  
**Status:** Documento-base de pesquisa e referência de produto  
**Natureza:** Documento estratégico e técnico, subordinado ao Plano Estratégico, Modelo de Produto, Sistemas, ADRs e Roadmap oficial do Urbanworks.

---

# 1. Propósito

O Urbanworks pretende oferecer uma experiência de construção e simulação urbana capaz de representar infraestrutura real com elevado grau de fidelidade geométrica, funcional e visual.

O catálogo de infraestrutura não deve ser tratado como uma coleção limitada de modelos predefinidos. Deve constituir uma biblioteca abrangente, extensível e modular, capaz de representar diferentes configurações encontradas em cidades, regiões metropolitanas, áreas rurais e sistemas de transporte.

O objetivo é permitir que jogadores:

- Construam cidades fictícias com infraestrutura coerente.
- Reproduzam cidades e bairros reais com precisão.
- Recriem ruas, avenidas, rodovias e redes de transporte.
- Personalizem dimensões e composições de infraestrutura.
- Construam conexões complexas entre diferentes hierarquias viárias.
- Desenvolvam redes de transporte coletivo, cicloviário e pedonal.
- Representem infraestrutura em superfície, elevada e subterrânea.
- Modifiquem e reconstruam infraestruturas ao longo do desenvolvimento da cidade.

O catálogo deverá atender tanto ao jogador casual, que utiliza modelos prontos, quanto ao jogador avançado, que deseja controlar individualmente os componentes da infraestrutura.

**Princípio central: o jogador deve adaptar a infraestrutura à cidade que deseja construir, e não adaptar a cidade às limitações do catálogo.**

# 2. Premissas fundamentais

## 2.1. Não existe um limite fixo de perfis

Os 17 perfis inicialmente levantados para o editor viário representam apenas uma amostra inicial de tipologias.

Esse número não estabelece:

- Quantidade máxima de perfis.
- Quantidade definitiva de tipologias.
- Limite de variações dimensionais.
- Limite de configurações de seção transversal.
- Limite de pacotes regionais.

O catálogo deverá crescer conforme a pesquisa identificar novas tipologias e necessidades de representação.

A arquitetura não poderá depender de uma quantidade predeterminada de perfis.

## 2.2. Catálogo completo não significa centenas de modelos redundantes

É necessário distinguir:

1. Tipologias de infraestrutura.
2. Perfis predefinidos.
3. Variações de composição.
4. Configurações operacionais.
5. Estruturas e condições de elevação.
6. Sistemas de conexão.
7. Elementos modulares.

Por exemplo, uma avenida dividida com estacionamento, ciclovia protegida e corredor central de ônibus não precisa necessariamente constituir uma implementação independente de uma avenida dividida com outra composição.

O sistema deverá permitir composições reutilizáveis.

Entretanto, quando uma infraestrutura exigir comportamento, geometria ou regras próprias, ela deverá ser representada por um sistema específico, e não forçada a caber em um perfil convencional.

## 2.3. Precisão dimensional

A personalização deverá permitir controlar dimensões relevantes individualmente.

Exemplos:

- Largura das faixas.
- Largura de calçadas.
- Largura de acostamentos.
- Largura de ciclovias.
- Largura de faixas de estacionamento.
- Dimensões de canteiros.
- Largura de buffers.
- Largura de corredores ferroviários.
- Dimensões de plataformas.
- Altura de meios-fios e elementos de separação, quando aplicável.

Os valores deverão ter referências técnicas identificáveis.

Não se deve confundir uma dimensão encontrada em um projeto específico com um padrão universal norte-americano.

## 2.4. US-First

A primeira biblioteca regional terá como referência a infraestrutura norte-americana.

Isso significa contemplar:

- Nomenclaturas utilizadas nos Estados Unidos.
- Tipologias urbanas e suburbanas.
- Classificação funcional da FHWA.
- Infraestrutura rodoviária federal, estadual e municipal.
- Sistemas de transporte coletivo norte-americanos.
- Instalações cicloviárias e pedonais.
- Sinalização e controle de tráfego.
- Referências de acessibilidade.
- Particularidades de áreas rurais, industriais e metropolitanas.

O modelo deverá permitir a criação futura de pacotes regionais para outros países.

**US-First não significa US-only.**

# 3. Organização conceitual do catálogo

O catálogo será organizado em dez grandes famílias.

| Código | Família |
|---|---|
| INF-01 | Ruas locais e residenciais |
| INF-02 | Ruas comerciais e coletoras |
| INF-03 | Avenidas e vias arteriais |
| INF-04 | Rodovias e vias de acesso controlado |
| INF-05 | Estacionamento e infraestrutura de meio-fio |
| INF-06 | Transporte coletivo e infraestrutura ferroviária |
| INF-07 | Infraestrutura cicloviária e pedonal |
| INF-08 | Conexões rodoviárias e interseções |
| INF-09 | Estruturas especiais e infraestrutura em diferentes níveis |
| INF-10 | Infraestrutura regional, industrial e de uso especial |

As famílias são categorias de organização, não necessariamente categorias de implementação no código.

Uma infraestrutura poderá utilizar elementos de mais de uma família.

---

# 4. INVENTÁRIO MESTRE DE TIPOLOGIAS

O inventário abaixo estabelece a cobertura que deverá ser pesquisada e avaliada para o produto.

A presença de uma tipologia neste inventário significa que ela deverá ser considerada no levantamento de referências e requisitos. Não significa que todas as suas variantes já tenham dimensões definitivas ou estejam implementadas.

## INF-01 — Ruas locais e residenciais

**Objetivo:** representar a infraestrutura cotidiana dos bairros, desde áreas históricas densas até bairros suburbanos de baixa densidade.

### 1. Ruas residenciais convencionais

- Rua residencial de mão dupla.
- Rua residencial de mão única.
- Rua residencial estreita.
- Rua residencial larga.
- Rua residencial com estacionamento paralelo em um lado.
- Rua residencial com estacionamento paralelo nos dois lados.
- Rua residencial com faixa central de conversão, quando aplicável.
- Rua residencial com canteiro central.
- Rua residencial com arborização lateral.
- Rua residencial com faixa verde entre calçada e pista.
- Rua residencial com calçadas assimétricas.
- Rua residencial sem calçada em um ou ambos os lados.
- Rua residencial com infraestrutura cicloviária.
- Rua residencial com acesso direto a garagens.

### 2. Ruas de baixa velocidade e compartilhadas

- Residential Shared Street.
- Commercial Shared Street.
- Yield Street.
- Woonerf-inspired Shared Street.
- Pedestrian-priority Street.
- Traffic-calmed Neighborhood Street.
- Neighborhood Green Street.

Essas tipologias poderão exigir regras de velocidade, prioridade, circulação e desenho urbano próprias.

### 3. Configurações de bairro

- Cul-de-sac.
- Dead-end Street.
- Loop Street.
- Crescent Street.
- Curvilinear Residential Street.
- Grid Neighborhood Street.
- Narrow Historic Street.
- Alley-access Residential Street.

### 4. Ruas e passagens de serviço

- Residential Alley.
- Commercial Alley.
- Service Alley.
- Rear-access Lane.
- Utility Access Road.
- Shared Service Lane.

Alley não deve ser confundida com uma rua residencial convencional: sua função, largura, acesso e relação com os lotes são diferentes.

## INF-02 — Ruas comerciais e coletoras

**Objetivo:** representar vias que conectam bairros, concentram comércio, distribuem tráfego e articulam atividades urbanas.

### 1. Ruas comerciais

- Neighborhood Main Street.
- Downtown Main Street.
- Commercial One-Way Street.
- Commercial Two-Way Street.
- Mixed-Use Street.
- Retail Street.
- Entertainment District Street.
- Historic Commercial Street.
- Pedestrian-Oriented Commercial Street.
- Commercial Shared Street.

### 2. Ruas coletoras

- Minor Collector Street.
- Major Collector Street.
- Residential Collector.
- Commercial Collector.
- Industrial Collector.
- Neighborhood Connector.
- Collector Boulevard.
- One-Way Collector.
- Two-Way Collector.
- Collector with Parking.
- Collector with Protected Bike Lanes.
- Collector with Transit Priority.

### 3. Ruas comerciais com configurações especiais

- Main Street com estacionamento paralelo.
- Main Street com estacionamento diagonal.
- Main Street com estacionamento perpendicular.
- Main Street com áreas de carga e descarga.
- Main Street com calçadas ampliadas.
- Main Street com parklets.
- Main Street com canteiros e arborização.
- Main Street com corredor de ônibus.
- Main Street com streetcar.
- Main Street com circulação restrita de automóveis.

### 4. Ruas industriais e logísticas

- Industrial Street.
- Industrial Collector.
- Warehouse Access Street.
- Freight Access Road.
- Loading Access Street.
- Truck Route.
- Industrial Service Road.

Essas vias deverão considerar a geometria de veículos pesados, áreas de manobra e restrições de acesso.

## INF-03 — Avenidas e vias arteriais

**Objetivo:** representar os principais corredores urbanos, incluindo avenidas comerciais, boulevards, vias arteriais e corredores de mobilidade.

### 1. Arteriais não divididas

- Two-Lane Urban Arterial.
- Four-Lane Undivided Arterial.
- Five-Lane Arterial with Center Turn Lane.
- Six-Lane Undivided Arterial.
- Urban Arterial with Parking.
- Urban Arterial with Protected Bike Lanes.
- Arterial with Bus Lanes.
- Arterial with Commercial Frontage.
- Arterial with Restricted Access.

### 2. Arteriais divididas

- Divided Urban Arterial.
- Four-Lane Divided Arterial.
- Six-Lane Divided Arterial.
- Eight-Lane Divided Arterial.
- Arterial with Raised Median.
- Arterial with Landscaped Median.
- Arterial with Barrier Median.
- Arterial with Turn Pockets.
- Arterial with Service Roads.
- Arterial with Frontage Roads.

### 3. Avenidas de mão única

- Three-Lane One-Way Arterial.
- Four-Lane One-Way Arterial.
- Multi-Lane One-Way Avenue.
- Paired One-Way Arterials.
- One-Way Downtown Thoroughfare.
- One-Way Commercial Avenue.

### 4. Boulevards e parkways

- Urban Boulevard.
- Grand Boulevard.
- Residential Boulevard.
- Commercial Boulevard.
- Divided Boulevard.
- Landscaped Boulevard.
- Transit Boulevard.
- Parkway.
- Scenic Urban Parkway.
- Limited-Access Parkway.

### 5. Corredores arteriais especiais

- Arterial with Center Busway.
- Arterial with Side Busway.
- Arterial with Light Rail.
- Arterial with Streetcar.
- Arterial with Center-Running Transit.
- Arterial with Parallel Transitway.
- Arterial with Separated Cycle Track.
- Arterial with Shared-Use Path.
- Arterial with Pedestrian Promenade.

## INF-04 — Rodovias e vias de acesso controlado

**Objetivo:** representar a rede rodoviária regional e nacional, desde estradas rurais até freeways metropolitanas.

### 1. Estradas rurais

- Rural Local Road.
- Rural Collector Road.
- Rural Major Collector.
- Rural Minor Collector.
- Rural Arterial.
- Two-Lane Rural Highway.
- Three-Lane Rural Highway.
- Rural Highway with Passing Lane.
- Rural Highway with Climbing Lane.
- Rural Highway with Shoulders.
- Rural Divided Highway.
- Scenic Rural Road.
- Mountain Road.
- Agricultural Access Road.

### 2. Highways

- Two-Lane Highway.
- Four-Lane Highway.
- Divided Highway.
- Undivided Highway.
- Limited-Access Highway.
- Highway with Frontage Roads.
- Highway with Auxiliary Lanes.
- Highway with Climbing Lanes.
- Highway with Weaving Sections.

### 3. Expressways

- Urban Expressway.
- Suburban Expressway.
- Rural Expressway.
- Divided Expressway.
- Undivided Expressway.
- Elevated Expressway.
- Depressed Expressway.
- Expressway with Frontage Roads.
- Expressway with Collector-Distributor Roads.

### 4. Freeways

- Two-Lane Directional Freeway.
- Four-Lane Freeway.
- Six-Lane Freeway.
- Eight-Lane Freeway.
- Multi-Lane Urban Freeway.
- Suburban Freeway.
- Rural Freeway.
- Interstate Freeway.
- Freeway with Auxiliary Lanes.
- Freeway with Collector-Distributor Lanes.
- Freeway with Managed Lanes.
- Freeway with HOV Lanes.
- Freeway with HOT Lanes.
- Freeway with Reversible Lanes.
- Freeway with Truck Lanes, where applicable.
- Freeway with Frontage Roads.

### 5. Infraestrutura de acostamento e segurança

- Standard Shoulder.
- Paved Shoulder.
- Gravel Shoulder.
- Emergency Stopping Lane.
- Shoulder with Rumble Strips.
- Median Barrier.
- Roadside Barrier.
- Guardrail.
- Clear Zone.
- Emergency Pull-Off Area.

As configurações deverão ser compatíveis com a hierarquia e a função da rodovia.

## INF-05 — Estacionamento e infraestrutura de meio-fio

**Objetivo:** permitir a representação precisa da relação entre pista, estacionamento, acesso comercial, embarque, desembarque e atividades de calçada.

### 1. Estacionamento paralelo

- Parallel Parking — One Side.
- Parallel Parking — Both Sides.
- Parallel Parking — One-Way Street.
- Parallel Parking — Protected Cycle Track Adjacent.
- Parallel Parking — Loading Zone Integration.

### 2. Estacionamento angular

- 30-Degree Angled Parking.
- 45-Degree Angled Parking.
- 60-Degree Angled Parking.
- 90-Degree Perpendicular Parking.
- Back-In Angled Parking.
- Front-In Angled Parking.

A disponibilidade e a geometria deverão respeitar o sentido de circulação, a manobra de entrada e saída, a visibilidade e a largura necessária.

### 3. Gestão do meio-fio

- Loading Zone.
- Commercial Loading Zone.
- Passenger Pick-Up Zone.
- Passenger Drop-Off Zone.
- Bus Stop Curb.
- Taxi Stand.
- Ride-Hailing Pick-Up Zone.
- Accessible Parking.
- Short-Term Parking.
- Delivery Zone.
- Emergency Access Curb.
- Valet Zone.
- Parklet Zone.

### 4. Elementos de calçada

- Curb Extension.
- Bulb-Out.
- Bus Bulb.
- Pedestrian Refuge Island.
- Raised Crossing.
- Curb Ramp.
- Detectable Warning Surface.
- Street Furniture Zone.
- Tree Pit.
- Bioswale.
- Planter Strip.
- Streetlight Zone.

O meio-fio deverá ser tratado como infraestrutura funcional, não apenas como limite visual da calçada.

## INF-06 — Transporte coletivo e infraestrutura ferroviária

**Objetivo:** representar corredores de transporte coletivo com diferentes níveis de segregação, capacidade e integração urbana.

### 1. Infraestrutura de ônibus

- Shared Bus Lane.
- Curbside Bus Lane.
- Offset Bus Lane.
- Center-Running Bus Lane.
- Median Bus Lane.
- Contraflow Bus Lane.
- Peak-Only Bus Lane.
- Bus-Bike Shared Lane.
- Dedicated Busway.
- Median Busway.
- BRT Corridor.
- Bus Rapid Transit with Passing Lanes.
- Bus Terminal Access Road.
- Bus Station Approach.

### 2. Infraestrutura ferroviária urbana

- Streetcar Track — Shared Traffic.
- Streetcar Track — Dedicated Lane.
- Streetcar Track — Side Running.
- Streetcar Track — Center Running.
- Light Rail Track — Street Running.
- Light Rail — Median Running.
- Light Rail — Dedicated Surface Corridor.
- Light Rail — Elevated.
- Light Rail — Underground.
- Tramway Corridor.
- Tram-Train Corridor, quando aplicável.

### 3. Configurações de corredor

- Center Transitway.
- Side Transitway.
- Median Transitway.
- One-Way Transit Corridor.
- Parallel Paired Transitways.
- Shared Transit Street.
- Downtown Shared Transitway.
- Transit Boulevard.
- Tiered Transit Street.
- Contraflow Transit Street.
- Transit Mall.

### 4. Elementos ferroviários

- Single Track.
- Double Track.
- Multiple Track.
- Track Separation.
- Track Buffer.
- Trackside Platform.
- Center Platform.
- Side Platform.
- Streetcar Stop.
- Light Rail Station.
- Track Crossing.
- Rail Switch.
- Rail Junction.
- Rail Yard Access.

### 5. Paradas e estações

- Curbside Bus Stop.
- Bus Bulb Stop.
- Side Boarding Island.
- In-Street Boarding Island.
- Median Boarding Platform.
- Center Platform Station.
- Side Platform Station.
- On-Street Terminal.
- Transit Plaza.
- Accessible Boarding Area.

As instalações ferroviárias precisam possuir geometria, continuidade e regras próprias. Não devem ser reduzidas a uma faixa de tráfego visualmente diferente.

## INF-07 — Infraestrutura cicloviária e pedonal

**Objetivo:** representar redes completas de mobilidade ativa, incluindo instalações independentes da malha viária motorizada.

### 1. Infraestrutura cicloviária na rua

- Shared Bicycle Route.
- Bike Boulevard.
- Advisory Bike Lane.
- Conventional Bike Lane.
- Buffered Bike Lane.
- Protected Bike Lane.
- Parking-Protected Bike Lane.
- Curb-Protected Bike Lane.
- Raised Cycle Track.
- One-Way Cycle Track.
- Two-Way Cycle Track.
- Contraflow Bike Lane.
- Separated Bikeway.
- Bicycle Priority Street.

### 2. Caminhos cicloviários independentes

- Dedicated Bike Path.
- Park Bike Path.
- Greenway Bike Path.
- Waterfront Bike Path.
- Recreational Cycling Path.
- Regional Bike Trail.
- Bicycle Connector Path.

### 3. Caminhos compartilhados

- Shared-Use Path.
- Multi-Use Path.
- Sidepath.
- Pedestrian-Bicycle Greenway.
- Park Shared-Use Trail.
- Rail-Trail.
- Waterfront Shared Path.

Caminhos compartilhados não devem ser tratados como ciclovias exclusivas. Eles podem admitir pedestres, bicicletas e outros usuários autorizados.

### 4. Infraestrutura exclusivamente pedonal

- Pedestrian Sidewalk.
- Wide Urban Sidewalk.
- Pedestrian Promenade.
- Pedestrian Mall.
- Pedestrian Street.
- Pedestrian Plaza.
- Linear Park Walkway.
- Park Footpath.
- Waterfront Promenade.
- Pedestrian Connector.
- Pedestrian Bridge Access.

### 5. Travessias e conexões

- Standard Crosswalk.
- Raised Crosswalk.
- Midblock Crossing.
- Signalized Pedestrian Crossing.
- Pedestrian Refuge Crossing.
- Protected Intersection Crossing.
- Bicycle Crossing.
- Grade-Separated Pedestrian Crossing.
- Pedestrian Underpass.
- Pedestrian Overpass.

### 6. Acessibilidade

- Accessible Sidewalk.
- Curb Ramp.
- Detectable Warning.
- Accessible Crossing.
- Accessible Transit Stop.
- Accessible Shared-Use Path.
- Accessible Pedestrian Route.
- Accessible Pedestrian Signal.

A acessibilidade deverá ser considerada no desenho e na validação das instalações.

## INF-08 — Conexões rodoviárias e interseções

**Objetivo:** representar como diferentes vias se conectam, cruzam e distribuem movimentos de tráfego.

Essa família não deve ser tratada como uma simples lista de perfis lineares.

### 1. Interseções em nível

- Three-Leg Intersection.
- Four-Leg Intersection.
- Skewed Intersection.
- Offset Intersection.
- Multi-Leg Intersection.
- T-Intersection.
- Y-Intersection.
- Signalized Intersection.
- Unsignalized Intersection.
- Stop-Controlled Intersection.
- Yield-Controlled Intersection.
- Channelized Intersection.

### 2. Interseções especiais

- Roundabout.
- Mini-Roundabout.
- Modern Roundabout.
- Traffic Circle.
- Neighborhood Traffic Circle.
- Single-Point Urban Interchange Terminal.
- Continuous Green T Intersection.
- Restricted Crossing U-Turn.
- Median U-Turn.
- Diverging Diamond Intersection.
- Displaced Left-Turn Intersection.
- Continuous Flow Intersection.

### 3. Rampas e acessos

- On-Ramp.
- Off-Ramp.
- Direct Connector Ramp.
- Semi-Direct Connector Ramp.
- Loop Ramp.
- Directional Ramp.
- Semi-Directional Ramp.
- Collector-Distributor Connection.
- Frontage Road Connection.
- Entrance Ramp.
- Exit Ramp.
- Slip Ramp.
- Service Interchange Ramp.

### 4. Intercâmbios rodoviários

- Diamond Interchange.
- Single-Point Urban Interchange.
- Diverging Diamond Interchange.
- Partial Cloverleaf.
- Full Cloverleaf.
- Trumpet Interchange.
- Directional Interchange.
- Semi-Directional Interchange.
- Three-Level Interchange.
- Four-Level Interchange.
- Stack Interchange.
- Urban Interchange.
- Rural Interchange.
- Hybrid Interchange.

### 5. Conexões e transições

- Lane Merge.
- Lane Drop.
- Lane Addition.
- Auxiliary Lane.
- Acceleration Lane.
- Deceleration Lane.
- Weaving Section.
- Exit Gore.
- Entrance Gore.
- Ramp Terminal.
- Roadway Transition.
- Lane Transition.
- Median Opening.
- Access Connection.

Cada configuração deverá considerar conectividade, continuidade das faixas, sentido de circulação, geometria e restrições de acesso.

## INF-09 — Estruturas especiais e infraestrutura em diferentes níveis

**Objetivo:** representar infraestrutura que atravessa obstáculos, utiliza diferentes cotas ou exige estruturas de engenharia próprias.

### 1. Infraestrutura elevada

- Elevated Road.
- Elevated Urban Arterial.
- Elevated Expressway.
- Elevated Freeway.
- Elevated Transitway.
- Elevated Light Rail.
- Elevated Streetcar.
- Elevated Pedestrian Walkway.
- Elevated Bicycle Path.

### 2. Pontes

- Road Bridge.
- Urban Road Bridge.
- Highway Bridge.
- Freeway Bridge.
- Pedestrian Bridge.
- Bicycle Bridge.
- Shared-Use Bridge.
- Rail Bridge.
- Light Rail Bridge.
- Movable Bridge.
- Drawbridge.
- Bascule Bridge.
- Suspension Bridge.
- Cable-Stayed Bridge.
- Arch Bridge.
- Beam Bridge.
- Truss Bridge.

### 3. Viadutos

- Road Viaduct.
- Urban Viaduct.
- Highway Viaduct.
- Elevated Interchange Viaduct.
- Rail Viaduct.
- Transit Viaduct.
- Pedestrian Viaduct.

### 4. Infraestrutura subterrânea

- Road Tunnel.
- Urban Road Tunnel.
- Highway Tunnel.
- Freeway Tunnel.
- Cut-and-Cover Tunnel.
- Bored Tunnel.
- Rail Tunnel.
- Light Rail Tunnel.
- Pedestrian Tunnel.
- Bicycle Tunnel.
- Shared-Use Underpass.
- Road Underpass.
- Underpass beneath Railway.
- Underpass beneath Roadway.

### 5. Elementos estruturais

- Bridge Deck.
- Bridge Abutment.
- Pier.
- Column.
- Support Structure.
- Retaining Wall.
- Tunnel Portal.
- Tunnel Ventilation Structure.
- Tunnel Emergency Exit.
- Expansion Joint.
- Structural Barrier.
- Parapet.
- Guardrail.
- Drainage Structure.

### 6. Infraestrutura de transição vertical

- Approach Ramp.
- Elevated-to-Surface Transition.
- Surface-to-Tunnel Transition.
- Cut-and-Cover Transition.
- Bridge Approach.
- Underpass Approach.
- Retaining-Wall Transition.

Uma ponte não deverá ser implementada como uma rua convencional deslocada verticalmente. A estrutura precisa ser reconhecida pelo sistema de infraestrutura e permitir a representação dos seus elementos próprios.

## INF-10 — Infraestrutura regional, industrial e de uso especial

**Objetivo:** contemplar infraestruturas que não se enquadram adequadamente nas tipologias urbanas convencionais.

### 1. Estradas e vias de parques

- Park Road.
- Scenic Parkway.
- National Park Road.
- Recreational Access Road.
- Forest Road.
- Trail Access Road.
- Campground Access Road.
- Visitor Center Access Road.
- Park Service Road.

### 2. Infraestrutura agrícola e rural

- Farm Access Road.
- Agricultural Service Road.
- Rural Lane.
- Rural Private Road.
- Unpaved Rural Road.
- Gravel Road.
- Dirt Road.
- Ranch Access Road.
- Forestry Road.

### 3. Infraestrutura industrial

- Industrial Access Road.
- Port Access Road.
- Warehouse Access Road.
- Freight Corridor.
- Logistics Road.
- Truck Access Road.
- Industrial Service Lane.
- Factory Access Road.

### 4. Infraestrutura aeroportuária

- Airport Access Road.
- Airport Perimeter Road.
- Terminal Access Road.
- Airport Service Road.
- Cargo Access Road.
- Airport Internal Road.

### 5. Infraestrutura portuária

- Port Access Road.
- Container Terminal Road.
- Freight Terminal Road.
- Port Service Road.
- Dock Access Road.

### 6. Infraestrutura de emergência e manutenção

- Fire Access Road.
- Emergency Access Lane.
- Maintenance Road.
- Utility Access Road.
- Restricted Service Road.
- Emergency Staging Access.

### 7. Infraestrutura temporária e especial

- Temporary Road.
- Construction Access Road.
- Detour Road.
- Temporary Pedestrian Route.
- Temporary Bicycle Route.
- Event Street.
- Festival Street.
- Temporary Pedestrian Plaza.
- Emergency Diversion Route.

---

# 5. DIMENSÕES E COMPOSIÇÃO TRANSVERSAL

A seção transversal é uma das principais bases do realismo do Urbanworks.

O sistema deverá permitir representar a composição física de uma infraestrutura a partir de elementos individuais ordenados transversalmente.

## 5.1. Elementos de seção transversal

O inventário inicial de elementos deverá contemplar:

### Circulação motorizada

- Travel Lane.
- Bus Lane.
- HOV Lane.
- HOT Lane.
- Reversible Lane.
- Center Turn Lane.
- Auxiliary Lane.
- Acceleration Lane.
- Deceleration Lane.
- Climbing Lane.
- Truck Lane.
- Emergency Lane.

### Estacionamento e meio-fio

- Parallel Parking.
- Angled Parking.
- Perpendicular Parking.
- Loading Lane.
- Pick-Up/Drop-Off Lane.
- Taxi Stand.
- Parking Buffer.
- Curb Extension.

### Mobilidade cicloviária

- Bike Lane.
- Buffered Bike Lane.
- Protected Cycle Track.
- Two-Way Cycle Track.
- Shared Bicycle Lane.
- Bicycle Path.
- Shared-Use Path.

### Mobilidade pedonal

- Sidewalk.
- Pedestrian Promenade.
- Pedestrian Path.
- Shared Pedestrian Zone.
- Accessible Pedestrian Route.
- Pedestrian Refuge.

### Separação e proteção

- Median.
- Raised Median.
- Barrier.
- Guardrail.
- Jersey Barrier.
- Flexible Delineator Zone.
- Separation Buffer.
- Safety Shoulder.

### Infraestrutura lateral e paisagística

- Shoulder.
- Verge.
- Planting Strip.
- Tree Lawn.
- Bioswale.
- Drainage Strip.
- Utility Strip.
- Furniture Zone.
- Landscape Buffer.

### Transporte ferroviário

- Single Rail Track.
- Double Rail Track.
- Streetcar Track.
- Light Rail Track.
- Rail Separation Zone.
- Track Buffer.
- Platform.
- Trackside Service Zone.

### Infraestrutura estrutural

- Bridge Parapet.
- Structural Edge.
- Tunnel Wall.
- Support Zone.
- Elevated Structure Edge.
- Retaining Structure.

Essa lista é um inventário inicial de elementos candidatos. Elementos que tenham geometrias ou comportamentos diferentes não devem ser fundidos apenas por conveniência de implementação.

## 5.2. Propriedades de um elemento

Cada elemento deverá poder declarar, quando aplicável:

- Identificador estável.
- Tipo físico.
- Largura.
- Posição na seção transversal.
- Lado ou direção.
- Sentido de circulação.
- Usuários permitidos.
- Material de superfície.
- Altura ou elevação.
- Elemento de separação.
- Regras de acesso.
- Requisitos de conexão.
- Requisitos estruturais.
- Propriedades de renderização.
- Requisitos de sinalização.

Nem todas as propriedades se aplicam a todos os elementos.

## 5.3. Ordem transversal

A seção deverá permitir composição assimétrica.

Exemplo:

```text
Calçada
→ Faixa verde
→ Estacionamento paralelo
→ Ciclovia protegida
→ Faixa de tráfego
→ Faixa de tráfego
→ Canteiro central
→ Faixa de tráfego
→ Faixa de tráfego
→ Estacionamento
→ Calçada
```

A ordem deverá ser definida por dados e não por lógica específica para cada perfil.

O sistema deverá permitir que o jogador altere a composição, remova elementos, adicione novos componentes e modifique dimensões.

## 5.4. Validação geométrica

A largura total declarada deverá ser compatível com a soma das larguras dos elementos.

Também deverão existir verificações para:

- Larguras mínimas e máximas configuradas.
- Elementos incompatíveis.
- Direções conflitantes.
- Faixas sem conexão.
- Elementos de separação inconsistentes.
- Ciclovias sem continuidade.
- Trilhos sem geometria compatível.
- Estacionamento incompatível com a operação.
- Configurações que não atendam às regras da tipologia.

As restrições deverão ser explicadas ao jogador, com indicação do elemento ou da regra responsável.

---

# 6. DIMENSÕES E REFERÊNCIAS TÉCNICAS

## 6.1. Política de dimensões

O catálogo não deverá adotar uma única largura universal para cada tipo de infraestrutura.

As dimensões dependem de fatores como:

- Jurisdição.
- Contexto urbano ou rural.
- Hierarquia funcional.
- Velocidade de projeto.
- Veículo de projeto.
- Volume de tráfego.
- Tipo de transporte.
- Demanda de estacionamento.
- Acessibilidade.
- Condições topográficas.
- Espaço disponível.
- Normas locais e estaduais.

Cada dimensão incorporada ao catálogo deverá possuir uma classificação:

| Classificação | Significado |
|---|---|
| Referência normativa | Valor proveniente de norma ou requisito aplicável |
| Referência técnica | Valor recomendado por guia de projeto |
| Referência observada | Valor medido em infraestrutura real |
| Faixa configurável | Intervalo permitido pelo sistema |
| Valor predefinido | Valor sugerido para um perfil do jogo |
| Valor experimental | Valor provisório aguardando validação |

## 6.2. Unidade de medida

O pacote US-First deverá permitir apresentação em unidades imperiais e métricas.

Unidades de referência:

- Feet (ft).
- Inches (in).
- Miles (mi).
- Miles per hour (mph).
- Meters (m).
- Centimeters (cm).
- Kilometers (km).
- Kilometers per hour (km/h).

A unidade de apresentação não deverá alterar a precisão interna dos cálculos.

O sistema deverá armazenar dimensões em unidades internas consistentes, com conversão de apresentação.

A escolha de unidade inicial e a política de arredondamento deverão ser formalizadas em decisão própria.

## 6.3. Referências prioritárias

A pesquisa de dimensões deverá priorizar:

1. FHWA.
2. AASHTO.
3. NACTO.
4. U.S. Access Board.
5. MUTCD.
6. Departamentos estaduais de transporte (DOTs).
7. Departamentos municipais de transporte.
8. Agências de transporte coletivo.
9. Manuais oficiais de projeto e desenhos-padrão.
10. Projetos reais documentados.

Uma recomendação de guia urbano não deve ser apresentada como obrigação normativa federal.

---

# 7. DIMENSÕES FUNCIONAIS E REGRAS OPERACIONAIS

A infraestrutura deverá possuir comportamento coerente com sua finalidade.

## 7.1. Hierarquia funcional

A classificação funcional norte-americana da FHWA deverá ser considerada como uma dimensão independente.

Classes:

1. Interstate.
2. Principal Arterial — Other Freeways and Expressways.
3. Principal Arterial — Other.
4. Minor Arterial.
5. Major Collector.
6. Minor Collector.
7. Local.

A hierarquia funcional não define sozinha a seção transversal.

Uma via arterial pode possuir diferentes composições físicas. Uma mesma composição pode ser utilizada em contextos funcionais distintos, quando tecnicamente coerente.

## 7.2. Acessibilidade aos lotes

O sistema deverá diferenciar:

- Acesso direto a lotes.
- Acesso por rua local.
- Acesso por via de serviço.
- Acesso restrito.
- Acesso controlado.
- Ausência de acesso direto.

Freeways e outras vias de acesso controlado não deverão permitir acessos convencionais a lotes.

As conexões deverão ocorrer por sistemas apropriados de entrada e saída.

## 7.3. Usuários permitidos

A infraestrutura deverá declarar quais usuários podem utilizá-la:

- Pedestres.
- Bicicletas.
- Micromobilidade.
- Automóveis.
- Motocicletas.
- Ônibus.
- Streetcars.
- Veículos leves sobre trilhos.
- Caminhões.
- Veículos de emergência.
- Veículos de manutenção.
- Veículos agrícolas, quando aplicável.

As permissões devem ser independentes da aparência visual.

## 7.4. Sentidos de circulação

O sistema deverá representar:

- Mão única.
- Mão dupla.
- Faixas direcionais.
- Faixas reversíveis.
- Contrafluxo.
- Faixas exclusivas.
- Faixas de conversão.
- Movimentos permitidos e proibidos.

O sentido de circulação deverá ser definido por elemento e por conexão quando necessário.

## 7.5. Velocidade e capacidade

Os perfis poderão declarar valores de referência para:

- Velocidade de projeto.
- Velocidade operacional.
- Velocidade regulamentada.
- Capacidade estimada.
- Número de faixas.
- Tipo de veículo.
- Prioridade de circulação.

Esses valores não deverão ser confundidos entre si.

A simulação deverá determinar os comportamentos reais de tráfego a partir das regras do sistema de tráfego, e não apenas de números armazenados no perfil.

---

# 8. SISTEMAS COMPLEMENTARES

Algumas infraestruturas exigem sistemas que não podem ser resolvidos exclusivamente pela composição transversal.

## 8.1. Interseções

As interseções deverão possuir representação própria para:

- Geometria de conexão.
- Continuidade de faixas.
- Movimentos de conversão.
- Raios de giro.
- Travessias de pedestres.
- Travessias cicloviárias.
- Sinalização.
- Semáforos.
- Ilhas de canalização.
- Prioridade de circulação.
- Conflitos entre movimentos.

## 8.2. Rampas e intercâmbios

Rampas e alças deverão ser tratadas como conexões especializadas.

Deverão contemplar:

- Entrada e saída.
- Convergência.
- Divergência.
- Faixas de aceleração.
- Faixas de desaceleração.
- Curvatura.
- Inclinação.
- Transições de largura.
- Conexões com vias locais e arteriais.
- Intercâmbios completos ou parciais.

## 8.3. Estruturas elevadas e subterrâneas

O sistema estrutural deverá contemplar:

- Elevação.
- Profundidade.
- Transições verticais.
- Apoios.
- Pilares.
- Muros de contenção.
- Tabuleiros.
- Portais de túnel.
- Barreiras.
- Drenagem.
- Acessos de manutenção.

## 8.4. Infraestrutura ferroviária

A infraestrutura ferroviária deverá possuir:

- Geometria de trilhos.
- Continuidade.
- Curvatura.
- Separação.
- Cruzamentos.
- Aparelhos de mudança de via.
- Plataformas.
- Estações.
- Regras de circulação.
- Integração com vias e interseções.

## 8.5. Acessibilidade

A acessibilidade deverá fazer parte dos critérios de validação.

Elementos relevantes:

- Rotas acessíveis.
- Largura livre.
- Rampas de calçada.
- Inclinações.
- Travessias.
- Sinalização acessível.
- Ilhas de refúgio.
- Paradas acessíveis.
- Conexões contínuas.

---

# 9. ARQUITETURA CONCEITUAL DO CATÁLOGO

Esta seção estabelece responsabilidades conceituais. Não determina automaticamente nomes de classes ou obriga a criar novos componentes sem auditoria da arquitetura existente.

## 9.1. Separação de responsabilidades

O modelo deverá separar:

| Conceito | Responsabilidade |
|---|---|
| Tipologia | Identifica a função e o contexto da infraestrutura |
| Perfil | Define uma configuração predefinida |
| Seção transversal | Organiza os elementos físicos |
| Elemento | Representa um componente da seção |
| Hierarquia | Define o papel funcional da via |
| Operação | Define sentidos, usuários e permissões |
| Estrutura | Define superfície, elevado, ponte ou túnel |
| Conexão | Define como infraestruturas se conectam |
| Interseção | Representa a geometria e as regras de cruzamento |
| Pacote regional | Agrupa configurações específicas de uma região |
| Apresentação | Define ícone, nome, descrição e organização na interface |

## 9.2. Princípio de arquitetura

A arquitetura deverá permitir que novos perfis sejam adicionados sem necessidade de alterar a lógica central do motor sempre que a nova configuração puder ser representada pelos elementos e regras já existentes.

Entretanto, não se deve prometer que toda infraestrutura futura será implementada exclusivamente por JSON.

Novos comportamentos poderão exigir evolução do Core.

Exemplos:

- Novo tipo de elemento físico já suportado: configuração de dados.
- Nova combinação de elementos já suportados: configuração de dados.
- Nova tipologia que utilize regras existentes: configuração de dados.
- Nova geometria estrutural: evolução do sistema estrutural.
- Nova regra de conectividade: evolução do sistema de conexões.
- Novo comportamento de tráfego: evolução do domínio de tráfego.
- Nova instalação ferroviária: evolução do sistema ferroviário, se ainda não existir.

## 9.3. Independência de apresentação

O catálogo não deverá depender de índices fixos para identificar perfis.

Cada item deverá possuir identificador estável.

A interface deverá consumir metadados do catálogo, sem manter uma lista paralela de nomes e classificações.

Ícones e imagens são recursos de apresentação. Não definem a existência nem o comportamento de uma infraestrutura.

## 9.4. Exemplo conceitual de perfil

O exemplo abaixo é ilustrativo e não representa um contrato de serialização aprovado:

```json
{
  "id": "urban-divided-arterial-example",
  "name": "Divided Urban Arterial",
  "family": "arterial",
  "hierarchy": "principal-arterial",
  "region": "usa",
  "units": "metric",
  "crossSection": {
    "elements": [
      {
        "type": "sidewalk",
        "width": 3.0
      },
      {
        "type": "planting-strip",
        "width": 1.5
      },
      {
        "type": "travel-lane",
        "width": 3.3,
        "direction": "forward"
      },
      {
        "type": "travel-lane",
        "width": 3.3,
        "direction": "forward"
      },
      {
        "type": "median",
        "width": 4.0
      },
      {
        "type": "travel-lane",
        "width": 3.3,
        "direction": "reverse"
      },
      {
        "type": "travel-lane",
        "width": 3.3,
        "direction": "reverse"
      },
      {
        "type": "planting-strip",
        "width": 1.5
      },
      {
        "type": "sidewalk",
        "width": 3.0
      }
    ]
  }
}
```

A estrutura definitiva deverá ser definida conforme a arquitetura existente, os ADRs e a evolução dos sistemas.

---

# 10. EXPERIÊNCIA DO JOGADOR

O catálogo deverá permitir diferentes níveis de complexidade.

## 10.1. Perfis prontos

O jogador poderá selecionar uma tipologia predefinida e começar a construir imediatamente.

Os perfis deverão apresentar:

- Nome.
- Família.
- Descrição.
- Largura total.
- Quantidade de faixas.
- Sentidos.
- Elementos principais.
- Tipo de infraestrutura.
- Compatibilidade operacional.
- Pré-visualização visual.

## 10.2. Personalização modular

O jogador poderá abrir um editor de seção transversal e:

- Adicionar elementos.
- Remover elementos.
- Reordenar componentes.
- Modificar larguras.
- Alterar sentidos.
- Duplicar faixas.
- Alterar materiais.
- Configurar separações.
- Configurar estacionamento.
- Adicionar ciclovias.
- Adicionar corredores de transporte coletivo.
- Ajustar calçadas e áreas verdes.

## 10.3. Regras de validação e explicabilidade

O editor deverá apresentar problemas de forma clara.

Exemplos:

- A configuração excede a largura disponível.
- A via não possui continuidade para o tipo de usuário selecionado.
- O perfil não permite acesso direto a lotes.
- A configuração de estacionamento conflita com o sentido da via.
- A ciclovia não possui conexão compatível na interseção.
- O corredor ferroviário precisa de uma configuração de cruzamento específica.
- A estrutura não possui uma transição vertical válida.

As mensagens deverão explicar o motivo e indicar a ação necessária.

## 10.4. Mouse-first

A experiência deverá privilegiar o mouse.

Ações essenciais:

- Selecionar perfil.
- Desenhar infraestrutura.
- Editar seção.
- Arrastar elementos.
- Ajustar dimensões.
- Alterar composição.
- Selecionar segmentos.
- Editar conexões.
- Confirmar e cancelar operações.
- Desfazer e refazer alterações.

O teclado poderá oferecer atalhos, mas não deverá ser indispensável para o fluxo principal.

---

# 11. RELAÇÃO COM O EDITOR VIÁRIO ATUAL

A implementação atual do editor viário possui um conjunto inicial de 17 perfis.

Esses perfis deverão continuar servindo como amostra inicial de construção e validação da arquitetura modular.

Entretanto:

- Não representam a totalidade do catálogo.
- Não definem a quantidade final de tipologias.
- Não devem limitar a estrutura do catálogo.
- Não devem determinar a quantidade máxima de categorias da interface.
- Não devem exigir código específico para cada novo perfil.

O editor deverá evoluir para suportar o catálogo completo de maneira incremental.

A ampliação do inventário não autoriza descartar a geometria, os sistemas de construção, o snapping, as curvas ou as funcionalidades já validadas.

A integração com a arquitetura existente deverá respeitar o domínio, a aplicação e o cliente Unity.

---

# 12. PACOTES REGIONAIS

O catálogo deverá possuir uma organização extensível por região.

Pacotes candidatos:

- USA — United States.
- CAN — Canada.
- BRA — Brazil.
- GBR — United Kingdom.
- EUR — European Baseline.
- AUS — Australia.
- JPN — Japan.

A existência desses identificadores não significa que os pacotes já estejam definidos ou aprovados.

Cada pacote regional deverá poder fornecer:

- Tipologias.
- Perfis.
- Dimensões de referência.
- Nomenclaturas.
- Regras de sinalização.
- Elementos regionais.
- Ícones e recursos de apresentação.
- Referências técnicas.
- Unidades e preferências de apresentação.

O sistema deverá evitar que regras universais do motor sejam misturadas com particularidades de um pacote regional.

---

# 13. CRITÉRIOS DE QUALIDADE DO CATÁLOGO

Uma tipologia somente deverá ser considerada documentada quando possuir informações suficientes para ser compreendida e avaliada.

## 13.1. Ficha mínima

Cada tipologia deverá possuir:

1. Identificador.
2. Nome em inglês.
3. Nome em português.
4. Família.
5. Descrição.
6. Finalidade.
7. Contexto de uso.
8. Hierarquia funcional, quando aplicável.
9. Usuários permitidos.
10. Sentidos de circulação.
11. Seção transversal típica.
12. Variações conhecidas.
13. Dimensões de referência.
14. Regras de acesso.
15. Regras de conexão.
16. Requisitos de infraestrutura.
17. Fotografias ou exemplos reais.
18. Diagramas ou desenhos técnicos.
19. Fontes.
20. Classificação de implementação.

## 13.2. Classificação de implementação

| Classificação | Significado |
|---|---|
| Perfil pronto | Configuração predefinida de uma infraestrutura |
| Variação modular | Alteração de uma composição existente |
| Elemento modular | Componente reutilizável |
| Sistema especializado | Infraestrutura com geometria ou comportamento próprio |
| Conexão especializada | Componente de conexão entre infraestruturas |
| Estrutura especializada | Ponte, túnel, viaduto ou sistema equivalente |
| Pesquisa pendente | Tipologia identificada, mas ainda sem especificação suficiente |

## 13.3. Níveis de maturidade

| Nível | Critério |
|---|---|
| L0 — Identificada | Nome e finalidade conhecidos |
| L1 — Pesquisada | Referências reais e fontes identificadas |
| L2 — Especificada | Geometria, elementos e regras documentados |
| L3 — Modelada | Representação conceitual validada |
| L4 — Implementada | Disponível no Urbanworks |
| L5 — Validada | Testes técnicos e validação visual concluídos |

Uma tipologia não deverá ser marcada como implementada apenas porque existe um JSON ou um ícone.

---

# 14. REFERÊNCIAS TÉCNICAS PRIORITÁRIAS

As seguintes fontes constituem a base inicial de pesquisa do catálogo.

## 14.1. Ruas e desenho urbano

**NACTO — Urban Street Design Guide**

https://nacto.org/publication/urban-street-design-guide/

Referência para:

- Ruas centrais de mão única e mão dupla.
- Thoroughfares.
- Main Streets.
- Neighborhood Streets.
- Yield Streets.
- Boulevards.
- Residential Boulevards.
- Transit Corridors.
- Green Alleys.
- Commercial Alleys.
- Shared Streets.
- Interseções.
- Elementos de desenho urbano.

## 14.2. Transporte coletivo

**NACTO — Transit Street Design Guide**

https://nacto.org/publication/transit-street-design-guide/

Referência para:

- Corredores de ônibus.
- Corredores centrais.
- Corredores laterais.
- Streetcars.
- Light Rail.
- Transitways.
- Contrafluxo.
- Plataformas.
- Estações e paradas.
- Interseções de transporte coletivo.

## 14.3. Infraestrutura cicloviária

**NACTO — Urban Bikeway Design Guide, Third Edition**

https://nacto.org/publication/urban-bikeway-design-guide/

Referência para:

- Protected Bike Lanes.
- Conventional Bike Lanes.
- Buffered Bike Lanes.
- Bike Boulevards.
- Shared-Use Paths.
- Sidepaths.
- Interseções cicloviárias.
- Transições e conexões.

## 14.4. Classificação funcional rodoviária

**FHWA — Highway Performance Monitoring System**

https://www.fhwa.dot.gov/Policyinformation/hpms/fieldmanual/page07.cfm

Referência para as sete classes funcionais:

- Interstate.
- Principal Arterial — Other Freeways and Expressways.
- Principal Arterial — Other.
- Minor Arterial.
- Major Collector.
- Minor Collector.
- Local.

## 14.5. Sinalização e controle de tráfego

**FHWA — Manual on Uniform Traffic Control Devices**

https://mutcd.fhwa.dot.gov/

Referência para:

- Sinalização vertical.
- Marcação viária.
- Semáforos.
- Sinalização de rodovias.
- Sinalização de bicicletas.
- Travessias ferroviárias.
- Controle temporário de tráfego.

A versão de referência vigente nesta documentação é a 11ª edição com Revision 1, de dezembro de 2025.

## 14.6. Acessibilidade

**U.S. Access Board — Public Right-of-Way Accessibility Guidelines**

https://www.access-board.gov/prowag/

Referência para:

- Rotas pedonais acessíveis.
- Calçadas.
- Rampas de meio-fio.
- Travessias.
- Sinais acessíveis.
- Estacionamento.
- Paradas de transporte coletivo.
- Caminhos compartilhados.

## 14.7. Projeto geométrico rodoviário

**FHWA — Project Development and Design Manual, Highway Design**

https://highways.fhwa.dot.gov/federal-lands/pddm/highway-design

Referência para:

- Geometria horizontal.
- Geometria vertical.
- Seção transversal.
- Curvas.
- Distância de visibilidade.
- Interseções.
- Segurança lateral.
- Instalações cicloviárias e pedonais.
- Transporte coletivo.

## 14.8. Intercâmbios rodoviários

**FHWA — Highway Safety Information System / materiais de intercâmbios**

https://www.fhwa.dot.gov/

A pesquisa específica deverá contemplar:

- Diamond.
- Cloverleaf.
- Partial Cloverleaf.
- Trumpet.
- Directional.
- Semi-Directional.
- Single-Point Urban Interchange.
- Diverging Diamond.
- Stack Interchange.

A seleção de um tipo de intercâmbio depende de volumes, geometria, topografia, restrições espaciais e características das vias conectadas.

---

# 15. ESTRATÉGIA DE PESQUISA E EXPANSÃO

O inventário deste documento é uma base abrangente de investigação, não uma declaração de que todas as tipologias já foram especificadas.

A pesquisa deverá avançar por família.

## Fase A — Inventário

- Identificar todas as tipologias.
- Identificar sinônimos e nomenclaturas.
- Eliminar duplicidades conceituais.
- Identificar tipologias regionais.
- Identificar infraestruturas especiais.

## Fase B — Pesquisa visual e técnica

Para cada tipologia:

- Localizar exemplos reais.
- Obter fotografias.
- Localizar desenhos técnicos.
- Identificar dimensões.
- Consultar manuais oficiais.
- Identificar variações.
- Registrar restrições.

## Fase C — Especificação

- Definir seção transversal típica.
- Identificar elementos.
- Documentar dimensões.
- Definir usuários.
- Definir sentidos.
- Definir regras de acesso.
- Definir conexões.
- Identificar comportamentos especializados.

## Fase D — Mapeamento arquitetural

- Identificar elementos já suportados.
- Identificar composições possíveis.
- Identificar regras já implementadas.
- Identificar lacunas do Core.
- Identificar sistemas especializados necessários.
- Definir o que pode ser configurado por dados.

## Fase E — Implementação e validação

- Criar perfis.
- Criar recursos visuais.
- Integrar ao catálogo.
- Testar geometria.
- Testar conectividade.
- Testar persistência.
- Validar cenas de referência.
- Validar apresentação visual.

---

# 16. CRITÉRIOS DE ACEITAÇÃO DO CATÁLOGO MESTRE

O catálogo somente deverá ser considerado suficientemente maduro para uma declaração de cobertura quando:

1. Todas as dez famílias tiverem sido pesquisadas.
2. As principais tipologias de cada família estiverem identificadas.
3. Duplicidades e sobreposições estiverem documentadas.
4. Tipologias lineares estiverem separadas de conexões e estruturas.
5. As composições transversais forem descritas por elementos reutilizáveis.
6. As dimensões possuírem fontes ou classificação explícita de referência.
7. As regras operacionais estiverem documentadas.
8. As necessidades de acessibilidade estiverem contempladas.
9. As limitações da arquitetura atual estiverem identificadas.
10. A expansão regional estiver prevista.
11. Os perfis iniciais estiverem mapeados para o catálogo mestre.
12. Existir uma estratégia de validação visual e técnica.

A conclusão do inventário não significa que todas as tipologias precisem ser implementadas simultaneamente.

A prioridade de implementação deverá considerar o valor para o jogador, a frequência de uso, a cobertura de cenários e a complexidade técnica.

---

# 17. DECISÕES E QUESTÕES PENDENTES

As questões abaixo permanecem abertas e não devem ser tratadas como decisões já aprovadas.

- Quantidade final de perfis predefinidos.
- Dimensões definitivas de cada perfil.
- Política de unidades padrão.
- Limites de customização pelo jogador.
- Estrutura definitiva de pacotes regionais.
- Escopo inicial de infraestrutura ferroviária.
- Escopo inicial de intercâmbios e conexões em níveis diferentes.
- Escopo inicial de pontes e túneis.
- Modelo definitivo de acessibilidade.
- Estratégia de customização de elementos estruturais.
- Separação final entre perfis, sistemas especializados e conexões.
- Requisitos de performance para redes de grande dimensão.

Essas decisões deverão ser formalizadas nos documentos ou ADRs correspondentes, conforme a arquitetura e o roadmap.

---

# 18. DIRETRIZ FINAL

O Urbanworks deverá buscar uma representação de infraestrutura urbana e regional muito mais profunda do que uma biblioteca convencional de ruas.

O catálogo não deverá impor limites artificiais ao jogador nem à evolução do produto.

O jogador deverá ter acesso a perfis prontos, mas também deverá conseguir compor e dimensionar sua própria infraestrutura, respeitando regras geométricas, operacionais e estruturais.

O realismo deverá existir em três dimensões complementares:

1. **Realismo visual:** a infraestrutura deve se parecer com sua referência real.
2. **Realismo geométrico:** dimensões, composições, curvas, conexões e estruturas devem ser coerentes.
3. **Realismo funcional:** a infraestrutura deve operar de acordo com sua finalidade, hierarquia e restrições.

O catálogo mestre será a referência central para organizar essa ambição.

**Diretriz de produto: o Urbanworks não deve oferecer apenas ruas para construir cidades. Deve oferecer os meios para reproduzir, personalizar e compreender a infraestrutura que constitui uma cidade real.**
