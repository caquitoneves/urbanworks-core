# 0011 — LOTS v2: persistência dos apoios por subintervalo

**Data:** 2026-12-17. **Situação:** aprovado no U08.6, incluindo a regra de união com apoios ambíguos. **Base:** `8220b39`.

Este ADR complementa o ADR 0008. Substitui a versão e o esquema da seção `LOTS` e explicita a política de abertura territorial. Os demais contratos de persistência do ADR 0008 se aplicam.

[ADR 0008](0008-persistencia-territorial.md) · [ADR 0010](0010-lote-territorial-e-contrato-rua-lote.md) · [Decisões U08.4](../propostas/c2-fundacao-territorial/nota-decisoes-u08-4.md) · [Decisões U08.5](../propostas/c2-fundacao-territorial/nota-decisoes-u08-5.md)

## 1. Esquema binário de LOTS v2

Aplicar os mesmos tipos do ADR 0008. Inteiros em *little endian*, `double` IEEE 754 binary64, sem preenchimento. O esquema abaixo define todos os bytes da seção, na ordem de gravação.

| Nível | Campo | Tipo | Regra |
|---|---|---|---|
| Seção | `nextLotId` | `int64` | Positivo, menor que `Int64.MaxValue` e maior que todos os IDs de lote ativos. Preservar mesmo com zero lotes. |
| Seção | `lotCount` | `uint32` | Número de registros de lote. |
| Lote | `lotId` | `int64` | Positivo. Lotes em ordem estritamente crescente de ID. |
| Lote | `vertexCount` | `uint32` | Número de vértices do contorno. |
| Lote | `vertices` | `vertexCount` pares de `double` | X seguido de Z, na ordem do contorno canônico. |
| Lote | `frontageCount` | `uint32` | Número de frentes canônicas neste lote. Pode ser zero. |
| Frente | `edgeIndex` | `uint32` | Índice da aresta no contorno canônico. Frentes ordenadas por `(edgeIndex, s0)`. |
| Frente | `s0`, `s1` | Dois `double` | Intervalo canônico original em metros, na direção da aresta. |
| Frente | `roadId` | `int64` | ID da referência canônica. Preservá-lo mesmo quando a frente tenha vários apoios ou tenha perdido contato. |
| Frente | `bindingCount` | `uint32` | Número de vínculos por subintervalo. Mínimo 1, inclusive em frente totalmente perdida. |
| Vínculo | `start`, `end` | Dois `double` | Limites em metros na mesma aresta e orientação de `s0` e `s1`. |
| Vínculo | `supportRoadId` | `int64` | Via de apoio atribuída pela linhagem, ou último ID de apoio conhecido. |
| Vínculo | `kind` | `uint8` | `0` = atribuição determinada. `1` = atribuição inconclusiva, com o último ID conhecido preservado. Qualquer outro valor recusa. |

Depois do cabeçalho da seção, cada lote contém seus vértices e suas frentes completas. Cada frente contém imediatamente seus `bindingCount` vínculos de **25 bytes** antes da próxima frente. Uma seção sem lotes ocupa **12 bytes**. Vale a validação de limites do ADR 0008 §§3, 5 e 6. Os limites provisórios do ADR 0008 continuam sujeitos à calibração prevista no U08.6. A quantidade de vínculos não tem novo limite por frente. O leitor deve verificar contagens, multiplicações, deslocamentos e bytes restantes dentro do tamanho admitido da seção antes de alocar, e consumir a seção por inteiro.

