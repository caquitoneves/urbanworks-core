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
  - **anel:** cada anel começa no traço de menor coordenada (nó de origem), com uma única emenda ali.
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
- **Erro acumulado da fase por cadeia:** no máximo **25,03 mm**. É deslocamento de fase, não de comprimento de traço, e é coerente com a estimativa da §4.5.
- A tolerância própria para o arco **não foi necessária**.

**Também:** `netstandard2.1` com 0 avisos e 0 erros. Na Unity, a cópia isolada compilou, e as malhas dos seis estágios e os sete recortes com GPU ficaram **idênticos byte a byte aos do M4.2** nos dois modos (o renderizador ainda não consome a fase).

**Arquivos alterados no M4.3:**
- **Domain:** `StrokePhases.cs` (novo, com `.meta`) e `ResolvedStroke.cs`;
- **checagens:** `JunctionChecks.cs`;
- **documentação:** esta proposta (§13) e o plano operacional.

O M4.4 não foi iniciado.
