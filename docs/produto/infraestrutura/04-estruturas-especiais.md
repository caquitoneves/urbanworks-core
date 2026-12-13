# URBANWORKS — ESTRUTURAS ESPECIAIS

**Arquivo:** `04-estruturas-especiais.md`  
**Local:** `docs/produto/infraestrutura/`  
**Documento:** 04 — Catálogo de infraestrutura  
**Status:** Documento de especificação conceitual  
**Escopo:** Pontes, viadutos, estruturas elevadas, túneis, passagens subterrâneas, contenções, apoios e transições estruturais.

---

# 1. OBJETIVO

Este documento estabelece a organização conceitual das estruturas especiais que permitem ao Urbanworks representar infraestruturas construídas em diferentes condições topográficas e níveis de implantação.

O catálogo deverá contemplar estruturas utilizadas para:

- Atravessar rios, canais, lagos e outros obstáculos.
- Vencer vales, depressões e desníveis.
- Cruzar outras infraestruturas em níveis diferentes.
- Implantar vias elevadas.
- Implantar vias subterrâneas.
- Sustentar rodovias, ferrovias e sistemas de transporte coletivo.
- Criar passagens para pedestres e ciclistas.
- Conter terrenos e taludes.
- Proteger infraestruturas subterrâneas.
- Conectar diferentes cotas do terreno.
- Implantar infraestruturas em áreas com limitações topográficas.

O objetivo não é apenas permitir que uma estrada fique acima ou abaixo do terreno.

O Urbanworks deverá representar as estruturas que tornam essa implantação possível, suas relações com a infraestrutura transportada, seus elementos físicos e suas transições.

## 1.1. Princípio central

**Uma estrutura especial não é apenas uma alteração de altura de um segmento viário.**

Uma ponte, um viaduto e um túnel possuem características físicas e construtivas próprias.

A estrutura deverá ser reconhecida pelo sistema como uma entidade de infraestrutura, com:

1. Identidade.
2. Tipologia.
3. Geometria.
4. Condição de implantação.
5. Elementos estruturais.
6. Relação com o terreno.
7. Infraestrutura transportada.
8. Transições de entrada e saída.
9. Restrições físicas e operacionais.
10. Requisitos de validação.

A representação visual deverá refletir essas características, sem substituir o modelo estrutural e suas regras.

## 1.2. Relação com os demais documentos

| Documento | Responsabilidade |
|---|---|
| `00-catalogo-mestre-infraestrutura.md` | Princípios e inventário geral |
| `01-tipologias-e-referencias.md` | Tipologias reais e referências técnicas |
| `02-elementos-e-secoes-transversais.md` | Elementos físicos e composição transversal |
| `03-conexoes-e-intersecoes.md` | Conectividade, interseções e movimentos |
| `04-estruturas-especiais.md` | Sistemas estruturais e implantação em diferentes níveis |
| `05-pacotes-regionais.md` | Configurações e referências regionais |

Este documento complementa o sistema de conexões, mas não substitui sua responsabilidade sobre a topologia da rede e os movimentos de circulação.

---

# 2. MODELO CONCEITUAL DAS ESTRUTURAS

Antes de organizar as tipologias, o Urbanworks deverá distinguir a estrutura física da infraestrutura que ela transporta.

## 2.1. Estrutura e infraestrutura transportada

Uma estrutura poderá transportar diferentes tipos de infraestrutura.

Exemplos:

| Estrutura | Infraestrutura transportada |
|---|---|
| Road Bridge | Via rodoviária |
| Rail Bridge | Ferrovia |
| Light Rail Bridge | Light Rail |
| Pedestrian Bridge | Caminho pedonal |
| Bicycle Bridge | Ciclovia |
| Shared-Use Bridge | Caminho compartilhado |
| Road Viaduct | Via rodoviária |
| Rail Viaduct | Ferrovia |
| Road Tunnel | Via rodoviária |
| Rail Tunnel | Ferrovia |
| Pedestrian Tunnel | Caminho pedonal |
| Bicycle Tunnel | Ciclovia |

A estrutura não deverá ser confundida com o perfil transversal transportado.

Uma ponte rodoviária poderá utilizar diferentes seções transversais, conforme a infraestrutura que sustenta.

Da mesma forma, uma estrutura ferroviária poderá possuir diferentes configurações de trilhos, plataformas, separações e elementos de proteção.

## 2.2. Separação de responsabilidades

| Conceito | Responsabilidade |
|---|---|
| Estrutura | Sistema físico que sustenta ou delimita a infraestrutura |
| Infraestrutura transportada | Via, trilho, caminho ou corredor implantado na estrutura |
| Seção transversal | Composição dos elementos da infraestrutura transportada |
| Geometria estrutural | Forma, extensão, curvatura e configuração da estrutura |
| Apoio | Elemento que transfere cargas para outra estrutura ou terreno |
| Fundação | Sistema de transmissão de cargas ao terreno |
| Encontro | Região de transição entre estrutura e terreno ou contenção |
| Transição | Ligação geométrica e física entre condições de implantação |
| Revestimento | Acabamento ou proteção de uma superfície |
| Drenagem | Sistema de coleta e condução de água |
| Proteção | Elementos de segurança e contenção |

Essa separação deverá evitar que a geometria de uma via seja utilizada como substituta de um sistema estrutural completo.

## 2.3. Condições de implantação

A infraestrutura poderá ser implantada em diferentes condições:

