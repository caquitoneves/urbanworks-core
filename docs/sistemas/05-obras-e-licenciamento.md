# URBANWORKS — SISTEMA 05: OBRAS E LICENCIAMENTO

> **Base Unity.** Este documento define o domínio e mantém seu status de aprovação. Consulte o [plano operacional](../plano-operacional-de-desenvolvimento.md) para verificar o que existe em código. Nomes de tipos e operações aqui descrevem o modelo pretendido.

**Caminho:** `docs/sistemas/05-obras-e-licenciamento.md`  
**Sistema:** 05 — Obras e licenciamento  
**Status:** Documento mestre — visão de produto e arquitetura do domínio  
**Escopo:** Visão de produto, arquitetura conceitual, processos, integrações e roadmap  
**Natureza:** Diretriz de longo prazo; não autoriza implementação antecipada.

---

# 1. Visão e princípio central

O sistema de Obras e Licenciamento representa os processos pelos quais intervenções urbanas são propostas, analisadas, autorizadas, executadas, fiscalizadas e concluídas.

Uma obra não é simplesmente uma construção que aparece no mapa.

Ela possui origem, responsáveis, documentação, requisitos, autorizações, etapas, custos, prazos, riscos, impactos temporários e consequências permanentes.

O sistema deve permitir que o jogador compreenda não apenas o que pode construir, mas também:

- O que precisa ser aprovado.
- Quais regras se aplicam.
- Quem é responsável pela intervenção.
- Quais condições precisam ser atendidas.
- Como a obra será executada.
- O que acontece quando surgem irregularidades.
- Quais impactos são produzidos durante e depois da execução.
- Como a intervenção altera o funcionamento da cidade.

**Princípio central:**

> Planejar não é autorizar. Autorizar não é executar. Executar não é concluir. Concluir não significa necessariamente estar em conformidade.

O sistema deve preservar essas distinções durante todo o ciclo de vida de uma intervenção.

# 2. Objetivos do sistema

O sistema deve:

1. Representar o ciclo administrativo e físico das obras.
2. Aplicar regras urbanísticas e construtivas de acordo com o pacote regional.
3. Separar projetos, licenças, obras e edificações.
4. Representar agentes e responsabilidades.
5. Permitir fiscalização, inspeções e identificação de irregularidades.
6. Simular cronogramas, atrasos, paralisações e conclusão.
7. Representar impactos temporários sobre mobilidade, infraestrutura e vizinhança.
8. Registrar alterações, autorizações e histórico administrativo.
9. Integrar obras públicas e privadas.
10. Permitir que o jogador compreenda os motivos de aprovação, rejeição, condicionamento ou embargo.

# 3. Escopo e fronteiras

## 3.1 O que pertence ao sistema

- Licenciamento urbanístico e construtivo.
- Aprovação de projetos.
- Autorizações de construção, reforma e demolição.
- Autorizações de uso e ocupação, quando aplicáveis.
- Obras públicas e privadas.
- Execução e acompanhamento.
- Fiscalização e inspeções.
- Irregularidades e sanções administrativas.
- Responsáveis e agentes envolvidos.
- Cronogramas e etapas.
- Interferências temporárias de obras.
- Documentação e histórico administrativo.

## 3.2 O que não pertence diretamente ao sistema

| Tema | Sistema responsável |
|---|---|
| Geometria de lotes e parcelas | Sistema 02 |
| Implantação e organização do edifício no lote | Sistema 03 |
| Ciclo de vida da edificação | Sistema 01 |
| Mobilidade e circulação | Sistema 04 |
| Redes e serviços urbanos | Sistema 06 |
| Impactos permanentes sobre vizinhança | Sistema 07 |
| Patrimônio e preservação | Sistema 08 |
| Propriedade e agentes urbanos | Sistema 09 |
| Desastres e recuperação | Sistema 10 |
| Histórico e memória urbana | Sistema 11 |
| Integração técnica entre sistemas | Sistema 12 |
| Resolução e escala da simulação | Sistema 13 |

