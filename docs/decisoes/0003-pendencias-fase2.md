# Pendências do ADR 0003 para a Fase 2

> **Aplicação na Unity · 13/12/2026.** Consulte o [ADR 0006](0006-unity.md). O registro abaixo conserva a motivação e as decisões originais. Exemplos técnicos e evidências da base anterior têm valor histórico.

> Nota registrada em 12/12/2026 e refinada no mesmo dia. O [ADR 0003](0003-desempenho-e-escalabilidade.md) está **correto na direção, mas incompleto na especificação**. As lacunas abaixo são de Fase 2 (quando o 3D entrar) e devem virar especificações verificáveis **antes de começar a Fase 2**. O ADR não foi alterado.
>
> **Princípio:** buscar a melhor qualidade visual que caiba nas metas de desempenho mensuráveis. Não é limitar a ambição visual; é saber medir que otimizou.
>
> **Os números não são inventados agora.** Primeiro: hardware de referência, cenas de teste em `scenes/perf/` e métricas. Depois: calibrar limites de materiais, texturas, distâncias e densidades com benchmarks, registrando os resultados.

| # | Lacuna | Prioridade | Por que importa | O que definir |
|---|---|---|---|---|
| 1 | **Instanciamento ligado ao culling espacial** | Crítica | A Godot trata um `MultiMesh` como uma unidade espacial: não faz culling por instância. Um `MultiMesh` com 100 mil árvores visível faz a GPU considerar as 100 mil. | Instâncias divididas em **grupos espaciais** (um `MultiMesh` por grupo ou região), consulta das regiões visíveis pelo índice espacial, atualização **só dos grupos afetados** pelo movimento da câmera. Testar atualização incremental, reutilização de buffers e limiar de movimento (reconstruir a cada movimento custa CPU e alocações). Medir custo de atualização e de renderização. |
| 2 | **Data-oriented design medido, não presumido** | Alta | Separar o Core da engine é necessário para DOD, não suficiente. "Arrays compactos" hoje é intenção, não propriedade verificada. | Layout de memória dos dados numerosos (SoA × AoS), processamento em lote, alocações nos caminhos quentes; benchmarks (BenchmarkDotNet) antes de afirmar que é DOD. |
| 3 | **Divisão CPU × GPU** | Alta | Sem a divisão explícita, cada sistema decide sozinho. | Quatro camadas: **Core (CPU):** economia, população agregada, trânsito e regras. **Apresentação (CPU):** preparar dados visíveis, LOD e buffers. **GPU:** renderizar edifícios, vegetação, veículos e efeitos (carros e pedestres ilustrativos podem animar na GPU, mas as consequências econômicas e de tráfego ficam no Core). **Interface:** informações e ferramentas de administração. |
| 4 | **Transições de LOD e HLOD** | Alta | Pop-in visível é o erro clássico de city builder. | Técnica de transição (fade, dither, sobreposição), histerese contra oscilação, distâncias por perfil. **HLOD:** trocar vários edifícios de um quarteirão por uma representação simplificada à distância, reduzindo chamadas de desenho sem perder o culling de perto (a Godot oferece fade e margens de histerese). |
| 5 | **Orçamento de materiais e texturas** | Definir com benchmarks | "Atlas e poucos materiais" sem número deixa cada asset novo quebrar o orçamento. | Número máximo de materiais por cena, resolução máxima de textura por perfil, tamanho dos atlas, memória de vídeo alvo — calibrados nas cenas de referência. |
| 6 | **O que muda em cada perfil de qualidade** | Definir com benchmarks | Os perfis Baixo, Médio e Alto/Ultra existem, mas sem conteúdo definido. | Tabela por perfil: distâncias de LOD/HLOD, resolução de sombra, densidade de vegetação, resolução do terreno, efeitos; o que nunca muda (sistemas do jogo). |

**Como fechar:** cada item vira uma seção do ADR 0003 (ou um ADR novo) com cenas de benchmark em `scenes/perf/`, critérios de aprovação e resultados registrados. A Fase 2 começa com arquitetura visual planejada, não com otimizações improvisadas.
