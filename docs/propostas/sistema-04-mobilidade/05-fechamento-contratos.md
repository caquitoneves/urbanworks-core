# Sistema 04 · Rodada curta de fechamento de contratos

> **Situação:** propostas e recomendações (16/12/2026). Não altera ADRs, não implementa e não reabre o 03, o 04 nem o Anexo A.
>
> Registra as **decisões formais do responsável** (§1) e fecha, como proposta, os contratos pedidos:
> - temporal (§2);
> - semântica do ADR 0002 (§3);
> - persistência (§4);
> - ciclo de vida (§5).
>
> **Documentos associados:**
> - errata do 03: [03-errata-cotas.md](03-errata-cotas.md);
> - plano de Git: [05-anexo-b-plano-integracao-git.md](05-anexo-b-plano-integracao-git.md).
>
> **Marcadores:** [Fato] · [Interp.] · [Rec.] · [Decisão do responsável] · [Pend.] · **[INCOMPATIBILIDADE]** (registrada e não resolvida, conforme a regra de execução)

## 0. Incompatibilidade encontrada (parada neste ponto)

| Decisão | Fato documental | Tensão |
|---|---|---|
| 2.1: "ADR próprio de persistência de **mobilidade**" | matriz de propriedade, linha 50 (**Aprovado**): "Rede viária, interseção e infraestrutura física" → dono **Engenharia viária / Core viário**; S04 §2.2 e §3: "pontes, túneis e acessos como estruturas" e "calçadas físicas" são da Engenharia Viária; Engenharia Viária, linha 38: ferrovia e terminais "usam os contratos comuns de ligação" | quase todas as seções candidatas (`STRC`, `RAIL`, `PEDX` e a parte física de `STOP`) têm dono **físico**, não o S04. Um ADR "de mobilidade" fixaria formato de dados cujo dono não é a mobilidade |

**Alternativas** (não escolhidas):
- **(a)** um único ADR "`UWS1` versão 2: infraestrutura física adicional e oferta de mobilidade", com cada seção atribuída ao seu dono;
- **(b)** dois ADRs: infraestrutura física adicional (Core viário) e oferta de mobilidade (S04), ambos introduzindo seções na mesma versão 2 do contêiner;
- **(c)** manter o "ADR de persistência de mobilidade", declarando nele que a propriedade das seções físicas é do Core viário.

**Decisão do responsável [Pend.].** A §4 segue com a divisão por dono, válida para as três alternativas, **sem escolher o enquadramento do ADR**.

## 1. Decisões formais registradas nesta rodada

| # | Decisão | Fonte |
|---|---|---|
| 2.1 | ADR próprio de persistência, sem emenda ao ADR 0008. Nome: **`UWS1` versão 2** (assinatura `UWS1`, versão = 2). "UWS2" **não é nome válido** | [Decisão do responsável] |
| 2.2 | Trem urbano **fora** do EA; a arquitetura fica aberta sobre o núcleo ferroviário | [Decisão do responsável] |
| 2.3 | Pelo menos **um perfil sem degraus** no EA | [Decisão do responsável] |
| 2.4 | Registrar "geometricamente precisa, visualmente imperfeita, historicamente viva" em `docs/produto/visao-do-jogo.md`, com referência no Modelo de Produto; a aparência lê a condição física. **A gravação espera a integração Git** | [Decisão do responsável] |
| 2.5 | A divergência de fases S06 × S01 × S04 é legítima; o fundamento comum serve às três | [Decisão do responsável] |
| 2.6 | Opção B como direção preferencial de investigação; modelo, horas e escopo não aprovados | [Decisão do responsável] |
| 2.7 | O 04 é instrumento de decisão e referência da matriz de dependências | [Decisão do responsável] |

**Nota de terminologia:** o 03 (§8.3, §12.2, §15, §17) usa "contêiner v2". O 04 (§1, item 4; §6.2, D1) cita "UWS2" como apelido. Pela decisão 2.1, **leia-se `UWS1` versão 2** em todas essas ocorrências. Os documentos não foram editados.

