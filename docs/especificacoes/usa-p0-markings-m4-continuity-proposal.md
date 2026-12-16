# Urbanworks — M4: proposta de escopo e critérios de aceitação da continuidade dos traços

**Situação:** proposta para revisão, **revisão 2** (14/12/2026). A arquitetura, o escopo e D2, D4 e D6 estão aprovados; D3 e D5 estão aprovados com condições. Esta revisão formaliza D1 (§4.2), define nascimento, desaparecimento e anel (§4.3, §4.4) e acrescenta a validação de convergência do arco (§4.5). Somente documentação: nenhum código, dado, ADR ou persistência foi alterado. A implementação só começa depois da aprovação do contrato.

**Base:**
- [especificação de implementação USA P0](usa-p0-markings-implementation-spec.md): §4.1 (referencial), §4.2 (identidade), §7 e §7.1 (continuidade e invariância);
- [proposta do M3](usa-p0-markings-m3-architecture-proposal.md), com o M3 concluído;
- [U04.3 §4.3](u04.3-sinalizacao-horizontal.md#43-continuidade-do-tracejado).

## 1. Diagnóstico do estado atual (código investigado)

| Aspecto | Como funciona hoje | Arquivo |
|---|---|---|
| Coordenada longitudinal | `MarkingChains.Coordinate(via, estaca)` = deslocamento acumulado da cadeia + estaca **do eixo** (ou comprimento − estaca, conforme o sentido). A cadeia é **por via**: atravessa nós em linha e transições e para em junções, esquinas em L e pontas livres. A origem é o nó de menor ID; anéis fechados começam no nó de menor ID. | `Domain/MarkingChains.cs` |
| Amostragem das vias | `FillSections` dá, por estaca do eixo, as bordas esquerda e direita da seção, ao longo da normal. A tolerância de corda é de 2,5 cm (`Alignment.ChordTolerance`). | `Domain/JunctionLayout.cs`, `Domain/Alignment.cs` |
| Amostragem das transições | `TransitionRow` dá estaca, altura e as bordas de todas as faixas (`Edges`) por linha; a ordem das faixas é a dos `Strips` | `Domain/ProfileTransition.cs` |
| Posição lateral do traço | `StrokeGroup.Extent` (M1) devolve o intervalo lateral do traço, em relação à divisa, a cada linha | `Domain/MarkingStrokes.cs` |
| Fase no shader | UV0.y = coordenada ÷ período; UV1 = (estilo, traço ÷ período); o shader recorta com `clip(razão − frac(UV0.y))` | `Client/StripBuffers.cs`, `Client/JunctionSurface.cs`, `Client/Landscape.shader` |
| Emenda via ↔ transição | A última linha da via e a primeira da transição têm a mesma estaca e posição (emenda < 10⁻⁶ m nas checagens da U04.3a). As duas usam a mesma coordenada da cadeia. | Checagens U04.3a |
| Cache de malhas | Cada peça (via ou transição) é refeita quando muda a fonte, o recorte, a travessia ou a assinatura `Phase` (deslocamento e sentido da cadeia de cada via) | `Client/SketchView.cs` |

**Consequências medidas pela própria geometria:**
- **Curvas:** um traço deslocado *d* da linha do eixo percorre um arco com fator (1 − *d*·κ) em relação à estaca. Medidos no próprio traço, traço e vão ficam **mais longos por fora e mais curtos por dentro**.
- **Transições:** uma divisa que se desloca lateralmente tem comprimento √(1 + (d*y*/d*s*)²) por unidade de estaca. Os traços ficam **mais longos** do que o padrão declarado.
- **Fase entre traços paralelos:** hoje todos os tracejados de uma via usam a mesma coordenada do eixo, então os traços de linhas vizinhas ficam **alinhados transversalmente**, mesmo em curva.

## 2. Escopo

**No escopo do M4:**
1. **Continuidade geométrica por traço:** trajetória contínua de cada traço entre vias retas, curvas e transições de perfil, ao longo de uma cadeia.
2. **Comprimento de arco por traço**, medido na polilinha do próprio traço, e não na estaca do eixo.
3. **Fase dos tracejados** contínua entre malhas (via ↔ transição ↔ via), em curvas e em transições, sem reinício nas emendas.
4. **Ancoragem da fase:** origem e estabilidade ao longo da cadeia e após reconstrução, Undo/Redo, divisão e inversão.
5. **Comportamento nas extremidades:** junções, pontas livres, travessias, e traços que começam ou terminam no meio de uma cadeia (canteiro ou faixa que nasce ou some).
6. **Integração:** reaproveitar `MarkingChains` e os contratos do M1–M3; introduzir `ResolvedStroke` (espec. §4.4).

**Fora do escopo:**
- conteúdo do USA Pack e aparências novas (M5);
- marcas transversais e alvo de aproximação (M6);
- traços **dentro** de junções e rotatórias (extensões pontilhadas, P1);
- regras de redução de faixa ou *lane drop*;
- persistência e UWR1;
- jurisdição;
- interface de diagnósticos.

## 3. Arquitetura proposta

**Princípio:** a continuidade é **geometria universal**, abaixo dos resolvedores. O M4 não muda quem decide a marcação (M3). Muda só **onde** e **com que coordenada** cada traço resolvido é desenhado. Por isso vale igualmente para os dois modos (semântico e esquema 1).

| Peça | Camada | Responsabilidade | Persistida? |
|---|---|---|---|
| **Cadeia de divisa** (extensão de `MarkingChains`) | Domain | Encadear, pela mesma travessia que já existe, cada divisa de uma via com a divisa correspondente da transição e da via seguinte (pareamento dos `Strips`: banda de origem em cada lado). Uma única travessia de cadeia; nenhuma implementação paralela. | Não (derivada) |
| **`ResolvedStroke`** | Domain | Polilinha de **um** traço resolvido: pontos (m), alturas, largura, *token* de cor, padrão e **coordenada de arco por ponto**. Montada a partir de `FillSections`/`TransitionRow` + `StrokeGroup.Extent` (M1) + resultado resolvido (M3). | Não |
| **Cálculo de arco e fase** | Domain | Pré-cálculo, por cadeia de divisa e por traço, do arco acumulado. As peças só leem o valor. | Não |
| **Cliente** | Client | Construir a malha a partir de `ResolvedStroke` (UV0.y = arco ÷ período). Não calcula coordenada nem decide nada. | — |

**Como a fase é preservada entre peças:**
1. o arco de cada traço é acumulado **uma vez por cadeia de divisa**, antes de gerar as malhas;
2. nas emendas, as duas peças usam o **mesmo ponto amostrado** (a linha da transição no recorte coincide com a última linha da via), então leem o mesmo valor acumulado;
3. a origem é a da cadeia (nó de menor ID). Por isso **inverter o eixo ou trocar a ordem dos braços não muda a origem nem o percurso da soma**.

## 4. Decisões

### 4.1. Situação após a revisão de 14/12/2026

| # | Decisão | Situação |
|---|---|---|
| **D1** | Fase entre traços paralelos | **Pendente:** formalizada na §4.2; escolher entre C1 e C2 |
| **D2** | Âncora pela cadeia (nó de menor ID) | **Aprovada.** Uma edição a montante pode deslocar a fase a jusante, o que é aceito. |
| **D3** | Semente pela coordenada do eixo no nascimento | **Aprovada com condição:** a coordenada do eixo só fixa a fase **inicial**; dali em diante vale o arco do próprio traço. O desaparecimento e o reaparecimento estão definidos na §4.3. |
| **D4** | Mudança visual em curvas e transições | **Aprovada.** Trechos retos sem deslocamento ficam idênticos byte a byte. As imagens novas passam por aprovação visual, e os padrões são medidos sobre a geometria efetiva de cada traço. |
| **D5** | Uma única emenda no anel, na origem | **Aprovada com condição:** posição determinística, sem emendas extras por inversão ou reconstrução, e sem esticar o padrão (§4.4) |
| **D6** | Coordenada do eixo só em testes e sondas | **Aprovada:** sem segunda implementação de produção |

### 4.2. Formalização de D1

**Grandezas.**
- *S*: coordenada longitudinal do eixo ao longo da cadeia. É a coordenada atual de `MarkingChains`, crescente no **sentido canônico** da cadeia (§4.4).
- *Lᵢ(S)*: comprimento de arco acumulado do traço *i*, medido na polilinha do próprio traço, no mesmo sentido.
- *P*: período do padrão (traço + vão).
- *λᵢ = dLᵢ/dS*: razão entre o avanço do traço e o avanço do eixo.
- **Fase:** Φᵢ(S), em metros. A posição dentro do padrão é Φᵢ mod *P*; o shader recebe Φᵢ ÷ *P*.

**Trecho de um traço (definição).** É o intervalo máximo, ao longo de uma cadeia de divisa, em que **o mesmo traço existe sem interrupção**: mesma divisa encadeada, mesmo grupo de traços (aparência e âncora) e mesmo índice de traço no grupo, através de vias, nós em linha e transições.

O trecho **não termina** na emenda entre via e transição. Ele termina quando:
- a cadeia termina (junção, esquina em L, ponta livre);
- a banda da divisa deixa de existir;
- o resultado resolvido deixa de desenhar o traço;
- o grupo muda (outra aparência ou outra âncora).

**Transporte entre via e transição.** Dentro de um trecho, *Lᵢ* é somado **uma única vez**, em ordem, sobre a polilinha contínua do traço. A última linha da via e a primeira da transição são o **mesmo ponto amostrado** (emenda < 10⁻⁶ m, U04.3a). Por isso o segmento na emenda tem comprimento zero, e *Lᵢ* e Φᵢ são **contínuos** por construção. Nenhum valor é recalculado por peça de malha.

**O que a matemática impõe.** Ao longo do trecho, três propriedades são desejadas:
- (a) fase contínua, sem salto;
- (b) padrão com comprimento exato no próprio traço, isto é, dΦᵢ/dLᵢ = 1;
- (c) defasagem entre traços paralelos limitada por uma constante escolhida.

**As três não valem juntas.** Por (a) e (b), Φᵢ(S) = Φᵢ(b) + Lᵢ(S) − Lᵢ(b), onde *b* é o início do trecho. A defasagem em relação ao eixo fica então **determinada pela geometria**:

> Δᵢ(S) = Φᵢ(S) − S = ∫ᵦˢ (λᵢ − 1) dS, quando Φᵢ(b) = S(b) (semente D3).

**Quanto vale essa defasagem:**
- **Curva:** um traço paralelo ao eixo com deslocamento lateral constante *d* (positivo à direita) tem λ = 1 + *d*·κ, onde κ é a curvatura com sinal (positiva ao virar à esquerda). Logo Δᵢ = *d*·(θ(S) − θ(b)), sendo θ a direção do eixo. **A defasagem é o deslocamento lateral vezes o ângulo líquido girado, e não cresce com o comprimento:**
  - num trecho reto, não muda;
  - numa curva em S, volta ao valor anterior;
  - entre dois traços paralelos *i* e *j* nascidos juntos, |Φᵢ − Φⱼ| = |*dᵢ* − *dⱼ*|·|θ(S) − θ(b)|.
- **Transição:** com deslocamento lateral variável *d*(S), λ = √((1 + *d*κ)² + *d*′²). Numa transição reta, o acréscimo é ∫(√(1 + *d*′²) − 1) dS ≤ ½∫*d*′² dS ≤ ½·|Δ*d*|·max|*d*′|. Com o smoothstep da U04.2 (max|*d*′| = 1,5·|Δ*d*|/(2*h*)), fica ≤ 0,75·Δ*d*²/(2*h*). Exemplo: alargamento de 3,3 m em 2*h* = 19,8 m dá ≤ 0,41 m.

**Opções para D1 (C3 descartada):**

| Opção | Definição | (a) contínua | (b) exata | (c) defasagem |
|---|---|---|---|---|
| **C1 — arco puro com semente no eixo** | Φᵢ(S) = S(b) + Lᵢ(S) − Lᵢ(b) | Sim | Sim | Igual à da geometria: \|*dᵢ* − *dⱼ*\|·\|Δθ\| mais os termos de transição. Não cresce em retas; volta em curvas em S. |
| **C2 — C1 com relaxamento limitado** | dΦᵢ/dLᵢ = 1 − ρ·sgn(Δᵢ)·min(1, \|Δᵢ\|/ε), com taxa máxima ρ (por exemplo 0,003) e zona morta ε (por exemplo 0,05 m) | Sim | Não: erro de comprimento ≤ ρ·(traço ou vão), por exemplo ≤ 0,9 cm para 3,048 m com ρ = 0,003 | Decai até ε a no máximo ρ metro por metro (por exemplo, 5,5 m de defasagem somem em cerca de 1,8 km) |
| C3 — reiniciar no eixo a cada trecho ou peça | Φᵢ = S(b) + Lᵢ − Lᵢ(b), com reinício por peça | **Não:** salto de fase em cada emenda | Sim | Limitada a uma peça |

C3 é a leitura literal de "realinhar a cada trecho". Ela viola a exigência de não ter salto de fase e fica descartada.

**Recomendação: C1.**
- Cumpre (a) e (b) exatamente.
- A defasagem não se acumula indefinidamente: depende só do ângulo líquido girado e das transições, que são grandezas da própria geometria.
- O exemplo mais forte do laboratório: linhas 3,5 m afastadas numa curva de 90° defasam 3,5 × π/2 ≈ 5,5 m, cerca de 45 % do período de 12,19 m (10 + 30 pés). Isso corresponde ao que a geometria física impõe.
- O alinhamento transversal dos tracejados não é exigido por nenhuma fonte registrada. Não está sendo apresentado como requisito normativo.
- C2 fica disponível se você preferir defasagens menores ao custo de um erro de comprimento declarado. Nesse caso, ρ e ε são parâmetros do motor, sem significado regional.

### 4.3. Nascimento, desaparecimento e reaparecimento (D3)

- **Nascimento:** no ponto *b* onde um trecho começa, Φᵢ(b) = S(b). Dali em diante, Φᵢ evolui só pelo arco do traço (C1) ou pela regra de C2. A coordenada do eixo nunca substitui o arco depois da semente.
- **Desaparecimento:** o trecho termina, e a fase não é guardada.
- **Reaparecimento:** um traço que volta depois de uma interrupção é **um trecho novo**, com semente S(b′) no novo início. Nenhuma continuidade de identidade é presumida entre os dois trechos, mesmo que a aparência seja igual. Isso vale para banda que some e volta, resultado que deixa de desenhar e volta, e mudança de grupo e retorno.
- **Continuação ancorada nas transições** (ressalva T1 do M3): o traço que continua pela metade onde a banda ainda não existe é o **mesmo trecho**, porque o traço é contínuo. Não há nova semente.

### 4.4. Sentido canônico e anel fechado (D5)

- **Cadeia aberta:** o sentido canônico já existe em `MarkingChains`: da ponta com nó de menor ID para a outra. Ele não depende da orientação de nenhuma via.
- **Anel fechado:** hoje a origem é o nó de menor ID, mas o **sentido** da volta segue a orientação da primeira via encontrada (a de menor ID). Inverter essa via inverte o sentido de acumulação e espelharia o padrão.
  - **Achado:** esse defeito já existe com a coordenada do eixo, mas não é exercitado pelas checagens atuais.
  - **Regra canônica proposta para o M4.1:** a partir do nó de origem, seguir para a via incidente cuja outra ponta tem o **menor ID de nó**. Num anel de duas vias com as mesmas pontas, decide a **via de menor ID**.
- **Emenda:** a única emenda fica no nó de origem. O trecho do anel começa e termina ali, com semente S = 0. O padrão não é esticado. A posição da emenda depende só dos IDs de nó e de via, que sobrevivem à inversão e à reconstrução.

### 4.5. Precisão do arco e convergência

- **Por que é preciso validar:** a tolerância de corda de 2,5 cm (`Alignment.ChordTolerance`) limita o **afastamento** entre a curva e as cordas, não o erro de **comprimento**. Ela também considera a meia largura da via (`width·0,5`), então vale para traços deslocados dentro da seção. Para um segmento de comprimento ℓ e flecha δ, o erro relativo de comprimento de uma corda sobre um arco é ≈ (8/3)·(δ/ℓ)².
- **Exemplo:** com R = 100 m e δ = 2,5 cm, ℓ ≈ 4,5 m e o erro ≈ 8·10⁻⁵. Isso dá cerca de 0,25 mm num traço de 3 m, mas cerca de 8 cm acumulados em 1 km. O erro acumulado só desloca a fase; não muda o comprimento local de traço e vão.
- **Validação obrigatória (M4.3):**
  1. calcular *Lᵢ* com a amostragem atual;
  2. recalcular com amostragem de referência, subdividindo cada segmento até flecha ≤ 1 mm;
  3. comparar, por traço, o comprimento acumulado e o comprimento de **cada traço e cada vão**, medidos na geometria efetivamente renderizada: polilinha da malha com interpolação linear da coordenada entre linhas;
  4. aprovar se todo traço e todo vão ficar dentro de ±1 cm da referência, e registrar o maior erro acumulado por cadeia.
- **Se a validação falhar:** o arco passa a ser integrado com uma **tolerância própria**, independente da que constrói a malha. As linhas da malha continuam as mesmas, e só os valores de Φ nelas são mais precisos. Essa troca precisa de aprovação, porque muda o custo do pré-cálculo.

## 5. Etapas

| Etapa | Objetivo | Arquivos prováveis | Depende de | Aceite |
|---|---|---|---|---|
| **M4.0** | Aprovar este contrato e D1–D6 | Este documento | — | Aprovação |
| **M4.1** | Cadeias de divisa: encadear divisas por via, transição e via, com identidade (`BoundaryRef`) e sem depender da ordem de listas; sentido canônico também nos anéis (§4.4); sem consumidores | `Domain/MarkingChains.cs` | M4.0 | Composição correta nas seis transições de referência; mesma cadeia e mesmo sentido após inversão (inclusive em anel), divisão, Undo/Redo e reabertura; parada em junções, esquinas e pontas |
| **M4.2** | `ResolvedStroke`: polilinha de cada traço a partir das linhas existentes e de `Extent`, ainda com a coordenada do eixo | `Domain/` (novo), `Client/StripBuffers.cs`, `Client/JunctionSurface.cs` | M4.1 | **Malhas idênticas byte a byte** às atuais nos dois modos: só a construção muda, a coordenada ainda não |
| **M4.3** | Arco por traço, trechos e fase (§4.2–§4.4) no Domain, ainda sem uso pelo cliente; validação de convergência (§4.5) | `Domain/` | M4.2, escolha de D1 | Testes da §6 (arco, emendas, invariâncias, convergência) em .NET |
| **M4.4** | Cliente passa a usar o arco; assinatura de cache pela cadeia | `Client/*`, `Client/SketchView.cs` | M4.3, D4 | Retas idênticas; curvas e transições dentro das tolerâncias; renderização com GPU |
| **M4.5** | Validação final e registro | Checagens, sondas, documentação | M4.4 | Todos os cenários da §7 |

Cada etapa é revisada separadamente antes da seguinte.

## 6. Critérios de aceitação

1. **Contratos preservados:** `StrokeSpec`, `StrokeGroup`, `MarkingResult`, `ResolvedMarking`, `DrawnLegacy`, `BoundaryRef`, os resolvedores e o esquema 1 continuam como aprovados no M1–M3.
2. **Motor neutro:** o Domain não ganha regra regional, cor legal nem conceito do MUTCD. Padrões e larguras continuam vindo das aparências do pacote.
3. **Retas sem deslocamento:** malhas **idênticas byte a byte** às do M3 (no formato de exportação das sondas, 4 casas decimais), nos dois modos.
4. **Curvas:** traço e vão de cada tracejado, medidos na geometria efetivamente renderizada do próprio traço, ficam dentro de **±1 cm** do padrão e da referência de convergência (§4.5). Com C2, o erro declarado de comprimento (ρ·traço) entra nessa margem. A exceção é o primeiro e o último traço de cada trecho, cortados por recorte.
5. **Transições:** o mesmo ±1 cm numa divisa que se desloca. A fase é contínua na emenda, com o mesmo valor de Φ nos dois lados (diferença < 10⁻⁶ m), sem salto em nenhuma emenda de via, transição ou nó em linha dentro de um trecho.
5a. **Defasagem:** com C1, a defasagem medida entre dois traços paralelos nascidos juntos coincide com |*dᵢ* − *dⱼ*|·|Δθ| mais os termos de transição da §4.2, com folga de 1 cm por cadeia; com C2, fica abaixo do limite de relaxamento declarado.
5b. **Trechos:** um traço que desaparece e reaparece recebe semente nova; nenhum trecho herda fase de outro.
5c. **Convergência:** passa a validação da §4.5, com o maior erro acumulado por cadeia registrado.
6. **Invariância:**
   - inverter o eixo e trocar a ordem dos braços dão o mesmo traço no mundo, com a mesma fase ponto a ponto;
   - Undo/Redo e a reabertura do UWR1 dão malhas idênticas;
   - a divisão de uma via reta não muda a fase em nenhum ponto do mundo.
7. **Determinismo:** reconstruir a mesma rede dá malhas idênticas byte a byte.
8. **Associação traço ↔ fluxo:** `Governs` e a âncora (por exemplo, o bordo junto ao canteiro) ficam fisicamente iguais nas invariâncias acima.
9. **Persistência:** nenhum campo novo no UWR1; nada do M4 é gravado.
10. **Desempenho:** o tempo de `Bake` no cenário de 31 junções das checagens não piora mais de 20 % (medido, não estimado). Se piorar mais, o motivo é registrado antes da aprovação.

## 7. Cenários de teste

| # | Cenário | Tipo | Verificação |
|---|---|---|---|
| 1 | Via reta isolada | G, malha | Igualdade byte a byte com o M3 |
| 2 | Curva da arterial (laboratório) | G, malha, GPU | Traço e vão ±1 cm no traço interno e no externo; fase por D1 |
| 3 | As seis transições de referência | G, malha, GPU | Fase contínua na emenda; ±1 cm na divisa que se desloca; continuação ancorada do canteiro |
| 4 | Transição em curva | G, GPU | Combinação de 2 e 3 |
| 5 | Junção em T e travessias | G, malha | Traços terminam na boca e antes da travessia, como hoje |
| 6 | Ponta livre | G | O traço termina na última linha, sem extrapolar |
| 7 | Faixa ou canteiro que nasce no meio da cadeia | G | Semente por D3; sem salto de fase |
| 8 | Inversão do eixo e troca de ordem dos braços | G | Mundo e fase iguais ponto a ponto |
| 9 | Divisão, Undo, Redo e reabertura do UWR1 | G, malha | Malhas idênticas; fase igual no mesmo ponto do mundo |
| 10 | Anel fechado | G | Uma única emenda, na origem (D5) |
| 11 | Dois modos (semântico × esquema 1) | malha, GPU | Malhas e recortes idênticos entre os modos |
| 12 | Desempenho do `Bake` | medição | Critério 10 |
| 13 | Convergência do arco (§4.5) | G | Amostragem atual × referência de flecha ≤ 1 mm: traço e vão ±1 cm; erro acumulado registrado |
| 14 | Anel fechado com uma via invertida e reconstruído | G, malha | Mesmo sentido canônico, uma única emenda no nó de origem, mesmos traços no mundo |
| 15 | Traço que some e reaparece na mesma cadeia | G | Dois trechos, cada um com a sua semente |
| 16 | Curva em S e curva de 90° | G | Defasagem entre linhas paralelas igual à prevista pela §4.2 |

**Reprodutibilidade:**
- **Testes .NET:** as checagens do modelo.
- **Malhas:** as sondas de exportação na cópia isolada, já usadas no M1–M3, ganham trechos em curva com tracejado.
- **Renderização:** os sete recortes com GPU, mais recortes novos em curva. As imagens de referência novas só são aceitas depois da sua aprovação visual (D4).

## 8. Riscos e casos não representáveis

| Risco ou caso | Tratamento |
|---|---|
| Mudança visual em curvas e transições | Restrita por D4 e pelos critérios 3–5; recortes de referência aprovados por você |
| Defasagem entre tracejados paralelos (D1-A) | Mitigada por D1-C |
| Fase que "anda" ao editar a montante (D2-A) | Comportamento atual; D2-B a limita |
| Precisão em cadeias longas (UV em float de 32 bits) | Coordenada ÷ período fica pequena (por exemplo, 10 km ÷ 12 m ≈ 833); o erro relativo de 10⁻⁷ é aceitável |
| Cache de malhas | A assinatura passa a incluir o arco de entrada de cada divisa na peça; sem isso, peças a jusante não seriam refeitas |
| Traços dentro de junções e rotatórias | **Não representáveis no M4**: a cadeia para na boca. Fora do escopo (P1) |
| Pontilhado (P1) | Fora do escopo: só contínuo e tracejado |
| Amostragem por corda (2,5 cm) | A tolerância de corda não é tolerância de comprimento. Por isso há a validação de convergência obrigatória da §4.5 e, se ela falhar, uma tolerância própria para o arco. |
| Sentido do anel dependente da orientação de uma via (achado da §4.4) | Regra canônica no M4.1 e cenário 14 |

## 9. Dependências

- **Do M3:** contratos de resultado e as duas rotas de resolução (sem mudança).
- **Da U04.3a:** amostragem coincidente nas emendas, que precisa ser preservada.
- **Da sua aprovação:** a escolha entre C1 e C2 em D1 e a confirmação das condições de D3 e D5 (§4.3, §4.4). Com isso o M4.0 fica aprovado e só o M4.1 é autorizado.

Nenhuma ADR é necessária: não há mudança de persistência nem de formato de pacote.

## 10. Aprovação do M4.0 (14/12/2026)

| Decisão | Resultado |
|---|---|
| D1 | **C1 aprovada:** fase contínua com o arco próprio de cada traço; a defasagem decorre da geometria e não é compensada |
| D2 | Aprovada |
| D3 | Aprovada (fase inicial no nascimento; reaparecimento é trecho novo) |
| D4 | Aprovada |
| D5 | Aprovada, com a regra de orientação dos anéis da §4.4; o cenário 14 deve comprovar a invariância após inversão e reconstrução |
| D6 | Aprovada |

A validação de convergência do arco (§4.5) é **requisito obrigatório** do M4.3. A tolerância de corda das malhas não substitui uma garantia de precisão do comprimento acumulado.

**Autorização: só o M4.1.**
- **Pode:**
  - cadeias de divisa, sem consumidores novos;
  - determinismo e regra canônica de percurso dos anéis;
  - testes de transições, inversão, reconstrução, divisão, Undo/Redo e reabertura do UWR1.
- **Não pode:** `ResolvedStroke`, arco individual, mudança de UV ou de renderizador.
- **Também não:** alterar o UWR1 nem regras ou dados dos pacotes regionais; commit ou push.

## 11. Registro do M4.1 — cadeias de divisa (14/12/2026)

**Implementado (aguardando revisão).**
- **`Domain/BoundaryChains.cs` (novo):** grafo dirigido, no sentido canônico da cadeia, que liga identidades `BoundaryRef`:
  - **nó em linha sem transição:** a divisa *c* no sentido da cadeia liga a mesma divisa da via seguinte;
  - **transição:** cada borda *t* dos `Strips` liga a divisa da via A à borda da transição e esta à divisa da via B. A divisa da via é a da banda válida mais próxima à esquerda naquele lado, lida como em `ProfileTransition.Oriented`: o lado A é lido contra o eixo quando o nó é o início da via, e o lado B quando o nó é o fim;
  - **banda que nasce ou some:** as suas duas bordas ligam à mesma divisa da via, com largura zero na ponta. Uma divisa da via pode, portanto, ligar a mais de uma borda da transição (por exemplo, a linha central que se abre nos dois bordos do canteiro);
  - a construção não depende da ordem de listas: só de IDs de via e de nó, dos índices de banda do perfil e do sentido canônico.
- **`Domain/MarkingChains.cs`:**
  - guarda as sequências de cada cadeia;
  - expõe `Boundaries`, construído **sob demanda**: sem consumidores, sem custo no jogo;
  - aplica o **sentido canônico do anel** da §4.4: a partir do nó de menor ID, segue a via cuja outra ponta tem o menor ID; se as duas vias ligam os mesmos nós, decide a via de menor ID.
- **Sem uso no cliente:** nenhum arquivo do cliente usa `Boundaries`. Não há `ResolvedStroke`, arco, UV nem mudança de renderização.

**Testes.**
- **Suíte do modelo (.NET):** passou. A saída é a do M3.5 mais a linha do M4.1, que verificou:
  - **116 bordas de transição** nas seis transições de referência, desenhadas com os eixos nos dois sentidos, cada uma ligada exatamente às duas vias. A posição de cada borda na emenda coincide com a divisa ligada da via (desvio máximo de 3,6·10⁻¹⁵ m);
  - **nó em linha** (divisão de uma avenida): as 9 divisas ligadas à mesma divisa física;
  - **invariâncias:** o mesmo conjunto de ligações após reconstrução, inversão do eixo, Undo, Redo e reabertura do UWR1;
  - **anel de quatro arcos em linha:** uma única cadeia; 16 pontos com a **mesma coordenada** depois de inverter a via de menor ID; mesmas ligações após a inversão e a reabertura.
- **Controle negativo:** com a regra canônica desligada temporariamente, o teste do anel **falha** (coordenadas 19,48 × 759,67 no mesmo ponto), o que confirma o defeito anterior e a correção. O arquivo foi restaurado e a suíte repetida.
- **`netstandard2.1`:** 0 avisos e 0 erros.
- **Unity, na cópia isolada, com GPU, nos dois modos:** compilação sem erros; malhas dos seis estágios e **os sete recortes idênticos byte a byte** aos do M3.5. O laboratório não tem anel, então a correção do sentido do anel não altera nada nele.

**Efeito visível previsto.** Só em **anéis fechados de vias em linha**: o tracejado deixa de depender da orientação da via de menor ID. Antes, inverter essa via espelhava o padrão; agora não. Nenhum cenário existente do laboratório tem anel.

**Arquivos alterados no M4.1:**
- **Domain:** `BoundaryChains.cs` (novo, com `.meta`) e `MarkingChains.cs`;
- **checagens:** `JunctionChecks.cs`;
- **documentação:** esta proposta (§10 e §11) e o plano operacional.

O M4.2 não foi iniciado.

## 12. Registro do M4.2 — ResolvedStroke (14/12/2026)

**Implementado (aguardando revisão).**
- **`Domain/ResolvedStroke.cs` (novo):**
  - `ResolvedStroke`: um traço individual, com `Boundary` (`BoundaryRef`), índice no grupo, `StrokeSpec` (largura, *token* de cor, padrão), bordas esquerda e direita por amostra, alturas, **coordenada longitudinal (ainda a do eixo da cadeia)** e marca de amostra degenerada;
  - `Linked`: as divisas ligadas pelas cadeias do M4.1, como **relação geométrica**. Não garante continuidade do mesmo traço: mudança de grupo ou traço ausente encerram o trecho;
  - `StrokeBuilder.OnRoad`: monta os traços de uma divisa de via a partir de `FillSections` e de `StrokeGroup.Extent`;
  - `StrokeBuilder.OnTransition`: monta os traços de uma borda de transição a partir das `TransitionRow` e dos grupos já resolvidos por metade. O corte por mudança de grupo e o início da linha que só existe do lado B saíram do cliente e vieram para cá, sem alterar o resultado;
  - sem aparência, regra ou função: só geometria.
- **Client:**
  - `StripBuffers` constrói os traços de via com `StrokeBuilder.OnRoad` e os converte em malha (`StrokeRibbon`). O `BoundaryRef` vem do resultado resolvido; as cadeias de divisa vêm de `MarkingChains.Boundaries`;
  - `JunctionSurface` constrói os traços de transição com `StrokeBuilder.OnTransition` (`TransitionStroke`);
  - o cliente continua só convertendo em malha, com a mesma ordem de vértices, UV, cores e triângulos.
- **Fora do M4.2:** arco individual, mudança de UV ou de renderização, conteúdo do USA Pack, UWR1.

**Testes.**
- **Suíte do modelo (.NET):** passou. A saída é a do M4.1 mais a linha do M4.2, que verificou:
  - **30 traços de via (1.950 amostras)** em curva, para todos os perfis do catálogo com marcação desenhada, com bordas iguais à fórmula anterior (< 10⁻¹² m), coordenada igual à do eixo da cadeia e altura igual à do eixo;
  - **18 traços de transição** com `Boundary` correto e a ligação geométrica à divisa da via registrada em `Linked`;
  - **6 emendas via → transição** contínuas em posição (< 10⁻⁶ m) e coordenada (< 10⁻⁹), verificadas só onde a via desenha a mesma divisa com o mesmo grupo;
  - **12 divisas com ligação ramificada** (canteiro que nasce) presentes nos cenários e tratadas apenas como relação geométrica.
- **`netstandard2.1`:** 0 avisos e 0 erros.
- **Unity, na cópia isolada:**
  - compilação sem erros;
  - suíte PlayMode: 1 teste aprovado;
  - grupo misto com GPU, que agora passa pelo `ResolvedStroke`: 11 verificações e PNG idêntico ao anterior;
  - **malhas dos seis estágios idênticas byte a byte às do M4.1 nos dois modos;**
  - **os sete recortes com GPU idênticos byte a byte** aos do M4.1, nos dois modos.

**Arquivos alterados no M4.2:**
- **Domain:** `ResolvedStroke.cs` (novo, com `.meta`);
- **Client:** `StripBuffers.cs` e `JunctionSurface.cs`;
- **checagens:** `JunctionChecks.cs`;
- **documentação:** esta proposta (§12) e o plano operacional.

O M4.3 não foi iniciado.

## 13. Registro do M4.3 — arco individual e fase C1 (14/12/2026)

**Implementado (aguardando revisão). Sem uso pelo renderizador.**
- **`Domain/StrokePhases.cs` (novo):**
  - **trechos:** dois traços se encadeiam quando as divisas são a mesma ou estão ligadas pelas cadeias de divisa, o grupo é o mesmo **a menos do espelhamento do referencial** e as pontas centrais coincidem (≤ 10⁻⁶ m) no sentido canônico. Mais de um sucessor ou antecessor possível encerra o trecho;
  - **fase:** Φ = S(nascimento) + arco acumulado sobre a polilinha central do traço, uma única vez por trecho, atravessando as emendas;
  - **reaparecimento:** um traço que reaparece é trecho novo, com semente própria;
  - **anel:** o código seleciona a peça de menor coordenada inicial. A equivalência com o nó de menor ID vale no ensaio homogêneo, mas falha quando esse nó está no interior de uma transição.
- **`Domain/ResolvedStroke.cs`:** cada traço passa a guardar o grupo de origem e, por amostra, a via e a estaca do eixo, que a referência de convergência usa.
- **Não mudaram:** o cliente, as malhas, o UV, o USA Pack e o UWR1.

**Achado durante a implementação e corrigido.** A primeira versão exigia o mesmo índice de traço e o grupo idêntico. Numa via com o eixo invertido, o mesmo traço físico aparece com deslocamentos, âncora e lado governado espelhados: a dupla amarela troca os índices, e `InsideLeft` vira `InsideRight`. O trecho do anel se partia na via invertida e ganhava sementes novas, o que causava uma diferença de 0,245 m no mesmo ponto. A identidade do traço passou a ser a coincidência física das pontas, com o grupo comparado a menos do espelhamento.

**Testes (.NET).** A suíte passou. A saída é a do M4.2 mais a linha do M4.3, que verificou:
- **Laboratório** (seis trechos, três transições, curva da arterial e transição em curva): 23 trechos e **43 emendas com fase contínua**. A semente de cada trecho é igual à coordenada do eixo no nascimento.
- **Dois modos** (semântico e esquema 1): mesmos traços e mesmas fases.
- **D1 (C1):**
  - na curva de 90° da arterial, a defasagem entre as duas linhas de faixa é **10,995 m**, para **10,996 m** previstos por |Δ*d*|·π/2;
  - na **curva em S**, a defasagem é **0,000 m**.
- **Reaparecimento:** a dupla central que some no canteiro e volta forma **2 trechos com sementes próprias**.
- **Invariâncias:**
  - inversão do eixo, Undo, Redo e reabertura do UWR1 dão a mesma fase em todos os pontos;
  - a inversão gera 4 amostras novas de tesselação do eixo; nelas, a fase é o próprio arco da polilinha;
  - no **anel**, os trechos ficam fechados também com a via de menor ID invertida, e os 898 pontos comuns têm a mesma fase. Os 126 restantes são amostras de tesselação diferentes, conferidas pelo arco.

**Convergência (§4.5).**
- **Referência independente:** reproduz a geometria real de vias (`JunctionLayout.Section`) e de transições (fórmula de `ProfileTransition.Row`), e coincide com as 2.434 amostras (< 10⁻⁶ m).
- **Amostragem da referência:** passo de 2 cm, com **flecha máxima medida de 0,053 mm** (≤ 1 mm) e **autoconvergência** de 0,0003 mm entre os passos de 2 e 1 cm.
- **Traços e vãos:** **403 traços e 403 vãos** pintados, medidos na geometria efetivamente renderizada (polilinha com fase interpolada linearmente) e convertidos para o comprimento real, ficam dentro de ±1 cm. **Pior caso: 0,37 mm.**
- **Diferença acumulada entre a polilinha e o arco de referência:** no máximo **25,03 mm**. É viés de discretização do comprimento que alimenta a fase. A revisão separa esse valor do desvio geométrico em relação ao eixo e dos efeitos de inversão.
- A tolerância própria para o arco **não foi necessária**.

**Também:** `netstandard2.1` com 0 avisos e 0 erros. Na Unity, a cópia isolada compilou, e as malhas dos seis estágios e os sete recortes com GPU ficaram **idênticos byte a byte aos do M4.2** nos dois modos (o renderizador ainda não consome a fase).

**Arquivos alterados no M4.3:**
- **Domain:** `StrokePhases.cs` (novo, com `.meta`) e `ResolvedStroke.cs`;
- **checagens:** `JunctionChecks.cs`;
- **documentação:** esta proposta (§13) e o plano operacional.

O M4.4 não foi iniciado.

## 14. Revisão final do M4.3 · Identidade, emenda e precisão

**Situação:** em revisão. O anel com transição no nó de origem expõe uma lacuna no contrato atual. M4.4 permanece sem autorização.

### Identidade na emenda

A correspondência agora exige coincidência das pontas em planta e altura, identidade da própria divisa ou ligação dirigida em `BoundaryChains.Next`, e a mesma especificação individual e de grupo no referencial da cadeia. Âncora, deslocamento e lado governado são espelhados apenas para a peça orientada contra a cadeia. A comparação do grupo independe da ordem dos traços. Somente candidatos únicos de chegada e saída são encadeados.

As checagens confirmaram a emenda válida, a separação de peças com pontas coincidentes sem relação de divisas e a recusa de escolha quando há dois sucessores indistinguíveis. A suíte manteve a inversão, o anel homogêneo, Undo, Redo e reabertura. Via e estaca de cada amostra saíram do estado de `ResolvedStroke`. O construtor só envia essa procedência a um observador opcional e a referência de convergência guarda os dados no teste.

### Origem do anel

No anel homogêneo testado, a origem é o nó 1 e a saída canônica é a via 1, preservadas após inversão e reabertura. A fase inicial é zero e a última peça chega à mesma posição física. Nesse arranjo a peça de menor coordenada começa no nó esperado.

O controle de perfis mistos constrói um anel válido com uma transição no nó 1. Quatro traços atravessam a origem no interior da peça, onde a coordenada da cadeia dá a volta. A peça de menor coordenada inicial deixa de ser equivalente ao nó de menor ID. A seleção atual só pode iniciar numa ponta de peça. O contrato de um valor de fase por amostra também não representa simultaneamente a fase final e a fase zero na mesma amostra interior.

A decisão D5 continua sendo a origem pelo menor ID. Para fechar o caso, a opção recomendada é dividir apenas o resultado de fase no nó topológico e expor dois extremos coincidentes, cada qual com seu valor. Outra opção é guardar uma descrição explícita da emenda com amostra e fases de chegada e saída. Ambas preservam a geometria física, mas mudam o contrato que o cliente usará futuramente. Esta revisão documenta o bloqueio e aguarda a decisão antes de alterar essa parte.

### Três medições distintas

| Grandeza | Resultado |
|---|---|
| Diferença geométrica entre arco fino do traço e estaca do eixo, descontados os respectivos inícios | Máximo de 21,991149 m no conjunto. É o efeito do deslocamento e da geometria, previsto por C1. |
| Erro de comprimento acumulado da polilinha frente à referência fina do próprio traço | 25,034762 mm, também o maior erro por amostra. No pior trecho do anel, o traço começa na divisa 5 da via 1. A polilinha mede 995,901257707 m e a referência 995,926292470 m. Portanto a polilinha subestima o arco. A diferença entre a soma da polilinha e sua soma compensada é de apenas 1,37 × 10⁻⁹ mm. |
| Variação entre versões da mesma rede | 0 mm na precisão exibida para os 898 pontos comuns após inversão no anel homogêneo e para a rede reaberta. O controle de anel misto constata a incompatibilidade da emenda. Essas invariâncias não certificam esse caso. |

A referência fina teve flecha máxima medida de 0,0528 mm. A diferença local máxima entre passos de 2 cm e 1 cm foi de 0,0003 mm. A suíte manteve 403 traços e 403 vãos dentro de ±1 cm, com pior erro local de 0,37 mm. O §4.5 exige esse limite local e o registro da diferença acumulada, sem fixar um limite acumulado de aceite. Se o desvio acumulado for relevante para a fase visual, estimar uma tolerância própria de integração mediante aprovação do custo.

A compilação no alvo netstandard2.1 terminou com zero avisos e zero erros, e a suíte .NET completa passou na cópia de revisão. A revisão não altera cliente, UV, Regional Packs ou persistência. A paridade do renderizador permanece a evidência histórica da §13.

## 15. Contrato proposto para a emenda e ensaio de precisão do M4.3

**Situação:** identidade e remoção da procedência de `ResolvedStroke` aprovadas pelo responsável. Origem do anel e precisão acumulada continuam pendentes até a validação da implementação. M4.4 sem autorização.

### 15.1. Uma origem topológica e dois extremos

1. Selecionar o nó de menor ID da cadeia fechada. A saída canônica é a via cuja outra ponta tem o menor ID, com desempate pelo ID da via. Os IDs e a incidência, e não o valor de uma estaca, determinam origem e orientação.
2. Localizar o cruzamento com esse nó na geometria da divisa. Quando o nó está dentro de uma transição, ele continua sendo a origem. O corte usa a amostra topológica existente. Se uma representação não a expuser explicitamente, o motor terá de identificar sua posição sobre o segmento existente, preservando as bordas e alturas originais.
3. Representar o resultado como intervalos que referenciam o mesmo traço físico. A chegada termina na amostra do nó com **Φ final = comprimento da volta**. A saída começa na mesma amostra com **Φ = 0**. O identificador do nó e o papel de cada extremo distinguem chegada e saída. Um valor por índice de amostra é insuficiente quando o corte é interior.
4. Acumular uma volta no sentido canônico. Cada traço fechado tem uma única descontinuidade de fase no mesmo nó de origem do anel. As outras junções mantêm continuidade. O desaparecimento real de um traço termina seu trecho e a reaparição segue D3.
5. Repetir o ensaio após inversão, reconstrução e reabertura. A mesma posição, identidade e ordem canônica devem produzir as mesmas fases nos pontos equivalentes, dentro da tolerância numérica adotada. Não deduzir orientação apenas da ordem de coordenadas escalares de uma peça que atravessa a origem.

O teste com perfis mistos já identifica a amostra interior pelo ID do nó e pela incidência da via. Os dois intervalos experimentais compartilham a amostra e a mesma instância do traço. A concatenação, contando o nó uma vez, recupera exatamente as bordas e alturas originais. O ensaio ainda não percorre a volta mista com duas fases produzidas pelo Domain. Para aceite faltam os testes do resultado real para Φ final e Φ zero, número de emendas por traço fechado e continuidade em todas as outras divisas.

### 15.2. Precisão do arco com a mesma malha

O teste compara a acumulação atual por cordas com um protótipo de subdivisão adaptativa do comprimento geométrico do traço. A referência independente amostra a curva em intervalos de 1 cm e verifica a autoconvergência com 2 cm. O protótipo usa o estimador obtido ao passar de duas para quatro cordas por intervalo, com correção de Richardson e refinamento adicional quando a estimativa ultrapassa 5 × 10⁻⁷ m por metro de intervalo no parâmetro de estaca. Esse estimador orienta o refinamento. A comparação com a referência é empírica.

Em produção, recomenda-se integrar durante a construção do traço, usando a geometria da via ou da transição, e guardar apenas os comprimentos derivados necessários à fase. Os pontos extras do integrador não entram na malha nem exigem armazenar via e estaca em `ResolvedStroke`. Ao atravessar uma quebra de fórmula geométrica da transição ou a origem topológica, tratar os intervalos separadamente. Conservar C1 e a semente da cadeia, sem ajustar a fase pelo perímetro.

O ensaio mede separadamente o erro terminal, o maior erro intermediário nas amostras e nos pontos médios projetados sobre a corda, e os maiores erros de comprimento de traço e vão, medidos com a fase interpolada na mesma malha. Para a próxima implementação, **1 mm para erro terminal e intermediário nas redes da suíte é um alvo proposto**, sujeito à revisão do responsável. O limite local aprovado de ±10 mm continua aplicável. Um alvo global para cadeias arbitrariamente longas exige especificar a escala de teste e uma política de orçamento de erro. Não usar a tolerância de malha como garantia do integrador.

O número de avaliações geométricas é uma indicação de trabalho, sem equivalência direta a tempo de quadro. Antes do aceite, medir tempo de reconstrução e alocação no Domain com uma rede representativa. Medir a volta completa do anel com transição só depois de aplicar e validar o contrato das duas fases. O anel homogêneo já serve à comparação controlada de comprimento.

### 15.3. Resultados da cópia de revisão

O nó 1 contém quatro cortes de traços no interior da transição. As posições verificadas na geometria reconstruída permaneceram iguais dentro de 1 µm após inversão da via incidente, Undo e reabertura do UWR1, inclusive ao reabrir a versão invertida. Os testes comparam as amostras, a posição do corte e o ID da origem. A fase final do anel misto só poderá ser verificada com a volta canônica do Domain.

As células abaixo indicam erro atual → erro do protótipo, em milímetros. Os máximos de cada coluna podem vir de traços diferentes. Os números locais muito pequenos são diferenças observadas contra a referência de 1 cm, sem garantia absoluta nessa escala.

| Cenário | Acumulado terminal | Fase intermediária | Traço | Vão |
|---|---:|---:|---:|---:|
| Peças em cadeias com transição | 6,436185 → 0,004175 | 6,422743 → 0,020495 | 0,198108 → 0,000011 | 0,370486 → 0,000017 |
| Laboratório sem transição | 4,758687 → 0,000078 | 4,740094 → 0,000190 | 0,123745 → 0,000003 | 0,370946 → 0,000010 |
| Curva de 90° | 6,258691 → 0,000047 | 6,234134 → 0,000244 | 0,123957 → 0,000001 | 0,371397 → 0,000003 |
| Curva em S | 6,510513 → 0,000043 | 6,484921 → 0,000258 | 0,123779 → 0,000001 | 0,371339 → 0,000003 |
| Anel homogêneo | 25,034763 → 0,000187 | 25,010206 → 0,000377 | 0,123957 → 0,000001 | 0,371507 → 0,000003 |

Em 2.364 intervalos, o protótipo executou 29.624 avaliações da geometria, contra 952.360 avaliações na referência de 1 cm, excluído o cotejo de 2 cm. O cálculo atual de cordas usa os pontos existentes e não paga esse custo de reavaliação. A flecha máxima medida da referência foi 0,0528 mm e a maior diferença local entre os passos de 2 cm e 1 cm foi 0,0004 mm nesta execução. Foram conferidos 403 traços, 403 vãos e 2.434 amostras. O refinamento passou nos limites experimentais da suíte. A compilação netstandard2.1 terminou sem avisos nem erros.

**Escopo desta rodada:** documentação, testes e protótipo dentro da suíte. A integração do resultado de fase e do cálculo adaptativo no Domain ainda está pendente. O renderizador, o UWR1 e os Regional Packs não fazem parte desta rodada.

## 16. M4.3 integrado no Domain · aguardando revisão final

A implementação usa a direção canônica e a origem topológica de `BoundaryChains`. A preparação de fase pelo `StrokeBuilder` avalia a geometria da via e da transição no Domain e guarda o arco de cada intervalo. `StrokePhases.Compute` usa esses arcos por padrão e rejeita traços não preparados. A variante por cordas é explícita e serve à comparação. A preparação é opcional na construção para manter o caminho atual do cliente fora do M4.3. Via e estaca por amostra permanecem restritas ao observador de diagnóstico dos testes.

Quando o nó de origem está dentro da transição, os intervalos de fase compartilham a mesma instância de traço e a mesma amostra. O resultado de cada volta começa pelo menor ID de nó na direção canônica, com fase zero, e termina na amostra coincidente com a fase final acumulada. A própria geometria da divisa não é subdividida. `SlicesOf` expõe os dois extremos. A consulta antiga de um vetor por traço rejeita essa ambiguidade. Trechos abertos mantêm a continuidade de C1 e a regra D3, sem reiniciar apenas porque passam pelo nó de origem de uma cadeia de vias.

### 16.1. Anel misto e invariâncias

- O ensaio com o pacote USA encontra quatro cortes internos na transição do nó 1. As duas marcas brancas fecham uma volta, com fase final e zero na mesma amostra e continuidade nas outras emendas. Os dois bordos amarelos formam trechos abertos, porque mudam de grupo ao chegar à dupla central. Eles preservam a fase ao atravessar o corte. Forçar uma volta nesses casos violaria a identidade de traço já aprovada.
- Um controle usa quatro traços contínuos fisicamente correspondentes na mesma geometria de anel misto, com grupos definidos somente no teste. Todas as quatro voltas têm exatamente uma emenda cada, no mesmo nó topológico, e nenhum vértice muda. Os dois valores são verificados em cada um dos quatro cortes.
- Foram comparados 782 pontos comuns do cenário com pacote após inversão da via incidente, incluindo os dois lados dos quatro cortes. A diferença ficou abaixo de 0,000001 mm na precisão exibida, também no controle de quatro voltas. Reconstrução, Undo, Redo e reabertura do UWR1 passaram nos dois casos. O contrato e o benchmark rodam na suíte .NET, sem evidência nova de renderização.

### 16.2. Precisão observada

Cada célula mostra cordas → integração adaptativa do Domain, em milímetros. Os máximos vêm do oráculo independente e podem corresponder a traços diferentes. O erro intermediário inclui amostras interiores e pontos médios projetados na corda, sem contar a amostra terminal do trecho.

| Cenário | Acumulado terminal | Fase intermediária | Traço | Vão |
|---|---:|---:|---:|---:|
| Curva de 90° | 6,258691 → 0,000047 | 6,234134 → 0,000244 | 0,123957 → 0,000001 | 0,371397 → 0,000003 |
| Curva em S | 6,510513 → 0,000043 | 6,484921 → 0,000258 | 0,123779 → 0,000001 | 0,371339 → 0,000003 |
| Cadeias com transição | 7,084175 → 0,004178 | 7,001471 → 0,020495 | 0,198108 → 0,000011 | 0,370486 → 0,000017 |
| Anel homogêneo | 25,034763 → 0,000187 | 25,010206 → 0,000377 | 0,123957 → 0,000001 | 0,371507 → 0,000003 |
| Anel misto USA, voltas fechadas | 24,639752 → 0,000231 | 24,638950 → 0,001170 | 0,123958 → 0,000006 | 0,383321 → 0,000024 |
| Anel misto, controle de quatro voltas | 24,666434 → 0,000231 | 24,665632 → 0,001171 | 0,123958 → 0,000008 | 0,383469 → 0,000024 |

Os **403 traços e 403 vãos históricos** foram preservados e passaram pelo limite local aprovado de ±10 mm com a fase adaptativa. Os novos ensaios mistos mantiveram o erro local dentro desse limite. Os máximos do Domain foram 0,004178 mm terminal e 0,020495 mm intermediário nos cenários medidos. O integrador usa o estimador da §15.2 e acusa falta de convergência em vez de substituir silenciosamente o arco por uma corda. A precisão abaixo da diferença entre referências deve ser interpretada como medição comparativa, sem garantia absoluta descolada da precisão do oráculo.

### 16.3. Custo de reconstrução

.NET 10 Release, cinco redes reconstruídas em cada medição, com 3.610 amostras ao todo, sem observador de diagnóstico e sem incluir a integração de referência. Foram 11 repetições após aquecimento, alternando a ordem dos dois métodos. O tempo inclui reconstruir cadeias, resolver marcas, construir os traços e calcular as fases. Mede o lote e não o tempo por quadro ou por intervenção incremental.

| Caminho | Mediana | p95 do lote | Alocação na thread |
|---|---:|---:|---:|
| Cordas | 1,805 ms | 15,607 ms | 2.680.328 B |
| Adaptativo | 39,211 ms | 137,372 ms | 3.007.048 B |
| Diferença | +37,406 ms | +121,765 ms | +326.720 B |

O refinamento executou 5.379 subdivisões recursivas além dos intervalos iniciais e 39.096 avaliações de geometria. Os vetores de intervalo acrescentaram 28.128 B úteis retidos no lote, sem contar cabeçalhos. O p95 é a maior observação com 11 repetições, portanto é sensível a ruído local. O alvo de edição incremental continua por validar em rede maior. Nenhuma tolerância foi relaxada para obter estes números.

Suíte completa e compilação `netstandard2.1` passaram, com zero avisos e erros no build. A preparação e validação ficam na cópia isolada para revisão. M4.3 sem aceite final. M4.4 segue sem autorização.

## 17. M4.4 · Fase por traço na malha

O M4.3 foi aprovado com erro terminal máximo de 0,004178 mm e intermediário de 0,020495 mm nas redes medidas. Os 403 traços e 403 vãos do conjunto histórico passaram no limite de ±1 cm. O custo de referência aprovado com ressalva permanece o da §16.3.

O cliente reúne os traços que serão desenhados depois dos recortes de travessias e bocas de junção. O Domain prepara o arco e resolve a fase sobre toda a rede do layout. A malha copia a fase de cada amostra para o UV longitudinal e divide pelo período apenas nos tracejados. Nas emendas internas, a chegada e a saída recebem vértices coincidentes com UVs próprios. Os recortes e os resultados dos resolvedores continuam definindo onde cada traço nasce e termina.

O cache compara a identidade da divisa, o recorte da emenda e as fases por amostra, além das informações de geometria e travessia já usadas. A prévia prepara o plano do layout proposto quando precisa desenhar as vias vizinhas recortadas pela operação.

Foram comparadas 128 malhas em seis estados por resolvedor, com 78.936 vértices por modo no total. Posições, índices, cores, estilos de pintura e UV transversal coincidiram nos dumps. As diferenças registradas ficaram no UV longitudinal da pintura. A Unity gerou oito recortes por modo. A reta isolada teve PNG idêntico byte a byte, e o cruzamento em T e a transição Bike Collector → Local mantiveram todos os pixels. Nas curvas e demais transições, a fase dos tracejados acompanhou o arco da própria divisa sem forçar alinhamento lateral. Os modos semântico e legado produziram a mesma comparação.

Uma sonda da Unity verificou os UVs da transição no anel misto antes e depois de inverter, desfazer, refazer e reabrir o UWR1. As duas marcas brancas receberam fase final e zero em pares de vértices coincidentes, e os dois bordos amarelos conservaram a continuidade. Nenhum triângulo liga os dois lados da emenda. O cache rejeitou uma mudança de arco com a assinatura anterior do eixo idêntica. A suíte do modelo, a compilação em `netstandard2.1` e o teste PlayMode existente passaram.

M4.4 aprovado após inspeção no Play dos quatro cenários do contrato C1. O M4.5 foi autorizado para medição de desempenho, memória e cache.

## 18. M4.5 · Desempenho, memória e cache

**Situação.** Medição concluída, em revisão. O critério de regressão máxima de 20% no cenário de 31 junções (§6) foi excedido.

Na Unity 6000.7.0f1, com os mesmos 31 T, 93 vias e 124 peças, o `Bake` a frio passou de 25,749 ms para 46,040 ms de mediana (+78,8%). Nas 50 edições locais, passou de 0,833 ms para 27,202 ms. O modelo refez uma junção por edição. O cliente refez quatro malhas e calculou a fase para a rede inteira.

| Rede sintética | Vias / peças | Partes de traço / subdivisões | `Bake` a frio | `Bake` local | `Bake` global | Payload retido frio / cache quente |
|---|---:|---:|---:|---:|---:|---:|
| Pequena | 16 / 20 | 80 / 406 | 62,63 ms | 40,20 ms | 43,99 ms | 9,5 / 19 KiB |
| Média | 64 / 80 | 320 / 1.624 | 172,80 ms | 166,24 ms | 170,20 ms | 38 / 76 KiB |
| Grande | 256 / 320 | 1.280 / 6.496 | 857,28 ms | 790,45 ms | 794,57 ms | 152 / 304 KiB |

São medianas de 11 execuções por caso, sem renderizar quadros. Na rede grande, o arco isolado consumiu 560,00 ms na edição local e o encadeamento, 169,36 ms. O plano completo levou 789,42 ms. O cache refez dez malhas no corredor alterado, nove apenas pela fase. O cache reaproveitou as outras 310 e foi seletivo também em Undo/Redo. A edição global refez todas as peças. Sem edição, o cache reaproveitou todas as malhas e o plano voltou a calcular todos os arcos. O cache pode reter os vetores da geração anterior das peças reaproveitadas, além dos vetores do plano corrente.

A reexecução da suíte do M4.3 em .NET 10 Release, nas cinco redes originais, manteve 5.379 subdivisões, 28.128 B úteis de intervalos adicionais, precisão máxima acumulada e intermediária de 0,004178 mm e 0,020495 mm e os 403 traços e 403 vãos dentro de ±1 cm. A mediana adaptativa foi 36,251 ms, ante 39,211 ms na referência original. Esses tempos são do lote de referência no Domain.

Em revisão, propõe-se reaproveitar intervalos com geometria e recorte estáveis, repropagar a fase nas cadeias afetadas, indexar sucessores pelas relações de divisa e compartilhar dados equivalentes entre plano e cache. O relatório, os CSVs, a sonda e os logs foram preservados na cópia isolada. M5 pendente.

## 19. M4.5a–c · Reaproveitamento incremental de arco e fase

**Situação.** As três propostas da §18 foram implementadas, na ordem autorizada, e estão em revisão. A precisão, a continuidade C1 e a estabilidade do cache foram preservadas. O cenário de 31 junções **continua acima** do limite de 20% no `Bake` completo sem cache: ficou em +53%. O restante do custo vem do arco calculado a frio e da reconstrução do plano de sinalização, que as três propostas não cobrem.

### 19.1 Alterações

- **M4.5a, no Domain.**
  - `StrokeArcWork` guarda os intervalos de arco de cada traço sob uma chave exata: a curva de origem, a posição do traço e os parâmetros de amostragem, comparados bit a bit.
    - **Curva de origem:** o `Alignment` da via ou o `JunctionPatch` da transição, comparados por referência. Os dois são imutáveis, e o layout só reaproveita o objeto quando a geometria não mudou.
    - **Posição do traço:** a fração transversal na via; o grupo e o índice do traço na transição.
  - Uma chave idêntica devolve o mesmo vetor; qualquer diferença integra de novo. A memória guarda só a geração anterior.
  - `StrokePhases.Compute` aceita o resultado anterior. Um trecho reaproveita os vetores de fase só quando coincidem exatamente a semente, a sequência de partes (vetor de intervalos, sentido e corte) e as pontas centrais que definem as cordas nas emendas. Os demais trechos são recalculados inteiros; isso inclui os que mudaram só porque a fase de entrada mudou a montante.
- **M4.5b, no Domain.** `Linked` só aceita a mesma divisa ou uma divisa seguinte na cadeia. Por isso, os candidatos a emenda passaram a vir de um índice por divisa, que entrega exatamente esses pares. A condição de emenda, a contagem de sucessores e antecessores, a rejeição de ambiguidades, a origem canônica e os cortes dos anéis não mudaram. Proximidade geométrica isolada continua sem ligar traços.
- **M4.5c, no Client.**
  - Quando a malha continua válida, o cache passa a apontar para os dados da geração vigente e libera a anterior.
  - A comparação de fases reconhece o vetor compartilhado sem percorrer as amostras (`PhaseSlice.SamePhases`).
  - O plano recebe a geração anterior, tanto no `Bake` quanto na prévia.
- **Sem mudança:** UWR1, persistência, Regional Packs, regras, tolerâncias, critérios de subdivisão e a integração em si.

### 19.2 Medições

As quatro versões rodaram com a mesma sonda do M4.5, na mesma cópia isolada e na mesma sessão: inicial, a, a+b e a+b+c. Este computador mediu tempos absolutos maiores que os da §18; por isso, as comparações abaixo são sempre dentro da mesma rodada. Os valores são medianas em milissegundos.

**31 junções** (93 vias, 124 peças, 248 traços, nenhuma subdivisão):

| Versão | Eixo a frio | Arco a frio | Regressão a frio | Eixo, edição local | Arco, edição local | Arco: cálculo / encadeamento (local) |
|---|---:|---:|---:|---:|---:|---:|
| Inicial | 34,75 | 56,30 | +62,0% | 1,04 | 33,49 (32,3×) | 10,31 / 5,90 |
| a | 32,06 | 60,71 | +89,4% | 0,97 | 24,21 (24,9×) | 0,57 / 6,45 |
| a+b | 32,26 | 50,83 | +57,5% | 1,03 | 17,92 (17,4×) | 0,56 / 0,68 |
| a+b+c | 34,21 | 52,38 | **+53,1%** | 0,99 | 17,64 (17,9×) | 0,55 / 0,67 |

O M4.5a não age a frio. A variação entre as versões inicial e a, a frio, é ruído: o cálculo do arco ficou em 10,2 e 10,4 ms. Na versão final, o `Bake` a frio tem 27,95 ms de plano: 10,05 ms de arco, 0,63 ms de encadeamento e o restante em resolução das marcas, seções e construção dos traços. Na edição local, 240 dos 248 traços reaproveitaram o arco e a fase, e o cache refez 4 malhas.

**Redes sintéticas, `Bake` total** (inicial → a → a+b → a+b+c):

| Rede | A frio | Cache quente | Edição local | Edição global |
|---|---|---|---|---|
| Pequena | 58,3 → 53,2 → 55,0 → 57,8 | 49,0 → 3,8 → 4,5 → 5,2 | 52,7 → 17,0 → 15,9 → 17,2 | 54,7 → 50,3 → 54,6 → 54,1 |
| Média | 229,7 → 215,3 → 210,6 → 208,9 | 213,9 → 30,7 → 18,3 → 22,5 | 216,9 → 40,9 → 31,3 → 31,1 | 205,6 → 198,5 → 192,1 → 197,5 |
| Grande | 1.033 → 993 → 762 → 753 | 983 → 295 → 65,5 → 64,2 | 990 → 294 → 73,8 → 82,1 | 1.096 → 954 → 744 → 748 |

Detalhe da edição local na rede grande, na versão final:
- **Arco:** 10,9 ms; 4 traços integrados (91 subdivisões) e 1.276 reaproveitados, com 6.496 subdivisões vigentes.
- **Encadeamento:** 5,5 ms; foram examinados 1.920 pares, contra 1.638.400 na versão inicial.
- **Fases:** 4 trechos recalculados, com 24 partes a jusante cujo arco foi reaproveitado, e 252 trechos reaproveitados.
- **Cache:** invalidou 10 peças, 9 delas só pela fase.

Undo e Redo repetiram os mesmos números. As edições globais reintegraram todos os traços, sem reaproveitar nenhum.

**Memória.** A medição conta os vetores de arco e de fase distintos, por referência:

| Rede | Arco + fase no plano | Só no cache (inicial → final), cache quente | Chave adicional (parâmetros) | Heap retido com cache quente (inicial → a+b → a+b+c) |
|---|---:|---:|---:|---:|
| Pequena | 9,5 KiB | 9,5 → 0 KiB | 5,1 KiB | 1,28 → 1,34 → 1,08 MiB |
| Média | 38 KiB | 38 → 0 KiB | 20,3 KiB | 3,48 → 3,66 → 2,73 MiB |
| Grande | 152 KiB | 152 → 0 KiB | 81 KiB | 10,56 → 14,01 → 8,89 MiB |

- O reaproveitamento das versões a e a+b já eliminou os vetores duplicados entre o plano e o cache.
- Até o M4.5b, porém, o cache ainda retinha os traços e as peças da geração anterior, e o heap cresceu.
- O M4.5c liberou essa geração: na rede grande, o heap retido ficou abaixo do inicial com cache quente (8,89 MiB, contra 10,56 MiB) e com edição local (9,86 MiB, contra 9,89 MiB).
- O custo adicional da chave exata é de 81 KiB na rede grande.

### 19.3 Validação

- **Precisão:** a suíte do modelo (.NET 10 Release) manteve as 5.379 subdivisões e as 39.096 avaliações, com precisão terminal e intermediária de 0,004178 mm e 0,020495 mm. Os 403 traços e 403 vãos seguem dentro de ±1 cm. A mediana adaptativa do lote de referência caiu de 36,25 ms para 25,95 ms.
- **Preparação incremental contra a do zero:** em todas as situações abaixo, a preparação incremental ficou idêntica, bit a bit, a uma preparação do zero, em intervalos, cortes, trechos, sementes e fases:
  - sem edição, edição local, Undo, Redo, alongamento a montante e edição global;
  - inversão do eixo, Undo da inversão e reabertura do UWR1, no anel homogêneo, no anel misto, no laboratório e na curva em S.
- **Comportamento verificado nos mesmos testes:**
  - sem edição, reaproveita os 40 arcos e os 8 trechos do corredor;
  - a edição global não reaproveita nenhum arco de outra posição;
  - a mudança só de fase foi verificada: a segunda via mantém o vetor de arco e recebe fase nova.
- **Cache na Unity:**
  - a sonda confirmou que Undo restaura a assinatura original das malhas;
  - repetir o `Bake` após Redo não refaz nada;
  - as edições locais não invalidaram peças de outros corredores.
- **Malhas e recortes:** a versão final gerou malhas e recortes de GPU idênticos byte a byte aos da versão inicial, nos dois modos. Ver §19.5.
- **Compilação e testes:** `netstandard2.1` com 0 avisos e 0 erros; teste PlayMode 1/1 aprovado na versão final.

### 19.4 Gargalos remanescentes e propostas para aprovação

1. **Plano global de sinalização.** A cada `Bake`, o plano ainda resolve as marcas, recalcula as seções e constrói os traços de todas as vias. Na edição local, isso explica quase todos os 17,6 ms das 31 junções e cerca de 65 ms da rede grande. **Proposta:** reaproveitar, por peça, a resolução e os `ResolvedStroke` quando a via, o perfil, os recortes e a relação com a cadeia não mudaram.
2. **Seções calculadas duas vezes.** O plano e a malha chamam `layout.Sections` separadamente; isso custa cerca de 4 ms a frio nas 31 junções. **Proposta:** compartilhar as linhas de seção entre o plano e a malha.
3. **Arco a frio.** Sem nada a reaproveitar, a integração custa cerca de 10 ms nas 31 junções e cerca de 655 ms na rede grande. Duas propostas:
   - reaproveitar a avaliação da ponta comum entre intervalos vizinhos, que dá o mesmo ponto e o mesmo resultado bit a bit e evita cerca de um quinto das avaliações sem subdivisão;
   - decidir se traços contínuos precisam de arco adaptativo, já que a fase deles não forma tracejado. Esta segunda muda o contrato do M4.4 e exige decisão de produto.
4. **Limite de 20% a frio.** Mesmo com as propostas 1 a 3, a estimativa para as 31 junções a frio continua acima de 20%, porque a integração exata de todos os traços é trabalho novo em relação à versão pelo eixo. Atingir o limite exige escolher entre:
   - aceitar um limite próprio para o `Bake` a frio, mantendo o de 20% para edições;
   - reduzir o conjunto de traços integrados (proposta 3, segunda opção).

### 19.5 Evidências

As sondas, os CSVs por versão, os logs, o resumo e a comparação de malhas e recortes estão em `evidencias/m45-otimizacao`, na cópia isolada `Urbanworks-M44`.

O M4.5 aguarda revisão.

## 20. M4.5d–f · Plano de sinalização por peça, seções compartilhadas e ponto comum do arco

**Decisões da revisão da §19.**
- O `Bake` a frio terá um orçamento próprio, cujo número só será fixado depois de consolidadas as medições de referência.
- O limite de 20% continua valendo para as edições.
- O arco adaptativo de todos os traços, o contrato C1 e a precisão continuam como estão.
- Deixar de integrar os traços contínuos está descartado.

**Situação.** Implementado e em revisão. O M4.5 ainda não está concluído.

### 20.1 Alterações

- **M4.5d · Plano por peça** (`Client/MarkingArcPlan`, apoiado no Domain).
  - Uma peça anterior é reaproveitada inteira, com a resolução das marcas, as seções e os `ResolvedStroke`, quando coincidem exatamente:
    - a via ou a transição (objetos imutáveis, comparados por referência);
    - o perfil e o resolvedor;
    - os recortes nas duas pontas e as travessias;
    - a coordenada da cadeia;
    - para cada divisa desenhada, as relações na cadeia: sentido canônico, origem topológica e divisas anteriores e seguintes na mesma ordem (`BoundaryChains.SameRelations`).
  - Qualquer diferença reconstrói a peça.
  - Os arcos das peças reaproveitadas passam à geração vigente (`StrokeArcWork.Carry`).
  - As fases continuam resolvidas pela geração vigente, com o reaproveitamento por trecho da §19.
- **M4.5e · Seções compartilhadas.** O plano calcula as seções de cada via uma única vez e as entrega à malha da mesma via, no mesmo layout. A malha deixou de chamar `layout.Sections` quando o plano já tem as seções.
- **M4.5f · Ponto comum do arco** (`StrokeArcWork`).
  - A ponta final de um intervalo é a ponta inicial do seguinte. A função avaliada é pura, então o ponto é avaliado uma única vez.
  - O reaproveitamento só acontece com o mesmo parâmetro, comparado pelos bits.
  - Integração, critério de parada e subdivisões não mudaram.

### 20.2 Equivalência

- **M4.5f.** Nas seis redes do modelo, os intervalos dos 134 traços ficaram idênticos bit a bit com e sem o reaproveitamento. As subdivisões foram as mesmas nos dois casos (5.507), e as avaliações caíram de 41.028 para 37.362. A suíte manteve as 5.379 subdivisões da referência do M4.3, a precisão terminal e intermediária de 0,004178 e 0,020495 mm e os 403 traços e 403 vãos dentro de ±1 cm.
- **M4.5d/e.** Uma sonda na Unity comparou, em 25 passos, o plano incremental com um plano do zero.
  - **O que foi comparado:**
    - no plano: seções, recortes, identidade dos traços, geometria, coordenadas, divisas ligadas, amostra topológica, intervalos de arco e fases, tudo bit a bit;
    - nas malhas: a assinatura completa das malhas do `Bake` incremental contra a de um `Bake` do zero.
  - **Situações cobertas:**
    - no corredor: edição local, Undo, Redo, alongamento a montante, edição global, Undo global, inversão, Undo da inversão e reabertura do UWR1;
    - nas 31 junções: edição local, Undo e Redo;
    - no anel homogêneo e no anel misto: inversão da via de menor ID, Undo, Redo e reabertura do UWR1.
  - **Resultado:** todos os passos idênticos.
  - **Quando a peça não é reaproveitada:** alongamento a montante, inversão, edição global e reabertura. Nesses casos a coordenada da cadeia muda ou os objetos são novos, e a peça é reconstruída. Os arcos dos traços com geometria inalterada continuam reaproveitados pela chave exata.
- **Malhas e recortes.** A versão final gerou malhas e recortes de GPU idênticos byte a byte aos da versão inicial do M4.5, nos dois modos.
- **Testes.** O teste PlayMode passou (1/1), e `netstandard2.1` compilou com 0 avisos e 0 erros.

### 20.3 Medições

As três versões (inicial, a+b+c e d–f) rodaram na mesma sessão da Unity e com a mesma sonda. Esta sessão foi mais rápida que a da §19, por isso os valores absolutos não se comparam entre as duas seções. Os valores são medianas em milissegundos.

**31 junções** (93 vias, 124 peças, 248 traços):

| Versão | Eixo a frio | Arco a frio | A frio contra o eixo | Eixo, edição local | Arco, edição local | Local contra o eixo |
|---|---:|---:|---:|---:|---:|---:|
| Inicial | 17,75 | 31,88 | +79,6% | 0,61 | 17,58 | 28,8× |
| a+b+c | 18,68 | 29,46 | +57,7% | 0,70 | 12,11 | 17,2× |
| d–f | 18,28 | 23,97 | +31,2% | 0,59 | **1,68** | **2,8×** |

Na edição local da versão d–f:
- **peças do plano:** 90 reaproveitadas e 3 reconstruídas, com 3 seções calculadas, contra 93 antes;
- **traços:** 240 levados e 8 integrados;
- **malhas:** 4 refeitas;
- **tempo:** o plano levou 1,41 ms, dos quais 0,18 ms de arco e 0,40 ms de encadeamento e fases.

A frio, nas 11 execuções, o eixo variou de 15,7 a 23,0 ms e o arco, de 22,2 a 28,6 ms.

**Redes sintéticas, versão d–f** (inicial → d–f):

| Rede | A frio | Sem edição | Edição local | Edição global |
|---|---|---|---|---|
| Pequena (16 vias) | 28,2 → 36,6 | 26,8 → 0,49 | 28,5 → 9,1 | 28,1 → 47,8 |
| Média (64 vias) | 123,6 → 150,1 | 112,0 → 2,4 | 109,6 → 14,1 | 114,1 → 116,5 |
| Grande (256 vias) | 584 → 446 | 684 → 9,4 | 570 → 15,6 | 595 → 442 |

Detalhe da rede grande, versão d–f:
- **Edição local:**
  - **peças:** 319 reaproveitadas e 1 reconstruída, com 1 seção;
  - **traços:** 4 integrados (91 subdivisões) e 1.276 reaproveitados;
  - **fases:** 4 trechos recalculados, com 24 partes a jusante só pela fase;
  - **malhas:** 10 invalidadas, 9 delas só pela fase.
- **Undo e Redo:** repetiram os mesmos números.
- **Edição global:** 320 peças reconstruídas, 256 seções e nenhum arco reaproveitado.
- **A frio:** a malha não recalculou nenhuma seção, porque usou as do plano.

As redes pequena e média tiveram dispersão alta nesta sessão: o p95 da pequena a frio foi de 84 ms. As diferenças a frio entre as versões, nessas duas redes, ficam dentro do ruído; o trabalho a frio é o mesmo.

**Memória, rede grande:**

| | Inicial | d–f |
|---|---:|---:|
| Arco + fase do plano | 152 KiB | 152 KiB |
| Vetores só do cache, sem edição | 152 KiB | 0 |
| Chave exata do arco (adicional) | — | 81 KiB |
| Heap retido sem edição / edição local | 11,73 / 11,64 MiB | 7,94 / 7,04 MiB |
| Crescimento de heap por `Bake`, sem edição / edição local | 3,13 / 3,72 MiB | 2,90 / 3,63 MiB |

### 20.4 Situação contra os critérios

- **Edição local nas 31 junções:** 1,68 ms, contra 0,59 ms pelo eixo, ou seja, 2,8 vezes. **O limite de 20% não foi atingido.** O restante é trabalho global que ainda acontece em toda edição:
  - o encadeamento e a resolução das fases de toda a rede (0,40 ms);
  - a construção das cadeias, a verificação de chave das 93 peças e a distribuição das fases nos recortes de todas as peças;
  - a verificação de cache das 124 malhas.
- **`Bake` a frio:** +31% nesta sessão, contra +58% da versão a+b+c e +80% da inicial. Com a dispersão observada, o orçamento próprio precisa de medições consolidadas em várias sessões antes de ser fixado.
- **Precisão, C1, cache e equivalência:** preservados, como mostra a §20.2.

### 20.5 Propostas para aprovação

1. **Fases por cadeia afetada.** Reaproveitar o encadeamento e os resultados por trecho sem percorrer toda a rede. Os trechos cujas peças foram todas reaproveitadas e cuja fase de entrada não mudou herdam o resultado anterior, inclusive a distribuição nos recortes; só as cadeias que tocam peças reconstruídas são encadeadas de novo.
2. **Cadeias de divisa incrementais.** Reconstruir `MarkingChains` só nas sequências que tocam nós alterados.
3. **Orçamento a frio.** Repetir as 31 junções e a rede grande em pelo menos três sessões independentes e fixar o orçamento sobre a mediana e o p95 consolidados.

### 20.6 Evidências

Os CSVs, os logs, as sondas (inclusive a de equivalência), o resumo e as assinaturas das malhas e recortes estão em `evidencias/m45-otimizacao/rodada2`, na cópia isolada `Urbanworks-M44`.

O M4.5 aguarda revisão. M5 pendente.