**Forma canônica.** Frentes de uma mesma aresta não se sobrepõem. Exigir `0 ≤ s0 < s1 ≤ comprimento(aresta)`. Os limites dos vínculos subdividem `[s0,s1]` em faixas contíguas. A primeira começa em `s0`, cada faixa termina onde a próxima começa e a última termina em `s1`, com igualdade exata em binary64. Uma faixa de apoio determinado contém um único vínculo. Faixas determinadas não se sobrepõem. Uma faixa de atribuição ambígua contém um ou mais vínculos com `kind = 1`, todos no mesmo subintervalo, ordenados por `supportRoadId` estritamente crescente. Assim, dois apoios distintos podem se sobrepor na mesma faixa ambígua. Uma lacuna de apoio resultante da compensação da divisão é representada por sua faixa ambígua quando os apoios são incompatíveis, e não por ausência de bytes na partição. Cada vínculo tem comprimento positivo. A semântica é início inclusivo e fim exclusivo, salvo a faixa final, que inclui `s1`. Faixas adjacentes com o mesmo conjunto de IDs e tipo são coalescidas. `bindingCount` conta todos os vínculos, inclusive os sobrepostos na mesma faixa ambígua. O leitor aceita essa representação e a regrava byte a byte. Recusa interseções fora desse caso, lacunas sem representação, intervalos não finitos, zero negativo e formas fora da ordem canônica.

**União de frentes na operação de lote.** Quando a união reconcilia intervalos de frentes, apoios com o mesmo ID, contato e estado de ambiguidade são compatíveis. Coalescer pela união, inclusive sobreposições e lacunas toleradas da divisão. Para uma lacuna tolerada, considerar as pontas que vieram das extremidades das arestas de peças distintas, sem uma aresta predecessora sobre o trecho aberto. A operação de união já valida geometricamente a cobertura. Intervalos intencionalmente sem frente em uma aresta existente continuam separados. Em conflito, subdividir nas fronteiras da região de sobreposição ou lacuna e marcar essa região ambígua. Para o mesmo ID com conflito de contato, emitir um vínculo ambíguo. Para IDs distintos, emitir um vínculo ambíguo sobreposto por ID. A avaliação conserva esses IDs como candidatos ao apoio no diagnóstico e nenhum deles é confirmado por proximidade. O `roadId` da referência resultante é o da frente mais à esquerda no sentido canônico, com menor ID em empate. A tolerância de `SplitLot` permanece a mesma. O contato medido só distingue compatibilidade durante a união e continua fora do arquivo.

**IDs e perda.** Aplicar aos dois campos de ID de via a mesma regra do ADR 0008 §5.3: `1 ≤ id < nextRoad` da rede carregada. Um ID nessa faixa que esteja ausente em `NETW` é preservado. Um vínculo determinado para uma via ausente reabre como perdido. Para uma via presente, a abertura mede contato apenas com a via vinculada e deriva quais trechos estão apoiados ou perdidos. Um vínculo inconclusivo permanece inconclusivo e conserva seu ID mesmo que haja outra via próxima. Assim, os apoios perdidos permanecem representados por seus intervalos e identidades, enquanto os estados medidos continuam derivados conforme o ADR 0008 §7. Via próxima sem vínculo só gera candidata.

## 2. Reabertura, versões e legado

**Escrita.** Preservar o *magic* `UWS1`, versão do contêiner **1**, `flags = 0`, tabela, ordem das seções, hashes e escrita atômica do ADR 0008. As versões na tabela são `NETW = 1`, `TERR = 1` e **`LOTS = 2`**, inclusive quando `LOTS` está vazia. O aumento é de esquema de seção.

**Leitura de LOTS v1.** Propor recusa explícita de qualquer `UWS1` com `LOTS` v1, inclusive vazia, com diagnóstico que identifique a seção, a versão recebida e a esperada. O branch oficial ainda não gravou `UWS1` em produção, e UWR1–UWR6 nunca gravaram lotes. Um eventual arquivo `LOTS` v1 de protótipo poderia conter só um ID por frente, insuficiente para reconstruir apoios omitidos. Uma migração futura dependerá de uma fonte autoritativa capaz de suprir esses vínculos. Versões de seção desconhecidas também são recusadas.

