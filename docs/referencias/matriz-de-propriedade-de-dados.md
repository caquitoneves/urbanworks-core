# Urbanworks — Matriz de propriedade de dados, responsabilidades e tempo de simulação

> Atualização Unity de 13/12/2026. As menções a CommandHistory e SaveModel descrevem precedentes da arquitetura anterior. A [estrutura atual](../01-estrutura-do-projeto.md) só prevê histórico de estudos em memória nesta entrega.

**Referência transversal preliminar · Estudo arquitetural e diretrizes propostas · Sistemas 01–13**

Uma obra pode entregar 100 apartamentos e a cidade continuar com a mesma população. Para explicar esse resultado, consulte a capacidade no 01, a entrega no 05, a disponibilidade em Ocupação e as mudanças de residência em Demografia. O 13 reconcilia as escalas usadas por essas consultas. A matriz identifica quem responde por cada valor, inclusive quando a responsabilidade ainda precisa de decisão.

**Leitura.** I identifica autoridades e consumidores. II define as regras de troca. III descreve os contratos. IV e V acompanham moradia e presença. VI trata de tempo, interrupções e delegação. VII lista pendências. VIII delimita fases. IX mostra um ciclo de execução.

### Fontes e alcance

Prevalecem o [plano estratégico](../00-plano-estrategico.md), o [modelo de produto](../02-modelo-de-produto.md), a [estrutura do projeto](../01-estrutura-do-projeto.md) e os [ADRs](../decisoes/README.md). A numeração e as fases de referência vêm do [catálogo](../sistemas/00-visao-geral.md). Os documentos mestres 04–07 orientam o domínio. O estudo territorial local (`arquitetura-territorial-e-integracao-regional.md`) e o [estudo de mobilidade](mobilidade-e-transito.md) são complementares.

- **Aprovado** identifica uma regra vigente no escopo indicado. **Proposto** identifica a divisão de trabalho recomendada nesta matriz. **Em investigação** indica alternativa ainda em análise. **Em aberto** indica falta de definição. **Futuro** sinaliza capacidade de uma etapa posterior, sujeita à especificação.
- As diretrizes e hipóteses da seção VI orientam o planejamento desta versão. Sua aprovação em documento fundamental ou ADR é distinta. Nenhuma linha certifica implementação ou desempenho.
- As fases da matriz indicam quando o dado é necessário. A fase de consolidação de um sistema pode ser posterior. Cada número remete ao catálogo. Nomes sem número indicam domínios transversais.

### Divergências e limites de interpretação

| Ponto | Origem e encaminhamento |
|---|---|
| Parcelas na Fase 1 ou 2 | O roteiro inicial sugeria 02 na Fase 1. O editor já trata lotes. O catálogo prevê gestão fundiária na 2. Preservar a distinção da [reconfiguração fundiária](../especificacoes/reconfiguracao-fundiaria.md). |
| Histórico, eventos e escalas | A hipótese inicial situava 11 e 12 em 3+ e 13 em 3. O catálogo mantém 11 em 5 e 12 e 13 em 5+. Registros locais, contratos diretos e agregados precedem os sistemas completos, conforme [04, §17.1](../sistemas/04-mobilidade-e-transporte.md) e [13](../sistemas/13-simulacao-multiescala.md). |
| Presença | O exemplo de contrato do 04 incluía a visão consolidada. O escopo operacional cobre a parcela de deslocamentos. Turismo e eventos exigem reconciliação. O responsável pelo total permanece aberto. |
| Tempo | O primeiro roteiro deixava passo e calendário em estudo. A revisão mantém o passo de um minuto como base de trabalho. O calendário de 360 dias e a opção 16x são hipóteses. O [ADR 0003](../decisoes/0003-desempenho-e-escalabilidade.md) exige passos fixos e frequências próprias, sem fixar esses números. |
| Região e lançamento | A integração regional da Fase 3.5 é direção de estudo. Permanecem globo, seleção geográfica e terreno real conforme [ADR 0002](../decisoes/0002-terreno-real.md), economia agregada e conexões externas genéricas. O [ADR 0004](../decisoes/0004-pacote-usa.md) mantém US-First e `packs/usa` ativo. |

## I. Matriz de propriedade dos dados

Cada linha agrupa informações com a mesma fronteira de escrita. A autoridade valida e publica a alteração. “Quem modifica” indica o processo autorizado, mesmo quando a solicitação parte de outro sistema. As consultas listadas são exemplos de dependências, sem autorização de escrita. Quando a autoridade está em aberto, a coluna de processo descreve a operação a atribuir.

### Território e estrutura urbana

| Entidade ou dado | Domínio proprietário | Sistema responsável | Quem modifica | Fontes | Quem consulta | Fase | Status | Observações |
|---|---|---|---|---|---|---|---|---|
| Mundo geográfico, relevo e origem | Geografia | Geografia | Geração territorial | Recorte, dados geográficos | 02, 03, 06 | 3.5 | Aprovado | Preservar referência no save |
| Região, indicadores externos e fluxos de fronteira | Território | Território (dados); 13 (projeções e conservação nas interfaces) | Consolidação regional | Agregados locais, exterior | 04, 06, Economia | 3–5+ | Em investigação | Indicadores regionais derivados das células não se somam a elas; fluxos exógenos em séries separadas |
| Município, unidade e limites administrativos | Administração | Governança | Configuração territorial | Pacote, território | 05, 07, 13 | 3+ | Proposto | Admite delegação |
| Jurisdição, limites de competência | Instituições | Governança | Atribuição regional | Regras, autoridades | 05, 06, 07 | 3+ | Proposto | Jurisdições podem se sobrepor |
| Zona urbana e uso do solo | Planejamento | 02 e planejamento | Regulação de usos | Parcelas, regras | 01, 03, 05 | 2–3 | Em investigação | Separar uso permitido de atividade real |
| Célula territorial de agregação: geometria, identidade e linhagem | Território | Território | Criação, divisão, fusão e substituição de células | Geografia, população | 04, 06, 07, 13 | 3 | Proposto | Unidade mínima, dimensão e regra de repartição pendentes (questões 28 e 39); independente de tiles, jurisdições, zoneamento e zonas de demanda |
| Mapa de resolução por célula e domínio | Multiescala | 13 | Transição coordenada | Gatilhos, orçamento, estados dos domínios | Domínios participantes, 11 | 3 (mínimo) e 5+ | Proposto | Nunca escolhido por câmera, perfil, velocidade ou hardware |
| Registro de materialização e de transição | Multiescala | 13 | Transição coordenada | Chave de geração, distribuição de origem, identificadores alocados | 09, 11, Demografia | 3 a decidir e 5+ | Proposto | Proveniência, não fato histórico |
| Orçamento de resolução e tabela de custos nominais | Configuração do mundo | 13, com valores por ADR | Comando explícito do jogador ou do cenário | Benchmarks do Core | Agendador, 13 | 3 | Proposto | Persistido no save; nunca medida do hardware |
| Vaga de carteira de titularidade | Propriedade | 09, com regras do 13 | Individualização | Estrutura de concentração regional | 05, 11 | 3 a decidir e 5 | Em investigação | Depende de dados de carteira (Sistema 13, questão 27) |
| Tile técnico | Processamento espacial | Geografia ou apresentação | Indexação ou carregamento | Terreno, visibilidade visual | Renderização, consultas | 2–3.5 | Proposto | Visibilidade só afeta apresentação |
| Parcela e identidade fundiária | Fundiário | 02 | Reparcelamento | Limites, regras | 03, 09 | 2 | Proposto | Rastrear origem das parcelas |
| Lote, geometria e frentes | Geometria | Editor do Core | Comandos de lote | Rede física, regras | 01, 02, 03 | 1 | Aprovado | Revalidar acesso após edição |
| Rede viária, interseção e infraestrutura física | Engenharia viária | Core viário | Comandos viários | Traçado, perfil, terreno | 02, 03, 04, 06 | 1–2 | Aprovado | Conexão física não concede movimento |
| Implantação, acessos e estacionamento físico | Implantação | 03 | Validação de projeto | Lote, recuos, usos | 01, 04, 05 | 2–4 | Proposto | Subsolo na 4 |
| Área de influência | Impacto | 07 | Delimitação por efeito | Fonte, terreno, redes | 05, Governança | 3+ | Proposto | Pode atravessar divisas |

