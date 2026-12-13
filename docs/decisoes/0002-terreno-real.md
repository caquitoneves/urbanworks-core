# 0002 — Globo e terreno real na v1

> **Aplicação na Unity · 13/12/2026.** Consulte o [ADR 0006](0006-unity.md). O registro abaixo conserva a motivação e as decisões originais. Exemplos técnicos e evidências da base anterior têm valor histórico.

**Data:** 2026-12-11 · **Situação:** aceita

## Contexto
Decisão de produto ([Modelo de Produto](../02-modelo-de-produto.md), seções 8 e 12): o jogador escolhe qualquer ponto do planeta num globo, e o jogo gera um terreno jogável com o relevo, a água e a costa reais daquele recorte, sem prédios nem ruas existentes. Isso é **obrigatório para a entrada no Early Access** (Fase 3.5), não um modo futuro: se a Fase 3.5 atrasar, o EA é adiado, e o terreno real não pode ser trocado por mapas só procedurais para lançar antes.

Este ADR define o que isso exige da arquitetura e o que fica para decidir na Fase 3.5.

## Decisão

### 1. Geometria: planta 2D + perfil de altura
É como a engenharia rodoviária trabalha: o eixo é projetado em planta e a altura (greide) é calculada à parte.
- Ruas (Bézier), lotes (polígonos), Clipper2 e interseções ficam em **2D, no plano (x, y)**. A Fase 1 continua estritamente 2D.
- A altura vem de `ITerrain.HeightAt(x, y)` no Core, com três implementações ao longo do projeto:

  | Implementação | Fase | Para quê |
  |---|---|---|
  | `FlatTerrain` | 1 | Geometria pura, sem relevo. |
  | `ProceduralTerrain` (morro, vale) | 2 | Provar ruas, calçadas, lotes e fundações sobre inclinação antes de existir dado real. |
  | `HeightfieldTerrain` (grade de alturas + máscara de água) | 3.5 | Terreno real gerado pelo Geo. |

- Grandezas que dependem do relevo (perfil da rua, declividade e desnível do lote) são **calculadas** a partir do `ITerrain`, nunca guardadas como verdade.
- **Regra:** nenhum código do Core assume "chão = 0". Quem precisa de altura pergunta ao `ITerrain`.
- A interface ganha consultas extras só se a Fase 2 ou a 3.5 mostrarem necessidade (por exemplo, consulta em lote para desempenho, ou "é água?").

### 2. Coordenadas e projeção
- Coordenadas internas em **metros locais, com a origem (0, 0) no centro do recorte**.
- A conversão lat/lon ↔ metros usa uma projeção conforme **centrada no ponto escolhido** (por exemplo, Mercator transversa local), para a distorção ficar mínima dentro do recorte em qualquer lugar do planeta, inclusive em latitudes altas.
- **Curvatura da Terra é ignorada dentro do recorte** e a altitude é usada direto como altura. A queda da curvatura a 5 km do centro é de uns 2 m, irrelevante para o jogo, e manter o chão "reto" simplifica toda a geometria.
- Com a origem no centro, a precisão simples (`float`) da Godot fica na casa de 0,5 mm nas bordas de um recorte de 10 km. Isso basta, sem compilar a Godot em precisão dupla. Se o recorte máximo ficar muito maior, a questão volta.

### 3. O save guarda o terreno
Requisito de produto: atualizar uma fonte de dados não pode mudar em silêncio uma cidade salva, e uma partida precisa reabrir sem rede.
- O `CitySave` guarda a **`GeoOrigin?`** (latitude, longitude, projeção, tamanho do recorte) **e o terreno já processado**: o campo de alturas e a máscara de água, num anexo binário compactado, mais os metadados (fontes, resolução, data, atribuição).
- Regerar o terreno a partir da origem geográfica **não** é o caminho de reabertura. Isso tiraria a garantia de "mesmo terreno" sempre que o gerador ou a fonte mudassem.
- Ordem de grandeza: 10 × 10 km em grade de 5 m são 4 milhões de alturas, uns 16 MB brutos, bem menos compactados. Isso será medido na Fase 3.5.
- O campo de alturas é guardado e carregado **em blocos** (tiles), para permitir carregamento por região, LOD e memória limitada ([ADR 0003](0003-desempenho-e-escalabilidade.md)).

