# URBANWORKS — ELEMENTOS MODULARES E SEÇÕES TRANSVERSAIS

**Identificador:** `DOC-URB-INFRA-003`  
**Versão:** 0.1 — Organização, composição e especificação conceitual  
**Data:** 13/12/2026  
**Escopo inicial:** US-First  
**Status:** Documento de referência técnica e de produto  
**Documento superior:** `00-catalogo-mestre-infraestrutura.md`  
**Documento relacionado:** `01-tipologias-e-referencias.md`  
**Natureza:** Documento técnico de produto, subordinado ao Plano Estratégico, Modelo de Produto, Sistemas, ADRs e Roadmap oficial do Urbanworks.

---

# 1. Propósito

Este documento estabelece as diretrizes para representar os elementos físicos que compõem a infraestrutura viária e de mobilidade do Urbanworks.

Seu objetivo é permitir que o catálogo deixe de depender exclusivamente de perfis predefinidos e ofereça uma estrutura modular capaz de representar diferentes composições reais.

O jogador deverá poder:

- Selecionar perfis predefinidos.
- Adicionar e remover elementos.
- Reordenar componentes.
- Modificar dimensões.
- Criar composições assimétricas.
- Combinar diferentes tipos de infraestrutura.
- Configurar sentidos de circulação.
- Adicionar separações e proteções.
- Personalizar calçadas, canteiros e áreas verdes.
- Criar seções transversais próprias.
- Salvar configurações personalizadas, conforme os recursos de persistência disponíveis.

O sistema deverá permitir tanto a utilização simples de perfis prontos quanto a construção avançada de composições personalizadas.

**Princípio central: o perfil pronto é uma configuração inicial; a seção transversal é a composição física que o jogador pode compreender, modificar e personalizar.**

# 2. Relação com os documentos anteriores

Este documento não substitui o inventário mestre nem a classificação de tipologias.

A organização documental permanece:

| Documento | Responsabilidade |
|---|---|
| `00-catalogo-mestre-infraestrutura.md` | Inventário, princípios e organização geral |
| `01-tipologias-e-referencias.md` | Classificação, características e referências das tipologias |
| `02-elementos-e-secoes-transversais.md` | Componentes físicos e composição transversal |
| `03-conexoes-e-intersecoes.md` | Conexões, cruzamentos e movimentos |
| `04-estruturas-especiais.md` | Pontes, viadutos, túneis e estruturas especializadas |
| `05-pacotes-regionais.md` | Configurações e particularidades regionais |

## 2.1. Distinção entre os conceitos

| Conceito | Significado |
|---|---|
| Tipologia | Natureza, função e contexto da infraestrutura |
| Perfil | Configuração predefinida disponível no catálogo |
| Seção transversal | Organização dos componentes físicos ao longo da largura |
| Elemento | Componente individual da infraestrutura |
| Variação | Alteração de uma configuração ou de uma tipologia |
| Operação | Regras de circulação, usuários e permissões |
| Hierarquia | Papel funcional da via na rede |
| Estrutura | Condição física: superfície, elevada, ponte ou túnel |
| Conexão | Relação entre duas ou mais infraestruturas |
| Apresentação | Forma como o elemento é identificado visualmente na interface |

Esses conceitos deverão permanecer independentes, mesmo quando relacionados.

Por exemplo, uma Urban Arterial poderá possuir diversas seções transversais. Uma mesma seção poderá ser utilizada em contextos funcionais diferentes, desde que as regras correspondentes sejam compatíveis.

# 3. Princípios de modularidade

## 3.1. Elementos reutilizáveis

Um elemento deverá representar uma unidade física ou funcional identificável.

Exemplos:

- Travel Lane.
- Sidewalk.
- Bike Lane.
- Median.
- Shoulder.
- Parking Lane.
- Planting Strip.
- Bus Lane.
- Rail Track.
- Platform.
- Barrier.

A existência de um elemento não deverá depender de um perfil específico.

Uma Sidewalk, por exemplo, deverá poder integrar diferentes composições de ruas, avenidas, caminhos e estruturas, respeitando as regras de cada contexto.

## 3.2. Composição orientada a dados