- Surface — sobre a superfície do terreno.
- Elevated — acima do terreno.
- Underground — abaixo do terreno.
- Submerged — abaixo de um corpo d'água.
- Retained — em corte ou contenção.
- Embanked — sobre aterro.
- Suspended — sustentada por um sistema suspenso, quando aplicável.
- Mixed — combinação de diferentes condições.

Essas classificações descrevem condições de implantação e não necessariamente tipologias estruturais independentes.

Uma mesma infraestrutura poderá alternar entre várias condições ao longo de seu percurso.

---

# 3. INFRAESTRUTURA ELEVADA

O catálogo deverá representar infraestruturas que se desenvolvem acima do terreno natural ou de outras infraestruturas.

## 3.1. Tipologias elevadas

Inventário inicial:

- Elevated Road.
- Elevated Urban Arterial.
- Elevated Expressway.
- Elevated Freeway.
- Elevated Transitway.
- Elevated Busway.
- Elevated Light Rail.
- Elevated Streetcar.
- Elevated Railway.
- Elevated Pedestrian Walkway.
- Elevated Bicycle Path.
- Elevated Shared-Use Path.

Essas tipologias poderão compartilhar componentes estruturais, mas deverão preservar as diferenças entre as infraestruturas transportadas.

## 3.2. Configurações de implantação

A infraestrutura elevada poderá assumir diferentes configurações:

### A. Estrutura elevada contínua

Uma estrutura se desenvolve ao longo de uma extensão, mantendo sua implantação acima do terreno.

Exemplos:

- Freeway elevada.
- Linha ferroviária elevada.
- Light Rail elevado.
- Passarela contínua.

### B. Estrutura elevada pontual

A estrutura é utilizada para vencer um obstáculo ou uma região específica.

Exemplos:

- Ponte sobre um rio.
- Viaduto sobre uma avenida.
- Passagem elevada sobre uma ferrovia.
- Passarela sobre uma rodovia.

### C. Estrutura elevada segmentada

A infraestrutura combina diferentes segmentos estruturais e transições.

Exemplos:

- Viaduto com múltiplos vãos.
- Via elevada com trechos apoiados em pilares.
- Estrutura que alterna entre aterro e viaduto.
- Corredor ferroviário elevado com estações.

### D. Estrutura elevada em múltiplos níveis

Configuração em que diferentes infraestruturas se desenvolvem em cotas elevadas distintas.

Exemplos:

- Intercâmbio rodoviário de múltiplos níveis.
- Cruzamento entre duas linhas ferroviárias elevadas.
- Sistema combinado de viadutos.

A modelagem deverá preservar a independência geométrica e estrutural de cada nível.

## 3.3. Elementos de infraestrutura elevada

Inventário:

- Elevated Deck.
- Elevated Roadway.
- Elevated Trackway.
- Elevated Platform.
- Structural Edge.
- Bridge Parapet.
- Safety Barrier.
- Guardrail.
- Support Structure.
- Pier.
- Column.
- Bent.
- Abutment.
- Bearing.
- Expansion Joint.
- Drainage System.
- Maintenance Access.
- Inspection Walkway.

A aplicabilidade de cada elemento dependerá da tipologia estrutural.

---

# 4. PONTES

As pontes deverão possuir uma família própria de estruturas.

O catálogo deverá contemplar diferentes sistemas construtivos e configurações geométricas, permitindo que o jogador construa infraestruturas capazes de atravessar obstáculos naturais e artificiais.

## 4.1. Tipologias funcionais

- Road Bridge.
- Urban Road Bridge.
- Highway Bridge.
- Freeway Bridge.
- Railway Bridge.
- Light Rail Bridge.
- Streetcar Bridge.
- Pedestrian Bridge.
- Bicycle Bridge.
- Shared-Use Bridge.
- Movable Bridge.
- Temporary Bridge.
- Utility Bridge.

Essas tipologias identificam principalmente a finalidade da ponte.

A classificação estrutural deverá ser tratada separadamente.

## 4.2. Tipologias estruturais

### A. Beam Bridge

Ponte de vigas.

Características:

- Tabuleiro apoiado por vigas.
- Transferência de cargas para os apoios.
- Possibilidade de múltiplos vãos.
- Diferentes configurações de materiais e seção estrutural.

### B. Truss Bridge

Ponte treliçada.

Características:

- Estrutura composta por elementos interligados.
- Configurações trianguladas.
- Possibilidade de treliças superiores ou inferiores.
- Diferentes arranjos de vãos e apoios.

### C. Arch Bridge

Ponte em arco.

Características:

- Elemento estrutural principal em arco.
- Transferência de esforços para os apoios.
- Diferentes configurações de arco e tabuleiro.
- Possibilidade de arco superior, inferior ou intermediário em relação ao tabuleiro.

### D. Suspension Bridge

Ponte suspensa.

Características:

- Cabos principais.
- Torres.
- Suspensores.
- Tabuleiro suspenso.
- Ancoragens.

### E. Cable-Stayed Bridge

Ponte estaiada.

Características:

- Torres ou mastros.
- Cabos inclinados.
- Tabuleiro sustentado por estais.
- Diferentes configurações de disposição dos cabos.

### F. Cantilever Bridge

Ponte em balanço.

Características:

- Elementos estruturais em balanço.
- Configuração de vãos específicos.
- Possibilidade de estruturas auxiliares de fechamento.

### G. Movable Bridge

Ponte móvel.

Variações:

- Bascule Bridge.
- Swing Bridge.
- Vertical Lift Bridge.
- Retractable Bridge.

Características:

- Parte móvel do tabuleiro.
- Sistema de movimentação.
- Apoios e articulações específicos.
- Área de operação e segurança.
- Restrições temporárias de circulação.

### H. Floating Bridge

Ponte flutuante.

Características:

- Sustentação por elementos flutuantes.
- Relação com o nível da água.
- Sistemas de ancoragem.
- Configuração específica de acesso e transição.

A inclusão dessas tipologias no catálogo não significa que todas deverão receber simulação estrutural completa. A profundidade de cada uma deverá ser definida conforme a prioridade de produto e a viabilidade técnica.

## 4.3. Componentes de pontes

### Estrutura principal

- Bridge Deck.
- Main Girder.
- Beam.
- Truss.
- Arch.
- Main Cable.
- Suspension Cable.
- Stay Cable.
- Tower.
- Pylon.
- Cross Girder.
- Diaphragm.

### Apoios e fundações

- Bridge Abutment.
- Pier.
- Column.
- Bent.
- Pile.
- Pile Cap.
- Foundation.
- Bearing.
- Anchor Block.

### Elementos complementares

- Bridge Parapet.
- Guardrail.
- Pedestrian Railing.
- Expansion Joint.
- Drainage Outlet.
- Inspection Walkway.
- Maintenance Platform.
- Lighting System.
- Utility Conduit.
- Structural Barrier.

Os componentes deverão ser organizados conforme o sistema estrutural. Não deverão ser exigidos elementos inexistentes em determinada tipologia.

## 4.4. Geometria das pontes

O sistema deverá permitir configurar:

- Comprimento total.
- Largura do tabuleiro.
- Quantidade de vãos.
- Distribuição dos vãos.
- Altura estrutural.
- Elevação.
- Curvatura horizontal.
- Curvatura vertical.
- Inclinação longitudinal.
- Inclinação transversal.
- Posição dos apoios.
- Altura livre sob a estrutura.
- Posição dos encontros.

Os parâmetros deverão ser coerentes com a tipologia estrutural selecionada.

Não deverá existir uma geometria única obrigatória para todas as pontes.

## 4.5. Relação com obstáculos

As pontes poderão atravessar:

- Rios.
- Canais.
- Lagos.
- Vales.
- Ferrovias.
- Rodovias.
- Avenidas.
- Áreas urbanizadas.
- Depressões topográficas.
- Outras infraestruturas.

A implantação deverá considerar a relação entre o obstáculo, a estrutura, seus apoios e as condições de acesso.

## 4.6. Pontes móveis e operação

Pontes móveis poderão possuir comportamentos operacionais especializados.

Exemplos:

- Abertura para navegação.
- Bloqueio temporário de tráfego.
- Retomada da circulação.
- Restrições de operação.
- Sinalização de segurança.

Esses comportamentos deverão ser integrados ao sistema de tráfego e, quando necessário, ao domínio de navegação ou transporte aquaviário.

A existência de uma ponte móvel não deverá implicar automaticamente a implementação de simulação naval completa.

---

# 5. VIADUTOS

Os viadutos deverão representar estruturas que permitem manter uma infraestrutura em determinada elevação, frequentemente sobre outras vias, terrenos ou áreas urbanizadas.

## 5.1. Tipologias

- Road Viaduct.
- Urban Viaduct.
- Highway Viaduct.
- Freeway Viaduct.
- Elevated Interchange Viaduct.
- Rail Viaduct.
- Light Rail Viaduct.
- Transit Viaduct.
- Pedestrian Viaduct.
- Bicycle Viaduct.

## 5.2. Configurações

- Single-Span Viaduct.
- Multi-Span Viaduct.
- Continuous Viaduct.
- Curved Viaduct.
- Elevated Urban Corridor.
- Multi-Level Viaduct.
- Viaduct with Ramp Connections.
- Viaduct with Ground-Level Access.

## 5.3. Elementos estruturais

- Viaduct Deck.
- Pier.
- Column.
- Bent.
- Beam.
- Girder.
- Bearing.
- Abutment.
- Expansion Joint.
- Parapet.
- Drainage System.
- Retaining Structure.
- Foundation.

## 5.4. Relação com o espaço urbano

A infraestrutura abaixo de um viaduto poderá apresentar diferentes condições de utilização.

Exemplos:

- Via rodoviária.
- Estacionamento.
- Praça.
- Área verde.
- Caminho pedonal.
- Ciclovia.
- Área de serviço.
- Espaço residual.
- Área de acesso restrito.

O Urbanworks deverá permitir que a área inferior seja reconhecida como espaço territorial, em vez de tratá-la automaticamente como área inexistente.

Entretanto, sua ocupação deverá considerar:

- Altura livre.
- Posição dos pilares.
- Espaçamento entre apoios.
- Acessibilidade.
- Iluminação.
- Drenagem.
- Segurança.
- Restrições de manutenção.
- Compatibilidade com a infraestrutura superior.

A possibilidade de utilização do espaço sob um viaduto não deverá ser confundida com a autorização automática para construir qualquer edificação nesse local.

## 5.5. Integração com intercâmbios

Viadutos poderão integrar sistemas complexos de intercâmbio.

O modelo deverá permitir que diferentes segmentos estruturais participem de uma mesma composição, preservando:

- Identidade de cada estrutura.
- Relações de apoio.
- Elevações.
- Geometria.
- Conexões.
- Transições.
- Infraestrutura transportada.

O intercâmbio continuará sendo responsabilidade do documento `03-conexoes-e-intersecoes.md`; este documento especifica suas estruturas físicas.

---

# 6. TÚNEIS

