# URBANWORKS — SISTEMA 07: IMPACTO DE VIZINHANÇA

> **Base Unity.** Este documento define o domínio e mantém seu status de aprovação. Consulte o [plano operacional](../plano-operacional-de-desenvolvimento.md) para verificar o que existe em código. Nomes de tipos e operações aqui descrevem o modelo pretendido.

**Caminho:** `docs/sistemas/07-impacto-de-vizinhanca.md`\
**Sistema:** 07 — Impacto de Vizinhança\
**Status:** Documento mestre — visão de produto e arquitetura do domínio.\
**Escopo:** Avaliação de impactos territoriais, urbanos, ambientais, sociais e operacionais sobre áreas e populações afetadas.\
**Natureza:** Diretriz de produto e arquitetura de longo prazo; não autoriza implementação antecipada.\
**Pacote regional ativo no Early Access:** USA.

---

# 1. IDENTIDADE E PROPÓSITO

O Sistema 07 — Impacto de Vizinhança — representa como construções, atividades, intervenções, políticas e transformações territoriais afetam o entorno.

Uma cidade não é formada por objetos isolados.

Um empreendimento pode funcionar perfeitamente dentro de seu próprio lote e, ainda assim, produzir consequências relevantes para as ruas, os moradores, os serviços, o ambiente e as atividades existentes ao redor.

Exemplos:

- Um edifício residencial aumenta a população e a demanda por serviços.
- Um centro comercial atrai viagens, veículos, entregas e visitantes.
- Uma indústria pode gerar ruído, emissões, tráfego pesado e consumo de infraestrutura.
- Um hospital melhora o acesso à saúde, mas também concentra circulação e demanda por estacionamento.
- Uma construção alta pode alterar insolação, ventilação, paisagem e privacidade.
- Um novo empreendimento pode valorizar determinadas áreas e pressionar moradores e atividades existentes.
- Uma obra pública pode produzir transtornos temporários e benefícios permanentes.
- Vários empreendimentos pequenos podem, em conjunto, ultrapassar a capacidade do entorno.

O sistema deve permitir que o jogador compreenda:

- O que está mudando.
- Qual área pode ser afetada.
- Quais pessoas, atividades e infraestruturas estão expostas.
- Quais efeitos são positivos, negativos ou ambíguos.
- Qual é a intensidade, duração e abrangência dos efeitos.
- Quais impactos já existem e quais são novos.
- Quais efeitos se acumulam com outras transformações.
- Quais medidas podem evitar, reduzir ou compensar os impactos.
- Se as medidas adotadas realmente funcionaram.

**Princípio central:**

> Uma intervenção não deve ser avaliada apenas pelo que acontece dentro de seus limites. O Urbanworks deve considerar também o que ela provoca no território ao redor, quem recebe seus benefícios, quem suporta seus custos e como esses efeitos se acumulam ao longo do tempo.

# 2. OBJETIVOS DO SISTEMA

O Sistema 07 deverá:

1. Identificar os impactos de empreendimentos, atividades e intervenções sobre o entorno.
2. Representar áreas de influência e receptores potencialmente afetados.
3. Avaliar impactos diretos, indiretos, cumulativos e induzidos.
4. Considerar efeitos temporários, permanentes e de longo prazo.
5. Integrar informações de mobilidade, infraestrutura, construções, uso do solo e ambiente.
6. Identificar incompatibilidades e conflitos entre atividades.
7. Avaliar efeitos sobre qualidade ambiental, urbana e social.
8. Representar a distribuição territorial dos benefícios e prejuízos.
9. Permitir comparação entre cenários e alternativas de projeto.
10. Apoiar processos de licenciamento e decisões públicas sem substituir a autoridade responsável.
11. Permitir medidas de prevenção, mitigação, recuperação e compensação.
12. Monitorar os efeitos após a implantação.
13. Preservar histórico de avaliações, decisões, condicionantes e resultados.
14. Permitir que o jogador compreenda consequências que não são imediatamente visíveis no mapa.

# 3. ESCOPO E FRONTEIRAS

## 3.1. O que pertence ao Sistema 07

- Avaliação de impactos sobre o entorno.
- Identificação de áreas de influência.
- Identificação de receptores e grupos afetados.
- Avaliação de impactos diretos e indiretos.
- Avaliação de impactos cumulativos e induzidos.
- Análise de compatibilidade entre atividades.
- Avaliação de efeitos sobre mobilidade e acessibilidade.
- Avaliação de pressão sobre infraestrutura e serviços.
- Avaliação de efeitos ambientais locais.
- Avaliação de efeitos sobre forma urbana e espaço público.
- Avaliação de efeitos sociais e econômicos territoriais.
- Análise de distribuição de benefícios e prejuízos.
- Comparação de alternativas de implantação e operação.
- Identificação e acompanhamento de medidas mitigadoras.
- Monitoramento de impactos após a implantação.
- Indicadores e ferramentas de investigação territorial.

## 3.2. O que não pertence diretamente ao Sistema 07

| Tema | Sistema ou domínio responsável |
|---|---|
| Geometria e implantação do lote | Sistemas 02 e 03 |
| Ciclo de vida da construção | Sistema 01 |
| Licenciamento e autorização de obras | Sistema 05 |
| Execução física de obras | Sistema 05 e sistemas proprietários da infraestrutura |
| Operação de trânsito e transporte | Sistema 04 |
| Capacidade, falhas e operação de redes urbanas | Sistema 06 |
| Proteção e preservação patrimonial | Sistema 08 |
| Propriedade e agentes urbanos | Sistema 09 |
| Riscos, desastres e recuperação | Sistema 10 |
| Histórico e memória urbana | Sistema 11 |
| Integração e eventos entre domínios | Sistema 12 |
| Coordenação de escalas da simulação | Sistema 13 |

O Sistema 07 interpreta informações produzidas por outros sistemas e calcula consequências dentro de seu próprio domínio.

Não deve reconstruir os modelos de trânsito, infraestrutura, construção ou economia para realizar suas avaliações.

## 3.3. Avaliação não é licenciamento

O Sistema 07 pode fornecer resultados para um processo de licenciamento, mas não é a autoridade que aprova ou rejeita uma obra.

O Sistema 05 administra o processo de licenciamento e execução.

O Sistema 07 fornece evidências, indicadores, impactos previstos e resultados de monitoramento.

Uma avaliação favorável não garante aprovação automática.

Uma avaliação desfavorável não deve necessariamente significar rejeição automática: a decisão depende das regras regionais, das competências administrativas, das condicionantes e dos critérios aplicáveis.

# 4. CONCEITOS FUNDAMENTAIS

## 4.1. Fonte de impacto

É a intervenção, atividade, instalação, política ou transformação que produz uma alteração capaz de afetar o entorno.

Exemplos:

- Construção de edifício.
- Ampliação industrial.
- Abertura de centro comercial.
- Implantação de hospital.
- Construção de rodovia.
- Mudança de uso.
- Operação de aeroporto.
- Alteração de circulação.
- Implantação de equipamento público.

## 4.2. Receptor

É o elemento territorial ou social que pode sofrer ou receber um efeito.

Exemplos:

- Residências.
- Moradores.
- Escolas.
- Hospitais.
- Estabelecimentos comerciais.
- Espaços públicos.
- Áreas naturais.
- Redes de infraestrutura.
- Vias e serviços de transporte.
- Bens culturais e paisagens.
- Atividades econômicas.

Um receptor pode ser um objeto físico, uma área, uma população agregada ou uma atividade.

## 4.3. Via de impacto

É o mecanismo pelo qual uma fonte produz um efeito sobre um receptor.

Exemplos:

- Um empreendimento atrai viagens, que aumentam o fluxo em uma via próxima.
- Uma instalação emite ruído, que alcança residências.
- Uma construção altera o escoamento superficial, aumentando a pressão sobre a drenagem.
- Uma nova atividade atrai clientes, alterando a demanda por estacionamento.
- Um edifício modifica a incidência solar sobre espaços e construções próximas.

## 4.4. Área de influência

É a região na qual um impacto pode ser percebido ou produzir consequências relevantes.

Não deve ser definida apenas por um raio fixo ao redor do empreendimento.

Pode depender de:

- Distância.
- Conectividade viária.
- Direção dos ventos.
- Topografia.
- Bacias de drenagem.
- Barreiras físicas.
- Alcance de serviços.
- Distribuição populacional.
- Relações econômicas.
- Redes de infraestrutura.
- Escala e natureza do impacto.

Uma mesma intervenção pode possuir várias áreas de influência, uma para cada categoria de impacto.

## 4.5. Linha de base

É a condição existente antes da intervenção ou no início do período de avaliação.

A análise deve distinguir:

- Condição atual observada ou simulada.
- Condição futura sem a intervenção.
- Condição futura com a intervenção.
- Diferença atribuível à intervenção.

