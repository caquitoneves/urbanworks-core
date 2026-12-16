# Sistema 04 · Transporte e mobilidade urbana — relatório de investigação

> **Situação:** investigação para revisão. Não é decisão, não altera documentos oficiais e não autoriza implementação.
> **Data:** 15/12/2026. **Base investigada:** `C:/dev/urbanworks/desenvolvimento` (base `9542f5d` com as alterações do M4.5, mais a proposta C2 e o ADR 0008 registrados nesta pasta). Não toca nas séries A/B/B′ nem na cópia do Codex.
>
> **Etiquetas de origem**, usadas em todo o texto:
> - **[Doc]** documento do projeto;
> - **[Código]** leitura do código;
> - **[Externa]** referência externa;
> - **[Hipótese]** suposição a verificar;
> - **[Rec.]** recomendação desta investigação;
> - **[Decisão]** decisão ainda necessária.

## 1. Resumo executivo

1. **O que o Sistema 04 deve representar:** a capacidade de pessoas e mercadorias alcançarem atividades no tempo certo, a que custo e com quais alternativas, e como isso muda com a cidade e com as decisões. **[Doc]** S04 §23: "mobilidade não é fazer veículos circularem pelo mapa".
2. **Limite documental decisivo:**
   - **[Doc]** O Modelo de Produto §3.3 exclui o simulador de rotina individual e cada veículo como unidade de decisão. O §10.2 exige no lançamento "trânsito e acessibilidade em nível agregado".
   - **[Doc]** O Plano Estratégico §8 (não-objetivos) diz o mesmo.
   - **[Doc]** O S04 §19 (Fase 5) "preserva o cálculo agregado e exclui a simulação contínua da rotina de cada pessoa e de cada veículo".
   - **Consequência:** a realidade temporal pedida (horários, viagens encadeadas, criança levada à escola) precisa caber num modelo **agregado com estrutura de atividades e tempo**, e não em agentes contínuos.
3. **Arquitetura recomendada [Rec.]:** um **modelo por atividades, agregado por segmentos da população e por intervalos de um dia típico**.
   - Cada segmento de domicílio, numa célula territorial, tem um programa de atividades com janelas de horário.
   - O programa gera viagens e encadeamentos por intervalo, distribuídas e repartidas por modo com custo generalizado e alocadas numa rede operacional derivada (U09), numa única linha de demanda com **classe de demanda** (pessoas, mercadorias, serviços).
   - A **acessibilidade dependente do horário** é o resultado principal.
   - Veículos visíveis são amostras da apresentação, coerentes com os fluxos agregados.
4. **Estado real:**
   - **[Código]** Não há nada de mobilidade implementado.
   - **[Código]** Existem só o `SimulationClock` (relógio de desenvolvimento), o sentido das faixas nos perfis e os parâmetros provisórios de velocidade e capacidade por faixa em `packs/usa/roads.json`.
   - **[Doc]** O modelo temporal (D-05) e a consolidação da população presente (D-03) estão em aberto e precisam ser decididos antes da Fase 3.
5. **Para C2:** o lote não precisa guardar nada de mobilidade agora. Precisa preservar a identidade estável, a ligação à rede derivada e reproduzível (frentes pela linhagem das vias) e o `NetworkDelta` como contrato que o U09 também vai consumir (seção 11).

## 2. Auditoria documental

### 2.1 O que existe e o status de cada documento

