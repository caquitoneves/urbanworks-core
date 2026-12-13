# Urbanworks — Sistema 01: Ciclo de Vida das Construções

> **Base Unity.** Este documento define o domínio e mantém seu status de aprovação. Consulte o [plano operacional](../plano-operacional-de-desenvolvimento.md) para verificar o que existe em código. Nomes de tipos e operações aqui descrevem o modelo pretendido.

**Status** — Documento mestre de produto e arquitetura do domínio.

**Fase principal** — 2, com evolução nas Fases 3, 3.5+ e 5.

**Prioridade** — Alta no [catálogo dos sistemas](00-visao-geral.md).

O [ciclo de vida da construção](../especificacoes/ciclo-de-vida-da-construcao.md) detalha o comportamento do editor. A [reconfiguração fundiária](../especificacoes/reconfiguracao-fundiaria.md) trata das intervenções nas parcelas. As capacidades futuras seguem as fases do [Plano Estratégico](../00-plano-estrategico.md). As questões da seção 12 permanecem abertas.

---

## 1. Objetivo e responsabilidade

O Sistema 01 é responsável pelo ciclo de vida físico das construções existentes no território.

Uma construção não é apenas uma malha 3D colocada sobre um lote. É uma entidade urbana que pode ser criada, utilizada, modificada, ampliada, deteriorada, reformada, interditada e demolida.

O sistema deve representar a transformação física das edificações ao longo do tempo, mantendo identidade, consistência espacial e integridade histórica.

**Princípio central: uma construção nasce, existe, pode mudar e eventualmente deixa de existir.**

O Sistema 01 não deve assumir as responsabilidades administrativas, fundiárias, econômicas ou sociais dos outros sistemas.

## 2. Conceitos fundamentais

| Conceito | Responsabilidade |
|---|---|
| Lote | Unidade espacial de implantação (`Lot` no Core). A correspondência com a parcela cadastral está em estudo no Sistema 02. |
| Construção | Entidade física independente, identificada por `BuildingId`. |
| Footprint | Projeção geométrica da construção no terreno. |
| Unidade | Subdivisão interna da construção, como apartamento, sala ou loja. |
| Arquétipo | Modelo funcional e construtivo utilizado para gerar uma edificação. |
| Ocupação | Uso efetivo das unidades por atividades, estabelecimentos ou famílias. |
| Reforma | Intervenção que modifica uma construção existente preservando sua identidade física. |
| Ampliação | Aumento ou alteração da capacidade ou dimensão física de uma construção. |
| Demolição | Encerramento da existência física da construção. |
| Reconstrução | Criação de uma nova construção após a demolição da anterior. |

### 2.1 Independência entre lote e construção

O lote e a construção possuem identidades e ciclos de vida diferentes.

- Um lote pode existir sem construção.
- Uma construção deve estar associada a um lote válido.
- Um lote pode receber construções diferentes ao longo de sua história.
- A demolição de uma construção não remove automaticamente o lote.
- A alteração geométrica ou fundiária de um lote não pode deslocar silenciosamente uma construção existente.

A construção não deve ser tratada como parte móvel da geometria do lote.

### 2.2 Identidade da construção

Toda construção possui um identificador estável.

O `BuildingId` identifica uma existência física específica, e não simplesmente um endereço, lote ou arquétipo.

A identidade segue a continuidade física da edificação.

- Reformar preserva o `BuildingId`. Intervenções limitadas a ambientes internos, fachadas e instalações mantêm o footprint.
- Ampliar preserva o `BuildingId`, inclusive quando o footprint muda.
- Alterar o uso não cria automaticamente uma nova construção.
- Demolir encerra a existência daquela entidade.
- Reconstruir cria um novo `BuildingId`.

Uma construção nova no mesmo lote não é a continuação automática da construção anterior.

## 3. Ciclo de vida físico

O ciclo de vida deve contemplar, conceitualmente, as seguintes etapas:

1. **Inexistente:** não há construção no lote.
2. **Construção criada:** uma nova entidade física foi estabelecida.
3. **Existente:** a construção permanece no território.
4. **Em uso ou disponível:** suas unidades podem estar ocupadas ou vazias.
5. **Em transformação:** passa por reforma, ampliação ou outra intervenção física.
6. **Deteriorada:** apresenta desgaste ou perda de desempenho, quando essa simulação estiver disponível.
7. **Interditada ou inutilizável:** sua utilização pode estar limitada por condições físicas ou riscos.
8. **Demolida:** sua existência física foi encerrada.

Essa lista representa estados conceituais. Não determina, por si só, uma enumeração ou máquina de estados definitiva.

Uma construção pode permanecer existente durante muito tempo sem passar por todos esses estados. Também pode sofrer intervenções diferentes ao longo de sua existência.

### 3.1 Criação

A criação estabelece uma nova entidade de construção.

A operação deve considerar:

- Lote de implantação.
- Arquétipo ou modelo de construção.
- Footprint válido.
- Regras de implantação aplicáveis.
- Parâmetros construtivos disponíveis.
- Unidades internas, quando aplicáveis.
- Estacionamentos e relações espaciais pertinentes.

A criação deve produzir uma identidade própria e estabelecer os vínculos necessários com o lote e as demais entidades.

A geração visual não é a fonte da verdade: a construção deve existir no modelo de dados do Core independentemente da apresentação na Unity.

#### Implantação em terrenos inclinados

Na Fase 2, o [ADR 0002](../decisoes/0002-terreno-real.md) prevê relevo procedural de teste e embasamento em ladeira. A projeção em planta delimita a edificação. Os pontos do terreno ao longo desse contorno podem ter cotas diferentes.

Na Fase 3.5+, a implantação deverá considerar a declividade, as restrições construtivas da encosta e as cotas de apoio ao longo do footprint. O projeto deverá relacionar o terreno natural ao terreno modificado por corte, aterro e outras movimentações de terra. Entre as soluções a avaliar estão fundações com sapatas ou estacas e obras de contenção. A representação deverá admitir apoios em níveis distintos, sem impor um único plano horizontal à base inteira.

### 3.2 Existência e permanência

Enquanto existir, a construção deve conservar sua identidade e seus vínculos.

O sistema deverá permitir que outros domínios consultem informações como:

- Identificação.
- Lote associado.
- Footprint.
- Arquétipo.
- Altura e pavimentos.
- Unidades.
- Condição física, quando simulada.
- Intervenções realizadas.
- Situação de existência.

A lista definitiva de campos pertence ao modelo de dados e deve ser compatibilizada com o Plano Estratégico.

### 3.3 Reforma

Uma reforma mantém o `BuildingId` da construção existente. Se a intervenção se restringir ao interior, à fachada ou às instalações, o footprint permanece inalterado.

Ela pode envolver, conforme as regras futuras:

- Alterações internas.
- Substituição de componentes.
- Atualização de instalações.
- Modernização.
- Adequação a novas exigências.
- Recuperação de condições físicas.
- Alterações de fachada.

A reforma não deve ser confundida com demolição e reconstrução.

O sistema deverá distinguir intervenções que preservam a identidade física da construção de intervenções que efetivamente criam uma nova entidade.

Os limites entre reforma, reconstrução parcial e reconstrução integral ainda precisam de definição.

### 3.4 Ampliação

A ampliação preserva o `BuildingId` porque a edificação original continua existindo. O [Sistema 05](05-obras-e-licenciamento.md) vincula a obra a essa identidade. O Sistema 01 atualiza os atributos físicos resultantes, inclusive as unidades afetadas. Se a edificação for demolida e substituída, aplica-se a regra de reconstrução da seção 3.7.

Pode envolver:

- Aumento de área construída.
- Acréscimo de pavimentos.
- Expansão horizontal.
- Incorporação de áreas internas.
- Modificação de partes do footprint.

Toda ampliação deve respeitar as regras de implantação, zoneamento, recuos, altura e demais restrições aplicáveis.

Por exemplo, acrescentar uma ala ao edifício mantém seu ID. Construir outro edifício independente no mesmo lote cria um ID próprio. Alterar o footprint dentro do lote não altera, por si só, os limites da parcela.

### 3.5 Deterioração e envelhecimento

A construção poderá sofrer alterações de condição física ao longo do tempo.

Possíveis fatores:

- Idade.
- Materiais.
- Padrão construtivo.
- Manutenção.
- Condições ambientais.
- Exposição a riscos.
- Intensidade de uso.
- Danos anteriores.

O envelhecimento não deve ser representado apenas como um contador de idade.

A idade cronológica e a condição física são informações diferentes: uma construção antiga pode estar bem conservada, enquanto uma construção recente pode apresentar problemas.

A modelagem de deterioração, manutenção, depreciação e recuperação deverá ser aprofundada antes da implementação correspondente.

### 3.6 Demolição

A demolição encerra a existência física da construção.

Regras fundamentais:

- Demolir uma construção não remove automaticamente o lote.
- A construção demolida não continua ocupando o espaço como entidade ativa.
- A demolição não deve apagar registros históricos.
- Construções ocupadas não poderão ser demolidas sem considerar as consequências da ocupação nas fases correspondentes.
- Custos e consequências econômicas serão introduzidos conforme o planejamento de simulação.
- A demolição deve ser distinguida de uma simples remoção visual.

A demolição pode ter diferentes origens, como decisão voluntária, intervenção administrativa, risco ou necessidade de transformação territorial.

O Sistema 01 representa o resultado físico. A autorização e o processo administrativo pertencem aos sistemas responsáveis por essas decisões.

### 3.7 Reconstrução

Reconstruir significa criar uma nova construção depois que a anterior deixou de existir.

A nova construção:

- Recebe um novo `BuildingId`.
- Possui novo footprint.
- Pode utilizar o mesmo arquétipo ou outro.
- Recebe novas unidades.
- Não herda automaticamente a ocupação anterior.
- Não apaga a existência da construção demolida.

A reconstrução deve ser tratada como criação de uma nova entidade, e não como ressurreição da anterior.

## 4. Deslocamento e reconfiguração de lotes construídos

### 4.1 Deslocamento no Editor de precisão

Esta regra já está aprovada e deve ser preservada.

**Mover um lote construído exige demolir a construção existente.**

O sistema não tenta transportar a construção junto com o lote, mesmo que o footprint antigo caiba geometricamente na nova posição.

Comportamento:

1. O jogador tenta mover um lote construído.
2. O sistema identifica as construções afetadas.
3. A interface apresenta aviso e confirmação explícita.
4. Se o jogador cancelar, nada muda.
5. Se confirmar, a operação valida a nova posição.
6. A construção é demolida e o lote é movido como uma operação atômica.
7. Se a validação falhar, nenhuma alteração é aplicada.
8. Desfazer restaura o lote e as construções originais com os mesmos IDs e dados.

O desfazer representa reversão técnica da operação, não reconstrução dentro do mundo simulado.

A reconstrução posterior é uma nova operação e gera uma nova entidade.

A edição de um vértice ou de uma aresta no Editor de precisão conserva o critério específico da [reconfiguração fundiária, seção 16](../especificacoes/reconfiguracao-fundiaria.md). O editor exige confirmação de demolição quando muda a área edificável. Essa tolerância de edição não se aplica às operações da seção 4.2.

### 4.2 Desmembramento, remembramento e reparcelamento

