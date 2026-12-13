# URBANWORKS — SISTEMA 10: RISCOS, DESASTRES E RECUPERAÇÃO

> **Base Unity.** Este documento define o domínio e mantém seu status de aprovação. Consulte o [plano operacional](../plano-operacional-de-desenvolvimento.md) para verificar o que existe em código. Nomes de tipos e operações aqui descrevem o modelo pretendido.

**Status:** Proposta de documento mestre de produto e arquitetura, sujeita a revisão e aprovação. As diretrizes aqui registradas ainda não constituem decisões aprovadas nem autorização de implementação.

**Fase prevista:** 3+, com evolução progressiva nas fases posteriores.
**Prioridade:** Baixa no planejamento atual.
**Pacote regional inicial:** USA.
**Sistemas diretamente relacionados:** 01, 02, 03, 04, 05, 06, 07, 08, 09, 11, 12 e 13.

**Referências:**
- [Visão geral dos sistemas](00-visao-geral.md).
- [Sistema 01 — Ciclo de Vida das Construções](01-ciclo-de-vida-das-construcoes.md).
- [Sistema 02 — Gestão Fundiária e Parcelas](02-gestao-fundiaria-e-parcelas.md).
- [Sistema 03 — Lot Layout e implantação](03-lot-layout-e-implantacao.md).
- [Sistema 04 — Mobilidade e Transporte](04-mobilidade-e-transporte.md).
- [Sistema 05 — Obras e Licenciamento](05-obras-e-licenciamento.md).
- [Sistema 06 — Infraestrutura e Serviços Urbanos](06-infraestrutura-e-servicos-urbanos.md).
- [Sistema 07 — Impacto de Vizinhança](07-impacto-de-vizinhanca.md).
- [Sistema 08 — Patrimônio e preservação](08-patrimonio-e-preservacao.md).
- [Sistema 09 — Propriedade e Agentes Urbanos](09-propriedade-e-agentes-urbanos.md).
- [Sistema 11 — Histórico e Memória Urbana](11-historico-e-memoria-urbana.md).
- [Sistema 12 — Eventos e Integração entre Sistemas](12-eventos-e-integracao-entre-sistemas.md).
- [Sistema 13 — Simulação Multiescala](13-simulacao-multiescala.md).
- [ADR 0002 — Terreno real](../decisoes/0002-terreno-real.md).
- [ADR 0003 — Desempenho e escalabilidade](../decisoes/0003-desempenho-e-escalabilidade.md).
- [ADR 0004 — Pacote regional USA](../decisoes/0004-pacote-usa.md).
- [Arquitetura territorial e integração regional](../referencias/arquitetura-territorial-e-integracao-regional.md).
- [Matriz de propriedade de dados, responsabilidades e tempo](../referencias/matriz-de-propriedade-de-dados.md).

---

# 1. IDENTIDADE E PROPÓSITO

O Sistema 10 — Riscos, Desastres e Recuperação — representa a exposição do território a ameaças, a possibilidade de ocorrência de eventos adversos, os danos produzidos, a resposta da cidade e a recuperação das áreas afetadas.

Uma cidade não está sujeita apenas às consequências de suas decisões cotidianas. Ela também enfrenta acontecimentos que podem interromper serviços, danificar construções, comprometer redes, deslocar moradores, interromper atividades econômicas e exigir decisões extraordinárias do poder público.

Exemplos:

- Uma chuva intensa provoca alagamentos em áreas impermeabilizadas.
- Uma inundação compromete residências, estabelecimentos e vias.
- Um incêndio atinge uma edificação e ameaça construções vizinhas.
- Um deslizamento afeta uma encosta ocupada e interrompe uma via.
- Um terremoto danifica construções e redes de infraestrutura.
- Uma tempestade derruba árvores, interrompe energia e bloqueia ruas.
- Uma falha industrial provoca contaminação e exige isolamento territorial.
- Uma onda de calor pressiona a saúde pública, a energia e o abastecimento.
- Uma falha de infraestrutura desencadeia interrupções em outros serviços.
- Um evento aparentemente localizado produz efeitos em vários municípios.

O sistema deverá permitir que o jogador compreenda:

- Quais ameaças existem no território.
- Onde estão as áreas potencialmente afetadas.
- Quais pessoas, construções, atividades e infraestruturas estão expostas.
- Quais fatores tornam determinados locais mais vulneráveis.
- Qual é a probabilidade ou frequência estimada de eventos.
- Quais danos podem ocorrer.
- Como os efeitos se propagam.
- Quais recursos estão disponíveis para resposta.
- Como priorizar atendimento e proteção.
- Quanto tempo a recuperação poderá exigir.
- Quais áreas permanecem vulneráveis depois da recuperação.
- Como decisões anteriores alteraram a capacidade de enfrentar novos eventos.

**Princípio central:**

> Um desastre não é apenas o evento que acontece. É o resultado da interação entre uma ameaça, um território exposto, suas vulnerabilidades e sua capacidade de prevenção, resposta e recuperação.

O sistema não deve transformar todo acontecimento adverso em uma punição arbitrária. Deve representar consequências coerentes com as características do território, com as condições existentes e com as decisões tomadas.

# 2. OBJETIVOS DO SISTEMA

O Sistema 10 deverá:

1. Representar ameaças naturais, tecnológicas e outras categorias pertinentes ao pacote regional.
2. Avaliar riscos antes da ocorrência de um evento.
3. Identificar áreas, populações, construções e serviços expostos.
4. Considerar vulnerabilidade física, territorial, social e operacional.
5. Representar a capacidade de prevenção e preparação.
6. Simular ocorrências com intensidade, duração, abrangência e evolução.
7. Estimar danos físicos e interrupções funcionais.
8. Representar efeitos secundários e em cascata.
9. Integrar serviços de emergência, mobilidade e infraestrutura.
10. Permitir alertas, evacuação, isolamento, resgate e assistência.
11. Representar desabrigamento e deslocamento temporário ou permanente.
12. Administrar a recuperação física e funcional do território.
13. Acompanhar custos, recursos, prazos e prioridades de recuperação.
14. Permitir reconstrução, adaptação e redução de vulnerabilidades futuras.
15. Preservar a memória dos eventos, danos, decisões e consequências.
16. Permitir comparar políticas preventivas e estratégias de resposta.
17. Representar incerteza e limitações dos modelos.
18. Continuar funcionando em escalas territoriais diferentes, sem depender da câmera.

# 3. ESCOPO E FRONTEIRAS DE RESPONSABILIDADE

## 3.1. Pertence ao Sistema 10

- Catálogo e classificação de ameaças.
- Avaliação de risco.
- Análise de exposição e vulnerabilidade.
- Identificação de áreas críticas.
- Preparação e prevenção de desastres.
- Planejamento de contingência.
- Geração e evolução de ocorrências.
- Avaliação de danos causados por eventos.
- Coordenação lógica de resposta emergencial.
- Priorização de áreas e ativos afetados.
- Necessidades de evacuação e abrigo.
- Acompanhamento de interrupções decorrentes de desastres.
- Avaliação de efeitos em cascata.
- Recuperação territorial.
- Priorização de reconstrução e restauração.
- Avaliação de risco residual.
- Comparação entre cenários de prevenção e recuperação.
- Registro das consequências e integração com a memória urbana.

## 3.2. Não pertence ao Sistema 10

| Responsabilidade | Sistema responsável |
|---|---|
| Geometria e implantação de lotes | Sistemas 02 e 03 |
| Estado físico e ciclo de vida das construções | Sistema 01 |
| Geração de tráfego e funcionamento da mobilidade | Sistema 04 |
| Obras, licenciamento e processos de reconstrução | Sistema 05 |
| Redes, drenagem, abastecimento, energia e falhas de infraestrutura | Sistema 06 |
| Avaliação de impactos territoriais e exposição a efeitos urbanos | Sistema 07 |
| Patrimônio e restrições de preservação | Sistema 08 |
| Titularidade, propriedade, contratos e agentes | Sistema 09 |
| Memória histórica persistente | Sistema 11 |
| Mensageria e integração entre sistemas | Sistema 12 |
| Resolução e agregação multiescala | Sistema 13 |

O Sistema 10 utiliza informações produzidas por esses domínios e registra os resultados que pertencem à sua responsabilidade.

Não deve recriar a física de drenagem, o modelo de tráfego, a condição estrutural das edificações ou o funcionamento das redes de infraestrutura.

## 3.3. Risco não é impacto de vizinhança

Os Sistemas 07 e 10 podem tratar de exposição, consequências e distribuição territorial de efeitos, mas possuem finalidades diferentes.

- **Sistema 07:** avalia consequências territoriais de atividades e intervenções, inclusive em condições normais de operação.
- **Sistema 10:** avalia ameaças, risco de eventos adversos, danos e capacidade de recuperação.

Uma indústria pode produzir ruído e emissões durante sua operação normal, assunto do Sistema 07. Um acidente industrial que provoque contaminação e exija isolamento territorial pertence ao Sistema 10.

Uma área pode sofrer exposição ambiental crônica sem que tenha ocorrido um desastre.

Um evento extremo pode produzir consequências que serão posteriormente avaliadas pelo Sistema 07, mas sua resposta e recuperação pertencem ao Sistema 10.

## 3.4. Risco não é falha de infraestrutura

O Sistema 06 representa ativos, redes, capacidade, condição, operação e falhas.

O Sistema 10 pode utilizar esses dados para avaliar consequências e coordenar a resposta.

Exemplo:

1. Uma tubulação apresenta deterioração.
2. O Sistema 06 avalia a condição e a probabilidade de falha.
3. O Sistema 10 pode utilizar essa informação para avaliar o risco territorial associado.
4. Caso ocorra rompimento, o Sistema 06 registra a falha física e operacional.
5. O Sistema 10 avalia os danos, a exposição e as necessidades de resposta.
6. Os sistemas responsáveis executam manutenção, reparo ou reconstrução.

Uma falha cotidiana não deve ser automaticamente classificada como desastre.

# 4. MODELO CONCEITUAL DO RISCO

O sistema deve distinguir cinco dimensões fundamentais.

## 4.1. Ameaça (Hazard)

Fenômeno ou processo com potencial de causar danos.

Exemplos:

- Chuva intensa.
- Inundação.
- Incêndio.
- Movimento de massa.
- Terremoto.
- Tempestade severa.
- Onda de calor.
- Frio extremo.
- Seca.
- Acidente industrial.
- Contaminação.
- Colapso de infraestrutura.

A ameaça possui características próprias, como:

- Tipo.
- Intensidade.
- Duração.
- Frequência.
- Probabilidade.
- Abrangência espacial.
- Velocidade de evolução.
- Potencial destrutivo.

Ameaças diferentes exigem modelos diferentes. Não se deve tentar representar todos os fenômenos com uma fórmula universal.

## 4.2. Exposição

Representa o que está localizado em uma área potencialmente atingida.

Exemplos:

- População.
- Domicílios.
- Construções.
- Estabelecimentos.
- Equipamentos públicos.
- Hospitais.
- Escolas.
- Vias.
- Redes de infraestrutura.
- Ativos econômicos.
- Patrimônio protegido.

Uma área pode possuir uma ameaça elevada e exposição pequena.

Outra área pode possuir ameaça moderada, mas concentrar grande quantidade de pessoas e ativos.

A exposição não é sinônimo de vulnerabilidade.

## 4.3. Vulnerabilidade

Representa a propensão de um elemento exposto a sofrer danos ou perder sua capacidade funcional.

Pode envolver:

**Vulnerabilidade física**
- Tipo construtivo.
- Materiais.
- Idade e condição.
- Altura e configuração.
- Resistência estrutural.
- Implantação no terreno.
- Proteções existentes.

**Vulnerabilidade territorial**
- Declividade.
- Proximidade de cursos d'água.
- Ocupação de áreas suscetíveis.
- Condições de acesso.
- Densidade.
- Dependência de infraestrutura.

**Vulnerabilidade social**
- Capacidade de evacuação.
- Dependência de serviços.
- Condições de mobilidade.
- Recursos disponíveis para recuperação.
- Dificuldade de acesso à assistência.
- Dependência de equipamentos públicos.

**Vulnerabilidade operacional**
- Dependência de energia.
- Dependência de abastecimento.
- Ausência de rotas alternativas.
- Falta de redundância.
- Concentração de serviços essenciais.

Essas dimensões devem ser desenvolvidas progressivamente. A existência de uma categoria conceitual não exige que todos os seus atributos sejam simulados desde a primeira fase.

## 4.4. Capacidade de resposta e resiliência

Representa a capacidade do território e de suas instituições de:

- Antecipar eventos.
- Preparar recursos.
- Reduzir danos.
- Manter serviços essenciais.
- Responder a emergências.
- Recuperar funções.
- Adaptar-se a riscos futuros.

A resiliência não deve ser reduzida a um atributo único e abstrato de cada município.

Ela resulta de condições físicas, institucionais, econômicas, sociais e operacionais.

## 4.5. Risco

O risco combina ameaça, exposição, vulnerabilidade e capacidade de resposta.

Uma formulação conceitual possível é:

`Risco = f(Ameaça, Exposição, Vulnerabilidade, Capacidade de resposta)`

Essa expressão não é uma fórmula matemática aprovada.

O modelo definitivo deverá ser específico por categoria de ameaça e considerar a qualidade dos dados e a incerteza das estimativas.

Não apresentar uma pontuação genérica como se fosse uma probabilidade científica exata.

# 5. CLASSIFICAÇÃO DAS AMEAÇAS

O catálogo deve admitir categorias diferentes, sem presumir que todos os tipos serão simulados com a mesma profundidade.

## 5.1. Ameaças hidrometeorológicas

- Chuvas intensas.
- Tempestades.
- Inundações fluviais.
- Inundações pluviais.
- Enxurradas.
- Alagamentos.
- Tempestades de vento.
- Tornados.
- Furacões e ciclones, conforme região.
- Ondas de calor.
- Ondas de frio.
- Nevascas e gelo, conforme região.
- Secas.

## 5.2. Ameaças geológicas e geotécnicas

- Deslizamentos.
- Desmoronamentos.
- Erosão.
- Instabilidade de encostas.
- Subsidência.
- Colapso de cavidades.
- Terremotos.
- Liquefação do solo, quando aplicável.
- Instabilidade de fundações.

## 5.3. Ameaças relacionadas a incêndios

- Incêndios em edificações.
- Incêndios em áreas comerciais e industriais.
- Incêndios florestais.
- Incêndios em vegetação urbana.
- Propagação entre construções.
- Incêndios associados a falhas de infraestrutura.

## 5.4. Ameaças tecnológicas e industriais

- Vazamentos.
- Explosões.
- Contaminação química.
- Contaminação ambiental.
- Acidentes industriais.
- Acidentes em instalações de armazenamento.
- Rompimento de estruturas de contenção.
- Falhas de sistemas críticos.
- Acidentes de transporte com substâncias perigosas.

## 5.5. Ameaças sanitárias e biológicas

A categoria poderá contemplar:

- Contaminação de água.
- Contaminação de alimentos.
- Surtos localizados.
- Emergências sanitárias.
- Eventos epidemiológicos.
- Exposição a agentes biológicos.

A profundidade desses modelos deverá ser avaliada conforme a proposta de produto, a disponibilidade de dados e a sensibilidade do tema.

O sistema não precisa simular individualmente doenças ou processos clínicos para representar pressão sobre serviços e efeitos territoriais.

## 5.6. Ameaças compostas e encadeadas

Alguns eventos podem ocorrer simultaneamente ou desencadear outros.

Exemplos:

- Tempestade provoca inundação e queda de energia.
- Inundação compromete estação de bombeamento.
- Deslizamento bloqueia acesso a um hospital.
- Terremoto danifica redes e construções.
- Incêndio industrial produz contaminação e evacuação.
- Seca reduz disponibilidade hídrica e pressiona abastecimento e geração de energia.

O sistema deverá permitir eventos compostos sem presumir que todos os fenômenos sejam simulados por um único modelo.

# 6. REPRESENTAÇÃO ESPACIAL E TERRITORIAL

## 6.1. Áreas de ameaça

Uma ameaça pode afetar uma área contínua, múltiplas áreas ou uma rede de elementos.

O sistema deverá admitir representações espaciais apropriadas a cada fenômeno:

- Polígonos de suscetibilidade.
- Superfícies de intensidade.
- Corredores de propagação.
- Áreas de inundação.
- Faixas de isolamento.
- Zonas de evacuação.
- Áreas de queda de serviços.
- Áreas de atendimento emergencial.

A geometria da área de ameaça não deve ser confundida com a geometria administrativa, fundiária ou de implantação.

## 6.2. Terreno e relevo

O Sistema 10 deverá consumir informações do terreno disponibilizadas pela arquitetura territorial e pelo `ITerrain`.

O ADR 0002 estabelece a evolução da representação do terreno.

A relação com riscos geológicos, hidrológicos e de incêndio deverá considerar progressivamente:

- Elevação.
- Declividade.
- Direção de escoamento.
- Depressões.
- Bacias de contribuição.
- Características do solo, quando disponíveis.
- Cobertura vegetal.
- Impermeabilização.
- Intervenções humanas.

Não assumir que o terreno é plano nem que uma única cota representa todas as condições de implantação.

O Sistema 10 não deve substituir o modelo de terreno ou manter uma cópia independente de suas propriedades.

## 6.3. Continuidade territorial

Os fenômenos físicos não respeitam limites administrativos.

Uma inundação pode atingir mais de um município. Uma fumaça pode atravessar fronteiras. Uma interrupção de energia pode afetar uma região inteira.

O sistema deve avaliar a área física afetada independentemente da jurisdição responsável.

A autoridade administrativa, a responsabilidade pelo atendimento e a competência de cada governo são dimensões separadas.

A arquitetura territorial deverá permitir:

- Ocorrências em um único município.
- Ocorrências que atingem vários municípios.
- Coordenação regional.
- Apoio entre administrações.
- Áreas externas com simulação agregada.

Tiles são unidades técnicas de processamento e apresentação, não unidades de risco ou jurisdição.

# 7. AVALIAÇÃO E MONITORAMENTO DE RISCOS

A avaliação de risco deverá existir antes da ocorrência de um desastre.

O jogador precisa conhecer condições perigosas e tomar decisões preventivas.

| Informação | Significado |
|---|---|
| Suscetibilidade | Onde o fenômeno pode ocorrer |
| Cenário | O que aconteceria sob condições hipotéticas |
| Previsão | O que o modelo estima |
| Alerta | Comunicação de situação relevante |
| Ocorrência | Fenômeno efetivamente produzido |
| Dano estimado | Avaliação preliminar |
| Dano confirmado | Resultado consolidado pelo domínio responsável |

Ao revisar uma decisão, comparar a informação disponível naquele instante com a ocorrência posterior. Preservar o cenário, a data, a origem e as incertezas de cada avaliação.

## 7.1. Mapeamento de suscetibilidade

O sistema poderá identificar áreas com maior propensão a determinados fenômenos.

