# URBANWORKS — TIPOLOGIAS E REFERÊNCIAS DE INFRAESTRUTURA

**Identificador:** `DOC-URB-INFRA-002`  
**Versão:** 0.1 — Classificação e referências técnicas iniciais  
**Data:** 13/12/2026  
**Escopo inicial:** US-First  
**Status:** Documento de pesquisa e especificação conceitual  
**Documento superior:** `00-catalogo-mestre-infraestrutura.md`  
**Natureza:** Documento técnico de produto, subordinado ao Plano Estratégico, Modelo de Produto, Sistemas, ADRs e Roadmap oficial do Urbanworks.

---

# 1. Propósito

Este documento aprofunda as tipologias de infraestrutura identificadas no Catálogo Mestre.

Seu objetivo não é repetir o inventário de possibilidades do documento `00`, mas transformar suas categorias em uma base de pesquisa técnica e visual que permita:

- Compreender as diferenças entre tipologias semelhantes.
- Identificar suas finalidades e contextos de utilização.
- Distinguir características físicas de características operacionais.
- Registrar variações legítimas de cada infraestrutura.
- Identificar referências reais para modelagem.
- Estabelecer quais informações ainda precisam ser pesquisadas.
- Preparar o mapeamento futuro para perfis, elementos modulares e sistemas especializados.

A documentação deverá permitir que o Urbanworks represente tanto configurações comuns quanto infraestruturas menos frequentes, sem reduzir todas elas a variações cosméticas de uma mesma rua.

**Princípio central:** duas infraestruturas visualmente semelhantes não são necessariamente a mesma tipologia; duas infraestruturas da mesma tipologia também não precisam possuir a mesma composição física.

# 2. Relação com o Catálogo Mestre

O documento `00-catalogo-mestre-infraestrutura.md` permanece como referência central do inventário.

Este documento utiliza sua classificação:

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

O inventário de tipologias do documento `00` não será substituído nem reduzido por este documento.

Quando uma tipologia apresentar diferentes interpretações, nomenclaturas ou características regionais, essas diferenças deverão ser registradas.

## 2.1. O que é uma tipologia

Tipologia identifica a natureza, a função e o contexto de uma infraestrutura.

Exemplos:

- Neighborhood Street.
- Neighborhood Main Street.
- Urban Arterial.
- Freeway.
- Shared-Use Path.
- Streetcar Corridor.
- Diamond Interchange.
- Road Bridge.

Uma tipologia não determina necessariamente uma única largura, quantidade de faixas ou composição transversal.

## 2.2. O que é uma variação

Uma variação representa uma configuração diferente dentro de uma tipologia.

Exemplos:

- Neighborhood Street com estacionamento em ambos os lados.
- Neighborhood Street sem estacionamento.
- Neighborhood Street com ciclovia.
- Neighborhood Street com calçadas assimétricas.

As variações deverão ser avaliadas para determinar se podem utilizar a mesma estrutura modular.

## 2.3. O que é uma configuração operacional

A configuração operacional determina como a infraestrutura funciona.

Exemplos:

- Mão única ou mão dupla.
- Circulação compartilhada ou segregada.
- Acesso público ou restrito.
- Faixa exclusiva ou compartilhada.
- Circulação reversível.
- Acesso direto ou controlado.

Uma mudança operacional não deverá ser confundida automaticamente com uma nova tipologia.

## 2.4. O que é uma estrutura especializada

Algumas infraestruturas exigem geometrias e comportamentos próprios.

Exemplos:

- Ponte suspensa.
- Túnel escavado.
- Intercâmbio direcional.
- Linha ferroviária com aparelhos de mudança de via.

Nesses casos, não basta alterar a aparência ou a seção transversal de uma rua convencional.

# 3. Critérios de classificação

Cada tipologia deverá ser analisada considerando os seguintes aspectos.

| Dimensão | O que identificar |
|---|---|
| Função | Qual problema de mobilidade ou acesso resolve |
| Contexto | Onde costuma ser utilizada |
| Hierarquia | Qual seu papel na rede |
| Geometria | Como sua forma física é organizada |
| Composição | Quais elementos podem fazer parte dela |
| Operação | Como os usuários circulam |
| Acessibilidade | Quais requisitos de acesso precisam ser considerados |
| Conexões | Como se conecta a outras infraestruturas |
| Estrutura | Se é superficial, elevada ou subterrânea |
| Referências | Quais documentos e exemplos reais sustentam sua representação |

A classificação funcional deverá permanecer independente da composição física.

A FHWA utiliza sete classes funcionais: Interstate, Other Freeways and Expressways, Other Principal Arterials, Minor Arterials, Major Collectors, Minor Collectors e Local. A classificação também considera o papel da via e o grau de acesso aos terrenos adjacentes.

