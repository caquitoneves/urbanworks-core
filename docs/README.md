# Documentação do Urbanworks

> **Direção do jogo:** comece pela [Visão do Jogo](produto/visao-do-jogo.md), que define a identidade central do Urbanworks e a coerência esperada entre cidade física, vida humana, economia, instituições, leis e história. O [Modelo de Produto](02-modelo-de-produto.md) detalha a experiência, o escopo e a estratégia de lançamento.

Ponto de entrada da biblioteca documental. Cada categoria tem uma finalidade própria, e **só os documentos
fundamentais e os ADRs são fontes de decisão**: especificações detalham decisões já tomadas, e referências são
material de apoio, nunca decisão.

## Ponto de partida · Unity 6 · 13/12/2026

O [guia de abertura](../README.md) explica como iniciar o laboratório em C#. O [plano operacional](plano-operacional-de-desenvolvimento.md) registra o que existe, o que falta verificar e qual é a próxima entrega. A [estrutura do projeto](01-estrutura-do-projeto.md) mapeia os arquivos.

A base contém um estudo de traçado em plano. Nenhum marco de implementação anterior transfere aceite para esta base. Os documentos dos sistemas definem objetivos e contratos. A [transição para Unity](decisoes/0006-unity.md) explica como interpretar o histórico.

- [Produto: visão e conteúdo](produto/README.md) · [Engenharia e mobilidade](03-engenharia-viaria.md) · [Catálogo de infraestrutura](produto/infraestrutura/00-catalogo-mestre-infraestrutura.md) · [Catálogo inicial USA](produto/usa-p0-road-elements-catalog.md) · [Integração com o editor](planos/plano-reestruturacao-editor-viario-hud.md)
- [Interface e interação](especificacoes/interface-e-hud.md) · [Artes de referência](hud%20images/) · [Cenários de regressão](planos/registro-de-bugs-editor-viario.md)
- [Propriedade dos dados](referencias/matriz-de-propriedade-de-dados.md) · [Contratos entre sistemas](referencias/matriz-de-integracao.md)

## Fundamentais: fontes de autoridade

| Documento | Autoridade sobre |
|---|---|
| [Visão do Jogo](produto/visao-do-jogo.md) | Identidade, ambição, coerência causal e limites conceituais. Orienta a interpretação do produto, sem aprovar implementação. |
| [Modelo de Produto](02-modelo-de-produto.md) (v1.7) | O que é o Urbanworks: visão, experiência, pilares, escopo, Early Access e evolução. Decisões **de produto** |
| [Plano Estratégico](00-plano-estrategico.md) (v1.3) | Como ele é construído: arquitetura, modelo de dados, fases, critérios de aceite, limites técnicos. Decisões **técnicas** |
| [Estrutura do Projeto](01-estrutura-do-projeto.md) | Organização do código e do repositório, responsabilidades técnicas, ordem dos passos da Fase 1 |
| [Engenharia Viária](03-engenharia-viaria.md) | Referência transversal do sistema viário e sua evolução técnica, da Fase 1 em diante |

Em conflito: produto vem do Modelo de Produto; técnica vem do Plano Estratégico ou de um ADR. Nenhum documento altera
outro em silêncio.

## [Roadmap de desenvolvimento](roadmap-de-desenvolvimento.md): documento orientador

Organiza marcos (0 a 6), trilhas de trabalho, dependências e entregas, com correspondência às fases do Plano Estratégico. É **subordinado** ao Plano Estratégico, ao Modelo de Produto, aos ADRs e às decisões arquiteturais aprovadas: não redefine decisões e, em divergência, é ele que deve ser corrigido.

## [Decisões arquiteturais (ADRs)](decisoes/README.md)

Decisões técnicas aprovadas, com contexto, decisão e consequências. Um ADR aceito não é reescrito: uma decisão nova
que o substitua registra a relação.

## [Sistemas urbanos](sistemas/00-visao-geral.md)

O catálogo dos 13 sistemas que compõem a simulação (numeração oficial), com fase, prioridade e situação da
documentação. Cinco sistemas têm documentos mestres e oito têm propostas completas em revisão. Consulte [01 — Ciclo de vida das construções](sistemas/01-ciclo-de-vida-das-construcoes.md), [04 — Mobilidade e Transporte](sistemas/04-mobilidade-e-transporte.md), [05 — Obras e licenciamento](sistemas/05-obras-e-licenciamento.md), [06 — Infraestrutura e serviços urbanos](sistemas/06-infraestrutura-e-servicos-urbanos.md) e [07 — Impacto de vizinhança](sistemas/07-impacto-de-vizinhanca.md).

## [Especificações complementares](especificacoes/README.md)

Diretrizes aprovadas que complementam os documentos fundamentais e os sistemas urbanos sobre ocupação de
lotes (Lot Layout), reconfiguração fundiária, ciclo de vida da construção.

## [Referências](referencias/README.md)

Estudos, referências técnicas, regionais e visuais. Orientam o trabalho; não são decisão aprovada.

## Propostas em revisão

Investigações, propostas e registros de encerramento. Uma proposta só vira fonte de decisão depois de aprovada pelo responsável; o encerramento do M4.5 registra uma aprovação já tomada.

- [Fundação territorial (C2)](propostas/c2-fundacao-territorial/00-relatorio-consolidado.md), [kickoff](propostas/c2-fundacao-territorial/kickoff-c2.md) e [nota de alinhamento](propostas/c2-fundacao-territorial/nota-alinhamento-c2.md) · [Sistema 04 · Mobilidade](propostas/sistema-04-mobilidade/01-consolidacao.md) · [M4.5 · encerramento](propostas/m45/encerramento-m45.md) e [investigação pós-lote](propostas/m45/investigacao-pos-lote.md) · [Frente A4 · encerramento e referência B+E](propostas/m45/decisao-a4-envelopes.md) · [Frente A5 · adoção de V](propostas/m45/decisao-a5-indexacao.md)

## [Futuras expansões](futuras-expansoes/README.md)

Material de planejamento para expansões regionais depois do Early Access (hoje: Brasil), sem compromisso de
implementação nem data. Não é decisão aprovada e não se mistura com o pacote ativo (`packs/usa`, US-First).

## Convenções

- Nomes curtos, descritivos e em português; termos técnicos consagrados mantidos (Lot Layout, ADR, CTM).
- Os quatro fundamentais têm número (00–03); ADRs têm número próprio (0001…); sistemas têm o número oficial (01–13);
  especificações, referências e futuras expansões não têm número.
- Links sempre relativos. Cada documento declara no início seu papel e sua relação com os demais.