A organização da seção transversal deverá ser configurável.

Não deverá existir uma implementação independente para cada combinação possível de elementos.

Exemplo conceitual:

```text
Sidewalk
→ Planting Strip
→ Parallel Parking
→ Protected Bike Lane
→ Travel Lane
→ Travel Lane
→ Median
→ Travel Lane
→ Travel Lane
→ Sidewalk
```

Uma segunda configuração poderá utilizar os mesmos elementos em outra ordem, com dimensões e propriedades diferentes.

A composição deverá ser descrita por dados, desde que todos os elementos e comportamentos necessários já sejam suportados pela arquitetura.

## 3.3. Assimetria

O sistema deverá permitir seções transversais assimétricas.

Exemplos:

- Calçada larga de um lado e estreita do outro.
- Estacionamento em apenas um lado.
- Ciclovia protegida em apenas um lado.
- Faixa verde em uma lateral e infraestrutura de drenagem na outra.
- Corredor de ônibus central com plataformas em posições diferentes.
- Composição comercial de um lado e residencial do outro.

A simetria poderá ser utilizada como configuração inicial, mas não deverá ser uma limitação do modelo.

## 3.4. Independência entre elementos e perfis

A adição de um novo perfil não deverá exigir a criação de novos elementos quando sua composição puder utilizar componentes já existentes.

Da mesma forma, um novo elemento físico não deverá ser criado apenas para representar uma combinação específica de componentes existentes.

A decisão deverá considerar se existe uma diferença física, funcional ou operacional real.

## 3.5. Especialização quando necessária

A modularidade não deverá forçar toda infraestrutura a caber em uma seção transversal convencional.

Exemplos:

- Trilhos ferroviários com aparelhos de mudança de via.
- Estruturas de pontes.
- Túneis.
- Rampas de intercâmbio.
- Plataformas ferroviárias especializadas.
- Sistemas de drenagem complexos.

Quando houver geometria ou comportamento próprio, deverá existir um sistema especializado.

# 4. Classificação dos elementos

A classificação abaixo organiza o inventário de elementos candidatos do documento `00`.

Ela não representa uma declaração de que todos já estejam implementados.

## 4.1. Elementos de circulação motorizada

| Elemento | Finalidade |
|---|---|
| Travel Lane | Circulação geral de veículos |
| Directional Travel Lane | Faixa com sentido definido |
| Reversible Lane | Faixa com sentido operacional variável |
| Turn Lane | Faixa destinada a conversões |
| Center Turn Lane | Faixa central para conversões |
| Auxiliary Lane | Faixa auxiliar de operação |
| Acceleration Lane | Aceleração para entrada em fluxo |
| Deceleration Lane | Desaceleração para saída |
| Climbing Lane | Faixa adicional em aclives |
| Passing Lane | Faixa destinada a ultrapassagens |
| Emergency Lane | Faixa destinada a situações específicas de emergência |
| Truck Lane | Faixa destinada a veículos pesados, quando aplicável |

A existência de uma faixa deverá ser separada da regra operacional que determina quais veículos podem utilizá-la.

## 4.2. Elementos de estacionamento e acesso

| Elemento | Finalidade |
|---|---|
| Parallel Parking | Estacionamento paralelo |
| Angled Parking | Estacionamento angular |
| Perpendicular Parking | Estacionamento perpendicular |
| Loading Lane | Área de carga e descarga |
| Pick-Up/Drop-Off Lane | Embarque e desembarque |
| Taxi Stand | Área de táxis |
| Parking Buffer | Separação associada ao estacionamento |
| Accessible Parking | Vaga acessível |
| Delivery Zone | Área de entrega |
| Valet Zone | Área de operação de valet |
| Ride-Hailing Zone | Embarque e desembarque de transporte por aplicativo |

Estacionamento angular e perpendicular deverão possuir geometria própria, não sendo tratados apenas como faixas de largura diferente.

## 4.3. Elementos cicloviários