**Consequência da decisão 2.3 [Interp.]:** a estação de metrô e a estação de BRT precisam de **pelo menos um acesso sem degraus** (rampa ou elevador) nos modelos de estação. Sem isso, a acessibilidade desse perfil mostraria a estação como inacessível. Isso é correto como resultado, mas, se acontecesse em todas as estações, seria um defeito de escopo.

## 2. Contrato temporal (D-05): fechamento sem resolver D-05

### 2.1 Calendário (T3)

- Tipos de dia: **útil, sábado, domingo, feriado**.
- **[Rec.]** O calendário guarda a **data real** de jogo (T1) e **classifica** cada data num tipo de dia. Feriados vêm do pacote regional.
- **Eventos e sazonalidade continuam representáveis:**
  - **evento:** sobreposição datada que altera demanda ou oferta num intervalo;
  - **sazonalidade:** variante do tipo de dia (por exemplo, "útil · férias escolares").
- **O dia típico é base de cálculo, não simplificação irreversível:** como a data real é preservada, um dia que não se encaixa no típico pode ser calculado como caso próprio quando o modelo o suportar.
- **Regra:** nenhum dado persistido assume que só existem quatro tipos de dia. A lista é vocabulário extensível.

### 2.2 Três conceitos que não podem ser confundidos

| Conceito | O que é | Unidade | Dono |
|---|---|---|---|
| **Período** (T4) | intervalo nomeado do dia, por tipo de dia (pico manhã, entrepico…) | horário de início e fim | Core (vocabulário); valores pelo pacote ou pela configuração |
| **Frequência de serviço** | quantos veículos passam por período numa linha (a oferta) | veículos/h (e passageiros/h = capacidade × veículos/h) | **S04** (oferta, decisão de política do jogador) |
| **Cadência de simulação** (T5) | de quanto em quanto tempo de jogo um sistema recalcula | múltiplo do passo (ADR 0003 §1) | agendador (Core) |

**Exemplo:**
- uma linha tem **frequência** de 12 veículos/h no **período** "pico manhã" dos dias **úteis**;
- o S04 recalcula a acessibilidade com **cadência** própria, ou quando a rede ou a oferta muda;
- mudar a cadência não muda a oferta; mudar a frequência não muda quando o S04 recalcula.

**Demanda e oferta usam o mesmo vocabulário de períodos (T4).** Por isso T4 é do Core, e não do S04.

### 2.3 Limites de D-05

| Avança com o contrato mínimo T1–T5 | Precisa da decisão formal completa de D-05 |
|---|---|
| U09.1, U09.2, U09.3 estático; rede de pedestres; paradas e estações; validação de linhas | granularidade dos períodos (quantos, quais) |
| padrão de serviço com conjunto de períodos de tamanho 1 ("típico") | demanda por período (U10); espera e transferência por período |
| esquema de persistência que referencia um conjunto de períodos | horários de atividades (M4); presença por intervalo (D-03) |
| cadência declarada por sistema | cadência real de desgaste e orçamento (opção B); prazos (05, 09) |

A **formalização** do U09 continua dependendo de D-05 por governança (revisão integrada, item 6). Essa é a limitação já registrada no 04 §4.3.

## 3. Semântica para a revisão do ADR 0002: fechamento (proposta, sem alterar o ADR)

### 3.1 Respostas propostas às quatro perguntas do 04 §5.4

