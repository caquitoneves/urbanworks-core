# 0003 — Desempenho adaptativo e escalabilidade

> **Aplicação na Unity · 13/12/2026.** Consulte o [ADR 0006](0006-unity.md). O registro abaixo conserva a motivação e as decisões originais. Exemplos técnicos e evidências da base anterior têm valor histórico.

**Data:** 2026-12-11 · **Situação:** aceita

## Contexto
Decisão de produto ([Modelo de Produto](../02-modelo-de-produto.md), seção 16): estratégia **B + adaptativa**. Prioridade para computadores modestos e intermediários; perfis Baixo, Médio (referência) e Alto/Ultra; 30 FPS como mínimo nas condições de referência e 60 FPS como objetivo preferencial. A escalabilidade não pode depender só de baixar a qualidade gráfica, e os perfis baixos não podem perder sistemas do jogo.

Este ADR traduz isso em regras de arquitetura que valem desde a Fase 1, para não virar retrabalho na Fase 6.

## Decisão

### 1. Separação entre simulação e apresentação
Já é regra do projeto (Core sem Godot). Para desempenho, ela ganha três consequências:
- **A simulação nunca roda "por quadro".** Ela avança em passos fixos de tempo de jogo, num agendador próprio (Fase 3), independente do FPS. A apresentação interpola entre estados quando precisar de movimento suave.
- **Cada sistema tem sua frequência.** Demanda, orçamento e crescimento não precisam rodar a cada passo; trânsito agregado pode rodar mais vezes. O agendador distribui o trabalho para evitar picos.
- **Perfis de qualidade só mexem na apresentação.** O resultado da simulação é o mesmo no perfil Baixo e no Ultra. Teste: a mesma cidade, simulada pelo mesmo tempo, gera o mesmo save independentemente do perfil.

### 2. Trabalho incremental, não recálculo total
- **Marcação de "sujo":** cada mudança (comando de edição, passo de simulação) marca só o que foi afetado. Exemplo já na Fase 1: mover uma rua revalida só os lotes cujas frentes ou acessos dependem dela, não a cidade inteira.
- **Índice espacial no Core** (`Spatial/`, Fase 1): responde "o que está perto disto?" sem varrer tudo. É a base para revalidação incremental, para consultas da simulação por região e para a apresentação carregar e descarregar regiões.
- **Processamento por lotes** e **arrays compactos** para dados numerosos (já previsto no modelo de dados).
- **Paralelismo só com benefício medido.** Nenhum sistema nasce multithread por hipótese. Quando for paralelo, o resultado continua determinístico por versão.

### 3. Terreno em blocos
- O campo de alturas do terreno é dividido em **blocos** (tiles) de tamanho fixo, tanto na memória quanto no anexo do save. Isso permite carregar por região, montar níveis de detalhe por bloco e limitar a memória.
- O `ITerrain` continua com a mesma interface (`HeightAt`), e a divisão em blocos fica dentro da implementação. Consultas em lote entram na interface se a medição mostrar necessidade (ADR 0002).
- Na Godot: malha do terreno por bloco, com LOD conforme a distância da câmera e resolução adaptativa por perfil.

### 4. Apresentação escalável (Godot)
- **LOD** para prédios, vegetação e elementos urbanos; geometria simplificada à distância.
- **Instanciamento** (MultiMesh) para objetos repetidos: árvores, postes, carros ilustrativos, mobiliário urbano.
- **Gestão de materiais e chamadas de desenho:** atlas de texturas, poucos materiais compartilhados.
- **Carregamento e descarregamento por regiões**, usando o índice espacial do Core.
- **Perfis de qualidade** como dados (arquivos de configuração), não como código espalhado: cada perfil define distância de renderização, sombras, densidade de decoração, resolução de textura e de terreno, LOD.