> **Decisão D-01 (aprovada em 12/12/2026, revisão integrada).** Em operações fundiárias, vale a **preservação condicionada à compatibilidade**. A regra anterior deste sistema, que exigia demolir toda construção de uma parcela cuja geometria mudasse, foi substituída e permanece registrada abaixo para rastreabilidade. O deslocamento do lote inteiro e a edição de vértices ou arestas no Editor de precisão continuam regidos pela seção 4.1.

**Regra vigente.** Quando uma divisão, união, reparcelamento ou operação fundiária equivalente altera a geometria de parcelas construídas:

1. A operação identifica todas as construções afetadas.
2. Para cada construção, verifica se ela permanece **integralmente compatível** com uma parcela sucessora: contida nos limites, com acesso, recuos, implantação e restrições aplicáveis válidos.
3. Se for compatível, a construção é **preservada**: mantém o `BuildingId`, e seus vínculos fundiários passam à parcela sucessora na mesma transação.
4. Se não for compatível, a operação exige uma solução explícita do jogador: alterar a operação, demolir a construção quando a demolição for permitida (inclusive pelas restrições patrimoniais do Sistema 08), ou cancelar.
5. Nenhuma construção é deslocada, redimensionada ou ajustada automaticamente.
6. Compatibilidade física não equivale a autorização jurídica ou administrativa: licenças, direitos de terceiros e realocações exigíveis seguem os sistemas responsáveis nas fases correspondentes.

O Sistema 02 responde pelas parcelas e pela verificação fundiária; o Sistema 01 responde pelas edificações e pelo resultado físico (preservação ou demolição). A prévia mostra quais construções serão preservadas, quais exigem decisão e por quê.

**Regra anterior (substituída por D-01):** "a execução exige a demolição de todas as construções dessa parcela, com confirmação explícita do jogador. A regra vale mesmo se a edificação estiver vazia ou ainda couber no novo perímetro."

### 4.3 Operação atômica

A transação abaixo aplica a regra da seção 4.2: a lista de demolições contém apenas as construções incompatíveis cuja demolição o jogador escolheu.

1. Identificar todas as parcelas envolvidas, as geometrias alteradas e as construções afetadas.
2. Validar o conjunto proposto e as restrições aplicáveis antes de modificar o estado definitivo.
3. Mostrar as parcelas resultantes, as construções preservadas e seus novos vínculos, a lista de demolições e as consequências para as unidades e demais vínculos.
4. Solicitar confirmação explícita para o conjunto, discriminando cada demolição prevista. O cancelamento mantém o estado original.
5. Executar as preservações (atualização de vínculos), as demolições e a alteração fundiária em uma única operação, coordenada pelo Core como comando composto: tudo é aplicado ou nada é aplicado ([matriz de integração, I-023](../referencias/matriz-de-integracao.md)). O Core coordena, mas não se torna dono de parcelas nem de construções.
6. Se qualquer validação ou etapa de execução falhar, manter ou restaurar integralmente o estado anterior.
7. Ao desfazer, restaurar parcelas, construções, unidades, estacionamentos, vínculos, IDs e dados originais.

Desfazer reverte a operação técnica. O jogador pode construir novamente nas parcelas resultantes em uma operação posterior, com novos identificadores. A regra para operações fundiárias futuras não amplia o escopo entregue no Editor de precisão.

## 5. Responsabilidades e limites entre sistemas

O Sistema 01 não é dono de todos os dados relacionados a uma construção.

