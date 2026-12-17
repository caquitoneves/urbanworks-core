# C2 · U08.4 — propostas para o checkpoint de decisões

**Situação.** As quatro propostas receberam aprovação no checkpoint de decisões. Base conferida em `441ed0e`. As condições foram incorporadas abaixo e a extensão de escopo do veto consta no [Plano Operacional](../../plano-operacional-de-desenvolvimento.md).

## 1. Linhagem explícita de todos os descendentes

**Proposta.** Capturar o vínculo com a via de origem no ponto em que o comando corta o traçado. Na divisão explícita e na divisão por cruzamento, identificar como `Split` **cada** descendente, inclusive aquele que conserva o ID original. Cada registro informa o ID da origem e o intervalo longitudinal coberto na orientação da via anterior à edição. A correspondência entre intervalos e descendentes respeita a orientação de cada trecho. O ID sozinho não determina a linhagem.

No cruzamento, cada trecho da via recém-desenhada permanece `New` para a rede anterior à transação, mesmo que a nova via nasça em mais de um trecho. Classificar como `Same` a edição com continuidade do mesmo trecho sem divisão ou absorção. Classificar como `Merge` o sobrevivente que absorve outros trechos e preservar `Replaced` para os IDs absorvidos. Registrar à parte as vias removidas sem sucessor.

Publicar a linhagem no `NetworkDelta` da prévia, junto com `Before`, `After`, `Removed`, `Replaced`, junções recriadas e região suja. A confirmação consome o mesmo delta de uma proposta ainda vigente.

**Aceite.** Exercitar divisão explícita, cruzamento que divide mais de uma via, descendente que conserva o ID, fusão, remoção sem sucessor e via nova. Conferir os intervalos também com a orientação invertida e em cortes múltiplos. Demonstrar que a ordem é determinística, que a prévia corresponde à confirmação e que recusar uma proposta não altera o estado.

[Kickoff, §§4.3 e 5](kickoff-c2.md) · [ADR 0010, §4](../../decisoes/0010-lote-territorial-e-contrato-rua-lote.md)

## 2. Frente que atravessa a emenda

**Proposta de domínio.** Manter `edgeIndex`, `s0` e `s1` da frente autoritativa. Se um único descendente válido sustentar o intervalo inteiro, atualizar o `roadId` canônico pela linhagem. Se o intervalo cruzar a emenda ou ficar parcialmente sem apoio, manter o `roadId` da referência e registrar uma lista ordenada de vínculos por subintervalo na sessão. Cada vínculo indica o descendente que dá apoio ou o trecho que ficou sem apoio. A lista é estado de referência da sessão, restaurado pelo histórico composto. A avaliação deriva dela os resultados e avisos.

Essa lista é necessária mesmo quando o ID original sobrevive. Em uma edição posterior, consultar as dependências de **todos** os apoios vigentes, incluindo o que recebeu um ID novo. Uma via `New` sob a borda entra como candidata, conforme I6. A reconstrução integral recebe as referências da sessão e a rede vigente, sem reutilizar avaliações anteriores nem inferir linhagem pela proximidade.

**Forma canônica da sessão.** Para cada frente, os vínculos cobrem exatamente `[s0,s1]` da aresta, em metros no sentido canônico do lote. Cada segmento tem início inclusivo e fim exclusivo, exceto o último, que inclui o fim da frente. São finitos, têm largura positiva, são ordenados pelo início e não deixam sobreposições ou lacunas. Um trecho perdido conserva o último ID de apoio conhecido, com estado explícito de perda. Vizinhos contíguos com o mesmo ID e estado são coalescidos. As duas partes de uma emenda usam o mesmo valor de estação calculado uma vez. A representação usa `double` sem arredondamento de apresentação e normaliza zero com sinal. Um empate entre descendentes no trecho interior é inconclusivo, com diagnóstico e identidade anterior preservada.

**Decisão futura explícita.** O formato `LOTS` v1 tem um único `roadId` por frente e não representa todos esses vínculos. Antes do aceite do U08.6, decidir como preservar a equivalência após reabertura. Uma possibilidade é versionar a representação em ADR próprio. Esta proposta introduz os vínculos só na sessão do U08.4.

**Aceite.** Cortar uma rua dentro do intervalo de frente, modificar ou remover apenas o descendente de ID novo e conferir a perda parcial, a preservação da referência e o Undo/Redo. Incluir cenário em que uma rua nova ocupa a mesma posição e continua candidata.

[Relatório C2, §5.4](00-relatorio-consolidado.md) · [ADR 0010, §4](../../decisoes/0010-lote-territorial-e-contrato-rua-lote.md) · [ADR 0008, §5](../../decisoes/0008-persistencia-territorial.md)

## 3. Validade do selo e equivalência

**Proposta.** Usar a revisão global da sessão para recusar propostas obsoletas. Para validar uma avaliação existente, verificar as dependências efetivas do lote, do terreno, das regras, do algoritmo e da rede. No componente viário, considerar as vias e peças de junção das quais o resultado depende e a área consultada, inclusive as consultas que não encontraram apoio.