O Sistema 05 coordena os procedimentos administrativos e de execução. Não deve absorver as responsabilidades dos demais sistemas.

# 4. Distinção fundamental: projeto, licença, obra e edificação

Esses quatro conceitos devem possuir identidades e estados próprios.

## 4.1 Projeto

Representa a proposta de intervenção.

Pode conter:

- Localização e área de intervenção.
- Lote ou parcelas envolvidos.
- Tipo de intervenção.
- Uso pretendido.
- Características construtivas.
- Implantação proposta.
- Dimensões e parâmetros relevantes.
- Responsáveis técnicos.
- Documentação.
- Estimativa de custos e prazo.

Um projeto pode existir sem licença e sem obra iniciada.

## 4.2 Licença

Representa uma autorização administrativa para determinada intervenção, dentro de condições específicas.

Pode conter:

- Autoridade emissora.
- Projeto associado.
- Tipo de licença.
- Escopo autorizado.
- Condições e restrições.
- Data de emissão.
- Validade.
- Responsáveis.
- Documentos vinculados.
- Situação administrativa.

Uma licença não significa que a obra começou.

Uma licença também não deve ser interpretada como autorização irrestrita para qualquer alteração futura do projeto.

## 4.3 Obra

Representa a execução física de uma intervenção autorizada ou identificada como irregular.

Pode conter:

- Projeto de referência.
- Licenças associadas.
- Responsáveis pela execução.
- Etapas.
- Cronograma.
- Progresso.
- Custos.
- Interrupções.
- Inspeções.
- Ocorrências.
- Condições de segurança.
- Data de conclusão.

Uma obra pode estar em execução, paralisada, embargada, abandonada ou concluída.

## 4.4 Edificação

Representa o resultado físico construído.

É administrada pelo Sistema 01 e relacionada ao lote pelo Sistema 02.

Uma edificação não deve ser confundida com o projeto que a originou ou com a licença que autorizou sua construção.

A edificação pode continuar existindo mesmo depois do encerramento administrativo do processo de obra.

# 5. Classificação das intervenções

O sistema deve permitir diferentes categorias de intervenção.

## 5.1 Construção nova

Criação de uma nova edificação ou instalação.

Exemplos:

- Residências.
- Edifícios comerciais.
- Indústrias.
- Hospitais.
- Escolas.
- Equipamentos públicos.

## 5.2 Reforma

Alteração de uma edificação existente sem necessariamente alterar sua estrutura principal ou área construída.

A necessidade de licença depende das regras regionais e da natureza da intervenção.

## 5.3 Ampliação

Aumento da área construída ou da capacidade de uma edificação.

Pode exigir nova análise de:

- Zoneamento.
- Recuos.
- Altura.
- Ocupação do lote.
- Capacidade de infraestrutura.
- Estacionamento.
- Impacto de vizinhança.

## 5.4 Mudança de uso

Alteração da finalidade de uma edificação ou unidade.

Exemplos:

- Residencial para comercial.
- Comercial para residencial.
- Industrial para comercial.
- Uso misto.

A mudança pode exigir nova autorização mesmo sem alteração física significativa.

## 5.5 Demolição

Remoção total ou parcial de uma edificação.

Deve integrar-se ao Sistema 01, respeitando o ciclo de vida da construção.

Pode depender de:

- Autorização específica.
- Condições de segurança.
- Proteção patrimonial.
- Gestão de resíduos.
- Interferências em redes.
- Regras ambientais.

## 5.6 Obras públicas

Intervenções promovidas ou contratadas pelo poder público.

Exemplos:

- Escolas e hospitais.
- Vias e pontes.
- Parques.
- Redes de infraestrutura.
- Equipamentos municipais.
- Drenagem.
- Habitação pública.

Obras públicas podem ter procedimentos próprios, mas não devem ficar fora do modelo geral de execução, fiscalização e histórico.

# 6. Licenciamento e aprovação

## 6.1 Processo de licenciamento

Fluxo conceitual:

1. Apresentação da proposta.
2. Identificação da intervenção.
3. Verificação dos documentos.
4. Análise urbanística.
5. Análise construtiva.
6. Consultas a outros órgãos ou sistemas, quando necessárias.
7. Identificação de pendências.
8. Decisão administrativa (pendência apresentada pela Central de Decisões, seção 6.5).
9. Emissão da licença, condicionamento ou rejeição.
10. Acompanhamento da validade e das condições.

O fluxo não precisa ser idêntico para todas as categorias de obra.

Intervenções simples podem ter procedimentos simplificados. Obras complexas podem exigir análises adicionais.

## 6.2 Resultados possíveis

- Aprovado.
- Aprovado com condições.
- Pendente de documentação.
- Pendente de adequação.
- Rejeitado.
- Suspenso.
- Expirado.
- Revogado.

A rejeição deve explicar os motivos e, quando possível, indicar alternativas.

## 6.3 Condicionantes

Uma autorização pode exigir condições específicas.

Exemplos:

- Adequação de acesso.
- Proteção de redes existentes.
- Medidas de drenagem.
- Controle de ruído.
- Gestão de resíduos.
- Adequação de estacionamento.
- Proteção de patrimônio.
- Execução de infraestrutura complementar.

O cumprimento de uma condicionante deve ser verificável.

## 6.4 Análise de conformidade

O sistema deve comparar o projeto com regras aplicáveis, sem transformar todas as normas em uma lista universal fixa.

Parâmetros possíveis:

- Uso permitido.
- Ocupação.
- Coeficiente construtivo.
- Altura.
- Recuos.
- Área permeável.
- Acessibilidade.
- Segurança.
- Estacionamento.
- Proteção ambiental.
- Proteção patrimonial.

As regras concretas devem vir do pacote regional e das competências administrativas aplicáveis.

## 6.5 Decisões pendentes e a Central de Decisões

Licenças, condicionantes, embargos, regularizações e demais atos de competência do Sistema 05 podem exigir deliberação de uma autoridade. A [Central de Decisões](../referencias/matriz-de-propriedade-de-dados.md) (matriz, seção 6.11) é a **projeção** dessas pendências: não é proprietária das decisões, não as origina e não executa regras do Sistema 05.

1. O Sistema 05 abre o processo e identifica a decisão necessária, com prazo, alternativas, restrições e consequência de não decidir.
2. A Central apresenta a pendência à autoridade competente, segundo as competências e delegações da Governança.
3. A autoridade competente (jogador, autoridade delegada ou IA dentro da delegação) delibera.
4. O Sistema 05 valida o resultado, registra o ato e sua justificativa e executa as consequências de sua competência.
5. O resultado é comunicado aos sistemas interessados e preservado pela memória histórica conforme seus critérios.

O custo de não decidir (licença expirada, processo arquivado, obra paralisada) é definido pelo Sistema 05 e apenas reunido pela Central. A ausência de decisão nunca é tratada como aprovação.

# 7. Agentes e responsabilidades

Uma intervenção pode envolver diferentes agentes.

| Agente | Responsabilidade conceitual |
|---|---|
| Proprietário | Titularidade ou direito sobre o imóvel |
| Incorporador | Estruturação e desenvolvimento do empreendimento |
| Construtora | Execução da obra |
| Responsável técnico | Responsabilidade profissional pelo projeto ou execução |
| Projetista | Elaboração do projeto |
| Órgão licenciador | Análise e autorização |
| Fiscalização | Verificação de conformidade |
| Operador público | Execução ou operação de obra pública |
| Contratante | Contratação e acompanhamento do serviço |

As funções podem pertencer a uma mesma entidade em determinadas situações.

O Sistema 09 é responsável pela estrutura mais ampla de propriedade e agentes urbanos. O Sistema 05 utiliza essas relações nos processos de licenciamento e execução.

O sistema deve permitir identificar responsabilidades sem presumir que proprietário, incorporador, construtor e responsável técnico sejam sempre a mesma pessoa.

# 8. Execução e acompanhamento