### 5. Medição desde cedo
- **Benchmarks do Core** (`tools/Urbanworks.Bench`, BenchmarkDotNet) a partir da Fase 3, ou antes se a geometria mostrar caminho quente: tempo por passo de simulação e por revalidação, em cidades de tamanhos diferentes.
- **Cenas de desempenho** em `scenes/perf/` (pequena, média, grande; plana e inclinada), as mesmas usadas pelos benchmarks do Core e pela captura de FPS na Godot.
- **Captura na Godot** (a partir da Fase 2): FPS médio, quedas e estabilidade dos frames, RAM, VRAM, tempo de carregamento, com resultado salvo em arquivo para comparar versões.
- A validação final segue as condições do Modelo de Produto, seção 16.5 (hardware de referência documentado antes, 1920 × 1080, configuração reproduzível).
- **Os três custos são medidos separadamente:** simulação (benchmark do Core), renderização (captura de FPS na Godot) e geográfico (tempo de geração e de carregamento de bloco). Uma melhoria em um não compensa uma regressão em outro: o relatório de cada versão mostra os três números, nunca uma média.

### 6. Independência provada por teste
"A câmera não afeta a simulação" é um princípio. Ele vira prova com três testes:

| # | Independência | Teste | Onde roda | Desde |
|---|---|---|---|---|
| 1 | **Apresentação ≠ simulação** (resultado) | Simular N dias duas vezes: uma sem nenhuma consulta da apresentação; outra com um "driver de câmera" que, entre todos os passos, faz as consultas que a apresentação faria (índice espacial por região, leitura de blocos de terreno, LOD, perfil de qualidade diferente). O save final tem que ser **byte-idêntico**. | Core, sem Godot (`dotnet test`) | Fase 3 |
| 2 | **Apresentação ≠ simulação** (câmera real) | Na Godot, simular N dias com a câmera parada e com a câmera girando 360° e se movendo continuamente. Os saves têm que ser **byte-idênticos**. | Godot, cena automatizada | Fase 3 (Fase 2 já monta a cena) |
| 3 | **Carregamento geográfico ≠ ritmo da simulação** | Com velocidade de jogo fixa, rodar 30 dias de jogo com a câmera forçando carregamento contínuo de blocos e repetir com a câmera parada. O carregamento é **assíncrono** e nunca bloqueia o agendador: o número de passos simulados **por minuto real** fica dentro de uma tolerância pequena do caso parado (tolerância definida na primeira medição e registrada). O **número total** de passos para os mesmos 30 dias de jogo é sempre idêntico. | Godot, cena automatizada | Fase 3.5 |

Por que o teste 3 usa tolerância e não igualdade exata: tempo real tem ruído do sistema operacional, então dois minutos reais nunca produzem exatamente o mesmo número de passos, nem com a câmera parada. O que **não** pode acontecer é queda sistemática quando a câmera carrega blocos. Já os testes 1 e 2 são exatos, porque falam do resultado da simulação, não do tempo.

Se um desses testes falhar, é bug de arquitetura, não de desempenho.

## Fases
| Fase | O que entra |
|---|---|
| **1** | Índice espacial; revalidação incremental de frentes e acessos; terreno com interface pronta para blocos. |
| **2** | Terreno em blocos com LOD; seletor de perfil de qualidade (mesmo que com diferenças básicas); instanciamento para objetos repetidos; captura de FPS e memória nas cenas de desempenho; cena automatizada de câmera (parada, girando, em movimento). |
| **3** | Agendador da simulação desacoplado do FPS, com frequência por sistema; benchmarks do Core; testes de independência 1 e 2 (seção 6). |
| **3.5** | Blocos do terreno real, cache e carregamento **assíncrono** por região; tempo de geração e memória medidos; teste de independência 3. |
| **6** | Validação formal no hardware de referência, nos três perfis. Requisitos mínimos e recomendados publicados só depois disso. |

> **Pendências para a Fase 2:** seis lacunas de especificação (instanciamento + culling espacial, DOD medido, GPU × CPU, transições de LOD, orçamento de materiais, conteúdo de cada perfil) estão em [0003-pendencias-fase2.md](0003-pendencias-fase2.md).

## Consequências
- O Core ganha a pasta `Spatial/` na Fase 1 e `Simulation/` (agendador) na Fase 3.
- A estrutura do projeto ganha `tools/Urbanworks.Bench` e `scenes/perf/`, e o projeto Godot ganha pastas para perfis de qualidade, terreno em blocos e captura de desempenho.
- Nenhum requisito de hardware é fixado antes dos testes.