**Round-trip.** O gravador serializa o estado confirmado, incluindo o contador, a referência canônica e os vínculos persistíveis da sessão (`AssessedFrontage.Lineage`). Na abertura, validar `NETW`, `TERR` e `LOTS` e hidratar todos os lotes e vínculos em um estado isolado. Recalcular contato, diagnósticos, classificação, recuos, área edificável, selo e índices a partir das referências lidas, da rede e das mesmas regras de avaliação. Durante a hidratação, preservar `edgeIndex`, `s0`, `s1`, `roadId`, a partição, os IDs vinculados e a marca de inconclusão. A abertura não é uma edição viária e não aplica nova linhagem nem muda a referência. Só publicar a sessão depois da validação integral.

Comparar os bits dos campos persistidos e a representação semântica das avaliações com a sessão antes da gravação, sob o mesmo catálogo, terreno, regras e versão do avaliador. Abrir e salvar novamente sem alterações deve reproduzir todos os bytes do `UWS1`. A pilha de Undo/Redo começa vazia após abrir. Avaliações, caches, históricos de comandos e genealogias das vias e dos lotes continuam fora do arquivo, conforme os ADRs 0008 e 0010.

**Oráculo.** A reconstrução integral a partir dos vínculos decodificados verifica reabertura e avaliação. A comparação sozinha não é uma reconstrução independente da linhagem. O U08.6 deve avaliar um replay independente para testes, alimentado por operações originais e suas identidades, com casos dirigidos cujo mapa esperado seja fixado antes da leitura. Esse replay de teste não introduz histórico de edição no formato de produção.

**UWR1–UWR6.** Aceitar todos os legados pelo leitor de rede existente. Abrir com `FlatTerrain(0)`, greide preservado, zero lotes e `nextLotId = 1`. Ao salvar em `UWS1`, a carga `NETW` é a reserialização pelo gravador vigente e inclui o hash da própria rede. Testar equivalência semântica em todas as variantes. Para UWR1 sem rotatórias e UWR6, demonstrar também igualdade byte a byte do `NETW` com o original; UWR2–UWR5 são normalizados conforme o ADR 0008 §10.1.

## 3. Admissão e saneamento

**Política: recusar a admissão com invasão preexistente acima do limite.** Na abertura de um território ou de uma fixture territorial, executar a validação estrutural e a avaliação integral antes de ativar o estado. Aplicar a mesma regra de invasão do U08.4/U08.5, incluindo as faces de junção e o limiar de teste vigente de **0,5 m²**, com comparação estrita. Retornar diagnóstico por lote, com área e localização do conflito, em ordem de `LotId`. Preservar a sessão vigente e o arquivo original.

**Referência a via removida.** Um `roadId` no espaço válido `1 ≤ roadId < nextRoad` que esteja ausente em `NETW` é admitido e a frente que dependia desse apoio abre como perdida, conforme o U08.4. A recusa por ID de via inválido aplica-se somente a IDs fora desse espaço. Para uma frente com múltiplos apoios, a perda se aplica ao subintervalo da via removida e a avaliação conserva os demais vínculos. As atribuições inconclusivas seguem o tratamento do §1.

O saneamento é uma correção explícita da fonte territorial, em separado. O responsável fornece uma nova entrada corrigida, por exemplo com contorno revisto ou exclusão expressa na origem, e repete a admissão completa. Preservar IDs e contador dos lotes remanescentes. O leitor não desloca, recorta nem elimina lotes para fazer a abertura passar. O teste do U08.6 deve construir a entrada inválida e a corrigida, demonstrando a recusa da primeira e a aceitação da segunda. A política preserva I4 desde a primeira revisão ativa e dispensa uma sessão inválida com bloqueios especiais ou uma ferramenta de reparo no U08.7. Legados UWR sem lotes continuam no fluxo de compatibilidade.

**Sobreposição lote × lote.** Preservar as tolerâncias aprovadas do ADR 0010. O teste por par e o teste pelo perímetro total da divisão têm limites diferentes. Por exemplo, dividir um lote de 20 × 10 m em peças de 10,001 × 10 m e 10 × 10 m que se sobrepõem por 1 mm produz 0,01 m² de interseção. O limite por par é 0,0080002 m² e o limite da divisão é 0,0140002 m². Como `LOTS` v2 registra o estado confirmado e não o histórico da operação que o produziu, o leitor aplica as regras estruturais por lote e o veto rua × lote. Ele não introduz um veto lote × lote por par que possa recusar um resultado admitido pelo critério da divisão.

