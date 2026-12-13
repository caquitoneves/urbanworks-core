# Sistema 04 — Mobilidade e Transporte

> **Base Unity.** Este documento define o domínio e mantém seu status de aprovação. Consulte o [plano operacional](../plano-operacional-de-desenvolvimento.md) para verificar o que existe em código. Nomes de tipos e operações aqui descrevem o modelo pretendido.

- **Status:** Documento mestre — visão de produto e arquitetura do domínio.
- **Escopo:** Fases 2, 3, 3+, 4 e 5.
- **Prioridade:** Alta.
- **Pacote regional ativo no Early Access:** USA.
- **Natureza:** Sistema oficial do Urbanworks.
- **Última revisão:** 12/12/2026.

> Este documento define a visão, as responsabilidades, os princípios, as integrações e a evolução do Sistema 04. A presença de uma funcionalidade neste documento não significa que ela já esteja implementada ou que sua implementação esteja autorizada para a fase atual.

---

Este é o documento principal de produto e arquitetura do domínio no [catálogo dos sistemas](00-visao-geral.md).
O [Modelo de Produto](../02-modelo-de-produto.md), o [Plano Estratégico](../00-plano-estrategico.md)
e os [ADRs](../decisoes/README.md) regem as decisões aprovadas. O [estudo de mobilidade e trânsito](../referencias/mobilidade-e-transito.md)
fundamenta as propostas técnicas.

## 1. IDENTIDADE E PROPÓSITO

O Sistema 04 — Mobilidade e Transporte — representa como pessoas, veículos e mercadorias se deslocam pelo território, como utilizam as infraestruturas disponíveis e como a mobilidade influencia o funcionamento urbano.

Mobilidade não é sinônimo de trânsito de automóveis.

É o resultado da interação entre:

- estrutura física do território;
- localização de residências, empregos, serviços e atividades;
- necessidades de deslocamento;
- oferta e qualidade dos diferentes modos de transporte;
- tempo, custo, conforto, segurança e acessibilidade;
- decisões de planejamento, operação e governo;
- relações com municípios e regiões vizinhas.

O sistema deve permitir que o jogador compreenda por que determinada região é acessível ou isolada, por que alguns deslocamentos são difíceis, onde surgem gargalos e quais alternativas podem melhorar a situação.

**Princípio central:**

A infraestrutura cria possibilidades de deslocamento. A população e as atividades geram necessidades. Os agentes escolhem entre alternativas disponíveis. O Sistema 04 calcula os efeitos operacionais e de acessibilidade. Os demais sistemas interpretam as consequências em seus próprios domínios.

O objetivo não é simplesmente movimentar veículos pelo mapa, mas simular a capacidade de uma cidade de conectar pessoas, atividades e serviços.

## 2. ESCOPO E RESPONSABILIDADES

### 2.1. O que pertence ao Sistema 04

O Sistema 04 é responsável pelo domínio operacional da mobilidade:

- redes de circulação e suas relações funcionais;
- modalidades de transporte e suas conexões;
- movimentos permitidos e restrições de circulação;
- oferta e operação do transporte coletivo;
- demanda de deslocamentos;
- distribuição de viagens entre origens e destinos;
- escolha modal e escolha de rotas;
- fluxos, velocidades, densidades, filas e congestionamentos;
- acessibilidade territorial e tempos de viagem;
- estacionamento enquanto oferta, regra e condição operacional;
- circulação de carga, serviços e emergência;
- efeitos operacionais de obras, interdições e incidentes;
- indicadores de mobilidade e ferramentas de análise;
- efeitos operacionais de políticas de mobilidade.

### 2.2. O que não pertence ao Sistema 04

O Sistema 04 não deve assumir responsabilidades de outros domínios:

- **Geometria e engenharia física das vias:** disciplina transversal de Engenharia Viária.
- **Licenciamento, autorização e execução de obras:** Sistema 05.
- **Redes de água, esgoto, energia, drenagem e serviços urbanos:** Sistema 06.
- **Impactos de vizinhança:** Sistema 07.
- **Propriedade e agentes urbanos:** Sistema 09.
- **Riscos, desastres e recuperação:** Sistema 10.
- **Histórico e memória urbana:** Sistema 11.
- **Eventos e integração entre sistemas:** Sistema 12.
- **Coordenação das escalas de simulação:** Sistema 13.
- **Economia, sociedade e governança:** domínios próprios, que consomem os resultados da mobilidade e calculam suas próprias consequências.

A mobilidade publica informações e responde a consultas. Não altera diretamente salários, preços de imóveis, demanda por construções, saúde ou aprovação política.

## 3. RELAÇÃO COM ENGENHARIA VIÁRIA

O documento [Engenharia Viária](../03-engenharia-viaria.md) representa uma disciplina técnica transversal do Urbanworks.

Engenharia Viária não é um 14º sistema e não substitui o Sistema 04.

A separação de responsabilidades é fundamental.

| Engenharia Viária | Sistema 04 — Mobilidade e Transporte |
|---|---|
| Traçado e alinhamento da via | Utilização operacional da via |
| Curvas, raios e inclinações | Velocidade operacional e custo de deslocamento |
| Seção transversal e larguras | Oferta de faixas e capacidade operacional considerada pelo modelo |
| Calçadas e infraestrutura cicloviária física | Conectividade e utilização das redes de pedestres e bicicletas |
| Geometria dos cruzamentos | Movimentos permitidos, prioridades e conflitos operacionais |
| Pontes, túneis e acessos como estruturas | Restrições e efeitos de circulação nessas estruturas |
| Viabilidade física da solução | Desempenho diante da demanda |