Exemplos:

- Áreas baixas sujeitas a inundação.
- Encostas com declividade elevada.
- Áreas com histórico de instabilidade.
- Regiões com exposição a incêndios.
- Áreas próximas de instalações de risco.
- Áreas sujeitas a calor extremo.

Suscetibilidade não é certeza de ocorrência.

Uma área suscetível pode não sofrer um evento durante muitos anos.

## 7.2. Avaliação de risco por cenário

O jogador deverá poder analisar cenários diferentes.

Exemplos:

- Chuva de intensidade moderada.
- Chuva intensa.
- Evento extremo.
- Incêndio em determinada região.
- Interrupção prolongada de energia.
- Falha de infraestrutura crítica.

Os cenários devem permitir comparação entre condições atuais e alternativas de intervenção.

## 7.3. Períodos de recorrência e probabilidade

Quando houver suporte de dados adequado, o sistema poderá utilizar períodos de recorrência ou probabilidades anuais.

Esses conceitos precisam ser apresentados corretamente.

Um evento associado a determinado período de recorrência não significa que ocorrerá apenas uma vez naquele intervalo.

A probabilidade de ocorrência deverá ser diferenciada de:

- Previsão de curto prazo.
- Alerta meteorológico.
- Histórico de eventos.
- Frequência observada.
- Cenário hipotético.

Os parâmetros regionais deverão definir convenções e fontes de referência quando aplicáveis.

## 7.4. Incerteza

As estimativas de risco não devem ser apresentadas como verdades absolutas.

O sistema deverá distinguir:

- Dados observados.
- Dados históricos.
- Dados estimados.
- Dados derivados de modelos.
- Dados ausentes.
- Cenários hipotéticos.

Cada avaliação deverá indicar limitações relevantes.

A falta de dados não autoriza inventar resultados.

## 7.5. Avaliações persistentes

É necessário distinguir:

- Resultado temporário de cálculo.
- Cache de avaliação.
- Avaliação persistida.
- Cenário comparativo.
- Snapshot utilizado em uma decisão.
- Registro histórico de risco.

A invalidação de um cache não deve apagar avaliações utilizadas em decisões anteriores.

Uma alteração nos parâmetros do modelo não deve reescrever silenciosamente o risco histórico conhecido pelo jogador.

# 8. PREVENÇÃO E REDUÇÃO DE RISCO

O Sistema 10 deverá permitir que o jogador intervenha antes que um evento aconteça.

Exemplos de medidas:

**Planejamento territorial**
- Restringir ocupação em áreas perigosas.
- Preservar áreas de retenção.
- Criar zonas de proteção.
- Reduzir adensamento em áreas críticas.
- Evitar equipamentos essenciais em locais de alta exposição.

**Infraestrutura**
- Ampliar drenagem.
- Criar reservatórios e áreas de retenção.
- Melhorar redundância de abastecimento.
- Proteger instalações críticas.
- Reforçar redes e equipamentos.

**Construções**
- Reforçar estruturas.
- Adaptar edificações.
- Elevar componentes vulneráveis.
- Melhorar proteção contra incêndio.
- Aplicar padrões construtivos adequados ao risco.

**Preparação institucional**
- Criar planos de contingência.
- Reservar recursos emergenciais.
- Treinar equipes.
- Estabelecer rotas de evacuação.
- Definir abrigos.
- Preparar centros de coordenação.

**Proteção ambiental**
- Preservar vegetação.
- Recuperar áreas de drenagem.
- Reduzir erosão.
- Proteger margens e encostas.
- Recuperar áreas degradadas.

As medidas devem produzir efeitos coerentes com o fenômeno e com suas limitações.

Uma obra de drenagem pode reduzir alagamentos locais, mas não eliminar todos os riscos de inundação de uma bacia.

Uma contenção pode reduzir instabilidade em uma área, mas exigir manutenção e monitoramento.

Uma medida preventiva não deve ser tratada como proteção absoluta.

# 9. CICLO DE VIDA DE UM DESASTRE

O sistema deverá representar o ciclo completo de um evento adverso.

## 9.1. Condição de risco

Existe uma ameaça potencial, com exposição e vulnerabilidade identificáveis.

Nenhum desastre precisa acontecer para que o risco seja relevante.

## 9.2. Preparação

O território possui ou desenvolve recursos, planos, alertas e capacidades de resposta.

## 9.3. Alerta e previsão

Informações indicam possibilidade de ocorrência ou agravamento.

O sistema poderá apresentar:

- Área potencialmente atingida.
- Intensidade estimada.
- Nível de confiança.
- Janela temporal estimada.
- População potencialmente exposta.
- Serviços que podem ser afetados.

Previsão não é confirmação de desastre.

## 9.4. Ocorrência

Um evento efetivamente acontece.

A ocorrência deve possuir identidade própria, categoria, localização, período, intensidade e estado.

## 9.5. Evolução

O evento pode:

- Aumentar de intensidade.
- Diminuir.
- Expandir sua área.
- Mudar de direção.
- Produzir eventos secundários.
- Atingir novas áreas.
- Encerrar-se.

## 9.6. Resposta emergencial

A cidade mobiliza recursos para reduzir danos, proteger pessoas e restabelecer serviços essenciais.

## 9.7. Estabilização

A ameaça imediata foi controlada ou deixou de produzir novos danos relevantes.

Isso não significa que a área esteja recuperada.

## 9.8. Recuperação

O território inicia reparos, restauração de serviços, reassentamento, reconstrução e adaptação.

## 9.9. Encerramento operacional

As ações de recuperação correspondentes foram concluídas ou transferidas para programas de longo prazo.

O encerramento não apaga o histórico do desastre nem garante que todos os danos tenham sido revertidos.

**Regra fundamental:** ocorrência, resposta, estabilização e recuperação são estados conceituais diferentes. Não devem ser comprimidos em um único indicador de desastre ativo/inativo.

# 10. MODELOS DE EVENTOS E DANOS

Cada categoria de ameaça deverá possuir modelo próprio de geração e evolução.

O sistema deverá evitar um modelo genérico que apenas sorteie um número de edifícios destruídos.

## 10.1. Inundação

A representação poderá evoluir por:

- Precipitação.
- Escoamento superficial.
- Condições de drenagem.
- Capacidade de retenção.
- Elevação do terreno.
- Áreas impermeabilizadas.
- Proximidade de cursos d'água.
- Duração e intensidade do evento.

Os modelos físicos e operacionais de drenagem pertencem ao Sistema 06.

O Sistema 10 consome resultados relevantes para estimar áreas atingidas, profundidade ou intensidade de exposição e consequências.

Diferenciar:

- Alagamento localizado.
- Inundação fluvial.
- Enxurrada.
- Acúmulo de água por falha de drenagem.
- Inundação costeira, quando aplicável.

Não tratar todas essas ocorrências como o mesmo fenômeno.

## 10.2. Incêndio

O sistema poderá considerar:

- Local de início.
- Material e características da construção.
- Condições ambientais.
- Disponibilidade de água.
- Acesso de emergência.
- Proximidade de outras edificações.
- Barreiras físicas.
- Condições de propagação.

A propagação deverá respeitar o modelo de ameaça escolhido e a disponibilidade de dados.

O Sistema 01 registra danos e condições físicas das construções. O Sistema 10 representa o evento e suas consequências territoriais.

## 10.3. Deslizamento e instabilidade de encostas

Poderá considerar:

- Declividade.
- Condições do terreno.
- Precipitação.
- Drenagem.
- Intervenções de corte e aterro.
- Cobertura vegetal.
- Ocupação.
- Histórico de instabilidade.

O sistema deverá distinguir suscetibilidade, instabilidade detectada e ocorrência efetiva.

## 10.4. Terremotos

Poderá considerar:

- Intensidade estimada na região.
- Características do solo.
- Tipologia construtiva.
- Idade e condição dos edifícios.
- Padrões construtivos regionais.
- Vulnerabilidade das redes.
- Concentração de população e equipamentos.

Não é necessário simular cada interação estrutural em nível de engenharia para produzir uma representação territorial útil.

## 10.5. Tempestades e eventos severos

Poderão produzir:

- Danos em construções.
- Queda de árvores.
- Interrupção de energia.
- Bloqueio de vias.
- Falhas de telecomunicações.
- Alagamentos.
- Danos em equipamentos públicos.

O sistema deverá distinguir os danos físicos das interrupções operacionais.

## 10.6. Acidentes tecnológicos

Poderão envolver:

- Área de origem.
- Tipo de instalação.
- Natureza do incidente.
- Área de isolamento.
- Exposição potencial.
- Interrupção de atividades.
- Necessidade de evacuação.
- Contaminação e recuperação ambiental.

A profundidade do modelo dependerá do pacote regional e das decisões de produto.

# 11. DANOS E CONSEQUÊNCIAS

O sistema deverá distinguir diferentes tipos de consequência.

## 11.1. Danos físicos

- Destruição total.
- Dano estrutural.
- Dano parcial.
- Dano em instalações.
- Dano em fachadas e coberturas.
- Dano em equipamentos.
- Contaminação física.
- Perda de funcionalidade.

O dano físico pertence ao estado da entidade afetada, conforme seu sistema proprietário.

## 11.2. Danos funcionais

Uma construção pode permanecer fisicamente de pé, mas estar inutilizável.

Exemplos:

- Hospital sem energia.
- Escola interditada.
- Residência sem abastecimento.
- Estabelecimento sem acesso.
- Estação de transporte fora de operação.
- Instalação industrial isolada.

O sistema deverá distinguir condição física e capacidade de funcionamento.