Referência: [FHWA — Highway Performance Monitoring System, Functional Classification](https://www.fhwa.dot.gov/policyinformation/hpms/fieldmanual/page07.cfm).

# 4. Tipologias por família

## 4.1. INF-01 — Ruas locais e residenciais

**Função geral:** proporcionar acesso aos imóveis e organizar a circulação cotidiana dentro dos bairros.

As ruas locais representam a infraestrutura de menor escala da malha urbana. Sua função não é necessariamente maximizar a capacidade de tráfego, mas permitir acesso, circulação local, caminhabilidade e integração com os espaços residenciais.

### 4.1.1. Neighborhood Street

Rua local de bairro, geralmente associada a áreas residenciais e atividades cotidianas.

Características a pesquisar:

- Relação entre pista e calçadas.
- Estacionamento paralelo.
- Arborização e faixas verdes.
- Acessos a garagens.
- Elementos de redução de velocidade.
- Travessias de pedestres.
- Infraestrutura cicloviária.
- Drenagem e paisagismo.

**Distinção importante:** uma Neighborhood Street não é definida exclusivamente pela largura da pista. Sua relação com os imóveis, velocidade, usuários e atividades locais também é importante.

Referência: [NACTO — Neighborhood Street](https://nacto.org/publication/urban-street-design-guide/streets/neighborhood-street/).

### 4.1.2. Residential Shared Street

Rua compartilhada na qual a organização física e operacional favorece a convivência entre diferentes usuários.

Deverão ser investigados:

- Prioridade de pedestres.
- Velocidade de circulação.
- Ausência ou redução de separações convencionais.
- Materiais e tratamentos de pavimentação.
- Mobiliário urbano.
- Organização dos acessos.
- Limites de circulação de veículos.

Não deverá ser tratada simplesmente como uma rua convencional com calçadas removidas.

### 4.1.3. Yield Street

Rua com operação que permite ou exige que os veículos cedam passagem em determinadas condições, devido à largura ou à organização do espaço disponível.

A pesquisa deverá distinguir:

- Yield Street como tratamento de desenho urbano.
- Regras de prioridade.
- Largura útil para passagem.
- Bolsões ou áreas de acomodação.
- Sinalização e comportamento esperado.

### 4.1.4. Woonerf-inspired Shared Street

Configuração inspirada no conceito de espaço compartilhado utilizado em áreas urbanas europeias.

Deverá ser tratada como referência de desenho e operação, não como sinônimo universal de qualquer rua compartilhada.

A pesquisa deverá identificar quais características podem ser aplicadas ao pacote norte-americano e quais dependem de contexto regional.

### 4.1.5. Cul-de-sac, Dead-end, Loop e Crescent Streets

Essas configurações representam geometrias e organizações diferentes da rede local.

- **Cul-de-sac:** rua sem saída com área terminal de manobra ou retorno.
- **Dead-end Street:** rua que termina sem conexão viária de continuidade.
- **Loop Street:** configuração em circuito que permite retorno à rede.
- **Crescent Street:** configuração curva em arco, normalmente integrada a uma malha residencial.

Essas configurações não devem ser confundidas com perfis transversais. Elas descrevem principalmente a organização geométrica da rede.

### 4.1.6. Alleys

Alley é uma via secundária de acesso, frequentemente posicionada nos fundos de lotes ou entre edificações.

Deverão ser diferenciadas:

- Residential Alley.
- Commercial Alley.
- Green Alley.
- Service Alley.
- Rear-access Lane.

Aspectos importantes:

- Acesso a garagens e áreas de serviço.
- Coleta de resíduos.
- Drenagem.
- Infraestrutura de utilidades.
- Circulação de veículos de serviço.
- Relação com fachadas e fundos de lotes.

Uma alley não deve ser tratada automaticamente como uma rua local estreita.

Referência: [NACTO — Urban Street Design Guide](https://nacto.org/publication/urban-street-design-guide/), especialmente Green Alley, Commercial Alley e Residential Shared Street.

---

## 4.2. INF-02 — Ruas comerciais e coletoras

**Função geral:** conectar áreas urbanas, distribuir tráfego e atender atividades comerciais, residenciais e de serviço.

Essa família possui uma relação particularmente importante entre circulação, atividades de calçada, estacionamento, carga e descarga e transporte coletivo.

### 4.2.1. Neighborhood Main Street

Rua comercial de bairro, com forte relação entre o espaço público e as atividades das edificações.

Características:

- Fachadas comerciais próximas à calçada.
- Fluxo significativo de pedestres.
- Estacionamento de curta duração.
- Áreas de carga e descarga.
- Paradas de transporte coletivo.
- Travessias frequentes.
- Possibilidade de estacionamento paralelo ou outras configurações de meio-fio.

A NACTO destaca que Main Streets podem possuir diferentes organizações de faixas e que intervenções de reorganização viária podem reduzir conflitos entre conversões, estacionamento e circulação.

Referência: [NACTO — Neighborhood Main Street](https://nacto.org/publication/urban-street-design-guide/streets/neighborhood-main-street/).

### 4.2.2. Downtown Main Street

Rua comercial de área central, frequentemente submetida a maior intensidade de atividades e conflitos entre diferentes usuários.

A pesquisa deverá contemplar:

- Calçadas de maior capacidade.
- Áreas de embarque e desembarque.
- Carga e descarga.
- Paradas de ônibus.
- Estacionamento rotativo.
- Acesso a estacionamentos.
- Ciclovias e infraestrutura protegida.
- Circulação de mão única e mão dupla.

### 4.2.3. Mixed-Use Street

Rua associada a usos mistos, com combinação de atividades residenciais, comerciais e institucionais.

Não deverá ser considerada uma tipologia geométrica única. Seu principal diferencial está no contexto de uso do solo e nas demandas geradas pelas atividades adjacentes.

### 4.2.4. Collector Streets

Vias responsáveis por conectar ruas locais a vias de maior hierarquia.

A pesquisa deverá separar:

- Minor Collector.
- Major Collector.
- Residential Collector.
- Commercial Collector.
- Industrial Collector.

A distinção entre Major Collector e Minor Collector pertence à classificação funcional e não determina, isoladamente, a quantidade de faixas ou a largura da via.

### 4.2.5. Commercial Streets com estacionamento angular

O estacionamento angular merece tratamento próprio porque altera a geometria de ocupação do meio-fio e a operação da via.

Variações a documentar:

- 30-degree angled parking.
- 45-degree angled parking.
- 60-degree angled parking.
- 90-degree perpendicular parking.
- Back-in angled parking.
- Front-in angled parking.

Não é suficiente substituir uma faixa de estacionamento paralelo por uma área mais larga.

É necessário considerar:

- Ângulo das vagas.
- Comprimento e profundidade da vaga.
- Corredor de manobra.
- Sentido de circulação.
- Entrada e saída.
- Visibilidade.
- Conflitos com ciclovias.
- Relação com calçadas e travessias.

A geometria deve ser validada como uma instalação própria.

### 4.2.6. Industrial Collector e Warehouse Access Street

Vias destinadas à distribuição de tráfego industrial e acesso a instalações logísticas.

A pesquisa deverá considerar:

- Caminhões e veículos pesados.
- Raios de giro.
- Acessos a docas.
- Áreas de espera.
- Faixas de conversão.
- Restrição de estacionamento.
- Resistência e materiais de pavimentação.
- Operação de veículos de grande porte.

---

## 4.3. INF-03 — Avenidas e vias arteriais

**Função geral:** conectar diferentes partes da cidade e suportar deslocamentos de maior alcance.

As vias arteriais podem assumir configurações físicas muito diferentes, desde corredores urbanos com intenso comércio até grandes avenidas divididas.

### 4.3.1. Urban Arterial

Via arterial urbana que conecta setores da cidade e concentra fluxos de circulação.

Variações:

- Undivided Arterial.
- Divided Arterial.
- Arterial with Center Turn Lane.
- Arterial with Raised Median.
- Arterial with Landscaped Median.
- Arterial with Barrier Median.
- Arterial with Frontage Roads.

A hierarquia funcional deverá ser registrada separadamente da seção transversal.

### 4.3.2. Divided Urban Arterial

Arterial com separação física ou funcional entre os sentidos de circulação.

Elementos a pesquisar:

- Canteiro central.
- Barreiras.
- Aberturas no canteiro.
- Faixas de conversão.
- Travessias.
- Retornos.
- Acessos laterais.
- Corredores de transporte coletivo.

A presença de um canteiro central não significa necessariamente que a via seja de acesso controlado.

### 4.3.3. One-Way Arterial

Via arterial de sentido único.

Deverá contemplar:

- Distribuição das faixas.
- Conversões.
- Estacionamento.
- Acesso comercial.
- Travessias.
- Integração com vias paralelas.

Paired One-Way Arterials devem ser documentadas como configuração de rede, não simplesmente como duas vias individuais de mão única.

### 4.3.4. Urban Boulevard

Avenida com organização paisagística e espaço público integrado.

Variações a pesquisar:

- Grand Boulevard.
- Residential Boulevard.
- Commercial Boulevard.
- Divided Boulevard.
- Landscaped Boulevard.
- Transit Boulevard.

Elementos relevantes:

- Canteiro central.
- Arborização.
- Passeios.
- Ciclovias.
- Corredores de transporte.
- Áreas verdes.
- Travessias e acessos.

### 4.3.5. Parkway

Via com características paisagísticas e relação com áreas verdes, parques ou corredores cênicos.

A pesquisa deverá distinguir:

- Scenic Urban Parkway.
- Limited-Access Parkway.
- Residential Parkway.
- Park Road.

Nem toda Parkway é uma freeway, e nem toda via arborizada deve receber essa classificação.

### 4.3.6. Arteriais com transporte coletivo

As configurações especiais deverão ser diferenciadas pelo posicionamento e pelo grau de segregação do transporte.

- Center Busway.
- Side Busway.
- Median Busway.
- Light Rail Corridor.
- Streetcar Corridor.
- Parallel Transitway.

A presença de transporte coletivo não define, sozinha, a hierarquia da via.

Referências:

- [NACTO — Urban Street Design Guide](https://nacto.org/publication/urban-street-design-guide/).
- [NACTO — Transit Street Design Guide](https://nacto.org/publication/transit-street-design-guide/).

---

## 4.4. INF-04 — Rodovias e vias de acesso controlado

**Função geral:** representar deslocamentos regionais e nacionais, com diferentes níveis de acesso, capacidade e velocidade.

Esta família exige distinções especialmente rigorosas entre estradas rurais, highways, expressways e freeways.

### 4.4.1. Rural Local Road

Via rural de acesso local, conectando propriedades, pequenas localidades e atividades agrícolas.

A pesquisa deverá contemplar:

- Pavimentada e não pavimentada.
- Gravel Road.
- Dirt Road.
- Farm Access Road.
- Ranch Access Road.
- Forestry Road.

A existência de pavimentação não define a hierarquia funcional.

### 4.4.2. Rural Collector

Via que reúne tráfego de estradas locais e o conduz para arteriais ou outras vias de maior importância.

Variações:

- Rural Major Collector.
- Rural Minor Collector.

Devem ser consideradas as características de acesso a propriedades, topografia e integração com a rede rural.

### 4.4.3. Rural Highway

Rodovia rural com função de ligação entre regiões e localidades.

Variações relevantes:

- Two-Lane Rural Highway.
- Three-Lane Rural Highway.
- Divided Rural Highway.
- Rural Highway with Passing Lane.
- Rural Highway with Climbing Lane.
- Rural Highway with Shoulders.

A pesquisa deverá observar:

- Geometria horizontal.
- Geometria vertical.
- Acostamentos.
- Visibilidade.
- Veículo de projeto.
- Segurança lateral.
- Interseções.
- Acessos adjacentes.

### 4.4.4. Highway

Termo amplo utilizado para diferentes categorias de rodovias nos Estados Unidos.

Não deverá ser tratado como sinônimo automático de freeway.

Uma highway pode apresentar interseções em nível, acessos a propriedades ou outras condições, dependendo de sua classificação e configuração.

### 4.4.5. Expressway

Via de maior capacidade e controle de acessos, cuja configuração pode variar.

A pesquisa deverá distinguir:

- Urban Expressway.
- Suburban Expressway.
- Rural Expressway.
- Divided Expressway.
- Undivided Expressway.
- Depressed Expressway.
- Elevated Expressway.

Não se deverá presumir que todas as expressways possuem o mesmo nível de controle de acesso das freeways.

### 4.4.6. Freeway

Via de acesso controlado, com separação dos fluxos e conexões realizadas por sistemas apropriados.

Elementos característicos:

- Rampas de entrada e saída.
- Intercâmbios.
- Faixas auxiliares.
- Collector-Distributor Roads.
- Frontage Roads, quando aplicáveis.
- Barreiras centrais.
- Acostamentos.
- Managed Lanes.
- HOV e HOT Lanes.

**Regra de representação:** freeways e outras vias de acesso controlado não devem permitir conexões convencionais de acesso direto a lotes. A integração com a rede deverá utilizar conexões apropriadas.

### 4.4.7. HOV, HOT e Managed Lanes

Essas categorias representam configurações operacionais de faixas, não tipologias independentes de rodovia.

- **HOV Lane:** faixa destinada a veículos com ocupação mínima estabelecida.
- **HOT Lane:** faixa com operação de acesso condicionado, podendo envolver cobrança e regras de elegibilidade.
- **Managed Lane:** categoria mais ampla de gestão operacional de faixas.

A pesquisa deverá identificar regras de acesso, sinalização e transições.

### Referências prioritárias

- [FHWA — Highway Design](https://highways.dot.gov/federal-lands/pddm/highway-design).
- [FHWA — Functional Classification](https://www.fhwa.dot.gov/policyinformation/hpms/fieldmanual/page07.cfm).

---

## 4.5. INF-05 — Estacionamento e infraestrutura de meio-fio

**Função geral:** representar o uso funcional da borda viária e a relação entre circulação, estacionamento, acesso e atividades urbanas.

Esta família não deve ser reduzida a uma coleção de elementos decorativos.

### 4.5.1. Parallel Parking

Estacionamento paralelo ao meio-fio.

Variações:

- Um lado.
- Ambos os lados.
- Via de mão única.
- Integração com áreas de carga.
- Integração com ciclovias protegidas.

Deverão ser consideradas as zonas de abertura de portas, visibilidade, circulação e manobra.

### 4.5.2. Angled Parking

Estacionamento em ângulo, exigindo organização própria de vagas e manobras.

Deverão ser pesquisados separadamente os ângulos de 30°, 45° e 60°.

### 4.5.3. Perpendicular Parking

Estacionamento a 90 graus em relação à borda de referência.

Deverá ser diferenciado do estacionamento angular, incluindo requisitos de profundidade, corredor de manobra e visibilidade.

### 4.5.4. Loading Zone

Área destinada à carga e descarga.

Variações:

- Commercial Loading Zone.
- Freight Loading Zone.
- Delivery Zone.
- Passenger Pick-Up Zone.
- Passenger Drop-Off Zone.

A operação poderá variar conforme horário, tipo de veículo e restrições locais.

### 4.5.5. Curb Extensions e Bulb-Outs

Extensões físicas do meio-fio que alteram a geometria da calçada e da pista.

Aplicações:

- Redução da distância de travessia.
- Organização do estacionamento.
- Melhoria da visibilidade.
- Redução de raios de conversão.
- Criação de áreas de espera.
- Integração com paradas de ônibus.

### 4.5.6. Parklets

Estruturas que ocupam temporariamente ou permanentemente parte do espaço anteriormente destinado a estacionamento ou pista.

Deverão ser diferenciadas de calçadas convencionais e praças.

### 4.5.7. Infraestrutura verde

Elementos como:

- Tree Pits.
- Bioswales.
- Planter Strips.
- Flow-Through Planters.
- Pervious Strips.

Devem ser considerados tanto pela aparência quanto pela função de drenagem e organização do espaço.

Referência: [NACTO — Urban Street Design Guide](https://nacto.org/publication/urban-street-design-guide/).

---

## 4.6. INF-06 — Transporte coletivo e infraestrutura ferroviária

**Função geral:** representar sistemas de transporte coletivo que utilizam vias compartilhadas, faixas segregadas, corredores exclusivos ou infraestrutura ferroviária.

### 4.6.1. Shared Bus Lane

Faixa na qual ônibus compartilham o espaço com outros veículos autorizados.

Deverá ser diferenciada de uma faixa exclusiva.

### 4.6.2. Curbside Bus Lane

Faixa de ônibus junto ao meio-fio.

Aspectos a pesquisar:

- Acesso a pontos de parada.
- Interferência de estacionamento.
- Carga e descarga.
- Conversões.
- Restrições de horário.
- Fiscalização e sinalização.

### 4.6.3. Offset Bus Lane

Faixa de ônibus posicionada afastada do meio-fio, permitindo determinadas atividades na borda da via.

Deverá ser diferenciada da configuração curbside e da faixa central.

### 4.6.4. Center-Running Bus Lane e Median Busway

Infraestrutura de ônibus localizada no centro da via ou no canteiro central.

A pesquisa deverá contemplar:

- Plataformas.
- Acesso dos passageiros.
- Travessias.
- Separação física.
- Prioridade semafórica.
- Conexões com faixas convencionais.

### 4.6.5. BRT Corridor

Corredor de transporte coletivo que reúne características operacionais e físicas destinadas a melhorar a capacidade e a confiabilidade do serviço.

Não deverá ser representado simplesmente como uma faixa de ônibus com outra textura.

Deverão ser pesquisados:

- Segregação.
- Estações.
- Embarque e desembarque.
- Prioridade semafórica.
- Operação das linhas.
- Ultrapassagem.
- Acessibilidade.
- Integração com outros modos.

### 4.6.6. Streetcar

Sistema ferroviário urbano que pode operar compartilhando a rua com outros veículos ou em faixa dedicada.

Variações:

- Shared Traffic.
- Dedicated Lane.
- Side Running.
- Center Running.

O sistema exige trilhos contínuos, geometria própria e integração com cruzamentos.

### 4.6.7. Light Rail

Sistema ferroviário urbano com diferentes configurações de segregação.

Variações:

- Street Running.
- Median Running.
- Dedicated Surface Corridor.
- Elevated.
- Underground.

A classificação deverá registrar o tipo de direito de passagem e a relação com o tráfego rodoviário.

### 4.6.8. Trilhos, aparelhos de mudança de via e plataformas

A infraestrutura ferroviária deverá possuir representações específicas para:

- Single Track.
- Double Track.
- Multiple Track.
- Rail Switch.
- Rail Junction.
- Track Crossing.
- Track Separation.
- Side Platform.
- Center Platform.
- Trackside Platform.

Uma ferrovia não pode ser reduzida a uma faixa visualmente diferente.

### 4.6.9. Estações e paradas

Deverão ser diferenciadas:

- Curbside Bus Stop.
- Boarding Bulb Stop.
- Side Boarding Island.
- In-Street Boarding Island.
- Median Boarding Platform.
- Center Platform Station.
- Side Platform Station.
- On-Street Terminal.

As plataformas e áreas de embarque possuem requisitos geométricos e de acessibilidade próprios.

Referências:

- [NACTO — Transit Street Design Guide](https://nacto.org/publication/transit-street-design-guide/).
- [NACTO — Transit Streets](https://nacto.org/publication/urban-street-design-guide/street-design-elements/transit-streets/).

---

## 4.7. INF-07 — Infraestrutura cicloviária e pedonal

**Função geral:** representar redes de mobilidade ativa, incluindo instalações junto às ruas e caminhos independentes.

### 4.7.1. Conventional Bike Lane

Faixa cicloviária demarcada na pista, sem separação física contínua dos veículos motorizados.

Deverá ser diferenciada de instalações protegidas.

### 4.7.2. Buffered Bike Lane

Faixa cicloviária acompanhada de uma área de separação demarcada.

O buffer não deve ser confundido automaticamente com proteção física.

### 4.7.3. Protected Bike Lane

Instalação cicloviária separada do tráfego motorizado por elementos físicos ou outras formas de proteção.

A NACTO descreve a configuração protegida como uma instalação que combina faixa cicloviária e separação, podendo utilizar elementos como meio-fio, canteiro ou delineadores flexíveis.

Referência: [NACTO — Protected Bike Lanes](https://nacto.org/publication/urban-bikeway-design-guide/designing-bikeways-for-all-ages-and-abilities/protected-bike-lanes/).

### 4.7.4. One-Way e Two-Way Cycle Track

Ciclovias segregadas que podem operar em um ou nos dois sentidos.

Deverão ser avaliadas:

- Direção de circulação.
- Posição em relação à via.
- Acessos.
- Travessias.
- Conexões com outras instalações.
- Proteção nos cruzamentos.

### 4.7.5. Bike Boulevard

Rua de baixa velocidade e volume de tráfego motorizado reduzido, adaptada para priorizar a circulação de bicicletas.

Não deve ser confundida com ciclovia exclusiva.

### 4.7.6. Shared-Use Path

Caminho destinado ao uso compartilhado por pedestres, ciclistas e outros usuários autorizados.

A NACTO diferencia Shared-Use Paths de Sidepaths:

- Shared-Use Path normalmente possui alinhamento independente da via motorizada.
- Sidepath acompanha a rodovia dentro de seu direito de passagem.

Essa distinção afeta a forma como as instalações se conectam às ruas e atravessam interseções.

Referência: [NACTO — Paths](https://nacto.org/publication/urban-bikeway-design-guide/designing-bikeways-for-all-ages-and-abilities/paths/).

### 4.7.7. Sidepath

Caminho compartilhado localizado junto à rodovia, normalmente bidirecional.

Deverá ser representado com atenção à relação com as interseções, acessos e travessias.

### 4.7.8. Pedestrian Sidewalk

Infraestrutura pedonal longitudinal junto à via.

A documentação deverá diferenciar:

- Faixa livre de circulação.
- Faixa de mobiliário.
- Faixa de serviço.
- Faixa de paisagismo.
- Acessos a edificações.
- Rampas e travessias.

### 4.7.9. Pedestrian Mall e Pedestrian Street

Espaços destinados prioritariamente ou exclusivamente à circulação de pedestres, conforme suas regras de acesso.

Não devem ser tratados como uma rua comum sem tráfego.

### 4.7.10. Acessibilidade

A acessibilidade deverá ser analisada como requisito transversal, e não como uma tipologia visual isolada.

A pesquisa deverá contemplar:

- Rotas acessíveis contínuas.
- Largura livre.
- Inclinação.
- Rampas de meio-fio.
- Superfícies de advertência detectáveis.
- Travessias.
- Sinalização acessível.
- Acesso a paradas e plataformas.

A PROWAG, publicada pelo U.S. Access Board, trata de componentes como calçadas, ruas, travessias, rampas de meio-fio, sinais de pedestres, estacionamento na via e caminhos compartilhados.

Referências:

- [U.S. Access Board — PROWAG](https://www.access-board.gov/prowag/).
- [U.S. Access Board — Technical Requirements](https://www.access-board.gov/prowag/technical.html).

---

## 4.8. INF-08 — Conexões rodoviárias e interseções

**Função geral:** representar a geometria e a operação dos pontos nos quais infraestruturas se encontram, cruzam ou distribuem movimentos.

Esta família não deve ser modelada como uma coleção de segmentos lineares.

### 4.8.1. Three-Leg e Four-Leg Intersections

Interseções de três e quatro aproximações.

A pesquisa deverá contemplar:

- Geometria.
- Ângulos.
- Raios de conversão.
- Faixas de conversão.
- Travessias.
- Ilhas de canalização.
- Sinalização.
- Semáforos.
- Movimentos permitidos.

### 4.8.2. T-Intersection e Y-Intersection

Configurações geométricas que exigem tratamento específico de aproximações e movimentos.

Não devem ser identificadas apenas pelo número de vias conectadas.

### 4.8.3. Roundabouts

Interseções circulares com operação baseada na circulação ao redor de uma ilha central e regras próprias de prioridade.

Deverão ser diferenciadas:

- Mini-Roundabout.
- Modern Roundabout.
- Traffic Circle.
- Neighborhood Traffic Circle.

Esses termos não devem ser tratados como sinônimos automáticos.

### 4.8.4. Diverging Diamond Interchange

Intercâmbio no qual os fluxos de uma via arterial se cruzam para organizar determinados movimentos de conversão.

Deverá ser pesquisado como sistema especializado de interseção, com geometria, sinalização e movimentos próprios.

### 4.8.5. Median U-Turn e Restricted Crossing U-Turn

Configurações que reorganizam os movimentos de conversão por meio de retornos e restrições de movimentos diretos.

A representação deverá incluir a geometria das áreas de retorno e suas conexões com a via principal.

### 4.8.6. Rampas

Rampas deverão ser classificadas pelo movimento que realizam e pela relação entre as vias conectadas.

Variações:

- On-Ramp.
- Off-Ramp.
- Direct Connector.
- Semi-Direct Connector.
- Loop Ramp.
- Directional Ramp.
- Semi-Directional Ramp.
- Slip Ramp.

A geometria deverá considerar:

- Curvatura.
- Inclinação.
- Transição de largura.
- Faixas de aceleração e desaceleração.
- Convergência e divergência.
- Visibilidade.
- Continuidade.

### 4.8.7. Intercâmbios rodoviários

O inventário deverá manter a distinção entre:

- Diamond.
- Partial Cloverleaf.
- Full Cloverleaf.
- Trumpet.
- Directional.
- Semi-Directional.
- Single-Point Urban Interchange.
- Diverging Diamond.
- Stack.
- Configurações híbridas.

A FHWA possui materiais de inventário de elementos rodoviários que identificam diferentes tipos de intercâmbio, incluindo Diamond, Cloverleaf, Trumpet, Directional, Single Point e Diverging Diamond.

Referência: [FHWA — MIRE Fundamentals Data Elements](https://highways.dot.gov/media/30166).

A seleção de um intercâmbio não depende apenas de sua forma. Deve considerar volumes, topografia, espaço disponível, vias conectadas e características dos movimentos.

### 4.8.8. Conexões e transições de faixa

Deverão ser diferenciadas:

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

Esses elementos representam operações e geometrias distintas, mesmo quando compartilham partes de uma seção transversal.

---

## 4.9. INF-09 — Estruturas especiais e infraestrutura em diferentes níveis

**Função geral:** representar infraestruturas que utilizam diferentes cotas, atravessam obstáculos ou exigem estruturas de engenharia próprias.

### 4.9.1. Elevated Road

Via construída em nível superior ao terreno adjacente.

A pesquisa deverá considerar:

- Altura.
- Pilares.
- Vãos.
- Estruturas de suporte.
- Barreiras.
- Acessos.
- Transições.
- Relação com o terreno inferior.

### 4.9.2. Road Bridge

Ponte destinada à circulação rodoviária.

Deverá ser diferenciada da via de acesso e dos elementos estruturais.

Variações construtivas a pesquisar:

- Beam Bridge.
- Truss Bridge.
- Arch Bridge.
- Suspension Bridge.
- Cable-Stayed Bridge.
- Movable Bridge.
- Bascule Bridge.

### 4.9.3. Viaduct

Estrutura elevada que permite a continuidade de uma infraestrutura sobre áreas, vias ou obstáculos.

Deverá ser diferenciada de uma ponte convencional por sua configuração e extensão estrutural, sem impor uma definição universal baseada apenas no comprimento.

### 4.9.4. Road Tunnel

Infraestrutura subterrânea destinada à circulação rodoviária.

Variações:

- Cut-and-Cover Tunnel.
- Bored Tunnel.
- Urban Road Tunnel.
- Highway Tunnel.
- Freeway Tunnel.

A documentação deverá contemplar:

- Portais.
- Seção interna.
- Ventilação.
- Iluminação.
- Drenagem.
- Saídas de emergência.
- Sistemas de segurança.
- Transições verticais.

### 4.9.5. Underpass

Passagem inferior que permite a continuidade de uma via sob outra infraestrutura.

Deverá ser diferenciada de um túnel extenso, especialmente quando a estrutura é determinada por uma interseção em níveis diferentes.

### 4.9.6. Pedestrian e Bicycle Bridges

Estruturas dedicadas a pedestres ou bicicletas.

Deverão contemplar acessos, inclinações, rampas, escadas quando aplicáveis e continuidade da rota.

### 4.9.7. Elementos estruturais

O catálogo deverá pesquisar individualmente:

- Bridge Deck.
- Bridge Abutment.
- Pier.
- Column.
- Support Structure.
- Retaining Wall.
- Tunnel Portal.
- Expansion Joint.
- Parapet.
- Structural Barrier.
- Drainage Structure.

Uma ponte não deve ser representada como uma rua convencional simplesmente deslocada verticalmente.

Referência inicial: [FHWA — Highway Design](https://highways.dot.gov/federal-lands/pddm/highway-design).

---

## 4.10. INF-10 — Infraestrutura regional, industrial e de uso especial

**Função geral:** representar infraestruturas cuja finalidade ou contexto não se enquadra adequadamente nas ruas urbanas convencionais.

### 4.10.1. Park Road e Scenic Parkway

Vias de circulação em parques e áreas recreativas.

A pesquisa deverá contemplar:

- Acessos a atrações.
- Estacionamentos.
- Áreas de parada.
- Mirantes.
- Caminhos compartilhados.
- Restrições de circulação.
- Integração paisagística.

### 4.10.2. Agricultural Access Road

Via de acesso a propriedades agrícolas, instalações rurais e áreas de produção.

Deverá considerar:

- Veículos agrícolas.
- Caminhões.
- Pavimentação.
- Condições de terreno.
- Larguras e áreas de manobra.
- Conexões com estradas rurais.

### 4.10.3. Industrial Access Road e Freight Corridor

Infraestrutura voltada ao transporte de cargas e à integração logística.

A pesquisa deverá considerar:

- Veículos pesados.
- Geometria de manobra.
- Acesso a armazéns.
- Conexão com rodovias.
- Áreas de espera.
- Controle de acesso.
- Restrição de circulação.

### 4.10.4. Airport Access Road

Infraestrutura de acesso a aeroportos.

Deverá distinguir:

- Terminal Access Road.
- Airport Perimeter Road.
- Airport Service Road.
- Cargo Access Road.
- Airport Internal Road.

A relação entre acesso público, serviço e circulação restrita é parte importante da classificação.

### 4.10.5. Port Access Road

Vias de acesso a instalações portuárias e terminais de carga.

Variações:

- Container Terminal Road.
- Freight Terminal Road.
- Dock Access Road.
- Port Service Road.

### 4.10.6. Emergency Access Road

Infraestrutura destinada a veículos de emergência, manutenção ou serviço.

Deverá contemplar restrições, controle de acesso e compatibilidade com veículos específicos.

### 4.10.7. Temporary Road e Event Street

Infraestruturas temporárias ou utilizadas em condições especiais.

Variações:

- Construction Access Road.
- Detour Road.
- Temporary Pedestrian Route.
- Temporary Bicycle Route.
- Event Street.
- Festival Street.
- Temporary Pedestrian Plaza.

A temporariedade deve ser considerada como característica operacional e de ciclo de vida, não apenas visual.

# 5. Referências técnicas e sua aplicação

As fontes deverão ser utilizadas conforme sua finalidade. Uma publicação de desenho urbano não deve ser tratada automaticamente como norma obrigatória.

| Fonte | Aplicação principal |
|---|---|
| FHWA | Classificação funcional, rodovias, segurança e engenharia viária |
| AASHTO | Referências de projeto geométrico e instalações de transporte |
| NACTO Urban Street Design Guide | Ruas urbanas, desenho de calçadas, interseções e espaço público |
| NACTO Transit Street Design Guide | Corredores de ônibus, streetcars, estações e plataformas |
| NACTO Urban Bikeway Design Guide | Infraestrutura cicloviária e caminhos compartilhados |
| U.S. Access Board / PROWAG | Acessibilidade em espaços públicos |
| MUTCD | Sinalização, marcações e controle de tráfego |
| State DOTs | Manuais e desenhos-padrão estaduais |
| Municipal DOTs | Configurações e referências locais |
| Agências de transporte | Infraestrutura de ônibus e sistemas ferroviários |

## 5.1. Referências principais

### A. NACTO — Urban Street Design Guide

https://nacto.org/publication/urban-street-design-guide/

Aplicações:

- Downtown Streets.
- Neighborhood Streets.
- Main Streets.
- Yield Streets.
- Boulevards.
- Alleys.
- Shared Streets.
- Transit Corridors.
- Interseções.
- Calçadas e elementos urbanos.

### B. NACTO — Transit Street Design Guide

https://nacto.org/publication/transit-street-design-guide/

Aplicações:

- Bus Lanes.
- Transitways.
- Center-Running Transit.
- Median Transit.
- Streetcar.
- Light Rail.
- Estações e paradas.
- Plataformas.
- Integração com bicicletas e pedestres.

### C. NACTO — Urban Bikeway Design Guide, Third Edition

https://nacto.org/publication/urban-bikeway-design-guide/

A terceira edição foi publicada em 2025.

Aplicações:

- Bike Boulevards.
- Conventional Bike Lanes.
- Protected Bike Lanes.
- Shared-Use Paths.
- Sidepaths.
- Interseções cicloviárias.
- Transições.
- Conexões entre instalações.

### D. FHWA — Functional Classification

https://www.fhwa.dot.gov/policyinformation/hpms/fieldmanual/page07.cfm

Aplicação:

- Classificação funcional das vias.
- Hierarquia da rede.
- Diferenciação entre arteriais, coletoras e locais.
- Contextos urbanos e rurais.

### E. FHWA — Highway Design

https://highways.dot.gov/federal-lands/pddm/highway-design

Aplicação:

- Geometria horizontal e vertical.
- Seção transversal.
- Curvas.
- Distância de visibilidade.
- Interseções.
- Segurança lateral.

### F. FHWA — MUTCD, 11th Edition with Revision 1

https://mutcd.fhwa.dot.gov/kno_11th_Editionr1.htm

A referência vigente consultada é a 11ª edição com Revision 1, datada de dezembro de 2025, com vigência a partir de 5 de março de 2026.

Aplicações:

- Sinalização vertical.
- Marcação viária.
- Semáforos.
- Sinalização de freeways e expressways.
- Sinalização cicloviária.
- Travessias ferroviárias.
- Controle temporário de tráfego.

### G. U.S. Access Board — PROWAG

https://www.access-board.gov/prowag/

Aplicações:

- Rotas pedonais acessíveis.
- Calçadas.
- Rampas de meio-fio.
- Travessias.
- Sinais acessíveis.
- Estacionamento na via.
- Paradas de transporte coletivo.
- Caminhos compartilhados.

### H. FHWA — MIRE

https://highways.dot.gov/media/30166

Aplicações:

- Inventário de elementos rodoviários.
- Classificação de intercâmbios.
- Rampas.
- Características da infraestrutura.
- Identificação de atributos relevantes para redes viárias.

# 6. Política de registro das referências

Cada referência utilizada para documentar uma tipologia deverá ser registrada com os seguintes campos:

| Campo | Descrição |
|---|---|
| ID da referência | Identificador interno |
| Nome | Nome oficial da publicação ou projeto |
| Instituição | Organização responsável |
| País ou região | Contexto geográfico |
| Tipo | Norma, manual, guia, projeto ou exemplo real |
| URL | Endereço da fonte |
| Data ou edição | Versão consultada |
| Tipologias relacionadas | Itens que a referência ajuda a documentar |
| Informações extraídas | Características efetivamente confirmadas |
| Limitações | Restrições de aplicação da fonte |
| Data de consulta | Quando foi consultada |

Uma fotografia de uma rua real pode comprovar que determinada configuração existe, mas não necessariamente comprova suas dimensões ou conformidade normativa.

Da mesma forma, um desenho técnico de um projeto específico não deve ser generalizado para toda uma categoria.

# 7. Ficha técnica individual de tipologia

Cada tipologia deverá receber uma ficha própria, seguindo este modelo.

## 7.1. Identificação

- **ID:** identificador estável.
- **Nome em inglês:** nomenclatura de referência.
- **Nome em português:** tradução funcional.
- **Família:** código INF correspondente.
- **Sinônimos:** outros nomes encontrados.
- **Status:** identificada, pesquisada, especificada ou pendente.

## 7.2. Caracterização

- Finalidade.
- Contexto de utilização.
- Papel na rede.
- Hierarquia funcional, quando aplicável.
- Tipos de ambiente.
- Relação com o uso do solo.

## 7.3. Características físicas

- Configuração geral.
- Geometria.
- Seção transversal típica.
- Elementos constituintes.
- Materiais observados.
- Variações físicas.
- Condições de elevação.

## 7.4. Características operacionais

- Usuários permitidos.
- Sentidos de circulação.
- Prioridade.
- Velocidade de referência, quando disponível.
- Acesso a lotes.
- Restrições operacionais.
- Compatibilidade com transporte coletivo.

## 7.5. Conectividade

- Conexões convencionais.
- Interseções compatíveis.
- Transições necessárias.
- Restrições de acesso.
- Continuidade cicloviária e pedonal.
- Compatibilidade com estruturas especiais.

## 7.6. Referências visuais

Cada tipologia deverá possuir, sempre que possível:

1. Fotografia em contexto real.
2. Fotografia em perspectiva próxima.
3. Fotografia ou desenho da seção transversal.
4. Diagrama de planta.
5. Exemplo de interseção ou conexão.
6. Referência de materiais e elementos físicos.

## 7.7. Referências técnicas

- Fontes normativas.
- Guias técnicos.
- Desenhos-padrão.
- Projetos reais.
- Dimensões identificadas.
- Limitações de aplicação.

## 7.8. Mapeamento para o Urbanworks

- Perfil pronto possível.
- Variações modulares.
- Elementos necessários.
- Sistemas especializados.
- Conexões necessárias.
- Requisitos de renderização.
- Requisitos de simulação.
- Lacunas arquiteturais.

## 7.9. Maturidade

Utilizar os níveis definidos no documento `00`:

- L0 — Identificada.
- L1 — Pesquisada.
- L2 — Especificada.
- L3 — Modelada.
- L4 — Implementada.
- L5 — Validada.

Não atribuir um nível sem evidências correspondentes.

# 8. Distinções que precisam ser preservadas

As seguintes distinções são particularmente importantes para evitar um catálogo visualmente amplo, mas tecnicamente superficial.

| Conceitos | Distinção obrigatória |
|---|---|
| Highway × Freeway | Highway é uma categoria ampla; freeway possui acesso controlado |
| Arterial × Boulevard | A primeira descreve papel funcional; a segunda pode descrever uma configuração urbana e paisagística |
| Collector × Local | Possuem funções diferentes na distribuição da rede |
| Alley × Narrow Street | Alley possui função e relação com os lotes específicas |
| Shared Street × Pedestrian Street | Uma pode admitir circulação veicular compartilhada; a outra possui prioridade ou restrição pedonal |
| Bike Lane × Protected Bike Lane | A proteção física altera a composição e a operação |
| Shared-Use Path × Sidepath | Diferem na relação com o alinhamento da rodovia |
| Bus Lane × Busway | Diferem pelo grau de segregação e configuração |
| Streetcar × Light Rail | Não devem ser tratados como nomes intercambiáveis sem verificar o sistema e o contexto |
| Road Bridge × Road Viaduct | Exigem análise da configuração estrutural |
| Tunnel × Underpass | Não são necessariamente a mesma solução estrutural |
| Roundabout × Traffic Circle | Não são sinônimos universais |
| Ramp × Interchange | A rampa é um componente; o intercâmbio é um sistema de conexões |

# 9. Cobertura de pesquisa e pendências

O inventário do documento `00` é abrangente, mas a especificação individual das tipologias ainda exige pesquisa.

A tabela abaixo representa o estado documental deste levantamento, não o estado de implementação do jogo.

| Família | Cobertura conceitual | Próxima necessidade |
|---|---|---|
| INF-01 | Classificação inicial | Fotografias, desenhos e dimensões |
| INF-02 | Classificação inicial | Configurações comerciais e coletoras |
| INF-03 | Classificação inicial | Seções arteriais e boulevards |
| INF-04 | Classificação inicial | Hierarquia, geometria e acesso controlado |
| INF-05 | Classificação inicial | Geometria de estacionamento e meio-fio |
| INF-06 | Classificação inicial | Sistemas de ônibus, trilhos e plataformas |
| INF-07 | Classificação inicial | Instalações cicloviárias, pedonais e acessibilidade |
| INF-08 | Classificação inicial | Geometrias e movimentos de conexão |
| INF-09 | Classificação inicial | Estruturas e transições verticais |
| INF-10 | Classificação inicial | Infraestruturas regionais e especializadas |

## 9.1. Pendências prioritárias

1. Identificar e eliminar duplicidades conceituais no inventário.
2. Construir fichas individuais para as tipologias prioritárias.
3. Identificar referências visuais de infraestrutura real.
4. Localizar desenhos técnicos e seções transversais.
5. Separar valores normativos, recomendações e medidas observadas.
6. Documentar variações regionais norte-americanas.
7. Identificar as tipologias que exigem geometria especializada.
8. Relacionar as tipologias aos elementos já previstos no documento `00`.
9. Identificar conexões necessárias para cada grupo.
10. Registrar fontes e edições efetivamente consultadas.

# 10. Critérios de conclusão deste documento

O documento será considerado suficientemente desenvolvido quando:

- Todas as dez famílias estiverem conceitualmente caracterizadas.
- As principais tipologias tiverem definições próprias.
- Sinônimos e conceitos sobrepostos estiverem identificados.
- As distinções físicas e operacionais estiverem registradas.
- As referências técnicas estiverem associadas às famílias correspondentes.
- Existirem fichas individuais para as tipologias prioritárias.
- As fontes visuais e técnicas estiverem rastreáveis.
- As pendências de pesquisa estiverem explicitamente registradas.
- O mapeamento para elementos, perfis e sistemas especializados estiver preparado.

A conclusão desta documentação não significa que todas as tipologias estejam especificadas, modeladas ou implementadas.

---

# 11. Diretriz final

O catálogo do Urbanworks deverá representar a diversidade real da infraestrutura urbana e regional, sem transformar diferenças importantes em simples variações visuais.

Uma rua residencial, uma Main Street, uma arterial, uma freeway, um corredor de ônibus, uma ciclovia e uma estrutura ferroviária possuem finalidades, características físicas e regras operacionais próprias.

O jogador deverá conseguir escolher infraestruturas prontas, modificar suas composições e, quando necessário, construir configurações próprias.

A documentação deverá sustentar esse nível de liberdade sem sacrificar coerência geométrica, funcional ou visual.

**O objetivo não é apenas oferecer mais modelos de ruas. É construir uma biblioteca de infraestrutura capaz de representar a complexidade das cidades reais.**