A simples comparação entre situação atual e futura pode ser insuficiente quando a cidade também está mudando por outros motivos.

## 4.6. Impacto

É a alteração relevante em um receptor, causada direta ou indiretamente por uma fonte.

Pode ser positivo, negativo ou apresentar efeitos diferentes para grupos distintos.

Um impacto não deve ser considerado positivo ou negativo apenas pela intenção de quem propôs a intervenção.

# 5. CLASSIFICAÇÃO DOS IMPACTOS

O sistema deve permitir classificações independentes e combináveis.

## 5.1. Pela natureza

- Positivo.
- Negativo.
- Misto ou ambíguo.
- Indeterminado.

Um mesmo projeto pode produzir impactos positivos e negativos simultaneamente.

## 5.2. Pela relação causal

**Direto:** resulta da interação imediata entre a fonte e o receptor.

Exemplo: ruído produzido por uma instalação e percebido nas residências próximas.

**Indireto:** ocorre por uma cadeia de consequências.

Exemplo: uma nova atividade atrai trabalhadores, aumenta a demanda por moradia e influencia a ocupação de áreas próximas.

**Induzido:** surge de transformações adicionais estimuladas pela intervenção.

Exemplo: uma nova conexão viária torna uma área atrativa para empreendimentos que não estavam previstos inicialmente.

**Cumulativo:** resulta da combinação de impactos de várias fontes ao longo do tempo.

Exemplo: vários empreendimentos aumentam gradualmente a pressão sobre a mesma infraestrutura.

Essas categorias não são mutuamente exclusivas em todos os casos. Um impacto pode ser indireto e cumulativo, por exemplo.

## 5.3. Pela duração

- Imediato.
- Temporário.
- Intermitente.
- Persistente.
- Permanente.
- Reversível.
- Parcialmente reversível.
- Irreversível.

Duração e reversibilidade são dimensões distintas.

Um impacto pode durar pouco tempo e ser irreversível, ou durar muito tempo e ser reversível mediante intervenção.

## 5.4. Pela abrangência

- Lote ou instalação.
- Vizinhança imediata.
- Bairro ou distrito.
- Município.
- Região metropolitana ou funcional.
- Região territorial mais ampla.

A abrangência deve ser determinada pela natureza do impacto, não apenas por limites administrativos.

## 5.5. Pela probabilidade

Quando o impacto for previsto e ainda não observado, registrar sua probabilidade ou grau de confiança.

Quando já for observado, registrar a evidência e a condição verificada.

Não confundir probabilidade de ocorrência com intensidade do impacto.

# 6. DIMENSÕES DE AVALIAÇÃO

O Sistema 07 deverá organizar os impactos em dimensões que possam evoluir de maneira independente.

## 6.1. Mobilidade e acessibilidade

Avaliar consequências sobre:

- Fluxos de veículos.
- Circulação de pedestres.
- Circulação de bicicletas.
- Transporte coletivo.
- Transporte de carga.
- Acesso a destinos.
- Tempos de viagem.
- Congestionamento.
- Segurança viária.
- Acesso a serviços essenciais.

O Sistema 04 calcula o comportamento operacional da mobilidade.

O Sistema 07 avalia o significado territorial dos resultados e sua distribuição entre os receptores.

Exemplo: o Sistema 04 calcula aumento de tempo de viagem; o Sistema 07 identifica quais áreas e grupos passam a enfrentar pior acesso.

## 6.2. Infraestrutura e serviços urbanos

Avaliar consequências sobre:

- Abastecimento de água.
- Esgotamento sanitário.
- Energia.
- Drenagem.
- Resíduos.
- Capacidade de atendimento.
- Continuidade e confiabilidade dos serviços.
- Pressão sobre instalações existentes.
- Necessidade de expansão ou reforço.

O Sistema 06 é responsável por calcular capacidade, operação, falhas e condições das redes.

O Sistema 07 avalia os efeitos territoriais de uma nova demanda ou de uma alteração na oferta.

## 6.3. Ambiente local

Dimensões possíveis:

- Qualidade do ar.
- Ruído.
- Vibração.
- Iluminação artificial.
- Temperatura e ilhas de calor.
- Sombreamento.
- Ventilação.
- Água superficial.
- Escoamento e drenagem.
- Solo e impermeabilização.
- Vegetação.
- Fragmentação de habitats.
- Paisagem.

A profundidade depende dos modelos e dados disponíveis.

O sistema não deve apresentar estimativas simplificadas como medições ambientais reais.

### 6.3.1. Ruído e emissões por origem

#### 6.3.1.1. Princípio de separação

Os Sistemas 04 e 07 participam da avaliação dos impactos ambientais associados à mobilidade, mas possuem responsabilidades diferentes.

O Sistema 04 — Mobilidade e Transporte deve produzir informações sobre as fontes de impacto associadas à circulação.

O Sistema 07 — Impacto de Vizinhança deve avaliar como esses impactos se distribuem no território, quais receptores são afetados e qual é sua relevância territorial.

A divisão deve impedir que os dois sistemas executem modelos independentes para calcular o mesmo fenômeno.

#### 6.3.1.2. Ruído

**Responsabilidade do Sistema 04:**
- Fluxos de veículos por modalidade.
- Velocidades operacionais.
- Composição estimada do tráfego.
- Características operacionais relevantes para a geração de ruído.
- Estimativas de emissão sonora na fonte, quando disponíveis.

**Responsabilidade do Sistema 07:**
- Propagação espacial do ruído.
- Influência de distância, obstáculos e características relevantes do ambiente.
- Identificação de receptores expostos.
- Estimativa de exposição.
- Sensibilidade e vulnerabilidade das populações e dos demais receptores expostos.
- Significância territorial do impacto.
- Comparação entre cenários.

O Sistema 07 não deverá recalcular os fluxos de tráfego ou a geração sonora na fonte quando essas informações forem fornecidas pelo Sistema 04.

#### 6.3.1.3. Emissões atmosféricas

**Responsabilidade do Sistema 04:**
- Fluxos de veículos.
- Velocidades.
- Composição da frota.
- Características operacionais relevantes.
- Estimativas de emissões na fonte, conforme os modelos disponíveis.

**Responsabilidade do Sistema 07:**
- Distribuição espacial das emissões.
- Estimativa de concentração ou exposição, quando houver modelo e dados suficientes.
- Identificação de receptores afetados.
- Avaliação da sensibilidade territorial.
- Significância dos impactos.
- Comparação entre cenários.

A emissão na fonte não deve ser confundida com concentração ambiental ou exposição de pessoas.

Uma estimativa de emissão não autoriza afirmar que determinada concentração foi atingida em um receptor sem um modelo apropriado.

#### 6.3.1.4. Empreendimentos e outras fontes

A mesma lógica deverá ser aplicada a fontes de impacto que não sejam originadas pela mobilidade.

Empreendimentos industriais, comerciais e outras atividades poderão fornecer informações sobre suas fontes de ruído e emissão.

O Sistema 07 deverá utilizar essas informações para avaliar sua distribuição e seus efeitos territoriais.

A propriedade do modelo de geração da fonte deverá permanecer no domínio responsável pela atividade ou pelo fenômeno.

#### 6.3.1.5. Contrato conceitual entre os sistemas

A integração deverá permitir que o Sistema 04 publique informações de fonte e operação, enquanto o Sistema 07 consome essas informações para produzir avaliações territoriais.

A interface definitiva, os formatos de dados, as unidades, os modelos e os parâmetros ainda deverão ser definidos nas respectivas etapas de implementação.

Não criar interfaces ou classes definitivas nesta etapa documental.

## 6.4. Forma urbana e espaço público

Avaliar:

- Relação entre altura e escala do entorno.
- Sombreamento de espaços públicos.
- Continuidade de fachadas e frentes ativas.
- Permeabilidade e conectividade urbana.
- Acessos e circulação local.
- Pressão sobre espaços públicos.
- Alteração da paisagem.
- Conforto de pedestres.
- Relação entre usos e horários de atividade.

Não se trata de impor uma estética universal.

Os critérios de compatibilidade devem considerar o contexto urbano e as regras regionais.

## 6.5. Impactos sociais

Avaliar, conforme a disponibilidade de dados:

- Acesso a serviços essenciais.
- Pressão sobre equipamentos públicos.
- Exposição desigual a ruído, poluição ou riscos.
- Deslocamento de moradores e atividades.
- Mudanças na acessibilidade.
- Conflitos entre usos.
- Efeitos sobre grupos com diferentes necessidades.
- Alterações na qualidade de vida.

A avaliação deve evitar tratar a população como um grupo homogêneo.

## 6.6. Impactos econômicos territoriais

Possíveis efeitos:

- Alteração de acessibilidade a empregos.
- Mudança de fluxo de clientes.
- Pressão sobre atividades existentes.
- Novas oportunidades comerciais.
- Alteração de custos operacionais.
- Mudanças na atratividade territorial.
- Pressão sobre aluguéis e ocupação.
- Concentração ou deslocamento de atividades.

O Sistema 07 não calcula diretamente preços imobiliários, salários, receitas ou lucro.

Ele fornece resultados e indicadores que podem ser utilizados pelos domínios econômicos.

## 6.7. Patrimônio e identidade local

Uma intervenção pode afetar:

- Bens protegidos.
- Paisagens históricas.
- Ambientes culturais.
- Relações visuais com monumentos.
- Estruturas e espaços de relevância local.

O Sistema 08 é responsável pela proteção e preservação patrimonial.

O Sistema 07 considera os efeitos sobre esses receptores e integra as restrições e avaliações fornecidas pelo Sistema 08.

# 7. ÁREAS DE INFLUÊNCIA E RECEPTORES

## 7.1. Áreas específicas por impacto

Não deve existir obrigatoriamente uma única área de influência para um empreendimento.

Exemplos:

- A influência sobre o tráfego pode acompanhar corredores viários.
- A influência sobre ruído pode depender de distância, barreiras e condições físicas.
- A influência sobre drenagem pode seguir uma bacia de contribuição.
- A influência sobre acessibilidade pode depender da rede de transporte.
- A influência sobre paisagem pode depender de visibilidade e topografia.

Cada avaliação poderá possuir uma ou mais áreas de influência.

## 7.2. Métodos de delimitação

Métodos possíveis:

- Distância ou zona de proximidade.
- Buffers geométricos.
- Rede de deslocamento.
- Isócronas.
- Bacias hidrográficas.
- Campo de visibilidade.
- Modelos de dispersão.
- Áreas administrativas.
- Relações funcionais entre atividades.

O método depende da dimensão avaliada e da qualidade dos dados.

Não assumir que um buffer circular seja adequado para todos os impactos.

## 7.3. Receptores sensíveis

O sistema deve permitir identificar receptores que merecem atenção especial.

Exemplos:

- Hospitais.
- Escolas.
- Residências.
- Espaços de permanência pública.
- Áreas naturais.
- Instalações de emergência.
- Equipamentos de atendimento social.

A sensibilidade não deve ser confundida com vulnerabilidade.

Um receptor pode ser sensível a determinado impacto, enquanto a vulnerabilidade depende de sua capacidade de resistir, adaptar-se ou recuperar-se.

## 7.4. Exposição e vulnerabilidade

A análise pode distinguir:

- Existência do impacto.
- Intensidade do impacto.
- Exposição do receptor.
- Sensibilidade do receptor.
- Vulnerabilidade.
- Capacidade de adaptação.

Isso evita tratar a mesma alteração como igualmente prejudicial em qualquer lugar.

## 7.5. Áreas de influência além das fronteiras administrativas

### 7.5.1. Princípio territorial

A área de influência de um empreendimento, infraestrutura ou intervenção não deverá ser limitada pelas fronteiras administrativas.

Os efeitos territoriais podem atravessar:
- Limites municipais.
- Limites de regiões administrativas.
- Fronteiras entre jurisdições.
- Divisões territoriais estabelecidas por pacotes regionais.

Uma fonte localizada em determinado município poderá afetar receptores em municípios vizinhos.

Da mesma forma, uma infraestrutura regional poderá beneficiar uma população e concentrar impactos em outra jurisdição.

### 7.5.2. Exemplos de aplicação

**Exemplo 1 — Empreendimento industrial**

Uma indústria está localizada próxima à divisa de dois municípios.

A atividade gera ruído e emissões que podem atingir bairros residenciais de ambas as jurisdições.

O Sistema 07 deverá permitir que os receptores dos dois municípios sejam considerados na mesma avaliação territorial.

**Exemplo 2 — Rodovia regional**

Uma rodovia conecta diferentes municípios e facilita deslocamentos regionais.

Seus benefícios de acessibilidade podem alcançar trabalhadores e empresas de diversas cidades, enquanto ruído e emissões podem se concentrar nas áreas próximas ao corredor viário.

A avaliação deverá considerar tanto a distribuição dos benefícios quanto a concentração dos impactos.

**Exemplo 3 — Infraestrutura compartilhada**

Uma instalação de infraestrutura atende mais de uma unidade administrativa, mas sua implantação concentra efeitos territoriais em uma área específica.

O Sistema 07 deverá conseguir representar essa diferença entre área beneficiada e área impactada.

### 7.5.3. Integração com a arquitetura territorial

A [arquitetura territorial e integração regional](../referencias/arquitetura-territorial-e-integracao-regional.md) orienta esta análise. No Early Access, as conexões externas genéricas limitam a informação disponível sobre outras jurisdições. O relatório deve indicar lacunas de cobertura. A análise intermunicipal aprofundada fica para expansão futura.

A avaliação de impacto deverá considerar a continuidade geográfica do território, independentemente da organização administrativa.

Os limites administrativos continuam relevantes para:
- Identificar jurisdições envolvidas.
- Registrar responsabilidades.
- Associar autoridades e processos administrativos.
- Identificar quais populações e territórios são afetados.
- Organizar cooperação e conflitos entre governos.

Entretanto, esses limites não deverão funcionar como barreiras artificiais para o cálculo ou a identificação dos impactos.

### 7.5.4. Separação entre influência territorial e autoridade administrativa

A existência de receptores em outra jurisdição não significa que o Sistema 07 tenha autoridade sobre o licenciamento daquela área.

A avaliação deverá identificar as jurisdições potencialmente afetadas e preservar essa informação para os processos administrativos e de governança pertinentes.

A competência decisória continuará pertencendo às autoridades definidas pelas regras regionais aplicáveis.

### 7.5.5. Escala e desempenho

A análise interjurisdicional deverá respeitar a arquitetura multiescala do Urbanworks.

Não será necessário executar modelos detalhados de todos os municípios vizinhos a cada avaliação.

O sistema poderá utilizar dados agregados para regiões distantes ou áreas de menor relevância, aprofundando a análise nos receptores potencialmente afetados.

A escolha da resolução deverá depender da importância do impacto e da disponibilidade dos dados, não da posição da câmera.

# 8. INTENSIDADE, SIGNIFICÂNCIA E INCERTEZA

O sistema precisa diferenciar a intensidade física de um impacto de sua importância territorial.

Exemplos:

- Uma alteração pequena pode ser crítica em um hospital.
- Um aumento moderado de ruído pode ser relevante em uma área residencial muito ocupada.
- Uma redução de acessibilidade pode afetar desproporcionalmente pessoas sem alternativas de transporte.
- Um impacto ambiental intenso em uma área pouco ocupada ainda pode ter grande relevância ecológica.

## 8.1. Dimensões de avaliação

A avaliação poderá considerar:

- Magnitude.
- Extensão espacial.
- Duração.
- Frequência.
- Probabilidade.
- Reversibilidade.
- Sensibilidade do receptor.
- Vulnerabilidade.
- Capacidade de adaptação.
- Distribuição dos efeitos.

## 8.2. Significância

A significância é uma interpretação composta, não uma propriedade física isolada.

O sistema pode apresentar categorias como:

- Baixa.
- Moderada.
- Alta.
- Muito alta.
- Crítica.
- Indeterminada.

Os limites e critérios deverão ser definidos por tipo de impacto e contexto regional.

Não criar uma fórmula universal arbitrária que transforme dimensões diferentes em uma pontuação aparentemente precisa.

## 8.3. Incerteza

Toda avaliação deve poder registrar limitações.

Exemplos:

- Dados incompletos.
- Modelo simplificado.
- Ausência de medição.
- Previsão de longo prazo.
- Dependência de comportamento futuro.
- Parâmetros estimados.
- Condições externas desconhecidas.

O sistema deve diferenciar:

- Impacto observado.
- Impacto calculado.
- Impacto previsto.
- Impacto estimado.
- Impacto não avaliado.

A incerteza não deve ser escondida por uma nota final.

# 9. IMPACTOS TEMPORÁRIOS E PERMANENTES

O Sistema 07 deve distinguir os efeitos da construção dos efeitos da operação.

## 9.1. Fase de construção

Possíveis impactos:

- Ruído.
- Poeira.
- Vibração.
- Resíduos.
- Interdições.
- Desvios.
- Alteração de acessos.
- Ocupação de calçadas.
- Interferência em redes.
- Riscos temporários.
- Demanda por mão de obra e serviços.
- Perturbação de atividades próximas.

O Sistema 05 fornece informações sobre obras, cronogramas, etapas e interdições.

O Sistema 04 calcula efeitos sobre circulação e transporte.

O Sistema 06 calcula efeitos sobre redes e serviços.