## 8.1 Etapas de uma obra

Uma obra pode ser dividida em etapas configuráveis.

Exemplos:

- Preparação do terreno.
- Fundação.
- Estrutura.
- Vedação.
- Instalações.
- Acabamento.
- Inspeção final.
- Entrega.

Nem todas as obras utilizam as mesmas etapas.

Uma obra de infraestrutura, por exemplo, precisa de um modelo de execução diferente de uma edificação residencial.

## 8.2 Cronograma

O sistema deve representar:

- Data prevista de início.
- Data efetiva de início.
- Prazo estimado.
- Progresso.
- Etapas concluídas.
- Etapas pendentes.
- Atrasos.
- Paralisações.
- Data prevista e efetiva de conclusão.

O progresso não deve ser necessariamente equivalente ao tempo decorrido.

Uma obra pode atrasar por falta de recursos, problemas técnicos, condições climáticas, conflitos administrativos ou indisponibilidade de infraestrutura.

## 8.3 Estados possíveis

Estados conceituais:

- Planejada.
- Aguardando autorização.
- Autorizada.
- Preparação.
- Em execução.
- Suspensa.
- Embargada.
- Abandonada.
- Concluída.
- Em inspeção final.
- Encerrada.

O modelo definitivo deve evitar combinações contraditórias.

Por exemplo, uma obra não pode estar simultaneamente em execução normal e embargada, salvo se houver uma distinção explícita entre etapas ou partes autorizadas e suspensas.

## 8.4 Paralisações e atrasos

Motivos possíveis:

- Falta de financiamento.
- Falta de materiais.
- Falta de mão de obra.
- Problemas técnicos.
- Condições climáticas.
- Descumprimento de exigências.
- Decisão administrativa.
- Embargo.
- Conflito de propriedade.
- Interferência de infraestrutura.

Os motivos devem produzir consequências compatíveis com a escala da simulação.

# 9. Fiscalização e irregularidades

A fiscalização deve ser um processo próprio, não apenas uma penalidade automática.

## 9.1 Tipos de irregularidade

- Construção sem licença.
- Desvio em relação ao projeto aprovado.
- Descumprimento de condicionantes.
- Ocupação irregular.
- Excesso de altura ou área.
- Interferência em área protegida.
- Risco à segurança.
- Uso diferente do autorizado.
- Descumprimento de regras de acessibilidade.
- Abandono ou condição insegura.

## 9.2 Processo de fiscalização

Fluxo conceitual:

1. Identificação de possível irregularidade.
2. Abertura de ocorrência.
3. Inspeção.
4. Registro de evidências.
5. Classificação da infração.
6. Notificação do responsável.
7. Prazo de adequação, quando aplicável.
8. Decisão administrativa (pendência apresentada pela Central de Decisões, seção 6.5).
9. Aplicação de medidas.
10. Verificação de regularização ou encerramento.

## 9.3 Medidas possíveis

- Advertência.
- Notificação.
- Exigência de adequação.
- Multa.
- Suspensão.
- Embargo.
- Revogação de autorização.
- Demolição administrativa, quando juridicamente cabível.

As medidas dependem das regras regionais e da gravidade da irregularidade.

Não deve existir uma punição universal e automática para toda infração.

## 9.4 Regularização

Algumas intervenções irregulares podem ser regularizadas.

Outras podem exigir alterações físicas ou não admitir regularização.

O sistema deve distinguir:

- Irregularidade corrigível.
- Irregularidade passível de regularização.
- Irregularidade incompatível com as regras.
- Risco que exige interrupção imediata.
- Situação que exige avaliação especializada.

A regularização não deve apagar o histórico da irregularidade.

# 10. Impactos temporários das obras

Uma obra pode produzir impactos enquanto está sendo executada, mesmo quando seu resultado final é positivo.

Exemplos:

- Interdição de vias.
- Desvios de circulação.
- Redução de capacidade viária.
- Ruído.
- Poeira.
- Resíduos.
- Consumo temporário de água e energia.
- Interferência em redes subterrâneas.
- Ocupação de calçadas.
- Alteração de acessos.
- Risco para pedestres.
- Perturbação de atividades comerciais.