Os túneis deverão constituir uma família própria de infraestrutura subterrânea.

O sistema deverá representar não apenas o trecho abaixo do terreno, mas também os elementos necessários para sua implantação e operação.

## 6.1. Tipologias funcionais

- Road Tunnel.
- Urban Road Tunnel.
- Highway Tunnel.
- Freeway Tunnel.
- Railway Tunnel.
- Light Rail Tunnel.
- Metro Tunnel.
- Streetcar Tunnel.
- Pedestrian Tunnel.
- Bicycle Tunnel.
- Shared-Use Tunnel.
- Utility Tunnel.
- Service Tunnel.

## 6.2. Tipologias construtivas

### A. Bored Tunnel

Túnel escavado por método de perfuração ou escavação mecanizada.

Características:

- Seção subterrânea.
- Revestimento estrutural.
- Relação com o terreno.
- Possibilidade de diferentes diâmetros e seções.
- Necessidade de sistemas de suporte e proteção.

### B. Cut-and-Cover Tunnel

Túnel construído por escavação a partir da superfície e posterior cobertura.

Características:

- Escavação em superfície.
- Estrutura de contenção.
- Laje superior.
- Fechamento lateral.
- Reaterro ou recomposição da superfície.

### C. Immersed Tube Tunnel

Túnel imerso.

Características:

- Elementos estruturais pré-fabricados.
- Implantação em leito preparado.
- Conexões entre módulos.
- Vedação.
- Relação com o corpo d'água.

### D. Rock Tunnel

Túnel implantado em maciço rochoso.

Características:

- Escavação em rocha.
- Revestimento ou suporte.
- Relação com o maciço.
- Condições geológicas específicas.

### E. Underpass

Passagem subterrânea sob outra infraestrutura.

Exemplos:

- Road Underpass.
- Pedestrian Underpass.
- Bicycle Underpass.
- Railway Underpass.

A classificação funcional e o método construtivo deverão permanecer separados. Um túnel rodoviário poderá utilizar diferentes métodos construtivos.

## 6.3. Elementos de túneis

### Estrutura

- Tunnel Lining.
- Tunnel Wall.
- Tunnel Roof.
- Tunnel Floor.
- Tunnel Portal.
- Tunnel Entrance.
- Tunnel Exit.
- Structural Joint.
- Waterproofing System.
- Retaining Wall.

### Operação e segurança

- Emergency Exit.
- Emergency Passage.
- Ventilation Shaft.
- Ventilation Equipment.
- Fire Protection System.
- Emergency Lighting.
- Safety Refuge.
- Monitoring Equipment.
- Communication System.
- Drainage Sump.
- Pumping Station.

### Infraestrutura interna

- Roadway.
- Rail Track.
- Pedestrian Walkway.
- Bicycle Path.
- Utility Conduit.
- Service Corridor.
- Maintenance Access.

A presença e a configuração desses elementos deverão depender da tipologia, extensão, finalidade e requisitos de operação.

## 6.4. Geometria dos túneis

O sistema deverá permitir configurar:

- Comprimento.
- Profundidade.
- Elevação do eixo.
- Seção transversal.
- Curvatura horizontal.
- Curvatura vertical.
- Inclinação longitudinal.
- Quantidade de tubos.
- Quantidade de galerias.
- Separação entre sentidos.
- Posição dos portais.
- Transições de entrada e saída.

A seção deverá ser compatível com a infraestrutura transportada.

## 6.5. Túneis rodoviários

Túneis rodoviários poderão apresentar diferentes configurações:

- Tubo único com tráfego bidirecional.
- Dois tubos unidirecionais.
- Múltiplas faixas por tubo.
- Galerias independentes.
- Galeria de serviço.
- Passagens de emergência.

A escolha deverá depender da tipologia e da configuração operacional.

O catálogo não deverá impor uma única seção universal.

## 6.6. Túneis ferroviários e de transporte coletivo

O sistema deverá diferenciar:

- Ferrovia convencional.
- Metro.
- Light Rail.
- Streetcar.
- Corredores subterrâneos de transporte coletivo.

Cada modalidade poderá possuir requisitos específicos de:

- Seção.
- Trilhos.
- Eletrificação.
- Plataforma.
- Ventilação.
- Acesso.
- Evacuação.
- Manutenção.

A representação detalhada deverá respeitar a arquitetura do sistema ferroviário e de transporte coletivo.

---

# 7. ESTRUTURAS DE CONTENÇÃO

O catálogo deverá contemplar estruturas utilizadas para estabilizar terrenos, sustentar desníveis e permitir a implantação de infraestrutura em condições topográficas restritas.

## 7.1. Tipologias

- Retaining Wall.
- Gravity Retaining Wall.
- Cantilever Retaining Wall.
- Counterfort Retaining Wall.
- Anchored Retaining Wall.
- Mechanically Stabilized Earth Wall.
- Sheet Pile Wall.
- Gabion Wall.
- Reinforced Soil Structure.
- Soil Nail Wall.

Essas tipologias possuem princípios construtivos diferentes e deverão ser pesquisadas separadamente.

## 7.2. Aplicações

- Contenção de cortes.
- Sustentação de aterros.
- Aproximações de pontes.
- Rampas elevadas.
- Vias em encostas.
- Túneis.
- Intercâmbios.
- Infraestrutura ferroviária.
- Separação entre cotas urbanas.

## 7.3. Elementos

- Retaining Wall Face.
- Foundation.
- Footing.
- Reinforcement.
- Anchor.
- Drainage Layer.
- Weep Hole.
- Coping.
- Structural Joint.
- Backfill.
- Reinforced Soil Zone.