| Sistema | Relação com o Sistema 01 |
|---|---|
| 02 — Gestão fundiária e parcelas | Mantém a identidade fundiária e a geometria da parcela. |
| 03 — Lot Layout e implantação | Define a organização espacial da ocupação dentro do lote. |
| 04 — Mobilidade e transporte | Pode consumir informações sobre construções e atividades para estimar demanda e efeitos na mobilidade. |
| 05 — Obras e licenciamento | Controla projetos, autorizações, processos administrativos, execução e fiscalização. |
| 06 — Infraestrutura e serviços urbanos | Representa redes e serviços que atendem ou são afetados pelas construções. |
| 07 — Impacto de vizinhança | Avalia efeitos territoriais das construções e atividades. |
| 08 — Patrimônio e preservação | Fornece restrições patrimoniais que podem limitar reformas e demolições. |
| 09 — Propriedade e agentes urbanos | Representa proprietários, incorporadores e demais agentes. |
| 10 — Riscos, desastres e recuperação | Identifica riscos, danos e condições que podem exigir interdição, reparação ou demolição. |
| 11 — Histórico e memória urbana | Preserva a memória histórica das construções e suas transformações. |
| 12 — Eventos e integração entre sistemas | Poderá integrar acontecimentos entre domínios em fase posterior. |
| 13 — Simulação multiescala | Coordena a resolução da ocupação e das atividades sobre a camada física. A construção não muda de resolução: identidade, geometria e estado físico permanecem com o Sistema 01 em qualquer escala; áreas sem construções individuais têm apenas estoque construído agregado. |

### 5.1 Limite com o Sistema 05

É essencial separar:

- Projeto de construção.
- Licença.
- Autorização.
- Obra em execução.
- Construção fisicamente concluída.
- Construção existente e operacional.

O Sistema 05 controla o processo administrativo e a execução da obra.

O Sistema 01 representa a entidade física resultante e seu ciclo de vida.

Uma licença não cria automaticamente uma construção. Uma obra aprovada não significa que a edificação esteja concluída.

### 5.2 Limite com o Sistema 03

O Sistema 03 organiza a implantação espacial dentro do lote.

O Sistema 01 representa as construções efetivamente existentes.

Um `BuildingFootprint` planejado ou desenhado no `LotLayout` não deve ser confundido automaticamente com uma construção concluída.

A passagem entre proposta de implantação, construção em execução e entidade física existente deve respeitar o processo definido entre os sistemas.

### 5.3 Limite com o Sistema 11

O Sistema 01 não deve assumir a responsabilidade pelo arquivo histórico completo da cidade.

Ele mantém a identidade e o estado atual da construção. O Sistema 11 deverá preservar a memória consultável das transformações ocorridas.

Exemplo conceitual:

- Construção A: existente entre 1970 e 2026.
- Demolida em 2026.
- Construção B: criada em 2027 no mesmo lote.

A construção A e a construção B permanecem entidades históricas distintas.

## 6. Integridade e consistência

O sistema deve preservar as seguintes invariantes:

1. Uma construção possui identidade própria e estável.
2. Uma construção existente deve possuir vínculo válido com seu lote.
3. Um lote pode existir sem construção.
4. Demolir uma construção não apaga o lote.
5. Reconstruir gera nova identidade.
6. Reforma e ampliação preservam o `BuildingId`.
7. A construção não acompanha o lote durante seu deslocamento.
8. A geometria de uma construção deve respeitar as regras de implantação aplicáveis.
9. Uma construção demolida não pode continuar sendo tratada como fisicamente existente.
10. Ocupação, propriedade e construção são conceitos separados.
11. O estado visual não substitui o estado do Core.
12. Nenhum sistema externo deve modificar silenciosamente a identidade da construção.

As operações que alteram o estado físico devem ser consistentes e passíveis de validação.

## 7. Dados e informações da construção

O modelo-alvo deve relacionar os seguintes dados na Unity.

- Identificador.
- Lote associado.
- Arquétipo.
- Footprint.
- Pavimentos.
- Padrão construtivo (`BuildingStandard`).
- Unidades vinculadas ao edifício pelo `BuildingId`.
- Estacionamentos associados.

O documento mestre deve preservar a coerência com as relações de domínio e com o Plano Estratégico.

Possíveis informações futuras, ainda sujeitas a decisão:

- Data de construção.
- Idade cronológica.
- Condição física.
- Materiais predominantes.
- Estado de conservação.
- Última manutenção.
- Necessidade de reparos.
- Vida útil estimada.
- Histórico de reformas.
- Histórico de ampliações.
- Situação de interdição.
- Causa da demolição.