### Edificações, capacidade e vínculos

| Entidade ou dado | Domínio proprietário | Sistema responsável | Quem modifica | Fontes | Quem consulta | Fase | Status | Observações |
|---|---|---|---|---|---|---|---|---|
| Edificação, unidade residencial, comercial ou industrial e capacidade física | Construções | 01 | Cadastro físico | 03, entrega de 05 | Ocupação, Economia, 06 | 1–3 | Proposto | Base física já distinta da ocupação |
| Conservação, idade e vida útil estimada | Construções | 01 | Ciclo de vida | Entrega, manutenção, tempo | 05, 08, 10 | 2+ | Futuro | Idade derivada da data de origem |
| Demolição e reconstrução | Construções | 01 e editor | Remoção ou nova construção | Comando, 05 quando aplicável | 02, 09, Ocupação | 1–5 | Aprovado | Reconstrução cria nova identidade |
| Reforma, abandono e condição de uso | Construções | 01 | Transição física | 05, inspeção, vacância | Ocupação, 08 | 3+ | Proposto | Vacância isolada não prova abandono |
| Interdição administrativa | Licenciamento | 05 | Autoridade competente | Risco, vistoria, regras | 01, 04, Ocupação | 3+ | Proposto | Separar ato e efeito físico |
| Ocupação residencial, vagas e disponibilidade | Ocupação | A definir | Alocação e desocupação | 01, 05, Demografia | 04, 06, Economia | 3 e 5 | Em aberto | Atribuição institucional pendente |
| Demanda habitacional não atendida | Habitação | A definir | Conciliação de oferta e busca | Renda, acesso, disponibilidade | Planejamento, Economia | 3 | Em investigação | Indicador candidato |
| Propriedade de terrenos e imóveis, proprietário | Propriedade | 09 | Transferência de titularidade | 02, 01, atos válidos | 05, Economia | 3–5 | Proposto | Admite pessoa ou instituição |
| Locador, locatário, contrato e aluguel pactuado | Contratos imobiliários | 09 | Celebração ou encerramento | Titularidade, partes | Ocupação, Economia | 5 | Futuro | Ocupante pode ser terceiro |

### População e domicílios

| Entidade ou dado | Domínio proprietário | Sistema responsável | Quem modifica | Fontes | Quem consulta | Fase | Status | Observações |
|---|---|---|---|---|---|---|---|---|
| População residente agregada por zona | Demografia | Demografia | Balanço populacional | Saldo natural e migração | 04, 06, 07, 13 | 3 | Proposto | Base permanente |
| Nascimentos, óbitos, idade e composição etária | Demografia | Demografia | Atualização de coortes | Tempo, ocorrências | 06, 07, Economia | 3+ e 5 | Proposto | Idade individual só no detalhe |
| Migração interna e externa | Demografia | Demografia | Transferência de residência | Origem, destino, admissão | Ocupação, 13 | 3+ | Proposto | Compensar saídas internas |
| Domicílio, composição, formação e separação | Ocupação | A definir | Vínculo residencial | Unidade, moradores | 09, Demografia | 5 | Em investigação | Várias famílias possíveis |
| Família e pessoa residente | Demografia | Demografia | Registro demográfico | Vínculos, mudanças | 09, Economia, 13 | 5 | Futuro | Manter ID nas transições |
| Deslocamento residencial, forçado e tempo de residência | Ocupação | A definir | Mudança ou realocação | 05, 10, vínculo anterior | Demografia, 11 | 3–5 | Em investigação | Perda de moradia não implica saída da cidade |
| Agente individual e papéis | Domínio de atuação | 09 ou Governança | Ativação pelo domínio | Pessoa, função, 13 | 11, 13 | 5+ | Em investigação | Preservar identidade inativa |
| Ausência temporária e presença derivada de viagens | Mobilidade | 04 | Saldo de deslocamentos | Viagens realizadas, horário | Presença, 07 | 3 | Proposto | Não altera residência |
| Visitantes, turistas e trabalhadores temporários | Atividade de origem | Economia e organizadores | Estimativa de entradas e estadias | Atividades, registros, 04 | Presença, 06 | 3+ | Em investigação | Deduplicar viagens |
| População presente e flutuante consolidada | Em aberto | A definir | Reconciliação por intervalo | 04, eventos, turismo, residentes | 06, 07, Economia | 3+ | Em aberto | Distinguir estoque e fluxo |
| Representação, resolução e reconciliação | Multiescala | 13 (coordenação); conteúdo nos domínios | Promoção ou consolidação | Estados de origem | Domínios participantes | 3 (fundamento agregado e invariantes mínimos) e 5+ (coordenação completa) | Proposto | Conservar totais atuais; entidades ativas, retidas e adormecidas |

### Economia e finanças

| Entidade ou dado | Domínio proprietário | Sistema responsável | Quem modifica | Fontes | Quem consulta | Fase | Status | Observações |
|---|---|---|---|---|---|---|---|---|
| População ativa, empregada e desempregada | Trabalho | Economia | Balanço laboral | Demografia, vínculos | 04, Governança | 3 | Proposto | Distinguir postos de pessoas |
| Empregos por setor e território, salários | Trabalho | Economia | Contratação e folha | Estabelecimentos, mão de obra | 04, Demografia | 3–5 | Proposto | Local de trabalho pode ser externo |
| Renda agregada e faixas por zona | Economia | Economia | Consolidação | Atividade ou rendimentos detalhados | Ocupação, 04, 07 | 3–5 | Proposto | Evitar somar duas resoluções |
| Renda individual | Economia | Economia | Liquidação de rendimentos | Trabalho, outras receitas | Família, fiscal | 5 | Aprovado | Valor no morador, classe calculada |
| Empresas, estabelecimentos e atividade econômica | Economia | Economia | Abertura e operação | Unidades, 09, licenças | 04, 06, 07 | 3+ | Proposto | Distinguir pessoa jurídica e local |
| Consumo, produção, demanda comercial e oferta de serviços | Mercado | Economia | Balanço de mercado | Renda, presença, capacidade | 04, fiscal | 3+ | Proposto | Serviços urbanos operados pelo 06 |
| Valor imobiliário e aluguel ofertado | Mercado imobiliário | Economia | Valoração | Oferta, localização, 09 | Ocupação, fiscal | 3–5 | Em investigação | Preço contratado no 09 |
| Investimento e custo previsto de construção | Investimento | Economia | Orçamentação | Projeto, preços, 05 | 05, Governança | 3 | Proposto | Distinguir execução e pagamento |
| Receita pública, despesa, arrecadação tributária e orçamento | Finanças públicas | Fiscal | Lançamento por ente | Bases econômicas, pacote, atos | Governança, 06 | 3 | Aprovado | Separar prefeitura e distrito escolar |
| Capacidade fiscal e dívida | Finanças públicas | Fiscal | Apuração e financiamento | Receitas, compromissos | Governança | 3+ | Em investigação | Escopo financeiro a validar |

### Mobilidade e transporte

| Entidade ou dado | Domínio proprietário | Sistema responsável | Quem modifica | Fontes | Quem consulta | Fase | Status | Observações |
|---|---|---|---|---|---|---|---|---|
| Rede operacional, permissões e controle de interseções | Mobilidade | 04 | Operação viária | Rede física, regras, 05 | 07, Economia | 3+ | Proposto | Movimentos independentes da geometria |
| Demanda, geração e distribuição de viagens | Mobilidade | 04 | Modelo de viagens | Residentes, atividades, empregos | 06, 07 | 3 | Proposto | Intenção não garante viagem |
| Escolha modal e atribuição de viagens | Mobilidade | 04 | Alocação de rotas | Oferta, custos, demanda | 07, Economia | 3+ | Proposto | Método pendente |
| Fluxo de tráfego, velocidade, densidade, filas e congestionamento | Mobilidade | 04 | Atualização operacional | Capacidade, rotas | 07, Economia | 3+ | Proposto | Por período e direção |
| Transporte público, frota, frequência e capacidade | Transporte | 04 | Operação das linhas | Oferta, rede, procura | 07, Governança | 3+ | Futuro | Separar oferta e embarques |
| Viagens não atendidas, cobertura e acessibilidade | Mobilidade | 04 | Avaliação da oferta | Custos, demanda, capacidade | Ocupação, 07 | 3+ | Proposto | Preservar déficit |
| Estacionamento operacional e logística | Mobilidade | 04 | Alocação de vagas e cargas | 03, empresas, rede | 07, Economia | 3–4+ | Futuro | Não alterar vagas físicas |
| Fluxos de pedestres e ciclistas | Mobilidade | 04 | Circulação por modo | Acessos, demanda | 07 | 3+ | Proposto | Representação visual independente |

