# Urbanworks — Plano Estratégico · edição Unity

> **Papel deste documento:** fonte das decisões **técnicas e de execução**: arquitetura, modelo de dados, sistemas, fases, critérios de aceite, decisões travadas e não-objetivos.
>
> **Documentos irmãos:**
> - [02-modelo-de-produto.md](02-modelo-de-produto.md): visão, experiência, pilares, estratégia de lançamento (Early Access) e evolução contínua. É a fonte das decisões **de produto**.
> - [01-estrutura-do-projeto.md](01-estrutura-do-projeto.md): como o código e o repositório estão organizados.
> - [decisoes/](decisoes/): registros de decisões de arquitetura (ADRs).
>
> **Regra de conflito:** decisão de produto vem do Modelo de Produto; decisão técnica vem deste plano ou de um ADR. Nenhum documento altera o outro em silêncio: divergência vira revisão explícita.
>
> Qualquer IA que receba este documento deve continuar o projeto a partir daqui, sem rediscutir decisões travadas, focando em cumprir os critérios de aceite da fase atual.

### Atualização Unity · 13/12/2026

O [ADR 0006](decisoes/0006-unity.md) atualiza plataforma e fronteiras. O plano descreve a arquitetura-alvo. Os exemplos de entidades, interfaces e comandos orientam o desenho. Consulte o [plano operacional](plano-operacional-de-desenvolvimento.md) para o estado implementado.

## 1. Resumo

Urbanworks é um simulador de governança municipal com construção e evolução urbana para PC, single-player, em 3D com câmera isométrica. O jogador funda uma cidade em terreno real escolhido no globo. A construção gera consequências econômicas e sociais que influenciam as decisões políticas e a transformação do território.

**Loop de diversão (travado):** consequência e descoberta.

**Referências de mecânica:** Cities: Skylines (trânsito, transporte, serviços, escala) e CityState Metropolis (lotes livres, ruas livres, prédios procedurais, garagem subterrânea). **Referência de qualidade visual:** CityState Metropolis (3D legível, fachadas variadas, térreos reconhecíveis, calçadas acompanhando o traçado). Referência não é cópia: nome, visual, ícones e interface são próprios.

---

## 2. Riscos técnicos (mitigação obrigatória)