Esses impactos devem ser encaminhados aos sistemas responsáveis.

O Sistema 05 informa a existência, localização, duração e natureza da interferência. Não deve calcular sozinho todos os efeitos de mobilidade, infraestrutura ou vizinhança.

# 11. Integração com os outros sistemas

## 11.1 Sistema 01 — Ciclo de vida das construções

- Criação de novas edificações.
- Reforma e ampliação.
- Demolição.
- Conclusão e entrega.
- Atualização do estado físico da construção.

A obra é o processo de intervenção; a edificação é o resultado físico.

## 11.2 Sistema 02 — Gestão fundiária e parcelas

- Identificação dos lotes e parcelas.
- Verificação de limites e direitos.
- Intervenções que envolvem múltiplas parcelas.
- Reconfiguração fundiária associada a projetos.

## 11.3 Sistema 03 — Lot Layout e implantação

- Implantação proposta.
- Verificação geométrica.
- Compatibilidade entre edificação e lote.
- Requisitos de implantação.

## 11.4 Sistema 04 — Mobilidade e Transporte

- Interdição de vias.
- Desvios.
- Alterações temporárias de capacidade.
- Acesso de veículos de obra.
- Interferências no transporte público e na circulação de pedestres.

## 11.5 Sistema 06 — Infraestrutura e serviços urbanos

- Identificação de redes existentes.
- Necessidade de expansão.
- Interferências e remanejamentos.
- Capacidade disponível.
- Conexões de novos empreendimentos.
- Continuidade de serviços durante obras.

## 11.6 Sistema 07 — Impacto de vizinhança

- Impactos temporários e permanentes.
- Efeitos sobre áreas próximas.
- Compatibilidade de usos.
- Necessidade de estudos específicos.

## 11.7 Sistema 08 — Patrimônio e preservação

- Análise de bens protegidos.
- Restrições de intervenção.
- Autorizações especiais.
- Fiscalização de obras em áreas históricas.

## 11.8 Sistema 09 — Propriedade e agentes urbanos

- Identificação de proprietários.
- Incorporadores.
- Construtoras.
- Responsáveis técnicos.
- Direitos e obrigações.

## 11.9 Sistema 10 — Riscos, desastres e recuperação

- Obras em áreas de risco.
- Intervenções de prevenção.
- Obras emergenciais.
- Reconstrução depois de desastres.

## 11.10 Sistema 11 — Histórico e memória urbana

- Registro de projetos.
- Licenças emitidas.
- Alterações.
- Fiscalizações.
- Execução e conclusão.
- Responsáveis e decisões.

## 11.11 Sistema 12 — Eventos e integração entre sistemas

O Sistema 05 poderá publicar informações sobre:

- Obra iniciada.
- Obra paralisada.
- Obra concluída.
- Licença emitida.
- Licença suspensa.
- Irregularidade identificada.
- Embargo aplicado.
- Interferência temporária criada ou encerrada.

A arquitetura de integração deve ser definida pelo Sistema 12 quando sua fase chegar.

## 11.12 Sistema 13 — Simulação multiescala

O sistema deve poder operar em diferentes níveis de detalhe.

Uma obra pequena pode ser representada de forma agregada, enquanto um empreendimento relevante pode exigir etapas, responsáveis e inspeções mais detalhadas.

A escala de representação não deve alterar arbitrariamente a consistência dos resultados.

# 12. Obras públicas e planejamento municipal

Obras públicas possuem características próprias.

Podem surgir de:

- Planejamento municipal.
- Expansão urbana.
- Necessidades de infraestrutura.
- Demandas sociais.
- Recuperação de áreas.
- Prevenção de riscos.
- Decisões administrativas.
- Políticas públicas.

O sistema deve representar a diferença entre:

- Proposta de investimento.
- Aprovação administrativa.
- Disponibilidade de recursos.
- Contratação.
- Execução.
- Entrega.
- Operação e manutenção posterior.