### Infraestrutura e serviços

| Entidade ou dado | Domínio proprietário | Sistema responsável | Quem modifica | Fontes | Quem consulta | Fase | Status | Observações |
|---|---|---|---|---|---|---|---|---|
| Rede de água, abastecimento e consumo | Infraestrutura | 06 | Operação hidráulica | Ocupação, atividade, oferta | 05, 07 | 3+ | Proposto | Consumo efetivo limitado pela oferta |
| Rede de esgoto e tratamento | Infraestrutura | 06 | Coleta e processamento | Usos, geração, rede | 07, 10 | 3+ | Proposto | Registrar parcela não tratada |
| Energia e demanda energética | Infraestrutura | 06 | Balanço energético | Cargas, rede, produção | 04, 07 | 3+ | Proposto | Separar potência e energia |
| Drenagem | Infraestrutura | 06 | Operação pluvial | Chuva, relevo, solo | 07, 10 | 3+ | Proposto | Independe de moradores |
| Resíduos e telecomunicações | Serviços | 06 | Operadores por serviço | Atividades, rede, presença | 07, Governança | 3+ | Futuro | Unidades próprias por serviço |
| Capacidade instalada, disponível, cobertura e demanda não atendida | Serviços | 06 | Alocação por rede | Conexões, políticas, demanda | 05, 07, Economia | 3 | Proposto | Cobertura não garante atendimento |
| Interrupção, falha, manutenção e duração da indisponibilidade | Serviços | 06 | Operação e restabelecimento | 05, 10, tempo | 04, 07 | 3+ | Proposto | Obra no 05 |

### Ambiente, patrimônio e riscos

| Entidade ou dado | Domínio proprietário | Sistema responsável | Quem modifica | Fontes | Quem consulta | Fase | Status | Observações |
|---|---|---|---|---|---|---|---|---|
| Emissão na fonte, ruído e poluentes | Atividade emissora | 04 ou atividade | Modelo da fonte | Frota, operação industrial | 07 | 3+ | Proposto | Nunca inferir concentração diretamente |
| Concentração ambiental, propagação sonora e exposição | Impacto | 07 | Modelo territorial | Fontes, obstáculos, presença | 05, Governança | 3+ | Futuro | Depende de modelo validado |
| Receptor sensível, vulnerabilidade local e significância | Impacto | 07 | Análise por cenário | 06, 08, Demografia | 05, 10 | 3+ | Proposto | Distinguir intensidade |
| Avaliação de impacto persistida e fotografia da decisão | Impacto | 07 | Nova versão técnica | Projeto, cenários, dados válidos | 05, 11 | 3 | Proposto | Cache descartável, evidência imutável |
| Patrimônio protegido, preservação e restrição de uso | Patrimônio | 08 | Classificação patrimonial | 01, território, atos | 02, 05, 07 | 3+ | Futuro | Conservação física no 01 |
| Perigo, risco, vulnerabilidade a desastre e área afetada | Riscos | 10 | Análise de risco | Terreno, 06, exposição | 05, 07 | 3+ | Futuro | Preservar cenário |
| Desastre, dano e recuperação | Riscos | 10 | Registro da ocorrência | Perigo, inventários | 01, 05, 06, 11 | 3+ | Futuro | Cada operador atualiza seu ativo |

### Obras e administração

| Entidade ou dado | Domínio proprietário | Sistema responsável | Quem modifica | Fontes | Quem consulta | Fase | Status | Observações |
|---|---|---|---|---|---|---|---|---|
| Solicitação e processo de licenciamento | Licenciamento | 05 | Instrução administrativa | Projeto, jurisdição | 07, requerente | 3 | Proposto | Vincular versão |
| Aprovação, rejeição, autorização, condicionante e responsável | Licenciamento | 05 | Decisão competente | 07, regras, pareceres | 01, 06, 11 | 3+ | Proposto | Guardar justificativa e referência |
| Obra planejada ou em andamento, cronograma e progresso físico | Obras | 05 | Execução e conclusão | Licença, recursos, tempo | 01, 04, 06 | 3 | Proposto | Duração em tempo simulado |
| Custo realizado, atraso, interrupção e fiscalização | Obras | 05 | Medição e inspeção | Cronograma, ocorrências | Fiscal, 11 | 3+ | Futuro | Separar caixa e medição |
| Decisão política, mandato e período eleitoral | Instituições | Governança | Autoridade institucional | Calendário, votos, regras | 05, Fiscal, 11 | 3+ | Proposto | Não confundir mandato e licença |

### Eventos, persistência e memória

| Entidade ou dado | Domínio proprietário | Sistema responsável | Quem modifica | Fontes | Quem consulta | Fase | Status | Observações |
|---|---|---|---|---|---|---|---|---|
| Evento urbano, econômico, ambiental, político ou demográfico | Domínio de origem | Emissor | Registro da ocorrência | Mudança consolidada | 12, 11, interessados | 3+ | Proposto | Emissor detém conteúdo e duração |
| Evento de mobilidade ou infraestrutura | Operador | 04 ou 06 | Registro operacional | Rede e tempo | 07, 12 | 3+ | Proposto | Sinalizar começo e fim |
| Distribuição de eventos | Integração | 12 | Encaminhamento | Emissor, ordem | Assinantes | 5+ | Futuro | Evitar entrega aplicada duas vezes |
| Registro histórico, decisão histórica e linha do tempo | Memória | 11 | Arquivamento | Estados anterior e posterior, 05, 07 | Investigação, Governança | 5 | Futuro | Não reescrever o presente |
| Snapshot de leitura e estado consolidado | Simulação | Core | Publicação coordenada | Estados dos domínios | Todos | 3 | Em investigação | Fronteira temporal comum |
| Comandos e estado reversível | Edição | CommandHistory | Executar, desfazer e refazer | Comandos aceitos | Editor | 1 | Aprovado | Não equivale a retroceder a simulação |
| Save e versões de esquema | Persistência | Core | Serialização e migração | Dados canônicos | Carregamento | 1+ | Aprovado | Continuidade temporal a especificar |

### Tempo e agendamento

| Entidade ou dado | Domínio proprietário | Sistema responsável | Quem modifica | Fontes | Quem consulta | Fase | Status | Observações |
|---|---|---|---|---|---|---|---|---|
| SimulationClock, CurrentGameTime e calendário | Tempo | Core | Avanço autorizado | Passo, data inicial | Todos | 3 | Proposto | Instante comum |
| SpeedMultiplier e pausa | Controle do jogador | Apresentação | Seleção do usuário | Comando, tempo real | Execução | 3 | Proposto | Aplicar na próxima fronteira |
| StepSize | Tempo | Core | Configuração versionada | Regras temporais | Agendador | 3 | Proposto | Fixo na versão |
| SystemFrequency | Cadência do domínio | Domínio inscrito | Declaração versionada | Necessidade operacional | Agendador | 3 | Proposto | Múltiplas cadências possíveis |
| LastRunTime, próxima execução e estado do agendador | Agendamento | Core | Fechamento do ciclo | Calendário, dependências | Domínios, save | 3 | Proposto | Persistir o irrecuperável |
| Eventos programados e vencimentos | Agenda | Agendador | Agendar ou cancelar por solicitação | Domínio emissor | Emissor, 12 | 3+ | Proposto | Conteúdo permanece na origem |
| Espera, duração de processo ou evento | Processo de origem | 05, Ocupação ou emissor | Início, suspensão e término | Instantes e pausas do processo | Painéis, 11 | 3+ | Proposto | Viagem no 04, indisponibilidade no 06 |

