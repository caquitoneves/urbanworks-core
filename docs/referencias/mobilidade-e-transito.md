# Urbanworks — Sistema de Mobilidade e Trânsito

> **Estudo e referência complementar.** O [documento mestre do Sistema 04 — Mobilidade e Transporte](../sistemas/04-mobilidade-e-transporte.md)
> é a fonte principal de produto e arquitetura deste domínio. Consulte nele e nos [ADRs aplicáveis](../decisoes/README.md)
> as decisões consolidadas. As recomendações e os modelos estudados aqui dependem de validação e aprovação próprias.

**Escopo:** geometria viária, infraestrutura, circulação, transporte, demanda, tráfego e mobilidade urbana.

**Princípio central:** a mobilidade é resultado da interação entre a estrutura física da cidade, as necessidades de
deslocamento, os meios de transporte, a distribuição das atividades urbanas e as decisões de governo.

> O editor de precisão foi aprovado. O estudo apoia o planejamento das fases seguintes no [catálogo de sistemas](../sistemas/00-visao-geral.md).

## 1. Visão do sistema

O sistema de mobilidade deve representar como pessoas e mercadorias se deslocam pela cidade, como usam a
infraestrutura disponível e como suas escolhas afetam o funcionamento urbano. Não será apenas um sistema de carros
circulando pelas ruas. Deverá considerar:
- rede viária e sua geometria;
- hierarquia e características das vias;
- cruzamentos e conexões;
- capacidade e desempenho da infraestrutura;
- automóveis particulares;
- transporte coletivo;
- ônibus e veículos de serviço;
- caminhões e transporte de mercadorias;
- pedestres;
- bicicletas e micromobilidade;
- estacionamentos;
- acessibilidade;
- demanda por deslocamentos;
- origem e destino das viagens;
- congestionamentos e filas;
- acidentes e interrupções;
- obras e interdições;
- políticas públicas de mobilidade;
- impactos econômicos, sociais, ambientais e políticos.

A cidade deverá funcionar como uma rede interdependente. Uma alteração em uma rua pode modificar os caminhos
disponíveis, o acesso aos serviços, a atividade econômica e a qualidade de vida de diferentes regiões.

## 2. Princípios fundamentais

### 2.1 A cidade não existe para os automóveis

O sistema não deverá assumir que o automóvel particular é o meio de transporte padrão. As pessoas poderão usar
diferentes modalidades conforme disponibilidade, custo, distância, acessibilidade, tempo e preferências. Uma cidade
pode apresentar:
- dependência elevada de automóveis;
- forte utilização de transporte público;
- deslocamentos predominantemente a pé;
- infraestrutura cicloviária relevante;
- combinação de diferentes modalidades.

Essas características deverão emergir da estrutura urbana, da infraestrutura e das decisões de planejamento.

### 2.2 Geometria e circulação são sistemas relacionados, mas distintos

Uma rua pode estar geometricamente conectada e ainda apresentar problemas de circulação. O sistema deverá distinguir:
1. **Integridade geométrica:** a infraestrutura está corretamente construída e conectada?
2. **Qualidade geométrica:** a configuração espacial é adequada?
3. **Viabilidade viária:** os veículos e modalidades previstos conseguem utilizar a infraestrutura?
4. **Desempenho operacional:** a infraestrutura consegue atender à demanda?
5. **Qualidade da mobilidade:** as pessoas conseguem chegar aos destinos com condições adequadas?

Uma conexão topologicamente válida não significa necessariamente uma conexão operacionalmente eficiente.

### 2.3 A infraestrutura possui ciclo de vida

Ruas, pontes, túneis, calçadas, ciclovias, estações e terminais são estruturas que podem:
- ser construídas;
- entrar em operação;
- envelhecer;
- sofrer manutenção;
- ser reformadas;
- ser ampliadas;
- ser interditadas;
- ser parcialmente demolidas;
- ser reconstruídas;
- ser substituídas.

O sistema deverá preservar a identidade e o histórico das infraestruturas, registrando suas transformações.

### 2.4 Mobilidade gera consequências urbanas

O trânsito não deve existir isoladamente. Alterações na mobilidade podem modificar:
- acessibilidade aos empregos;
- acesso a hospitais, escolas e serviços;
- valor e atratividade das regiões;
- distribuição de atividades econômicas;
- desenvolvimento imobiliário;
- poluição atmosférica e sonora;
- emissões;
- desigualdade territorial;
- aprovação popular;
- legitimidade e apoio político.