Não adicionar todos esses campos ao modelo atual apenas porque aparecem nesta visão conceitual. Cada informação precisa ter responsável, finalidade, fase e justificativa.

**Reserva arquitetural para a Fase 3.5+.** A arquitetura de terreno e elevação deverá definir como representar o tipo de fundação (conceito `foundationType`), as cotas de implantação e a relação entre fundação, terreno natural e superfície modificada. Uma elevação única (`groundElevation`) não descreve todos os apoios de uma base em desnível. Conforme o ADR 0002, declividade e desnível derivam de `ITerrain`. Nenhum desses conceitos exige novos campos na Fase 2.

## 8. Tempo e simulação

O ciclo de vida deve funcionar com o relógio lógico do jogo, independente da taxa de quadros da apresentação.

Princípios:

- A idade da construção não pode depender do FPS.
- O envelhecimento deve ser calculado na frequência apropriada.
- A simulação não deve recalcular todas as construções a cada quadro.
- A atualização deve permitir processamento incremental e agregado.
- A aceleração do tempo não pode alterar arbitrariamente o resultado lógico.
- O estado deve ser preservado em save/load quando a simulação correspondente existir.

A frequência de atualização, os modelos de deterioração e os parâmetros de vida útil ainda precisam de validação.

## 9. Evolução por fase

### Editor de precisão

Escopo já definido e protegido:

- Construção como entidade independente do lote.
- Deslocamento de lote construído exige confirmação de demolição.
- Operação atômica.
- Desfazer e refazer preservam IDs e dados.
- Reconstrução cria entidade nova.

Não implementar envelhecimento, manutenção, reforma, ocupação, custos ou histórico persistente nesta etapa.

### Fase 2 — Construção e representação espacial

Escopo previsto:

- Construção básica no lote.
- Integração com o [Lot Layout](../especificacoes/ocupacao-de-lotes.md).
- Prévia e confirmação atômica das operações fundiárias da seção 4, conforme a evolução do Sistema 02.
- Embasamento sobre relevo procedural de teste, conforme o ADR 0002.
- Geração de footprints e edificações.
- Reforma e ampliação, caso a decisão de fase seja confirmada.
- Mudança de uso, caso a fronteira com ocupação e licenciamento esteja definida.
- Sugestão de reconstrução com base no arquétipo anterior, se aprovada.

A construção básica precisa existir de forma coerente no Core e ser apresentada pela Unity.

### Fase 3 — Simulação agregada

Possibilidades previstas:

- Custos de construção e demolição.
- Efeitos econômicos agregados.
- Consequências da demolição de construções ocupadas.
- Integração com atividades econômicas.
- Efeitos sobre infraestrutura e mobilidade.

A simulação deve evitar criar uma economia individual completa antes da Fase 5.

### Fase 3.5+ — Terreno e elevação

Definir com a arquitetura de terreno a representação de fundações, contenções, terraplenagem e múltiplas cotas descrita nas seções 3.1 e 7. O detalhamento dessas soluções não constitui um novo critério de lançamento.

### Fase 5 — Simulação detalhada

Possibilidades previstas:

- Envelhecimento e depreciação.
- Manutenção e conservação.
- Consequências detalhadas da deterioração.
- Famílias e moradores associados às unidades.
- Realocação de famílias em caso de demolição.
- Indenização.
- Gentrificação.
- Histórico persistente das construções e dos lotes.

A Fase 5 não deve ser antecipada por conveniência de implementação.

## 10. Experiência do jogador

O jogador deve compreender a diferença entre:

- Lote vazio.
- Construção existente.
- Construção em obra.
- Construção em reforma.
- Construção deteriorada.
- Construção interditada.
- Construção demolida.
- Nova construção após reconstrução.

A interface deve apresentar informações proporcionais ao estágio de desenvolvimento do sistema.