## II. Regras de consistência

1. **Escrita única.** O consumidor lê estado, solicita uma alteração ou consulta um indicador. O proprietário valida, modifica e comunica o resultado. Um evento informa uma ocorrência. Recebê-lo duas vezes não autoriza duplicar seu efeito.
2. **Origem.** Um dado primário registra um fato. Um derivado resulta de uma regra. Uma projeção organiza dados para consulta. Um cache guarda resultados reutilizáveis enquanto suas entradas forem válidas. Registrar fonte, cobertura espacial, unidade, instante ou período, versão do modelo, incerteza e critérios de atualização de derivados persistidos.
3. **Qualidade.** Distinguir zero confirmado, desconhecido, ainda não calculado, indisponível, desatualizado, parcial e inválido. Marcar estimativas separadamente. Um relatório parcial enumera lacunas e dependências.
4. **Demandas próprias.** O 13 coordena representações. O 04 estima viagens, o 06 dimensiona serviços, o 07 estima exposição e a Economia calcula consumo e trabalho. Nenhuma procura insatisfeita gera habitantes por si só.
5. **Leitura consistente proposta.** No instante T, cada participante lê a última versão consolidada válida, inclusive para domínios menos frequentes. Identificar a data efetiva de cada entrada. Resultados intermediários ficam isolados. Resolver conflitos, validar saldos e publicar o conjunto em T seguinte. Dependência no mesmo instante exige estágio explícito e ordenado. Caso contrário, consumir no ciclo seguinte. Uma falha não publica meia transferência.
6. **Finalidades distintas.** O snapshot de leitura fixa um instante lógico. A consolidação produz a próxima versão. O Undo do editor reverte comandos aceitos. O save permite retomar o mundo. A fotografia usada pelo 05 conserva a avaliação original do 07, mesmo após invalidação de cache. O 11 organiza a memória. Nenhum desses usos exige uma cópia integral comum.
7. **Reprodução.** Comparar intervalos simulados iguais com estado inicial, sementes e sequências por domínio, regras, versões, entradas externas datadas e desempates iguais. Ordenar reduções paralelas, eventos e arredondamentos de modo estável. Verificar conservação ao agregar. A equivalência precisa de validação.
8. **Independência.** Administração, resolução computacional e detalhe visual são eixos distintos. Câmera, zoom, FPS, perfil gráfico, objetos visíveis e velocidade escolhida não selecionam regiões ou fenômenos a simular.

## III. Contratos de entrada e saída

Propostas de integração. As entradas são de leitura. A autoridade escreve apenas os resultados do seu domínio. A coluna de continuidade identifica o que preservar ou reconstruir de forma idêntica. As consultas são projeções temporárias, exceto quando vinculadas a uma decisão. A fase indica planejamento do catálogo, sem impor todas as saídas na estreia.

| Sistema ou domínio | Entradas e dependências | Saída a preservar | Consulta ou resultado temporário | Autoridade | Consumidores | Fase |
|---|---|---|---|---|---|---|
| 01 Construções | Lote, 03, entrega | Edifícios, unidades e conservação | Capacidade | 01 | Ocupação, 06 | 2 |
| 02 Parcelas | Limites, regras e rede | Identidade e divisão | Frentes elegíveis | 02 | 03, 09 | 2 |
| 03 Lot Layout | 02, recuos e projeto | Implantação aceita | Prévia e alternativas | 03 | 01, 04, 05 | 2 |
| 04 Mobilidade | Rede, empregos, população, 05 | Oferta, restrições e fluxos com continuidade | Viagens, tempos, acessibilidade e saldo de presença | 04 | 06, 07, Economia | 2 física, 3–5 operação |
| 05 Obras e licenciamento | Projetos, 07 e normas | Decisões, obras e cronogramas | Prazo restante | 05 | 01, 04, 06, 11 | 3 |
| 06 Infraestrutura | Redes, ocupação, atividade | Ativos, falhas e reservas | Consumo, cobertura e déficit | 06 | 04, 05, 07 | 3 |
| 07 Impactos | Receptores, 04, 06 e 08 disponível | Avaliação usada e versão | Exposição e alternativas | 07 | 05, 11 | 3 |
| 08 Patrimônio | Bens, atos e regras | Proteção e restrições | Compatibilidade | 08 | 02, 05, 07 | 3+ |
| 09 Propriedade e agentes | Imóveis, pessoas e empresas | Titularidade e contratos | Relações por imóvel | 09 | Ocupação, Economia | 3–5 |
| 10 Riscos | Terreno, ameaças e ativos | Ocorrências e danos | Mapas de risco | 10 | 05, 06, 07 | 3+ |
| 11 Histórico | Fatos e decisões | Registros e referências | Linha do tempo | 11 | Investigação | 5 |
| 12 Eventos | Ocorrências dos emissores | Pendências necessárias à retomada | Distribuição | 12 apenas na entrega | Assinantes | 5+ |
| 13 Multiescala | Estados, totais e contratos de conservação dos domínios | Mapa de resolução, registros de materialização e de transição | Projeções reconciliadas | 13 apenas na coordenação | Participantes | 3 (mínimo) e 5+ |
| Demografia | Moradia, economia e saldos | Residentes e movimentos | Distribuições | Demografia proposta | 04, 06, 07 | 3 e 5 |
| Ocupação | 01, 05, 09 e residentes | Alocações e mudanças | Vagas compatíveis | Em aberto | Demografia, 06 | 3 e 5 |
| Economia | Empresas, trabalho e população | Atividade, emprego e renda | Procura e consumo previstos | Economia proposta | 04, 07, Fiscal | 3 e 5 |
| Fiscal | Bases, atos e pacote | Saldos por ente | Projeções | Ente competente | Governança | 3 |
| Governança | Regras, indicadores, decisões | Atos, mandatos | Apoio estimado | Instituição competente | 05, Fiscal | 3+ |
| Geografia e território | Recorte e dados espaciais | Origem, limites e relevo | Consultas espaciais | Território | 02, 06, 13 | 2 testes, 3.5 real |
| Engenharia viária | Projeto, perfil e terreno | Geometria e topologia | Viabilidade | Core viário | 02, 04 | 1–2 |
| Tempo e agendamento | Avanço autorizado e cadências | Instante e agenda necessária | Execuções devidas | Core | Todos | 3 |
| Persistência | Estado consolidado | Save e versão | Validação | Persistência, apenas formato | Core | 1+ |
| Determinismo e geração | Seed, IDs e versão | Sequências necessárias e entidades materializadas | Candidatos procedurais | Cada gerador em seu domínio; alocação de identificadores centralizada no Core | 03, 10, 13 | Conforme uso |

A Fase 3 pode usar contratos diretos de estado, indicador, evento e consulta, conforme o [estudo de mobilidade, §15](mobilidade-e-transito.md). Preservar as fronteiras mesmo sem o 12. Para o 07, comparar sem intervenção, A e B sobre a mesma referência temporal. Cenários hipotéticos não alteram o mundo.

## IV. Ocupação residencial e origem dos moradores

A [edificação](../especificacoes/ciclo-de-vida-da-construcao.md) contém unidades físicas. O [projeto de implantação](../especificacoes/ocupacao-de-lotes.md) organiza o terreno. Capacidade habitacional admite unidades ou pessoas, com unidade de medida explícita. Uma unidade vaga pode estar indisponível por reforma ou interditada por ato administrativo. Para evitar contagem dupla, cruzar ocupação física e disponibilidade em eixos separados. Nunca somar todas as indisponíveis às vagas.

O proprietário detém o imóvel, o locatário contrata e o ocupante o utiliza. O domicílio reúne moradores em uma residência, inclusive pessoas sem parentesco ou várias famílias. Uma família descreve relações familiares ou econômicas. O vínculo residencial identifica onde a pessoa mora.