## 11.3. Danos à infraestrutura

O Sistema 06 registra os ativos e as condições operacionais.

O Sistema 10 avalia a relação entre danos, interrupções e consequências territoriais.

Uma falha em um ativo pode afetar uma área muito maior que sua localização física.

## 11.4. Consequências sociais

Poderão incluir:

- Pessoas desalojadas.
- Pessoas desabrigadas.
- Evacuação.
- Interrupção de serviços essenciais.
- Separação temporária de domicílios.
- Perda de acesso a equipamentos públicos.
- Necessidade de assistência.
- Migração temporária ou permanente.

A representação populacional deverá respeitar o modelo agregado do Sistema 13.

Não é necessário criar agentes individuais para cada pessoa atingida.

Mesmo sem lesão física, uma família pode perder renda, ficar sem acesso ao emprego, deixar de conseguir pagar aluguel, depender de assistência ou mudar de bairro sem condições de retornar. Na Fase 5, considerar renda individual e familiar, vínculos de trabalho, moradia e acesso a serviços. A classe econômica isolada não determina como a família reagirá.

## 11.5. Consequências econômicas

Poderão incluir:

- Perda de ativos.
- Interrupção de atividade econômica.
- Custos emergenciais.
- Custos de reparação.
- Perda de arrecadação.
- Despesas públicas extraordinárias.
- Perda de produtividade.
- Redução temporária de oferta de serviços.

O Sistema 10 deverá produzir informações de danos e necessidades de recuperação.

Os modelos econômicos, financeiros, tributários, de crédito e de seguros pertencem aos domínios responsáveis.

Não criar uma segunda economia dentro do Sistema 10.

## 11.6. Danos indiretos e em cascata

Um evento pode produzir consequências além da área diretamente atingida.

Exemplos:

- Inundação interrompe energia.
- Falta de energia compromete bombeamento de água.
- Falta de água prejudica hospitais.
- Bloqueio viário impede atendimento emergencial.
- Interrupção de transporte dificulta acesso ao trabalho.
- Destruição de uma ponte isola bairros ou municípios.

O sistema deverá representar relações de dependência e propagação sem duplicar os modelos físicos dos sistemas de origem.

## 11.7. Risco e mercado imobiliário

Inundações recorrentes podem reduzir a atratividade e o valor dos imóveis, elevar despesas de manutenção e seguros, restringir crédito e contribuir para abandono. A pressão por investimentos públicos e a composição socioeconômica da área podem mudar. A intensidade e a direção dos efeitos dependem das condições locais e da percepção de risco.

O Sistema 10 fornece risco, ocorrências e estimativas de danos. O 09 identifica titulares, direitos, garantias e contratos. Economia estima preços e condições de crédito, Fiscal apura receitas e despesas, Ocupação Urbana informa disponibilidade e o 13 coordena a resolução.

## 11.8. Seguros e compensações

Dois prédios idênticos com o mesmo dano podem ter trajetórias de recuperação distintas. Para cada caso, considerar a existência de seguro, as ameaças cobertas, franquia, limite de indenização e perda parcial ou integral. Distinguir indenização, financiamento da reconstrução, assistência governamental e compensações públicas. Registrar a parcela sem recursos para recuperação. A avaliação de dano não autoriza pagamento automático. A divisão de responsabilidades financeiras permanece em investigação na questão 30.

# 12. RESPOSTA EMERGENCIAL

A resposta deve ser uma dimensão operacional própria.

Não basta registrar que a cidade sofreu um evento. O jogador precisa administrar o que acontece depois.

## 12.1. Recursos de resposta

Categorias possíveis:

- Bombeiros.
- Defesa civil.
- Atendimento médico emergencial.
- Hospitais e unidades de saúde.
- Polícia e segurança pública.
- Equipes de resgate.
- Equipes de manutenção de infraestrutura.
- Centros de coordenação.
- Abrigos temporários.
- Veículos e equipamentos.
- Suprimentos e materiais.
- Equipes de avaliação e inspeção.

A disponibilidade real e a competência de cada serviço dependerão do pacote regional e das estruturas institucionais configuradas.

Uma equipe pode estar disponível, mobilizada, em deslocamento, em atendimento, retornando, em manutenção ou indisponível. A existência de um equipamento público não garante atendimento imediato. O Sistema 04 informa acessibilidade e tempos de deslocamento, o 06 fornece a capacidade dos serviços e o 10 identifica necessidades e coordena demandas. A definição do responsável pelo registro único da alocação operacional permanece aberta.

## 12.2. Capacidade de atendimento

A existência de uma unidade de emergência não significa que toda a cidade esteja atendida.

O sistema poderá considerar:

- Quantidade de equipes.
- Capacidade operacional.
- Tempo de mobilização.
- Distância.
- Acessibilidade.
- Condições de circulação.
- Disponibilidade de equipamentos.
- Prioridades de atendimento.
- Demanda simultânea.

O Sistema 04 fornece as condições de mobilidade e circulação.

O Sistema 10 utiliza essas informações para avaliar a capacidade de resposta e a acessibilidade das equipes.

## 12.3. Priorização

Quando os recursos forem insuficientes, o sistema deverá representar a existência de demanda não atendida.

A demanda não pode desaparecer porque não há capacidade disponível.

A priorização poderá considerar:

- Risco imediato à vida.
- Quantidade de pessoas expostas.
- Gravidade dos danos.
- Importância de serviços essenciais.
- Vulnerabilidade dos grupos afetados.
- Possibilidade de agravamento.
- Acessibilidade e tempo de resposta.

As regras e prioridades institucionais deverão ser configuráveis.

O jogador poderá enfrentar escolhas difíceis, mas o sistema não deve ocultar as consequências de sua política de alocação.

## 12.4. Evacuação

A evacuação deverá considerar:

- Área de risco.
- População exposta.
- Rotas disponíveis.
- Capacidade de transporte.
- Tempo necessário.
- Destino seguro.
- Capacidade de abrigos.
- Pessoas com mobilidade reduzida ou necessidades específicas, quando representadas pelo modelo social.

A evacuação não deve ser tratada como simples remoção instantânea de população.

O sistema deverá representar, conforme a profundidade da simulação, pessoas evacuadas, pessoas que permanecem na área e necessidades de assistência.

## 12.5. Abrigos e alojamento temporário

O sistema poderá representar:

- Abrigos públicos.
- Centros comunitários.
- Instalações adaptadas temporariamente.
- Capacidade disponível.
- Ocupação.
- Condições de atendimento.
- Suprimentos.
- Acessibilidade.
- Tempo de permanência.

A existência de um abrigo não garante capacidade suficiente ou condições adequadas.

## 12.6. Isolamento e interdição

Áreas, construções ou infraestruturas poderão ser isoladas quando necessário.

A interdição operacional não deve ser confundida com demolição, desapropriação ou encerramento jurídico da propriedade.

O Sistema 10 registra a necessidade e a duração operacional do isolamento.

Os sistemas responsáveis tratam dos efeitos físicos, administrativos e patrimoniais.

**Responsabilidades na interdição:**

| Informação | Responsável |
|---|---|
| Ameaça e ocorrência | Sistema 10 |
| Necessidade de isolamento emergencial e sua duração operacional | Sistema 10 |
| Condição física da construção | Sistema 01 |
| Ato administrativo de interdição | Sistema 05 |
| Restrição de circulação | Sistema 04 |
| Disponibilidade operacional de serviços | Sistema 06 |
| Direitos e contratos afetados | Sistema 09 |
| Disponibilidade habitacional | Ocupação Urbana |
| Histórico das decisões | Sistema 11 |
| Distribuição das informações | Sistema 12 |

Um prédio pode estar fisicamente utilizável e administrativamente interditado, ou danificado antes de qualquer interdição formal. Condição física, isolamento operacional e ato administrativo não se confundem.

## 12.7. Integração com a Central de Decisões

**A gravidade de um desastre e a necessidade de intervenção do jogador são dimensões independentes.** A Governança verifica competência, delegação e protocolos regionais. O Sistema 10 apresenta área atingida, população exposta, recursos, alternativas e consequências. A Central reúne as pendências conforme as seções 6.10 a 6.12 da matriz.

| Acontecimento | Nível |
|---|---|
| Incêndio residencial comum | Automático (Nível 4) |
| Queda de árvore bloqueando rua | Automático (Nível 4) |
| Alerta meteorológico | Notificação (Nível 3) |
| Capacidade hospitalar próxima do limite | Notificação ou decisão (Nível 3 ou 2) |
| Necessidade de recursos extraordinários | Decisão pendente (Nível 2) |
| Evacuação prevista em protocolo | Automático (Nível 4) |
| Evacuação extraordinária que exige intervenção do jogador | Pausa obrigatória (Nível 1) |
| Reconstrução/reassentamento de bairro | Nível 2 ou 1, conforme urgência |

O nível 4 representa registro silencioso da execução prevista em protocolo. Uma ocorrência pode gerar separadamente um alerta ou uma decisão extraordinária. Na oposição, o jogador acompanha, fiscaliza e propõe medidas dentro das suas competências. O comando da Defesa Civil permanece com a autoridade competente.

## 12.8. Coordenação regional

Cada município exerce suas competências locais. A autoridade regional coordena apenas as atribuições previstas no regime aplicável. Considerar acordos de assistência entre municípios, compartilhamento de equipes e equipamentos, fundos regionais de emergência e repartição das responsabilidades pelos custos de atendimento e recuperação.