## 3. Modelo da rede de mobilidade

### 3.1 Estrutura da rede

A rede deverá representar elementos físicos e suas relações. Conceitos principais:
- **Nós:**
  - interseções;
  - extremidades;
  - entradas e saídas;
  - acessos a estruturas;
  - pontos de transferência entre modalidades.
- **Segmentos:**
  - trechos de ruas e de avenidas;
  - rampas;
  - túneis;
  - pontes;
  - segmentos cicloviários;
  - caminhos de pedestres.
- **Conexões:**
  - ligações entre segmentos;
  - movimentos possíveis entre vias;
  - restrições de conversão;
  - conexões entre modalidades.
- **Áreas e instalações:**
  - estacionamentos;
  - terminais;
  - estações;
  - garagens;
  - centros logísticos;
  - pontos de embarque e desembarque.

A rede não deverá ser apenas uma representação visual de linhas: precisa ter semântica suficiente para permitir
análises de circulação.

**Segmento viário, célula de tráfego e interseção são coisas distintas:**
- **Segmento viário:** trecho físico entre interseções. É a unidade da rede (o que o jogador desenha).
- **Célula de tráfego:** unidade computacional de fluxo e densidade. Um segmento longo pode ter várias células; um
  curto pode ser uma só. A discretização é adaptativa ao comprimento e à velocidade do segmento.
- **Interseção:** elemento que controla a transferência de fluxo entre segmentos. Tem movimentos permitidos,
  prioridade e capacidade.

**Spillback:** quando a fila de um segmento ocupa toda a extensão, ela bloqueia a interseção anterior. O modelo
precisa representar esse efeito (a fila "anda para trás" e afeta os segmentos a montante).

### 3.2 Identidade das ruas

Uma rua é uma entidade de infraestrutura com identidade própria. Deslocamento, extensão, reajuste, divisão, remoção e
reconstrução são operações distintas. O sistema não poderá:
- deformar ruas vizinhas silenciosamente;
- romper conexões sem validação;
- criar interseções visualmente conectadas, mas topologicamente desconectadas;
- alterar trechos não selecionados sem autorização;
- confundir a edição geométrica com a transformação da infraestrutura.

### 3.3 Geometria viária

A geometria deverá considerar:
- alinhamento horizontal;
- curvas e transições;
- raios de curvatura;
- tangentes;
- inclinação longitudinal;
- inclinação transversal, quando aplicável;
- largura das vias;
- quantidade e organização das faixas;
- calçadas;
- ciclovias;
- canteiros;
- áreas de conversão;
- geometria dos cruzamentos;
- acessos e afastamentos.

Os critérios deverão ser parametrizados conforme o perfil viário, a região e a finalidade da infraestrutura. Não
deverá existir um único valor universal de ângulo, raio ou largura aplicado indiscriminadamente a todas as vias.

## 4. Hierarquia viária e perfis

O sistema deverá permitir diferentes classes de infraestrutura. Exemplos conceituais:
- ruas locais e residenciais;
- vias coletoras;
- vias arteriais;
- avenidas;
- vias expressas;
- rodovias;
- vias de acesso restrito;
- vias de serviço;
- vias industriais e logísticas.

Cada perfil poderá definir parâmetros como:
- velocidade de projeto;
- largura;
- quantidade de faixas;
- sentido de circulação;
- acesso permitido;
- tipos de veículos autorizados;
- infraestrutura para pedestres;
- infraestrutura cicloviária;
- parâmetros de curva;
- requisitos de interseção;
- capacidade de referência;
- regras de estacionamento e parada.

A hierarquia deverá influenciar a circulação e o planejamento urbano. Uma rua residencial não deve funcionar como uma
avenida simplesmente porque recebe grande quantidade de veículos.

## 5. Cruzamentos e movimentos

Cruzamentos serão elementos próprios do sistema de mobilidade, não apenas pontos onde linhas se encontram. O sistema
deverá reconhecer:
- cruzamentos de três e de quatro braços;
- interseções oblíquas;
- rotatórias;
- interseções canalizadas;
- entroncamentos;
- acessos e saídas;
- interseções em níveis diferentes;
- conexões com pontes e túneis.

Cada interseção deverá ter os movimentos possíveis entre suas aproximações. Esses movimentos poderão apresentar:
- conversões permitidas ou proibidas;
- prioridade;
- controle semafórico;
- conflitos entre movimentos;
- restrições por tipo de veículo;
- restrições por horário.