| Origem ou motivo | Fase 3 agregada proposta | Fase 5 detalhada proposta |
|---|---|---|
| Migração entre zonas ou municípios por emprego ou custo | Debitar e creditar no mesmo movimento | Transferir vínculo, conservar ID |
| Entrada externa | Registrar saldo na fronteira, só admitir uma vez | Registrar origem externa e nova residência |
| Formação ou separação de domicílio | Aumentar procura sem criar pessoas | Reorganizar vínculos e despesas |
| Obras, demolição ou desastre | Acompanhar deslocados e oferta de realocação | Preservar identidade, destino provisório e eventual retorno |

**Exemplo de conferência.** Uma obra entrega 100 unidades vazias, das quais 10 ficam interditadas. Das 90 disponíveis, 30 recebem domicílios locais com 70 pessoas e 20 recebem 45 pessoas de fora da região. Restam 40 vagas disponíveis e 10 vazias interditadas. O prédio tem 115 moradores. A cidade ganha 45, mantidas as demais condições. As unidades de origem só ficam vagas se o último ocupante sair.

Na Fase 3, conciliar por zona estoque, oferta elegível, entradas, saídas e procura não atendida. Registrar início da espera, incompatibilidade de renda, localização e acesso. Atualizar após liberação, busca, mudança, desistência, deslocamento e desocupação. Reavaliar pedidos antigos sem duplicar os ainda ativos. Um pedido atendido deixa a procura. O encerramento de um pedido não remove habitantes. Na Fase 5, avaliar preferências, aluguel, renda disponível, tamanho do domicílio e vínculos reais. `unmetHousingDemand` e `FamilyQueue` são hipóteses. A cadência de busca não fixa a data efetiva da mudança.

## V. População, presença e tempo

| Dimensão | Pergunta | Categorias |
|---|---|---|
| Vínculo territorial | Onde reside? | Residente ou não residente no recorte |
| Finalidade | O que faz? | Trabalho, estudo, visita, turismo, consumo ou evento |
| Localização em T | Onde está? | Casa, trabalho, escola, deslocamento ou outra atividade |
| Representação computacional | O que o Core processa? | Região, zona agregada, domicílio ou indivíduo seletivo |
| Representação visual | O que a câmera mostra? | Pessoas ilustrativas, sem autoridade demográfica |

A população demográfica permanece agregada por zona. Uma zona com 10.000 residentes, incluindo 2.000 detalhados, tem 8.000 representados só pelo agregado. Na Fase 5, a renda detalhada reside no morador. Família, prédio e cidade consolidam valores sem somar de novo a parcela já detalhada.

**Presença em T.** Partir dos residentes, descontar ausentes e incluir não residentes presentes uma vez. Definir a alocação de quem está em trânsito na fronteira. No detalhe, reconciliar identidades. Em agregados, usar grupos mutuamente exclusivos, saldos de entrada e saída e incerteza quando as fontes se sobrepõem. Um turista que chega de ônibus para um evento conta uma vez. Se a sobreposição for desconhecida, declarar cobertura parcial.

Distinguir estoque instantâneo, pessoas distintas no intervalo, fluxo de entradas e exposição em pessoas-hora. O 04 informa movimentos realizados. Eventos e estabelecimentos informam frequência e duração. Cruzar com `CurrentGameTime`, horários comerciais, escolares e de trabalho, fins de semana, dias úteis e sazonalidade futura. Uma ausência temporária mantém o vínculo residencial. O consolidador da presença segue em aberto.

## VI. Sistema de Tempo e frequências de simulação

### 6.1 — Parâmetros de partida e hipóteses

| Elemento | Regra de partida | Limite |
|---|---|---|
| Passo fixo | 1 minuto de jogo | Granularidade do relógio. O 04 ainda precisa validar estabilidade e eventuais subpassos internos. |
| Calendário experimental | Hipótese de 12 meses de 30 dias, 360 dias por ano, 24 horas por dia, 60 minutos por hora | 518.400 passos anuais, sem bissexto. Regras fiscais e datas regionais precisam de mapeamento próprio. |
| Velocidades da Fase 3 | Pausa 0x, normal 1x, rápida 3x e opção experimental 16x | Multiplicadores sobre uma taxa base ainda por medir. Não equivalem a minutos por segundo real. |
| Troca em curso | Concluir o passo iniciado sob a seleção anterior. Aplicar a última solicitação válida na fronteira seguinte. | Preservar frações e trabalho devido, sem cortar, reiniciar, duplicar ou recalcular retroativamente. |
| Fase 3+ | Avaliar 64x e avanço até evento | Sem compromisso de lançamento. Para saltos longos, exigir agregação equivalente. |

### 6.2 — Relógio e agendador do Core

A apresentação recebe a escolha de velocidade. A camada de execução converte tempo real em avanço solicitado. O Core valida o avanço. O `SimulationClock` controla exclusivamente o instante lógico e o calendário. O `SimulationScheduler` usa as frequências declaradas, a agenda e as dependências para determinar execuções e sua ordem. Todos recebem a mesma referência. Tráfego, demanda, moradia, salários, obras, política, impactos e conteúdo dos eventos continuam nos respectivos domínios.

### 6.3 — Mudança de velocidade e pausa

Durante o passo de 08h07 a 08h08 a 16x, o jogador pede 1x. O Core consolida 08h08 uma vez. A partir dessa fronteira o novo ritmo rege o avanço. Uma rotina por minuto terá oito vencimentos em oito minutos, mesmo que a tela atualize menos vezes. Em pausa, não iniciar outro passo até retomar. Operações permitidas de planejamento e edição ficam datadas e ordenadas no instante parado. A retomada não cobra o tempo real em pausa.

### 6.4 — Frequências iniciais para validação na Fase 3

Valores de partida propostos para a primeira medição. A execução de uma rotina futura depende da sua fase. A frequência de renderização, a gravação de saves e a publicação de resultados são independentes do passo. Um domínio pode registrar várias rotinas.

| Processo | Primeiro intervalo em tempo de jogo | Motivo ou exceção |
|---|---|---|
| 04 mobilidade | 1 minuto | Filas e fluxos. Validar subpassos por modelo |
| 06 infraestrutura | Consumo a cada hora, falhas no evento | Evitar atraso de uma interrupção |
| 05 obras | 1 hora e marcos agendados | Entrega ou bloqueio pode vencer antes |
| Economia | Consumo diário, balanço semanal | Preservar vencimentos contratuais |
| Ocupação | Busca diária, mudança no evento | Reagir a interdição imediatamente |
| Migração | A cada 7 dias contínuos | Não reiniciar a semana na virada do mês |
| Demografia | Fechamento mensal | Manter data dos fatos individuais posteriores |
| Governança | Vencimento no calendário político | Respeitar início e fim de mandato |
| 07 impacto | Solicitação ou invalidação relevante | Consultar relatório não recalcula |
| Eventos e histórico | No vencimento e na consolidação | Separar fato, entrega e registro |

### 6.5 — Desempenho e precisão

Validar precisão, custo por cidade, densidade, múltiplos municípios, diferenças de resolução, picos de eventos, carregamento e dependências. Acelerar conserva o tempo de viagem, duração de obra, regras de migração e resultados do período. Se faltar capacidade, limitar o avanço efetivo e sinalizar atraso sem descartar passos. Não garantir 16x ou 64x em qualquer máquina.

### 6.6 — Avançar até o próximo evento na Fase 3+

1. Escolher o próximo marco elegível, como entrega, interdição, eleição, desastre descoberto, vencimento, falha ou mudança econômica. Separar o alvo visível dos vencimentos internos.
2. Dividir o intervalo nas descontinuidades relevantes. Para intervalos longos, agregar por domínio em blocos com resultado equivalente à execução normal. Não extrapolar crescimento percentual nem congelar trânsito arbitrariamente.
3. Encerrar cada bloco no primeiro limite seguro. Se um efeito antecipar um marco, subdividir antes de publicar. Processar vencimentos simultâneos em ordem estável. Parar no primeiro evento elegível, inclusive quando surgir antes do alvo original.
4. Admitir passos exatos em trechos curtos ou residuais. Quando não houver equivalência demonstrada para um trecho longo, restringir o salto à fronteira segura e informar o limite. Não oferecer um salto anual por simples aceleração irrestrita.
5. Comparar estado canônico, agenda, saldos, históricos, eventos e sequências aleatórias com o percurso normal. Validar também após salvar e reabrir. Um ano do calendário hipotético de 360 dias tem 518.400 passos. A estimativa de 525.600 refere-se a 365 dias.