| Pergunta | Proposta [Rec.] | Justificativa |
|---|---|---|
| 1. O greide padrão na criação segue o terreno ou começa em 0? | **Segue o terreno nas pontas**: alturas inicial e final = terreno nas pontas; rampas = declividade do terreno nas pontas. Se uma ponta se conecta a um nó existente, **vale a cota do nó**. Depois de criado, o greide é dado do elemento | o `VerticalProfile` é uma Hermite cúbica de quatro parâmetros (alturas e rampas nas pontas) **[Fato]**: não acompanha relevo arbitrário no interior; a diferença vira corte ou aterro **derivado**, validado. Com `FlatTerrain(0)`, o resultado é 0, idêntico ao atual. Começar em 0 sobre relevo enterraria ou suspenderia vias |
| 2. "Em nível" tem tolerância fixa ou por tipo de elemento? | **Por tipo de elemento**, com o valor no pacote regional ou nas regras de engenharia, e não constante do Core | via, trilho e caminho pedonal aceitam corte e aterro diferentes; o Core define o **conceito** e a classificação; o número é parâmetro identificado (provisório até ter fonte) |
| 3. Rotatórias fora do nível do terreno ficam fora do escopo do EA? | **Sim, fora do EA**: rotatória só "em nível" relativa ao terreno | o código já as limita à cota 0 (`Sketchbook.cs:133`, `Roundabout.cs:96`) **[Fato]**; a revisão troca "cota 0" por "em nível com o terreno", que é equivalente com `FlatTerrain(0)` |
| 4. "Nível de trabalho" pertence ao ADR ou à especificação de interface? | **Especificação de interface.** O ADR só fixa a regra semântica (conexão exige cota de projeto coincidente) | é como o jogador escolhe a cota ao encaixar e guiar (`RoadConnections.cs:22,44`; `AlignmentGuides.cs:63`); não é regra de domínio |

### 3.2 Conexão topológica × transição geométrica vertical

| Conceito | Definição | Onde vive | Exemplo |
|---|---|---|---|
| **Conexão topológica** | evento **num ponto**: elementos que se encontram em planta **e** na mesma cota de projeto formam uma junção (nó compartilhado) | topologia da rede (`Sketchbook`, identidade 3D já existente **[Fato]**) | cruzamento em T no nível do terreno |
| **Transição geométrica vertical** | variação de cota **ao longo do eixo**: rampa, curva vertical (concordância) | greide do elemento (`VerticalProfile`); continuidade entre elementos consecutivos num nó (mesma cota e, se exigido, mesma rampa) | rampa de acesso a um viaduto; descida para um portal de túnel |
| **Desnível sem conexão** | cruzamento em planta com cotas diferentes | **nenhuma** conexão; exige estrutura e altura livre | viaduto sobre avenida (hoje recusado por falta de estrutura, `RoadConnections.cs:86` **[Fato]**) |

**Regras:**
- **Uma transição vertical não cria conexão.** Uma rampa que sobe até um viaduto conecta-se a ele **na ponta**, onde as cotas coincidem, não ao longo do caminho.
- **A continuidade de rampa num nó é validação de engenharia, não topologia.** Dois elementos com a mesma cota no nó estão conectados mesmo com rampas diferentes; a validação pode recusar a quebra de rampa acima do limite.

### 3.3 Redação proposta para o ADR 0002 §1 (texto candidato; o ADR não foi alterado)

> **Terreno natural, greide de projeto e conexão.**
> 1. O terreno natural é dado do mundo, consultado por `ITerrain.HeightAt` e persistido com o save. Só operações de terreno o alteram.
> 2. Cada elemento linear (via, trilho, caminho) tem um **greide de projeto** persistido com o elemento. O terreno **sugere** o greide na criação (alturas e rampas nas pontas) e **valida** o resultado (corte, aterro, cobertura, altura livre), mas nunca o recalcula.
> 3. A **relação vertical** (em nível, elevado, subterrâneo) é derivada da comparação entre greide e terreno, com tolerância por tipo de elemento definida fora do Core.
> 4. Uma **conexão** existe só onde elementos coincidem em planta e em cota de projeto. Uma **transição vertical** ao longo do eixo não cria conexão. Um cruzamento em planta com cotas diferentes exige estrutura e altura livre e não conecta.
> 5. Com terreno plano em zero, o comportamento é idêntico ao anterior a esta revisão.

**Pendências da redação:**
- a nota correspondente no Plano Estratégico §4 (Rua: "calculado a partir do terreno");
- a referência ao texto antigo do ADR 0002, que ainda cita Godot e `CitySave` (atualização 0006).

## 4. Persistência: refinamento (sem criar o ADR)

### 4.1 Nomenclatura

`UWS1` versão 2 [Decisão do responsável]: assinatura `UWS1`, campo de versão do contêiner = 2 (ADR 0008 §1). O termo "UWS2" não é usado.