A geometria deverá ser avaliada considerando a possibilidade física de realizar as conversões. Uma interseção pode ser
visualmente organizada, mas operacionalmente inadequada.

## 6. Modalidades de transporte

**6.1 Automóveis e motocicletas:**
- deslocamentos particulares;
- velocidades;
- rotas;
- filas;
- estacionamento;
- acesso aos destinos;
- custos de deslocamento;
- restrições viárias.

**6.2 Transporte coletivo:** um sistema próprio, integrado à rede viária e à demanda de passageiros.
- **Modalidades futuras:** ônibus, BRT, VLT, bonde, metrô, trem urbano e trem regional.
- **Elementos:** linhas, itinerários, paradas, estações, terminais, frequência, frota, capacidade, intervalos,
  integrações, transferências, tempo de espera, lotação e cobertura territorial.

A existência de uma linha no mapa não significa que ela esteja atendendo adequadamente a população; o sistema deverá
avaliar a cobertura e a qualidade do serviço.

| Elemento | O que representa |
|---|---|
| Frequência | Quantos veículos passam por período |
| Capacidade | Quantos passageiros podem ser transportados |
| Ocupação | Quantos passageiros usam a linha |
| Intervalo | Tempo entre veículos |
| Velocidade operacional | Desempenho ao longo do itinerário |
| Espera | Tempo que os passageiros aguardam |
| Cobertura | Regiões atendidas |
| Transferência | Conexões entre linhas e modalidades |

**Regra fundamental:** a demanda que excede a capacidade não desaparece. Ela resulta em **espera adicional**,
**passageiros não atendidos** ou **procura por alternativas**, conforme o modelo adotado.

**6.3 Pedestres:** uma rede própria. Considerar:
- calçadas;
- travessias e faixas de pedestres;
- passarelas;
- passagens subterrâneas;
- acessibilidade;
- inclinações;
- barreiras físicas;
- distância caminhável;
- conectividade entre quadras;
- segurança e conforto.

O acesso a um destino não deve ser considerado garantido só porque existe uma rua próxima.

**6.4 Bicicletas e micromobilidade:**
- ciclovias, ciclofaixas e ciclorrotas;
- bicicletas compartilhadas;
- estacionamentos para bicicletas;
- conexões com transporte público;
- inclinações;
- segurança;
- continuidade da rede.

**6.5 Transporte de mercadorias:**
- caminhões;
- centros de distribuição;
- áreas industriais;
- armazéns;
- acessos de carga;
- restrições de circulação;
- janelas de entrega;
- carga e descarga;
- rotas de veículos pesados.

**6.6 Serviços e emergência:**
- ambulâncias;
- bombeiros;
- polícia;
- limpeza urbana;
- coleta de resíduos;
- manutenção;
- serviços públicos.

Avaliar acessibilidade e tempo de resposta, respeitando as capacidades e limitações da infraestrutura.

## 7. Demanda e geração de viagens

A demanda por deslocamentos deverá surgir da atividade urbana.

**Possíveis geradores:**
- residências;
- empregos;
- comércio;
- indústria;
- escolas e universidades;
- hospitais;
- equipamentos públicos;
- áreas de lazer;
- terminais e estações.

**O modelo de demanda é organizado em quatro etapas:**
1. **Geração:** quantas viagens cada zona produz e atrai, com base na atividade urbana (residências, empregos,
   comércio, serviços).
2. **Distribuição:** para onde as pessoas vão. Modelo gravitacional (atratividade dos destinos vs. distância).
3. **Escolha modal:** carro, ônibus, bicicleta, a pé. Modelo Logit, com custo generalizado.
4. **Alocação:** qual rota cada pessoa escolhe na rede. Modelo de equilíbrio: a rota mais rápida dado o
   congestionamento, que é consequência das escolhas de todos.

**Custo generalizado (o que entra no Logit):**
- tempo de viagem;
- tempo de espera;
- tempo de caminhada;
- transferências;
- tarifa;
- combustível;
- estacionamento;
- conforto;
- confiabilidade.

**Regra:** a escolha modal não pode ser calculada independentemente da oferta. O modelo só escolhe ônibus se houver
linha que atenda à origem e ao destino.

Na primeira versão, a demanda poderá ser agregada por zonas e categorias de atividade. Em fases posteriores, poderá
evoluir para viagens associadas a famílias, residentes e agentes econômicos individuais.