### 6.7 — Continuidade temporal e persistência

Salvar em fronteira consolidada ou definir retomada equivalente. Preservar data, minuto, calendário e versões, seed e estados aleatórios necessários, execuções não reconstruíveis, eventos futuros com desempates, filas, cronogramas, esperas e processos em curso. Reconstruir apenas dados reproduzíveis. Pausa e velocidade são preferências a avaliar. Excluir do estado lógico o acumulador de tempo real, salvo necessidade demonstrada de continuidade. Migrar regras por versão, evitando disparar um vencimento duas vezes.

### 6.8 — Reversão e equivalência de resultados

A [estrutura do projeto](../01-estrutura-do-projeto.md) e o CommandHistory descrevem reversão de comandos. O modelo do save registra a base física e regional. Nenhum deles define por si só uma política de reversão temporal. Os testes futuros de equivalência devem variar velocidade, pausa, câmera, perfil gráfico, concorrência e retomada, mantendo os mesmos comandos nos mesmos instantes simulados.

### 6.9 — Hipóteses de produto para validação

- **Calendário.** Validar na Fase 3 o ano lógico de 12 × 30 dias e a relação entre calendário e iluminação visual de dia e noite. O passo fixo, o calendário lógico, o ciclo de luz, a velocidade e as regras regionais são independentes. Feriados, eleições, exercícios fiscais, estações e obrigações legais exigem mapeamento regional.
- **Velocidade.** Em 16x, a estimativa de 7,5 a 11 segundos reais por semana simulada pressupõe uma semana de 120 a 176 segundos em 1x. A taxa base ainda precisa ser medida. Avaliar prazos administrativos, conforto, legibilidade e desempenho antes de confirmar a opção. A proteção vale em qualquer velocidade.
- **Eleição.** A hipótese a validar é a apresentação do evento institucional, inclusive a eventual pausa para reconhecer o resultado. A simulação eleitoral aplica as regras políticas e regionais. A Central jamais oferece a escolha do vencedor. Só uma reação posterior que exija decisão da autoridade pode entrar como pendência.

As diretrizes a seguir mantêm Governança transversal e o Sistema 12 como futuro distribuidor de eventos. O relógio e o agendador pertencem ao Core. A Central consulta os domínios de origem. A numeração oficial permanece de 01 a 13.

### 6.10 — Eventos, decisões, notificações e níveis de interrupção

O Urbanworks precisa distinguir três conceitos independentes:

**Evento:** fato ocorrido no mundo simulado, produzido por um sistema, autoridade, agente ou processo.

**Decisão:** escolha ou autorização que precisa ser tomada por uma autoridade competente, humana ou delegada.

**Notificação:** informação apresentada ao jogador sobre acontecimentos, decisões, prazos ou consequências.

Um evento não gera necessariamente uma decisão. Uma decisão não precisa necessariamente interromper a simulação. Uma notificação não significa que o jogador precise agir.

Exemplo: um incêndio é um evento; o acionamento dos serviços de emergência pode ser uma resposta operacional automática; a necessidade de aprovar recursos extraordinários pode gerar uma decisão; o relatório do ocorrido pode ser uma notificação investigável.

#### 6.10.1 — Níveis de interrupção

| Nível | Comportamento | Exemplos |
|---|---|---|
| **Pausa obrigatória** | O relógio para e apresenta uma situação que exige reconhecimento ou intervenção humana antes de continuar. | Escolha irreversível que exige decisão do jogador; situação institucional excepcional sem autoridade delegada competente; evento de produto que exige reconhecimento explícito. |
| **Decisão pendente** | A decisão aparece na Central de Decisões. O jogo pode continuar, desacelerar ou pausar conforme configuração, prazo e necessidade de intervenção humana. | Política pública; licenciamento sujeito à decisão governamental; negociação institucional; aprovação orçamentária. |
| **Notificação investigável** | O jogo continua. O jogador recebe informação e pode investigar quando quiser. | Reclamações de moradores; alterações de trânsito; crescimento de bairro; avaliações de impacto; alterações econômicas relevantes. |
| **Registro silencioso** | O acontecimento é processado e registrado sem notificação individual. | Nascimentos e falecimentos; mudanças residenciais; arrecadação rotineira; envelhecimento de construções; movimentações administrativas ordinárias. |

A classificação deve ser definida pelo tipo de evento, sua gravidade, suas consequências, as regras regionais e a autoridade competente. Não deve depender exclusivamente de uma classificação visual ou de interface.

#### 6.10.2 — Regras de proteção

1. Uma decisão pendente nunca desaparece sem registro de seu desfecho.
2. Todo prazo deve possuir uma referência temporal explícita, em tempo de jogo.
3. Quando relevante, deve ser apresentada uma estimativa de tempo real restante até o vencimento.
4. O jogador deve saber o que acontece se não decidir: consequência conhecida, estimada ou ainda desconhecida.
5. Decisões relevantes devem apresentar alternativas, impactos estimados e restrições aplicáveis.
6. A ausência de decisão não pode ser tratada automaticamente como aprovação.
7. O comportamento após o vencimento deve ser definido pelo domínio responsável: expiração, encaminhamento, prorrogação, decisão substitutiva ou outra consequência prevista.
8. O histórico deve preservar o acontecimento original, sua data, a autoridade responsável, a decisão tomada e suas consequências.
9. O jogo não deve transformar rotinas administrativas em emergências artificiais.
10. A apresentação de uma notificação não pode alterar o estado simulado por si só.

#### 6.10.3 — Configuração do jogador

O jogador poderá ajustar a apresentação e o nível de interrupção:

- **Minimalista:** somente acontecimentos críticos e decisões indispensáveis.
- **Padrão:** acontecimentos relevantes, prazos e decisões importantes.
- **Detalhado:** maior quantidade de notificações e informações investigáveis.
- **Customizado:** configuração individual por categoria e tipo de evento.

A configuração controla a apresentação e a interrupção, não a ocorrência dos eventos nem a execução das regras simuladas.

Eventos classificados como pausa obrigatória não podem ser desativados por essa configuração.

Uma decisão já delegada e que não exija intervenção humana não deve provocar uma pausa obrigatória apenas por estar pendente no sistema.

### 6.11 — Central de Decisões, delegação e protocolos institucionais

#### 6.11.1 — Central de Decisões

Todas as decisões que aguardam uma autoridade devem ser reunidas em uma Central de Decisões unificada.

A Central é uma projeção organizada de decisões pertencentes aos seus respectivos domínios e autoridades. Ela não é proprietária das decisões, não substitui os sistemas responsáveis e não executa regras de domínio.

A Central deve permitir administrar decisões em diferentes escalas:

- Governo regional.
- Municípios.
- Autoridades municipais.
- Autoridades regionais.
- Decisões delegadas.
- Decisões que dependem de cooperação entre municípios.
- Decisões com conflito ou dúvida de competência.

**Filtros mínimos:**

- Urgência: crítica, pendente, informativa.
- Categoria: licenciamento, política, crise, negociação, orçamento e outras categorias futuras.
- Município ou unidade administrativa.
- Escala de competência: local, municipal, regional ou intermunicipal.
- Autoridade competente.
- Responsável atual: jogador, prefeito, secretário ou outra autoridade delegada.
- Situação: aguardando, em análise, delegada, decidida, expirada, cancelada ou encaminhada.

**Ordenação:**

- Prazo mais próximo.
- Gravidade.
- Consequência estimada da não decisão.
- Escala territorial.
- Competência da autoridade.

**Contexto mínimo de cada decisão:**

- O que aconteceu e sua origem.
- Qual domínio é responsável.
- Qual autoridade possui competência.
- Por que a decisão é necessária.
- Alternativas disponíveis.
- Impactos estimados.
- Restrições legais e regionais.
- Consequência de não decidir.
- Prazo e tempo restante.
- Existência de delegação.
- Histórico de encaminhamentos e decisões anteriores.