Uma obra pública não deve ser considerada concluída apenas porque foi aprovada ou financiada.

Também não deve ser confundida com a operação permanente do serviço que ela viabiliza.

Exemplo: construir uma estação de tratamento é uma obra; operar a estação pertence ao Sistema 06.

# 13. Regras regionais e pacotes

As regras de licenciamento variam muito entre países, estados e municípios.

O Core não deve conter legislação específica de um país.

Os pacotes regionais devem fornecer os parâmetros aplicáveis, incluindo, quando disponíveis:

- Categorias de licenças.
- Tipos de intervenção.
- Competências administrativas.
- Requisitos urbanísticos.
- Requisitos construtivos.
- Documentação.
- Prazos e validade.
- Condicionantes.
- Regras de fiscalização.
- Infrações e medidas administrativas.
- Procedimentos simplificados.
- Exigências ambientais e patrimoniais.

O pacote regional deve distinguir:

- Regra legal.
- Parâmetro configurável.
- Simplificação de gameplay.
- Informação genérica.
- Informação estimada.
- Informação verificada.

O perfil genérico não deve ser apresentado como legislação real de uma jurisdição.

O pacote USA será a referência regional inicial do Early Access, respeitando as competências estaduais e municipais representadas pelo produto.

Não criar agora um pacote brasileiro nem presumir que regras americanas sejam universais.

# 14. Interface e experiência do jogador

O sistema deve explicar o estado de cada processo.

O jogador deve conseguir consultar:

- Projeto proposto.
- Situação da licença.
- Pendências.
- Regras aplicadas.
- Responsáveis.
- Etapa da obra.
- Cronograma.
- Custos, quando simulados.
- Inspeções.
- Irregularidades.
- Impactos temporários.
- Histórico.

A visualização espacial pode destacar:

- Obras em andamento.
- Projetos aguardando análise.
- Áreas interditadas.
- Obras paralisadas.
- Intervenções embargadas.
- Obras concluídas.
- Áreas com restrições especiais.

A interface deve diferenciar visualmente o que é planejado, autorizado, executado e efetivamente existente.

A explicabilidade é fundamental: o jogador precisa entender por que uma proposta foi aprovada, condicionada ou rejeitada.

# 15. Tempo, escala e desempenho

O sistema não deve exigir simulação individual de cada trabalhador, fiscal ou etapa física de toda obra.

A representação deve ser proporcional à importância da intervenção e à escala da cidade.

Possíveis níveis:

- **Agregado:** quantidade de obras, investimentos, progresso e impactos gerais.
- **Intermediário:** obras relevantes com etapas, cronograma e interferências.
- **Detalhado:** empreendimentos importantes, inspeções, condicionantes e agentes específicos.

A simulação deve continuar funcionando independentemente da câmera ou da quantidade de elementos visuais.

A renderização de trabalhadores, veículos e máquinas é representação visual, não a fonte da verdade da simulação.

# 16. Histórico e rastreabilidade

Cada intervenção deve preservar sua trajetória administrativa e física.

Exemplos:

- Projeto original.
- Versões alteradas.
- Licenças.
- Condicionantes.
- Inspeções.
- Notificações.
- Embargos.
- Alterações de responsáveis.
- Etapas concluídas.
- Encerramento.
- Relação com a edificação resultante.

O histórico administrativo pertence ao domínio de obras e licenciamento; sua integração com a memória urbana mais ampla será definida pelo Sistema 11.

A existência de registros históricos não depende de implementar imediatamente um barramento completo de eventos.

# 17. Roadmap de desenvolvimento

As fases são referências de planejamento e podem ser ajustadas conforme a evolução do produto.

## Step 11 — Editor de precisão

Nenhuma implementação do Sistema 05.

O Step 11 permanece limitado ao escopo de edição geométrica, seleção, snapping, movimentação e integridade transacional já definidos.

## Fase 2 — Construção e representação espacial

Não implementar o fluxo completo de licenciamento.