Engenharia Viária responde:

**A infraestrutura pode ser fisicamente construída e conectada de forma válida?**

O Sistema 04 responde:

**Quem pode utilizá-la, para quais movimentos, sob quais regras e com qual desempenho?**

### 3.1. Grafo físico e grafo operacional

A rede geométrica e topológica de ruas é uma representação da infraestrutura física. Ela não é, por si só, uma rede completa de mobilidade.

O Sistema 04 deverá construir ou manter representações operacionais derivadas da infraestrutura, sem assumir que todo nó conectado permite qualquer movimento.

Exemplos:

- duas ruas podem se encontrar geometricamente, mas uma conversão pode ser proibida;
- uma via pode ser de mão única;
- um acesso pode permitir apenas determinados veículos;
- uma passagem em níveis diferentes não cria conexão operacional sem rampas ou ligações;
- uma faixa pode ser exclusiva para ônibus;
- uma calçada pode existir fisicamente, mas apresentar barreira ou travessia inacessível;
- uma ciclovia pode terminar sem conexão segura com a rede seguinte.

**Regra fundamental:** conectividade física, conectividade topológica e conectividade operacional são propriedades distintas.

### 3.2. Fronteira com o código existente

A base `Urbanworks.Core/Network` já contempla estruturas de geometria e topologia viária, incluindo:

- `Road`;
- `RoadGeometry`;
- `RoadNetwork`;
- `RoadProfile`;
- `NetworkRules`;
- `JunctionRules`;
- `JunctionOutline`.

Esses elementos representam a base física e geométrica da rede.

Não devem ser apresentados como uma simulação operacional completa de mobilidade.

A existência de atributos como velocidade de referência ou `CapacityPerLane` em um perfil não significa que fluxo, congestionamento ou capacidade efetiva já estejam simulados.

Este documento não autoriza alterações de código, criação de classes ou mudanças arquiteturais nesta etapa.

## 4. PRINCÍPIOS FUNDAMENTAIS

### 4.1. A cidade não existe para os automóveis

O sistema não deve assumir o automóvel particular como modo padrão.

A mobilidade pode ser dependente de automóveis, baseada em transporte coletivo, caminhabilidade, bicicleta ou combinação de modos.

Esses padrões devem emergir da estrutura urbana, da oferta, das distâncias, dos custos e das escolhas dos agentes.

### 4.2. Infraestrutura não é serviço

Uma rua, trilho, ciclovia ou calçada é infraestrutura.

Uma linha de ônibus, trem ou serviço de transporte é uma oferta operacional que utiliza infraestrutura e recursos.

Construir uma estação não significa que exista serviço frequente.

Desenhar uma linha não significa que ela tenha frota, frequência, capacidade ou cobertura adequadas.

### 4.3. Demanda não desaparece quando a oferta é insuficiente

Se a capacidade de uma linha ou rede não atender à demanda, o modelo deverá representar consequências coerentes, como:

- espera;
- viagens não atendidas;
- mudança de horário;
- escolha de outro modo;
- escolha de outro destino;
- viagens não realizadas.

O comportamento exato dependerá do nível de detalhe da simulação.

Não se deve apagar demanda excedente para fazer os indicadores parecerem melhores.

### 4.4. Mobilidade possui ciclo operacional

A infraestrutura pode ser construída, aberta, mantida, degradada, interditada, reformada e reconstruída.

Sua condição física e sua condição operacional devem ser distinguíveis.

### 4.5. Mobilidade é multiescalar e regional

Deslocamentos não terminam necessariamente nos limites de um município ou da área construída pelo jogador.

Empregos, serviços, aeroportos, portos, rodovias e redes de transporte podem estar fora da área detalhada.

O sistema deverá representar conexões externas e evoluir para integração regional, sem presumir que todo o território vizinho esteja simulado em detalhe.

No Early Access, a cidade sob administração direta pode trocar tráfego com o exterior por conexões genéricas.
Viagens de passageiros e cargas podem atravessar limites administrativos. Ver [Arquitetura territorial e integração regional](../referencias/arquitetura-territorial-e-integracao-regional.md).

### 4.6. Simulação não depende da câmera

A posição, orientação, zoom ou enquadramento da câmera não pode determinar demanda, fluxo, congestionamento ou resultados canônicos.

A resolução da simulação depende de:

- configuração territorial;
- finalidade do cálculo;
- importância operacional;
- precisão necessária;
- limites de desempenho.

Nunca da posição da câmera.

A apresentação visual pode variar independentemente da resolução da simulação.

## 5. MODELO CONCEITUAL DA MOBILIDADE

### 5.1. Elementos da rede

A rede operacional poderá conter:

**Nós e pontos de conexão**
- interseções;
- extremidades;
- acessos;
- estações;
- terminais;
- travessias;
- pontos de transferência.

**Trechos**
- segmentos rodoviários;
- trilhos;
- ciclovias;
- caminhos de pedestres;
- rampas;
- pontes;
- túneis;
- ligações entre áreas.

**Movimentos**
- deslocamentos permitidos entre aproximações ou trechos;
- restrições;
- prioridades;
- conflitos operacionais.

**Serviços**
- linhas;
- itinerários;
- paradas;
- estações;
- terminais;
- horários;
- frequências.

**Instalações**
- estacionamentos;
- garagens;
- centros logísticos;
- pontos de carga e descarga;
- estruturas de transferência.

**Zonas de demanda**
- áreas utilizadas para agregar origens;
- destinos;
- população;
- empregos;
- atividades.

A rede precisa possuir semântica suficiente para análise operacional. Não deve ser apenas uma coleção de linhas visuais.

