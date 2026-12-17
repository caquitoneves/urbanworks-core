# C2 · U08.5 — checkpoint de decisões

**Situação.** Escopo e quatro decisões aprovados sobre `99d1ec2`. O responsável autorizou a implementação após conferir o registro formal do desvio dos dados USA e o detalhamento reproduzível do canto reentrante.

## 1. Classificação por aresta

- **Frente parcial.** Uma aresta é frente se pelo menos uma frente canônica nela mantiver um trecho contínuo de apoio confirmado com o comprimento mínimo adotado pelo cenário. Apoios contíguos em descendentes de uma divisão podem compor esse trecho. O recuo frontal aplica-se à **aresta inteira**. A perda parcial continua visível na avaliação, e o intervalo canônico `[s0, s1]` permanece intacto.
- **Laterais e fundos.** Arestas de frente têm precedência. Entre as demais, as imediatamente vizinhas de uma frente são laterais, considerando o fechamento do anel. As restantes são fundo. Um lote de esquina pode ficar sem fundo.
- **Frente perdida.** Se uma aresta perde o último trecho que satisfaz a regra de frente e outra aresta ainda tem frente válida, reclassificar pela mesma regra. Se nenhuma aresta tiver frente válida, preservar `NoValidFrontage` e sinalizar que a área está indisponível. Distinguir esse caso de uma área calculada que ficou vazia por causa dos recuos.
- **Via candidata.** Conservar o candidato para diagnóstico. O contato de uma via candidata, por si só, não altera a classificação nem o recuo.

**Aceite.** Cobrir os dois lados do comprimento mínimo e a igualdade, dois apoios contíguos e dois separados por uma lacuna, perda parcial acima do mínimo, perda do último trecho válido, via candidata como único contato, esquina sem fundo e vizinhança entre a última e a primeira aresta. Confirmar a restauração da classificação e dos recuos em Undo/Redo.

