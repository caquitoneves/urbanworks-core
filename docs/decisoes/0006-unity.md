# ADR 0006 — Unity e domínio em C#

**13/12/2026 · Direção de plataforma definida pelo responsável do projeto.** Esta atualização substitui a escolha de engine da implementação anterior e delimita o [ADR 0001](0001-dotnet-10.md). Não concede aceite técnico a entregas.

## Contexto e decisão

O Urbanworks reinicia a implementação com Unity 6000.7.0f1 e algoritmos próprios. O domínio e a aplicação usam C# independente da engine. A Unity cuida da interação e apresentação. O projeto externo do modelo tem alvos net10.0 e netstandard2.1. O alvo net10.0 das ferramentas não determina o runtime do editor.

A implementação anterior permanece fora da nova árvore. Não há migração automática de código, saves, cenas, numeração de entregas técnicas, medições ou resultados de testes. A visão de produto, a regionalização, os 13 sistemas, os limites de autoria e os critérios de jogabilidade continuam vigentes.

## Consequências

- Os ADRs 0002 a 0005 seguem aplicáveis em seus princípios. Exemplos de APIs, classes, testes e caminhos na redação histórica se referem à implementação anterior. A [estrutura](../01-estrutura-do-projeto.md) é a referência atual.
- Valem os objetivos de terreno real, escalabilidade, pacote USA e separação das validações. Os 10° históricos não são uma constante da nova geometria. As regras de viabilidade exigem dados e validação próprios.
- O laboratório usa renderização embutida e IMGUI. HDRP, UI Toolkit, Input System, Jobs e Burst são opções a avaliar. Não se presume instalação, desempenho ou aprovação.
- A evidência necessária para cada entrega está no [plano operacional](../plano-operacional-de-desenvolvimento.md).