| Fonte | Status | Conteúdo relevante |
|---|---|---|
| Sistema 04 | **documento mestre** (rev. 12/12/2026) **[Doc]** | princípios (§4), grafo físico × operacional (§3.1), demanda em quatro etapas (§8), níveis agregado, intermediário e individual (§16.1), contratos conceituais de estado, indicador, evento e consulta (§17.1), fases (§19), 18 questões em aberto (§21.3), 15 princípios invioláveis (§22) |
| Estudo de mobilidade e trânsito | referência **[Doc]** | gravitacional, Logit, CTM e isócronas como direções técnicas |
| Sistema 09 | **proposta** de documento mestre, Fases 3 a 5 **[Doc]** | pessoas, empresas e instituições como agentes; "não criar sistema demográfico paralelo" (§5.1); 04 ↔ 09 restrito a patrimônio e direitos de passagem (§15.4) |
| Sistema 13 | **proposta**, Fase 5+ **[Doc]** | célula territorial de agregação (§3.3); quatro níveis, com o nível 3 (agregado por célula) como **base permanente** (§5.1); domicílio ≠ família ≠ residente ≠ agente (§5.2); agente individual só quando o jogador precisa compreendê-lo (§5.3) |
| Sistemas 02 e 03 | proposta / mestre **[Doc]** | frente × acesso (02 §3.5); "perder acesso não destrói a ocupação" (03 §11) |
| Modelo de Produto | fundamental **[Doc]** | §10.2: trânsito e acessibilidade agregados **obrigatórios** no lançamento; §3.3: não é simulador de rotina individual; aprovação popular sensível à mobilidade, por bairro e grupo |
| Plano Estratégico | fundamental **[Doc]** | §5.8: trânsito agregado; Fase 3: trânsito por capacidade e acessibilidade; não-objetivos (§8) |
| Plano operacional | **[Doc]** | U09 (operação derivada da rede, Fase 3), U10 (demanda agregada, filas, transferências, demanda não atendida), U11 (integração) |
| Matriz de integração | **[Doc]** | I-040 a I-051, todos propostos: rede → 04, lotes → 04, atividades → 04, 04 → economia (tempo e custo entre zonas), 04 → impactos etc. Modelo temporal em aberto (D-05); consolidador de presença em aberto (D-03) |
| Revisão integrada dos sistemas | **[Doc]** | R-12 (prioridade **alta**): divergência entre ciclo semanal e passo de 1 minuto. Antes da Fase 3: D-02, D-03, D-04, D-05, D-07, D-09, D-11 e o ADR de evolução do save |
| ADRs 0002, 0003, 0005 e 0008 | aceitos **[Doc]** | terreno por `ITerrain`; simulação em passos fixos e independente do FPS, com frequência por sistema; validade geométrica separada da viabilidade; persistência territorial (contêiner `UWS1`) |

### 2.2 Código

| Item | Situação |
|---|---|
| Rede física (vias, junções, rotatórias, travessias), Undo/Redo, persistência UWR | **implementado** **[Código]** |
| Sentido das faixas no perfil (lado direito = `Forward`) e `speedLimitKmh` / `capacityPerLane` | **dado presente**, marcado como provisório e sem fonte **[Código]** (`packs/usa/roads.json`) |
| `SimulationClock` (1 minuto de jogo por segundo real, velocidades 0 a 3) | **parcial**: relógio do HUD; não há agendador **[Código]** |
| Grafo operacional, demanda, distribuição, modos, alocação, transporte coletivo, acessibilidade, carga | **ausente** **[Código]** |

### 2.3 Lacunas e inconsistências (registradas, não corrigidas)

1. **[Doc]** O S04 §3.2 cita classes da base anterior (`Urbanworks.Core/Network`, `Road`, `RoadNetwork`, `NetworkRules`…) que não existem na base Unity, onde há `PhysicalRoad`, `Alignment`, `Sketchbook` e `JunctionLayout`. O §20 também está datado de uma base antiga. **Recomendação:** atualizar numa revisão do S04.
2. **[Doc]** **Não há modelo de atividades nem de horários** em nenhum documento: quem define o horário de funcionamento de um estabelecimento ou de uma escola, a jornada de trabalho e a frequência de consultas médicas. É uma lacuna de propriedade de dados.
3. **[Doc]** O modelo temporal (D-05) está em aberto. Sem ele, "horário" não tem base no Core.
4. **[Doc]** A carga aparece no S04 §7.5 como modo, mas sem contrato de geração (quem produz a demanda de mercadorias).
5. **[Doc]** O transporte acessível (pessoas com deficiência) é citado como custo generalizado ("acessibilidade", §8.5), mas não como oferta nem como restrição de rede (calçadas, rampas, paradas).

## 3. Referências externas

### 3.1 Citystate Metropolis — patch 1.1