## 8. Escolha de rotas e comportamento

Os usuários da rede não usarão necessariamente o caminho mais curto. A escolha poderá considerar:
- tempo estimado;
- distância;
- custo;
- congestionamento;
- conforto;
- segurança;
- número de transferências;
- disponibilidade de estacionamento;
- acessibilidade;
- preferências individuais.

A demanda deverá se redistribuir quando as condições da rede mudarem. Exemplos:
- uma avenida congestionada leva parte do tráfego para vias alternativas;
- uma nova linha de ônibus atrai passageiros;
- uma interdição modifica as rotas;
- um estacionamento mais caro altera a escolha modal;
- uma nova ponte modifica a acessibilidade de uma região.

A escolha de rota e a escolha modal deverão ser relacionadas, mas não confundidas.

## 9. Tráfego e desempenho operacional

Representar:
- volume de veículos;
- capacidade;
- velocidade operacional;
- densidade;
- filas;
- congestionamento;
- tempo de viagem;
- atrasos;
- fluxo nas interseções;
- gargalos;
- distribuição espacial do tráfego.

A capacidade não deverá ser um atributo isolado e fixo da rua: dependerá de geometria, faixas, interseções, controle,
composição dos veículos e condições operacionais. O congestionamento deverá produzir consequências na rede e nos
deslocamentos. Não basta mudar a cor da rua para vermelho: o desempenho deverá afetar os tempos de viagem e as rotas.

## 10. Sinais, controle e operação

Contemplar progressivamente:
- semáforos, com ciclos, fases e tempos de espera;
- prioridade de passagem;
- sinalização;
- limites de velocidade;
- restrições de circulação;
- mão única;
- faixas exclusivas;
- controle de acesso;
- pedágios;
- zonas de baixa emissão.

As regras de operação deverão ser independentes da geometria física, mas conectadas a ela.

## 11. Estacionamento e acesso

Estacionamento faz parte da mobilidade e influencia o comportamento de deslocamento. Considerar:
- estacionamento na rua;
- estacionamentos privados e públicos;
- garagens;
- vagas acessíveis;
- estacionamento de bicicletas;
- áreas de carga e descarga;
- tarifação;
- limites de permanência;
- ocupação;
- rotatividade.

A disponibilidade de estacionamento poderá influenciar a escolha modal, a circulação e a atividade econômica.

## 12. Obras, interdições e transformações

A infraestrutura deverá continuar funcionando, quando possível, durante intervenções. Reconhecer:
- obras;
- interdições totais e parciais;
- desvios;
- alterações temporárias de sentido;
- manutenção;
- acidentes;
- eventos;
- reconstruções;
- demolições.

Uma intervenção poderá reduzir temporariamente a capacidade de uma região e provocar redistribuição do tráfego. O
sistema deverá distinguir a condição permanente da infraestrutura de suas condições operacionais temporárias.

## 13. Acidentes, segurança e riscos

A segurança viária deverá ser uma dimensão própria. Possíveis fatores:
- velocidade;
- geometria;
- visibilidade;
- volume de tráfego;
- conflitos entre movimentos;
- travessias;
- infraestrutura para bicicletas;
- condições de iluminação;
- condições da via.

O sistema poderá representar ocorrências, riscos e consequências, sem reduzir segurança a um único indicador
artificial.

## 14. Impactos ambientais

Considerar:
- emissões;
- poluição atmosférica;
- ruído;
- consumo energético;
- ocupação territorial;
- fragmentação urbana;
- temperatura e exposição, quando houver dados adequados;
- impactos de veículos pesados.

Os resultados deverão depender dos padrões reais de circulação simulados, não apenas da quantidade de ruas
construídas.

## 15. Integração com a economia e a sociedade

**Economia:**
- custos de transporte;
- acesso ao emprego;
- logística;
- produtividade;
- atividade comercial;
- investimentos em infraestrutura;
- despesas operacionais.

**Sociedade:**
- acessibilidade;
- tempo de deslocamento;
- desigualdade territorial;
- cobertura de transporte;
- acesso a serviços;
- qualidade de vida.

**Uso do solo:**
- densidade;
- localização de atividades;
- desenvolvimento imobiliário;
- acessibilidade das parcelas;
- pressão por novos empreendimentos.

A mobilidade deverá influenciar o desenvolvimento urbano e também ser influenciada por ele.