### 4.2 Fronteira `STRC` / `PEDX` / `STOP` por dono do dado

| Seção candidata | Conteúdo | Dono do dado | Base |
|---|---|---|---|
| `STRC` | pontes, viadutos, túneis e portais (rodoviários e ferroviários) e a relação "carrega" | **infraestrutura física** (Engenharia Viária / Core viário) | matriz, linha 50; S04 §3 **[Fato]** |
| `RAIL` | trechos, nós, AMVs com movimentos permitidos, greide, embutimento numa via | **infraestrutura física** (proposta: a dona dos trilhos não está registrada) | Engenharia Viária, linha 38 **[Fato]**; **[Pend.]** registrar o dono |
| `PEDX` | caminhos fora da via, travessias no meio da quadra, passarelas, circulação vertical (geometria e atributos físicos, como degrau, rampa e elevador) | **infraestrutura física** | S04 §3 ("calçadas … físicas") **[Fato]** |
| `STOP` (física) | plataformas, caixa da estação, acessos físicos e suas ligações pedonais | **infraestrutura física** (estrutura) | por analogia ao `STRC` **[Interp.]** |
| `SERV` | **pontos de serviço** (que plataforma atende que linhas, com nome e identificação), linhas, itinerários, padrões de serviço (referência a um conjunto de períodos), estado da linha | **S04** (oferta) | S04 §2.1 **[Fato]** |

**[Rec.] Divisão de `STOP`:** a parte física fica com a infraestrutura física, e o **ponto de serviço** passa para `SERV`, referenciando a plataforma pelo ID. Assim, só `SERV` pertence ao S04.

**Enquadramento do ADR:** fica na **incompatibilidade da §0**.

### 4.3 Obrigatórias × opcionais

**Confirmada a recomendação do 04:** todas obrigatórias na versão 2, gravadas vazias quando não há conteúdo, com os contadores sempre presentes. Fundamentos:
- coerência com o ADR 0008 ("ausência" só existe em arquivos antigos);
- validação simples;
- nenhuma decisão sobre "ignorável".

### 4.4 Mantidos do 04 (§6.2)

- IDs monotônicos por seção, nunca reutilizados.
- Referências por ID com linhagem.
- Referência quebrada = recusa do arquivo.
- Linha semanticamente inválida abre suspensa com diagnóstico.
- Ordem canônica e serialização determinística por ID crescente.
- Integridade e gravação atômica do ADR 0008.

### 4.5 Compatibilidade

| Arquivo | Abertura | Ao salvar |
|---|---|---|
| UWR1–UWR6 | regras do ADR 0008 + seções novas vazias | `UWS1` versão 2 |
| `UWS1` versão 1 | rede, terreno e lotes + seções novas vazias | `UWS1` versão 2 |
| `UWS1` versão 2 | completo | idempotente |
| versão do contêiner maior que a suportada | **recusa** com mensagem | — |

`NETW`, `TERR` e `LOTS` mantêm **equivalência semântica** depois da migração.

## 5. Ciclo de vida: as quatro responsabilidades

| Responsabilidade | Pergunta | Sistema proposto |
|---|---|---|
| Propriedade | Quem é dono do estado físico persistido? | **Engenharia Viária / Core viário** (matriz, linha 50) |
| Evolução | Quem calcula degradação e recuperação? | **alternativas abaixo** [Pend.] |
| Operação | Quem traduz a condição em velocidade, capacidade, confiabilidade e interdição? | **S04** (S04 §2.1) |
| Intervenção | Quem financia e executa? | **Fiscal** (custo; matriz, linha 96) + **S05** (obra; matriz, linha 122) |

### 5.1 Quem executa a evolução