A representação desses componentes poderá variar conforme a profundidade de simulação desejada.

## 7.4. Relação com o terreno

As estruturas de contenção deverão interagir com a topografia.

O sistema deverá considerar:

- Altura da contenção.
- Extensão.
- Inclinação do terreno.
- Geometria do corte.
- Geometria do aterro.
- Relação com a infraestrutura adjacente.
- Drenagem.
- Transições nas extremidades.

Uma parede de contenção não deverá ser tratada como um objeto decorativo que apenas oculta uma diferença de altura.

Ela deverá representar a existência de uma condição estrutural de suporte do terreno.

---

# 8. CORTES, ATERROS E TRANSIÇÕES TOPOGRÁFICAS

Nem toda infraestrutura que atravessa um desnível exige uma ponte ou um túnel.

O catálogo deverá contemplar soluções de implantação diretamente relacionadas à movimentação e contenção do terreno.

## 8.1. Cortes

Tipologias:

- Roadway Cut.
- Railway Cut.
- Shallow Cut.
- Deep Cut.
- Cut Slope.
- Retained Cut.

Elementos associados:

- Cut Slope.
- Retaining Wall.
- Drainage Channel.
- Slope Protection.
- Stabilization System.

## 8.2. Aterros

Tipologias:

- Roadway Embankment.
- Railway Embankment.
- Raised Approach.
- Structural Embankment.
- Reinforced Embankment.

Elementos associados:

- Embankment Fill.
- Embankment Slope.
- Reinforcement.
- Slope Protection.
- Drainage System.
- Culvert.

## 8.3. Taludes

O sistema deverá permitir representar:

- Talude de corte.
- Talude de aterro.
- Talude protegido.
- Talude vegetado.
- Talude reforçado.
- Talude associado a contenção.

A geometria deverá respeitar a relação com o terreno e com a infraestrutura implantada.

## 8.4. Transições

Inventário:

- Surface-to-Elevated Transition.
- Surface-to-Underground Transition.
- Embankment-to-Bridge Transition.
- Bridge-to-Embankment Transition.
- Cut-to-Tunnel Transition.
- Tunnel-to-Cut Transition.
- Retaining-Wall Transition.
- Elevated-to-Surface Transition.

As transições deverão preservar continuidade geométrica e estrutural.

---

# 9. DRENAGEM E INFRAESTRUTURA COMPLEMENTAR

As estruturas especiais frequentemente exigem sistemas complementares para garantir sua operação e conservação.

O catálogo deverá considerar esses sistemas como componentes relevantes.

## 9.1. Drenagem de pontes e viadutos

Elementos:

- Deck Drain.
- Drainage Inlet.
- Drainage Pipe.
- Downspout.
- Drainage Outlet.
- Collection Channel.

## 9.2. Drenagem de túneis

Elementos:

- Tunnel Drain.
- Drainage Channel.
- Sump.
- Pumping Station.
- Drainage Pipe.
- Emergency Drainage System.

## 9.3. Drenagem de contenções e taludes

Elementos:

- Surface Drain.
- Subsurface Drain.
- Weep Hole.
- Drainage Layer.
- Interceptor Drain.
- Slope Drain.

## 9.4. Sistemas complementares

Outros componentes possíveis:

- Utility Conduit.
- Cable Duct.
- Lighting System.
- Ventilation System.
- Fire Protection.
- Monitoring System.
- Maintenance Access.
- Inspection Platform.
- Emergency Access.

Esses componentes deverão ser incorporados conforme a necessidade da tipologia estrutural.

O catálogo não deverá exigir que todos os sistemas sejam simulados em profundidade desde a primeira versão.

---

# 10. INTEGRAÇÃO COM O TERRENO E O AMBIENTE

As estruturas especiais deverão ser integradas ao ambiente tridimensional.

A qualidade dessa integração será determinante para o realismo visual e geométrico do Urbanworks.

## 10.1. Interação com o terreno

O sistema deverá considerar:

- Elevação do terreno.
- Perfil longitudinal.
- Perfil transversal.
- Cortes.
- Aterros.
- Taludes.
- Contenções.
- Apoios.
- Encontros.
- Portais.
- Transições.

A estrutura não deverá apresentar lacunas ou interseções indevidas com o terreno.

## 10.2. Interação com corpos d'água

Pontes e túneis submersos poderão atravessar:

- Rios.
- Canais.
- Lagos.
- Estuários.
- Áreas costeiras.

A implantação deverá considerar:

- Nível da água.
- Leito.
- Margens.
- Altura livre para navegação, quando aplicável.
- Apoios.
- Proteção estrutural.
- Transições nas margens.
- Drenagem.

Os parâmetros específicos deverão ser obtidos em referências técnicas adequadas à tipologia.

## 10.3. Interação com edificações e lotes

O sistema deverá considerar a relação espacial entre estruturas e áreas urbanizadas.

Exemplos:

- Viaduto passando sobre uma quadra.
- Túnel sob uma área construída.
- Ponte próxima a edificações.
- Contenção junto a lotes.
- Rampa elevada ocupando uma área urbana.

A representação deverá evitar que a estrutura atravesse edificações ou lotes de maneira incoerente sem que exista uma condição física compatível.

## 10.4. Espaço residual e áreas estruturais

O espaço sob pontes e viadutos poderá ser:

- Área livre.
- Área de circulação.
- Área verde.
- Área de serviço.
- Área de manutenção.
- Área restrita.
- Área urbanizável sob condições específicas.