**Separação de responsabilidades:** a mobilidade **não altera** preços de imóveis, salários nem demanda por construções
diretamente. Ela publica informações:
- **Estado:** como está a rede agora (fluxo, velocidade, ocupação).
- **Indicador:** resultado calculado (acessibilidade, nível de serviço, tempo de viagem).
- **Evento:** algo mudou (uma linha de ônibus foi criada, um cruzamento foi bloqueado).
- **Consulta:** outro sistema pergunta (a economia pergunta "qual a acessibilidade deste distrito?").

A economia e o uso do solo **consomem** essas informações e recalculam seus próprios indicadores. A mobilidade não
escreve no sistema econômico.

## 16. Políticas públicas e governança

O jogador poderá estabelecer políticas de mobilidade, por exemplo:
- prioridade ao transporte coletivo;
- expansão de ciclovias;
- ampliação de calçadas;
- restrição de veículos pesados;
- tarifação de estacionamento;
- pedágios urbanos;
- zonas de baixa emissão;
- investimentos em transporte público;
- alteração de limites de velocidade;
- reorganização da hierarquia viária.

Essas políticas terão custos, efeitos, grupos beneficiados e grupos prejudicados. Políticas estruturais poderão exigir
aprovação política conforme as regras institucionais da cidade. O sistema de mobilidade não aprova políticas por conta
própria: calcula e fornece seus efeitos aos sistemas de governança e simulação.

## 17. Visualização e ferramentas de análise

**Camadas possíveis:**
- hierarquia viária;
- volume de tráfego;
- velocidade;
- congestionamento;
- fluxo por modalidade;
- transporte coletivo;
- cobertura de estações;
- acessibilidade;
- origem e destino;
- acidentes;
- emissões;
- obras e interdições;
- gargalos;
- tempo de viagem.

**Ferramentas futuras:**
- selecionar uma rua e analisar seu desempenho;
- identificar os principais gargalos;
- comparar cenários;
- investigar a acessibilidade de um bairro;
- avaliar o impacto de uma nova infraestrutura;
- comparar antes e depois de uma política.

As visualizações deverão explicar os indicadores e suas limitações.

**Indicadores calculados pelo Core:**
- velocidade média;
- atraso (tempo real vs. tempo livre);
- densidade (veículos/km);
- volume/capacidade;
- tempo de viagem;
- acessibilidade (isócronas).

**Indicadores interpretados pelo perfil regional:**
- LOS A–F (uma interpretação entre outras, definida pelo perfil viário);
- nível de conforto (lotação do transporte público);
- nível de segurança (acidentes por volume).

**Regra:** o Core calcula os indicadores fundamentais; o perfil regional define como interpretá-los. LOS A–F é uma
das interpretações possíveis, não a única.

## 18. Arquitetura de simulação

Não se exigirá simulação individual de cada veículo para toda a cidade desde a primeira versão. A arquitetura poderá
combinar níveis:
- **Agregado:** fluxos por segmento, demanda por zona, velocidades médias, filas aproximadas, desempenho por
  modalidade.
- **Intermediário:** grupos de veículos, linhas e serviços de transporte, movimentos nas interseções, filas e
  operações específicas.
- **Individual:** veículos, rotas individuais, agentes e passageiros, comportamentos específicos.

A escolha do nível considera escala urbana, desempenho, precisão necessária e finalidade da análise. A simulação
mantém separados:
- o estado físico da infraestrutura;
- o estado operacional;
- a demanda;
- os fluxos;
- os agentes;
- os resultados e indicadores.

O Core permanece independente da Unity. A apresentação poderá usar instâncias e animações para representar fluxos sem
que cada elemento gráfico seja uma entidade de simulação individual.

## 19. Escala, desempenho e consistência

Projetado para cidades grandes sem depender de uma entidade completa por veículo em todas as situações:
- passos de tempo controlados;
- independência da taxa de quadros;
- atualização espacial e temporal eficiente;
- processamento em lote;
- estruturas de dados adequadas a grandes redes;
- agregação adaptativa;
- detalhamento sob demanda;
- separação entre simulação e representação visual;
- resultados determinísticos quando aplicável.

A redução de detalhes visuais não altera os resultados canônicos da simulação, e a movimentação da câmera não modifica
o trânsito simulado ([ADR 0003](../decisoes/0003-desempenho-e-escalabilidade.md)).

## 20. Evolução por fases

- **Editor de precisão — integridade do editor:**
  - geometria válida;
  - topologia consistente;
  - conexões corretas;
  - seleção e edição;
  - guias geométricas e encaixe;
  - validação de alterações;
  - proteção contra corrupção da rede.

  Sem simulação de tráfego.