A prioridade continua sendo geometria, lotes, implantação e construção básica.

## Fase 3 — Simulação agregada

Possíveis elementos:

- Registro simplificado de projetos e obras.
- Estados administrativos básicos.
- Licenciamento simplificado.
- Verificação de regras regionais disponíveis.
- Custos agregados de obras.
- Progresso e conclusão simplificados.
- Impactos agregados sobre mobilidade e infraestrutura.
- Obras públicas básicas.

## Fase 3+ — Operação e fiscalização

Possíveis elementos:

- Etapas de execução.
- Cronogramas.
- Atrasos e paralisações.
- Inspeções.
- Irregularidades.
- Condicionantes.
- Embargos.
- Obras públicas mais detalhadas.
- Interferências temporárias.
- Integração mais profunda com os sistemas 04, 06, 07 e 08.

## Fase 5+ — Agentes e consequências detalhadas

Possíveis elementos:

- Incorporadores e construtoras com comportamento próprio.
- Responsabilidade individual.
- Processos administrativos mais complexos.
- Conflitos de interesse.
- Efeitos sociais de obras.
- Consequências econômicas detalhadas.
- Relações entre empreendimentos, agentes e transformação urbana.

# 18. Princípios que não podem ser violados

1. Projeto, licença, obra e edificação são conceitos distintos.
2. Licença não significa execução.
3. Execução não significa conformidade.
4. Conclusão física não apaga irregularidades anteriores.
5. Fiscalização deve ter processo e evidências.
6. Regras regionais não devem ser hardcoded no Core.
7. Obras públicas e privadas devem ser representadas.
8. Intervenções temporárias devem ser consideradas.
9. Cada sistema conserva sua responsabilidade.
10. Aprovação administrativa não substitui capacidade econômica ou operacional.
11. O jogador deve compreender os motivos das decisões.
12. Planejamento, autorização e execução não podem ser confundidos.
13. O sistema deve permitir evolução de escala sem exigir simulação individual prematura.
14. Documentar funcionalidades futuras não autoriza sua implementação antecipada.

# 19. Questões em aberto

As questões abaixo precisam de investigação e decisões próprias antes da implementação.

1. Como representar diferentes autoridades licenciadoras e suas competências?
2. Como tratar licenças que exigem aprovação de múltiplos órgãos?
3. Como modelar validade, renovação, suspensão e revogação?
4. Como representar alterações de projeto durante a execução?
5. Quando uma alteração exige nova licença?
6. Como representar licenças simplificadas e procedimentos automáticos?
7. Como diferenciar irregularidades corrigíveis de situações não regularizáveis?
8. Como representar fiscalização por amostragem e fiscalização orientada por risco?
9. Como modelar empreiteiras, capacidade de execução e disponibilidade de mão de obra?
10. Como representar contratos públicos, licitações e aditivos sem criar uma simulação burocrática excessiva?
11. Como considerar condições climáticas e sazonalidade nos cronogramas?
12. Como tratar obras abandonadas e empreendimentos incompletos?
13. Como representar obras emergenciais?
14. Como lidar com projetos que atravessam múltiplos lotes ou municípios?
15. Como representar conflitos entre exigências legais, capacidade financeira e interesse público?
16. Como calibrar o nível de detalhe entre cidades pequenas e grandes metrópoles?

Essas questões não precisam ser resolvidas neste documento. Devem ser investigadas conforme o sistema se aproximar de sua fase de desenvolvimento.

# 20. Síntese do sistema

O Sistema 05 — Obras e Licenciamento representa a transformação administrativa e física do território.

Ele conecta projetos, autorizações, agentes, execução, fiscalização e conclusão, respeitando as responsabilidades dos demais sistemas.

Seu papel é garantir que as transformações da cidade não aconteçam por mágica: toda intervenção possui origem, condições, responsáveis, processo e consequências.

**Princípio final:**

> No Urbanworks, construir não é apenas colocar algo no mapa. É transformar uma proposta em uma intervenção autorizada, executada, fiscalizada e incorporada à história da cidade.