Na Fase 2, a prioridade é a compreensão espacial e visual da construção.

Nas fases de simulação, informações econômicas, físicas e históricas podem ser adicionadas progressivamente.

Não apresentar estimativas como certezas quando forem resultados de modelos simplificados.

## 11. Não objetivos

O Sistema 01 não deve:

- Controlar a divisão ou identidade fundiária dos lotes.
- Controlar todo o processo de licenciamento.
- Gerenciar proprietários e agentes urbanos.
- Simular individualmente todos os moradores.
- Assumir a operação de infraestrutura urbana.
- Substituir o sistema de impacto de vizinhança.
- Ser responsável pelo histórico completo da cidade.
- Implementar envelhecimento antes da fase definida.
- Transformar toda reforma em demolição e reconstrução.
- Transportar construções junto com lotes.
- Introduzir um sistema de construção física detalhada sem justificativa de gameplay.
- Criar dependência da Unity no Core.

## 12. Questões em aberto

As seguintes decisões precisam ser investigadas antes da implementação correspondente.

### 12.1 Reforma e ampliação

1. Reforma e ampliação entram integralmente na Fase 2 ou parte delas fica para a Fase 5?
2. Como preservar ou renovar os identificadores das unidades modificadas em uma reforma ou ampliação que mantém o `BuildingId`?
3. Em que situações uma intervenção deve ser considerada reconstrução?
4. Como representar reformas parciais?
5. Como validar o novo footprint de uma ampliação e atualizar acessos, unidades e estacionamentos?

### 12.2 Deterioração e manutenção

6. A deterioração deve ser contínua, por etapas ou por eventos?
7. Quais fatores influenciam a condição física?
8. Como a manutenção reduz ou reverte o desgaste?
9. Como representar construções antigas bem conservadas?
10. Quando a deterioração exige interdição?

### 12.3 Demolição e reconstrução

11. Quais causas de demolição precisam ser representadas?
12. Como diferenciar demolição voluntária, administrativa e emergencial?
13. Como tratar reconstrução após desastre?
14. Como preservar a memória de construções demolidas?
15. Como tratar reconstruções que ocupam apenas parte da área anterior?

### 12.4 Dados e simulação

16. Quais atributos físicos precisam existir no modelo inicial?
17. Quais atributos podem ser derivados?
18. Como representar vida útil sem tornar todas as construções previsíveis?
19. Qual frequência de atualização oferece equilíbrio entre desempenho e consistência?
20. Como integrar as mudanças físicas com a simulação multiescala?

Essas perguntas não precisam ser resolvidas todas agora. Cada uma deve ser respondida quando sua fase e dependências estiverem suficientemente maduras.

## 13. Critérios arquiteturais de aceite

O documento e a futura implementação deverão respeitar:

- Identidade independente de lote e construção.
- Reforma e ampliação preservam o `BuildingId`. Reconstrução cria novo identificador.
- Reconfiguração de parcelas construídas com preservação das construções compatíveis, decisão explícita para as incompatíveis, execução atômica e reversão integral (D-01).
- Separação entre entidade física e processo administrativo.
- Separação entre construção e ocupação.
- Compatibilidade com o Lot Layout.
- Preservação do escopo do Editor de precisão.
- Core independente da Unity.
- Atualização temporal independente do FPS.
- Fronteiras claras com os Sistemas 02, 03, 05, 07, 08, 10, 11 e 13.
- Evolução gradual sem antecipar funcionalidades de fases posteriores.

## 14. Princípio final

> No Urbanworks, uma construção não é um objeto descartável colocado sobre um lote. É uma entidade física com identidade própria, que participa da transformação da cidade, pode mudar ao longo do tempo e deixa consequências mesmo depois de demolida.

A cidade deve preservar a diferença entre o terreno que permanece, a construção que existiu, a construção que existe agora e aquela que poderá ser criada no futuro.