### 5.2. Segmento, célula de tráfego e interseção

São conceitos distintos.

**Segmento viário:** trecho físico da rede entre conexões relevantes. É uma unidade de infraestrutura.

**Célula de tráfego:** unidade computacional utilizada por um modelo de fluxo. Um segmento pode conter várias células. A discretização depende do modelo e não precisa corresponder a cada objeto desenhado.

**Células de tráfego, células de agregação e zonas de demanda são coisas diferentes.** A célula de tráfego é unidade computacional do modelo de fluxo sobre a rede. A célula de agregação é a unidade territorial estável do [Sistema 13](13-simulacao-multiescala.md) (§3.3), pertencente ao Território. A zona de demanda (seção 5.1) agrega origens e destinos de viagens. Neste documento, "célula" sem qualificação refere-se sempre à célula de tráfego. A correspondência entre zonas de demanda e células de agregação exige contrato próprio, ainda não especificado ([Sistema 13, Q-17](13-simulacao-multiescala.md); [matriz de integração](../referencias/matriz-de-integracao.md)).

**Interseção:** elemento de transferência de fluxo entre aproximações, com movimentos, prioridades e capacidade próprios.

O modelo deverá considerar o efeito de fila a montante (*spillback*).

Quando uma fila ocupa o espaço disponível de um trecho, pode bloquear a interseção anterior e propagar o congestionamento.

### 5.3. Identidade e transformação da infraestrutura

Ruas e demais ativos devem preservar identidade e histórico conforme as regras de seus sistemas proprietários.

Deslocamento, extensão, divisão, interdição, remoção e reconstrução são operações diferentes.

O Sistema 04 consome a representação atualizada e seus estados operacionais. Não deve editar silenciosamente a geometria física pertencente à Engenharia Viária ou ao domínio de infraestrutura.

## 6. HIERARQUIA, PERFIS E REGRAS DE CIRCULAÇÃO

O sistema deverá reconhecer diferentes classes de infraestrutura, conforme o pacote regional e a configuração da cidade.

Exemplos conceituais:

- ruas locais e residenciais;
- vias coletoras;
- arteriais e avenidas;
- vias expressas;
- rodovias;
- vias de acesso controlado;
- vias industriais e logísticas;
- corredores de transporte coletivo;
- redes exclusivas de pedestres ou bicicletas.

Um perfil viário poderá fornecer parâmetros físicos e operacionais, tais como:

- velocidade de referência;
- faixas;
- sentido;
- modos autorizados;
- restrições de acesso;
- restrições de veículos;
- infraestrutura de pedestres;
- infraestrutura cicloviária;
- capacidade de referência;
- regras de estacionamento.

A hierarquia deve influenciar as rotas e a operação.

Uma rua residencial não deve se comportar como uma avenida apenas porque recebe grande volume de veículos.

### 6.1. Movimentos e restrições

Cada interseção operacional deverá representar, quando aplicável:

- conversões permitidas ou proibidas;
- prioridade de passagem;
- conflitos entre movimentos;
- controle semafórico;
- restrições por modo ou classe de veículo;
- restrições por horário;
- travessias de pedestres e bicicletas;
- conexões em níveis diferentes.

A geometria determina o que é fisicamente possível.

As regras operacionais determinam o que é permitido.

A simulação determina o desempenho diante da demanda.

Os limites de ângulo, raio, espaçamento e demais parâmetros de viabilidade física devem ser definidos nos perfis e regras regionais apropriados, e não inventados pelo Sistema 04 como constantes universais.

## 7. MODOS DE TRANSPORTE

### 7.1. Automóveis e motocicletas

Considerar progressivamente:

- rotas e tempos de viagem;
- velocidades e atrasos;
- filas e congestionamentos;
- custos de combustível ou operação, quando modelados;
- estacionamento e acesso aos destinos;
- restrições de circulação;
- diferenças entre classes de veículos.

### 7.2. Transporte coletivo

Modalidades possíveis ao longo da evolução do produto:

- ônibus;
- BRT e corredores de ônibus;
- VLT e bonde;
- metrô;
- trem urbano;
- trem regional;
- outros serviços definidos pelo pacote regional.

Elementos operacionais:

- linhas e itinerários;
- paradas, estações e terminais;
- frequência e intervalo;
- frota e disponibilidade;
- capacidade por veículo e por período;
- ocupação;
- tempo de espera;
- velocidade operacional;
- integração e transferência;
- cobertura territorial;
- confiabilidade do serviço.

A linha desenhada é apenas uma definição de itinerário.

O serviço exige recursos e operação.

A qualidade deve ser avaliada por cobertura, frequência, espera, lotação, confiabilidade e acesso às paradas.

### 7.3. Pedestres

A mobilidade a pé deve possuir conectividade própria, não inferida apenas pela proximidade de uma rua.

Considerar:

- calçadas e caminhos;
- travessias e faixas;
- passarelas e passagens subterrâneas;
- continuidade da rota;
- barreiras físicas;
- inclinação;
- distância caminhável;
- segurança e conforto;
- acessibilidade de pessoas com diferentes capacidades de mobilidade.

Um destino próximo em linha reta pode ser inacessível se não houver travessia ou conexão utilizável.

### 7.4. Bicicletas e micromobilidade

Considerar:

- ciclovias;
- ciclofaixas;
- ciclorrotas;
- vias compartilhadas;
- bicicletas compartilhadas;
- estacionamento;
- inclinações;
- segurança;
- continuidade;
- conexão com transporte coletivo.

A existência de infraestrutura isolada não equivale a uma rede cicloviária funcional.

