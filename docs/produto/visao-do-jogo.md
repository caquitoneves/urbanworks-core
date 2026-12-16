# Urbanworks — Visão do Jogo

> **Papel deste documento:** definir a identidade, a categoria e os princípios de coerência do Urbanworks. É a referência de alto nível para avaliar se uma proposta pertence ao jogo e se fortalece sua experiência central.
>
> **Relação com os demais documentos:** o [Modelo de Produto](../02-modelo-de-produto.md) transforma esta visão em decisões de experiência, escopo, lançamento e evolução. O [Plano Estratégico](../00-plano-estrategico.md) e os ADRs definem como o produto será construído. O [catálogo dos 13 sistemas](../sistemas/00-visao-geral.md) organiza os domínios da simulação. Este documento não substitui nem altera silenciosamente essas fontes.
>
> **Status:** visão de produto. Não é autorização de implementação nem mudança automática de escopo, fases ou prioridades.

## 1. Definição

**Urbanworks é um simulador de governança e evolução da vida urbana.** O jogador constrói e governa uma cidade cuja existência vai além de ruas e edifícios: ela é formada por pessoas, famílias, propriedades, empresas, instituições, leis, economia, infraestrutura e história. Essas dimensões interagem e produzem consequências que transformam a cidade ao longo do tempo.

O desafio não é simplesmente construir uma cidade, nem administrar uma coleção de indicadores. É compreender, orientar e acompanhar a evolução de uma sociedade urbana.

## 2. A cidade como sociedade

A cidade simulada deve ser entendida como um conjunto de dimensões interdependentes:

1. **Cidade física:** território, relevo, parcelas, ruas, edifícios, espaços públicos, infraestrutura e paisagem.
2. **Cidade humana:** moradores, famílias, domicílios, trabalho, estudo, moradia, necessidades, deslocamentos e mudanças de vida.
3. **Cidade em funcionamento:** empresas, comércio, serviços, economia, mobilidade, acessibilidade, redes e capacidade urbana.
4. **Cidade governada e histórica:** leis, competências, instituições, políticas públicas, decisões, conflitos, eleições, memória e transformação ao longo do tempo.

Essas dimensões não devem existir como minijogos independentes. A simulação ganha identidade quando mudanças em uma dimensão podem alterar as demais por relações causais compreensíveis.

Exemplos de relações que orientam o produto:

- Uma avenida pode alterar acessibilidade, deslocamentos e a relação entre bairros.
- Mudanças de acessibilidade e de oferta de moradia podem influenciar escolhas residenciais e a localização de atividades.
- A chegada ou saída de famílias e empresas pode mudar a demanda por serviços, a economia local e as necessidades de infraestrutura.
- Um edifício pode envelhecer, ser mantido, reformado, mudar de uso ou ser substituído, deixando efeitos no lote e na memória do bairro.
- Uma política pública ou alteração legal pode mudar o que é permitido, quem paga, quem recebe, quais grupos são afetados e quais instituições precisam decidir.
- As consequências observadas podem alterar apoio popular, articulações políticas, legitimidade institucional e decisões futuras.

Esses exemplos expressam a coerência desejada; não afirmam que todos esses comportamentos já estejam implementados.

## 3. Governança como dimensão transversal

Governança não é apenas uma tela de orçamento nem um sistema isolado de aprovação de leis. Ela atravessa a vida urbana porque define competências, permissões, responsabilidades, recursos, procedimentos e limites institucionais.

O jogo deve permitir que o jogador compreenda, conforme o cenário regional:

- quais entidades têm competência para instituir regras, arrecadar receitas, executar serviços e receber recursos;
- quais decisões são operacionais, administrativas ou dependem de processos políticos e institucionais;
- como leis e políticas alteram o território, a atividade econômica e as condições de vida;
- como interesses, negociação, participação, eleições e legitimidade influenciam a continuidade das decisões.

Leis reais e estruturas institucionais regionais são referências para construir modelos jogáveis coerentes. A implementação deve respeitar a jurisdição e a competência aplicáveis, distinguir regra legal de simplificação de jogo e explicitar limites. O nome de uma lei, por si só, não constitui simulação fiel.

## 4. O papel da construção e da infraestrutura

Construção, geometria e infraestrutura são a fundação física da cidade, não o objetivo final do produto.

A liberdade de desenhar ruas, parcelas e edifícios, a precisão geométrica e a representação visual coerente são importantes porque dão credibilidade ao território onde a vida urbana acontece. A qualidade do editor viário não deve ser confundida com a identidade inteira do Urbanworks.

O mesmo vale para mobilidade, transporte e engenharia urbana: são dimensões relevantes da cidade e podem ter profundidade própria, mas devem ser avaliadas também pelo modo como afetam pessoas, atividades, bairros, serviços e decisões públicas.

### A cidade que envelhece

Direção registrada em 16/12/2026: a cidade deve ser **geometricamente precisa, visualmente imperfeita e historicamente viva**.

- A geometria continua exata: traçado, lotes e conexões não perdem precisão com o tempo.
- A aparência mostra a passagem do tempo: idade, desgaste, uso acumulado e última manutenção de cada trecho, edifício ou equipamento.
- **A aparência lê a condição física; nunca cria uma "condição visual" paralela.** Um elemento não pode parecer novo e estar interditado, nem parecer degradado e estar em bom estado.
- O envelhecimento pede decisões: conservar, reformar, substituir ou adiar. Cada escolha tem consequências para pessoas, bairros e orçamento.

Esta direção orienta a apresentação e o ciclo de vida dos ativos; o escopo e as fases ficam nas decisões formais.