Em uma inundação no município A, hospitais de B recebem pacientes conforme o acordo e a capacidade disponível. C tem recursos, mas está fora do acordo. Sua participação depende de negociação ou de obrigação regional. Uma ambulância de B mobilizada para A deixa de constar como disponível em B até sua liberação. Registrar origem, destino, período de mobilização e responsável pelo custo.

# 13. RECUPERAÇÃO E RECONSTRUÇÃO

A recuperação não deve ser representada como um botão que restaura automaticamente tudo ao estado anterior.

Um desastre pode produzir mudanças permanentes no território.

## 13.1. Dimensões da recuperação

**Recuperação física**
- Reparação de construções.
- Reconstrução de edificações.
- Restauração de infraestrutura.
- Recuperação de vias.
- Remoção de resíduos e escombros.
- Recuperação ambiental.

**Recuperação funcional**
- Retorno de serviços.
- Restabelecimento de acesso.
- Reabertura de equipamentos.
- Retomada de atividades econômicas.
- Restabelecimento de redes.

**Recuperação social**
- Retorno de moradores.
- Reassentamento.
- Apoio a famílias.
- Recuperação de serviços comunitários.
- Reconstituição de condições de moradia.

**Recuperação econômica**
- Retomada de atividades.
- Recuperação de ativos.
- Reorganização de serviços.
- Custos públicos e privados.
- Reativação de empregos e fluxos econômicos.

**Recuperação institucional**
- Reposição de recursos.
- Revisão de planos.
- Avaliação de desempenho.
- Aprendizado institucional.
- Atualização de protocolos.

## 13.2. Reparar, reconstruir ou adaptar

O sistema deverá permitir que o jogador avalie alternativas.

- Reparar a construção danificada.
- Reconstruir no mesmo local.
- Reconstruir com padrão mais resistente.
- Adaptar a edificação.
- Alterar a implantação.
- Remover definitivamente a ocupação.
- Recuperar o terreno.
- Transformar o uso do local.
- Reassentar os ocupantes em outra área.

A decisão depende da condição física, do risco residual, das restrições territoriais e das regras administrativas.

## 13.3. Relação com o Sistema 01

O Sistema 01 mantém a identidade e o ciclo de vida físico das construções.

O Sistema 10 não deve alterar diretamente a entidade `Building` sem passar pelas operações e regras do domínio responsável.

A integração deverá distinguir:

- Dano que não altera a identidade da construção.
- Interdição temporária.
- Reparação.
- Reforma.
- Reconstrução.
- Demolição.
- Substituição por uma nova construção.

A regra de identidade do Sistema 01 permanece válida: reconstrução após demolição cria uma nova identidade física.

O Sistema 10 fornece a origem e as consequências do dano, enquanto o Sistema 01 representa o resultado no ciclo de vida da edificação.

## 13.4. Relação com o Sistema 05

A reconstrução pode exigir:

- Projeto.
- Licenciamento.
- Autorização.
- Inspeção.
- Condicionantes.
- Execução de obra.
- Conclusão.

O Sistema 05 administra esses processos.

O Sistema 10 acompanha a necessidade territorial de recuperação, mas não substitui o processo administrativo.

## 13.5. Recuperação com redução de risco

Reconstruir exatamente como antes pode reproduzir a vulnerabilidade que contribuiu para o desastre.

O sistema deverá permitir que o jogador escolha entre:

- Recuperar a condição anterior.
- Melhorar a resistência.
- Alterar a implantação.
- Reforçar infraestrutura.
- Restringir ocupação.
- Preservar áreas de risco.
- Reassentar a população.
- Adotar uma solução territorial diferente.

O resultado deve atualizar a avaliação de risco futuro.

## 13.6. Recuperação incompleta

Nem toda área será recuperada integralmente.

Poderão existir:

- Construções abandonadas.
- Terrenos sem reconstrução.
- Serviços parcialmente restabelecidos.
- Atividades econômicas encerradas.
- População que não retorna.
- Áreas que passam a ter outro uso.
- Risco residual elevado.

A recuperação deve representar o estado real alcançado, e não presumir que toda cidade volta ao estado anterior.

# 14. PROPRIEDADE, OCUPAÇÃO E DESLOCAMENTO

Desastres podem afetar pessoas e direitos de maneira diferente.

O sistema deverá distinguir:

- Proprietário.
- Possuidor.
- Inquilino.
- Morador.
- Estabelecimento.
- Operador.
- Responsável pelo ativo.
- Autoridade pública.

O Sistema 09 é responsável pelas relações de propriedade, posse, uso, contratos e agentes.

Demografia mantém a identidade dos moradores e os vínculos demográficos. Ocupação Urbana informa o uso efetivo e a disponibilidade habitacional. Sua atribuição institucional continua em aberto na matriz. O Sistema 13 coordena a resolução e a transição entre representações agregadas e detalhadas.

O Sistema 10 registra a necessidade de evacuação, deslocamento, assistência e recuperação.

Exemplos:

- Uma família proprietária perde temporariamente o uso de sua residência.
- Um inquilino precisa ser realocado, embora o proprietário mantenha o ativo.
- Um estabelecimento interrompe atividades, mas o edifício permanece fisicamente utilizável.
- Um imóvel é reconstruído, mas seus antigos ocupantes não retornam.
- Uma área é removida da ocupação residencial por risco persistente.

A evacuação temporária não encerra automaticamente a ocupação, o contrato ou a propriedade.

A realocação permanente exige atualização das relações nos sistemas correspondentes.

O sistema não deve presumir que todos os ocupantes de uma construção são proprietários ou que todos os proprietários residem nela.

**Memória urbana e continuidade entre governos**

Exemplo de investigação futura com o Sistema 11:

| Ano | Acontecimento |
|---|---|
| 2032 | Primeira inundação registrada |
| 2034 | Estudo recomendou ampliação da drenagem |
| 2035 | Projeto rejeitado por restrição orçamentária |
| 2038 | Nova inundação |
| 2039 | Obras iniciadas |
| 2041 | Obras concluídas |
| 2045 | Nova ocorrência com danos reduzidos |

A mudança de governo preserva estudos, decisões e consequências anteriores. Esse histórico pode influenciar confiança institucional, percepção de risco, debates eleitorais, avaliação de políticas e valor imobiliário. Para avaliar a eficácia de uma obra, comparar também intensidade das ocorrências e exposição em cada período.

# 15. PATRIMÔNIO E ÁREAS PROTEGIDAS

Desastres podem atingir construções e áreas protegidas.

O Sistema 08 mantém as regras de proteção patrimonial e preservação.

O Sistema 10 registra danos, exposição e necessidades de recuperação.

A integração deverá permitir:

- Identificar bens protegidos atingidos.
- Avaliar danos em edifícios históricos.
- Registrar perda de elementos patrimoniais.
- Considerar restrições de intervenção.
- Avaliar alternativas de restauração.
- Registrar perda irreversível.
- Preservar evidências históricas.

A urgência de uma resposta emergencial pode exigir medidas excepcionais, mas não deve apagar a condição patrimonial ou o histórico do bem.

O pacote regional deverá definir regras legais e administrativas aplicáveis.

# 16. EFEITOS CUMULATIVOS, EVENTOS EM CASCATA E RISCO SISTÊMICO

O sistema deverá considerar que a vulnerabilidade pode resultar de dependências entre ativos e serviços.

Exemplos:

- Uma subestação abastece várias estações de bombeamento.
- Uma ponte é a única ligação entre bairros.
- Um hospital depende de energia, água e acesso viário.
- Uma estação de tratamento atende diferentes municípios.
- Uma área industrial concentra atividades de risco.
- Uma rede de drenagem recebe contribuição de várias zonas.

O sistema poderá representar:

- Dependências funcionais.
- Pontos únicos de falha.
- Redundância.
- Rotas alternativas.
- Capacidade de contingência.
- Interrupções encadeadas.
- Áreas isoladas.
- Recuperação interdependente.

A representação deverá evitar dupla contagem de danos.

Uma interrupção de energia pode ser consequência de um dano físico em infraestrutura e, ao mesmo tempo, uma causa de interrupção de outros serviços. O sistema deverá manter essa cadeia causal sem contabilizar a mesma perda física diversas vezes.

**Cadeia causal e contabilidade**

Chuva intensa → sobrecarga da drenagem → alagamento de uma subestação → interrupção elétrica → interrupção comercial → queda de arrecadação.

O Sistema 10 conserva os vínculos causais. O 06 registra o desempenho da rede, Economia apura a redução de atividade e Fiscal apura a variação da receita. Distinguir dano físico direto, perda operacional, perda econômica indireta, despesa pública, transferência financeira e custo de recuperação. Antes de consolidar, conferir ativo, ocorrência, período e perspectiva. Uma indenização transfere recursos e não acrescenta um segundo dano físico ao mesmo ativo.

# 17. INTEGRAÇÃO ENTRE OS SISTEMAS

