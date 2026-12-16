# Frente A4 — Encerramento e referência de B+E

**Encerramento aprovado, 16/12/2026.** A Frente A4 está concluída. A variante B+E, selecionada pelo comparativo experimental, foi integrada ao Domain. A nova referência de desempenho do modelo na Unity foi aprovada. A referência congelada é o commit b85629551b213700d6e8496b759a85590aaac5b9f36699e569592b7a30ae46a5. A decisão sucede o [encerramento do M4.5](encerramento-m45.md) e mantém seu aceite histórico.

## Evidência experimental

A coleta definitiva registrou 1.512 chamadas. A decisão usa a rodada limpa da edição local em A-1057 e os contadores dos lotes instrumentados. O oráculo demonstrou equivalência geométrica e dos diagnósticos nas seis variantes.

| Métrica | R | B+E |
|---|---:|---:|
| Tempo local mediano | 30,0595 ms | 5,5093 ms |
| Construções de envelopes candidatos por proposta | 40.722 | 618 |
| Visitas a vértices candidatos por proposta | 3.260.004 | 49.428 |
| Alocação mediana por chamada | 3.846.212 bytes | 1.973.532 bytes |

A redução mediana pareada de B+E frente a R foi de **81,76%**. Sobre B, E economizou **0,7743 ms (12,45%)** na mediana pareada e favoreceu B+E nos seis blocos. A+E teve o menor tempo local nos seis blocos e mediana bruta de **5,3624 ms**. B+E foi selecionada pelo equilíbrio entre desempenho e preparação sob demanda. O tempo das recusas foi inconclusivo.

Os relatórios, dados brutos e manifestos históricos permanecem na pasta `experimentos/m45-envelopes-comparativo`, ao lado do checkout oficial `base`. O índice é `results/a4-entrega.md` nessa pasta. A coleta está em `results/runs/definitive-20261216T222713469910Z`. A análise está em `results/runs/analysis-20261216T222841979711Z`.

## Integração à base oficial

Os arquivos de produção alterados foram [JunctionLayout.cs](../../../Assets/Urbanworks/Domain/JunctionLayout.cs) e [RoadFootprint.cs](../../../Assets/Urbanworks/Domain/RoadFootprint.cs). A enumeração continua por valor, na ordem dos dicionários. O cursor interno de nós entrega apenas o ID e a peça do primeiro braço, mantendo a lista de braços privada. Essa projeção interna é a diferença de forma em relação ao cursor experimental. A API pública continua com a mesma superfície.

A tabela nasce na primeira consulta a uma peça candidata elegível, pertence à chamada de `PatchConflict` e usa `JunctionPatch` como chave por identidade de referência. A tabela sai de escopo ao terminar a validação, tanto no aceite quanto na recusa. O contorno mantém a mesma redução e ordem de operações. O envelope candidato usa margem zero. O envelope consultado preserva a expressão `TotalWidth - Width - CurbWidth` para as rotatórias. `Bounds.Meets`, `Clip` e as tolerâncias geométricas permanecem idênticos. A implementação oficial contém apenas código limpo.

## Validação pós-integração

- **Modelo** — suíte existente aprovada em Release, com builds em `net10.0` e `netstandard2.1`.
- **Oráculo A4** — as assinaturas, os diagnósticos, os contadores dos controles e os traços de avaliação conferiram com as evidências experimentais. Os casos incluem limites bit a bit, precedência, recusas antes de `PatchConflict` e nas consultas 1 e 2, rotatórias conectadas e isoladas, descarte de propostas, confirmação, Undo/Redo e reabertura UWR1.
- **Compilação Unity** — o compilador fornecido pela Unity 6000.7.0f1 aceitou Domain, Application, Client e Hub Tests com os argumentos gerados pelo projeto. Os treze avisos dos analisadores coincidem com os da referência compilada sob os mesmos argumentos.
- **PlayMode Unity** — 1/1 na suíte existente e 1/1 no controle A4, após o Editor voltar a resolver a licença. As tentativas anteriores com código 198 permanecem registradas como impedimento ambiental de licença. O controle A4 verificou layout, diagnósticos, descarte, confirmação, Undo/Redo e reabertura.
- **Desempenho Unity** — coleta autorizada após o PlayMode e concluída. O encerramento formal da frente e a adoção da referência foram aprovados.

O diff da integração, os logs, o oráculo e seus hashes estão em `results/runs/integration-20261216T2234225404318Z` na pasta experimental.

## Referência de desempenho do modelo em PlayMode

A coleta em Unity 6000.7.0f1, Windows Editor e backend Mono registrou **80 pares, 160 chamadas**, em oito blocos de dez pares. Cada par partiu do mesmo estado A-1057 local, alternando +2 m e −2 m em X entre pares e invertendo a ordem por bloco. Foram feitos dez aquecimentos por versão fora da medição, com GC natural. A referência congelada usou nomes de assemblies e namespaces próprios para coexistir com a integração na mesma sessão. Cada modelo executou sua respectiva implementação.

| Métrica | R | B+E integrada |
|---|---:|---:|
| Mediana de MoveGroup | 57,8550 ms | 20,6441 ms |
| Q1–Q3 | 57,1852–58,8167 ms | 20,1261–20,9597 ms |
| Alocação mediana por chamada | 3.881.280 bytes | 2.005.000 bytes |

As 80 operações pareadas tiveram resultados funcionais equivalentes. A economia mediana pareada foi de **37,3928 ms (64,54%)**, com Q1–Q3 de **63,73% a 65,41%**. B+E foi mais rápida em 80 de 80 pares e nas medianas de oito de oito blocos. A tendência favorável observada no .NET se repetiu na Unity. A magnitude depende do ambiente e da instrumentação. Os bytes são a soma dos eventos GC.Alloc da thread principal sob cada chamada. Os tempos vieram do relógio ao redor da chamada com o Profiler ativo, sem Deep Profiling. A primeira tentativa de coleta, preservada como inválida, mostrou que o contador gerenciado devolveu zero nesse Mono.

A referência adotada para MoveGroup em A-1057 local é **20,6441 ms**, com Q1–Q3 de **20,1261–20,9597 ms** e mediana de **2.005.000 bytes por chamada**, em Unity 6000.7.0f1, Mono e Profiler ativo. Seu uso é comparativo sob essas condições. O tempo de quadro, o FPS do jogo e eventuais limites de desempenho são métricas e decisões independentes desta referência. O relatório, os CSVs, o ambiente, os resultados PlayMode e os manifestos estão em results/runs/unity-a4-20261216T224528157Z na pasta experimental. O PlayMode da suíte existente está em results/runs/unity-recheck-20261216T2244276357783Z. O arquivo evidence-index.json liga os manifestos da validação, da tentativa inválida, da coleta válida e da integração.