## 5. O que o Urbanworks é — e o que não é

Urbanworks pode conter simulação de trânsito, engenharia urbana, construção, economia e administração municipal. **Não é reduzido a nenhuma dessas partes isoladamente.**

- Não é um motor viário com um jogo construído ao redor.
- Não é exclusivamente um simulador de trânsito ou de engenharia urbana.
- Não é exclusivamente um simulador de construção ou posicionamento de edifícios.
- Não é exclusivamente um simulador de orçamento ou rotina administrativa de prefeitura.
- Não é um simulador de rotina individual no estilo de um jogo de vida doméstica.
- Não promete reproduzir cada detalhe da realidade nem individualizar toda a população em todos os lugares e momentos.

É um simulador de vida urbana e governança no qual essas dimensões se relacionam para produzir uma cidade que funciona, muda e acumula história.

## 6. Coerência causal e explicabilidade

Uma funcionalidade não pertence ao Urbanworks apenas porque existe na vida real. Ela precisa contribuir para a experiência e se conectar de maneira justificável aos demais domínios.

Ao avaliar uma proposta, perguntar:

1. Que entidade, grupo, território ou instituição é afetado?
2. Qual evento ou decisão produz a mudança?
3. Quais sistemas têm autoridade sobre os dados envolvidos?
4. Quem consome essa mudança e em que escala ou frequência?
5. Que consequência o jogador consegue observar?
6. Como o jogador pode investigar por que ela aconteceu?
7. Quais regras, simplificações e incertezas precisam ser explicadas?

A cidade não deve parecer viva apenas por animação, densidade visual ou números que mudam. Sua vitalidade deve resultar de relações consistentes entre estado, decisões e consequências.

## 7. Escala e profundidade progressiva

A ambição é representar as camadas fundamentais da vida urbana sem exigir que todas sejam simuladas individualmente, em máxima resolução ou ao mesmo tempo.

A profundidade pode variar por domínio e por escala. Agregados, grupos, famílias, edifícios, lotes e agentes individuais podem coexistir quando houver justificativa. A resolução da simulação não deve ser confundida com distância da câmera, taxa de quadros ou capacidade momentânea do hardware.

A arquitetura deve preservar coerência entre escalas e permitir aprofundamento progressivo. Os detalhes, frequências, limites populacionais e critérios de individualização permanecem sujeitos às decisões de produto e arquitetura pertinentes.

## 8. Os 13 sistemas como mapa de domínios

O catálogo oficial organiza a visão sistêmica em 13 domínios:

1. Ciclo de vida das construções
2. Gestão fundiária e parcelas
3. Lot Layout e implantação
4. Mobilidade e Transporte
5. Obras e licenciamento
6. Infraestrutura e serviços urbanos
7. Impacto de vizinhança
8. Patrimônio e preservação
9. Propriedade e agentes urbanos
10. Riscos, desastres e recuperação
11. Histórico e memória urbana
12. Eventos e integração entre sistemas
13. Simulação multiescala

Os quatro pilares do produto são **Construção, Economia, Sociedade e Política**. Governança é transversal: não constitui um décimo quarto sistema nem deve ser confinada a um único domínio.

O catálogo é um mapa de responsabilidades e possibilidades, não uma declaração de que todos os sistemas estão implementados ou aprovados para implementação. Na situação documental registrada no catálogo, cinco sistemas possuem documentos mestres e oito permanecem como propostas em revisão. A maturidade deve ser consultada no próprio catálogo e atualizada quando houver decisão formal.

## 9. Limites de escopo

A expressão “vida urbana” não é autorização para implementar qualquer fenômeno real. Uma proposta só deve avançar quando:

- contribuir de modo identificável para a experiência central;
- tiver uma relação causal relevante com outros domínios ou justificar claramente sua autonomia;
- respeitar as autoridades e fronteiras de dados documentadas;
- possuir profundidade proporcional à fase e às dependências;
- ser testável, explicável e sustentável em desempenho e manutenção;
- não antecipar decisões que ainda dependem de pesquisa, protótipo ou aprovação.

A visão estabelece a direção; o Modelo de Produto, o roadmap e as decisões aprovadas determinam o escopo executável. Os sistemas podem ser desenvolvidos em sequência e por fatias verticais. Não se exige implementação paralela dos 13 sistemas.

## 10. Relação com outros jogos

A comparação com outros city builders deve ser feita por capacidades e evidências observáveis, não por rótulos absolutos ou alegações não verificadas sobre a arquitetura interna de concorrentes.

A pergunta orientadora é:

**Até que ponto cada jogo representa a cidade como uma sociedade real — com pessoas, instituições, economia, território, leis e história interagindo — e não apenas como um conjunto de construções e sistemas?**

O Urbanworks deve construir sua identidade pela coerência entre essas dimensões, pela capacidade de tornar consequências legíveis e pela evolução da cidade ao longo do tempo. Isso é uma direção de produto a demonstrar, não uma superioridade já comprovada.

## 11. Definição curta

> **Urbanworks é um simulador de governança e evolução da vida urbana: um jogo em que a cidade não é apenas um conjunto de construções e sistemas, mas uma sociedade formada por pessoas, leis, instituições, economia e história, cujas decisões e relações deixam consequências ao longo do tempo.**

---

**Regra de interpretação:** esta visão define identidade e direção do produto. Não declara funcionalidades implementadas, não altera o estado dos 13 sistemas, não aprova novas fases, não substitui o Modelo de Produto e não autoriza mudanças técnicas por si só.