### 7.5. Carga e logística

Considerar:

- caminhões e veículos de entrega;
- centros de distribuição e armazéns;
- áreas industriais e comerciais;
- rotas de veículos pesados;
- restrições por peso, dimensão, horário ou zona;
- áreas e janelas de carga e descarga;
- acesso a terminais, portos, aeroportos e conexões regionais.

A logística deve afetar custos e acessibilidade econômica por meio de informações fornecidas aos domínios responsáveis, sem alterar diretamente indicadores econômicos.

### 7.6. Serviços públicos e emergência

Ambulâncias, bombeiros, polícia, coleta de resíduos, limpeza urbana e manutenção podem exigir regras específicas de acesso, prioridade e tempo de resposta.

O nível de detalhe deve acompanhar a fase de simulação.

Não é necessário criar agentes individuais para todos os veículos desde a primeira versão.

## 8. DEMANDA E GERAÇÃO DE VIAGENS

A demanda deverá surgir da distribuição de:

- população;
- empregos;
- comércio;
- indústria;
- escolas;
- universidades;
- hospitais;
- serviços;
- lazer;
- equipamentos públicos;
- outras atividades urbanas.

A abordagem conceitual de longo prazo organiza a demanda em quatro etapas.

### 8.1. Geração

Estima quantas viagens são produzidas e atraídas por cada zona e categoria de atividade.

### 8.2. Distribuição

Estima para onde as viagens se dirigem, considerando atratividade e impedância entre origens e destinos.

### 8.3. Escolha modal

Estima a divisão entre automóvel, transporte coletivo, caminhada, bicicleta e outros modos disponíveis.

### 8.4. Alocação

Distribui as viagens pelas rotas e serviços disponíveis, considerando seus custos e condições operacionais.

### 8.5. Custo generalizado

O custo de uma viagem poderá considerar:

- tempo dentro do veículo;
- tempo de espera;
- tempo de caminhada;
- transferências;
- tarifas;
- combustível e estacionamento;
- conforto;
- confiabilidade;
- segurança;
- acessibilidade.

**Regra de coerência:** a escolha modal depende da oferta.

O modelo não deve atribuir viagens a um serviço coletivo que não atende à origem e ao destino ou que não possui oferta operacional compatível.

Na primeira etapa de simulação, a demanda pode ser agregada por zonas e categorias.

Em fases posteriores, poderá ser associada a famílias, residentes, trabalhadores e agentes individuais.

### 8.6. Direções técnicas para prototipagem

O estudo de referência propõe:

- modelo gravitacional como referência para distribuição de viagens;
- modelo Logit como referência para escolha modal;
- alocação em rede com realimentação entre fluxo e custo;
- custo generalizado para comparar alternativas.

Essas escolhas são direções técnicas para prototipagem, não coeficientes calibrados nem decisões finais de implementação.

A formulação, os parâmetros, a estabilidade e o desempenho deverão ser validados antes de um ADR específico.

## 9. ESCOLHA DE ROTAS E DESEMPENHO DO TRÁFEGO

A escolha de rota pode considerar:

- tempo;
- distância;
- custo;
- congestionamento;
- segurança;
- conforto;
- acessibilidade;
- número de transferências;
- disponibilidade de estacionamento;
- preferências.

A demanda deverá reagir a mudanças relevantes.

Exemplos:

- congestionamento pode deslocar parte do fluxo para alternativas;
- uma nova linha pode atrair passageiros;
- uma interdição pode alterar rotas;
- mudanças em tarifas ou estacionamento podem influenciar a escolha modal;
- uma ponte ou conexão regional pode modificar tempos de acesso.

O sistema deverá representar, conforme o nível de detalhe:

- volume e fluxo;
- velocidade operacional;
- densidade;
- relação volume/capacidade;
- filas e atrasos;
- tempo de viagem;
- gargalos;
- desempenho de interseções;
- propagação de congestionamento.

Não basta colorir uma rua de vermelho.

A condição operacional precisa afetar tempos, rotas, acesso e indicadores.

### 9.1. Capacidade de referência e capacidade operacional

A capacidade efetiva não é necessariamente um atributo fixo de uma rua.

Ela depende de:

- geometria;
- número e tipo de faixas;
- interseções;
- movimentos permitidos;
- controle;
- composição dos veículos;
- condições de operação.

Um campo como `CapacityPerLane` em `RoadProfile` deve ser tratado como referência ou parâmetro de entrada até que exista modelo operacional calibrado.

Sua presença no código não comprova simulação de capacidade, fluxo ou congestionamento.

### 9.2. CTM e propagação de filas

O estudo de mobilidade propõe o *Cell Transmission Model* (CTM) como referência para fluxo agregado, distinguindo células computacionais de segmentos físicos e permitindo representar propagação de filas (*spillback*).

Essa é uma direção para prototipagem na Fase 3, não uma implementação existente nem uma decisão fechada sobre discretização, parâmetros ou algoritmo final.

A calibração deverá verificar estabilidade, precisão suficiente e custo computacional em diferentes escalas.

## 10. TRANSPORTE COLETIVO: OFERTA, CAPACIDADE E DEMANDA NÃO ATENDIDA

O modelo deve manter separadas:

- existência da linha;
- itinerário e paradas;
- frota disponível;
- frequência e intervalo;
- capacidade ofertada;
- demanda de passageiros;
- ocupação e qualidade percebida.

Quando a demanda superar a capacidade, o sistema deverá produzir efeitos coerentes:

- espera maior;
- passageiros não atendidos;
- procura por outro horário;
- escolha de outro modo ou serviço;
- viagens não realizadas.