| Alternativa | Como funciona | Custo e implicação de fase | Implicação documental |
|---|---|---|---|
| **(a)** Agendador executa em nome da Engenharia Viária | um **processo de simulação da infraestrutura física** registrado no agendador (Fase 3) aplica as regras de desgaste por tipo de ativo (do pacote ou das regras de engenharia) e escreve a condição, que continua sendo dado do Core viário | depende do agendador do Marco 2; custo dentro da opção B; mesma fase do S06 | a Engenharia Viária ("disciplina transversal, não 14º sistema") ganha um processo simulado; o documento precisa registrar isso sem torná-la um sistema |
| **(b)** S06 estendido | o S06, que já envelhece suas redes na Fase 3, passa a executar a evolução dos ativos de transporte | reaproveita o modelo do S06 (preventiva × corretiva, §6.3); mesma fase | **conflito de escritor único**: o S06 escreveria dados cujo dono é o Core viário, ou a condição passaria a ser do S06 com a geometria no Core viário (dado dividido); exige rever o S04 §2.2 e o S06 §1 |
| **(c)** Mecanismo comum de ciclo de vida no Core, **sem dados próprios** | um mecanismo (agendamento das avaliações, vocabulário de condição e intervenção, regras declarativas por tipo) usado por **cada dono**: Core viário (vias, estruturas, trilhos), S06 (redes) e S01 (edifícios, Fase 5). Cada dono continua sendo o único escritor da sua condição | custo inicial maior (desenhar o mecanismo para três consumidores); serve às três fases (decisão 2.5); evita a classe universal "Asset" (o mecanismo não guarda ativos) | registrar o mecanismo no ADR de idade e condição; o S01 e o S06 adotam quando chegarem às suas fases |

**[Rec.] (c), implementando primeiro só o consumidor Core viário** (que, na prática, é a alternativa (a) com o mecanismo nomeado e reutilizável).
- Fundamento: é a única que respeita ao mesmo tempo o escritor único (matriz), a decisão 2.5 (fundamento comum para três fases) e a vedação à classe universal.
- **[Pend.]** A escolha é do responsável.
- **[Hip.]** Custo: o mecanismo (c) acrescenta cerca de 30–60 h de desenho e documentação às +120–240 h da opção B, sem medição.

### 5.2 Trilhos, estações e frota

| Ativo | Proposta [Rec.] | Situação |
|---|---|---|
| Trilhos e AMVs | infraestrutura física (Engenharia Viária / Core viário), pela linha 38 da Engenharia Viária | **[Pend.]** registrar na matriz de propriedade |
| Estações e paradas (estrutura física) | infraestrutura física; o ponto de serviço é do S04 (§4.2) | **[Pend.]** registrar na matriz |
| Frota e veículos | **no EA, a frota é implícita** (frota = frequência × tempo de ciclo; relatório 02 §10). A confiabilidade do veículo entra como **parâmetro de confiabilidade do serviço** na oferta (S04). O veículo como ativo com condição própria é do **operador**, cujo dono depende do S06 §3.2 (governança × prestação) | **[Pend.] explícita**: veículos como ativos ficam fora do EA, salvo decisão em contrário |

## 6. O que não foi alterado

- Código de produção.
- ADR 0002, ADR 0008 e ADR 0009.
- C2, U07, U09 e U10.
- Modelo de Produto, Plano Estratégico e `visao-do-jogo.md`.
- Consolidação (revisão 3), relatório 03, Anexo A e 04.
- Documentos oficiais dos sistemas.

Também não houve commits, push, merge, builds, testes, benchmarks nem Unity.

## 7. Fontes

- `docs/referencias/matriz-de-propriedade-de-dados.md` (linhas 50, 96, 122)
- `docs/sistemas/04-mobilidade-e-transporte.md` §2.1, §2.2, §3
- `docs/03-engenharia-viaria.md` (linha 38)
- `docs/sistemas/06-infraestrutura-e-servicos-urbanos.md` §1, §3.2, §6.3
- `docs/decisoes/0002`, `0003` §1, `0008` §1, §3, §9, §10
- `docs/referencias/revisao-integrada-dos-sistemas.md` (D-05, item 6)
- **Código:** `Domain/VerticalProfile.cs` (Hermite cúbica, quatro parâmetros); `Application/Sketchbook.cs:97,133,138`; `Application/RoadConnections.cs:22,44,86`; `Application/AlignmentGuides.cs:63`; `Domain/Roundabout.cs:96`
- Propostas 02, 03, Anexo A e 04 desta pasta