O Sistema 07 avalia a exposição e as consequências sobre os receptores.

## 9.2. Fase de operação

Possíveis impactos:

- Aumento de população e atividade.
- Tráfego recorrente.
- Ruído operacional.
- Emissões.
- Demanda por serviços.
- Alteração de acessibilidade.
- Pressão sobre espaço público.
- Conflitos de uso.
- Alteração de paisagem.
- Mudanças econômicas e sociais.

## 9.3. Encerramento, abandono e transformação

Uma atividade pode ser encerrada, demolida ou substituída.

O sistema deve considerar, quando aplicável:

- Resíduos e passivos.
- Recuperação ambiental.
- Desativação de infraestrutura.
- Alteração de circulação.
- Perda de serviços.
- Reutilização do espaço.
- Efeitos da mudança de uso.

O impacto não termina necessariamente quando a construção é concluída ou quando uma atividade fecha.

# 10. IMPACTOS CUMULATIVOS, INDIRETOS E INDUZIDOS

Esta é uma das responsabilidades mais importantes do Sistema 07.

A avaliação isolada de um empreendimento pode indicar impacto reduzido, enquanto a soma de várias intervenções pode produzir um problema significativo.

## 10.1. Impacto cumulativo

Ocorre quando várias fontes contribuem para a mesma pressão ou alteração.

Exemplos:

- Vários empreendimentos aumentam a demanda sobre a mesma rede de água.
- Novos edifícios elevam gradualmente a demanda por escolas.
- Diversas atividades comerciais aumentam o fluxo em um corredor.
- Várias fontes produzem ruído em uma mesma área.

## 10.2. Impacto indireto

Ocorre por uma sequência de efeitos.

Exemplo:

1. Um empreendimento aumenta a atividade de uma região.
2. Novos negócios são atraídos.
3. A demanda por espaços comerciais cresce.
4. O uso do solo se transforma.
5. A composição da população e dos deslocamentos muda.

## 10.3. Impacto induzido

Uma intervenção pode estimular outras transformações que não fazem parte do projeto original.

Exemplos:

- Uma nova rodovia atrai desenvolvimento ao longo do corredor.
- Uma estação estimula densificação e novos serviços.
- Um equipamento público atrai atividades complementares.
- Uma nova conexão regional modifica a localização de atividades econômicas.

## 10.4. Cenário de referência

A avaliação deve comparar, sempre que possível:

- Situação atual.
- Evolução esperada sem a intervenção.
- Evolução esperada com a intervenção.
- Efeito incremental atribuível à intervenção.

Isso evita atribuir ao projeto mudanças que aconteceriam independentemente dele.

## 10.5. Limites de atribuição

Quando várias intervenções contribuem para o mesmo resultado, o sistema não deve atribuir automaticamente toda a consequência à última obra realizada.

Deve registrar as fontes consideradas, os períodos, as premissas e a incerteza da atribuição.

# 11. DISTRIBUIÇÃO TERRITORIAL DOS BENEFÍCIOS E PREJUÍZOS

Um resultado agregado pode esconder desigualdades.

Uma intervenção pode melhorar o desempenho médio da cidade e piorar a situação de determinados bairros.

O sistema deverá permitir avaliar:

- Quem recebe os benefícios.
- Quem suporta os custos.
- Quais áreas melhoram.
- Quais áreas pioram.
- Quais grupos ficam mais expostos.
- Quais grupos possuem alternativas.
- Se os impactos se concentram em determinadas regiões.

Exemplos:

- Um novo corredor de transporte reduz o tempo médio de viagem, mas desloca tráfego para ruas residenciais.
- Uma instalação industrial gera empregos, mas concentra ruído e circulação pesada em um bairro.
- Um parque melhora a qualidade ambiental, mas pode aumentar a pressão imobiliária no entorno.
- Um empreendimento amplia a oferta de serviços, mas aumenta a demanda sobre equipamentos públicos existentes.

O sistema não deve reduzir justiça territorial a uma única média municipal.

Sempre que os dados permitirem, os resultados devem ser apresentados por zona, bairro, grupo ou tipo de receptor.

# 12. COMPATIBILIDADE ENTRE ATIVIDADES

O Sistema 07 deve ajudar a identificar conflitos entre atividades e usos do território.

Exemplos:

- Indústria pesada próxima de áreas residenciais sensíveis.
- Atividade noturna próxima de hospitais ou residências.
- Tráfego pesado em ruas locais.
- Instalações que demandam infraestrutura superior à disponível.
- Empreendimentos que prejudicam acessos existentes.
- Atividades incompatíveis com condições ambientais locais.

A compatibilidade não deve ser tratada como uma lista universal de combinações permitidas e proibidas.

Ela depende de:

- Regras regionais.
- Zoneamento.
- Características da atividade.
- Intensidade e horário de operação.
- Medidas de controle.
- Sensibilidade do entorno.
- Capacidade de infraestrutura.
- Condições existentes.

O Sistema 02 e o Sistema 03 fornecem informações fundiárias e de implantação.

O Sistema 05 administra o licenciamento.

O Sistema 07 avalia os efeitos e conflitos resultantes.

# 13. MEDIDAS DE PREVENÇÃO, MITIGAÇÃO E COMPENSAÇÃO

O sistema deve permitir identificar e acompanhar medidas para lidar com impactos.

## 13.1. Hierarquia de resposta

Como diretriz conceitual, priorizar:

1. Evitar o impacto.
2. Reduzir ou minimizar o impacto.
3. Corrigir ou recuperar o ambiente afetado.
4. Compensar impactos residuais quando aplicável.

Compensação não deve ser tratada como autorização automática para produzir qualquer dano.

## 13.2. Exemplos de medidas

**Mobilidade**
- Acesso alternativo.
- Melhoria de conexões.
- Infraestrutura para pedestres.
- Transporte coletivo.
- Gestão de carga e descarga.
- Controle de circulação.

**Infraestrutura**
- Ampliação de capacidade.
- Reforço de redes.
- Reservação.
- Drenagem complementar.
- Redundância.
- Adequação de conexões.

**Ambiente**
- Barreiras acústicas.
- Controle de emissões.
- Vegetação.
- Sombreamento.
- Permeabilidade.
- Retenção de água.
- Recuperação de áreas afetadas.

**Espaço urbano**
- Reorganização de acessos.
- Melhorias em calçadas.
- Tratamento de fachadas.
- Áreas públicas.
- Integração com o entorno.

**Social**
- Proteção de acessos essenciais.
- Continuidade de serviços.
- Medidas de redução de exposição.
- Apoio à adaptação de atividades afetadas, quando previsto pelas regras aplicáveis.

## 13.3. Medidas com responsabilidade e prazo

Cada medida poderá possuir:

- Objetivo.
- Impacto associado.
- Responsável.
- Localização.
- Prazo.
- Custo estimado.
- Condição de execução.
- Indicador de eficácia.
- Situação.
- Evidência de cumprimento.

O sistema não deve considerar uma medida eficaz apenas porque foi anunciada ou registrada como concluída.

Sua eficácia precisa ser avaliada.

## 13.4. Impacto residual

Após as medidas, pode permanecer um impacto residual.

O sistema deve distinguir:

- Impacto original.
- Impacto evitado.
- Impacto reduzido.
- Impacto recuperado.
- Impacto compensado.
- Impacto residual.

Não apagar o impacto original da avaliação.

# 14. AVALIAÇÃO DE ALTERNATIVAS E CENÁRIOS

O Sistema 07 deve permitir comparar alternativas antes da execução.

Exemplos:

- Diferentes posições de um edifício.
- Alturas alternativas.
- Diferentes acessos.
- Mudança de uso.
- Redução ou ampliação de capacidade.
- Diferentes soluções de mobilidade.
- Alternativas de infraestrutura.
- Diferentes horários ou regimes operacionais.

A comparação deve mostrar:

- Impactos positivos e negativos.
- Receptores afetados.
- Distribuição territorial.
- Necessidade de mitigação.
- Impactos residuais.
- Custos e incertezas, quando disponíveis.

Não existe necessariamente uma alternativa que seja superior em todas as dimensões.

O jogador deve poder compreender os trade-offs e decidir com base nos objetivos e nas regras aplicáveis.

## 14.1. Antes e depois

A avaliação poderá apresentar:

- Linha de base.
- Cenário sem intervenção.
- Cenário com intervenção.
- Cenário com medidas mitigadoras.
- Resultado observado após implantação.

O sistema deve preservar as premissas usadas em cada comparação para que avaliações históricas continuem interpretáveis.

# 15. PROCESSO DE AVALIAÇÃO

O fluxo conceitual de uma avaliação pode ser:

1. Identificação da fonte de impacto.
2. Definição do objetivo e escopo da avaliação.
3. Caracterização da intervenção ou atividade.
4. Identificação dos receptores.
5. Delimitação das áreas de influência.
6. Registro da linha de base.
7. Identificação das vias de impacto.
8. Estimativa ou medição dos efeitos.
9. Classificação e análise de significância.
10. Avaliação de impactos cumulativos e distributivos.
11. Identificação de alternativas.
12. Definição de medidas.
13. Cálculo de impactos residuais.
14. Produção de relatório e indicadores.
15. Encaminhamento para decisão administrativa, quando aplicável.
16. Monitoramento após a implantação.

Nem toda intervenção exige o mesmo nível de avaliação.

O pacote regional poderá definir categorias, critérios, exigências e procedimentos.

O sistema também deverá permitir avaliações simplificadas para intervenções de baixo impacto e análises aprofundadas para situações complexas.

## 15.1. Registro das avaliações e decisões administrativas

O Sistema 07 não é a autoridade licenciadora, mas seus resultados podem fundamentar decisões administrativas relevantes.

O sistema deverá preservar as avaliações utilizadas em processos de licenciamento, incluindo:

- Identificação da intervenção.
- Versão do projeto avaliado.
- Resultados e indicadores.
- Receptores afetados.
- Impactos críticos.
- Incertezas e limitações.
- Medidas mitigadoras propostas.
- Impactos residuais.
- Data e versão da avaliação.

### 15.1.1. Separação entre avaliação e decisão

O cache contém resultados temporários reutilizáveis. O Sistema 07 persiste a avaliação técnica e conserva uma fotografia imutável da versão usada em cada aprovação ou rejeição. O Sistema 05 registra separadamente a decisão e sua justificativa, com referência à fotografia. O Sistema 11 poderá reunir esses vínculos na memória urbana. Invalidar ou descartar o cache nunca pode alterar ou apagar essa evidência. Cada reavaliação registra uma nova versão vinculada à anterior.

A fotografia registra também, para cada dado de entrada, a **proveniência** (sistema e registro de origem), a **versão** da fonte e do modelo, e a **resolução e granularidade** em que o dado estava representado (agregado por célula, domiciliar, individual), conforme o [Sistema 13](13-simulacao-multiescala.md). Isso permite saber, depois, o que a autoridade efetivamente conhecia quando decidiu, inclusive quando a informação era estimada ou agregada.

O Sistema 07 é responsável pelo registro da avaliação técnica e territorial.

O Sistema 05 é responsável pelo processo administrativo e pela decisão de licenciamento.

O Sistema 05 deverá preservar, quando aplicável:

- Decisão de aprovação ou rejeição.
- Autoridade ou agente responsável.
- Data.
- Justificativa.
- Condicionantes.
- Exceções autorizadas.
- Referência à avaliação utilizada.
- Eventual reconhecimento explícito de impactos críticos.

O Sistema 07 não deverá sobrescrever a avaliação original quando uma decisão administrativa for tomada.

### 15.1.2. Aprovação com impactos críticos

O jogo poderá permitir que o jogador aprove uma intervenção mesmo diante de impactos críticos, quando as regras administrativas aplicáveis permitirem essa decisão.

Entretanto, a decisão deverá permanecer registrada e associada à avaliação que a fundamentou.

A liberdade de decisão do jogador não implica apagamento das consequências.

O histórico poderá ser utilizado posteriormente por:

- Sistemas de governança e política, para avaliar legitimidade, aprovação pública, controvérsias e consequências políticas.
- Sistema 11 — Histórico e Memória Urbana, para preservar decisões e seus efeitos na trajetória da cidade.
- Sistema 10 — Riscos, Desastres e Recuperação, quando os impactos tiverem relação com riscos, vulnerabilidades ou recuperação territorial.

A comunicação entre esses domínios deverá respeitar suas responsabilidades próprias.

### 15.1.3. Consequências posteriores

O sistema deverá permitir relacionar uma avaliação anterior a resultados posteriores.

Exemplos:

- Medida mitigadora não executada.
- Impacto maior que o previsto.
- Novo receptor afetado.
- Reclamações ou conflitos associados à intervenção.
- Necessidade de medidas adicionais.
- Consequências políticas ou administrativas.

A relação causal deverá ser registrada com cuidado: uma consequência posterior não deve ser atribuída automaticamente a uma única decisão sem evidência suficiente.

Na Fase 3, os Sistemas 05 e 07 preservam seus registros vinculados mesmo antes da integração com o Sistema 11.

# 16. MONITORAMENTO E EFEITOS OBSERVADOS

Previsão e realidade podem divergir.

O Sistema 07 deve permitir acompanhar os impactos depois da implantação.

Comparar:

- Previsão original.
- Medidas prometidas.
- Medidas executadas.
- Resultado observado ou simulado.
- Impactos residuais.
- Novas consequências não previstas.

O monitoramento pode identificar:

- Impactos maiores que o esperado.
- Medidas ineficazes.
- Novos receptores afetados.
- Mudanças na área de influência.
- Efeitos cumulativos não previstos.
- Necessidade de medidas adicionais.

Uma avaliação encerrada não deve se tornar imutável quando novas evidências surgirem.

O histórico original precisa ser preservado, e novas avaliações devem ser registradas como revisões ou acompanhamentos.

# 17. INDICADORES, MAPAS E FERRAMENTAS DE ANÁLISE

## 17.1. Camadas visuais

Possíveis camadas:

- Áreas de influência.
- Receptores afetados.
- Intensidade de impacto.
- Exposição.
- Sensibilidade.
- Vulnerabilidade.
- Compatibilidade de usos.
- Pressão sobre infraestrutura.
- Impactos de mobilidade.
- Ruído.
- Qualidade ambiental.
- Sombreamento.
- Alterações de acessibilidade.
- Impactos cumulativos.
- Medidas mitigadoras.
- Impactos residuais.

As camadas devem ser específicas por dimensão.

Não criar um único mapa genérico de impacto que esconda a origem dos resultados.

## 17.2. Indicadores

Exemplos de indicadores possíveis:

- População exposta a determinada condição.
- Número de receptores afetados.
- Área territorial afetada.
- Variação de tempo de acesso.
- Alteração de pressão sobre infraestrutura.
- Variação de ruído estimada.
- Alteração de sombra ou insolação.
- Exposição a emissões estimadas.
- Quantidade de atividades com conflito de uso.
- Distribuição espacial de benefícios e prejuízos.
- Impacto residual após mitigação.
- Diferença entre previsão e resultado observado.

Cada indicador deverá apresentar:

- Unidade.
- Período.
- Escala espacial.
- Fonte.
- Método.
- Qualidade dos dados.
- Incerteza.
- Limitações.

## 17.3. Ferramentas de investigação

O jogador poderá:

- Selecionar uma intervenção e investigar seus efeitos.
- Identificar os receptores mais afetados.
- Comparar cenários.
- Ver a origem de um impacto.
- Identificar efeitos cumulativos.
- Investigar conflitos entre atividades.
- Acompanhar medidas mitigadoras.
- Comparar previsão e resultado observado.
- Descobrir por que uma área apresenta determinada condição.

O sistema deve explicar relações causais sempre que possível, não apenas apresentar cores e notas.

# 18. ARQUITETURA, ESCALA E DESEMPENHO

O Sistema 07 deve trabalhar com informações de diferentes escalas.

## 18.1. Escala de avaliação

**Lote ou instalação**
- Impactos diretamente associados à intervenção.
- Acessos, ocupação e receptores imediatos.

**Vizinhança**
- Ruas, atividades e receptores próximos.
- Pressões sobre infraestrutura e espaço público.

**Bairro ou distrito**
- Distribuição de impactos.
- Acessibilidade e serviços.
- Efeitos cumulativos.

**Município**
- Relações entre bairros.
- Serviços e infraestrutura de maior abrangência.
- Políticas territoriais.

**Região**
- Efeitos intermunicipais.
- Corredores de mobilidade.
- Redes e serviços compartilhados.
- Pressões territoriais distribuídas.

## 18.2. Independência da câmera

A câmera não determina a área de análise, a precisão ou o resultado do sistema.

A resolução depende da avaliação e dos dados disponíveis.

A visualização pode ser simplificada sem alterar os resultados canônicos.

## 18.3. Atualização e dependências

Nem todo impacto precisa ser recalculado a cada passo da simulação.

A arquitetura deverá identificar quais resultados dependem de:

- Mudança de construção.
- Mudança de uso.
- Alteração de população ou atividade.
- Mudança de rede de mobilidade.
- Alteração de capacidade de infraestrutura.
- Evento ambiental.
- Mudança de política.
- Nova medida mitigadora.

A atualização pode ocorrer por evento, invalidação, janela temporal ou processamento programado, conforme o tipo de cálculo.

Os mecanismos concretos ainda precisam ser projetados.