**Fonte primária:** notas oficiais no feed de notícias do Steam do jogo ([allnews, app 2828020](https://steamcommunity.com/app/2828020/allnews/)), publicadas em 11/12/2026. A cobertura de terceiros ([GameBrief](https://www.gamebrief.net/blog/citystate-metropolis-patch-1-1-road-tool-changes), [Jeu.video](https://jeu.video/article/citystate-metropolis-patch-1-1)) data o patch em 12/12 e não acrescenta nada ao texto oficial. Nenhum número de desempenho foi reproduzido.

| Item | Confirmado no 1.1? | Problema resolvido | Mecanismo provável **[Hipótese]** | Consequência | O que aprender | O que não copiar |
|---|---|---|---|---|---|---|
| Caminhões só entram no cruzamento quando há espaço de saída | **Não consta no 1.1.** O 1.2 traz algo próximo: carros mudam de faixa antes de virar e não bloqueiam a via enquanto esperam | bloqueio de cruzamento (*gridlock*) | regra de "não entrar sem saída livre" | menos travamentos em cascata | a capacidade é de **movimento** na junção, não só do trecho | o comportamento microscópico; no modelo agregado, a contrapartida é a capacidade por movimento e a propagação de filas (CTM, S04 §9.2) |
| Conversão à esquerda para entrar e sair dos lotes, em vez de dar a volta na quadra | **Sim [Externa]** | percursos artificiais e carga extra na rede | permitir movimento de acesso ao lote a partir da via | menos quilometragem e congestionamento | a **ligação lote → via** e os movimentos permitidos nessa ligação afetam o fluxo | supor que todo acesso permite todos os movimentos: depende da via (canteiro, mão única) |
| Moradores ficam mais tempo em casa e no trabalho | **Sim [Externa]** | excesso de viagens | duração das atividades maior, logo menos viagens | menos tráfego | **a demanda vem da duração das atividades**, não de uma taxa fixa por pessoa | calibrar só para desafogar o tráfego; a duração deve vir do modelo de atividades |
| Motoristas não discutem sem fim quem sai primeiro do estacionamento | **Sim [Externa]** | impasse entre agentes | regra de prioridade com desempate | fim do travamento | todo conflito precisa de **regra determinística de desempate** | — (no modelo agregado não há esse impasse) |
| Pedestres desviam de carros parados, objetos, cercas e árvores para entrar nos edifícios (só edifícios novos) | **Sim [Externa]** | trajetos atravessando objetos | caminho até a entrada considerando obstáculos | coerência visual | o **acesso de pedestre ao edifício** é parte da ligação lote → rede | a navegação visual microscópica como simulação |
| Linhas de ônibus com todas as paradas numa mesma rua de mão única são proibidas e removidas dos saves | **Sim [Externa]** | linha sem retorno possível derrubava a simulação | validação topológica da linha na criação | estabilidade | **validar a viabilidade operacional do serviço** (ciclo fechável na rede operacional) **antes** de aceitá-lo; tratar saves incompatíveis explicitamente | apagar dados do jogador em silêncio: no Urbanworks, recusa ou diagnóstico explícito (ADR 0008) |
| Interseções automáticas, pontes e túneis na altura 0, proibição de ângulos muito agudos | **Sim [Externa]** | conexões e tamanhos irreais | regras de desenho na edição | junções de tamanho realista | as regras de desenho **condicionam** o tráfego: a operação deriva da rede física | — (o Urbanworks já tem regras próprias: ADR 0005, U05) |

### 3.2 Modelagem por atividades e por agentes

**[Externa]** O MATSim, simulação de transporte por agentes de código aberto, atribui a cada agente planos diários (cadeias de atividades com pontuação) e itera execução, pontuação e replanejamento até a estabilização ([arXiv 2011.12869](https://arxiv.org/pdf/2011.12869), [arXiv 2112.12071](https://arxiv.org/pdf/2112.12071), [arXiv 2102.07505](https://arxiv.org/pdf/2102.07505)).

**Leitura para o Urbanworks [Rec.]:**
- a ideia central, de que **a demanda decorre de cadeias de atividades com horários**, é o que se quer;
- a forma, com agentes individuais e iteração até o equilíbrio, contraria o Modelo de Produto §3.3 e tem custo e não determinismo incompatíveis com a experiência de jogo;
- daí a recomendação de manter as cadeias e os horários **por segmento agregado**.

## 4. Modelo conceitual

| Conceito | Definição | Dono provável | Etiqueta |
|---|---|---|---|
| Célula territorial | partição estável do território (S13 §3.3) | Território | **[Doc]** |
| Segmento populacional | parcela da população de uma célula com perfil comum: tipo de domicílio (adulto só, casal com filhos, idoso só…), faixas etárias, necessidades (escola, saúde recorrente, mobilidade reduzida), faixa de renda, posse de veículo, condição de trabalho (horário fixo, flexível, remoto) | Demografia e economia; o S04 consome | **[Rec.]** (S13 §5.1, nível 3) |
| Atividade | tipo (trabalho, escola, saúde, compras, lazer, entrega…), local (estabelecimento ou equipamento em lote, ou célula), **janelas de horário**, duração típica e capacidade | quem opera a atividade: S01 e S09 (estabelecimentos), serviços públicos, economia | **[Rec.]**; lacuna de propriedade (§2.3, item 2) |
| Programa de atividades | para cada segmento e tipo de dia, as atividades típicas, a frequência (diária, semanal, ocasional), as janelas e os **encadeamentos** (casa → escola → trabalho → casa) com suas participações | Demografia; o S04 consome | **[Rec.]** |
| Oferta | modos e serviços: caminhada, bicicleta, automóvel, ônibus (linhas, horários e frequências), carga, serviços | S04, mais a governança (decisões) | **[Doc]** (S04 §4.2 e §7) |
| Rede operacional | movimentos permitidos, sentidos, restrições por classe, ligações lote → rede | S04 (U09), derivada da rede física | **[Doc]** (S04 §3.1) |
| Demanda | viagens por origem, destino, intervalo, propósito, segmento, **classe** (pessoas, mercadorias, serviços) e modo | S04 | **[Doc]** + **[Rec.]** |
| Resultado | tempos, custos, acessibilidade, fluxos, filas, demanda não atendida | S04 publica; os outros domínios consomem | **[Doc]** (S04 §2.2 e §17.1) |

**Famílias e indivíduos [Rec.]:**
- O domicílio entra como **dimensão do segmento**, não como entidade, até a Fase 5. Isso segue o S13 §5.2 ("na Fase 3 não é necessário criar famílias como entidades").
- A situação "adulto que leva a criança à escola" vira um **tipo de cadeia** com participação no segmento "domicílio com crianças em idade escolar e um adulto que trabalha", e não uma pessoa simulada.
- Pessoas individuais aparecem só como **detalhamento seletivo** (S13 §5.3) ou como **exemplo explicativo**: um domicílio representativo do segmento, apresentado como ilustração e não como fato do mundo (S13 §6.5, "sem passado inventado").

## 5. Modelo temporal

**[Rec.], dependente da D-05:**
- **Calendário:** tipos de dia (útil, sábado, domingo, feriado; estações do ano depois). A demanda é calculada para um **dia típico de cada tipo**.
- **Intervalos do dia:** a granularidade (por exemplo, de 15 a 60 minutos) é decisão de medição e desempenho. Os picos **emergem** da sobreposição das janelas: escola com início fixo, jornadas, horários comerciais. Não se usa multiplicador genérico de pico.
- **Janelas e flexibilidade:**
  - cada atividade tem início, fim e largura da janela (rígida ou flexível);
  - viagens com janela larga se distribuem pelo dia;
  - viagens com janela rígida concentram-se.
- **Encadeamentos:** a cadeia fixa a ordem e as restrições. Exemplo: entrega na escola até 8h, chegada ao trabalho até 9h. O horário de saída de casa é derivado delas.
- **Recorrência:** a frequência semanal ou mensal vira a participação no dia típico (uma consulta mensal é uma fração por dia útil).
- **Acessibilidade no tempo:** uma clínica próxima, mas sem ônibus no horário de atendimento, aparece como **pouco acessível**. A acessibilidade é calculada por intervalo e cruzada com a janela da atividade.
- **Relação com o relógio:**
  - o relógio de jogo (I-004) avança em passos;
  - os **perfis de demanda e fluxo do dia típico** são recalculados na cadência do sistema (ADR 0003 §1: frequência própria por sistema) ou quando a rede ou a oferta mudam;
  - a apresentação lê o perfil no horário corrente.
  
  Isso compatibiliza o passo de 1 minuto com ciclos mais longos, que é a tensão R-12, mas **depende da decisão D-05**.

## 6. Capacidade compartilhada entre pessoas e mercadorias

**[Rec.]:**
- **Uma linha de demanda, com a classe de demanda como dimensão desde o início:** pessoas, mercadorias, serviços e emergência.
- **Geração por classe:**
  - pessoas, pelos programas de atividades;
  - mercadorias, pelos estabelecimentos (insumos e entregas, em função da atividade e de janelas de recebimento);
  - serviços urbanos, pela operação dos sistemas (coleta, manutenção).
- **Conversão para uso da rede:** viagens de pessoas por modo → viagens de veículo (ocupação média) → **unidades equivalentes de veículo** por classe (automóvel, ônibus, caminhão por porte, bicicleta e pedestre em redes próprias) → carga por **trecho e movimento** e por intervalo.
- **Capacidade:**
  - por trecho (faixas e perfil);
  - **por movimento na junção** (derivada no U09);
  - restrições temporais (janelas de carga e descarga, proibição de caminhões por horário);
  - restrições por classe (altura, peso, faixa exclusiva).
- **Por que evita refazer:** a carga entra como mais uma classe, com regras de geração e restrições próprias, sobre a mesma rede operacional e a mesma alocação. O risco a evitar é uma alocação que só conheça "automóveis de passageiros".

| Representação | Uso recomendado |
|---|---|
| Fluxo agregado por trecho e intervalo | base da Fase 3 **[Doc]** (S04 §19) |
| Demanda por período | sempre, por intervalo do dia típico |
| Veículos e ocupação | conversão pessoas → veículos; frota e ocupação no transporte coletivo |
| Capacidade por trecho | sempre |
| Capacidade por movimento | a partir do U09 |
| Restrições temporais e por classe | desde o desenho do contrato, mesmo que vazias no início |

## 7. Acessibilidade e consequências sociais

**Indicadores [Rec.]** (direções técnicas, como o S04 §21.2: isócronas):

| Indicador | Pergunta respondida |
|---|---|
| Oportunidades acumuladas: empregos, escolas, saúde e comércio alcançáveis em T minutos, por modo e intervalo | quem chega, a quê, quando |
| Acessibilidade ponderada pela distância (gravitacional) | quanto de oportunidade, com perda pela distância |
| Acessibilidade na janela da atividade | a clínica abre no horário em que há transporte? |
| Custo do deslocamento em relação à faixa de renda | peso no orçamento do domicílio |
| Dependência do automóvel: oportunidades acessíveis só de carro | quem fica isolado sem carro |
| Cobertura do transporte coletivo e frequência no intervalo | onde não há serviço útil |
| Desigualdade por segmento (idoso, sem carro, mobilidade reduzida, renda baixa) e por bairro | quem tem menos oportunidade |
| Demanda não atendida (S04 §4.3) | quem desistiu, esperou ou trocou de destino |

**Proximidade × acessibilidade efetiva:** o acesso físico do lote (C2) é condição necessária, não suficiente. Um lote válido e com frente para a rua pode estar numa região de baixa acessibilidade. As duas coisas aparecem separadas para o jogador.

**Apresentação [Rec.]:**
- mapas por indicador, horário e segmento;
- a pergunta "por que este bairro tem pouco acesso à saúde de manhã?" decomposta em distância, oferta, horário e custo;
- ligação com a investigação (Plano Estratégico §5.9) e com a aprovação popular por bairro e grupo (Modelo de Produto).

## 8. Envelhecimento e evolução da sociedade

**[Rec.]:**
- O envelhecimento das pessoas é **demografia**, não Sistema 04. O S04 **consome** a composição dos segmentos.
- Quando a coorte envelhece, a participação dos segmentos muda: a aposentadoria tira a atividade "trabalho", aumenta a frequência de saúde e cresce a parcela com mobilidade reduzida. A demanda e a acessibilidade relevante mudam sozinhas.
- **Mudanças de domicílio** (filhos, saída de filhos, mudança de emprego) são transições entre segmentos, publicadas pela demografia.
- **Adaptação da oferta:** é decisão do jogador ou de agentes (linhas, paradas, serviços mais próximos). O S04 mostra o desajuste (acessibilidade por segmento caindo), mas não reage sozinho.
- **Contratos necessários:**
  - demografia → 04: composição de segmentos por célula e transições;
  - atividades → 04: localização, horários e capacidade.
- **Relação com a proposta de ADR de idade e condição:** a condição física de vias, veículos e paradas é de outro domínio e de outra fase. A ideia "a cidade envelhece junto com as pessoas" aparece no transporte pela mudança da demanda, não por desgaste.

## 9. Governança

**[Doc]** O S04 publica resultados e não altera aprovação, preços nem salários (§2.2).

**[Rec.]** As decisões de mobilidade são **atos de governança** com custo, beneficiários e prejudicados:

| Decisão | Efeito no 04 | Conflito típico | Quem calcula a reação |
|---|---|---|---|
| Criar ou alterar linha, parada ou frequência | oferta | bairros priorizados × esquecidos; custo da operação | governança e aprovação por grupo e bairro |
| Alargar via | capacidade; demolição e desapropriação | NIMBY; moradores × comerciantes | S07 (ruído, fluxo), S09 (direitos, desapropriação), S05 (obra) |
| Pedágio, tarifa, estacionamento | custo generalizado | renda × arrecadação | economia e aprovação |
| Restrição de circulação ou de horário de carga | restrições por classe e horário | comerciantes × moradores | economia, S07 |
| Prioridade de investimento | oferta futura | distribuição territorial dos recursos | orçamento, política |

- O conflito surge porque os indicadores por **grupo e bairro** mudam em direções diferentes. A política lê os ganhadores e perdedores, não um número médio.
- O NIMBY depende do S07 (impactos locais) e dos agentes do S09. O S04 fornece fluxos, ruído na fonte e acessibilidade antes e depois.

## 10. Arquitetura candidata

| Alternativa | Explicabilidade | Determinismo | Desempenho | Persistência | Undo/Redo | Realismo temporal | Aderência documental |
|---|---|---|---|---|---|---|---|
| **A.** Quatro etapas por zona, um período | alta | alta | alto | simples | trivial | **baixo** (sem horários) | alta (S04 §8) |
| **B.** Por atividades, agregada por segmento e intervalo (**recomendada**) | alta, se a cadeia causal for publicada | alta, se a ordem e o desempate forem fixos | médio: intervalos × modos × pares de origem e destino | simples (insumos persistidos, resultados derivados) | não se aplica ao tempo simulado (S02 §11.4) | **bom** | alta (níveis 3 e 2 do S13) |
| **C.** Agentes por atividades (MATSim) | média (difícil explicar o equilíbrio) | difícil | baixo | pesada | complexa | alto | **contraria** o Modelo de Produto §3.3 |
| **D.** Agentes visuais sem modelo | baixa | — | variável | — | — | ilusório | contraria o S04 §22 |

**Componentes de B [Rec.]:**
1. geração pelos programas de atividades;
2. distribuição com impedância e janelas (gravitacional, como direção do S04 §8.6);
3. escolha modal Logit com oferta compatível (S04 §8.5);
4. alocação por intervalo com retroalimentação entre fluxo e custo (BPR ou CTM, S04 §9.2);
5. transporte coletivo por frequência e capacidade de linha;
6. acessibilidade a partir das matrizes de tempo por intervalo.

**Incrementalidade:**
- uma `Change` da rede atualiza o grafo operacional só nos elementos tocados, pelo mesmo `NetworkDelta` do contrato rua → lote;
- invalida as árvores de caminho afetadas;
- recalcula os pares de origem e destino dependentes.

**Persistência:**
- persistem-se insumos: oferta, políticas e serviços;
- os resultados são recalculados (o mesmo princípio do ADR 0008);
- um cache verificável só entra se a medição exigir.

**Custo dominante [Hipótese]:** matrizes de tempo por intervalo × modo × pares de células. Exige recorte de intervalos, células e modos medido em cenas grandes. Isso se relaciona com A1 (índice espacial) e A2 (invalidação pela `Change`).

## 11. Implicações para C2

Respostas às seis perguntas:

1. **O que o lote precisa guardar para a mobilidade futura?** **Nada novo agora [Rec.].**
   - Bastam o `LotId` estável, a geometria e as frentes de referência com a via de apoio pela linhagem, como já previstos no relatório C2 e no ADR 0008.
   - Os pontos de acesso declarados (onde fica a entrada de veículos, o portão de pedestres) são decisão de implantação do Sistema 03, numa fase posterior, e não campo do `Lot` em C2.
   - **Divergência a registrar:** o Plano §4 lista `accessPoints[]` no lote.
2. **O que fica derivado?**
   - a ligação do lote à rede operacional (trecho, posição e movimentos permitidos);
   - a célula territorial do lote;
   - a conexão operacional;
   - a acessibilidade;
   - a demanda gerada pelas atividades no lote.
   
   Nada disso é gravado no lote.
3. **Como localização e acessos influenciam a demanda?** As atividades ficam nos lotes por meio de edifícios e estabelecimentos. A ligação derivada do lote à rede define de onde as viagens partem e onde chegam (o conector do modelo zonal) e com que movimentos. Um lote sem frente válida não gera nem atrai viagens por veículo até ser corrigido, mas a atividade continua existindo (S03 §11).
4. **Como mudanças na rede afetam a acessibilidade de uma região?** Pelo encadeamento: `NetworkDelta` → grafo operacional → conectores dos lotes afetados → matrizes de tempo → acessibilidade das células dependentes. É o mesmo princípio incremental do contrato rua → lote, com consumidores diferentes.
5. **Dependências entre U08 e U09:**
   - IDs de via estáveis e o mapa de linhagem (relatório C2, §5.4);
   - `NetworkDelta` como contrato publicado pela `Change`, consumido pelos lotes e pela operação;
   - índice espacial único (Sistema 02 §17);
   - a avaliação do lote como **lista de achados com origem**. A mobilidade não escreve no lote; publica os próprios resultados.
6. **O que C2 deve evitar:**
   - guardar a relação com a via só como `roadId + t` da via;
   - ligar a frente por proximidade geométrica;
   - usar booleano `temAcesso` no lugar de estados e achados;
   - guardar acessibilidade ou conexão operacional no lote;
   - supor uma única entrada por lote;
   - supor vias de mão dupla;
   - supor que o acesso é sempre a rua mais próxima.

## 12. Relação com o U09 e marcos possíveis

**[Doc]** O U09 deriva movimentos e restrições da rede física; a Fase 2 prepara os dados e a operação começa na Fase 3.

**Marcos possíveis, a decidir no futuro [Rec.]:**

| Marco | Conteúdo | Pré-requisito | Esforço preliminar (h) |
|---|---|---|---|
| U09.0 | decisões: D-05 (tempo), D-03 (presença), modelo de atividades e propriedade dos horários, classes de demanda, conjunto de indicadores | aprovação documental | 30–50 |
| U09.1 | grafo operacional derivado (sentidos, movimentos, restrições), incremental pelo `NetworkDelta`, equivalência com a reconstrução integral | U08.4 (`NetworkDelta`) | 60–100 |
| U09.2 | conectores lote → rede operacional (pedestre e veículo) | U09.1, U08 | 25–40 |
| U09.3 | matrizes de tempo e **acessibilidade estática** (sem demanda), já útil ao jogador | U09.1, U09.2 | 50–80 |
| U10.x | demanda por atividades, distribuição, modos, alocação por intervalo, demanda não atendida | U09.3, demografia e atividades | 150–250 |
| U10.y | transporte coletivo mínimo (linhas, frequência, capacidade, validação topológica) | U10.x | 60–100 |
| U10.z | carga como classe de demanda | U10.x, economia | 50–90 |

**Dependências das séries A/B/B′** (sem presumir resultados):
- custo das consultas espaciais e do índice (A1);
- invalidação pela `Change` (A2);
- custo por quadro da prévia (A3): a prévia de mudanças operacionais **não** deve recalcular demanda a cada quadro, só ao confirmar;
- escalabilidade da rede.

## 13. Decisões necessárias

| # | Decisão | Alternativas | Recomendação | Tipo |
|---|---|---|---|---|
| M1 | Resolução padrão da demanda | A, B, C (§10) | **B**, agregado por segmento e intervalo, com detalhamento seletivo na Fase 5 | **[Decisão]** de produto e arquitetura |
| M2 | Modelo temporal (D-05) | ciclo semanal; passo de 1 minuto; dia típico por tipo de dia + intervalos, recalculado na cadência | **dia típico por tipo de dia e intervalos**, desacoplado do passo do relógio | **[Decisão]** antes da Fase 3 |
| M3 | Classe de demanda desde o início | só pessoas; pessoas + mercadorias + serviços | **dimensão desde o contrato**; implementar pessoas primeiro | **[Decisão]** |
| M4 | Dono dos horários e das janelas de atividade | S01, S09, economia, serviços públicos, domínio novo de atividades | registrar a lacuna; decidir na consolidação da matriz | **[Decisão]** |
| M5 | Domicílio como entidade antes da Fase 5 | sim; não (dimensão do segmento) | **não** (S13 §5.2) | **[Decisão]**, alinhada ao S13 |
| M6 | Indicadores de acessibilidade obrigatórios no EA | conjunto mínimo × amplo | mínimo: oportunidades acumuladas por modo e horário, custo/renda, dependência do automóvel, demanda não atendida | **[Decisão]** de produto |
| M7 | Transporte coletivo no EA | nenhum; linhas por frequência; horários detalhados | **linhas por frequência e capacidade**, com validação topológica | **[Decisão]** (S04 §21.3, questão 4) |
| M8 | Persistência do estado da mobilidade | persistir resultados; persistir insumos e recalcular | **insumos**, coerente com o ADR 0008; ADR próprio na Fase 3 | **[Decisão]** futura |
| M9 | Revisão do S04 §3.2 e §20 | — | atualizar para a base Unity | **[Rec.]** documental |
| M10 | `accessPoints[]` do Plano §4 | manter no `Lot`; mover para o Sistema 03 | **mover para o Sistema 03** (implantação), fora de C2 | **[Decisão]** documental |

## 14. Riscos e perguntas em aberto

- **Calibração sem dados:** os parâmetros dos programas, da distribuição e do Logit precisam ser identificados como de jogo, não como fatos (S04 §21.3, questões 3 e 18).
- **Equilíbrio e determinismo:** a retroalimentação entre fluxo e custo pode oscilar. São necessários um número fixo de iterações, a ordem fixa e o desempate (questão 2).
- **Custo das matrizes** por intervalo × modo: recortar e medir (questão 17).
- **Explicabilidade do agregado:** cada indicador precisa da sua decomposição causal publicada, ou o jogador não entende.
- **Coerência visual:** os veículos visíveis amostrados precisam bater com os fluxos agregados (ADR 0003: a apresentação não altera a simulação).
- **Expectativa do jogador** por "vidas" individuais, diante do agregado: mitigar com exemplos explicativos por segmento.
- **Viagens que saem da cidade** (S04 §4.5): conexões externas genéricas no EA.
- **Expansão de escopo:** mobilidade é um domínio grande; os marcos precisam ser pequenos e verificáveis.

## 15. Estimativa preliminar

| Etapa | Esforço (h) | Natureza |
|---|---|---|
| Pesquisa e arquitetura restantes (propostas de ADR para tempo, demanda por atividades e acessibilidade; revisão do S04; contrato de atividades) | 40–70 | documental |
| U09.0–U09.3 (decisões, grafo operacional, conectores, acessibilidade estática) | 165–270 | implementação futura |
| U10 (demanda, coletivo mínimo, carga) | 260–440 | implementação futura |

**Observações:**
- São ordens de grandeza, sem medição; dependem das decisões M1 a M8 e dos resultados das séries.
- Nenhum marco é autorizado por este relatório.

## Fontes externas

- Citystate Metropolis, notas oficiais do patch 1.1 (feed do Steam): https://steamcommunity.com/app/2828020/allnews/
- Cobertura de terceiros: https://www.gamebrief.net/blog/citystate-metropolis-patch-1-1-road-tool-changes · https://jeu.video/article/citystate-metropolis-patch-1-1
- MATSim (descrição em artigos): https://arxiv.org/pdf/2011.12869 · https://arxiv.org/pdf/2112.12071 · https://arxiv.org/pdf/2102.07505 (a documentação oficial em matsim.org não foi lida nesta investigação)