- **Fase 2 — infraestrutura e projeto viário:**
  - perfis viários e hierarquia;
  - características físicas, faixas e dimensões;
  - calçadas;
  - ciclovias;
  - cruzamentos e geometria de conversões;
  - estacionamentos;
  - pontes e túneis;
  - ferramentas de criação e transformação da rede.
- **Fase 3 — mobilidade agregada:**
  - demanda agregada;
  - fluxos por segmento;
  - velocidades;
  - capacidade;
  - congestionamento;
  - filas aproximadas;
  - transporte coletivo simplificado;
  - acessibilidade;
  - custos e indicadores;
  - integração com economia, orçamento e políticas.

  A abrangência exata da primeira versão será definida após a calibração dos modelos.
- **Fase 3+ — aprofundamento operacional:**
  - interseções detalhadas;
  - controle semafórico;
  - transporte coletivo mais completo;
  - estacionamento e ocupação;
  - logística;
  - acidentes e interrupções;
  - análises ambientais.
- **Fase 5 — mobilidade individual e comportamento social:**
  - viagens individuais;
  - famílias e trabalhadores;
  - escolha modal individual;
  - rotas pessoais;
  - padrões de deslocamento;
  - necessidades específicas;
  - comportamento e preferências;
  - efeitos distributivos detalhados.

A divisão é provisória e poderá ser revisada conforme resultados de implementação e desempenho.

**Sobre os limites geométricos de viabilidade de trânsito:** ângulo mínimo de interseção, raio mínimo de curva,
espaçamento entre cruzamentos e perpendicularidade **não são valores universais**. Eles vêm do `RoadProfile` do pacote
regional. O editor de precisão valida a **integridade geométrica e topológica** (polígono válido, sem autointerseção, sem
sobreposição de lote, sem rua sobre lote, sem pistas sobrepostas). A **viabilidade viária** (ângulo, raio,
espaçamento) é Fase 2, calibrada por perfil.

## 21. Princípios de design e experiência

O jogador deverá compreender não apenas que existe um problema, mas por que ele acontece. O sistema deverá:
- identificar problemas;
- explicar suas causas;
- apontar as regiões afetadas;
- apresentar alternativas;
- estimar consequências;
- permitir comparar soluções;
- mostrar limitações e incertezas.

Não existe uma única solução automática para todos os problemas. Construir mais ruas não será sempre a melhor
resposta: expandir uma via pode aumentar sua capacidade, mas também atrair mais tráfego e alterar o desenvolvimento
urbano. Melhorar o transporte público pode reduzir a dependência do automóvel, mas exige investimento, operação e
cobertura adequados. O jogador administra escolhas e consequências, não apenas persegue indicadores máximos.

## 22. Decisões e questões em aberto

As 15 questões originais foram respondidas por direções técnicas (12/12/2026). São **direções**, não decisões
fechadas: viram decisão no ADR da Fase 3, depois de prototipagem e calibração.

**Decisões aprovadas (direção técnica):**
- Modelo macroscópico agregado.
- CTM como referência (com célula ≠ segmento, spillback).
- Modelo gravitacional para distribuição.
- Logit para escolha modal.
- Transporte público agregado por linha, com capacidade real.
- Isócronas para acessibilidade.
- Core sem dependência da câmera.
- Integração por contratos (estado, indicador, evento, consulta).

**Pendentes (exigem pesquisa, calibração ou prototipagem):**
- Limites geométricos (ângulo, raio, espaçamento): calibrados por perfil regional, não universais.
- LOS A–F: decidir se é o único indicador interpretado ou uma das interpretações.
- Parâmetros regionais definitivos: dependem do `packs/usa` e de futuros pacotes. A revisão os organiza em três grupos
  (características regionais, características viárias, parâmetros de calibração), distinguindo dado observado,
  estimado e genérico.
- Detalhamento do transporte público na Fase 3.
- Modelo de propagação de congestionamento (calibração do CTM).
- Equilíbrio entre precisão e desempenho em cidades grandes.

## Princípio final

O Urbanworks não simula ruas isoladas nem veículos isolados. Simula um sistema de mobilidade inserido em uma cidade
viva. A infraestrutura determina possibilidades; a população gera necessidades; os agentes escolhem como se deslocar;
o sistema calcula as consequências; e o governo decide como transformar a mobilidade da cidade.