| Sistema | Integração com o Sistema 10 |
|---|---|
| 01 — Construções | Recebe eventos e danos relevantes; representa condição física, reparação, demolição e reconstrução. O ato de interdição pertence ao 05 (seção 12.6). |
| 02 — Gestão fundiária | Fornece parcelas e relações territoriais; recebe informações sobre áreas atingidas e restrições decorrentes da recuperação. |
| 03 — Lot Layout | Fornece implantação e ocupação física do lote; recebe restrições e necessidades de adaptação. |
| 04 — Mobilidade | Fornece circulação, acessibilidade e condições de rotas; recebe interdições e demandas emergenciais. |
| 05 — Obras e licenciamento | Administra processos de reparação, reconstrução e intervenções de recuperação. |
| 06 — Infraestrutura | Fornece redes, drenagem, capacidade, falhas e interrupções; registra danos e recuperação dos ativos de sua propriedade. |
| 07 — Impacto de vizinhança | Avalia efeitos territoriais de atividades e intervenções; pode consumir dados de exposição e consequências posteriores. |
| 08 — Patrimônio | Fornece bens protegidos e restrições; recebe informações de danos e recuperação patrimonial. |
| 09 — Propriedade e agentes | Fornece titulares, contratos e direitos de ocupação. Consulta-se Ocupação Urbana para o uso efetivo. Recebe informações sobre deslocamento e recuperação que afetem direitos. |
| 11 — Histórico e memória | Preserva eventos, danos, decisões, reconstruções e transformações territoriais. |
| 12 — Eventos e integração | Distribui acontecimentos e mudanças entre sistemas sem acoplamento direto. |
| 13 — Simulação multiescala | Define a resolução de processamento e representação populacional e territorial. |

## 17.1. Propriedade dos dados

O Sistema 10 não deve se tornar proprietário de dados de outros domínios.

Exemplos:

- O estado físico da construção pertence ao Sistema 01.
- A geometria da parcela pertence ao Sistema 02.
- A circulação pertence ao Sistema 04.
- O ativo de drenagem pertence ao Sistema 06.
- A titularidade pertence ao Sistema 09.
- O histórico persistente pertence ao Sistema 11.

O Sistema 10 mantém suas próprias avaliações, ocorrências, relações causais, estimativas de danos e planos de resposta.

## 17.2. Eventos e integração

Antes da disponibilidade do Sistema 12, os domínios poderão usar consultas diretas, indicadores e estados consolidados no Core. O domínio responsável valida e aplica cada mudança uma única vez. Quando disponível, o Sistema 12 distribuirá os acontecimentos, preservando a autoridade de origem e a ordem necessária à retomada.

Exemplos conceituais de acontecimentos:

- `HazardConditionUpdated`
- `RiskAssessmentCompleted`
- `DisasterAlertIssued`
- `DisasterOccurrenceStarted`
- `DisasterIntensityChanged`
- `DisasterAreaExpanded`
- `AssetDamageReported`
- `ServiceDisruptionDetected`
- `EvacuationRequested`
- `EmergencyResponseDispatched`
- `AreaRestricted`
- `DisasterStabilized`
- `RecoveryPlanCreated`
- `RecoveryActionCompleted`
- `ResidualRiskUpdated`

Os nomes são exemplos conceituais, não contratos técnicos aprovados.

Eventos devem possuir identidade, origem, versão e referência temporal suficientes para rastreabilidade e processamento consistente.

Uma mensagem duplicada não pode gerar duas vezes o mesmo dano ou ação de recuperação.

## 17.3. Causalidade e rastreabilidade

O sistema deverá permitir responder:

- Qual ameaça originou a ocorrência?
- Qual área foi afetada?
- Quais ativos sofreram danos?
- Quais serviços foram interrompidos?
- Quais decisões foram tomadas?
- Quais recursos foram mobilizados?
- Quais ações de recuperação foram executadas?
- Quais consequências permaneceram?
- Qual foi a evolução do risco após a recuperação?

A cadeia causal não deve depender exclusivamente de mensagens transitórias ou caches.

## 17.4. Representação por fase

Na Fase 3, população agregada por zona pode coexistir com lotes, edifícios e unidades identificados. Exemplo ilustrativo de painel preventivo, condicionado aos dados disponíveis:

| Indicador | Resultado |
|---|---:|
| Área potencialmente atingida | 2,4 km² |
| Edificações expostas | 382 |
| População residente estimada | 8.450 |
| População presente estimada | 6.120 |
| Hospitais expostos | 2 |
| Escolas expostas | 5 |
| Vias potencialmente interrompidas | 14 |
| Capacidade de abrigamento | 1.800 pessoas |

As populações residente e presente podem se sobrepor. Não somá-las para calcular a exposição. Na Fase 5, acrescentar ocorrências persistentes, danos efetivos, deslocamentos, famílias atingidas conforme a resolução e recuperação integrada. A avaliação preventiva da Fase 3 não executa a simulação completa de desastres.

# 18. PACOTE REGIONAL E VARIAÇÕES JURISDICIONAIS

O Early Access utiliza o pacote regional USA.

O Sistema 10 deverá separar fenômenos físicos e conceitos genéricos das regras legais e institucionais específicas.

O Core não deve incorporar legislação americana como regra universal.

O pacote regional poderá definir:

- Categorias e classificações de emergência.
- Órgãos competentes.
- Responsabilidades municipais, estaduais e federais.
- Estruturas de defesa civil e serviços de emergência.
- Padrões construtivos e exigências de segurança.
- Regras de evacuação e interdição.
- Critérios de ocupação de áreas de risco.
- Programas de assistência.
- Arranjos de financiamento e recuperação.
- Regras de seguro e compensação, em integração com os domínios correspondentes.
- Fontes regionais de dados e convenções estatísticas.

O modelo deverá admitir que uma ocorrência envolva diferentes níveis administrativos.

A administração municipal pode coordenar a resposta inicial, enquanto recursos estaduais ou federais são mobilizados.

A competência administrativa não deve ser inferida apenas da localização física do evento.

# 19. MODELO DE DADOS CONCEITUAL

Os nomes abaixo são referências de domínio, não classes ou estruturas técnicas aprovadas.

| Conceito | Responsabilidade |
|---|---|
| `HazardType` | Categoria de ameaça. |
| `HazardModel` | Modelo utilizado para representar um fenômeno. |
| `HazardCondition` | Condição de ameaça em determinado território e período. |
| `HazardScenario` | Cenário hipotético de ameaça. |
| `ExposureAssessment` | Avaliação dos elementos expostos. |
| `VulnerabilityProfile` | Características de vulnerabilidade de um elemento ou grupo. |
| `RiskAssessment` | Avaliação de risco em determinado cenário. |
| `RiskZone` | Representação espacial de uma condição de risco. |
| `DisasterEvent` | Ocorrência concreta de um evento adverso. |
| `EventFootprint` | Representação espacial da área atingida. |
| `EventImpact` | Consequência atribuída a uma ocorrência. |
| `DamageAssessment` | Avaliação de danos. |
| `ServiceDisruption` | Interrupção funcional associada ao evento. |
| `EmergencyPlan` | Plano de resposta e contingência. |
| `EmergencyResource` | Recurso disponível para resposta. |
| `EmergencyAssignment` | Mobilização de recurso para uma necessidade. |
| `EvacuationPlan` | Planejamento de evacuação. |
| `Shelter` | Instalação de abrigo temporário. |
| `RecoveryPlan` | Plano de recuperação. |
| `RecoveryAction` | Ação específica de recuperação. |
| `ResidualRiskAssessment` | Avaliação do risco remanescente. |
| `DisasterHistoryReference` | Referência ao registro histórico do evento. |

## 19.1. Identidade dos eventos

Cada ocorrência deverá possuir identidade estável.

Uma ocorrência não deve ser identificada apenas por:

- Localização.
- Tipo de ameaça.
- Data.
- Intensidade.
- Área atingida.

Eventos diferentes podem ocorrer na mesma região e eventos relacionados podem fazer parte de uma mesma sequência.

O modelo deverá distinguir:

- Evento principal.
- Evento secundário.
- Ocorrência independente.
- Agrupamento de ocorrências.
- Fases de evolução do mesmo evento.

## 19.2. Identidade das avaliações

Avaliações de risco e danos devem possuir referência às condições e versões que produziram seus resultados.

Uma atualização de modelo não deve modificar silenciosamente uma avaliação anterior.

O sistema deverá permitir comparação entre avaliações de versões diferentes, respeitando suas limitações.

## 19.3. Dados derivados

Resultados como área afetada, quantidade de ativos expostos e estimativas de danos podem ser derivados de diferentes fontes.

O sistema deverá identificar quais valores são:

- Persistidos como resultado de avaliação.
- Calculados sob demanda.
- Mantidos em cache.
- Consolidados em snapshots.
- Recebidos de outro domínio.

A estratégia definitiva dependerá da arquitetura real do Core e dos requisitos de persistência.

# 20. DESEMPENHO, TEMPO E DETERMINISMO

## 20.1. Independência da renderização

A simulação de risco e desastre não pode depender da taxa de quadros.

A câmera não determina:

- Quais áreas estão sujeitas a risco.
- Quais eventos ocorrem.
- Quais ativos sofrem danos.
- Quais pessoas são afetadas.
- Quais serviços são interrompidos.
- Qual é o estado da recuperação.

O processamento deve respeitar as frequências próprias da simulação.

## 20.2. Frequências distintas

Fenômenos diferentes exigem frequências diferentes.

Exemplos conceituais:

- Evolução de uma tempestade: minutos ou horas simuladas.
- Propagação de incêndio: frequência mais alta durante a ocorrência.
- Avaliação de risco estrutural: atualização após mudanças relevantes.
- Recuperação de infraestrutura: horas, dias ou semanas simuladas.
- Exposição populacional agregada: atualização conforme eventos e mudanças territoriais.

Esses exemplos não definem intervalos técnicos.

As frequências devem ser determinadas por necessidade funcional, qualidade do resultado e desempenho medido.

## 20.3. Processamento por relevância

Não é necessário recalcular todos os riscos e danos a cada passo da simulação.

O sistema poderá utilizar:

- Atualização orientada a eventos.
- Avaliação por região.
- Cálculo incremental.
- Cache com critérios de invalidação.
- Processamento agregado.
- Refinamento seletivo em áreas críticas.
- Simulação detalhada apenas durante ocorrências relevantes.