A cada edição, a união da região suja ampliada com a busca reversa de dependências identifica o que precisa de nova avaliação. A região suja inclui as pegadas antigas e novas. A busca reversa alcança referências e apoios efetivos mesmo quando a via mudou para longe do lote. Para um lote fora do conjunto candidato, a validade decorre da ausência de interseção com a região suja e da ausência de mudança em suas dependências. Uma edição local pode assim preservar a avaliação existente, byte a byte. Mudanças de regra, terreno ou algoritmo invalidam as avaliações nos respectivos escopos. Se não for possível confirmar a validade, a avaliação fica `Pending`.

**Oráculo.** Comparar por uma representação canônica e determinística os intervalos de referência, apoios resolvidos, áreas, estados, diagnósticos e dependências semânticas, incluindo a validade de cada componente do selo. A revisão global da transação e os contadores de cache ficam fora dessa representação. Verificar a obsolescência da proposta separadamente. Em Undo/Redo, conferir a restauração exata e executar a comparação com a reconstrução integral em cada passo.

**Campos da implementação.** O controle compara a identidade do lote, o estado, a área e a localização de invasão, as referências canônicas `(edgeIndex, s0, s1, roadId)`, os vínculos de linhagem, os apoios medidos e as frentes candidatas. Compara também os IDs de via e de junção em ordem crescente e as versões de regras e algoritmo. O conjunto viário inclui apoios perdidos e os IDs que a consulta geométrica encontrou na vizinhança do lote. Contorno e terreno são entradas da reconstrução. O terreno é fixo na sessão atual e mudar regras ou terreno em execução ainda não é uma operação disponível. A revisão global invalida propostas; o delta invalida as avaliações dependentes.

**Aceite.** Cobrir um lote distante e intacto, um lote candidato somente por dependência reversa, um lote candidato somente pela região suja e uma mudança de fonte que realmente torne o selo desatualizado. A medição deve registrar o custo da varredura e da reavaliação, com quantidade de lotes, candidatos e tipo de edição. A decisão sobre o U08.2 vem depois.

[Relatório C2, §§5.2–5.5](00-relatorio-consolidado.md) · [ADR 0010, §§4–5](../../decisoes/0010-lote-territorial-e-contrato-rua-lote.md)

## 4. Invasão preexistente e entrada no contrato

**Proposta de domínio.** Preservar I4 integralmente. Ativar o contrato a partir de um estado sem invasão acima do limite vigente. Se houver lotes de uma sessão anterior ou de uma fixture, executar uma validação integral de entrada. Se houver invasão acima do limite, produzir diagnóstico por lote, área e local e exigir saneamento explícito antes de confirmar operações viárias sob o contrato. Uma edição viária em outra região não libera a entrada. A política de aceitar uma invasão existente desde que ela não piore exigiria uma exceção formal a I4.

Para manter a garantia após a entrada, a **extensão de escopo aprovada** aplica a mesma regra geométrica aos comandos de lote que introduzem ou alteram contornos (criar, remodelar, mover vértice, dividir e unir). Excluir pode remover um conflito. O veto usa a regra rua → lote, incluindo as pegadas de rua e junção. O parâmetro de 0,5 m² do Plano Estratégico é de teste. A tolerância estrutural do U08.3 para lote × lote não se transfere para este veto.

O histórico anterior à ativação exige tratamento explícito se puder restaurar um estado inválido. Para o U08.4, a proposta é usar sessões novas ou fixtures com estado inicial válido e verificar o Undo/Redo das operações realizadas sob o contrato. Caso seja necessário admitir uma sessão anterior com histórico, a ativação depende de verificar os estados restauráveis ou de aprovar uma política de migração do histórico.

**Aceite.** Cobrir estado inicial invasivo, tentativa viária sem relação com a invasão, estado validado após saneamento, edição que introduz nova invasão, comandos de lote nos dois lados do limite e sequências de Undo/Redo que preservam I4. Testar a fronteira do limite vigente e confirmar o diagnóstico sem mutação em uma recusa.

**Entrada disponível nesta versão.** Uma sessão nova começa sem lotes. Abrir UWR1 também começa sem lotes. Todo comando que introduz contornos já passa pelo veto antes de poder criar o primeiro estado inválido. A admissão ou o saneamento de uma sessão importada com lotes anteriores exige um caminho de entrada territorial, previsto para U08.6. A implementação atual protege a sessão desde sua criação, sem migrar históricos anteriores.

[Plano Estratégico, §§5.2 e 5.5](../../00-plano-estrategico.md) · [ADR 0010, §§2 e 4](../../decisoes/0010-lote-territorial-e-contrato-rua-lote.md) · [Relatório C2, §5.3](00-relatorio-consolidado.md)

## Sequência após aprovação

1. Implementar e testar a linhagem de divisão no `NetworkDelta`.
2. Implementar `ILotCandidates` com varredura e consulta reversa.
3. Integrar referências, revalidação, selo, veto e histórico conforme as decisões aprovadas.
4. Verificar I1–I7, rodar a suíte .NET e o PlayMode e medir o custo da varredura.

Nos relatórios, registrar avisos distintos e sua base de comparação. A referência do U08.3 na Unity 6000.7.0f1 é de **24 avisos distintos, todos herdados de `b38a32c`, zero avisos novos**. Os gates e a contagem do U08.4 serão registrados após a implementação.