O comportamento exato dependerá da resolução simulada.

A demanda excedente não pode desaparecer silenciosamente nem ser contabilizada como atendida.

## 11. ESTACIONAMENTO, ACESSO E CIRCULAÇÃO LOCAL

Estacionamento faz parte do custo e da decisão de deslocamento.

O domínio poderá considerar:

- estacionamento na via;
- estacionamentos públicos e privados;
- vagas acessíveis;
- estacionamento de bicicletas;
- áreas de carga e descarga;
- tarifação e limites de permanência;
- ocupação e rotatividade;
- acesso e circulação interna.

É importante distinguir:

**Regra e operação de estacionamento na via:** podem integrar a mobilidade e suas políticas.

**Garagem ou estrutura física de estacionamento:** depende dos sistemas de construção, obras e infraestrutura, conforme o tipo.

**Estacionamento como uso de lote:** depende também do Sistema 03 e dos modelos de ocupação.

O tratamento operacional de vagas de superfície pode evoluir antes da simulação detalhada de garagens.

Estruturas subterrâneas e garagens estão sujeitas ao planejamento próprio da Fase 4 e não devem ser antecipadas por este documento.

## 12. SINALIZAÇÃO, CONTROLE E POLÍTICAS DE OPERAÇÃO

Capacidades futuras podem incluir:

- semáforos, fases e tempos;
- prioridade de passagem;
- sinalização e regras de circulação;
- limites de velocidade;
- mão única;
- faixas exclusivas;
- controle de acesso;
- pedágios;
- restrições a veículos pesados;
- zonas de baixa emissão;
- prioridade a pedestres, bicicletas ou transporte coletivo.

As políticas terão custos, efeitos e grupos beneficiados ou prejudicados.

O Sistema 04 calcula efeitos operacionais e indicadores.

Não aprova sozinho políticas que dependam das instituições ou da governança regional.

## 13. OBRAS, INTERDIÇÕES, INCIDENTES E SEGURANÇA

O Sistema 04 deve consumir alterações temporárias e permanentes de infraestrutura fornecidas pelos sistemas responsáveis.

Situações relevantes:

- obras e manutenção;
- interdições totais ou parciais;
- desvios e alterações temporárias de sentido;
- acidentes;
- eventos;
- falhas de infraestrutura;
- restrições emergenciais;
- reconstruções.

A rede deve distinguir condição física permanente de estado operacional temporário.

Uma obra pode reduzir capacidade, bloquear movimentos e redistribuir fluxos.

A mobilidade calcula os efeitos. O Sistema 05 mantém o processo da obra e o Sistema 12 poderá transportar eventos entre domínios.

### 13.1. Segurança viária

A segurança viária é uma dimensão própria.

Fatores possíveis:

- velocidade;
- geometria;
- visibilidade;
- volume;
- conflitos;
- travessias;
- infraestrutura cicloviária;
- iluminação;
- condição da via.

Não se deve reduzir segurança a um único índice sem explicitar seus limites e dados de origem.

## 14. IMPACTOS AMBIENTAIS E INTEGRAÇÃO URBANA

A circulação pode produzir:

- emissões;
- poluição atmosférica;
- ruído;
- consumo energético;
- ocupação territorial;
- fragmentação;
- impactos de veículos pesados.

Esses resultados devem depender dos padrões de circulação e da composição dos modos, não apenas da quantidade de ruas construídas.

A mobilidade também se relaciona com:

- acesso ao emprego e aos serviços;
- desigualdade territorial;
- logística e atividade comercial;
- localização de atividades;
- desenvolvimento imobiliário;
- custos de deslocamento;
- qualidade de vida.

O Sistema 04 fornece dados de acessibilidade, tempos, fluxos, custos e impactos operacionais.

Os sistemas econômicos, sociais, ambientais e de uso do solo calculam suas próprias consequências.

Não há escrita direta de preços, salários, saúde ou valor fundiário pelo Sistema 04.

## 15. INDICADORES, VISUALIZAÇÃO E INVESTIGAÇÃO

Camadas de análise possíveis:

- hierarquia e classe viária;
- fluxo, volume e velocidade;
- congestionamento, densidade e filas;
- desempenho de interseções;
- fluxo por modalidade;
- linhas, frequência e cobertura do transporte coletivo;
- acessibilidade e isócronas;
- origem e destino;
- tempos de viagem;
- estacionamento;
- acidentes e segurança;
- emissões e ruído;
- obras, interdições e gargalos.

Ferramentas futuras poderão permitir:

- selecionar uma rua e investigar seu desempenho;
- identificar gargalos e causas;
- investigar acesso a empregos, hospitais, escolas e serviços;
- comparar cenários;
- avaliar uma nova conexão ou linha;
- comparar antes e depois de uma política.

Os indicadores fundamentais possíveis incluem:

- velocidade média;
- atraso;
- densidade;
- volume/capacidade;
- tempo de viagem;
- acessibilidade.

Interpretações como LOS A–F ou níveis de conforto devem ser definidas com contexto e pelo perfil regional.

Não são medidas universais e não devem ser confundidas com os valores fundamentais calculados pelo Core.

Toda visualização deve explicar unidade, período, escala, fonte, incerteza e limitações do indicador.

## 16. ARQUITETURA DE SIMULAÇÃO, ESCALA E DESEMPENHO

O sistema deverá separar:

- estado físico da infraestrutura;
- regras e permissões operacionais;
- demanda;
- oferta de serviços;
- fluxos e ocupação;
- agentes, quando existirem;
- resultados e indicadores.