A redução de frequência não pode produzir contradições silenciosas.

## 20.4. Determinismo

A mesma condição inicial, configuração regional, modelos, parâmetros, seed, sequência de eventos e regras de ordenação deverão produzir resultados equivalentes.

O resultado não pode depender da velocidade de renderização ou da ordem acidental de execução paralela.

O sistema deverá preservar informações suficientes para reproduzir ou explicar avaliações históricas.

## 20.5. Aceleração do tempo

Acelerar a simulação não deve pular consequências intermediárias.

Se uma inundação se expande e depois recua, processar o intervalo acelerado deverá preservar os resultados relevantes do processo.

O sistema poderá utilizar processamento acelerado, agregação ou resolução analítica quando apropriado, desde que preserve a coerência.

## 20.6. Persistência

Save/load deverá preservar:

- Eventos em andamento.
- Estado das ocorrências.
- Áreas afetadas.
- Avaliações persistidas.
- Danos registrados.
- Planos de resposta.
- Recursos mobilizados.
- Ações de recuperação em andamento.
- Estado dos serviços afetados.
- Referências históricas.
- Versões relevantes de modelos e regras.

O sistema não deve gerar novamente um desastre apenas porque o save foi carregado.

## 20.7. Integração com SimulationClock e SimulationScheduler

| Componente | Responsabilidade |
|---|---|
| `SimulationClock` | Controlar o tempo lógico |
| `SimulationScheduler` | Determinar quando cada processo executa |
| Sistema 10 | Avaliar ameaças, ocorrências, danos, recuperação |
| Central de Decisões | Apresentar decisões que exigem autoridade |
| Governança | Determinar competências e delegações |

Hipóteses de cadência em tempo de jogo para testes de precisão e desempenho:

| Processo | Frequência inicial |
|---|---|
| Suscetibilidade territorial | Sob alteração relevante |
| Condições meteorológicas | Horária |
| Incêndio ativo | Por minuto ou conforme modelo |
| Inundação em evolução | Variável conforme dinâmica |
| Recuperação de infraestrutura | Horária ou diária |
| Reconstrução | Conforme cronograma de obras |
| Recuperação socioeconômica | Semanal ou mensal |

O agendador ajusta a cadência dos processos afetados durante a crise e a reavalia ao fim da ocorrência. A proteção de prazos considera urgência, velocidade, delegação e tempo disponível conforme a seção 6.12 da matriz. Uma pausa obrigatória interrompe o avanço antes da próxima etapa. Não há antecedência fixa de um dia para desacelerar.

## 20.8. Geração determinística de eventos

Uma tempestade que atravessa cinco municípios mantém uma identidade espacial comum. Cada jurisdição registra seus efeitos locais. `CityId` não é uma referência obrigatória para o fenômeno. Chave conceitual para processos que exigem sorteio:

```
WorldSeed
+ Identidade espacial do fenômeno
+ Período de simulação
+ Tipo de ameaça
+ Identidade do processo
+ Versão do modelo
```

Combinar os componentes de forma estável, com fluxos independentes por processo. Distinguir sorteios sucessivos no mesmo período por uma sequência reproduzível. A ordem de processamento dos municípios não deve alterar a ocorrência.

| Categoria | Exemplo | Origem |
|---|---|---|
| **Estocástica** | Terremoto | Modelo probabilístico regional |
| **Condicional** | Alagamento | Precipitação, terreno, drenagem |
| **Contínua** | Seca | Evolução acumulada das condições |
| **Encadeada** | Interrupção elétrica após inundação | Consequência de ocorrência anterior |

Validar cada modelo antes de escolher intervalos de sorteio. Ao salvar, conservar a identidade das ocorrências, as versões, o estado necessário dos sorteios e os próximos vencimentos. Retomar a evolução sem sortear novamente um evento já determinado.

## 20.9. Avançar até o próximo evento e desastres

O avanço em investigação processa ocorrências intermediárias, protocolos automáticos e consequências acumuladas. Respeita prazos administrativos, decisões pendentes, alterações de competência e interrupções obrigatórias. Limitar cada bloco ao próximo aviso protegido, desaceleração ou pausa exigida e reavaliar a autoridade antes de prosseguir.

O jogador poderá escolher quais alertas opcionais interrompem o avanço. Mesmo que um desastre comece e termine no intervalo, seus efeitos e registros permanecem. Comparar o resultado com a execução em velocidade normal sob as mesmas condições e decisões.

# 21. EVOLUÇÃO POR FASES

A evolução abaixo é uma proposta de planejamento, não um cronograma aprovado.

| Fase | Capacidades propostas |
|---|---|
| Fase 2 | Nenhuma implementação do Sistema 10. Preservar a arquitetura existente e evitar dependências prematuras. |
| Fase 3 | Primeiras avaliações agregadas de risco, exposição territorial e ameaças selecionadas. Integração básica com terreno, drenagem e construções. |
| Fase 3.5 | Integração territorial mais ampla, riscos que atravessam municípios e cenários regionais agregados. |
| Fase 4 | Garagens e soluções de estacionamento já estão planejadas. Avaliar a participação do Sistema 10 em estruturas subterrâneas e garagens conforme viabilidade e desempenho. |
| Fase 5 | Ocorrências persistentes, resposta emergencial, danos, deslocamento agregado e recuperação integrada. |
| Pós-EA | Maior profundidade em eventos compostos, vulnerabilidade social, agentes seletivos, reconstrução adaptativa e modelos avançados. |

## 21.0. Compatibilidade na Fase 2

A Fase 2 não implementa o Sistema 10 nem reserva campos no Core. Preservar identificadores estáveis e a possibilidade de associar a cada bem múltiplas avaliações, danos e restrições simultâneas. Áreas de risco variam no tempo e podem cobrir parte de um lote. A exposição varia por ameaça e o dano por componente. Reavaliar a representação dos dados quando os modelos forem definidos na Fase 3+.

## 21.1. Diretriz para a Fase 3

A primeira entrega não deverá tentar simular todas as ameaças.

Uma demonstração inicial poderá selecionar uma categoria que valide a integração entre:

- Terreno.
- Drenagem.
- Exposição.
- Construções.
- Infraestrutura.
- Avaliação de risco.
- Visualização territorial.

Inundação é uma candidata natural por sua conexão com o ADR 0002 e o Sistema 06, mas a escolha deverá ser confirmada por viabilidade e prioridade de produto.

A primeira demonstração deverá provar a cadeia de dados e responsabilidades antes de adicionar grande quantidade de fenômenos.

## 21.2. Diretriz para a Fase 5

A evolução deverá conectar ocorrência, resposta e recuperação.

O jogador precisa perceber que suas decisões preventivas produzem efeitos e que a capacidade institucional muda o resultado.

O sistema deverá permitir eventos persistentes e consequências territoriais sem exigir que toda a população seja representada por agentes individuais.

## 21.3. Escopo do Early Access

A existência deste documento não significa que o Early Access deva incluir simulação completa de desastres.

O escopo do produto deverá ser definido pelo Modelo de Produto e pelo Plano Estratégico.

O Sistema 10 deve evoluir conforme as capacidades que realmente agreguem valor à experiência, sem antecipar uma simulação de catástrofes completa.

## 21.4. Integração em avaliação na Fase 4

Para garagens e estruturas subterrâneas, investigar se a exposição de cada acesso pode diferir daquela atribuída ao lote. Distinguir a interrupção de acesso do dano físico à estrutura. Essa avaliação não torna a simulação de desastres uma dependência das garagens.

## 21.5. Responsabilidade política e institucional

A população poderá avaliar prevenção, resposta e recuperação. Investigar alertas ignorados, obras adiadas, ocupação autorizada em área de risco conhecido, distribuição desigual de recursos, demora na recuperação, uso inadequado do orçamento e falta de coordenação regional.

Para atribuir responsabilidade, recuperar o que era previsível, quais informações estavam disponíveis, os limites institucionais e as decisões efetivas de cada autoridade no seu mandato. A ocorrência por si só não determina uma penalidade política.

## 21.6. Simulação preventiva de cenários

Antes de autorizar um empreendimento, comparar o cenário atual, o projeto e uma alternativa de mitigação sob a mesma hipótese de ameaça. Valores ilustrativos, sem calibração:

| Indicador | Atual | Proposto | Com mitigação |
|---|---:|---:|---:|
| Impermeabilização | 32% | 68% | 48% |
| População exposta | 1.200 | 3.800 | 1.450 |
| Edificações expostas | 52 | 146 | 61 |
| Demanda em relação à capacidade de drenagem | 72% | 138% | 87% |
| Custo preventivo | — | — | US$ 4,2 mi |
| Perda estimada | US$ 8 mi | US$ 32 mi | US$ 6 mi |

O jogador poderá testar outra implantação, menor impermeabilização, áreas verdes, reservatórios, ampliação da infraestrutura, redução da densidade ou alteração viária. O 03 fornece a implantação, o 05 contextualiza o projeto, o 06 informa a capacidade, o 07 avalia impactos, o 09 identifica direitos afetados e o 10 estima exposição e perdas.

Executar as alternativas em cenário hipotético isolado. Comparar resultados e incertezas sem alterar a cidade, comprometer orçamento, consumir recursos operacionais ou avançar os sorteios da partida.

# 22. CRITÉRIOS DE ACEITAÇÃO FUTUROS

Os critérios abaixo representam objetivos de validação para as fases correspondentes.