A Central deve permitir abrir o contexto completo no sistema de origem, sem duplicar sua lógica ou seus dados.

#### 6.11.2 — Delegação de decisões para a IA

O jogador poderá delegar categorias de decisões a autoridades controladas pela IA, como prefeitos e secretários.

A delegação deve ser configurável por:

- Categoria de decisão.
- Município ou unidade administrativa.
- Autoridade delegada.
- Competência institucional.
- Limite financeiro, quando aplicável.
- Limites legais e regionais.
- Critérios de risco e gravidade.
- Condições de escalonamento ao jogador.

A delegação não representa transferência irrestrita de poder.

A IA deve respeitar as competências, as regras regionais, os limites financeiros e as políticas administrativas vigentes.

A IA poderá:

- Decidir quando possuir competência e autorização.
- Solicitar informações adicionais.
- Encaminhar uma decisão a outra autoridade.
- Recusar a decisão por ausência de competência.
- Escalonar a situação ao jogador quando ultrapassar seus limites.

**Regras de auditoria:**

1. Toda regra de delegação possui versão e histórico.
2. Alterar uma política de delegação não reinterpreta decisões passadas.
3. Toda decisão da IA registra a autoridade delegada, a regra aplicada, a justificativa, o contexto disponível e as consequências.
4. A IA não pode decidir fora de sua competência.
5. Uma decisão tomada pela IA deve ser distinguível de uma decisão tomada diretamente pelo jogador.
6. Decisões delegadas podem ser investigadas e auditadas posteriormente.
7. A existência de delegação não elimina a responsabilidade institucional prevista no pacote regional.

#### 6.11.3 — Decisões reservadas ao jogador

Algumas decisões não devem ser delegadas livremente pela configuração comum de delegação:

- Escolha de candidatura e reação do jogador ao resultado eleitoral, quando cabíveis.
- Resposta do jogador a um processo de impeachment ou remoção. A deliberação cabe às instituições competentes.
- Decisões de mandato e continuidade do governo.
- Crises fiscais graves que ultrapassem os limites delegados.
- Mudanças institucionais irreversíveis que exijam autoridade superior.

A classificação exata deve respeitar o pacote regional e as regras institucionais aplicáveis.

**Importante:** eleição é um evento institucional, não uma decisão do jogador. O jogador não escolhe o resultado eleitoral. Ele recebe o resultado produzido pela simulação e pode decidir como reagir às suas consequências políticas e administrativas.

A delegação de protocolos emergenciais continua permitida, mesmo em situações que normalmente exigiriam intervenção humana, desde que o protocolo regional determine a resposta automática.

#### 6.11.4 — Protocolos emergenciais

Eventos emergenciais podem acionar protocolos automáticos definidos pelo pacote regional.

Exemplos:

- Incêndio: acionamento dos serviços de bombeiros.
- Deslizamento: acionamento da defesa civil.
- Inundação: procedimentos de alerta, proteção e resposta.
- Falha crítica de infraestrutura: procedimentos de contingência e restabelecimento.

O pacote regional define competências, procedimentos, limites e regras institucionais. Os sistemas operacionais continuam responsáveis pelos dados e processos de seus respectivos domínios.

Exemplo de separação:

- Sistema 10: risco, desastre, dano e recuperação.
- Sistema 06: infraestrutura, disponibilidade e serviços urbanos.
- Sistema 04: mobilidade, acessibilidade e deslocamento operacional.
- Governança: competências, autoridade e decisões institucionais.
- Sistema 11: memória histórica persistente, quando implementado.

O protocolo não transfere a propriedade dos dados de um sistema para outro.

O jogador pode investigar posteriormente o acontecimento, a resposta, os recursos utilizados e as consequências.

O acionamento automático de um protocolo não significa que todas as decisões posteriores também sejam automáticas.

#### 6.11.5 — Custo de não decidir

O custo de não decidir pertence ao domínio responsável pela decisão.

Exemplos:

- Sistema 05 informa as consequências administrativas de um licenciamento expirado.
- Governança informa as consequências institucionais de uma decisão não tomada.
- Economia fornece estimativas de impacto financeiro.
- Sistema 06 informa consequências operacionais sobre infraestrutura e serviços.

A Central apenas reúne essas informações.

As consequências devem ser identificadas como:

- Conhecidas e determinadas por regra.
- Estimadas por modelo.
- Condicionais a acontecimentos futuros.
- Desconhecidas ou ainda não calculáveis.

Estimativas nunca devem ser apresentadas como resultados garantidos.

### 6.12 — Proteção de prazos e desaceleração automática

O avanço do tempo não pode tornar decisões importantes impossíveis de acompanhar.

A proteção temporal deve considerar:

- Prazo restante em tempo de jogo.
- Estimativa de tempo real até o vencimento.
- Velocidade atual da simulação.
- Nível de interrupção escolhido pelo jogador.
- Existência de autoridade delegada competente.
- Gravidade e reversibilidade da decisão.
- Regras de prazo do pacote regional.

Quando uma decisão relevante se aproximar do vencimento, o sistema poderá reduzir automaticamente a velocidade, apresentar aviso ou pausar, conforme a classificação do evento e a configuração permitida.

A desaceleração deve ocorrer antes de o prazo se tornar impossível de acompanhar.

Regras fundamentais:

1. A velocidade 16x não pode ignorar prazos.
2. Pausas obrigatórias prevalecem sobre a velocidade selecionada.
3. Decisões delegadas não devem desacelerar o jogo como se dependessem do jogador.
4. A proteção não deve interromper continuamente o jogo por decisões rotineiras.
5. A desaceleração deve ser determinística e independente da taxa de quadros.
6. O jogador deve saber quando a velocidade foi alterada automaticamente e por quê.
7. O comportamento deve ser validado com prazos curtos e longos, inclusive em situações com várias decisões simultâneas.

A proteção é uma diretriz de produto para validação. Ao avançar em blocos, tratar o próximo aviso, a desaceleração e a pausa obrigatória como limites do bloco. Reavaliar a competência e os prazos restantes antes de retomar. Uma pausa congela o prazo em tempo de jogo. A estimativa em tempo real depende do ritmo efetivo e fica suspensa durante a pausa.

## VII. Questões técnicas por fase

As linhas 13, 14 e 16 remetem aos parâmetros e hipóteses da seção VI. A escolha do calendário permanece em estudo. “Parcial” indica princípio estabelecido com mecanismo pendente. As questões de etapas posteriores não bloqueiam a primeira simulação agregada.