### 16.1. Níveis conceituais

**Agregado**

- fluxos por trecho ou zona;
- demanda agregada;
- velocidades médias;
- filas aproximadas;
- oferta e desempenho por modalidade.

**Intermediário**

- grupos de veículos;
- linhas e serviços;
- movimentos em interseções;
- operações específicas.

**Individual**

- veículos;
- passageiros;
- rotas pessoais;
- comportamentos específicos.

A escolha da resolução deve considerar escala territorial, finalidade da análise, importância operacional, precisão necessária e orçamento computacional.

Não deve depender da câmera.

A Unity apresenta o estado; o Core mantém as regras e cálculos independentes da engine.

### 16.2. Diretrizes de desempenho

- passos de simulação controlados e independentes de FPS;
- processamento em lote;
- agregação e detalhamento adequados;
- atualização eficiente de redes extensas;
- separação entre simulação, geografia e renderização;
- resultados determinísticos quando aplicável;
- medição independente do custo do Core e do custo visual.

### 16.3. Limites da conversão entre resoluções

A mudança entre resolução agregada, intermediária e individual não deve prometer reversibilidade sem perda.

Ao detalhar um estado agregado, o sistema pode precisar gerar uma distribuição coerente de agentes, viagens e fluxos.

Ao agregar um estado detalhado, parte das informações individuais pode deixar de estar disponível na representação agregada.

O requisito é preservar continuidade do estado, coerência dos indicadores e regras explícitas de geração, agregação e reconciliação.

A conversão pode perder detalhe; não pode criar contradições silenciosas.

Os mecanismos concretos ainda precisam ser projetados antes da implementação.

## 17. INTEGRAÇÃO COM OS DEMAIS SISTEMAS

A integração deve respeitar a propriedade dos dados e a responsabilidade de cada domínio.

| Sistema/domínio | Relação com Mobilidade |
|---|---|
| Engenharia Viária (transversal) | Fornece geometria, perfis físicos, conexões e restrições de viabilidade. |
| 01 — Ciclo de vida das construções | Fornece destinos, usos e alterações de atividade; consome acessibilidade quando necessário. |
| 02 — Gestão fundiária e parcelas | Fornece estrutura espacial e acessos das parcelas; consome efeitos de acessibilidade sem transferir propriedade ao Sistema 04. |
| 03 — Lot Layout e implantação | Informa acessos, usos e atividades implantadas; recebe restrições de acesso quando aplicáveis. |
| [05 — Obras e licenciamento](05-obras-e-licenciamento.md) | Publica obras, etapas e interdições; o Sistema 04 calcula desvios e efeitos operacionais. |
| [06 — Infraestrutura e serviços urbanos](06-infraestrutura-e-servicos-urbanos.md) | Informa interferências e condições de energia, drenagem e serviços. O Sistema 04 avalia seus efeitos na circulação. |
| 07 — Impacto de vizinhança | Consome fluxos, ruído, acessibilidade e alterações de circulação para calcular impactos locais. |
| 08 — Patrimônio e preservação | Pode impor restrições espaciais ou de intervenção que afetem projetos de mobilidade. |
| 09 — Propriedade e agentes urbanos | Fornece atividades e decisões de agentes; consome acessibilidade e custos de deslocamento. |
| 10 — Riscos, desastres e recuperação | Pode publicar bloqueios, riscos e emergências; a mobilidade calcula rotas alternativas e acesso de resposta. |
| 11 — Histórico e memória urbana | Recebe registros de mudanças relevantes e preserva histórico conforme contratos próprios. |
| 12 — Eventos e integração entre sistemas | Futuro mecanismo de publicação e consumo de eventos; não implica implementar agora um barramento completo. |
| 13 — Simulação multiescala | Define coordenação das resoluções e consistência entre escalas, quando desenvolvido. |
| Economia, sociedade e governança | Consomem indicadores e resultados para calcular suas próprias consequências e decisões. |

### 17.1. Contratos de integração

Como direção arquitetural, o Sistema 04 poderá expor:

**Estado:** condição operacional atual da rede, serviços, fluxos e restrições.

**Indicadores:** tempos, acessibilidade, desempenho, cobertura e impactos calculados.

**Eventos:** alteração de serviço, bloqueio, abertura de conexão, incidente ou mudança operacional.

**Consultas:** custo e tempo entre origens e destinos, acessibilidade a uma categoria de serviço, capacidade disponível ou efeito de uma restrição.

Esses contratos são uma direção conceitual.

Na Fase 3, mobilidade e economia podem trocar estado e indicadores por interfaces diretas de consulta no Core, sem depender do Sistema 12. Por exemplo, a economia pode consultar o tempo de viagem entre duas zonas. Os formatos e o versionamento ficam em aberto. A partir da Fase 3+, avaliar a necessidade de um barramento de eventos. O [Sistema 12](12-eventos-e-integracao-entre-sistemas.md) segue previsto para a Fase 5+.

Não criar interfaces ou eventos de código com base apenas nesta descrição.

## 18. PARÂMETROS REGIONAIS E US-FIRST

O Core não deve conter legislação, parâmetros de engenharia ou pressupostos operacionais exclusivos de um país como regras universais.

O pacote regional pode definir, quando aplicável:

- classes e perfis viários;
- limites e regras de circulação;
- modos disponíveis;
- padrões de sinalização e prioridade;
- parâmetros de transporte coletivo;
- regras de estacionamento;
- custos e tarifas;
- critérios de acessibilidade;
- interpretações regionais de indicadores;
- dados de referência e parâmetros de calibração.

Os dados devem distinguir, sempre que possível:

- observado/verificado;
- estimado;
- genérico;
- simplificação de gameplay;
- regra legal;
- parâmetro de simulação.

O Early Access é US-First e utiliza `packs/usa` como pacote regional ativo.

Isso não torna o Core exclusivamente americano.

Regras e valores do pacote USA não devem ser tratados como universais.

No planejamento de [futuras expansões](../futuras-expansoes/brasil/README.md), o Brazil Pack reutiliza o mesmo Sistema 04. Perfis viários, tarifas, padrões de sinalização e dados de calibração brasileiros serão fornecidos pelo próprio pacote, mantendo o Core genérico e o pacote USA independente. O conteúdo brasileiro fica fora do escopo ativo do Early Access.

## 19. EVOLUÇÃO POR FASES

As fases abaixo organizam dependências e intenção de produto.

Não autorizam antecipação de implementação nem substituem os critérios dos documentos fundamentais.

### Editor de precisão — Integridade do editor (APROVADO)

O Editor de precisão está aprovado e não deve ser reaberto por causa deste documento.

Seu escopo é:

- seleção;
- edição geométrica;
- snapping;
- prévias transacionais;
- confirmação;
- cancelamento;
- desfazer;
- integridade da rede.

Não inclui simulação de tráfego, demanda, transporte coletivo ou operação de mobilidade.

### Fase 2 — Infraestrutura e projeto viário

Foco na construção e representação física da infraestrutura, em coordenação com Engenharia Viária:

- perfis e hierarquia física;
- faixas, calçadas e infraestrutura cicloviária;
- conexões e geometria de cruzamentos;
- viabilidade física de movimentos e acessos;
- pontes, túneis e estruturas;
- ferramentas de criação e transformação da rede;
- elementos físicos de estacionamento conforme escopo da fase.

A existência de infraestrutura na Fase 2 não significa que a simulação de demanda e tráfego esteja pronta.

### Fase 3 — Mobilidade agregada

Primeira etapa de simulação operacional, sujeita a prototipagem e calibração:

- demanda agregada por zonas;
- fluxos por trecho ou célula;
- velocidades e capacidade operacional estimada;
- congestionamento e filas aproximadas;
- transporte coletivo simplificado, se validado;
- acessibilidade e tempos de viagem;
- indicadores fundamentais;
- integração inicial com orçamento, economia e políticas.

O recorte exato deverá ser definido por critérios de aceite e desempenho.

Não presumir que todos os modos e modelos avançados estarão completos nessa fase.

### Fase 3+ — Aprofundamento operacional

Possíveis evoluções:

- movimentos e interseções mais detalhados;
- controle semafórico;
- transporte coletivo mais completo;
- estacionamento operacional e ocupação;
- logística;
- incidentes, segurança e interrupções;
- indicadores ambientais;
- propagação de congestionamento mais refinada.

### Fase 4 — Estruturas subterrâneas e garagens

A Fase 4 contempla o domínio de construções subterrâneas e garagens conforme o planejamento estratégico.

O Sistema 04 integra essas estruturas à oferta e à operação de estacionamento, mas não antecipa sua construção nem assume sua modelagem física.

### Fase 5 — Mobilidade individual e comportamento

Possíveis evoluções:

- viagens associadas a famílias, trabalhadores e agentes;
- escolha modal e rotas individuais;
- padrões de deslocamento e horários;
- preferências e necessidades específicas;
- efeitos distributivos e acessibilidade individual;
- comportamento mais detalhado de passageiros e serviços.

Essas possibilidades dependem do escopo da Fase 5. O plano preserva o cálculo agregado e exclui a simulação contínua da rotina de cada pessoa e de cada veículo como agente de decisão.

## 20. ESTADO ATUAL CONHECIDO E LACUNAS

Inspeção estática de 12/12/2026, com base no código local de `e017898`. Esta seção descreve o que foi encontrado nessa revisão.

### 20.1. Base existente · Unity, 13/12/2026

O [traçado](../../Assets/Urbanworks/Domain/Alignment.cs) calcula eixo quadrático e bordas em planta. O [histórico](../../Assets/Urbanworks/Application/Sketchbook.cs) conserva estudos na sessão. O [cliente](../../Assets/Urbanworks/Client/SketchView.cs) lê perfis regionais e gera uma representação visual. Trata-se de leitura de código, sem validação em Play.

A implementação da rede física ainda precisa estabelecer IDs de nós, junções, frentes, acessos, seções e persistência. Os 17 perfis de referência não constituem uma rede operacional.

### 20.2. Capacidades ainda não identificadas como implementadas

Capacidades planejadas além do laboratório atual

- grafo operacional com permissões de movimento;
- modelo de demanda e distribuição de viagens;
- escolha modal e alocação de rotas;
- fluxo, densidade, filas e congestionamento;
- operação de linhas, frota, frequência e capacidade de transporte coletivo;
- redes operacionais dedicadas de pedestres e bicicletas;
- cálculo de acessibilidade/isócronas;
- modelo operacional de estacionamento;
- logística e indicadores ambientais.

A ausência desses elementos é compatível com o planejamento por fases.



### 20.3. Ângulo de cruzamento e viabilidade

O [ADR 0005](../decisoes/0005-validade-geometrica-e-viabilidade-viaria.md) separa integridade geométrica de viabilidade viária. A proteção provisória de 10° pertencia ao motor anterior. O laboratório atual não possui validador de cruzamentos. Em U05, demonstrar separação das bordas, fechamento do contorno, ausência de degeneração e extensão útil. Avaliar ângulos e velocidades de projeto pelos dados regionais. Uma recusa deve identificar qual avaliação falhou.