## 18.4. Histórico e reprodutibilidade

Uma avaliação precisa preservar contexto suficiente para ser compreendida posteriormente:

- Intervenção avaliada.
- Estado de referência.
- Dados utilizados.
- Método e versão.
- Parâmetros.
- Período.
- Resultados.
- Incertezas.
- Medidas.
- Revisões.
- Proveniência, versão e granularidade de cada dado de entrada.

Uma mudança posterior no modelo não deve reescrever silenciosamente o resultado histórico.

## 18.5. Cálculos sob demanda, invalidação e cache

Os cálculos de impacto não devem ser executados indiscriminadamente a cada frame ou atualização de renderização.

Dimensões como sombreamento, ruído, ventilação e outros modelos ambientais podem apresentar custo computacional elevado. Sua execução deve ocorrer mediante solicitação, avaliação de projeto, alteração relevante ou invalidação de resultados anteriores.

### 18.5.1. Estratégia de cálculo

O sistema deverá separar:

1. Identificação espacial dos receptores potencialmente afetados.
2. Preparação dos dados de entrada.
3. Execução do modelo de impacto.
4. Armazenamento dos resultados.
5. Consulta e visualização dos resultados armazenados.

O `SpatialGrid`, já existente no Core, deverá ser utilizado como mecanismo de busca espacial para reduzir o conjunto de candidatos analisados.

Ele funciona como mecanismo de filtragem espacial, não como substituto dos modelos físicos de impacto.

### 18.5.2. Gatilhos de avaliação

Os cálculos poderão ser solicitados quando:

- Uma avaliação for iniciada.
- Um empreendimento for submetido ao licenciamento.
- Uma alteração geométrica ou operacional relevante ocorrer.
- Uma avaliação anterior for invalidada.
- O jogador solicitar uma nova análise.
- Uma medida mitigadora precisar ser reavaliada.

A aprovação do empreendimento deverá preservar um snapshot dos resultados utilizados na decisão.

A aprovação, isoladamente, não deve exigir que todos os modelos ambientais sejam executados novamente se seus resultados continuarem válidos.

### 18.5.3. Cache e invalidação seletiva

Cada resultado armazenado deverá considerar as entradas relevantes ao modelo utilizado.

Exemplos:

- Geometria e altura das construções para sombreamento.
- Data, horário e parâmetros solares para análise de sombra.
- Características da fonte e condições ambientais para ruído.
- Geometria, obstáculos e condições relevantes para ventilação.

Uma alteração deverá invalidar apenas os resultados que dependam das informações modificadas, sempre que isso puder ser determinado com segurança.

Não presumir que todos os impactos precisam ser recalculados quando qualquer elemento da cidade mudar.

A invalidação do cache afeta consultas atuais. O registro histórico da avaliação usada para aprovar ou rejeitar um projeto permanece intacto. Uma reavaliação gera uma nova versão.

### 18.5.4. Independência da renderização

Abrir um relatório, movimentar a câmera ou alterar o zoom não deve provocar uma nova execução dos modelos de impacto.

A visualização deve consumir resultados calculados e armazenados.

A simulação ambiental deverá permanecer independente da taxa de quadros.

# 19. INTEGRAÇÃO COM OS DEMAIS SISTEMAS

| Sistema/domínio | Relação com o Sistema 07 |
|---|---|
| 01 — Ciclo de vida das construções | Fornece características, ocupação, estado e atividades das edificações. Recebe avaliações de impacto quando necessário. |
| 02 — Gestão fundiária e parcelas | Fornece estrutura espacial, limites e relações entre parcelas. |
| 03 — Lot Layout e implantação | Fornece implantação, ocupação, acessos e características do empreendimento proposto. |
| 04 — Mobilidade e Transporte | Fornece fluxos, tempos, acessibilidade, cobertura, congestionamento e resultados operacionais. |
| 05 — Obras e licenciamento | Encaminha intervenções para avaliação, consome resultados e administra condicionantes, licenças e execução. |
| 06 — Infraestrutura e serviços urbanos | Fornece capacidade, cobertura, falhas, demanda e condições operacionais das redes. |
| 08 — Patrimônio e preservação | Fornece bens, áreas e restrições patrimoniais; recebe avaliações de efeitos sobre patrimônio e paisagem. |
| 09 — Propriedade e agentes urbanos | Fornece atividades, agentes e relações territoriais; pode consumir resultados para decisões e comportamento. |
| 10 — Riscos, desastres e recuperação | Fornece riscos e condições de exposição; recebe informações de receptores e consequências territoriais. |
| 11 — Histórico e memória urbana | Preserva avaliações, transformações, decisões e resultados relevantes. |
| 12 — Eventos e integração entre sistemas | Poderá transportar eventos, invalidações e resultados entre domínios. |
| 13 — Simulação multiescala | Coordena a resolução e a consistência entre escalas. |
| Economia, sociedade e governança | Consomem indicadores e resultados para calcular consequências próprias e orientar decisões. |
| Engenharia Viária (transversal) | Fornece geometria e características físicas necessárias à avaliação espacial. |

## 19.1. Regra de propriedade dos dados

O Sistema 07 não deve se tornar uma cópia de todos os sistemas.

Ele consome dados necessários para avaliar impactos e mantém os resultados próprios de suas avaliações.

Exemplos:

- O Sistema 04 é proprietário dos resultados operacionais de mobilidade.
- O Sistema 06 é proprietário dos resultados de infraestrutura.
- O Sistema 07 é proprietário das avaliações de impacto e de sua interpretação territorial.

## 19.2. Contratos conceituais

Como direção arquitetural, o sistema poderá utilizar:

**Entradas**
- Fonte de impacto.
- Receptores.
- Linha de base.
- Resultados dos sistemas relacionados.
- Parâmetros regionais.
- Dados e eventos territoriais.

**Saídas**
- Avaliações.
- Áreas de influência.
- Receptores afetados.
- Indicadores.
- Significância e incerteza.
- Medidas propostas.
- Impactos residuais.
- Alertas e resultados de monitoramento.

Esses contratos são conceituais. Não definem interfaces, classes, eventos ou formatos de código nesta etapa.

## 19.3. Dependências operacionais e disponibilidade por dimensão

O Sistema 07 depende de informações produzidas por outros domínios.

Na Fase 3, sua capacidade de avaliação será condicionada à disponibilidade dos dados e modelos necessários.

### 19.3.1. Dependência do Sistema 04 — Mobilidade e Transporte

Avaliações relacionadas a:

- Fluxos.
- Congestionamento.
- Tempos de viagem.
- Acessibilidade.
- Transporte coletivo.
- Circulação de pedestres e bicicletas.

dependem de resultados fornecidos pelo Sistema 04.

O Sistema 07 não deverá simular esses fenômenos de forma paralela apenas para preencher lacunas.

### 19.3.2. Dependência do Sistema 06 — Infraestrutura e Serviços Urbanos

Avaliações relacionadas a:

- Capacidade de redes.
- Pressão sobre serviços.
- Disponibilidade.
- Cobertura.
- Falhas e interrupções.
- Necessidade de expansão.

dependem de informações fornecidas pelo Sistema 06.

O Sistema 07 não deverá inventar capacidade ou disponibilidade de infraestrutura quando esses dados não estiverem disponíveis.

### 19.3.3. Avaliação parcial

O Sistema 08 fornece os dados de patrimônio. Se faltarem inventários ou restrições, o Sistema 07 explicita a lacuna ao interpretar os efeitos territoriais. Ausência de dados não equivale a ausência de impacto.

A ausência de uma dependência não deverá impedir automaticamente todas as avaliações do Sistema 07.

O sistema poderá produzir resultados parciais nas dimensões para as quais possua dados e modelos suficientes.

Cada avaliação deverá identificar:

- Dimensões avaliadas.
- Dimensões não avaliadas.
- Dependências indisponíveis.
- Dados ausentes.
- Limitações e incertezas decorrentes.
- Grau de completude da avaliação.

Uma avaliação parcial não poderá ser apresentada como avaliação integral.

### 19.3.4. Contingência de roadmap

Se os Sistemas 04 ou 06 não disponibilizarem seus resultados básicos no momento previsto para a Fase 3, o Sistema 07 poderá avançar nas dimensões independentes que já possuam dados e modelos suficientes.

Isso poderá incluir análises geométricas, proximidade e modelos ambientais disponíveis, como sombreamento, desde que efetivamente implementados e validados.

Os impactos de mobilidade e infraestrutura permanecerão indisponíveis até que suas dependências sejam entregues.

Não criar modelos substitutos simplificados sem decisão explícita e documentação de suas limitações.

# 20. PARÂMETROS REGIONAIS E US-FIRST

O Core deve oferecer mecanismos genéricos de avaliação, sem presumir que as mesmas normas, limites e procedimentos se aplicam a todos os países.