| Questão | Fase | Dependências | Impacto | Status |
|---|---|---|---|---|
| 1. Qual domínio deve ser proprietário da população presente consolidada? | 3 | 04, Demografia, atividades | Publicação única da presença | Aberto |
| 2. Como separar população residente, população temporária e presença derivada de mobilidade? | 3 | 04 e Demografia | Evitar dupla contagem | Em estudo |
| 3. Como representar ocupação residencial agregada na Fase 3? | 3 | 01, 05 e Ocupação | Balanço de unidades | Em estudo |
| 4. Como reconciliar ocupação agregada e famílias detalhadas na Fase 5? | 5 | 09 e 13 | Reconciliação dos vínculos | Parcial |
| 5. Como tratar conflitos entre dados agregados e individuais? | 5 | 13 e proprietários | Resolução de divergências | Em estudo |
| 6. Qual domínio é proprietário dos dados econômicos? | 3 | Economia, Fiscal e 09 | Autoridade sobre renda e contratos | Aberto |
| 7. Como representar a capacidade habitacional sem criar população artificialmente? | 3 | 01 e 03 | Separar estoque e ocupação | Parcial |
| 8. Como preservar decisões e avaliações históricas? | 3 | 05, 07 e futuro 11 | Evidência imutável | Parcial |
| 9. Como compartilhar snapshots consistentes entre sistemas? | 3 | Core e domínios | Consistência de leitura | Em estudo |
| 10. Como versionar dados e regras entre saves? | 3 | Persistência | Compatibilidade | Parcial |
| 11. Como tratar migração e deslocamento entre municípios? | 3+ | Território e 04 | Saldo entre municípios | Em estudo |
| 12. Como representar população presente gerada por eventos e turismo? | 3+ | 04 e atividades | Cobertura de visitantes | Em estudo |
| 13. Qual é o passo fixo adequado do relógio de jogo? | 3 | ADR 0003 e 04 | Validar minuto e subpassos | Parcial |
| 14. O calendário deve usar meses de duração fixa ou calendário real? | 3 | Fiscal e Governança | Validar 12 × 30 e o mapeamento regional | Em estudo |
| 15. Qual é a duração de um dia e de um ano de jogo em tempo real na velocidade padrão? | 3 | Produto e desempenho | Calibrar o ritmo de 1x | Aberto |
| 16. Quais frequências cada sistema realmente necessita? | 3 | Domínios e medições | Validar tabela inicial | Parcial |
| 17. Como representar sistemas que possuem mais de uma frequência interna? | 3 | 06 e agendador | Coexistência de cadências | Em estudo |
| 18. Como ordenar sistemas que precisam executar no mesmo instante? | 3 | Agendador e contratos | Dependências simultâneas | Em estudo |
| 19. Como tratar eventos simultâneos? | 3 | Emissores e agendador | Desempate reproduzível | Em estudo |
| 20. Como garantir que o avanço acelerado preserve resultados equivalentes? | 3 | Core e persistência | Equivalência em 1x, 3x e 16x | Parcial |
| 21. Como implementar avanço até o próximo evento sem ignorar processos intermediários? | 3+ | Agenda e modelos | Descobrir limites seguros | Parcial |
| 22. Quais estados do agendador precisam ser persistidos? | 3 | Persistência e agenda | Retomada exata | Em estudo |
| 23. Como a mudança de velocidade interage com pausas e operações de construção? | 3 | Editor e execução | Ordem durante pausa | Parcial |
| 24. Como o relógio se relaciona com o CommandHistory e Undo/Redo? | 3 | CommandHistory e Core | Reversão após avanço | Aberto |
| 25. Como tratar migração de saves quando regras temporais forem alteradas? | 3 | Persistência e calendário | Vencimentos em saves antigos | Em estudo |
| 26. Como manter desempenho em 16x ou 64x? | 3 e 3+ | ADR 0003 e medições | Capacidade em 16x e depois 64x | Em estudo |
| 27. Qual deve ser a estratégia de processamento agregado para períodos longos? | 3+ | Modelos e 13 | Equivalência dos blocos | Em estudo |
| 28. Qual a unidade espacial mínima e como cruzá-la com bairros e distritos? | 3 | Território e 02 | Zonas estatísticas comparáveis | Aberto |
| 29. Quais campos e defasagens aceitar nos contratos básicos? | 3 | 04, 06, 07 e Demografia | Integração inicial | Em estudo |
| 30. Como propagar ausência, estimativa, validade e cobertura parcial? | 3 | Todos os produtores | Confiabilidade dos indicadores | Em estudo |
| 31. Como medir e atualizar demanda não atendida? | 3 | Ocupação e Economia | Acesso à moradia | Em estudo |
| 32. Como selecionar origem e destino das novas alocações? | 3 | Demografia e Ocupação | Conservação dos residentes | Em estudo |
| 33. Como representar territórios externos e migração inter-regional agregada? | 3+ | 04 e Território | Fluxos externos contínuos | Em estudo |
| 34. Como sincronizar regiões com resoluções distintas? | 3+ | 13 e Território | Coerência entre escalas | Em estudo |
| 35. Como representar famílias, domicílios e vínculos residenciais distintos? | 5 | 09 e Demografia | Ocupação detalhada | Em estudo |
| 36. Fila ou busca descentralizada? Como relacionar renda, aluguel, prioridade e espera? | 5 | Ocupação, 09 e Economia | Compatibilidade financeira | Em estudo |
| 37. Quando detalhar migração, trabalhadores externos e estudantes? | 5 | 04, Economia e Demografia | Residência e emprego | Em estudo |
| 38. Como gerar e reativar IDs, preservar distribuições conjuntas e arredondar sem viés? | 5+ | 13 e Persistência | Transições completas | Em estudo |
| 39. Como repartir cada grandeza quando uma célula for dividida ou fundida? | 3.5 | Território e domínios | Conservação na linhagem de células | Em estudo |
| 40. Os dados regionais fornecerão estrutura de carteiras de titularidade? | 3 a decidir / 5 | 09 e pacote regional | Concentração sem titulares duplicados | Em estudo |
| 41. Qual mecanismo garante a publicação atômica do estado consolidado (raiz única ou diário de transição)? | 3 | Core e persistência | Atomicidade das transições do 13 | Em estudo |

## VIII. Evolução por fases

| Marco | Alcance e dependências |
|---|---|
| Editor de precisão | Editor de geometria concluído e preservado. Sem relógio obrigatório. Após revisão e aprovação da matriz, o trabalho planejado é retomar o Passo 12 antes da Fase 2. |
| Fase 2 | Apresentação 3D, relevo de teste, interface, edificações, implantação e infraestrutura viária física. Manter fronteiras para o futuro relógio. |
| Fase 3 | Agendador do Core, pausa e velocidades básicas propostas, com 16x experimental, consistência temporal, save e retomada, obras com progresso, população e ocupação agregadas, economia e primeiros contratos 04/06/07. Medir desempenho. |
| Fase 3.5 | Globo e terreno real obrigatórios. Estudar integração populacional regional agregada, continuidade de fluxos administrativos, exterior genérico e compatibilidade de resoluções sem ampliar o aceite do EA. |
| Fase 3+ | Avaliar processamento em blocos, eventos, calendário, 64x, saltos e integrações entre municípios. O sinal + indica aprofundamento, sem fixar data de entrega. |
| Fase 4 | Estruturas subterrâneas e garagens. Distinguir capacidade física e uso operacional. |
| Fase 5 e 5+ | Pós-lançamento. Domicílios, famílias, renda por morador, aluguel, vínculos de trabalho, idade e permanência. Agentes seletivos e transições completas com preservação de identidade. O agregado continua como base. |
| Pós-EA | Investigar migração e relações regionais profundas, sazonalidade avançada, relações sociais, economia e instituições de longo prazo. |

## IX. Estrutura conceitual do Sistema de Tempo

Responsabilidades lógicas em estudo. Os nomes não prescrevem classes, módulos ou interfaces.

```text
Apresentação e execução
  Seleção de velocidade → acumulador de tempo real → avanço solicitado
Core
  SimulationClock      → calendário, CurrentGameTime e StepSize
  SimulationScheduler  → frequências, próximas execuções, ordem e eventos agendados
  Domínios             → leitura consistente, resultados intermediários e validação
  Estado consolidado   → nova referência temporal, consultas, persistência e memória
```

### Exemplo de ciclo com entrega de obra e demanda residencial

1. A execução recebe o tempo real decorrido e converte a parcela autorizada segundo a velocidade vigente.
2. O Core determina a próxima fronteira de minuto. O agendador reúne vencimentos, dependências e eventos devidos.
3. O 05 e Ocupação leem a mesma referência consolidada. O 05 propõe a entrega. O 01 valida a capacidade física correspondente.
4. Neste exemplo, a disponibilidade só entra na busca após a publicação conjunta. Se a busca também vencer neste instante, ela ainda lê a oferta anterior. Uma política de entrega antes da busca exigiria estágio ordenado explícito. A escolha continua aberta.
5. Cada autoridade valida suas alterações. Conferir totais e publicar juntos o instante, os resultados e a próxima agenda. Uma unidade entregue sem alocação permanece vaga.
6. O próximo ciclo elegível consome a nova oferta. A interface consulta o estado consolidado. Salvar e reabrir nesse ponto deve conservar a entrega sem reaplicá-la.

**Critério para a revisão futura.** Repetir conceitualmente o cenário com troca de 16x para 1x, pausa e retomada, alteração da câmera e salto autorizado. Comparar as mesmas fronteiras lógicas. Ocupação, saldo demográfico, prazos, decisões e agenda devem coincidir sob as condições da seção II. Essa é uma proposta de validação futura.