1. Uma ameaça pode existir sem que um desastre tenha ocorrido.
2. Suscetibilidade não é apresentada como certeza.
3. Exposição e vulnerabilidade são dimensões distintas.
4. O risco considera a capacidade de resposta.
5. Avaliações identificam suas fontes e limitações.
6. Dados ausentes não são substituídos por resultados inventados.
7. Um evento possui identidade estável.
8. Uma ocorrência pode evoluir ao longo do tempo.
9. Eventos secundários podem ser relacionados ao evento principal.
10. Áreas atingidas podem atravessar fronteiras administrativas.
11. A câmera não determina risco nem ocorrência.
12. A simulação é independente da taxa de quadros.
13. A mesma condição inicial e os mesmos parâmetros produzem resultados equivalentes.
14. A aceleração do tempo não elimina consequências intermediárias relevantes.
15. Danos físicos e interrupções funcionais são diferenciados.
16. O Sistema 10 não duplica os modelos físicos de outros sistemas.
17. O Sistema 06 mantém a propriedade dos ativos de infraestrutura.
18. O Sistema 01 mantém a propriedade do estado físico das construções.
19. O Sistema 04 mantém a propriedade do modelo operacional de mobilidade.
20. O Sistema 09 mantém titularidade, contratos e direitos de ocupação. A ocupação efetiva é consultada em Ocupação Urbana, cuja atribuição institucional permanece em aberto.
21. A demanda emergencial não desaparece quando a capacidade de resposta é insuficiente.
22. Evacuação não encerra automaticamente propriedade ou ocupação.
23. Interdição não equivale a demolição.
24. Recuperação não restaura automaticamente o estado anterior.
25. Reconstrução respeita a identidade de construção definida pelo Sistema 01.
26. A reconstrução pode reduzir vulnerabilidades futuras.
27. Risco residual permanece identificável depois da recuperação.
28. Avaliações históricas utilizadas em decisões não são apagadas por invalidação de cache.
29. Save/load preserva eventos e ações em andamento.
30. Mensagens duplicadas não produzem danos ou ações duplicadas.
31. A cadeia causal de um desastre pode ser consultada.
32. Eventos que afetam vários municípios podem ser coordenados regionalmente.
33. As regras jurídicas e institucionais pertencem ao pacote regional.
34. A implementação respeita as frequências próprias de cada fenômeno.
35. O processamento detalhado é aplicado seletivamente, conforme necessidade e desempenho.
36. A recuperação pode ser parcial, permanente ou adaptativa.
37. A memória histórica não é substituída pelo estado atual do território.
38. A documentação de uma capacidade futura não autoriza sua implementação antecipada.

# 23. QUESTÕES EM ABERTO

A coluna indica a fase proposta para tratar cada questão antes da implementação correspondente. Nas questões 9, 15 e 42, revisar também a aplicação a garagens e estruturas subterrâneas na Fase 4.

## 23.1. Produto e escopo

| Nº | Questão | Fase |
|---:|---|---|
| 1 | Quais ameaças deverão ser obrigatórias no primeiro conjunto jogável? | Fase 3 |
| 2 | Qual fenômeno será utilizado na primeira demonstração integrada? | Fase 3 |
| 3 | Qual profundidade de simulação será adequada ao Early Access? | Fase 3 |
| 4 | Quais eventos deverão ser jogáveis e quais poderão existir apenas como risco ou cenário? | Fase 3 |
| 5 | Qual será o equilíbrio entre prevenção, resposta e recuperação na experiência de jogo? | Fase 5 |
| 6 | Quais acontecimentos poderão ser gerados aleatoriamente e quais dependerão de condições territoriais? | Fase 3 |
| 7 | O jogador poderá configurar a frequência de eventos ou apenas suas condições de risco? | Fase 3 |

## 23.2. Modelos físicos e de risco

| Nº | Questão | Fase |
|---:|---|---|
| 8 | Quais modelos serão utilizados para inundação, incêndio, deslizamento e terremoto? | Fase 3 |
| 9 | Quais fenômenos exigirão simulação espacial contínua e quais poderão utilizar modelos agregados? | Fase 3.5 e Fase 4 |
| 10 | Como representar a incerteza de cada modelo? | Fase 3 |
| 11 | Quais dados serão necessários para calibrar os modelos? | Fase 3 |
| 12 | Como diferenciar risco histórico, risco estimado e previsão de curto prazo? | Fase 3 |
| 13 | Como combinar diferentes ameaças sem produzir uma pontuação artificialmente precisa? | Fase 3 |
| 14 | Como avaliar efeitos climáticos de longo prazo sem transformar o sistema em uma simulação climática completa? | Fase 5+ |

## 23.3. Danos e consequências

| Nº | Questão | Fase |
|---:|---|---|
| 15 | Como estimar danos físicos por tipologia construtiva? | Fase 5 e Fase 4 |
| 16 | Quais níveis de dano serão necessários? | Fase 5 |
| 17 | Como distinguir perda econômica direta, interrupção operacional e perda social? | Fase 5 |
| 18 | Como evitar dupla contagem de danos em cadeias causais? | Fase 5+ |
| 19 | Como representar danos em construções parcialmente ocupadas? | Fase 5 |
| 20 | Como tratar populações temporárias e visitantes durante eventos? | Fase 5 |
| 21 | Como representar a permanência de moradores que não conseguem evacuar? | Fase 5+ |

## 23.4. Resposta emergencial

| Nº | Questão | Fase |
|---:|---|---|
| 22 | Quais serviços de emergência serão simulados em cada fase? | Fase 5 |
| 23 | Como será modelada a disponibilidade de equipes e equipamentos? | Fase 5 |
| 24 | Qual será a lógica de priorização quando houver demanda superior à capacidade? | Fase 5 |
| 25 | Como representar coordenação entre governos municipais e regionais? | Fase 3.5 |
| 26 | Como integrar abrigos, suprimentos e assistência sem criar um simulador logístico excessivamente complexo? | Fase 5 |
| 27 | Como representar evacuação de pessoas com diferentes necessidades de mobilidade? | Fase 5+ |

## 23.5. Recuperação

| Nº | Questão | Fase |
|---:|---|---|
| 28 | Como serão calculados custos e prazos de recuperação? | Fase 5 |
| 29 | Como representar recuperação financiada por diferentes níveis de governo? | Fase 5 |
| 30 | Como integrar seguros e compensações sem duplicar o Sistema 09 ou a economia? | Fase 5+ |
| 31 | Como decidir quando uma construção pode ser reparada ou precisa ser demolida? | Fase 5 |
| 32 | Como representar reassentamento e retorno de moradores? | Fase 5 |
| 33 | Como tratar áreas em que a reconstrução não seja permitida? | Fase 5 |
| 34 | Como comparar reconstrução convencional e reconstrução resiliente? | Fase 5+ |
| 35 | Como definir quando uma recuperação pode ser considerada concluída? | Fase 5 |

## 23.6. Arquitetura e desempenho

| Nº | Questão | Fase |
|---:|---|---|
| 36 | Quais resultados deverão ser persistidos e quais poderão ser recalculados? | Fase 3 |
| 37 | Como versionar modelos e parâmetros de risco? | Fase 3 |
| 38 | Como manter avaliações históricas reproduzíveis? | Fase 3 |
| 39 | Quais frequências de simulação serão adequadas para cada fenômeno? | Fase 3 |
| 40 | Como integrar eventos compostos ao Sistema 12? | Fase 5+ |
| 41 | Como distribuir o processamento entre municípios e regiões? | Fase 3.5 |
| 42 | Como invalidar avaliações afetadas por mudanças de terreno, infraestrutura ou ocupação sem recalcular toda a região? | Fase 3.5 e Fase 4 |
| 43 | Como representar eventos que atravessam regiões externas com simulação agregada? | Fase 3.5 |
| 44 | Quais dados deverão ser preservados para explicar decisões de resposta e recuperação? | Fase 5 |

Nenhuma dessas questões deve ser encerrada artificialmente. As decisões deverão ser tomadas conforme dependências concretas, protótipos e evidências suficientes.

# 24. SÍNTESE E DIRETRIZ FINAL

O Sistema 10 representa a capacidade de uma cidade de reconhecer riscos, enfrentar acontecimentos adversos e reconstruir seu território.

Uma cidade resiliente não é uma cidade em que desastres nunca acontecem. É uma cidade que compreende suas vulnerabilidades, investe em prevenção, organiza sua resposta e aprende com as consequências.

O jogador deverá perceber que:

- O planejamento territorial altera a exposição.
- A infraestrutura influencia a vulnerabilidade.
- A qualidade das construções altera os danos.
- A mobilidade condiciona a resposta.
- A capacidade institucional influencia o atendimento.
- A desigualdade social altera a possibilidade de recuperação.
- A reconstrução pode reduzir ou reproduzir riscos.
- A memória de eventos anteriores ajuda a explicar a cidade atual.

O sistema não deve transformar desastres em punições aleatórias nem em simples indicadores de felicidade.

Um mesmo fenômeno pode produzir consequências diferentes em territórios diferentes. Uma área preparada pode sofrer danos limitados. Outra, com maior exposição e vulnerabilidade, pode enfrentar consequências prolongadas.

A recuperação também não é necessariamente o retorno ao estado anterior. O jogador pode reconstruir, adaptar, reassentar, preservar ou transformar áreas atingidas.

**Princípio final:**

> No Urbanworks, o risco nasce da relação entre a cidade e seu território. O desastre revela as vulnerabilidades existentes. A resposta demonstra a capacidade institucional. A recuperação define que cidade existirá depois do evento.

O Sistema 10 deve tornar essas relações compreensíveis, rastreáveis e administráveis, respeitando a responsabilidade de cada domínio e a escala real da simulação.