O pacote regional poderá definir:

- Categorias de intervenção sujeitas à avaliação.
- Tipos de estudo exigidos.
- Limites e critérios de significância.
- Receptores considerados sensíveis.
- Parâmetros ambientais.
- Critérios de compatibilidade de usos.
- Exigências de mitigação.
- Regras de monitoramento.
- Competências administrativas.
- Procedimentos e documentos aplicáveis.

## 20.1. Early Access

O Early Access é US-First.

O pacote ativo é `packs/usa`.

As regras específicas de avaliação deverão refletir o contexto regional americano que vier a ser efetivamente documentado e implementado.

Não presumir que existe um procedimento federal único e universal de avaliação de vizinhança aplicável a todo empreendimento e localidade dos Estados Unidos.

Regras podem depender de jurisdição, tipo de intervenção e autoridade competente.

## 20.2. Separação entre Core e pacote regional

O Core deverá representar conceitos genéricos:

- fonte;
- receptor;
- impacto;
- área de influência;
- exposição;
- intensidade;
- duração;
- incerteza;
- medida;
- monitoramento.

O pacote regional define regras e critérios locais.

## 20.3. Brasil e outras regiões

Não incorporar regras brasileiras de Estudo de Impacto de Vizinhança, legislação municipal ou procedimentos brasileiros ao pacote USA.

Materiais brasileiros permanecem nas futuras expansões.

O conceito genérico de avaliação de impactos pode existir no Core, mas não deve ser apresentado como implementação de legislação brasileira.

# 21. EVOLUÇÃO POR FASES

As fases indicam evolução conceitual e dependências. Não autorizam implementação antecipada.

## Fase 1 — Preparação conceitual e estrutural

- Definição do domínio.
- Fronteiras com os sistemas existentes.
- Vocabulário e classificações.
- Contratos conceituais.
- Identificação de dependências.

Não implica implementar avaliação completa.

## Fase 2 — Base espacial e intervenções

- Identificação de fontes e receptores.
- Relação com lotes, construções e implantação.
- Geometria necessária para áreas de influência.
- Informações básicas de uso e atividade.
- Preparação para avaliação de projetos.

A avaliação avançada não é requisito automático da Fase 2.

## Fase 3 — Avaliação agregada inicial

Possíveis capacidades:

- Avaliação simplificada de impactos.
- Áreas de influência básicas.
- Receptores por zona.
- Indicadores agregados.
- Pressão sobre mobilidade e infraestrutura.
- Compatibilidade básica entre atividades.
- Comparação entre o cenário sem intervenção e duas alternativas de implantação.
- Registro da avaliação vinculada ao licenciamento simplificado do Sistema 05.
- Primeiras ferramentas de investigação.

### Demonstração mínima jogável da Fase 3

#### Objetivo

Estabelecer uma situação de referência para validar a integração inicial entre os Sistemas 03, 04, 05, 06 e 07.

O Sistema 05 conduz o licenciamento simplificado na Fase 3. A fiscalização e o aprofundamento ambiental permanecem na Fase 3+.

A demonstração deverá provar que o jogador consegue compreender as consequências territoriais de uma intervenção antes de confirmar sua implantação.

Não é necessário implementar todos os modelos ambientais ou sociais previstos para o sistema.

#### Cenário de referência

O jogador propõe a implantação de um empreendimento comercial de grande porte próximo a:
- Um bairro residencial.
- Uma escola.
- Uma via com circulação relevante.
- Uma área atendida por infraestrutura urbana.

O empreendimento deverá ser avaliado antes da confirmação do processo de licenciamento.

#### Alternativas de implantação

O jogador deverá conseguir comparar pelo menos duas alternativas de implantação do empreendimento.

As alternativas poderão apresentar diferenças de:
- Posição no terreno.
- Implantação e ocupação.
- Acessos.
- Relação com as vias existentes.
- Distância dos receptores sensíveis.
- Demanda estimada sobre infraestrutura.

A comparação deverá permitir identificar vantagens e desvantagens territoriais de cada alternativa.

Não exigir, nesta etapa, ferramentas avançadas de otimização automática.

#### Dimensões avaliadas

A demonstração deverá contemplar, conforme a disponibilidade dos sistemas e modelos:

**Implantação e geometria**
- Relação com parcelas e construções próximas.
- Distâncias relevantes.
- Área ocupada.
- Receptores próximos.
- Identificação de áreas potencialmente afetadas.

**Mobilidade**
- Pressão estimada sobre a circulação.
- Acessibilidade.
- Fluxos relevantes.
- Alterações previstas na demanda de deslocamentos.

Essas informações deverão vir do Sistema 04.

**Infraestrutura**
- Demanda estimada sobre serviços.
- Capacidade disponível.
- Possíveis restrições ou necessidade de expansão.

Essas informações deverão vir do Sistema 06.

**Receptores sensíveis**
- Escola.
- Áreas residenciais.
- Outros equipamentos ou grupos territoriais relevantes, quando disponíveis.

**Benefícios econômicos**
- Atividade econômica esperada.
- Empregos estimados.
- Benefícios territoriais e fiscais, quando disponíveis.

Essas informações deverão ser fornecidas pelos domínios econômicos responsáveis. O Sistema 07 não deverá criar modelos econômicos próprios para preencher essa dimensão.

#### Comparação de cenários

A demonstração deverá permitir comparar:

- Cenário sem intervenção.
- Cenário com alternativa de implantação A.
- Cenário com alternativa de implantação B.

O cenário sem intervenção representa a referência contrafactual para o período e as condições considerados.

A comparação deverá identificar mudanças atribuíveis à intervenção, sem confundir tendências que já ocorreriam independentemente dela.

Os resultados deverão preservar as limitações e incertezas dos modelos utilizados.

#### Experiência do jogador

O fluxo esperado é:

1. O jogador seleciona ou propõe um empreendimento.
2. Define uma alternativa de implantação no Sistema 03, com posição, ocupação e acessos.
3. Solicita uma avaliação de impacto.
4. O Sistema 07 identifica os receptores potencialmente afetados.
5. Consome os dados disponíveis dos Sistemas 04 e 06.
6. Apresenta os impactos, benefícios e limitações identificados.
7. O jogador compara a alternativa com outra implantação.
8. O jogador decide se deseja prosseguir.
9. O Sistema 05 conduz o processo administrativo correspondente.
10. A avaliação e a decisão ficam registradas para consulta histórica.

O relatório deverá distinguir claramente resultados calculados, estimativas, informações indisponíveis e dimensões ainda não avaliadas.

#### Critérios mínimos de validação

A demonstração será considerada conceitualmente validada quando:

- O jogador conseguir comparar duas alternativas.
- Os receptores sensíveis forem identificados.
- Os dados de mobilidade forem provenientes do Sistema 04.
- Os dados de infraestrutura forem provenientes do Sistema 06.
- Os benefícios econômicos forem provenientes do domínio responsável.
- O cenário sem intervenção puder ser comparado com os cenários propostos.
- O relatório identificar dados ausentes e incertezas.
- A decisão administrativa permanecer sob responsabilidade do Sistema 05.
- A avaliação utilizada na decisão puder ser consultada posteriormente.

Esses critérios definem o resultado funcional pretendido, não uma autorização para antecipar toda a implementação.

#### Contingência de dependências

Se os Sistemas 04 ou 06 não disponibilizarem os dados necessários, a demonstração deverá identificar explicitamente as dimensões indisponíveis.

O protótipo poderá continuar validando a comparação geométrica e as dimensões independentes que possuam modelos e dados suficientes.

Não apresentar valores inventados ou resultados simulados como se fossem produzidos pelos sistemas de origem.

A demonstração completa de integração somente poderá ser considerada validada quando as dependências necessárias estiverem efetivamente disponíveis.

#### Prioridades e dependências da Fase 3

A Fase 3 deverá priorizar uma avaliação agregada e funcional, sem exigir a implementação integral dos modelos ambientais avançados.

A entrega mínima deverá privilegiar:
- Identificação de receptores.
- Comparação entre cenário sem intervenção e cenários propostos.
- Integração básica com mobilidade.
- Integração básica com infraestrutura.
- Registro de avaliações.
- Comparação de alternativas.
- Apresentação de limitações e incertezas.

A integração com os Sistemas 04 e 06 é uma dependência relevante.

Se esses sistemas atrasarem, o Sistema 07 poderá avançar nas dimensões independentes que já tenham dados e modelos suficientes, mas não poderá declarar concluídas as avaliações de mobilidade e infraestrutura.

Sombreamento, ruído, ventilação e emissões deverão evoluir conforme a disponibilidade dos modelos, dados e capacidade computacional necessários. Não são pré-requisitos automáticos para a primeira demonstração jogável.