[Plano Estratégico, §5.2](../../00-plano-estrategico.md#52-lotes-em-polígono-livre) · [ADR 0010, §§3–4](../../decisoes/0010-lote-territorial-e-contrato-rua-lote.md) · [Decisões U08.4, §2](nota-decisoes-u08-4.md#2-frente-que-atravessa-a-emenda)

## 2. Fonte e status das regras para o marco

**Decisão de escopo aprovada.** Adiar a integração do `zoning.json` para o marco de dados regionais. A fonte normativa e a jurisdição aplicável ainda precisam ser definidas. O arquivo atual do pacote USA é ilustrativo e o projeto ainda não dispõe de um caminho de entrada de dados territoriais que selecione e injete regras regionais de lote. O U08.5 usa temporariamente os valores de teste do Plano Estratégico §5.2 como entrada de `SetbackRules`.

**Rastreabilidade.** Os recuos de **3 m de frente, 1,5 m de lateral e 2 m de fundo** vêm literalmente da linha **“Recuos frente / lateral / fundo”** da tabela **“Regras de lote válido”**, no Plano Estratégico §5.2, **“Lotes em polígono livre”**. A linha “Frente mínima para rua” da mesma tabela registra 5 m de comprimento mínimo e 0,5 m de tolerância de contato. A linha “Não invadir rua nem cruzamento” registra o veto para área de invasão maior que 0,5 m². Esses parâmetros são referências de teste do marco. A regra de área mínima do Plano não ganha aplicação como novo veto neste marco.

Este é o desvio aprovado da leitura literal do relatório consolidado §12, que inclui o pacote USA na entrega, e trata a condição de fonte e status indicada no kickoff §4.1. A integração do pacote é dependência do marco de dados regionais, junto com a definição da fonte normativa e do status do pacote. A persistência no U08.6 não substitui essa decisão. O mesmo desvio consta no Plano Operacional e no relatório de entrega do U08.5.

A avaliação deve identificar o conjunto de parâmetros utilizado. O maior recuo aplicável entra na margem de avaliação do delta conforme o relatório C2 §5.1. A varredura e a busca reversa do U08.4 continuam sendo os mecanismos de descoberta.

[Plano Estratégico, §5.2, tabela “Regras de lote válido”](../../00-plano-estrategico.md#52-lotes-em-polígono-livre) · [Kickoff, §4.1](kickoff-c2.md#41-o-que-bloqueia-o-quê) · [Relatório consolidado, §§5 e 12](00-relatorio-consolidado.md) · [Dados ilustrativos USA](../../../packs/usa/zoning.json) · [Relatório de entrega](../../../../experimentos/c2-u08-5/publicacao-20261217T032237Z/relatorio.md)

## 3. Arredondamento do canto reentrante

**Faixas e centro.** No plano `(x, z)`, usar o contorno canônico anti-horário e a rotação de 90° anti-horária `J(x, z) = (−z, x)`. Em cada aresta de `A` a `B`, com normal interna unitária `n` e recuo `d`, a faixa é o quadrilátero `A, B, B + d·n, A + d·n`. Uma faixa de recuo zero é vazia. Seja `V` o vértice reentrante, `u` a tangente unitária da aresta que chega a `V` e `v` a da que sai. Para um canto reentrante estrito, `det(u,v) < 0`. As normais são `n₀ = J(u)` e `n₁ = J(v)`. O **centro polar** é o próprio `V`. A abertura positiva do setor é `θ = atan2(−det(n₀,n₁), n₀·n₁)`, em radianos, entre zero e π. Em vértices convexos ou colineares, usar somente a união das faixas.

**Curva única.** Sejam `a` e `b` os recuos das arestas que chegam e saem, respectivamente. Para `0 ≤ t ≤ 1`, definir a rotação no sentido horário e o raio por

```text
n(t) = cos(θt)·n₀ − sen(θt)·J(n₀)
r(t) = a + (b − a)(3t² − 2t³)
P(t) = V + r(t)·n(t)
```

As pontas são **`P(0) = V + a·n₀`** e **`P(1) = V + b·n₁`**, exatamente os cantos deslocados das duas faixas em `V`. Como `r′(0) = r′(1) = 0`, as derivadas são `P′(0) = aθ·u` e `P′(1) = bθ·v`. Com recuos positivos, esses vetores dão as tangências às bordas longitudinais das faixas nas duas pontas. Se `a = b > 0`, a mesma equação dá o arco circular de raio `a`. Se um recuo for zero, a ponta desse lado coincide com `V` e a derivada na ponta é nula. A tangência regular permanece na ponta de recuo positivo. Se ambos forem zero, o setor é vazio. O raio é determinado em todo ponto pelos dois recuos e pela função cúbica acima. Não há parâmetro livre ou ajuste visual.

**Amostragem e grade.** Com `Δ = |b − a|` e `M = 6Δ + 3θΔ + θ² max(a,b)`, usar exatamente `N = max(1, ceil(sqrt(M / (8 × 0,00005 m))))` cordas uniformes em `t`, para todo setor com pelo menos um recuo positivo. Como `M` limita a norma da segunda derivada em relação a `t`, o desvio da corda fica limitado a 0,05 mm antes da quantização. Amostrar `t = i/N` para `i = 0, …, N`, usando nas pontas os próprios pontos calculados para as faixas. O setor fecha pelo anel `V, P(0), …, P(1)` e volta a `V`. Aplicar a quantização de coordenadas do `PolygonOps` a 0,1 mm, com empates de meio passo afastados de zero conforme o Clipper2 incorporado. Normalizar faixas e setores como anéis exteriores, remover coincidências consecutivas e a repetição de fechamento na grade, e descartar anéis sem área. A área edificável é o lote menos a união das faixas e dos setores. O limite de amostragem antecede a quantização e não altera os limiares urbanísticos.

**Caso analítico de aceite.** Usar um lote em L com vértices `(0,0), (20,0), (20,10), (10,10), (10,20), (0,20)`. Isolar o canto em `V = (10,10)`, com `a = 2 m` e `b = 4 m`. As outras arestas têm recuo zero apenas neste teste geométrico. Aqui `n₀ = (0,−1)`, `n₁ = (−1,0)`, `θ = π/2`, `P(0) = (10,8)`, `P(1) = (6,10)` e `N = 280`. As tangências seguem para oeste na chegada e para norte na saída. A área original é 300 m² e as duas faixas removem 60 m². O setor tem área `(θ/2) × [a² + a(b − a) + (13/35)(b − a)²]`, ou **7,45006258 m²**. A área edificável analítica é **232,54993742 m²**, com tolerância de **0,005 m²** para o resultado discretizado. Com 2 m dos dois lados, o setor tem área `π m²` e a área edificável é `260 − π m²`. Testar também um lado com recuo zero e a coincidência das pontas com as duas faixas após a quantização.

[Plano Estratégico, §5.2](../../00-plano-estrategico.md#52-lotes-em-polígono-livre) · [Relatório consolidado, §9.3](00-relatorio-consolidado.md#93-recomendação) · [ADR 0010, §2](../../decisoes/0010-lote-territorial-e-contrato-rua-lote.md#2-geometria)

## 4. Fronteiras mantidas

- **Faces de junção.** Continuam participando do veto de invasão. O apoio de frente continua medido na borda da calçada dos trechos de via. Registrar a extensão para faces de junção como pendência.
- **Perfis assimétricos.** Preservar os perfis existentes e registrar a limitação de `HasOuterSidewalk`, que consulta o início da via. Revisar quando um marco tratar diferenças entre as duas pontas e as superfícies de transição.
- **Múltiplos apoios.** Consumir os vínculos canônicos em sessão. A representação no save segue no U08.6.
- **Oráculo e gate misto.** A reconstrução integral reutiliza a linhagem armazenada. O U08.5 deve comparar classificação, recuos e área após cada passo de um teste aleatório que intercale comandos de lote, edições viárias, Undo e Redo. Isso amplia a cobertura da equivalência sem substituir um oráculo independente de linhagem. Registrar a ressalva no relatório e a possibilidade de fortalecê-lo junto à persistência no U08.6.

[Decisões U08.4](nota-decisoes-u08-4.md) · [ADR 0008, §5](../../decisoes/0008-persistencia-territorial.md#5-lotes-e-representação-canônica-das-frentes-seção-lots-versão-1)