**Invariante de aceite.** Estados produzíveis pela API são admissíveis na reabertura; a admissão não pode ser mais estrita que os comandos que produzem o estado. Se um split legítimo produzir um estado que a reabertura recusa, corrigir a admissão para respeitar o critério da operação e manter o contrato de `SplitLot`.

## 4. Normalização nos comandos de frente

**Comando.** Em `CreateLot` e nos caminhos de comando que produzam um novo intervalo, validar finitude e índice e calcular `L` pela mesma função de comprimento canônico. Quando `s1 > L`, calcular a diferença absoluta em metros `excedente = s1 − L` em IEEE 754 binary64 e compará-la diretamente com a constante binary64 `1e-9`, usando `excedente <= 1e-9`. A comparação usa um limite fixo em metros, independente do comprimento da aresta. Dentro do limite, **inclusive na igualdade**, armazenar `s1 = L` antes de validar comprimento positivo, ordem, sobreposição e partição. Um excedente maior recusa o comando. Em uma aresta onde a igualdade exata não seja representável, testar o maior valor representável aceito e o representável seguinte, além da igualdade na própria regra de limite.

**Leitura e justificativa.** A tolerância é conveniência da API durante a edição, quando um cálculo pode produzir um pequeno excedente. A persistência é um contrato estrito: comparar o `s1` decodificado diretamente com `L` e recusar qualquer `s1 > L`, inclusive um excedente de até `1e-9` m. Assim, o arquivo guarda somente o valor canônico produzido pelo comando e o leitor nunca corrige um intervalo gravado.

## 5. Evidências requeridas para aceite

- Round-trip com múltiplos descendentes, um descendente com o ID original, perda parcial, perda total, via de reposição apenas candidata e vínculo inconclusivo. Comparar campos canônicos, subintervalos, apoios, avaliações e bytes regravados. Exercitar duas gravações independentes do mesmo estado confirmado.
- Teste misto com edições de vias e lotes, Undo/Redo durante cada sessão e reaberturas intercaladas. Conferir reconstrução integral após cada reabertura e manter separada a verificação independente de linhagem.
- Gate dirigido de round-trip de split: criar lote original e lote vizinho, confirmar pela API uma divisão cujas peças encostam no vizinho dentro da tolerância da operação e exercitar a fronteira em que a validação isolada por par seria mais estrita. Salvar, reabrir e regravar. Conferir contornos canônicos, IDs, contador, avaliações e bytes. Qualquer recusa da reabertura nesse cenário falha no gate e exige correção na admissão.
- Gate dirigido de split seguido de união com apoios compatíveis, e de split seguido de edição viária que altera um apoio e união com apoios incompatíveis. A reabertura deve preservar a ambiguidade, os IDs candidatos e os bytes regravados. Cobrir sobreposição, lacuna tolerada e conflito de contato no mesmo ID.
- Compatibilidade com UWR1–UWR6; recusa de `LOTS` v1; recusa de registros malformados com hashes recalculados; contadores vazios, lotes encerrados e restauração de save anterior. Cobrir seção ausente, `bindingCount` inválida, ordem, partições, IDs, estados e limites numéricos.
- Recusa e saneamento explícito na origem, testes de fronteira de invasão, normalização no comando e recusa estrita na abertura. Demonstrar falhas simuladas na publicação atômica em Windows/NTFS sem danificar o save anterior.
- Suíte .NET e PlayMode. Registrar a contagem de avisos por comparação com `8220b39`. A referência do U08.5 na Unity 6000.7.0f1 teve 24 avisos distintos, todos herdados de `99d1ec2`, zero novos. PlayMode 1/1.
