# 0008 — Persistência territorial: contêiner de save, lotes e terreno

**Data:** 2026-12-15 · **Situação:** aceita, **condicionada à revisão do ADR 0002** (ver "Condição")

> **Nota de situação · 16/12/2026.** A condição abaixo foi **satisfeita** pela [revisão do ADR 0002 de 16/12/2026](0002-terreno-real.md#revisão-de-16122026--terreno-natural-greide-de-projeto-e-conexão). Essa revisão confirma os três pontos:
> - terreno natural em `TERR`;
> - greide de projeto gravado em `NETW`, nunca recalculado pelo terreno;
> - legados como `FlatTerrain(0)`.
>
> O conteúdo deste ADR não foi alterado e continua sem autorizar implementação. O U08.6 depende de autorização própria. Registro do marco U08.0, coerente com o [índice](README.md) e com o [ADR 0010](0010-lote-territorial-e-contrato-rua-lote.md).

> **Aplicação na Unity.** Vale para a base Unity ([ADR 0006](0006-unity.md)). Registrado na pasta de desenvolvimento a partir da [proposta](../propostas/c2-fundacao-territorial/adr-proposta-persistencia-territorial.md), revisão 6 com ajustes finais, aprovada formalmente pelo responsável em 15/12/2026.

## Condição

A aceitação depende da revisão do [ADR 0002](0002-terreno-real.md). Três pontos precisam ser compatibilizados:
1. **Terreno natural:** o `ITerrain` representa o solo natural, salvo na seção `TERR` (§4).
2. **Greide de projeto:** as alturas e inclinações das vias são decisão de projeto, gravadas na rede (`NETW`) e nunca recalculadas nem reinterpretadas pelo terreno. O ADR 0002 §1 e o Plano Estratégico §4 dizem hoje que o perfil da rua é "calculado a partir do terreno".
3. **Comportamento legado:** arquivos UWR1 a UWR6 abrem como `FlatTerrain(0,0)`, com o greide gravado intocado (§4 e §10.1).

Enquanto a revisão do ADR 0002 não confirmar esses pontos, a semântica do terreno (§4) não é definitiva. As demais decisões deste ADR valem desde já.

## Escopo da aprovação

- Aprova a direção e os contratos de persistência territorial.
- **Não autoriza implementação.** O marco U08.6 (persistência territorial) depende de autorização própria, com escopo, testes e critérios de aceitação próprios.
- Não autoriza alteração de código, testes, migração de saves nem mudança em arquivos de produção.
- Os limites numéricos marcados como provisórios são definidos antes de a implementação depender deles e calibrados no U08.6.

## Histórico da proposta

Seis revisões, em 15/12/2026:
- **1:** contêiner seccionado;
- **2:** alinhamento à revisão 2 do relatório de C2 e análise de impacto P1 × P2;
- **3:** integridade, frentes canônicas, terreno, validação estrutural e gravação atômica;
- **4:** formato binário das seções, regras numéricas, migração de UWR, escopo da identidade e durabilidade;
- **5:** versão de `NETW`, regra de `roadId`, intervalo sem tolerância, número de seções;
- **6:** prova do alocador, seções obrigatórias, determinismo e testes de `nextLotId`; ajustes finais na fronteira da tolerância e no alcance da prova.

**Relacionado:** [relatório consolidado de C2](../propostas/c2-fundacao-territorial/00-relatorio-consolidado.md), seções 4, 5 e 7; ADR 0002 §3; [ADR 0003](0003-desempenho-e-escalabilidade.md); Sistema 02 §4 e §11; Sistema 03 §4.3 e §13; Plano Estratégico §4 e §5.5.

## Contexto

- A rede é salva por `NetworkSnapshot` num binário com SHA-256 e limite de 64 MiB. O formato evoluiu por números mágicos encadeados (UWR1 a UWR6).
- **Regra de integridade da UWR, conferida no código** (`NetworkSnapshot.cs`, linhas 64–67 e 73–79): o SHA-256 é calculado sobre todos os bytes que o precedem e gravado nos 32 bytes finais. A leitura recalcula sobre `tamanho − 32` bytes e compara.
- **Gravação atual** (`Client/NetworkFile.WriteAtomic`): grava num arquivo temporário no mesmo diretório e substitui com `File.Replace` (ou `File.Move`). Não força a gravação em disco e não verifica o temporário antes da troca.
- **Restrição permanente:** não alterar a UWR1 nem criar persistência nova sem ADR.
- C2 precisa persistir lotes. O ADR 0002 §3 exige que o terreno seja salvo.

## Problema

Como acrescentar o território (lotes e terreno), agora e a cada fase, sem:
- multiplicar as variantes de um formato monolítico;
- alterar os bytes da UWR1;
- acoplar a versão da rede à versão de cada domínio;
- gravar derivados que depois divergem do cálculo;
- arriscar o save anterior durante a gravação?

## Decisão

### 1. Contêiner `UWS1`: estrutura exata

**Convenções binárias, válidas para o contêiner e para todas as seções** (exceto o interior de `NETW`, que segue o formato UWR):
- inteiros *little endian*; `uintN` sem sinal; `int64` com sinal em complemento de dois;
- `double` é IEEE 754 binary64, *little endian*, sujeito às regras numéricas do §5.2;
- não há texto livre nas seções `TERR` e `LOTS` da versão 1.

| Bloco | Posição | Conteúdo |
|---|---|---|
| Cabeçalho | 0 | *magic* `UWS1` (4 bytes ASCII: `55 57 53 31`) |
| | 4 | versão do contêiner (`uint16` = 1) |
| | 6 | `flags` (`uint16`, deve ser 0 na versão 1) |
| | 8 | `sectionCount` (`uint32`) |
| Tabela | 12 | `sectionCount` entradas de 24 bytes: identificador (4 bytes ASCII), versão do esquema (`uint32`), deslocamento (`uint64`), tamanho (`uint64`) |
| Seções | logo após a tabela | dados das seções, **contíguos e na ordem da tabela** |
| Rodapé | `tamanho − 32` | SHA-256 de 32 bytes |

**Regras de layout:**
- a primeira seção começa exatamente em `12 + 24 × sectionCount`;
- cada seção seguinte começa exatamente onde a anterior termina;
- a última termina exatamente em `tamanho − 32`;
- não há lacunas nem preenchimento;
- **ordem canônica e determinística:** `NETW`, `TERR`, `LOTS`. O gravador (P1) grava **sempre as três**, mesmo com terreno plano e zero lotes. O leitor recusa seções fora dessa ordem;
- **Determinação dos bytes:** a ordem das seções, dos lotes e das frentes é determinística por definição. A determinação da carga `NETW` depende do `NetworkSnapshot.Save`:
  - as rotatórias e as chaves dos grafos são gravadas em ordem crescente (conferido no código);
  - as vias são gravadas na ordem da lista da rede, que o Undo restaura e que integra o estado lógico.
  
  A afirmação "o mesmo estado lógico produz os mesmos bytes" é **hipótese a verificar** pelo critério 14. Se aparecer diferença em `NETW`, a origem é investigada antes de afirmar o determinismo. O código de produção não é alterado por antecipação.
- **Duas propriedades distintas:**
  - **determinismo da serialização:** duas serializações independentes do mesmo estado (mesma ordem da lista de vias) produzem os mesmos bytes. **É a exigida nesta versão.**
  - **estabilidade entre históricos:** estados semanticamente equivalentes, alcançados por sequências diferentes de operações, produzem os mesmos bytes. É mais forte, **não é exigida** (a ordem da lista de vias integra o estado lógico) e pode ser avaliada no futuro.
  
  O relatório do critério 14 declara qual das duas foi efetivamente testada.

**Versão de esquema por seção na versão 1:** `NETW` = 1, `TERR` = 1, `LOTS` = 1. O `schemaVersion` de `NETW` descreve o **envelope da seção** (uma carga UWR completa, com o hash dela). A variante interna da rede (UWR1 a UWR6) fica exclusivamente no cabeçalho da própria carga UWR.

### 2. Integridade

- O SHA-256 do rodapé cobre **todos os bytes de 0 até `tamanho − 33`**, ou seja, tudo o que precede o rodapé. É a mesma convenção da UWR, agora declarada.
- Na leitura, o hash é conferido **antes** de qualquer interpretação de seção.
- Um arquivo com hash divergente é recusado.
- **Dois níveis de integridade:** a seção `NETW` contém a carga UWR completa, **inclusive o hash interno dela**, e é validada pelo `NetworkSnapshot` como hoje. O hash do contêiner protege o arquivo; o da UWR protege a carga da rede de forma independente.
- O hash detecta corrupção acidental. Não é assinatura nem proteção contra edição intencional, como já acontece na UWR.

### 3. Validação estrutural (recusa explícita, sem estado parcial)

O leitor valida o arquivo inteiro antes de construir qualquer estado. Qualquer falha recusa o arquivo com motivo, sem carregar parcialmente rede, terreno ou lotes.

| Verificação | Regra |
|---|---|
| Tamanho mínimo e máximo | ≥ 193 bytes: cabeçalho (12) + três entradas de tabela (72) + carga UWR mínima aceita pelo `NetworkSnapshot` (56 = 24 + hash de 32) + `TERR` (9) + `LOTS` vazia (12 = `nextLotId` 8 + `lotCount` 4) + rodapé (32). Máximo: limite do contêiner (proposta: 256 MiB, provisório, a calibrar no U08.6) |
| *Magic*, versão e `flags` | `UWS1`, versão conhecida, `flags` = 0 |
| `sectionCount` | exatamente 3 na versão 1, e a tabela cabe no arquivo (aritmética verificada contra estouro) |
| Deslocamento e tamanho | `offset + length` calculado com aritmética verificada; dentro de `[início dos dados, tamanho − 32]` |
| Contiguidade | cada deslocamento é igual ao fim da seção anterior; a última termina em `tamanho − 32` (isso exclui sobreposição e lacuna) |
| Identificadores | só os conhecidos (`NETW`, `TERR`, `LOTS`); **desconhecido = recusa**; **duplicado = recusa** |
| Obrigatórias | **`NETW`, `TERR` e `LOTS` obrigatórias em `UWS1` versão 1.** O gravador P1 sempre grava as três; um `UWS1` sem alguma delas não foi produzido por ele e é recusado. A ausência de território só existe em arquivos UWR1 a UWR6 (§5.1) |
| Ordem | `NETW`, `TERR`, `LOTS`; qualquer outra ordem recusa |
| Versões de esquema | só as suportadas por seção |
| Limite por seção | `NETW` ≤ 64 MiB (o limite atual da UWR); as demais conforme o esquema, verificado antes de alocar memória |
| Conteúdo | cada seção é interpretada por completo; sobra de bytes ou leitura além do fim recusam o arquivo |

**Seções opcionais ou ignoráveis:** não existem na versão 1. Uma classificação de seções obrigatórias e opcionais pode ser introduzida no futuro, com versão nova do contêiner, se houver necessidade.

### 4. Terreno: semântica da seção `TERR`

**Três conceitos distintos:**

| Conceito | Onde vive | Natureza |
|---|---|---|
| Terreno natural | `TERR` (`ITerrain`) | dado do mundo |
| Greide de projeto | `NETW` (alturas e inclinações das vias) | decisão de projeto da via |
| Corte, aterro e declividade de lote | calculados | derivados, nunca gravados |

#### 4.1 Esquema binário `TERR` versão 1 (tamanho fixo de 9 bytes)

| Campo | Tipo | Regra |
|---|---|---|
| `kind` | `uint8` | 1 = `Flat`; outros valores recusam |
| `height` | `double` | finito; regras do §5.2; \|height\| ≤ 1,0 × 10⁴ m |

Um tamanho de seção diferente de 9 bytes recusa o arquivo.

**Significado de `height`:** elevação constante do terreno natural, em metros, no mesmo eixo vertical e na mesma referência das alturas de greide gravadas na rede (o eixo Y do mundo, com o zero vertical do recorte local).

**Regras:**
- A seção `TERR` **nunca** altera nem reinterpreta o greide gravado em `NETW`.
- Mudar o terreno não move vias; só altera grandezas derivadas.
- **Arquivos UWR1 a UWR6:** o terreno é `FlatTerrain(0,0)`, que é a convenção implícita atual (chão em y = 0, greides padrão em 0). A rede carregada não muda. Em `UWS1`, a seção `TERR` é obrigatória (§3).
- **Equivalência com o comportamento atual:** não é presumida. É critério a demonstrar no U07.0 e no U08.6 (§11).
- **Dependência documental:** a separação entre terreno natural e greide de projeto depende da revisão do ADR 0002 oficial (relatório C2, §10.4). Este ADR não a decide sozinho; registra a semântica que adotará se ela for aprovada.

### 5. Lotes e representação canônica das frentes (seção `LOTS` versão 1)

#### 5.1 Esquema binário `LOTS` versão 1

| Campo | Tipo | Regra |
|---|---|---|
| `nextLotId` | `int64` | §6 |
| `lotCount` | `uint32` | ≤ 1.000.000 e compatível com o tamanho da seção (verificado antes de alocar) |
| Para cada lote, em ordem **estritamente crescente** de `LotId`: | | |
| `lotId` | `int64` | ≥ 1 e < `nextLotId` |
| `vertexCount` | `uint32` | 3 ≤ n ≤ 4.096 |
| `vertices` | n × (`double` X, `double` Z) | forma canônica (abaixo); regras do §5.2 |
| `frontageCount` | `uint32` | ≤ `vertexCount` × 64 |
| Para cada frente, em ordem crescente de (`edgeIndex`, `s0`): | | |
| `edgeIndex` | `uint32` | < `vertexCount` |
| `s0`, `s1` | `double` | §5.2; `0 ≤ s0 < s1 ≤ comprimento(aresta)`, **sem tolerância**; portanto também `s0 < comprimento(aresta)` |
| `roadId` | `int64` | §5.3 |

- **Seção vazia × ausência de território:**
  - em `UWS1`, a seção `LOTS` é obrigatória. Com `lotCount = 0`, representa um território sem lotes ativos **e guarda o contador**, inclusive quando houve lotes encerrados (`nextLotId` > 1);
  - a ausência de dados territoriais só existe em **saves legados UWR1 a UWR6**, que representam uma rede **sem nenhum histórico territorial**. Só nesse caso o estado inicial é `nextLotId` = 1 sem lotes;
  - ao salvar um save legado como `UWS1`, a seção `LOTS` é gravada com esse estado inicial. Isso é seguro porque um arquivo UWR nunca conteve lotes;
  - um save que já teve lotes, mesmo todos encerrados, nunca perde o contador.
- O tamanho da seção deve ser exatamente o consumido pela leitura.

**Forma canônica do contorno**, a mesma em memória e no arquivo, aplicada por todo comando de lote, e não só ao salvar:
1. **Validade prévia:** polígono simples, sem vértices repetidos nem consecutivos coincidentes e com área positiva acima do limite.
2. **Orientação:** a área com sinal pela fórmula do laço sobre (X, Z), `Σ (Xᵢ·Zᵢ₊₁ − Xᵢ₊₁·Zᵢ) / 2`, é positiva. Se for negativa, a ordem dos vértices é invertida.
3. **Vértice inicial:** o lexicograficamente menor, comparando X e, em empate, Z, por igualdade exata de `double`. Num polígono simples sem vértices repetidos, ele é único.
4. **Arestas:** a aresta `i` vai do vértice `i` ao vértice `(i + 1) mod n`.

**Intervalo da frente:**
- `s0` e `s1` são **metros acumulados ao longo da aresta**, a partir do vértice `i` em direção ao vértice `i + 1`;
- o sentido positivo é o da aresta;
- `0 ≤ s0 < s1 ≤ comprimento(aresta)` exatamente, com o comprimento calculado pela fórmula do §5.2;
- **normalização só nos comandos:** quando um cálculo produzir `s1` acima do comprimento com **excesso ≤ 1,0 × 10⁻⁹ m** (inclusive o valor exato de 1,0 × 10⁻⁹ m), o comando ajusta para o comprimento, de forma explícita e testada. Com excesso > 1,0 × 10⁻⁹ m, o comando é recusado. O arquivo nunca guarda valores fora do intervalo, e a leitura não corrige nada;
- metros, e não parâmetro normalizado, porque as tolerâncias do jogo são em metros (frente mínima de 5 m, 0,5 m de contato).

**Edição de vértices (U08.3):** todo comando que altera o contorno recalcula a forma canônica e **remapeia** os índices e intervalos das frentes no mesmo comando, com teste próprio. A remoção de uma aresta que tinha frente faz a frente ser registrada como encerrada no histórico do comando.

#### 5.2 Regras numéricas para `double`

Aplicam-se a coordenadas, intervalos e altura, em memória (todo comando) e no arquivo.
- **Finitude:** `NaN` e infinitos recusam.
- **Zero canônico:** `−0,0` é normalizado para `+0,0` pelos comandos. No arquivo, o padrão de bits de `−0,0` recusa, por não estar em forma canônica.
- **Limites:** \|X\|, \|Z\| ≤ 1,0 × 10⁷ m. Com esses limites, produtos, somas da fórmula do laço e comprimentos de aresta permanecem finitos.
- **Comprimento de aresta, fórmula única:** `dx = Xᵢ₊₁ − Xᵢ`, `dz = Zᵢ₊₁ − Zᵢ`, `comprimento = Math.Sqrt(dx·dx + dz·dz)`. Só operações IEEE de arredondamento correto; `hypot` e equivalentes não são usados. A mesma função serve aos comandos, à gravação e à leitura, para que o limite do intervalo seja reproduzível.
- **Limites estruturais**, diferentes das regras de jogo (área mínima de 125 m², frente mínima de 5 m), que vêm do pacote regional:
  - área do polígono ≥ 1,0 × 10⁻⁶ m² (1 mm²);
  - cada aresta ≥ 1,0 × 10⁻⁶ m.
- **Comparações exatas** (vértice inicial, igualdade de vértices) usam os valores já normalizados, então `+0,0` e `−0,0` nunca coexistem.

#### 5.3 Validade de `roadId`

- `roadId ≥ 1` e `roadId < nextRoad` da rede carregada em `NETW`; fora disso, o arquivo é **recusado**.
- **Demonstração pelo código do alocador** (base `9542f5d` mais as alterações do M4.5):
  1. **Só dois pontos emitem IDs novos:** `RoadConnections.cs:144` (`id++`, com `id` iniciado em `nextRoad` na linha 66) e `SegmentTopology.cs:105` (`nextRoad`). Todas as outras construções de `PhysicalRoad` usam o ID de uma via existente: `GroupMove.cs:47`, `RoadReshape.cs:24`, `RoadRevision.cs:20`, `RoundaboutEdit.cs:132`, `SegmentTopology.cs:65, 104, 187`, `Sketchbook.cs:200, 229`. Só a leitura de arquivo usa IDs lidos (`NetworkSnapshot.cs:117`).
  2. **Os primeiros `Before.Length` itens de `After` são sempre vias existentes, na ordem de `Before`:**
     - `Apply` (`Sketchbook.cs`, laço sobre `existing`) executa `roads[slots[road.Id]] = road` para esses itens; um ID novo ali lançaria exceção no `Commit`, nunca passaria em silêncio;
     - em `RoadConnections`, cada via de `before` gera exatamente um trecho que reaproveita o ID (`reuse = i == 1 && original != 0`), na ordem de `before`. A via em criação tem `original = 0` e nunca reaproveita;
     - os IDs novos vão para `additions`, anexadas ao fim de `After`.
  3. **Vias removidas não entram em `Before`:** vão na lista separada `Removed`, usada só pela fusão (`SegmentTopology.cs:188`) e pela remoção (`RoadRevision.cs:35`). Nenhuma das duas cria vias.
  4. **Logo, no `Commit`, `After.Count − Before.Length` é exatamente o número de IDs novos**, e eles são contíguos, a partir de `nextRoad`. O `Sketchbook.cs:356` avança o contador por essa quantidade.
     - **Alcance da prova:** no modelo atual, toda via que recebe um ID novo durante a construção de uma `Change` permanece em `After` como adição. As remoções de vias preexistentes ficam separadas em `Removed`. Por isso a diferença corresponde ao número de IDs novos emitidos.
     - **Para operações futuras:** uma operação que permita criar e descartar uma via dentro da mesma `Change` (antes de ela entrar em `After`) deverá preservar essa propriedade ou rever o mecanismo de avanço de `nextRoad`. O critério 15 transforma a propriedade em invariante testável, sem depender só da leitura do código atual.
  5. **Propostas não consomem IDs:** a alocação usa variáveis locais (`id`, `next`). O contador só muda no `Commit`. Uma proposta cancelada ou descartada não altera nada, e uma proposta obsoleta é recusada (`change.Version != Revision`), então duas propostas nunca confirmam IDs sobrepostos.
  6. **Undo, Redo e nova edição:** Undo e Redo só reaplicam (`Apply`) e nunca alteram o contador. O Redo devolve os mesmos IDs, já contados. Uma edição nova depois de um Undo descarta o ramo (`history.RemoveRange`) e aloca a partir do contador, que não recuou. Os IDs do ramo descartado nunca reaparecem.
  7. **Leitura:** o arquivo restaura `nextRoad`, e cada via lida exige `roadId < nextRoad` e unicidade (`NetworkSnapshot.cs:103`).
  
  Portanto, todo valor em `[1, nextRoad)` foi emitido em algum momento, sem reserva nem salto **sem emissão**.
- **Limite da garantia:** "emitido" não significa "existiu na linha persistida". IDs de um ramo descartado (Undo seguido de uma edição nova) foram emitidos e nunca aparecem no save. Isso não exige registro adicional: uma frente que aponte para um ID assim é tratada como perdida.
- **Invariante a preservar:** o alocador deve continuar sem reservar nem saltar valores sem emissão. Um teste do U08.6 confere a sequência de emissões numa série de operações. Se o alocador mudar, esta regra precisa ser revista (ou criado um registro de IDs emitidos).
- Um ID válido que não existe mais na rede (via removida) **não recusa**: a frente abre como **perdida**, com diagnóstico, nunca como válida (relatório §5.4).

#### 5.4 Validação na leitura

Falha recusa o arquivo, salvo o último item:
- o contorno é válido (item 1) e **já está em forma canônica**: não é normalizado em silêncio, porque um arquivo fora da forma canônica indica corrupção ou gerador defeituoso;
- `edgeIndex < n`; `0 ≤ s0 < s1 ≤ comprimento(aresta)` exatamente (§5.1 e §5.2);
- as frentes de uma mesma aresta estão em ordem crescente e não se sobrepõem;
- `LotId`s são únicos, positivos e em ordem crescente;
- todas as regras do §5.1, do §5.2 e do §5.3;
- `roadId` válido mas inexistente na rede: a frente abre como perdida (§5.3).

### 6. Identidade, contador e linhagem

- `LotId` é monotônico, nunca reaproveitado e independente dos IDs de via e de nó.
- **Validação de `nextLotId`:** `nextLotId > maior LotId gravado`, `nextLotId ≥ 1` e `nextLotId < int64.MaxValue`. Caso contrário, o arquivo é recusado.
- **Escopo da garantia de identidade:** nenhum `LotId` é reutilizado dentro da evolução persistida de um mesmo save, considerando o contador monotônico e as operações de Undo e Redo da sessão. **Restaurar um save anterior restaura também o espaço de identidades daquele estado.** Isso é uma restauração, não uma reutilização indevida.
- **Como a garantia se sustenta:** o contador só cresce dentro de uma linha de evolução e é gravado com o valor da sessão, que já passou por todos os IDs emitidos nela, inclusive os de lotes encerrados.
- **Limitação consciente:** como os lotes encerrados não são gravados, o leitor não consegue verificar, só pelo arquivo, que um ID encerrado não reaparece. Essa garantia vem do contador e dos testes, não da leitura. Não há registro global de IDs emitidos.
- **Linhagem de lotes:** dividir ou unir lotes encerra identidades e cria novas (Sistema 02 §4.3). A relação com os antecessores fica só no histórico de comandos da sessão e **não é persistida** nesta versão. É uma limitação consciente, para a Fase 2, numa versão nova de `LOTS`.
- **A linhagem das vias é outra coisa:** ela é necessária para preservar frentes (relatório §5.4) e é aplicada antes de salvar. O arquivo guarda o resultado (a via de apoio atual), não a linhagem.

### 7. O que não é gravado

- Avaliações de lote (frentes atuais, perdidas e candidatas, estado, área edificável, dependências) e o selo de dependências.
- Índices espaciais e reversos.
- Histórico de Undo e Redo.
- Câmera e preferências.

Na abertura, a aplicação reconstrói os índices e avalia todos os lotes pela referência integral.

### 8. Gravação atômica

1. Serializar o contêiner inteiro em memória e calcular o hash.
2. Gravar num arquivo temporário **no mesmo diretório** do destino.
3. Forçar a gravação em disco dos dados do temporário antes de fechá-lo (por exemplo, `FileStream.Flush(true)`).
4. **Verificar o temporário:** reler e executar a validação completa:
   - estrutura e hash (§2, §3);
   - abertura da rede;
   - **invariantes semânticos de `LOTS`** (§5): forma canônica, regras numéricas, intervalos, IDs, `nextLotId` e `roadId`.
5. Substituir o destino (`File.Replace` quando o destino existe; `File.Move` quando não existe).
6. Em qualquer falha nos passos 2 a 5, o arquivo anterior fica intacto e o temporário é removido.

**Atomicidade × durabilidade:** são propriedades distintas.
- **Atomicidade:** o destino nunca fica parcialmente substituído. Os leitores veem o arquivo antigo ou o novo.
- **Durabilidade:** depois de uma queda de energia ou falha do sistema, a substituição permanece gravada.

O passo 3 garante os **dados** do temporário, mas não necessariamente a persistência dos **metadados** da substituição em todos os sistemas de arquivos. Por isso:
- a promessa de atomicidade fica restrita às plataformas e sistemas de arquivos em que for demonstrada;
- o U08.6 deve demonstrar o comportamento nas plataformas oficialmente suportadas (hoje, Windows com NTFS) e documentar as limitações de durabilidade;
- nenhuma garantia é prometida para outras plataformas antes dessa demonstração.

O `NetworkFile.WriteAtomic` atual cobre os passos 2, 5 e 6. O U08.6 acrescenta os passos 3 e 4.

### 9. Camadas de versão

| Versão | Onde | Para quê |
|---|---|---|
| Versão do contêiner | cabeçalho `UWS1` | estrutura do arquivo |
| Versão do esquema de cada seção | tabela de seções (`NETW` = 1, `TERR` = 1, `LOTS` = 1) | cada domínio evolui sozinho; em `NETW`, só o envelope da seção |
| Formato interno da rede | só no cabeçalho da carga UWR dentro de `NETW` (*magic* UWR1 a UWR6) | o leitor atual da rede |
| Versão do algoritmo de avaliação territorial | **no sistema de avaliação, não no arquivo** | as avaliações são sempre recalculadas; a versão continua existindo no selo de dependências (relatório §5.5) |

### 10. Compatibilidade e política de gravação

- **Leitura:** UWR1 a UWR6 (rede, terreno plano padrão, nenhum lote) e `UWS1`.

#### 10.1 Migração de UWR antigo para `UWS1`

**Fato do código:** o gravador atual (`NetworkSnapshot.Save`, linha 26) produz só duas variantes, UWR1 (sem rotatórias) ou UWR6 (com rotatórias).

**Decisão:** ao salvar, a seção `NETW` contém sempre a **reserialização da rede carregada pelo gravador vigente**, e **não** os bytes originais do arquivo antigo.

| Arquivo aberto | Conteúdo de `NETW` ao salvar | Garantia |
|---|---|---|
| UWR1 sem rotatórias, ou UWR6 | UWR1 ou UWR6 reserializada | **equivalência semântica obrigatória** (vias, IDs, contadores, geometria, greide, anéis); **identidade byte a byte esperada, a demonstrar por teste**, não presumida |
| UWR2 a UWR5 | normalizada para UWR1 ou UWR6 | **equivalência semântica obrigatória**; os bytes mudam por definição; a conversão é documentada e testada |
| `UWS1` | reserialização | idempotência: abrir e salvar sem alterações reproduz os mesmos bytes |

O arquivo antigo nunca é alterado na leitura. A conversão só ocorre quando o jogador salva, e o formato histórico continua legível.
- **Gravação: P1, sempre `UWS1`** (decidida na revisão da proposta; a análise de impacto fica registrada abaixo).
- **Pré-requisitos de P1:**
  - um utilitário para extrair a carga `NETW` (UWR) para as ferramentas que leem UWR (protocolo A/B/B′, sondas, *dumps*);
  - uma nota no README sobre o formato.
- **Correção da análise da revisão 2:** passar de P1 para P2 **não** é trivial quando o contêiner já tiver seções além de `NETW` e `TERR`. A P2 só pode gravar UWR quando nenhuma informação persistente seria descartada. Essa reversão não é planejada.

| Impacto | P1 · sempre `UWS1` | P2 · UWR sem território |
|---|---|---|
| Formato de saída | único | variável |
| Gravadores | um | dois, mais a regra de transição |
| Compatibilidade com versões antigas do laboratório | menor | maior para redes sem território |
| Ferramentas existentes | precisam extrair `NETW` | continuam lendo UWR nos casos simples |

### 11. Critérios de aceitação (marco U08.6)

**Da revisão 2:**
1. Ida e volta byte a byte de saves com rede, terreno plano e lotes.
2. UWR1 a UWR6 abrem com rede idêntica e sem lotes.
3. Arquivos corrompidos, truncados ou com seção desconhecida são recusados com motivo.
4. Depois da abertura, as avaliações são iguais às da sessão que salvou (I1), inclusive vias de apoio e frentes perdidas.
5. Frente com via de apoio inexistente abre como perdida, com diagnóstico.

**Novos:**
6. Salvar e abrir repetidas vezes o mesmo lote não altera os índices das arestas, os intervalos `s0` e `s1` nem a geometria.
7. Polígonos equivalentes com vértices iniciais diferentes ou orientação invertida são normalizados para a mesma forma canônica no comando; um arquivo com contorno fora da forma canônica é recusado.
8. `nextLotId` permanece válido depois de divisão, união, encerramento e reabertura; nenhum ID é reemitido.
9. Uma interrupção simulada em cada passo da gravação (§8) não corrompe o save anterior.
10. Seções sobrepostas, duplicadas, com lacuna, com deslocamento fora do arquivo ou com estouro aritmético são recusadas, sem estado parcial.
11. A seção `TERR` não altera o greide de projeto gravado em `NETW` (comparação byte a byte da carga `NETW` antes e depois).
12. A abertura de UWR1 a UWR6 produz `FlatTerrain(0,0)` sem alterar a rede carregada. A equivalência é **demonstrada**:
    - **semântica**, para todas as variantes (comparação de vias, IDs, contadores, geometria, greide e anéis, e *dumps* de malha iguais);
    - **byte a byte da seção `NETW`**, só nos casos em que ela deve permanecer idêntica: UWR1 sem rotatórias e UWR6, reabertos e salvos;
    - UWR2 a UWR5 não têm exigência de identidade de bytes.
13. `NaN`, infinitos, `−0,0`, coordenadas fora dos limites, área ou aresta abaixo dos limites estruturais, `roadId` nunca emitido, seções fora de ordem e tamanhos de seção divergentes do consumido são recusados.
14. **Determinismo da serialização:** duas serializações independentes do mesmo estado lógico produzem arquivos inteiros byte a byte iguais, incluindo `NETW`. Uma diferença em `NETW` é investigada antes de afirmar o determinismo (§1). O relatório declara que testou essa propriedade, e não a estabilidade entre históricos.
15. A sequência de IDs de via emitidos numa série de operações (criar, dividir, fundir, remover, Undo e nova edição) não tem reserva nem salto sem emissão. Em cada `Commit`, o número de IDs novos é igual a `After.Count − Before.Length` (§5.3).
16. Intervalos de frente fora de `0 ≤ s0 < s1 ≤ comprimento(aresta)` são recusados na leitura, sem ajuste.
17. Abrir um save anterior restaura o `nextLotId` daquele estado, de acordo com o escopo do §6.
18. **Limites do intervalo de frente, nos dois caminhos:**
    - um comando que produza `s1` acima do comprimento com excesso ≤ 1,0 × 10⁻⁹ m (testando também o valor exato de 1,0 × 10⁻⁹ m) tem `s1` ajustado para o comprimento;
    - com excesso > 1,0 × 10⁻⁹ m, o comando é recusado;
    - o mesmo valor excedente gravado diretamente no arquivo é **recusado** na leitura.
19. **`nextLotId`, três casos com teste explícito:**
    - arquivo com zero lotes e nenhum histórico (`nextLotId` = 1);
    - arquivo salvo depois de criar e encerrar lotes na sessão (`lotCount` = 0 e `nextLotId` > 1, preservado na reabertura e respeitado pelo próximo lote criado);
    - abertura de um save anterior (contador daquele estado, critério 17).
    
    O relatório do marco mostra, para cada caso, o `nextLotId` gravado, o lido e o do próximo lote criado.
20. `UWS1` sem `TERR` ou sem `LOTS` é recusado; UWR1 a UWR6 abrem com `nextLotId` = 1 e são gravados como `UWS1` com esse estado.

## Alternativas consideradas

1. **UWR7 com lotes após a rede:** rejeitada; aumenta a matriz de variantes e acopla os domínios.
2. **Um arquivo por domínio:** rejeitada; complica a atomicidade do save e a integridade.
3. **JSON:** rejeitado para o save principal; aceitável para *dumps* de diagnóstico.
4. **Gravar as avaliações:** rejeitada nesta fase (Sistema 02 §3.3).
5. **IDs persistentes por aresta:** rejeitados nesta versão; a forma canônica com remapeamento nos comandos basta e é verificável por teste. Podem voltar se a edição de contornos com curvas (Fase 2) exigir.
6. **Seções opcionais ignoráveis:** adiadas; nenhuma necessidade atual.

## Consequências

- O `NetworkSnapshot` passa a ser o leitor e gravador da seção `NETW`, sem mudança de bytes.
- A abertura sempre revalida os lotes; o custo é proporcional ao número de lotes e precisa ser medido.
- Mudar o algoritmo de avaliação nunca altera o save, só o resultado recalculado.
- Os comandos de lote do U08.3 passam a ter a obrigação de manter a forma canônica e remapear as frentes.

## Pontos ainda abertos

1. Nome e extensão do arquivo: decisão de implementação, salvo convenção de produto em contrário.
2. Limites numéricos **provisórios** (256 MiB por contêiner, 1.000.000 de lotes, 4.096 vértices por lote, 64 frentes por aresta, \|coordenada\| ≤ 10⁷ m), a validar antes da implementação e a calibrar no U08.6.
3. Revisão do ADR 0002 sobre terreno natural e greide de projeto (pré-requisito da semântica do §4).