### 4. Onde mora o código geográfico
- **`Urbanworks.Geo`** é um projeto C# puro separado do Core: projeção, aquisição de dados (rede), leitura de formatos raster e vetoriais, limpeza, combinação de fontes, geração do `HeightfieldTerrain` e cache local.
- O Core não acessa rede e não conhece formatos geográficos. Ele recebe um `HeightfieldTerrain` pronto.
- O **globo** (navegação, escolha do ponto e do recorte) é apresentação: fica no projeto Godot e chama o Geo.

### 5. Fases
| Fase | O que entra |
|---|---|
| **1** | `ITerrain` + `FlatTerrain`; coordenadas locais centradas; `GeoOrigin?` e terreno no formato do save. |
| **2** | `ProceduralTerrain`; ruas com perfil de altura, lotes com declividade, prédios com embasamento; cenas de teste em ladeira. |
| **3.5** | Projeto Geo, globo, seleção de recorte, aquisição e preparação de dados, `HeightfieldTerrain`, cache, save e reabertura sem rede. Critérios de aceite no Plano Estratégico, seção 6.2. |
| **3 ∥ 3.5** | Podem andar em paralelo quando uma não criar dependência prematura na outra. As duas são obrigatórias para o Early Access. |

## A decidir na Fase 3.5 (com medição)

### Fontes de dados
- **Superfície × chão (DSM × DTM).** SRTM e Copernicus GLO-30 medem a superfície: incluem copa de árvores e prédios. No "mundo vazio", cada bairro existente viraria um calombo. É preciso um modelo de terreno (DTM) ou filtrar o DSM.
- **Candidatos a avaliar:** Copernicus GLO-30 como base global; o **ANADEM** (ANA / IPH-UFRGS) para o Brasil e a América do Sul, que remove o efeito da vegetação; modelos de terreno nacionais de maior resolução onde existirem; dados de costa e água do OpenStreetMap.
- **Atenção a licenças comerciais.** Alguns modelos derivados populares, como o FABDEM (Copernicus com florestas e prédios removidos), têm licença **não comercial** e não servem para um jogo vendido sem acordo à parte. A licença de **cada** fonte precisa ser conferida para uso comercial antes de entrar no jogo.
- **OpenStreetMap é ODbL:** exige atribuição e tem regras para bases de dados derivadas. Baixar sob demanda no computador do jogador é mais simples do que distribuir mapas processados; ainda assim, a atribuição aparece no jogo.
- **Cobertura:** confirmar se a fonte-base tem lacunas (regiões fora da cobertura ou com dado restrito) e definir o comportamento nesses casos, sem trocar o local escolhido em silêncio.

### Limites e desempenho
- Tamanho padrão e máximo do recorte, resolução da grade e suavização (fontes de ~30 m são grossas para lotes de ~10 m).
- Tempo de geração, memória e tamanho do anexo no save.
- Tamanho dos blocos, malha do terreno e níveis de detalhe na Godot, por perfil de qualidade (ADR 0003).

### Regras de jogo sobre o terreno
- Construção em encostas (limites de declividade, corte, aterro, muro de arrimo) e em áreas alagáveis.
- Representação de rios, lagos e costa (máscara de água e nível do mar).

### Operação
- Download, cache, funcionamento offline depois de baixar, falhas de rede e indisponibilidade de fontes.

## Consequências
- O passo 2 da Fase 1 inclui `ITerrain`/`FlatTerrain`. O passo 8 (persistência) inclui `GeoOrigin?` e o terreno no save.
- A Fase 2 ganha o relevo de teste como critério de aceite.
- O projeto `Urbanworks.Geo` e seus testes só são criados na Fase 3.5.