| Elemento | Finalidade |
|---|---|
| Bike Lane | Faixa cicloviária |
| Buffered Bike Lane | Faixa cicloviária com buffer |
| Protected Cycle Track | Ciclovia com proteção física |
| Two-Way Cycle Track | Ciclovia bidirecional |
| Shared Bicycle Lane | Faixa compartilhada |
| Bicycle Path | Caminho cicloviário |
| Shared-Use Path | Caminho de uso compartilhado |
| Bicycle Separation Zone | Área de separação cicloviária |

A proteção deverá ser representada como característica física identificável, e não apenas como atributo visual.

## 4.4. Elementos pedonais

| Elemento | Finalidade |
|---|---|
| Sidewalk | Calçada |
| Pedestrian Promenade | Passeio ou promenade |
| Pedestrian Path | Caminho pedonal |
| Shared Pedestrian Zone | Área compartilhada |
| Accessible Pedestrian Route | Rota acessível |
| Pedestrian Refuge | Ilha de refúgio |
| Pedestrian Platform | Plataforma de embarque ou circulação |

A seção deverá permitir diferentes larguras e composições, respeitando a faixa livre de circulação e demais requisitos aplicáveis.

## 4.5. Elementos de separação e proteção

| Elemento | Finalidade |
|---|---|
| Median | Canteiro ou separação central |
| Raised Median | Canteiro elevado |
| Barrier | Barreira física |
| Guardrail | Defensa metálica ou proteção lateral |
| Jersey Barrier | Barreira de concreto do tipo Jersey |
| Flexible Delineator Zone | Zona com delineadores flexíveis |
| Separation Buffer | Faixa de separação |
| Safety Shoulder | Acostamento de segurança |
| Track Buffer | Separação associada a trilhos |

Esses componentes não deverão ser confundidos com áreas verdes ou simples diferenças de material.

## 4.6. Elementos laterais e paisagísticos

| Elemento | Finalidade |
|---|---|
| Shoulder | Acostamento |
| Verge | Faixa lateral de transição |
| Planting Strip | Faixa de plantio |
| Tree Lawn | Faixa gramada com árvores |
| Bioswale | Sistema vegetado de drenagem |
| Drainage Strip | Faixa de drenagem |
| Utility Strip | Faixa de infraestrutura de utilidades |
| Furniture Zone | Faixa de mobiliário urbano |
| Landscape Buffer | Faixa paisagística de separação |
| Streetlight Zone | Zona destinada à iluminação |

A função de drenagem, plantio ou infraestrutura de utilidades deverá ser identificável independentemente da aparência.

## 4.7. Elementos ferroviários

| Elemento | Finalidade |
|---|---|
| Single Rail Track | Via ferroviária simples |
| Double Rail Track | Via ferroviária dupla |
| Streetcar Track | Trilhos de streetcar |
| Light Rail Track | Trilhos de light rail |
| Rail Separation Zone | Separação ferroviária |
| Track Buffer | Buffer de trilhos |
| Platform | Plataforma |
| Trackside Service Zone | Área lateral de serviço ferroviário |

Trilhos não deverão ser tratados como faixas rodoviárias convencionais.

## 4.8. Elementos estruturais

| Elemento | Finalidade |
|---|---|
| Bridge Parapet | Parapeito de ponte |
| Structural Edge | Limite estrutural |
| Tunnel Wall | Parede de túnel |
| Support Zone | Zona de suporte |
| Elevated Structure Edge | Borda de estrutura elevada |
| Retaining Structure | Estrutura de contenção |

A aplicação desses elementos deverá depender do sistema estrutural correspondente.

# 5. Propriedades dos elementos

Cada elemento deverá declarar as propriedades pertinentes à sua natureza.

A lista abaixo estabelece um modelo conceitual de informações, não um contrato de serialização definitivo.

## 5.1. Identidade

- Identificador estável.
- Nome em inglês.
- Nome em português.
- Categoria.
- Descrição.
- Família relacionada.
- Referências técnicas.
- Estado de maturidade.

O identificador não deverá depender da posição do elemento no catálogo.

## 5.2. Geometria

Quando aplicável:

- Largura.
- Comprimento de referência.
- Altura.
- Elevação.
- Profundidade.
- Inclinação.
- Offset lateral.
- Posição relativa.
- Limites geométricos.
- Restrições de composição.