O sistema territorial deverá reconhecer essas condições e aplicar as restrições correspondentes.

---

# 11. DIMENSÕES E PARÂMETROS ESTRUTURAIS

As estruturas especiais exigem parâmetros próprios, diferentes das dimensões de uma seção transversal convencional.

## 11.1. Parâmetros geométricos

Conforme a tipologia:

- Comprimento total.
- Largura total.
- Altura.
- Profundidade.
- Elevação.
- Número de vãos.
- Comprimento de cada vão.
- Posição dos apoios.
- Altura livre.
- Espessura do tabuleiro.
- Seção estrutural.
- Curvatura.
- Inclinação.
- Posição dos encontros.

## 11.2. Parâmetros construtivos

Conforme a tipologia:

- Material estrutural.
- Sistema de sustentação.
- Tipo de apoio.
- Tipo de fundação.
- Sistema de contenção.
- Método construtivo.
- Tipo de revestimento.
- Proteção contra água.
- Sistema de drenagem.

## 11.3. Política de dimensões

O catálogo não deverá estabelecer valores universais para estruturas especiais.

As dimensões dependem de:

- Tipologia.
- Material.
- Vão.
- Cargas.
- Condições do terreno.
- Condições geológicas.
- Condições hidrológicas.
- Infraestrutura transportada.
- Jurisdição.
- Normas aplicáveis.
- Método construtivo.

Cada valor incorporado deverá ser classificado como:

| Classificação | Significado |
|---|---|
| Referência normativa | Valor proveniente de requisito normativo aplicável |
| Referência técnica | Valor recomendado em publicação técnica |
| Referência observada | Valor obtido de estrutura real documentada |
| Faixa configurável | Intervalo permitido pelo sistema |
| Valor predefinido | Valor sugerido para o jogo |
| Valor experimental | Valor provisório aguardando validação |

Valores experimentais não deverão ser apresentados como requisitos de engenharia.

---

# 12. EXPERIÊNCIA DO JOGADOR

O jogador deverá conseguir construir estruturas especiais sem precisar operar ferramentas técnicas excessivamente complexas.

A experiência deverá preservar o princípio mouse-first.

## 12.1. Seleção de estrutura

O catálogo deverá permitir selecionar:

- Família estrutural.
- Tipologia.
- Finalidade.
- Configuração.
- Perfil de infraestrutura transportada.

A interface deverá apresentar informações suficientes para que o jogador compreenda o resultado esperado.

## 12.2. Construção assistida

O jogador deverá poder iniciar uma estrutura a partir de uma infraestrutura existente.

Exemplos:

- Transformar um trecho de via em uma ponte.
- Criar um viaduto sobre outra rua.
- Criar um túnel subterrâneo.
- Implantar uma passarela.
- Criar uma contenção.
- Configurar uma aproximação de ponte.

O sistema poderá oferecer sugestões de implantação, desde que valide as condições geométricas e estruturais.

## 12.3. Edição direta

O jogador deverá poder:

- Selecionar a estrutura.
- Ajustar sua extensão.
- Ajustar sua elevação.
- Ajustar sua profundidade.
- Alterar a tipologia.
- Modificar a posição dos apoios.
- Ajustar a geometria.
- Modificar a seção transportada.
- Configurar transições.
- Editar componentes.
- Confirmar ou cancelar alterações.
- Desfazer e refazer operações.

A interface deverá apresentar restrições e incompatibilidades de forma compreensível.

## 12.4. Pré-visualização

A pré-visualização deverá apresentar:

- Geometria da estrutura.
- Relação com o terreno.
- Apoios.
- Encontros.
- Transições.
- Infraestrutura transportada.
- Obstáculos atravessados.
- Áreas afetadas pela implantação.

O jogador deverá conseguir avaliar o resultado antes de confirmar a construção.

## 12.5. Complexidade progressiva

A experiência poderá oferecer níveis de personalização:

**Básico**
- Escolher estrutura.
- Definir início e fim.
- Ajustar altura ou profundidade.
- Confirmar implantação.

**Intermediário**
- Ajustar geometria.
- Configurar apoios.
- Modificar seção.
- Ajustar transições.

**Avançado**
- Configurar vãos.
- Selecionar sistema estrutural.
- Ajustar componentes.
- Configurar sistemas complementares.

Esses níveis são uma proposta de organização da experiência, não uma decisão definitiva sobre telas ou ferramentas.

---

# 13. REQUISITOS DE ARQUITETURA

Esta seção define responsabilidades conceituais. A implementação deverá respeitar a arquitetura existente, os ADRs e os sistemas já validados.

## 13.1. Core

O Core deverá ser responsável pelas regras de domínio relacionadas a:

- Identidade estrutural.
- Condições de implantação.
- Relação entre estrutura e infraestrutura transportada.
- Geometria estrutural.
- Relações entre apoios e estrutura.
- Compatibilidade de níveis.
- Restrições geométricas.
- Transições estruturais.
- Integridade das relações com o terreno.

A lógica estrutural não deverá depender da apresentação visual.

## 13.2. Domínio territorial

O domínio territorial deverá manter as relações necessárias entre:

- Terreno.
- Estruturas.
- Lotes.
- Edificações.
- Corpos d'água.
- Infraestruturas existentes.
- Áreas afetadas.

As estruturas deverão ser reconhecidas pelo sistema territorial, respeitando as responsabilidades já definidas para cada domínio.

## 13.3. Domínio de infraestrutura e mobilidade