## Fase 3+ — Aprofundamento

Possíveis capacidades:

- Impactos cumulativos.
- Áreas de influência específicas por dimensão.
- Sombreamento e paisagem.
- Ruído e emissões estimados.
- Distribuição de impactos por grupos e áreas.
- Comparação aprofundada de alternativas e medidas mitigadoras.
- Monitoramento mais detalhado.
- Integração ampliada com condicionantes e fiscalização do licenciamento.

## Fase 4 — Estruturas e impactos subterrâneos

Quando as estruturas subterrâneas estiverem disponíveis, avaliar:

- Interferências no subsolo.
- Efeitos sobre drenagem e redes.
- Alterações de acesso.
- Impactos de garagens e estruturas subterrâneas.
- Relações com construções e infraestrutura.

## Fase 5 — Impactos associados a agentes e comportamento

Possíveis capacidades:

- Distribuição mais detalhada de efeitos entre famílias e indivíduos.
- Mudanças de acessibilidade individual.
- Exposição diferenciada.
- Deslocamento de atividades e moradores.
- Respostas comportamentais.
- Acompanhamento de efeitos sociais ao longo do tempo.

Não antecipar agentes individuais para simular impactos que podem ser inicialmente avaliados por agregação.

# 22. PRINCÍPIOS QUE NÃO PODEM SER VIOLADOS

1. Uma intervenção não pode ser avaliada apenas dentro dos limites de seu lote.
2. Fonte de impacto, receptor e via de impacto são conceitos distintos.
3. Área de influência depende da natureza do impacto.
4. Impactos diretos, indiretos, induzidos e cumulativos não são equivalentes.
5. Impactos temporários e permanentes devem ser diferenciados.
6. Impactos positivos e negativos podem coexistir.
7. Intensidade física não equivale automaticamente à significância territorial.
8. Exposição, sensibilidade e vulnerabilidade são dimensões distintas.
9. Resultados agregados não podem esconder desigualdades territoriais relevantes.
10. O cenário sem intervenção deve ser considerado quando necessário para atribuição causal.
11. Medidas mitigadoras precisam ter responsabilidade, prazo e avaliação de eficácia.
12. Impactos residuais devem continuar visíveis.
13. Avaliação não é licenciamento nem decisão política.
14. O Sistema 07 não substitui os Sistemas 04 e 06.
15. O Core não deve incorporar regras regionais como universais.
16. Dados estimados não podem ser apresentados como medições reais.
17. Incerteza e limitações devem ser explícitas.
18. O histórico das avaliações deve ser preservado.
19. A câmera não determina a simulação ou a área de avaliação.
20. Documentar uma capacidade futura não autoriza antecipar sua implementação.
21. Cálculos de impacto não devem ser executados a cada frame sem necessidade funcional.
22. O custo de avaliação deve ser separado do custo de renderização.
23. O SpatialGrid pode reduzir candidatos espaciais, mas não substitui os modelos de impacto.
24. Resultados armazenados devem possuir critérios de validade e invalidação.
25. A avaliação utilizada em uma decisão administrativa deve ser preservada como snapshot histórico.
26. O Sistema 05 é responsável pela decisão administrativa; o Sistema 07 é responsável pela avaliação.
27. Decisões controversas não devem apagar os impactos identificados.
28. A ausência de dados de um sistema não autoriza inventar resultados.
29. Avaliações parciais devem identificar explicitamente suas dimensões indisponíveis.
30. O Sistema 07 não pode apresentar uma avaliação parcial como completa.
31. Consequências posteriores devem manter relação rastreável com as avaliações e decisões anteriores.
32. O jogador pode assumir decisões controversas, mas não pode apagar o histórico que explica suas consequências.
33. A emissão na fonte e a exposição territorial são responsabilidades distintas.
34. O Sistema 04 fornece dados de circulação e estimativas de geração de impactos associados à mobilidade; o Sistema 07 avalia sua distribuição e exposição territorial.
35. O Sistema 07 não deverá duplicar modelos de geração de ruído ou emissões pertencentes aos sistemas de origem.
36. Áreas de influência podem atravessar fronteiras administrativas.
37. Fronteiras administrativas identificam jurisdições e responsabilidades, mas não limitam artificialmente a análise dos impactos.
38. Benefícios e impactos podem ocorrer em municípios diferentes.
39. A demonstração da Fase 3 deverá validar a comparação de alternativas de implantação antes da decisão administrativa.
40. O Sistema 07 consome informações econômicas produzidas pelos domínios responsáveis, sem assumir a propriedade dos modelos econômicos.
41. Resultados indisponíveis não podem ser substituídos por valores inventados ou apresentados como medições reais.
42. A primeira demonstração jogável deverá validar a integração entre os sistemas antes de exigir modelos ambientais avançados.

# 23. QUESTÕES EM ABERTO

As diretrizes de produto e arquitetura deixam em aberto os seguintes pontos.
- Fórmulas definitivas de propagação sonora.
- Modelos definitivos de dispersão atmosférica.
- Coeficientes de emissão.
- Limites ambientais regionais.
- Precisão física dos modelos.
- Formatos finais de integração.
- Estruturas definitivas de dados.
- Parâmetros de desempenho.
- Regras legais específicas de licenciamento.

Esses elementos deverão ser pesquisados, especificados e aprovados nas etapas correspondentes.

A referência territorial permanece transversal aos 13 sistemas.

As questões abaixo exigem estudo, prototipagem ou decisão técnica futura.

1. Qual será o modelo genérico de representação de fonte, receptor e via de impacto?
2. Como representar múltiplas áreas de influência para uma mesma intervenção?
3. Quais métodos espaciais serão utilizados em cada dimensão?
4. Como estabelecer linha de base e cenário sem intervenção em uma cidade em constante transformação?
5. Como separar efeitos atribuíveis a uma intervenção de mudanças que ocorreriam independentemente dela?
6. Como combinar impactos cumulativos sem dupla contagem?
7. Como calcular significância sem criar uma pontuação artificialmente precisa?
8. Como representar incerteza e qualidade dos dados de forma compreensível?
9. Como integrar indicadores de mobilidade e infraestrutura sem duplicar cálculos?
10. Quais impactos ambientais serão simulados e quais serão apenas estimados por aproximação?
11. Como modelar sombra, insolação e ventilação considerando terreno e geometria dos edifícios?
12. Como representar ruído e dispersão de emissões com custo computacional aceitável?
13. Como considerar diferenças de exposição entre grupos sem antecipar toda a simulação individual?
14. Como avaliar pressão sobre equipamentos públicos sem implementar um modelo completo de cada serviço?
15. Como representar impactos regionais que atravessam limites municipais?
16. Como preservar avaliações históricas quando os modelos e parâmetros evoluírem?
17. Quais categorias de avaliação serão exigidas pelo pacote USA?
18. Quais critérios serão configuráveis por jurisdição e quais serão genéricos?
19. Como integrar avaliações simplificadas e aprofundadas no mesmo fluxo?
20. Quais resultados poderão gerar condicionantes no Sistema 05 sem transformar o Sistema 07 em autoridade licenciadora?

21. Como identificar entradas e versões de cada modelo para invalidar resultados sem perder dependências indiretas?
22. Como vincular a fotografia de uma decisão às revisões seguintes sem depender do cache?
23. Como representar lacunas de cobertura nas divisas e evitar dupla contagem de receptores entre escalas?
24. Quais unidades, períodos e incertezas devem acompanhar os dados de fonte para permitir estimativas de exposição?
25. Quais dimensões ausentes impedem uma conclusão em cada tipo de avaliação parcial?

Nenhuma dessas questões precisa ser artificialmente encerrada neste documento.

As decisões devem ser tomadas quando houver dependências concretas e evidência suficiente.

# 24. SÍNTESE

O Sistema 07 é responsável por revelar as consequências territoriais das transformações urbanas.

Ele conecta intervenções a receptores, identifica vias de impacto, avalia efeitos e acompanha sua evolução ao longo do tempo.

Seu papel não é impedir o crescimento nem aprovar automaticamente qualquer projeto.

Seu papel é tornar as consequências compreensíveis.

Um empreendimento pode gerar empregos e, simultaneamente, aumentar a pressão sobre a mobilidade. Uma nova infraestrutura pode melhorar a acessibilidade e, ao mesmo tempo, estimular transformações territoriais. Um equipamento público pode beneficiar uma região e concentrar custos em outra.

O jogador deve conseguir enxergar essas relações, comparar alternativas e decidir como administrar os efeitos.

**Princípio final:**

> No Urbanworks, nenhuma transformação urbana acontece isoladamente. Toda intervenção se relaciona com um território existente, encontra pessoas e atividades, utiliza recursos e produz consequências. O Sistema 07 torna essas relações visíveis, mensuráveis e passíveis de gestão.