A geometria longitudinal e a transversal deverão ser tratadas conforme a natureza do elemento.

Um elemento que se estende ao longo da via pode possuir parâmetros transversais e longitudinais distintos.

## 5.3. Posição na seção

O elemento deverá possuir informações suficientes para determinar sua posição relativa.

Exemplos:

- Lado esquerdo.
- Lado direito.
- Região central.
- Entre duas faixas.
- Adjacente ao meio-fio.
- Adjacente ao canteiro.
- Separação entre modos.
- Posição relativa a outro elemento.

A posição não deverá depender de uma sequência fixa de índices codificada manualmente.

## 5.4. Direção e circulação

Quando aplicável:

- Sentido de circulação.
- Mão única.
- Mão dupla.
- Sentido reversível.
- Direção permitida.
- Direção proibida.
- Compartilhamento.
- Exclusividade.

Nem todo elemento possui sentido de circulação. Uma calçada, por exemplo, pode ser bidirecional para pedestres sem precisar ser representada como uma faixa de tráfego convencional.

## 5.5. Usuários permitidos

O sistema deverá permitir identificar usuários compatíveis:

- Pedestres.
- Bicicletas.
- Micromobilidade.
- Automóveis.
- Motocicletas.
- Ônibus.
- Streetcars.
- Light Rail.
- Caminhões.
- Veículos de emergência.
- Veículos de manutenção.
- Veículos agrícolas, quando aplicável.

A lista de usuários permitidos não deverá ser confundida com uma regra completa de tráfego. O domínio responsável pela operação deverá determinar os comportamentos efetivos.

## 5.6. Material e apresentação

Quando aplicável:

- Material de superfície.
- Tipo de pavimentação.
- Cor ou acabamento.
- Textura.
- Marcação viária.
- Elementos de separação.
- Propriedades de renderização.
- Recursos visuais associados.

A apresentação não deverá ser a fonte de verdade do comportamento do elemento.

Alterar a textura de uma ciclovia, por exemplo, não deverá modificar automaticamente suas regras operacionais.

## 5.7. Requisitos complementares

Quando aplicável:

- Regras de acesso.
- Requisitos de conexão.
- Requisitos estruturais.
- Requisitos de sinalização.
- Requisitos de acessibilidade.
- Requisitos de drenagem.
- Requisitos de manutenção.
- Compatibilidade com outros elementos.

# 6. Organização geométrica da seção transversal

## 6.1. Conceito

A seção transversal representa a organização física da infraestrutura ao longo de sua largura, considerando a orientação de referência da via.

Ela deverá representar a relação espacial entre os elementos, não apenas uma lista de nomes.

A composição deverá permitir:

- Elementos adjacentes.
- Elementos separados por buffers.
- Elementos centrais.
- Elementos laterais.
- Elementos simétricos.
- Elementos assimétricos.
- Elementos opcionais.
- Componentes com diferentes propriedades físicas.

## 6.2. Ordem dos elementos

A composição deverá possuir uma ordem determinística.

Exemplo:

```text
LADO A
│
Sidewalk
Planting Strip
Parallel Parking
Protected Bike Lane
Travel Lane
Travel Lane
Raised Median
Travel Lane
Travel Lane
Parallel Parking
Planting Strip
Sidewalk
│
LADO B
```

A ordem apresentada é ilustrativa.

A estrutura deverá permitir alterar a sequência sem exigir uma implementação específica para cada combinação.

## 6.3. Orientação de referência

A seção transversal deverá possuir uma orientação consistente.

A orientação deverá permitir identificar:

- Lado esquerdo.
- Lado direito.
- Centro.
- Sentido de referência da infraestrutura.
- Relação entre elementos e eixo longitudinal.

A convenção definitiva de orientação deverá respeitar o sistema geométrico já existente no Urbanworks.

Não se deverá introduzir uma convenção concorrente sem auditoria da arquitetura atual.

## 6.4. Largura total

A largura total deverá ser calculada a partir dos elementos que compõem a seção, respeitando as regras de composição.

Em um caso simples:

\[
W_{\text{total}} = \sum_{i=1}^{n} W_i
\]

Essa expressão representa a soma das larguras dos componentes dispostos lado a lado.

A composição real poderá exigir tratamento adicional para:

- Sobreposições.
- Elementos compartilhados.
- Faixas de separação.
- Componentes com geometria não retangular.
- Elementos estruturais.
- Áreas de transição.

O cálculo não deverá presumir que todos os elementos sejam simples retângulos.

## 6.5. Seções assimétricas

A seção deverá permitir que cada lado possua elementos e dimensões independentes.

Exemplo:

```text
LADO A
│
Sidewalk — 4.0
Planting Strip — 1.5
Protected Bike Lane — 2.0
Travel Lane — 3.3
Travel Lane — 3.3
Raised Median — 3.0
Travel Lane — 3.3
Travel Lane — 3.3
Parallel Parking — 2.4
Sidewalk — 2.5
│
LADO B
```

**Os números deste exemplo são exclusivamente ilustrativos e não constituem dimensões normativas ou valores definitivos do Urbanworks.**

A assimetria não deverá ser corrigida automaticamente pelo editor.

O sistema deverá validar a composição conforme as regras aplicáveis, preservando configurações assimétricas legítimas.

# 7. Composições e agrupamentos

## 7.1. Elementos individuais

Elementos individuais são os componentes básicos do catálogo.

Exemplos:

- Travel Lane.
- Sidewalk.
- Median.
- Bike Lane.
- Shoulder.

## 7.2. Agrupamentos reutilizáveis

O sistema poderá oferecer agrupamentos para facilitar a edição.

Exemplos:

- Sidewalk Assembly.
- Protected Bike Lane Assembly.
- Parking Assembly.
- Transit Corridor Assembly.
- Landscape Strip Assembly.
- Median Assembly.

Um agrupamento deverá ser uma forma de organizar elementos, não necessariamente uma nova tipologia.

O jogador deverá poder editar os componentes do agrupamento quando a configuração permitir.

## 7.3. Componentes compostos

Alguns elementos podem possuir subcomponentes próprios.

Exemplo conceitual:

```text
Protected Bike Lane Assembly
├── Bicycle Surface
├── Separation Buffer
└── Physical Protection
```

Outro exemplo:

```text
Sidewalk Assembly
├── Clear Pedestrian Zone
├── Furniture Zone
├── Planting Zone
└── Curb Interface
```

Esses agrupamentos são referências conceituais. Sua implementação deverá respeitar a arquitetura existente.

## 7.4. Não duplicação

Não deverão ser criados elementos independentes quando a diferença puder ser representada por propriedades ou composições já suportadas.

Por outro lado, elementos fisicamente ou funcionalmente diferentes não deverão ser fundidos apenas para reduzir a quantidade de componentes.

# 8. Regras de compatibilidade

O editor deverá verificar se os elementos podem coexistir na mesma seção.

## 8.1. Compatibilidade física

Exemplos de verificações:

- Largura disponível.
- Sobreposição indevida.
- Ordem inválida.
- Elementos que exigem separação.
- Elementos que não podem ocupar a mesma posição.
- Alturas incompatíveis.
- Conflitos com estruturas.
- Transições geométricas necessárias.

## 8.2. Compatibilidade operacional

Exemplos:

- Faixa de tráfego com sentido definido.
- Estacionamento incompatível com a operação.
- Ciclovia sem continuidade.
- Faixa exclusiva com usuários incompatíveis.
- Trilhos sem configuração ferroviária correspondente.
- Corredor de ônibus com acesso incompatível.
- Acesso direto a lotes em infraestrutura controlada.

## 8.3. Compatibilidade de acessibilidade

Exemplos:

- Rota pedonal interrompida.
- Faixa livre obstruída.
- Travessia sem conexão acessível.
- Plataforma sem acesso adequado.
- Rampa incompatível com a geometria.
- Descontinuidade entre calçada e caminho.

## 8.4. Compatibilidade estrutural

Exemplos:

- Elementos que exigem suporte estrutural.
- Componentes incompatíveis com a seção de uma ponte.
- Infraestrutura que exige contenção.
- Transição inadequada entre superfície e túnel.
- Elementos que ultrapassam limites estruturais.