O domínio responsável pela infraestrutura deverá manter a relação entre a estrutura e a via, trilho ou caminho transportado.

A estrutura física não deverá substituir as regras operacionais da infraestrutura.

## 13.4. Presentation

A apresentação deverá cuidar de:

- Ferramentas de construção.
- Edição de geometria.
- Pré-visualização.
- Seleção.
- Manipulação de componentes.
- Feedback de validação.
- Representação visual.
- Integração com o editor de infraestrutura.

## 13.5. Unity

A camada Unity deverá cuidar de:

- Renderização tridimensional.
- Entrada do mouse.
- Manipulação visual.
- Pré-visualização de estruturas.
- Gizmos.
- Materiais.
- Iluminação.
- Sombras.
- Integração com o terreno.

A Unity não deverá ser proprietária das regras estruturais.

## 13.6. Extensibilidade

Novas configurações poderão ser adicionadas por dados quando utilizarem componentes e regras já suportados.

Entretanto, novos comportamentos estruturais poderão exigir evolução do Core ou dos sistemas especializados.

Exemplos:

| Evolução | Necessidade provável |
|---|---|
| Nova variação visual de ponte existente | Dados e apresentação |
| Nova configuração de seção transportada | Dados e elementos existentes |
| Nova distribuição de vãos suportada | Dados e validação |
| Novo sistema estrutural | Evolução do domínio estrutural |
| Novo método de transição vertical | Evolução geométrica |
| Nova condição de implantação subterrânea | Evolução do domínio estrutural e territorial |
| Nova simulação de operação de ponte móvel | Integração com domínios operacionais |

Não deverá ser prometida extensibilidade exclusivamente por JSON para sistemas que ainda não possuem comportamento implementado.

---

# 14. PERSISTÊNCIA E INTEGRIDADE

As estruturas especiais deverão possuir identidade e relações persistentes.

A estrutura de persistência definitiva deverá respeitar os contratos existentes e os ADRs.

Informações conceitualmente relevantes:

- Identificador estável.
- Tipologia.
- Sistema estrutural.
- Geometria.
- Elevação ou profundidade.
- Componentes.
- Infraestrutura transportada.
- Relação com o terreno.
- Relação com apoios e encontros.
- Transições.
- Restrições.
- Versão dos dados.

## 14.1. Integridade estrutural

O sistema deverá tratar:

- Remoção de uma estrutura.
- Alteração de geometria.
- Alteração de elevação.
- Alteração de profundidade.
- Remoção de apoios.
- Alteração da infraestrutura transportada.
- Divisão de estruturas.
- União de segmentos.
- Alteração do terreno.
- Alteração de estruturas adjacentes.

As consequências dessas operações deverão ser explícitas.

## 14.2. Compatibilidade de versões

Os testes deverão contemplar:

- Carregamento de cidades antigas.
- Persistência de estruturas novas.
- Tipologias desconhecidas.
- Componentes ausentes.
- Referências inválidas.
- Migração de dados.
- Preservação de estruturas não modificadas.

Uma estrutura não deverá ser descartada silenciosamente por incompatibilidade de versão.

---

# 15. TESTES E VALIDAÇÃO

A validação deverá contemplar domínio, geometria, integração territorial e apresentação.

## 15.1. Testes de geometria

- Continuidade do tabuleiro.
- Posicionamento de apoios.
- Relação entre vãos.
- Geometria de aproximações.
- Elevação.
- Profundidade.
- Inclinação.
- Curvatura.
- Transições.
- Ausência de lacunas.
- Ausência de sobreposições indevidas.

## 15.2. Testes de terreno

- Estrutura sobre terreno irregular.
- Estrutura sobre corpo d'água.
- Estrutura em corte.
- Estrutura sobre aterro.
- Contenção junto a desnível.
- Portal de túnel.
- Aproximação de ponte.
- Compatibilidade com terreno alterado.

## 15.3. Testes de compatibilidade

- Estrutura e infraestrutura transportada.
- Estrutura e seção transversal.
- Estrutura e conexão.
- Estrutura e terreno.
- Estrutura e lote.
- Estrutura e edificação.
- Estrutura e outra estrutura.
- Estrutura e corpo d'água.

## 15.4. Testes de apresentação

A validação visual deverá contemplar cenas representativas de:

1. Ponte de vigas sobre rio.
2. Ponte em arco.
3. Ponte suspensa.
4. Ponte estaiada.
5. Ponte móvel.
6. Viaduto urbano sobre avenida.
7. Viaduto ferroviário.
8. Estrutura elevada de múltiplos níveis.
9. Túnel rodoviário.
10. Túnel ferroviário.
11. Passagem subterrânea de pedestres.
12. Contenção em encosta.
13. Via em corte.
14. Via sobre aterro.
15. Transição entre superfície e estrutura elevada.
16. Transição entre superfície e túnel.

A validação deverá verificar:

- Integração com o terreno.
- Qualidade dos materiais.
- Proporção dos componentes.
- Continuidade visual.
- Posicionamento dos apoios.
- Qualidade das transições.
- Ausência de elementos flutuantes.
- Ausência de interseções indevidas.
- Legibilidade da infraestrutura transportada.
- Qualidade da iluminação e das sombras.

A existência de uma malha tridimensional não será suficiente para classificar uma estrutura como validada.

---

# 16. CLASSIFICAÇÃO E MATURIDADE

## 16.1. Classificação de implementação