## 21. DECISÕES, DIREÇÕES TÉCNICAS E QUESTÕES EM ABERTO

Para evitar que propostas sejam tratadas como decisões, este documento utiliza três categorias:

- **Diretriz de domínio:** princípio de responsabilidade e comportamento que orienta o sistema.
- **Direção técnica:** abordagem sugerida para prototipagem, ainda sujeita a validação.
- **Questão em aberto:** decisão que exige pesquisa, teste, calibração ou ADR.

### 21.1. Diretrizes de domínio consolidadas

- Mobilidade não se limita a automóveis.
- Infraestrutura física e operação são camadas distintas.
- Conectividade geométrica não implica movimento permitido.
- Oferta de transporte e demanda são conceitos distintos.
- Demanda não atendida não desaparece.
- O Sistema 04 publica resultados e não escreve diretamente em domínios econômicos, sociais ou políticos.
- Simulação não depende da câmera.
- O Core não deve conter regras regionais específicas como universais.
- O Editor de precisão está aprovado e fora do escopo de simulação de mobilidade.

### 21.2. Direções técnicas para prototipagem

As seguintes abordagens aparecem no estudo anterior e permanecem como referências de trabalho, não decisões finais de implementação:

- modelo agregado/macroscópico como primeira abordagem;
- CTM como referência para fluxo e propagação de filas;
- modelo gravitacional para distribuição de viagens;
- Logit para escolha modal;
- transporte coletivo agregado por linha e capacidade;
- isócronas para acessibilidade;
- contratos conceituais de estado, indicador, evento e consulta.

A escolha de algoritmo, parâmetros, coeficientes, discretização e garantias de desempenho exige protótipo e avaliação.

Um ADR deverá registrar decisões técnicas fechadas quando houver evidência suficiente.

### 21.3. Questões em aberto

1. Qual será a discretização de células do CTM e como será calibrada para redes de diferentes tamanhos?
2. Como modelar e estabilizar a realimentação entre escolha de rota, congestionamento e redistribuição de demanda?
3. Quais parâmetros do modelo gravitacional e do Logit serão usados, e quais dados ou aproximações os alimentarão?
4. Qual é o recorte mínimo de transporte coletivo aceitável para a primeira versão da Fase 3?
5. Como representar demanda não atendida sem criar contabilidade duplicada ou perda de viagens?
6. Como calcular acessibilidade multimodal e isócronas com transferências, espera e barreiras?
7. Como representar a continuidade e as restrições das redes de pedestres e bicicletas?
8. Como separar capacidade de referência, capacidade teórica e capacidade operacional observada ou simulada?
9. Quais interpretações regionais de nível de serviço, conforto e segurança serão oferecidas além dos indicadores fundamentais?
10. Quais parâmetros geométricos pertencem à Engenharia Viária, quais ao pacote regional e quais à operação do Sistema 04?
11. ~~Como compatibilizar o limite geométrico de 10° em `NetworkRules` com eventuais critérios de viabilidade regionais?~~ Decidida pelo ADR 0005 (seção 20.3).
12. Como representar estacionamento de superfície antes da implementação de garagens e estruturas subterrâneas?
13. Como o sistema tratará viagens que começam ou terminam fora da área detalhada?
14. Como representar integração entre municípios, serviços regionais e redes externas sem exigir simulação detalhada de todo o entorno?
15. Quais contratos de integração serão necessários antes do Sistema 12 e como serão versionados?
16. Como agregar e detalhar estados sem prometer reversibilidade sem perda de informação?
17. Quais metas de precisão, determinismo e desempenho serão exigidas para redes urbanas grandes?
18. Quais dados regionais verificáveis estarão disponíveis no pacote USA e como serão diferenciados de estimativas e simplificações?

Essas questões não precisam ser resolvidas neste documento.

Devem ser tratadas no momento em que se tornarem dependências reais da implementação.

## 22. PRINCÍPIOS QUE NÃO PODEM SER VIOLADOS

1. Mobilidade não é apenas trânsito de automóveis.
2. Infraestrutura física não é o mesmo que operação.
3. Conectividade geométrica não significa que todo movimento seja permitido.
4. Segmento físico, célula computacional e interseção são conceitos distintos.
5. A existência de uma linha não significa que exista serviço adequado.
6. Demanda excedente não desaparece silenciosamente.
7. O Sistema 04 não altera diretamente preços, salários, saúde ou aprovação política.
8. Parâmetros regionais não devem ser tratados como universais.
9. Resultados canônicos da simulação não dependem da câmera ou da renderização.
10. Menor detalhe visual não pode alterar o estado simulado.
11. Conversão entre resoluções não deve prometer reversibilidade sem perda de detalhe.
12. O Core permanece independente da Unity.
13. Engenharia Viária permanece transversal; o Sistema 04 é o domínio operacional de mobilidade.
14. O Editor de precisão aprovado não será reaberto nem ampliado por este documento.
15. Documentar uma capacidade futura não autoriza antecipar sua implementação.

## 23. SÍNTESE

O Sistema 04 transforma a infraestrutura física em uma rede de possibilidades reais de deslocamento.

Ele considera a oferta, as regras, a demanda e as escolhas, calcula o desempenho e revela como a mobilidade conecta — ou separa — as partes da cidade.

**Princípio final:**

> No Urbanworks, mobilidade não é fazer veículos circularem pelo mapa. É simular como pessoas e mercadorias alcançam destinos, quais alternativas possuem, quem fica bem atendido, quem enfrenta barreiras e como as decisões de infraestrutura e governo transformam essas condições.