| Risco | Mitigação obrigatória |
|---|---|
| **Geometria de cruzamento entre curvas Bézier** | Núcleo C# puro, testes, vista 2D antes de 3D. |
| **Recuos em polígonos irregulares** | **Clipper2** (C#). Metros (double) no Core; milímetros (inteiro) só dentro do Clipper. |
| **Ruas e lotes em terreno inclinado** | Geometria em planta 2D + perfil de altura via `ITerrain`. Relevo de teste já na Fase 2, antes de dado real. |
| **Prédios procedurais em qualquer formato** | Sistema de regras explícito. |
| **Edição invalida coisas** | IDs estáveis, grafo versionado, sem_acesso em vermelho, decaimento gradual, **desfazer via Command Pattern desde a Fase 1**. Vértices de lote **não se movem**; frentes e acessos são revalidados. |
| **Dados geográficos (cobertura, qualidade, licença)** | Fase 3.5 dedicada, com critérios de aceite próprios. DSM × DTM tratado explicitamente. Licenças conferidas antes de qualquer uso comercial. Ver ADR 0002. |
| **Dependência de rede ou de provedor de dados** | Cache local. O save guarda o terreno processado, então uma partida reabre sem rede e sem mudar quando a fonte muda. |
| **Precisão numérica em mapas grandes** | Coordenadas locais em metros com origem no centro do recorte. Tamanho máximo do recorte definido e medido na Fase 3.5. |
| **Performance em escala** | Agregar cálculos. Arrays compactos. Testes de carga. **Não fixar meta de habitantes antes de medir.** |
| **Simulação pesada na CPU** | Simulação desacoplada do FPS, com frequência própria por sistema, atualização incremental e por lotes. Benchmarks do Core desde a Fase 3. Ver ADR 0003. |
| **Jogo exigir hardware caro** | Perfis de qualidade, LOD, instanciamento, terreno em blocos com resolução adaptativa. Perfil Médio como referência. Ver ADR 0003. |
| **Apostar em features imaturas da engine** | Simulação e geometria em C# puro, fora da Unity. |
| **Ferramenta sem consequência** | Simulação agregada mínima já na Fase 3. |
| **Escopo infinito** | Fases com critério de aceite. Não-objetivos explícitos. **DLC não existe antes do v1 jogável.** |
| **Código acoplado a país** | Regras regionais vêm de JSON. Core não conhece país. |
| **Determinismo mal definido** | Mesmo resultado, mesma versão. Cross-machine só importaria em multiplayer (não-objetivo). O terreno não depende disso: ele é guardado no save, não regerado. |
| **Saves quebrando entre versões** | Save com `schemaVersion` e migrações testadas desde cedo. Atualização nunca destrói save em silêncio. |

---

## 3. Arquitetura técnica

### Camadas
| Camada | Responsabilidade | Onde roda |
|---|---|---|
| **Simulação** | Estado, relógio em passos fixos **independente do FPS**, demanda, ocupação, receitas, despesas, acesso, viagens agregadas. Cada sistema roda na sua frequência, de forma incremental. Determinística por versão. | C# puro |
| **Geometria** | Ruas Bézier, grafo, lotes em polígono, recuos (Clipper2), frontages[], cruzamentos. Tudo em planta 2D. | C# puro |
| **Terreno** | `ITerrain.HeightAt(x, y)`: plano (Fase 1), procedural (Fase 2), campo de alturas real (Fase 3.5). Perfil de ruas e declividade de lotes calculados a partir dele. | C# puro |
| **Geo** | Projeção lat/lon ↔ metros locais, aquisição de dados (relevo, água), limpeza, combinação de fontes, geração do campo de alturas, cache. | C# puro, projeto separado do Core |
| **Modelo de dados** | Ruas, lotes, prédios, unidades, estabelecimentos; famílias e moradores na Fase 5. IDs estáveis. | C# puro |
| **Comandos / Undo** | Toda ação é ICommand reversível. Obrigatório desde a Fase 1. | C# puro |
| **Salvamento** | JSON versionado + terreno processado em anexo binário. Teste de reabertura no Core. | C# puro |
| **Render headless** | SVG/PNG a partir do estado do Core. Para testes e verificação. | C# puro |
| **Pacotes regionais** | JSON + glTF: catálogo de prédios, zoneamento, taxTable, classes, modelos. Nunca código. | Dados externos |
| **Apresentação 3D** | Globo, câmera isométrica, malhas, terreno, materiais, UI, ferramentas. **Perfis de qualidade, LOD, instanciamento, carregamento por regiões.** | Unity 6 + C# |

| **Investigação** | Painéis para prédio, empresa, linha, orçamento. | Unity 6 + C# |

### Regras de fronteira
- Núcleo **não** referencia Unity.
- Unity envia **comandos**; simulação valida e responde.
- Unity lê **estado** e renderiza. Não guarda verdade.
- Save/load deve ser testado **sem Unity**.
- Core **não conhece país** e **não acessa rede**. Download de dados geográficos fica no projeto Geo.
- **Unidades:** metros (double) no Core; milímetros (inteiro) só dentro do Clipper2.
- **Coordenadas:** metros locais, origem (0, 0) no centro do recorte. Nenhum código assume "chão = 0": quem precisa de altura pergunta ao `ITerrain`.
- **Desempenho:** a simulação nunca roda "por quadro"; a apresentação nunca muda o resultado da simulação; perfis de qualidade só mexem na apresentação, nunca nos sistemas do jogo. Ver [ADR 0003](decisoes/0003-desempenho-e-escalabilidade.md).

### Stack

- Unity 6000.7.0f1 para apresentação. C# puro para domínio e aplicação. [Estrutura e alvos do modelo externo](01-estrutura-do-projeto.md).
- Coordenadas em metros e precisão dupla. Bézier cúbica para edição livre como objetivo. O estudo inicial usa quadráticas. Recortes e recuos robustos exigem validação da biblioteca escolhida.
- Dados regionais em JSON. [Pacote USA](decisoes/0004-pacote-usa.md) ativo. Dados brasileiros ficam reservados à expansão.
- Verificação do modelo fora da engine e integração no editor. Renderização, ferramentas de teste e otimizações serão avaliadas por evidência.

## 4. Modelo de dados (entidades e campos-chave)

Contratos conceituais para evolução. Nomes de campos e formatos oriundos do desenho original não fixam a implementação ou uma versão de save.

### Rua
id, curve (Bézier em planta), **profileId** (perfil de via), nodeStartId, nodeEndId. Perfil de altura **calculado** a partir do terreno (Fase 2+).

### Perfil de via
id estável, nome e **seção transversal** da borda esquerda à direita, no sentido do eixo: lista ordenada de elementos (calçada, estacionamento, faixa de trânsito com sentido, ciclovia, canteiro), cada um com largura em metros. Os lados podem ser diferentes. Largura total, bordas (externa e de meio-fio) e número de faixas por sentido vêm do perfil. Também: velocidade, capacidade por faixa e **raio mínimo de curva**. Cada trecho guarda o id do perfil, e dividir uma rua preserva o perfil nos trechos. Os perfis concretos são dados regionais. A migração de saves entre versões de catálogo permanece em aberto.

### Nó / Cruzamento
id, position, connectedRoadIds[], meshCache.

### Lote
id, polygon (vértices em planta), **frontages[]** (cada uma com roadId + [t0, t1] paramétrico), zoneType, buildableArea (lote − recuos, via Clipper2), accessPoints[], status (ok, sem_acesso, desatualizado). Declividade e desnível **calculados** a partir do terreno.

> **Nota de alinhamento · 16/12/2026 (U08.0, [ADR 0010](decisoes/0010-lote-territorial-e-contrato-rua-lote.md)).** Para a C2, prevalece o ADR 0010:
> - **frentes:** lista ordenada, cada uma com intervalo `[s0, s1]` em metros **na aresta do lote** e `roadId` de apoio, que segue a linhagem da via. Substitui `roadId + [t0, t1]` na via;
> - **`accessPoints[]`** sai do lote e vai para o Sistema 03;
> - **`zoneType`** não entra na C2;
> - **`sem_acesso`** passa a `NoValidFrontage` (sem frente válida), porque a C2 não afirma acesso físico;
> - **`desatualizado`** corresponde a `Pending`;
> - **`buildableArea`** é região em planta, podendo ter várias partes e furos.

### Prédio
id, lotId, buildingStandard, units[], footprint, parkingSolutionIds[] (estacionamentos que o atendem). **Referência de modelagem:** também `archetype` (id do arquétipo do catálogo regional que o gerou) e `floors`. `units[]` não é uma lista guardada no prédio: é a consulta `UnitStore.OfBuilding(id)`, para as unidades terem uma só fonte.

### Estacionamento
id, kind (subterrâneo, lateral, integrado, independente), lotId (lote onde está), hostBuildingId? (subterrâneo e integrado), servedBuildingIds[] (um ou mais prédios atendidos), capacity, rampAccessPoints[] (cada um ligado a uma rua + posição na curva), levels. Campos mínimos na Fase 1; regras e limites de cada modalidade no planejamento da Fase 4. **Referência de modelagem:** capacity é derivada da lista de vagas (`spaces[]`, cada uma com tipo: comum, acessível, moto); `rampAccessPoints[]` existe e fica vazio até a Fase 4. A vaga de superfície dentro do lote é `ParkingArea` do Lot Layout (Fase 2).

### Unidade
id, buildingId, floor, area, unitType, establishmentId, parkingSpaces[]. Na Fase 5: rent, familyId. **Referência de modelagem:** guardada no `UnitStore` (colunas paralelas atrás de uma API por ID). Duas diferenças em relação à lista acima:
- o vínculo com o estabelecimento fica só no estabelecimento (`unitId`), para não ter duas fontes;
- `parkingSpaces[]` virou `reservedParkingSpaces`, a quantidade de vagas reservadas. Vaga individual com ocupação é da Fase 4.

### Estabelecimento
id, unitId, sector, revenue, costs, positions[], openPositions[]. **Referência de modelagem:** só id, unitId e sector; o resto é da Fase 3.

### Terreno
kind (plano, procedural, real), parâmetros ou campo de alturas (grade regular em metros locais), máscara de água, metadados de origem (fonte, resolução, data, licença/atribuição). **Guardado no save.**

### Origem geográfica
`GeoOrigin?`: latitude, longitude, projeção, tamanho do recorte. Ausente em mapas inventados.

### Estado da cidade
time, seed, treasury, taxTable (do pacote), terreno, origem geográfica, arrays compactos por ID.

### Pacote regional
id, name, **roadProfiles**, buildingCatalog, zoningRules, taxTable (**competência e repasses explícitos**), classThresholds (usado a partir da Fase 5), gltfModels. O Core não hardcoda nenhum valor regional.

**Dados regionais de referência** ([ADR 0004](decisoes/0004-pacote-usa.md)). O pacote ativo é o `packs/usa`. O `pack.json` lista os arquivos do pacote:

| Arquivo | Conteúdo |
|---|---|
| tax-table | Entidades de governo (federal, estadual, condado, município, *township*, distrito escolar, distrito especial) e receitas. Cada receita diz quem institui, quem arrecada e quem recebe, com a parte de cada um. |
| zoning | Regras de lote da cidade e as zonas |
| classes | Faixas de renda |
| buildings | Arquétipos, com as zonas permitidas |
| subdivisions | Perfis estaduais: sobrepõem alíquotas e desligam receitas |

O futuro carregador deverá devolver o pacote ou a lista de erros. **Fonte única das regras de lote:**
- ao criar uma cidade, registrar o pacote, versão, perfil e regras no estado e no save.
- mapas inventados e cenas de teste entregam as regras explicitamente, sem referência regional.

`roadProfiles` e `gltfModels` ainda não estão no pacote (pendências do ADR 0004).

### Modelo tributário americano (pacote USA, Early Access)
| Receita | Competência | Arrecada | Entra no caixa municipal? |
|---|---|---|---|
| Federal Income Tax | Federal | Federal | Não |
| Federal Grants | Federal | Federal | Sim (repasse) |
| State Income Tax | Estadual | Estadual | Não (desligado no Texas) |
| State Sales Tax | Estadual | Estadual | Em parte (20%, partilha ilustrativa) |
| State Transfers | Estadual | Estadual | Sim (repasse) |
| State School Aid | Estadual | Estadual | Não: vai para o distrito escolar |
| Property Tax | Municipal | Condado | Em parte: 30% cidade, 50% distrito escolar, 15% condado, 5% distrito especial |
| Municipal Sales Tax | Municipal | Estadual | Sim (receita própria, arrecadada pelo estado) |
| Fees & Licenses | Municipal | Municipal | Sim (taxas) |

### Modelo tributário brasileiro
Transferido para [futuras expansões: Brasil](futuras-expansoes/brasil/modelo-tributario.md) (DLC pós-EA; não faz parte do Early Access).

### Economia por morador (Fase 5, pós-lançamento)
Conceito preservado, implementação adiada:
- **Família:** id, unitId, memberIds[], class **calculada**, carCount **calculado**, monthlyExpenses **calculado**.
- **Morador** (registro leve, sem rotina): id, familyId, age, education, jobId, income (**única renda armazenada**), workplaceId, commuteMode (calculado).
- **Imóvel consolidado:** occupancy, residentClassDistribution (calculado), parkingUsed, parkingCapacity, monthlyRentRevenue.
- Regras: renda no morador, família soma, prédio consolida, cidade agrega. `class` e `totalIncome` sempre calculados. `buildingStandard` (guardado) ≠ `residentClass` (calculado).

---

## 5. Sistemas (detalhamento)

### 5.1 Ruas livres
Bézier cúbicas em planta, grafo, recálculo ao editar. Sobre relevo, a rua ganha um perfil de altura (greide) calculado a partir do terreno. **Critério:** avenida curva com cruzamento agudo sem erro de malha.

**Tipos de via:** cada rua tem um perfil de via (seção transversal, ver modelo de dados). Trocar uma rua local por uma avenida muda o espaço que ela ocupa, a posição da calçada e a relação com os lotes. As faixas de cada elemento são calculadas por amostragem ao longo do eixo e deslocamento pela normal (`RoadGeometry`), a mesma base para o SVG, os lotes e as malhas da Unity.

**Regras de rua válida** (recusar com motivo legível; nunca resolver pela metade). Valores provisórios, a calibrar com mais cenas; a visão completa de engenharia viária (desníveis, estruturas, transições, custos) está em [03-engenharia-viaria.md](03-engenharia-viaria.md):

| Regra | Valor | Onde |
|---|---|---|
| Comprimento mínimo de rua | 5 m | criar rua |
| Sem laço nem bico no eixo | exato (fórmula fechada) | criar rua |
| Raio mínimo de curva | por perfil (dado regional); sempre maior que a meia largura, senão a borda de dentro dobra | criar rua |
| Cruzamento agudo | Validar bordas, área e extensão restante. Avaliar viabilidade pelo perfil e região conforme o [ADR 0005](decisoes/0005-validade-geometrica-e-viabilidade-viaria.md). | proposta de conexão |
| Vias não podem ficar sobrepostas além do cruzamento | as bordas precisam se separar (contorno do cruzamento fecha) | dividir no cruzamento |
| Trecho entre cruzamentos | precisa sobrar ≥ 5 m depois de descontar o que os cruzamentos das pontas ocupam (ex.: duas locais de 12 m em cruz ⇒ ≥ 17 m entre eixos) | dividir no cruzamento |
| Vários cruzamentos entre as mesmas duas ruas | todos de uma vez, ou nenhum | dividir no cruzamento |
| Rua duplicada sem cruzar (duas vias correndo juntas) | a definir com o índice espacial | validar a ocupação |

**No cruzamento**, faixas, estacionamento e ciclovia terminam no meio-fio do cruzamento; as calçadas terminam na borda externa; o canteiro avança até 1 m da pista da rua que cruza e recomeça do outro lado. Toda recusa devolve o local do conflito (ponto e trechos atingidos) para a prévia destacar.

### 5.2 Lotes em polígono livre
- **Fase 1: desenho manual apenas.** O usuário desenha, junta, divide e move vértices à mão.
- **Fase 2: sugestão automática** a partir de quarteirões fechados (detectar faces no grafo). O usuário aceita, ajusta ou ignora.
- Lote só vale com frente para rua (frontages[]).
- **Validação:** polígono simples + área mínima. Lotes em L e curvos válidos.
- **Recuos via Clipper2.** buildableArea = lote − recuos. **Garagem subterrânea não subtrai do térreo** (é nível próprio); só a rampa e aberturas térreas ocupam área. Garagem lateral ou independente ocupa o seu próprio lote.
- **Ao mover rua:** os **vértices do lote ficam no lugar**. O jogo **revalida cada frontage e cada acesso** e indica quais precisam de correção.
- **Critério:** lote triangular + lote em L + lote estreito longo válidos; mover rua e ver exatamente quais frentes/acessos ficaram inválidos.

**Regras de lote válido** (recusar com motivo e conflito marcado; valores em `LotRules`, vindos de fora do Core):

| Regra | Valor de referência | Observação |
|---|---|---|
| Polígono simples, ao menos 3 vértices | — | côncavos (L, curvos) são aceitos |
| Área mínima | 125 m² | valor de teste da Fase 1 (origem brasileira: [parcelamento do solo](futuras-expansoes/brasil/parcelamento-do-solo.md)); o `packs/usa` traz as regras do EA |
| Frente mínima para rua | 5 m | valor de teste da Fase 1 (idem); a frente é o trecho de borda encostado na linha da calçada (tolerância 0,5 m) |
| Não invadir rua nem cruzamento | sobreposição > 0,5 m² recusa | a área invadida aparece em vermelho |
| Não sobrepor outro lote | sobreposição > 0,5 m² recusa | idem |
| Recuos frente / lateral / fundo | 3 / 1,5 / 2 m | arestas de frente = encostadas numa rua; laterais = vizinhas de uma frente; fundo = o resto (lote de esquina pode não ter fundo) |
| Sobrar área edificável | > 0 | área edificável = lote − faixas de recuo (Clipper2); no canto reentrante o recuo é arredondado |

### 5.3 Prédios procedurais adaptáveis
Recebem buildableArea, frontages[], buildingStandard, zoneType e a declividade do lote. Regras: fachada para a frente, térreo reconhecível, varandas, rampa, embasamento em terreno inclinado. Saída: malha + unidades. **Critério:** apartamento em lote estreito curvo com rampa válida.

### 5.4 Garagens e soluções de estacionamento (Fase 4, durante o EA)
O jogador escolhe **como e onde** estacionar (Modelo de Produto, seção 6.4). Modalidades previstas, como diretriz e não especificação fechada:

| Modalidade | Onde fica | Efeito esperado no lote |
|---|---|---|
| **Subterrânea** | Abaixo do próprio prédio, **nível próprio** | Não ocupa área do térreo; só rampa e aberturas. Custa mais; libera térreo para comércio. |
| **Lateral** | Lote adjacente ao prédio | Ocupa o lote vizinho. |
| **Integrada** | Pavimento inferior ou embasamento do prédio | Consome pavimentos do próprio prédio. |
| **Independente** | Lote próprio, separado | Pode atender um ou mais prédios. |

- Toda modalidade tem acesso por rampa ou entrada ligada a uma rua; o ponto de acesso define onde aparece a fila.
- Acesso passa pela mesma revalidação de frentes e acessos ao editar ruas (5.5).
- Regras, limites e custos de cada modalidade são definidos no planejamento da Fase 4.
- **Critério:** trocar a modalidade ou mover o acesso altera fluxo, ocupação do lote e custo mensuravelmente; acesso em rua lateral válido; mover rua invalida; funciona em terreno inclinado.

### 5.5 Edição não destrutiva
- **Ao editar uma rua, os vértices do lote ficam no lugar.** O jogo revalida cada frente e acesso e indica quais precisam de correção.
- Perdeu frente/acesso → status = sem_acesso em vermelho, prédio decai, nada demole sozinho, **desfazer via Command Pattern**.
- **Caso de teste obrigatório na Fase 1:** um **cruzamento divide a rua em dois trechos** e um **lote de esquina mantém as frontages que continuam válidas**. As que apontavam para o trecho removido viram sem_acesso.
- **Critério:** mover avenida com 3 lotes → jogo aponta exatamente os acessos a corrigir + undo.

**Critérios de revalidação para esquina e avenida junto a três lotes**
- Criar, dividir ou mover uma rua deverá reavaliar os lotes próximos das áreas alteradas. Demonstrar equivalência entre revalidação seletiva e integral.
- Numa rua dividida, cada frente é levada para o trecho novo que ela cobre; a divisão é linear em t, então o remapeamento é exato.
- Uma frente que deixa de encostar na calçada vira **frente perdida**, com o trecho de borda e o motivo, desenhada tracejada em vermelho. Se a frente volta a valer (a rua volta), a pendência some.
- **Status:** `SemAcesso` quando **nenhuma** frente continua válida. Um lote de esquina que perde só uma das frentes continua `Ok`, com a frente perdida registrada.
- Lote sem acesso mantém polígono e área edificável (nada se demole sozinho, inclusive o futuro *Lot Layout*).
- Uma rua nova ou movida **não pode passar por cima de um lote**: recusa com a área em conflito. Abrir espaço no lote exige intervenção explícita (fase futura).
- O desfazer de cada comando restaura rua e lotes exatamente.

> **Nota de alinhamento · 17/12/2026 (U08.7).** O aceite da C2 nesta seção demonstra a **frente territorial**, com seu trecho e diagnóstico, conforme o [ADR 0010, §§3–4](decisoes/0010-lote-territorial-e-contrato-rua-lote.md) e as [decisões do U08.7](propostas/c2-fundacao-territorial/nota-decisoes-u08-7.md#3-edição-não-destrutiva-e-área-edificável). O Sistema 03 continua responsável pelos acessos físicos de veículos e pedestres. A edição viária preserva o contorno do lote, e o cliente exibe a área edificável calculada pelo Core. Quando o lote perde a última frente válida, a área fica indisponível para novas construções, conforme a [decisão do U08.5, §1](propostas/c2-fundacao-territorial/nota-decisoes-u08-5.md#1-classificação-por-aresta). Esse estado é distinto de uma área calculada que ficou vazia pelos recuos. Nada se demole sozinho. Perder acesso não destrói nem invalida uma ocupação existente, quando ela estiver representada no jogo. [Sistema 03, §11](sistemas/03-lot-layout-e-implantacao.md#11-relação-com-acesso-e-mobilidade)

### 5.6 Simulação econômica agregada (Fase 3, obrigatória no lançamento)
- Demanda por zona, ocupação, crescimento, atividade econômica simplificada.
- Receitas e repasses previstos pelo perfil ativo, despesas municipais, caixa e orçamento. O modelo americano (pacote ativo) está na seção 4.
- Políticas configuráveis com parâmetros regionais. Avaliar propostas estruturais por regras básicas, mantendo aprovação popular agregada, apoio agregado do conselho e legitimidade simplificada como dimensões distintas. Ações operacionais permitidas seguem diretas.
- Relevo, acessibilidade e zoneamento influenciam o desenvolvimento.
- **Critério econômico** — a cidade cresce, gera trânsito e fecha contas. Os painéis explicam as causas.
- **Cenário proposto para a política mínima** — comparar uma obra operacional permitida com uma proposta tributária. A primeira segue direta. A segunda apresenta os requisitos, a decisão e, quando aprovada, os efeitos na simulação. Preparar a associação dos impactos a grupos e regiões.
- **Evolução posterior** — a seção 7 do [Modelo de Produto](02-modelo-de-produto.md) orienta eleições, oposição ativa, governo por IA, sucessão e eventual impeachment. A maturidade da simulação e os testes de jogabilidade determinam a sequência, inclusive durante o EA.

### 5.7 Economia por morador (Fase 5, pós-lançamento, atualização gratuita)
Salário → morador → família → aluguel → proprietário → tributos e repasses → serviço público. Integra-se à simulação agregada existente, sem substituí-la de uma vez. **Critério:** acompanhar 3 famílias por um mês simulado: renda, aluguel, classe e renda disponível. Saves anteriores continuam abrindo (migração testada).

### 5.8 Trânsito agregado
Viagens agrupadas por origem/destino/horário. Capacidade por trecho. Carros = ilustração. Estacionamento: cada viagem precisa de vaga; faltou → tempo aumenta, troca de modo ou desiste. **Critério:** nova avenida melhora acesso mensuravelmente.

### 5.9 Ferramentas de investigação
A partir da Fase 3. Prédio → ocupação, vagas. Empresa → vagas de emprego, atividade. Linha → passageiros. Orçamento → de onde vem e para onde vai cada valor. Na Fase 5: família → renda, composição, despesas. **Critério:** toda decisão tem painel que mostra o porquê.

### 5.10 Globo e terreno real (Fase 3.5)
Detalhes técnicos no [ADR 0002](decisoes/0002-terreno-real.md); experiência no Modelo de Produto, seção 8.
- Globo navegável → escolha do ponto → definição do recorte → aquisição dos dados → projeção para metros locais → limpeza e combinação → campo de alturas + água → terreno jogável.
- Qualquer ponto do planeta pode ser escolhido. A qualidade varia por fonte, e o jogo **mostra** a resolução e as limitações. Ele nunca troca o local escolhido por um mapa genérico.
- O terreno processado vai para o save. Atualizar uma fonte não muda uma cidade já salva.
- **Resolução adaptativa:** o terreno usa a melhor fonte disponível para o lugar (base global de ~30 m; 10 m ou 5 m onde existir, ou por interpolação) e informa a qualidade ao jogador.
- **Download sob demanda e cache:** os dados são baixados quando o jogador escolhe o lugar e ficam num cache local separado da instalação, que pode ser limpo sem perder saves. O save guarda o terreno processado e os metadados da fonte (fonte, versão, coordenadas, recorte, checksum), então não depende do cache (Modelo de Produto, seção 8.8).
- Mapas curados são seleções sobre a mesma capacidade, não um caminho separado.

---

## 6. Roadmap, lançamento e critérios

> Estimativas são referência, não compromisso. **Projeção interna** para o Early Access: entre 2028 e 2029. Não é data pública. A 1.0 não tem data.

### 6.1 Fases
| Fase | Entrega | Critério de aceite | Momento |
|---|---|---|---|
| **1. Núcleo de geometria (2D)** | C# puro: Bézier, grafo, lotes manuais, recuos (Clipper2), frontages[], edição (vértices fixos, revalidar), **Command Pattern/Undo**, `ITerrain` plano, save + reabertura, pacote regional + taxTable. Inspeção em planta. | Ver seção 9. Roda sem Unity. | Antes do EA |
| **2. Construção 3D + relevo de teste** | Malha de ruas e calçadas, prédios procedurais básicos (caixas), câmera isométrica, ferramentas, UI de save/load, desfazer visual, **sugestão automática de lotes**, Ocupação Configurável de Lotes (*Lot Layout*: subdivisão em edifícios, pátios, estacionamentos e jardins; malha estrutural de footprints não ortogonais; varandas e detalhes finos ficam para o polimento — ver [Ocupação de lotes](especificacoes/ocupacao-de-lotes.md)), **terreno procedural (morro e vale) com ruas e lotes sobre ele**. Terreno em blocos com LOD e seletor de perfil de qualidade (mesmo que só com diferenças básicas), para a arquitetura de escalabilidade nascer cedo (ADR 0003). | Quarteirão jogável **em terreno inclinado**: avenida curva acompanhando o relevo, lotes sugeridos aceitos/ajustados, prédio, mover rua, acesso inválido em vermelho, desfazer, salvar, reabrir. **Malhas e prévia de construção geradas a partir dos perfis de via.** Ver 6.1.1. | Antes do EA |
| **3. Simulação agregada + administração** | Demanda, ocupação, crescimento, trânsito por capacidade/acessibilidade, receitas, despesas, caixa, tributação básica. Painéis de investigação. Políticas configuráveis e camada política mínima (seção 5.6). **Orçamento municipal separado do orçamento escolar e dos demais entes** (distrito escolar, condado, distritos especiais): cada receita vai para os beneficiários que o pacote declara, e a escola não é despesa da prefeitura (Modelo de Produto, seção 11.4). **Agendador de simulação desacoplado do FPS e benchmarks do Core** (ADR 0003). | Cidade pequena que cresce, gera trânsito e fecha contas. O jogador entende o porquê pelos painéis. | Antes do EA |
| **3.5. Globo e terreno real** | Globo navegável, seleção de ponto e recorte, aquisição e preparação de dados, projeção, geração do terreno, água e costa, cache, save e reabertura. | Ver 6.2. | Antes do EA |
| **4. Garagens e soluções de estacionamento** | Modalidades subterrânea, lateral, integrada e independente, com acesso posicionável, inclusive em ladeira. Vaga afeta tempo, modo e decisão. | Ver 5.4. | Durante o EA (transferida em 11/12/2026) |
| **5. Economia por morador** | Renda, famílias, classes A–E, aluguel, tributos e repasses a partir da renda individual. | Ver 5.7. | **Pós-lançamento** (atualização gratuita). Não é requisito da 1.0. |
| **6. Polimento para a 1.0** | Visual, experiência, estabilidade e desempenho. | Ver 6.4. | Durante o EA |

#### 6.1.1 Quarteirão de prova visual (Fase 2)
O quarteirão de prova visual da Fase 2 era **de inspiração brasileira**; com o US-First, ele foi transferido para
[futuras expansões: Brasil](futuras-expansoes/brasil/quarteirao-de-prova-visual.md) sem alteração. **Pendente:**
definir o quarteirão de prova visual do Early Access. Os critérios de acabamento continuam valendo: avenida curva com
canteiro em terreno inclinado, calçada e meio-fio contínuos, faixas acompanhando a curva, térreos reconhecíveis,
avaliado na câmera do jogo e de perto, inclusive depois de reeditar a rua.

**Regra de ouro:** não começar fase sem a anterior cumprir critério. **Exceção explícita:** as Fases 3 e 3.5 podem andar em paralelo quando uma não criar dependência prematura na outra. As duas precisam estar aprovadas para o Early Access.

**DLC não existe antes do v1 jogável.** A estratégia de DLC está em aberto (Modelo de Produto, seção 13).

### 6.2 Critérios de aceite da Fase 3.5
- Abrir o globo e selecionar coordenadas em diferentes regiões do planeta.
- Gerar áreas a partir de dados reais, sem mapa preparado à mão para cada local.
- Validar **São Paulo, Rio de Janeiro, Florianópolis, Salvador, Brasília, Manaus, Recife, Porto Alegre, Belo Horizonte e Curitiba**.
- Validar também locais de outros continentes e condições geográficas variadas (montanha, costa, deserto, planície alagável, alta latitude).
- Relevo coerente com a fonte de dados; água e costa representadas quando os dados existirem.
- Construir ruas e lotes sobre o terreno gerado.
- Salvar origem geográfica, recorte, parâmetros e o terreno processado; reabrir **sem rede** com o mesmo terreno.
- Informar falha, baixa resolução ou ausência de dados sem trocar o local escolhido em silêncio.
- Tamanho máximo do recorte, resolução, tempo de geração e memória **medidos e documentados**.

### 6.3 Marco de entrada no Early Access
- Fases 1, 2, 3 e 3.5 aprovadas.
- Loop principal completo: escolher localização → gerar terreno → construir → simular → administrar → investigar consequências.
- Salvamento e carregamento estáveis; estabilidade adequada para uso comercial.
- Onboarding suficiente para orientar novos jogadores.
- Qualidade técnica e visual mínima adequada para uma primeira versão comercial.
- Verificação de nome concluída (Modelo de Produto, seção 15).

**A Fase 3.5 é inegociável:** se atrasar, o EA é adiado. Não se lança sem globo, sem seleção geográfica ou com terreno só procedural (Modelo de Produto, seção 12.2).

### 6.4 Critérios da Fase 6 e saída do Early Access (1.0)
A 1.0 acontece quando as Fases 4 e 6 cumprirem seus critérios. Os quatro grupos abaixo são verificados separadamente. A meta é uma experiência comercialmente aceitável, não perfeição artística.

**Visual**
- Cinco tipos de térreo reconhecíveis a 50 m de câmera.
- Calçadas contínuas em curvas, sem emendas visíveis nas cenas de referência.
- Fachadas variadas em pelo menos dez lotes consecutivos.
- Construções visualmente coerentes em terreno plano e inclinado.
- Interface legível e visualmente consistente.

**Experiência**
- Um jogador novo conclui o onboarding e constrói a primeira rua em até 15 minutos, sem documentação externa.
- O ciclo principal é completado sem console, comandos externos ou edição manual de arquivos.
- Os painéis explicam os principais resultados econômicos e urbanos.

**Estabilidade**
- Três sessões consecutivas de 4 horas completando o ciclo principal sem crash.
- Nenhum bug crítico conhecido que corrompa saves ou impeça a progressão.
- Pelo menos 100 horas acumuladas de teste sem bug crítico reproduzível.
- Salvar, fechar e reabrir preserva o estado da cidade.
- Atualizações de versão não destroem saves em silêncio.

**Desempenho** (detalhes no Modelo de Produto, seção 16)
- **Hardware de referência documentado antes da validação** (processador, placa de vídeo, RAM e demais condições). RTX 3060 + Ryzen 5 5600 + 16 GB é só configuração candidata.
- Condições: 1920 × 1080; configuração gráfica documentada e reproduzível em cada perfil (Baixo, Médio, Alto/Ultra); cenas de cidades pequenas, médias e grandes; terreno plano e inclinado; densidades diferentes de edifícios e vias; configurações de hardware diferentes.
- Métricas: FPS médio, quedas e estabilidade dos frames, RAM e VRAM, tempo de carregamento de cidades e regiões geográficas.
- **Critério mínimo:** 30 FPS nas cenas de referência, com o hardware e as configurações documentadas. 60 FPS é objetivo preferencial em computadores intermediários e superiores, não requisito.
- O perfil **Médio** é a experiência de referência e o prioritário na validação.
- Meta de população definida só depois de medir.
- **Independência (ADR 0003, seção 6):** o save depois de N dias simulados é byte-idêntico com a câmera parada e com a câmera em movimento contínuo. O carregamento de blocos de terreno é assíncrono e não reduz o ritmo da simulação: em velocidade de jogo fixa, os passos simulados por minuto real ficam dentro da tolerância registrada em relação à câmera parada, e o total de passos para o mesmo tempo de jogo é idêntico.
- **Três custos separados:** simulação, renderização e geográfico aparecem como três números no relatório de cada versão, nunca como média. Melhoria em um não compensa regressão em outro.
- **O critério não está concluído** enquanto hardware de referência e cenas de teste não estiverem formalmente definidos. Requisitos mínimos e recomendados só são publicados depois de testes representativos.

### 6.5 Revisão anual do Early Access
A cada 12 meses no EA: avaliação formal dos critérios de saída (avanços, critérios atendidos e pendentes, riscos, proximidade da 1.0, prioridades do próximo ciclo), **comunicada publicamente**. Não obriga encerrar o EA nem cria data para a 1.0.

---

## 7. Decisões travadas vs abertas

### Travadas (não rediscutir)
- Nome oficial: **Urbanworks**. Repositório: urbanworks-core.
- **Regras regionais** — o Core é independente de país. Pacotes de dados fornecem as regras locais. A hipótese de ordem regional é tratada na seção 11 do Modelo de Produto.
- **Globo + terreno real fazem parte da v1** (Fase 3.5, obrigatória para o EA). **Se a Fase 3.5 atrasar, o EA é adiado.**
- **Lançamento em Early Access.** Fases 4 e 6 durante o EA. 1.0 sem data artificial. **Revisão pública dos critérios de saída a cada 12 meses.**
- **Compatibilidade: estratégia B + adaptativa.** Prioridade para computadores modestos e intermediários; perfis Baixo, Médio (referência) e Alto/Ultra; 30 FPS mínimo nas condições de referência, 60 FPS preferencial. Perfis só mudam a apresentação, nunca os sistemas do jogo.
- **Simulação desacoplada do FPS**, incremental e por lotes desde a arquitetura (ADR 0003).
- **Economia agregada obrigatória no lançamento. Economia por morador (Fase 5) é pós-lançamento e gratuita.**
- **DLC não existe antes do v1 jogável.**
- Unity 6 + C#, núcleo em C# puro.
- Simulação em passos fixos, determinística **por versão**.
- Geometria em **planta 2D** + altura via `ITerrain`. Coordenadas locais em metros, origem no centro do recorte.
- **O terreno processado é guardado no save.** Atualizar fonte de dados não muda cidade salva.
- Renda no **morador**; família soma; prédio consolida; cidade agrega (Fase 5).
- **class e totalIncome sempre calculados. carCount e monthlyExpenses calculados** (Fase 5).
- buildingStandard e residentClass são **campos separados**.
- **frontages[] (plural)** com roadId + [t0, t1].
- **Perfil de via = seção transversal** (elementos ordenados com largura e sentido, lados podem diferir). Cada trecho guarda o id do perfil.
- **Regras de rua válida** da seção 5.1: recusar com motivo; nunca resolver pela metade.
- **Ao mover rua: vértices do lote ficam no lugar; frentes e acessos são revalidados.**
- **Fase 1: desenho manual de lotes. Fase 2: sugestão automática.**
- Validação de lote: **polígono simples + área mínima**.
- **Garagem subterrânea como nível próprio.** Não subtrai do buildableArea térreo.
- **Estacionamento é entidade própria**, com modalidades subterrânea, lateral, integrada e independente, podendo atender vários prédios. Regras de cada modalidade: Fase 4.
- Edição não destrutiva: sem_acesso em vermelho, decaimento, **Command Pattern/Undo desde a Fase 1**.
- Recuos com **Clipper2**. Metros (double) no Core; milímetros (inteiro) só dentro do Clipper.
- Prédios procedurais adaptáveis ao lote.
- Mods v1: **apenas estrutura de dados pronta** (JSON externo). Sem editor.
- A Fase 1 valida a geometria em planta. O laboratório 3D serve como instrumento de inspeção.
- **Save/load no Core na Fase 1. UI na Fase 2.**

- **Escala: não fixar meta antes de medir.**
- Ferramentas de investigação desde a Fase 3.
- **Loop de diversão: consequência e descoberta.**
- **Tributação por perfil regional:** cada pacote declara competência, quem arrecada e quem recebe cada receita; o Core não assume nenhum. Validação no passo 9 com o pacote USA: renda federal não entra no caixa municipal; repasses federais e estaduais entram; vendas estadual em parte; predial dividido entre cidade, distrito escolar, condado e distrito especial. O formato previsto para o pacote Brazil (DLC pós-EA) está em [futuras expansões](futuras-expansoes/brasil/modelo-tributario.md).
- **Comparativos competitivos são internos.** Critérios verificáveis, não alegações.

### Abertas — técnicas
- Fontes de elevação e hidrografia, licenças e atribuição.
- Tamanho máximo e resolução do recorte.
- Download, cache e funcionamento offline.
- Malha do terreno e níveis de detalhe.
- Regras de construção em encostas e áreas alagáveis.
- Hardware de referência e cenas de teste de desempenho (antes da validação da Fase 6).
- Recursos exatos de cada perfil de qualidade.
- Regras, limites e custos de cada modalidade de estacionamento (planejamento da Fase 4).

### Abertas — produto
Ver Modelo de Produto, seção 19.

---

## 8. Não-objetivos

- Não simular rotina individual (The Sims).
- Não simular cada carro individualmente.
- Não multiplayer (e portanto determinismo cross-machine não é objetivo).
- Não mobile.
- Não economia nacional/macro.
- Não campanha narrativa na v1.
- Não editor de mods dentro do jogo na v1.
- Não múltiplas cidades/região na v1.
- Não clima dinâmico ou desastres na v1.
- Não voz, dublagem, trilha licenciada na v1.
- Adiar o desenvolvimento de DLC até existir uma v1 jogável. A hipótese de ordem regional independe de uma decisão sobre monetização.
- Não hardcodar regras de país no Core.
- Não fazer alegações públicas comparativas com outros jogos.
- **Não reproduzir cidades existentes** (prédios, ruas, população). O terreno real é só o suporte natural: relevo, água e costa.
- **Não prometer resolução geográfica uniforme** em todo o planeta.
- Não economia por morador no lançamento (Fase 5 é pós-lançamento).

---

## 9. Aceite da fundação geométrica

A etapa de fechamento da Fase 1 (Passo 12 no roadmap) exige evidência própria. O laboratório Unity auxilia a inspeção desde o começo. O domínio deve poder executar sem janela, câmera ou cena.

1. Validar traçados e perfis, junções em nível, identidade das pontas e divisão de curvas com continuidade.
2. Demonstrar lotes poligonais, recuos, frentes e revalidação de acesso quando a rede muda.
3. Preservar a identidade de entidades não afetadas. Aplicar ou recusar operações compostas por inteiro.
4. Confirmar desfazer, refazer, persistência e reabertura com os mesmos vínculos e dados regionais.
5. Inspecionar casos de referência em planta, registrar diagnósticos localizados e comprovar independência da engine.
6. Registrar evidências reproduzíveis, revisão das decisões e pendências. Perfis experimentais não comprovam calibração de engenharia.

## 10. Execução

O [plano operacional](plano-operacional-de-desenvolvimento.md) define a ordem. O [roadmap](roadmap-de-desenvolvimento.md) mantém os marcos. O [Modelo §12.9](02-modelo-de-produto.md) define as condições para o planejamento do Early Access.