| Classificação | Significado |
|---|---|
| Perfil estrutural | Configuração predefinida de uma estrutura |
| Variação estrutural | Alteração de uma configuração existente |
| Elemento estrutural | Componente reutilizável |
| Sistema especializado | Estrutura com geometria ou comportamento próprio |
| Sistema complementar | Drenagem, ventilação, proteção ou manutenção |
| Pesquisa pendente | Tipologia identificada, mas ainda sem especificação suficiente |

## 16.2. Níveis de maturidade

| Nível | Critério |
|---|---|
| L0 — Identificada | Nome e finalidade conhecidos |
| L1 — Pesquisada | Referências reais e fontes identificadas |
| L2 — Especificada | Geometria, componentes e requisitos documentados |
| L3 — Modelada | Representação conceitual validada |
| L4 — Implementada | Disponível no Urbanworks |
| L5 — Validada | Testes técnicos e validação visual concluídos |

Uma estrutura visualmente convincente, mas sem relações geométricas e territoriais válidas, não deverá ser classificada como plenamente implementada.

---

# 17. REFERÊNCIAS TÉCNICAS PRIORITÁRIAS

A pesquisa deverá utilizar fontes oficiais e referências técnicas específicas para cada família estrutural.

## 17.1. FHWA — Bridge Technology

https://www.fhwa.dot.gov/bridge/

Referência para:

- Tipologias de pontes.
- Componentes estruturais.
- Projeto de pontes.
- Inspeção.
- Manutenção.
- Segurança estrutural.

## 17.2. FHWA — Bridge Design

https://www.fhwa.dot.gov/bridge/

A pesquisa deverá aprofundar:

- Beam Bridges.
- Truss Bridges.
- Arch Bridges.
- Suspension Bridges.
- Cable-Stayed Bridges.
- Movable Bridges.
- Bridge Decks.
- Bearings.
- Abutments.
- Piers.

## 17.3. FHWA — Federal Lands Highway

https://highways.dot.gov/federal-lands

Referência complementar para:

- Estruturas rodoviárias.
- Geometria.
- Contenções.
- Drenagem.
- Implantação em terrenos complexos.

## 17.4. FHWA — Highway Design

https://highways.fhwa.dot.gov/federal-lands/pddm/highway-design

Referência para:

- Geometria vertical.
- Cortes.
- Aterros.
- Taludes.
- Transições.
- Implantação de infraestrutura.

## 17.5. FHWA — Tunnel Operations, Maintenance and Inspection

https://www.fhwa.dot.gov/bridge/tunnel/

Referência para aprofundar:

- Tipologias de túneis.
- Operação.
- Inspeção.
- Manutenção.
- Segurança.
- Sistemas complementares.

## 17.6. Referências complementares

A pesquisa deverá considerar também:

- AASHTO — especificações e guias de projeto estrutural.
- Departamentos estaduais de transporte (DOTs).
- Manuais de pontes e estruturas.
- Manuais de túneis.
- Publicações de engenharia geotécnica.
- Referências de drenagem.
- Projetos executivos e desenhos técnicos públicos.

As referências deverão ser associadas às tipologias correspondentes.

Não se deverá apresentar recomendação técnica como obrigação normativa sem verificar sua aplicabilidade.

---

# 18. PENDÊNCIAS E DECISÕES FUTURAS

Os pontos abaixo deverão ser aprofundados antes de se tornarem especificações definitivas.

1. Definir o modelo estrutural definitivo e sua relação com os domínios existentes.
2. Definir a representação de apoios e fundações.
3. Definir a relação entre estrutura e terreno.
4. Definir o tratamento de estruturas sobre corpos d'água.
5. Definir os critérios de implantação de pontes e viadutos.
6. Definir a representação de múltiplos vãos.
7. Definir as transições entre superfície, aterro, ponte e túnel.
8. Definir o tratamento de estruturas subterrâneas.
9. Definir os requisitos de compatibilidade com lotes e edificações.
10. Definir como áreas sob viadutos serão representadas no domínio territorial.
11. Definir a estratégia de drenagem das estruturas.
12. Definir quais sistemas complementares terão comportamento simulado.
13. Definir a profundidade de representação de sistemas construtivos.
14. Definir a prioridade de implementação por tipologia.
15. Definir os critérios de validação visual e estrutural.

Essas pendências não significam que o Urbanworks deverá simular engenharia estrutural completa em sua primeira versão.

A profundidade de simulação deverá ser decidida de acordo com a proposta do produto, o custo técnico e o impacto na experiência do jogador.

---

# 19. DIRETRIZ FINAL

O Urbanworks deverá permitir que o jogador construa cidades em terrenos complexos, com infraestruturas que ultrapassem as limitações da superfície.

Pontes, viadutos, túneis, contenções, cortes e aterros não deverão ser tratados como objetos isolados ou simples alterações de altura.

Eles fazem parte da estrutura física da cidade e precisam se relacionar com o terreno, as redes de mobilidade, as edificações e os demais sistemas territoriais.

O catálogo deverá oferecer variedade suficiente para representar diferentes soluções de engenharia, mantendo a possibilidade de expansão por novas tipologias, configurações e pacotes regionais.

O realismo deverá resultar da combinação de:

- Tipologias estruturais reconhecíveis.
- Geometria coerente.
- Componentes adequados.
- Integração com o terreno.
- Continuidade da infraestrutura.
- Transições válidas.
- Relações territoriais consistentes.
- Referências técnicas.
- Qualidade visual tridimensional.

**O Urbanworks não deverá apenas permitir construir uma rua sobre um rio ou escavar um túnel sob uma cidade. Deverá permitir que o jogador compreenda e construa as estruturas que tornam essas soluções possíveis.**