## 8.5. Resultado da validação

A validação deverá distinguir:

- Configuração válida.
- Configuração válida com ressalvas.
- Configuração inválida.
- Configuração incompleta.
- Configuração ainda não suportada.

Uma configuração ainda não suportada não deverá ser automaticamente tratada como fisicamente impossível.

O sistema deverá explicar a origem da restrição.

# 9. Dimensões e referências

O Urbanworks não deverá adotar uma única largura universal para cada elemento.

As dimensões dependem de contexto, jurisdição, operação, velocidade, demanda e condições físicas.

## 9.1. Classificação das dimensões

Cada valor deverá possuir uma classificação explícita:

| Classificação | Significado |
|---|---|
| Referência normativa | Valor exigido por norma aplicável |
| Referência técnica | Valor recomendado por manual ou guia |
| Referência observada | Medida obtida em infraestrutura real |
| Faixa configurável | Intervalo permitido pelo sistema |
| Valor predefinido | Valor sugerido para perfil pronto |
| Valor experimental | Valor provisório ainda não validado |

## 9.2. Metadados dimensionais

Cada dimensão documentada deverá possuir, quando aplicável:

- Elemento relacionado.
- Valor.
- Unidade.
- Limite inferior.
- Limite superior.
- Contexto de aplicação.
- Tipo de referência.
- Fonte.
- Jurisdição.
- Data ou edição da fonte.
- Observações.
- Condições de validade.

Não deverá existir valor dimensional sem contexto.

## 9.3. Unidades

O pacote US-First deverá permitir apresentação em unidades imperiais e métricas.

Unidades de referência:

- Feet (ft).
- Inches (in).
- Miles (mi).
- Meters (m).
- Centimeters (cm).
- Kilometers (km).

A unidade de apresentação não deverá alterar a precisão interna dos cálculos.

A unidade inicial e a política de arredondamento permanecem decisões pendentes no documento `00`.

## 9.4. Fontes prioritárias

- FHWA.
- AASHTO.
- NACTO.
- U.S. Access Board.
- MUTCD.
- State DOTs.
- Municipal DOTs.
- Agências de transporte.
- Manuais oficiais de projeto.
- Projetos reais documentados.

Uma recomendação técnica não deverá ser apresentada como obrigação normativa quando não for esse o seu status.

# 10. Personalização pelo jogador

A interface deverá permitir que o jogador compreenda e edite a composição sem precisar conhecer nomenclaturas técnicas avançadas.

## 10.1. Adicionar elementos

O jogador deverá poder adicionar um elemento à seção por meio de uma interação visual clara.

A interface deverá indicar:

- Categoria do elemento.
- Nome.
- Descrição.
- Função.
- Dimensões disponíveis.
- Compatibilidade.
- Pré-visualização.

## 10.2. Remover elementos

A remoção deverá atualizar a composição e executar as validações necessárias.

Quando a remoção comprometer a continuidade ou a funcionalidade, o editor deverá explicar a consequência.

## 10.3. Reordenar elementos

O jogador deverá poder alterar a ordem dos elementos diretamente na representação da seção.

A interface deverá indicar a posição de inserção e apresentar a pré-visualização antes da confirmação, quando aplicável.

## 10.4. Ajustar dimensões

O jogador deverá poder ajustar dimensões por controles visuais e campos numéricos.

A interface deverá apresentar:

- Valor atual.
- Unidade.
- Intervalo permitido, quando definido.
- Referência dimensional, quando disponível.
- Aviso de incompatibilidade.

## 10.5. Duplicar elementos

A duplicação deverá permitir adicionar componentes semelhantes sem reconstruir sua configuração.

Exemplos:

- Adicionar outra faixa.
- Duplicar uma faixa de estacionamento.
- Criar segunda faixa cicloviária.
- Adicionar outra faixa de circulação.

A duplicação deverá recalcular a largura total e validar a composição.

## 10.6. Personalizar cada lado

O jogador deverá poder editar os lados independentemente.

A interface deverá permitir:

- Editar lado esquerdo.
- Editar lado direito.
- Editar região central.
- Espelhar composição, quando desejado.
- Desfazer o espelhamento.
- Ajustar dimensões individualmente.

Espelhar deverá ser uma operação explícita, não um comportamento obrigatório.

## 10.7. Perfis personalizados

O jogador poderá salvar composições próprias, respeitando as regras de persistência e compatibilidade definidas pela arquitetura.

A configuração personalizada deverá preservar:

- Identidade.
- Elementos.
- Ordem.
- Dimensões.
- Propriedades.
- Sentidos.
- Regras aplicáveis.
- Referências de versão necessárias.

# 11. Experiência visual do editor de seção

A representação deverá privilegiar compreensão espacial.

A seção transversal precisa ser visualmente clara e permitir que o jogador entenda o que está construindo.

## 11.1. Representação proporcional

Os elementos deverão ser apresentados proporcionalmente às suas dimensões sempre que a escala da interface permitir.

O editor não deverá representar faixas de larguras diferentes como se fossem idênticas.

## 11.2. Identificação dos elementos

Cada elemento deverá possuir identificação visual e textual.

A interface deverá permitir consultar:

- Nome.
- Largura.
- Função.
- Sentido.
- Material.
- Restrições.
- Estado de validação.

## 11.3. Seleção e edição

A seleção de um elemento deverá destacar sua região na seção.

As operações principais deverão ser possíveis por mouse.

O teclado poderá oferecer atalhos, mas não deverá ser indispensável.

## 11.4. Pré-visualização

A alteração da seção deverá apresentar uma pré-visualização coerente.

Quando uma composição estiver inválida, o editor deverá indicar os elementos responsáveis e a natureza do conflito.

## 11.5. Integração com a visualização 3D

A seção transversal e a representação 3D deverão corresponder à mesma configuração.

Alterações na seção deverão atualizar a visualização da infraestrutura, respeitando a arquitetura de apresentação.

O editor não deverá manter uma representação visual paralela que possa divergir dos dados utilizados pelo Core.

# 12. Relação com a arquitetura

As diretrizes deste documento são conceituais. Não determinam nomes de classes, interfaces ou estruturas de serialização sem auditoria dos componentes existentes.

## 12.1. Separação de responsabilidades

| Responsabilidade | Diretriz |
|---|---|
| Catálogo | Identificação e disponibilização dos elementos |
| Modelo de composição | Organização dos componentes |
| Geometria | Cálculo e validação espacial |
| Operação | Sentidos, usuários e regras |
| Core | Propriedade das regras e dados de domínio |
| Presentation | Representação e interação visual |
| Unity | Entrada, visualização e integração com a cena |
| Persistência | Serialização e recuperação das configurações |

## 12.2. Independência da apresentação

Ícones, cores, texturas e modelos visuais não deverão definir a identidade funcional do elemento.

A interface deverá consumir metadados do catálogo.

Não deverá manter listas paralelas e independentes de elementos, nomes e classificações.

## 12.3. Extensibilidade

Novos elementos poderão ser adicionados por dados quando a arquitetura já suportar sua geometria e seu comportamento.

Entretanto, novos elementos físicos ou funcionais poderão exigir evolução do Core, Presentation ou renderização.

Não deverá existir a promessa de que toda expansão será exclusivamente configurável por JSON.

## 12.4. Preservação da arquitetura existente

Antes de qualquer alteração técnica, deverá ser verificado:

- Quais elementos já existem.
- Quais propriedades já são suportadas.
- Como as seções são representadas atualmente.
- Como a geometria é calculada.
- Como ocorre a integração com a apresentação.
- Quais regras pertencem ao Core.
- Como funciona a persistência.
- Quais testes já cobrem as composições.

Este documento não autoriza substituir componentes existentes sem essa avaliação.

# 13. Persistência e compatibilidade

As configurações deverão ser persistidas de forma que possam ser recuperadas sem perda de informação.

A estrutura definitiva deverá respeitar os mecanismos de serialização já adotados no projeto.

A validação deverá considerar:

- Perfis predefinidos.
- Composições personalizadas.
- Elementos opcionais.
- Elementos desconhecidos.
- Versões anteriores.
- Dimensões.
- Ordem dos elementos.
- Propriedades operacionais.
- Compatibilidade regional.

O carregamento de uma configuração antiga não deverá alterar silenciosamente sua composição.

Quando uma configuração não puder ser recuperada integralmente, o sistema deverá identificar o problema e evitar perda silenciosa de dados.

# 14. Testes e validação

A qualidade do sistema modular deverá ser verificada por testes automatizados e inspeção visual.

## 14.1. Testes de composição

- Criar seção simples.
- Criar seção com múltiplas faixas.
- Criar seção assimétrica.
- Reordenar elementos.
- Adicionar elementos.
- Remover elementos.
- Duplicar componentes.
- Espelhar composição.
- Ajustar dimensões.

## 14.2. Testes geométricos

- Soma das larguras.
- Posicionamento.
- Adjacência.
- Separação.
- Sobreposição.
- Limites dimensionais.
- Consistência de coordenadas.
- Transições.

## 14.3. Testes operacionais

- Sentidos.
- Usuários permitidos.
- Faixas exclusivas.
- Estacionamento.
- Continuidade cicloviária.
- Compatibilidade ferroviária.
- Restrições de acesso.

## 14.4. Testes de persistência

- Salvar e carregar composição.
- Preservar ordem.
- Preservar dimensões.
- Preservar propriedades.
- Carregar versões anteriores.
- Tratar elementos desconhecidos.
- Recuperar configurações personalizadas.

## 14.5. Validação visual

Deverão existir cenas de referência para inspecionar:

- Seções simétricas.
- Seções assimétricas.
- Vias com estacionamento.
- Vias com ciclovia protegida.
- Vias com canteiro central.
- Corredores de ônibus.
- Infraestrutura ferroviária.
- Calçadas e áreas verdes.

A validação visual deverá verificar proporção, continuidade, materiais, transições e coerência com as dimensões declaradas.

# 15. Questões pendentes

As seguintes decisões permanecem abertas e deverão ser formalizadas nos documentos ou ADRs correspondentes:

- Modelo definitivo de coordenadas da seção transversal.
- Convenção de orientação.
- Unidade interna de medida.
- Política de arredondamento.
- Limites dimensionais de cada elemento.
- Modelo definitivo de agrupamentos.
- Regras de compatibilidade.
- Limites de personalização pelo jogador.
- Persistência de composições personalizadas.
- Tratamento de elementos desconhecidos.
- Modelo de integração com estruturas especiais.
- Requisitos de desempenho para seções muito complexas.

Nenhuma dessas questões deverá ser considerada aprovada apenas por aparecer neste documento.

# 16. Critérios de conclusão

O documento será considerado suficientemente desenvolvido quando:

1. Os elementos candidatos estiverem organizados por categoria.
2. Cada elemento prioritário possuir definição e finalidade.
3. As propriedades relevantes estiverem identificadas.
4. A composição transversal estiver especificada conceitualmente.
5. A assimetria estiver contemplada.
6. A ordem dos elementos puder ser representada sem lógica específica por perfil.
7. As regras de compatibilidade estiverem identificadas.
8. A classificação dimensional estiver definida.
9. As referências técnicas estiverem rastreáveis.
10. A experiência de personalização estiver descrita.
11. A integração com a arquitetura estiver mapeada.
12. Os requisitos de persistência e validação estiverem identificados.

A conclusão deste documento não significa que todos os elementos estejam especificados, modelados ou implementados.

---

# 17. Diretriz final

O Urbanworks não deverá limitar a construção de infraestrutura a uma seleção de ruas prontas.

O catálogo deverá oferecer componentes reutilizáveis, dimensões configuráveis e composições que representem a diversidade física das cidades reais.

O jogador deverá poder começar com um perfil pronto, modificar seus componentes e criar configurações próprias, sem que cada combinação exija uma implementação independente.

A modularidade deverá preservar a coerência geométrica, operacional e estrutural.

**O objetivo é transformar o catálogo em um sistema de construção de infraestrutura, e não apenas em uma biblioteca de modelos predefinidos.**
