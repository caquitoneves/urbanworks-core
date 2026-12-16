# Urbanworks — Catálogo inicial de elementos viários USA

Proposta de produto e pesquisa técnica · **v0.4 para revisão** · 14 de dezembro de 2026. Subordinada à [ADR 0007](../decisoes/0007-regras-regionais-e-jurisdicao.md#26-ressalva-do-aceite-responsável-do-projeto-14122026), à [U04.3](../especificacoes/u04.3-sinalizacao-horizontal.md) e ao [catálogo mestre de infraestrutura](infraestrutura/00-catalogo-mestre-infraestrutura.md). Continua sendo proposta: nenhum ID, valor ou regra daqui está aprovado nem implementado por este documento.

**Mudanças da v0.4.** A direção da v0.3 foi aprovada; esta versão fecha três ressalvas, sem novos elementos no P0.
- **A. Estados de ausência de marcação:** quatro estados distintos — pendente por falta de dados, desativada por decisão declarada, não aplicável por regra regional validada e ainda não implementada (§2.2, §2.4).
- **B. Operações de faixa:** a classificação considera geometria, topologia, continuidade física das faixas, continuidade dos percursos e destino dos fluxos. A regra rígida "transição em linha só tem adição ou redução" foi retirada; a distinção entre redução e *lane drop* fica registrada como limitação do modelo atual (§4.1).
- **D. Arterial indivisa de quatro faixas:** a classificação `standard` da dupla contínua não está fundamentada por completo nas fontes registradas. Ela passa a **Unverified**, e o visual atual fica como escolha explícita do cenário (§2.5).
- **C. Preservado:** a §7.1 não muda de conteúdo; só fica explícito o papel provisório das alternativas 4 e 5.
- A §1 passa a mostrar o que o produto sabe, não sabe, decidiu, recebe de regra regional, ainda não implementou e deixa para decisão futura.

**Mudanças da v0.3.** A direção da v0.2 foi aprovada; esta versão só esclarece quatro pontos.
- **A. Falta de dados:** separa três situações — regime de ultrapassagem desconhecido, necessidade da marcação desconhecida e decisão explícita de não representar (§2.4).
- **B. Operações de faixa:** passam a ser definidas por geometria, continuidade das faixas, continuidade dos fluxos e resultado para os veículos (§4.1). `usa.transition.lane-reduction.merge` passa a se chamar `usa.transition.lane-reduction`.
- **C. Regime de ultrapassagem:** a proposta de variantes de perfil foi retirada. As alternativas ficam comparadas e a questão fica pendente de decisão (§7.1).
- **D. Dupla amarela da arterial de quatro faixas:** separa geometria, função, regra regional e configuração de cenário (§2.5).
- A §1 ganha o quadro do que já está definido e do que depende de região, de trecho ou de decisão. A categoria **Unverified** entra na lista de papéis.

**Mudanças da v0.2.**
1. A linha amarela tracejada e a composição contínua com tracejada passam a P0 como **disponibilidade no catálogo**. A seleção automática pelo motor continua fora do P0 (§2.4).
2. Aparência, função semântica e condição de aplicação viram camadas separadas (§2.1–2.3). `usa.marking.edge-line` dá lugar às funções `Right Edge Line` e `Left Edge Line`. `usa.marking.double-yellow` passa a se chamar `usa.marking.double-solid-yellow`.
3. O nariz do canteiro passa a ser subcomponente do canteiro físico (§3).
4. Operações reutilizáveis e cenários de aceitação ficam separados (§4). A redução por convergência fica distinta do *lane drop*.

## 1. Resumo e seleção

P0 cobre três situações recorrentes no jogo:
- uma rua local de duas faixas;
- uma avenida com duas faixas por sentido e canteiro simples;
- uma interseção controlada com travessia.

A transição de duas faixas indivisas para quatro divididas é um **cenário de aceitação** que compõe operações P0 (§4.3). P1 amplia o leque de cenários. P2 fica reservado a controles e geometrias especializados.

A prioridade usa a utilidade para esses cenários, o reaproveitamento do motor, a evidência disponível e o custo de representar as condições de aplicação. É uma decisão de produto, sem alegação estatística de frequência.

Os 17 perfis existentes continuam sendo uma amostra de seções. Uma composição visível num perfil ou numa miniatura ainda pode depender de validação de sinalização. Os IDs seguintes são propostas de dados, com nomes exibidos em português e termos técnicos em inglês.

**Papéis distintos.**
- **P0, P1 e P2** são prioridade de produto: a ordem de suporte.
- **Standard**, **Guidance** e **Option** são categorias de texto do MUTCD.
- **Engineering Proposal** (**P** nas tabelas) é proposta do Urbanworks sem força normativa.
- **Unverified** é afirmação ou valor cuja fonte ainda não foi conferida no texto oficial. Corresponde aos estados "confirmada por busca, conferir no PDF" e "pesquisa pendente" da [matriz de referências](../referencias/usa-referencias-viarias.md), e às conferências pendentes da §5.
- **`dev-default`** é valor provisório do laboratório, isolado e nunca apresentado como conformidade ([ADR 0007 §2.6](../decisoes/0007-regras-regionais-e-jurisdicao.md#26-ressalva-do-aceite-responsável-do-projeto-14122026)).

Nenhum desses papéis se converte em outro.

**O que o produto sabe, não sabe e decidiu.**

| Categoria | O que inclui | Onde está |
|---|---|---|
| **O produto sabe** | Fatos geométricos derivados da rede (bandas, sentidos, posição das divisas, faixas com e sem par numa transição) e as definições deste catálogo quando aprovado: definições visuais, funções, subcomponentes e operações | §2.1–2.3, §3, §4.1 |
| **O produto não sabe** | Dados do trecho que não são deriváveis da geometria: regime de ultrapassagem por sentido, classe funcional, volume, velocidade, percurso e destino de cada faixa | Hoje não existem no modelo nem no UWR1 (§2.4, §4.1, §7.1) |
| **Explicitamente decidido** | Valores declarados por um cenário de aceitação, incluindo a decisão de não desenhar uma marcação, sempre com a origem registrada | §2.4, §2.5, §4.3 |
| **Determinado por regra regional** | Condições de aplicação validadas do pacote, com cor, largura, padrão, mão de circulação e fonte | Pacote USA; sobreposições estaduais pela ADR 0007 |
| **Ainda não implementado** | Capacidades previstas que o produto ainda não executa, identificadas como limitação, e nunca como ausência normativa | §2.4 (estado 4), §8 |
| **Depende de decisão arquitetural futura** | Onde e como os dados do trecho passam a existir e a ser persistidos | §7.1 e §8.2 |

## 2. Marcações

Todas as fontes F apontam para o **MUTCD federal, 11ª edição, revisão 1, dezembro de 2025**, ressalvadas as notas de conferência na seção 5. **S** é *Standard* condicionado ao âmbito da regra, **G** é *Guidance*, **O** é *Option* e **P** é proposta do Urbanworks. Quando a tabela indica largura normal, a faixa de **4–6 pol** é **S** em F1. Selecionar **6 pol** (0,1524 m) dentro dessa faixa é escolha do pacote.

### 2.1. Aparência, função e condição de aplicação

| Camada | Onde vive | O que define | O que não define |
|---|---|---|---|
| **Primitiva universal** | Motor (`Domain`) | Traço com deslocamento lateral, largura, padrão de segmento e vão em metros e *token* de cor. Composição de traços paralelos e recorte por máscaras. | Cor legal, largura normativa, país, estado ou qualquer condição de uso |
| **Definição visual** | Pacote USA | Uma aparência reutilizável montada com primitivas. Exemplo: `usa.marking.solid-white` é um traço contínuo, de *token* branco e largura normal. | Onde ou quando a aparência se aplica |
| **Função semântica** | Esquema comum dos pacotes (proposta) | O que a marca comunica na divisa: `Lane Boundary`, `Right Edge Line`, `Left Edge Line`, `Center Line`. O lado é observado **no sentido de circulação** do fluxo que a marca delimita. | Cor, largura ou padrão |
| **Condição de aplicação** | Pacote USA, com sobreposição explícita da jurisdição | Função + fatos de contexto do motor + dados exigidos → definição visual, com fonte e categoria | Geometria nova ou fato que o jogo não modela |

A região e a jurisdição aplicável resolvem cor, largura e padrão a partir da função e do contexto. O motor deriva o contexto da geometria pelo [BoundaryFacts](../../Assets/Urbanworks/Domain/BoundaryFacts.cs): bandas vizinhas, relação de fluxo e posição relativa ao sentido. A geometria e as primitivas não conhecem regras USA.

**Exemplo com `Solid White Line`.** A mesma definição visual atende a duas funções diferentes:
- `Lane Boundary`, onde cruzar entre faixas de mesmo sentido é desencorajado;
- `Right Edge Line`, quando o bordo é marcado.

Como as funções têm IDs próprios, uma jurisdição pode alterar a largura da linha de bordo sem tocar na linha de faixa, e vice-versa. A definição visual continua uma só.

**Lado no sentido de circulação.** `Right Edge Line` e `Left Edge Line` são relativos ao condutor do fluxo delimitado. Numa pista dividida, cada pista tem os seus dois bordos: o bordo interno, junto ao canteiro, é o esquerdo de cada sentido. Inverter o eixo do trecho não troca a função de nenhuma divisa, porque a função é calculada a partir do sentido de circulação, e não do sentido em que a via foi desenhada.

### 2.2. Funções semânticas e aplicação no pacote USA

| ID proposto da função | Função | Fatos do motor | Resolução USA proposta | Regra |
|---|---|---|---|---|
| `role.lane-boundary` | Separa faixas adjacentes de mesmo sentido | Duas faixas de rolamento, fluxo no mesmo sentido | `usa.marking.broken-white` onde cruzar com cuidado é permitido; `usa.marking.solid-white` onde é desencorajado | **S condicionado** F2 §§3B.06.01 e .05–06, com exceções em §3B.07. Usar a linha é **G** no caso geral de §3B.06.03 e **S** em freeways e interestaduais. |
| `role.right-edge` | Limite direito da pista | Borda direita do fluxo | `usa.marking.solid-white` quando o bordo é marcado | **S condicionado** F4 §3B.09.02. Quando marcar é exigido, recomendado ou permitido: F4 §3B.10 (**S/G/O** por classe, volume, largura e situação). Meio-fio, estacionamento e ciclovia podem alterar a decisão. |
| `role.left-edge` | Limite esquerdo da pista dividida ou de mão única | Borda esquerda do fluxo, junto a canteiro ou sem fluxo oposto adjacente | `usa.marking.solid-yellow` quando o bordo é marcado | **S condicionado** F4 §3B.09.03, observada §3E.04. F7 §3J.05.02 admite o uso junto a ilha elevada que separa sentidos opostos. |
| `role.center-line` | Separa sentidos opostos numa pista indivisa | Faixas adjacentes com fluxos opostos | Uma das três configurações de §2.4, conforme o regime de ultrapassagem por sentido | **S condicionado** F3 §§3B.01–03. A obrigatoriedade depende de classe, largura e volume (§3B.02). |
| `role.stop-line` | Ponto de parada na aproximação controlada | Aproximação com controle de parada | `usa.marking.stop-line` | F6 §3B.19 |
| `role.crosswalk` | Delimita a passagem de pedestres | Travessia ancorada na aproximação | `usa.marking.crosswalk.transverse` (P0) | F8 §§3C.03–04 |

As funções não levam prefixo regional porque descrevem a divisa, e não a regra. A proposta é que pertençam ao esquema comum dos pacotes, e não ao domínio: o motor continua só com fatos (dúvida 1 da §8).

Quando uma função não recebe marcação, o motivo é sempre um dos quatro estados da §2.4: pendente por falta de dados, desativada por decisão declarada, não aplicável por regra regional validada ou ainda não implementada. O resolvedor **nunca desenha marcação inventada**, e **ausência de dados não significa ausência de marcação**. Os `dev-default` existentes continuam isolados e identificados.

### 2.3. Definições visuais

| Prioridade e ID proposto | Nome e composição | Primitivas e aparência | Funções que a usam e limites |
|---|---|---|---|
| **P0** `usa.marking.solid-white` | Linha branca contínua · *Solid White Line*, simples | Um traço contínuo de largura normal e *token* branco | `role.lane-boundary` (cruzamento desencorajado) e `role.right-edge`. A linha larga e a proibição específica ficam fora deste caso. |
| **P0** `usa.marking.broken-white` | Linha branca tracejada · *Broken White Line*, simples | Um traço de largura normal com segmento e vão. **G** de 10 pés de traço e 30 pés de vão, ou proporção semelhante apropriada, F1 §3A.04.06. | `role.lane-boundary` onde cruzar com cuidado é permitido, F2 §3B.06.05 |
| **P0** `usa.marking.solid-yellow` | Linha amarela contínua simples · *Solid Yellow Line*, simples | Um traço contínuo de largura normal e *token* amarelo | `role.left-edge`. Pode acompanhar o canteiro sobre o asfalto. **Uma simples contínua amarela não é linha central de mão dupla**: o uso é vedado por F3 §3B.01.05. |
| **P0** `usa.marking.broken-yellow` | Linha amarela tracejada · *Broken Yellow Line*, simples | Um traço amarelo de largura normal com o padrão tracejado de F1 | `role.center-line`, ultrapassagem permitida nos dois sentidos. **S condicionado** F3 §3B.01.04A e §3B.03. Promovida de P1 a P0 como disponibilidade no catálogo (§2.4). |
| **P0** `usa.marking.solid-broken-yellow` | Contínua com tracejada · *One-Direction No-Passing Zone Markings*, composta | Dois traços amarelos paralelos, um contínuo e um tracejado, com pavimento visível no intervalo. Cada traço é associado a um sentido (§2.4). | `role.center-line`, ultrapassagem permitida em um único sentido. **S condicionado** F3 §3B.01.04B. |
| **P0** `usa.marking.double-solid-yellow` | Dupla amarela contínua · *Two-Direction No-Passing Zone Markings*, composta | Dois traços amarelos contínuos paralelos, com pavimento visível no intervalo. F1 §3A.04.03 recomenda intervalo de até duas larguras de um traço. **P** inicial do pacote de 6 pol de intervalo, sujeito ao caso aplicável. | `role.center-line`, ultrapassagem proibida nos dois sentidos. **S condicionado** F3 §3B.01.04C. O uso em vias indivisas de quatro ou mais faixas (§3B.01.06), com ressalvas para faixa reversível e faixa central de conversão, está **Unverified** (§2.5). Antes chamada `usa.marking.double-yellow`. |
| **P0** `usa.marking.stop-line` | Linha de retenção · *Stop Line*, transversal | Barra branca contínua nas faixas da aproximação controlada. **G** de 12–24 pol e, em interseção controlada com travessia marcada, recuo recomendado de pelo menos 4 pés nas condições de F6. | **S** para a forma e **G** para dimensões e implantação citadas, F6 §3B.19 e Fig. 3B-16. P0 limita-se a uma aproximação com obrigação de parada explícita. O caso de meio de quadra tem critérios próprios. |
| **P0** `usa.marking.crosswalk.transverse` | Travessia com linhas transversais · *Transverse Line Crosswalk*, transversal | Duas linhas brancas delimitam a passagem de pedestres. F8 Fig. 3C-1 indica 6–24 pol por linha e largura mínima de passagem de 6 pés no arranjo básico. | **S** de geometria e cor em F8 §3C.03 e **G** de contexto em §3C.04.01. O motor dimensiona o envelope e alinha as conexões de pedestres. Variantes de alta visibilidade e travessias de meio de quadra têm escopo próprio. |
| **P1** `usa.marking.dotted-white` | Linha branca pontilhada · *Dotted White Line*, simples | Traços e intervalos menores. **G** de 3/9 pés para o uso como linha de faixa em F1 §3A.04.07. A extensão pontilhada em junção ou taper tem outra orientação dimensional. | **S em situações específicas** de F2 §3B.07. A pontilhada na redução simples de faixa de F5 §3B.12.16 é **O**. Fica em P1 para não acrescentar um padrão que seria confundido com o tracejado ou aplicado indiscriminadamente. |
| **P1** `usa.marking.diagonal-crosshatch` | Hachura diagonal · *Diagonal Markings*, preenchimento | Traços inclinados recortados no polígono de uma área neutra. A cor segue o tipo de separação e as regras da ilha. | F7 §§3J.03 e 3J.05 e F9 §3B.25 têm **S/O** condicionados. As dimensões por uso estão pendentes. O taper de linhas da aproximação pode ser P0; o preenchimento diagonal opcional acrescenta pouco ao primeiro cenário urbano. |
| **P1** `usa.marking.crosswalk.high-visibility` | Travessia de alta visibilidade, transversal | Variantes com barras longitudinais, em escada ou em pares. Avaliar uma variante que reutilize a máscara P0. | **O** onde se busca conspicuidade adicional, F8 §3C.05. As condições aplicáveis de §3C.02 têm precedência. |

### 2.4. Linha central: tracejada, mista e dupla

**Recomendação: Broken Yellow em P0, como disponibilidade no catálogo.**
- `usa.marking.broken-yellow` e a composição `usa.marking.solid-broken-yellow` entram em P0 ao lado da dupla contínua.
- A **seleção automática** pelo motor continua fora do P0.

**Razões:**
- **As três configurações de F3 §3B.01.04 (A–C) compartilham as mesmas primitivas:** um traço amarelo normal, contínuo ou com o padrão de F1.
- **O custo de motor é marginal.** A U04.3c já resolve dois traços independentes e tracejado com fase contínua.
- **Sem elas, a rua local de duas faixas fica com uma representação errada.** Ela só poderia mostrar a dupla contínua, que comunica proibição de ultrapassar nos dois sentidos, mesmo onde o trecho a permite.
- **O que justificava P1 na v0.1 afeta a seleção, não a disponibilidade.** A edição de zonas de ultrapassagem depende de estudo de visibilidade (F3 §3B.03).

**Regime de ultrapassagem por sentido e configuração resultante:**

| Regime declarado | Definição visual | Traços | Regra |
|---|---|---|---|
| Permitido nos dois sentidos | `usa.marking.broken-yellow` | Um tracejado sobre a linha de referência da marcação | **S condicionado** F3 §3B.01.04A |
| Permitido em um único sentido | `usa.marking.solid-broken-yellow` | Tracejado do lado do fluxo autorizado; contínuo do lado do fluxo proibido | **S condicionado** F3 §3B.01.04B |
| Proibido nos dois sentidos | `usa.marking.double-solid-yellow` | Dois contínuos | **S condicionado** F3 §3B.01.04C |

Dois tracejados amarelos paralelos não são nenhuma dessas configurações: pertencem à faixa reversível, que está em P2 (§6).

**Associação de cada traço ao sentido.** Os dados guardam o regime **por sentido de circulação**, e não por lado:
- `forward` (o sentido em que o eixo do trecho foi desenhado) e `backward`;
- cada um com `passing: permitted | prohibited | unknown`.

A definição composta declara só que cada traço governa **o fluxo que circula do seu lado** da linha de referência. A mão de circulação é um fato do pacote. No pacote USA, o tráfego circula pela direita, então o fluxo `forward` passa à direita da linha central. O resolvedor faz a correspondência:
1. o traço do lado direito, com deslocamento +(w+g)/2, recebe o padrão do regime `forward`;
2. o traço do lado esquerdo, com −(w+g)/2, recebe o padrão do regime `backward`;
3. w é a largura do traço e g o intervalo, ambos do pacote.

O motor não precisa saber o que é ultrapassagem: recebe dois traços já resolvidos.

**Inversão do eixo.** Inverter o trecho troca `forward` por `backward` e inverte o sinal dos deslocamentos. Como o regime está guardado por sentido e se transforma junto com a inversão, o resultado no mundo é **idêntico**: o tracejado continua junto do mesmo fluxo físico.
- **Critério de aceite:** inverter e comparar posições, padrões e cores dos traços dentro da tolerância de corda.
- **Fase do tracejado:** segue a regra da U04.3 §4.3 e não depende do sentido de desenho. A medição pelo comprimento do próprio traço em curvas continua pendente (§8).

**Disponibilidade separada da seleção.**
- **No P0, a configuração é uma escolha explícita.** Ela vem de dado declarado: hoje, só a configuração de um cenário de aceitação. A origem desse dado nas redes do jogador continua pendente (§7.1).
- **O motor não infere uma configuração amarela pela geometria.** Fluxos opostos adjacentes só tornam a divisa candidata a `role.center-line`. Nem o número de faixas, nem a largura, nem o perfil escolhem entre as três configurações.

**Quatro estados de ausência de marcação.** Quando uma função não recebe marcação, o resultado resolvido carrega um destes estados. Eles não se confundem entre si.

| Estado | Quando ocorre | Comportamento do resolvedor | O que **não** significa |
|---|---|---|---|
| **1. Pendente por falta de dados** | Falta um dado exigido. Dois casos: (a) a linha central é aplicável, mas falta `passing` de um ou dos dois sentidos; (b) falta o dado que decide se a marcação se aplica, como classe, largura trafegável ou volume (F3 §3B.02) | Não desenha e não nega a marcação. Emite o diagnóstico de dados insuficientes, indicando a divisa e o dado que falta. | Que a marcação não exista ou seja desnecessária; que valha a dupla contínua "por segurança"; que duas faixas em mão dupla a exijam |
| **2. Desativada por decisão declarada** | Um dado declarado diz para não desenhar a marcação, com a origem registrada (por exemplo, um cenário que testa só a geometria) | Não desenha e não emite diagnóstico de falta. A decisão e a sua origem continuam rastreáveis. | Que a marcação seja normativamente desnecessária |
| **3. Não aplicável por regra regional validada** | Uma condição de aplicação do pacote, com fonte conferida, determina que a marcação não se aplica àquele contexto | Não desenha e registra a regra e a fonte que fundamentam a não aplicação | Uma escolha do jogador ou do cenário; vale só no contexto da regra e da jurisdição |
| **4. Ainda não implementada** | A marcação seria determinável, mas o produto ainda não tem a capacidade (por exemplo, pontilhado P1, hachura P1 ou marcas de ciclofaixa da Parte 9) | Não desenha e identifica a **limitação do produto** | Ausência normativa; conformidade |

**Distinções que os quatro estados garantem.**
- **Falta de dados não é ausência de marcação** (estado 1).
- **Decisão explícita de não desenhar não é julgamento normativo** (estado 2).
- **Só uma regra regional validada afirma que a marcação não se aplica** (estado 3). Hoje, nenhuma condição de não aplicação está validada no pacote USA. A falta de linha central em perfis sem regra no [`markings.json`](../../packs/usa/markings.json) atual é estado 1 ou 4, e **não** estado 3.
- **Limitação do produto não é ausência normativa** (estado 4).

**Critério de aceite.** O jogador e os sistemas de validação conseguem distinguir uma via sem marcação por decisão explícita (estado 2) de uma via cuja sinalização ainda não pode ser determinada (estados 1 e 4). Os estados 3 e 4 também se distinguem entre si.

Os estados são **derivados** na resolução, e não persistidos: esta versão não cria campos. Como eles aparecem na interface fica para a implementação ([ADR 0007 §2.6](../decisoes/0007-regras-regionais-e-jurisdicao.md#26-ressalva-do-aceite-responsável-do-projeto-14122026)). Só o dado declarado de que o estado 2 depende teria origem fora da resolução. Hoje, esse dado existe apenas como configuração de cenário (§7.1).

A dupla contínua já usada na arterial de quatro faixas é tratada na §2.5.

**Ressalvas preservadas.**
- **Duas faixas em mão dupla não implicam linha central obrigatória.** F3 §3B.02 condiciona a obrigatoriedade a classe funcional, largura e volume, que o jogo ainda não modela.
- **Uma contínua amarela simples não é linha central de mão dupla** (F3 §3B.01.05).

**Pendências sem regra inventada.**
- **Variação do regime ao longo de um mesmo trecho:** início e fim de zonas de proibição, por visibilidade (F3 §3B.03), ficam fora do P0. Qualquer que seja a alternativa da §7.1, o P0 trataria o regime como constante em cada trecho; para mudá-lo, seria preciso dividir o trecho.
- **Aproximação de uma obstrução:** a marca de proibição nos dois sentidos exigida por F5 §3B.13.05, quando o tráfego deve passar pela direita da obstrução, é uma condição do cenário (§4.3), não uma escolha do jogador. O comprimento dessa marca continua pendente.

### 2.5. A dupla amarela da arterial indivisa de quatro faixas

A v0.2 dizia que a dupla contínua do perfil `four-lane-arterial` "decorre da configuração da via". Essa formulação foi corrigida: **a geometria da seção, sozinha, não justifica a seleção de uma marcação.** O caso se separa em quatro camadas.

| Camada | Neste caso | Estado |
|---|---|---|
| **Característica geométrica** | Duas faixas por sentido, sentidos opostos adjacentes, sem canteiro (pista indivisa) | Fato do motor, derivado da seção |
| **Função de sinalização** | A divisa entre os sentidos é candidata a `role.center-line` | Definida neste catálogo (§2.2) |
| **Regra de aplicação regional** | Fontes registradas: F3 §3B.01.06, citada pelo pacote e pela v0.1 para o padrão em vias indivisas com quatro ou mais faixas, com ressalvas para faixa reversível e faixa central de conversão; e F3 §3B.02, para a necessidade de linha central em vias indivisas de mão dupla com três ou mais faixas | **Fundamentação incompleta: Unverified.** O texto de §3B.01.06 não está transcrito nem conferido nas fontes registradas: a [matriz de referências](../referencias/usa-referencias-viarias.md) mantém "a regra para 4 ou mais faixas" como pesquisa pendente, e a §5 só registra a consulta geral de F3. §3B.02 está só "confirmada por busca". As ressalvas dependem do regime de faixas especiais, que o jogo não modela. Nenhuma conformidade é declarada. |
| **Configuração explícita do cenário** | O [`markings.json`](../../packs/usa/markings.json) seleciona a dupla contínua **pelo ID do perfil** `four-lane-arterial`, e o laboratório de vias usa esse resultado | **Escolha explícita do cenário atual**, mantida como está. Não é regra universal nem inferência do motor. |

**Classificação `standard` no pacote.** O `markings.json` traz `"ruleStatus": "standard"` nessa regra. Pelas fontes registradas, essa classificação **não está fundamentada por completo**. O catálogo trata a regra como **Unverified** e não a apresenta como conformidade. O valor legado do pacote não é corrigido nesta rodada (o arquivo não é alterado); a divergência fica registrada (dúvida 7 da §8.2). Uma conferência pontual de §3B.01.06 e §3B.02 no texto federal consolidado resolveria a dúvida.

**Consequências.**
- A configuração visual existente **continua** no cenário atual: nada é removido.
- O seletor por perfil **não é uma regra geral**. O motor não generaliza para "qualquer seção indivisa de quatro faixas recebe dupla amarela", e um perfil novo com a mesma geometria não herda essa marcação.
- Para virar regra regional validada, a seleção precisa passar a ser uma condição de aplicação sobre fatos de contexto e dados declarados (§2.1), com a conferência de §3B.01.06 concluída. Isso é decisão da revisão do pacote (dúvida 7 da §8.2), não desta versão.
- `markings.json` não foi alterado.

## 3. Canteiros e configuração física

O canteiro físico P0 é **um objeto com quatro subcomponentes**. Cada subcomponente tem estaqueamento e parâmetros próprios. Nenhuma largura, raio, altura ou estaca ganha default normativo por inferência: sem dado do cenário, vale o `dev-default` isolado da U04.2 ou o diagnóstico de dados insuficientes.

| Subcomponente | O que representa | Parâmetros e validação | Referência |
|---|---|---|---|
| **Corpo** · `usa.median.raised` | A região entre as pistas, com o seu próprio eixo do canteiro (§4.2) | Largura por estaca e continuidade das pistas separadas. Validar espaço, greide, contorno, conflitos e acesso. | T2 descreve critérios texanos de geometria e tipos. A faixa típica citada não é largura universal. |
| **Limites físicos** | As faces de meio-fio dos dois lados do canteiro | Tipo e altura do meio-fio e afastamento da linha de bordo, que fica no asfalto | F7 regula a sinalização adjacente, incluindo casos de marcação do meio-fio |
| **Superfície e acabamento** · `usa.median.surface.paved` e `usa.median.surface.landscaped` | O topo do canteiro | Propriedade do corpo, não um tipo de canteiro. O ajardinado P0 começa com solo e vegetação baixa onde houver largura plantável, com recuo, visibilidade e faixa de manutenção parametrizados. Árvores e floreiras complexas ficam em P2. | T3 §§3.2 e 3.4.2 oferece critérios de paisagismo do TxDOT, com confirmação distrital onde indicada |
| **Geometria terminal** · `usa.median.raised.nose` | O nariz: a extremidade do canteiro voltada para a aproximação | Estaca de início, forma, raio, altura e fechamento do meio-fio, e o crescimento até a largura útil. Continua P0 como parte do canteiro físico. A forma, o raio e a altura ficam a cargo do projeto aplicável. | F5 §3B.13 e F7 §§3J.02 e 3J.04. T2 trata a influência do veículo de projeto em narizes nas aberturas, sem fornecer uma medida geral para o cenário do jogo. |

Na v0.1, `usa.median.landscaped` e `usa.median.nose` eram tipos irmãos do canteiro. Na v0.2 passam a ser, respectivamente, propriedade de superfície e subcomponente do canteiro elevado.

**A marca de aproximação não pertence ao nariz.**
- Ela pertence à camada de sinalização e **pode anteceder** o nariz físico.
- Tem estacas próprias: o início do taper de pintura e o fim junto à extremidade, no arranjo de F5 Fig. 3B-15.
- Entre essas estacas, a separação dos fluxos se abre no asfalto antes do meio-fio.
- O suporte P0 vale para as linhas do taper de aproximação. O preenchimento diagonal é P1 (§2.3).
- A pintura do meio-fio tem regras próprias (F7).

| Prioridade e ID proposto | Configuração distinta | Representação |
|---|---|---|
| **P1** `usa.median.painted` | Canteiro pintado · *Painted/Flush Median Island* | Área neutra no plano do pavimento, sem corpo elevado, sem meio-fio e sem nariz físico. Define contorno e recorte das marcas. F7 §3J.03 tem **S** condicionado para cor e para a ilha mediana contínua *flush* entre sentidos opostos. O suporte P0 às marcas de aproximação do nariz não habilita este tipo completo. |
| **P2** `usa.median.specialized-treatment` | Canteiro especializado | Barreira, seção deprimida, drenagem complexa ou paisagismo arbóreo são variantes a validar individualmente. Requerem critérios próprios de seção, visibilidade, obstáculos e manutenção. T2 e T3 são pontos de partida para a pesquisa texana. |

## 4. Operações e cenários de aceitação

As **operações** são transformações reutilizáveis do motor, compostas por estaca e por sentido. Os **cenários** são combinações de operações usadas para pesquisa e aceite. Nenhum dos dois cria IDs persistentes de via.

### 4.1. Operações reutilizáveis

| Prioridade e ID proposto | O que transforma | Entradas, regras e aceite |
|---|---|---|
| **P0** `usa.transition.symmetric-widening` | Seção estreita → seção mais larga, deslocando as pistas espelhadas em relação ao eixo viário quando selecionado. Pode preservar o número de faixas e o canteiro. | Entradas: larguras, greide, comprimento disponível e limites espaciais. As linhas existentes acompanham a função de cada divisa, se a regra continuar aplicável. Aceite: contorno, tangência e implantação validados. **P** para a composição do jogo; T1 como cenário geométrico estadual. |
| **P0** `usa.transition.lane-addition` | **Adição de faixa:** uma faixa nova começa ao lado de uma que continua, no mesmo sentido e no mesmo percurso (definição na tabela seguinte) | Entradas: largura útil, sentido e ponto em que a nova faixa pode operar. Primeiro vem a largura adicional, depois a demarcação, se autorizada. **P** para a ordem geométrica; F2 para o uso da linha branca. Verificar a continuidade dos itinerários e a largura útil antes de oferecer a nova faixa. |
| **P0** `usa.transition.lane-reduction` | **Redução de faixa:** uma faixa termina sem sucessora e o seu tráfego converge para a faixa adjacente que continua no mesmo percurso (definição na tabela seguinte) | F5 §3B.12 e Fig. 3B-14 regem a redução fora de entroncamento ou intercâmbio, conforme o seu escopo. Requer contexto, velocidade e critério aplicável. A zona de proibição e a linha de bordo entram onde o **S** exige. O pontilhado **O** é P1. Validar o término antecipado da linha branca, quando aplicável, e a convergência no sentido correto. Antes chamada `usa.transition.lane-reduction.basic` (v0.1) e `usa.transition.lane-reduction.merge` (v0.2). |
| **P0** `usa.transition.median-introduction` | Pista sem separação física → nariz → canteiro na largura final, entre fluxos opostos | Separa quatro estacas: início do alargamento, marca de aproximação, início físico do nariz e seção plena (§3). Entradas: velocidade, envelope, altura e largura física, visibilidade e lado de passagem. Usar F5 §3B.13 e F7 §§3J.02–05 quando aplicáveis. Validar as marcas sobre o pavimento, a continuidade e o recuo. Antes chamada `usa.transition.median-taper`. |
| **P1** `usa.transition.lane-drop` | **Lane drop:** uma faixa termina no percurso principal e o seu fluxo é direcionado para outro percurso ou destino (saída, ramal ou conversão), sem convergência (definição na tabela seguinte) | Requer percurso e destino da faixa. F2 §3B.07 e Figs. 3B-9/13, conforme o caso. A implantação do pontilhado e dos controles depende do tipo de saída. |
| **P1** `usa.transition.median-opening` | Canteiro físico contínuo → abertura localizada com dois narizes e movimentos explícitos. O *crossover* é a conexão viária; a abertura é a interrupção física. | Entradas: veículo de projeto, movimentos, visibilidade, acessos e controles. Validar a política de distância e as trajetórias. T1 recomenda afastar aberturas da transição rural texana, e T2 orienta o desenho das aberturas. Aberturas de serviço, reversões e cruzamentos complexos ficam em P2. |

**Definição das operações de faixa.** A classificação considera cinco critérios, e não a aparência da geometria. Um alargamento ou estreitamento de pavimento, sozinho, não identifica a operação.
1. **geometria;**
2. **topologia da rede;**
3. **continuidade física das faixas;**
4. **continuidade dos percursos;**
5. **destino dos fluxos.**

| Operação | Geometria | Topologia | Continuidade física das faixas | Continuidade dos percursos e destino dos fluxos |
|---|---|---|---|---|
| **Adição de faixa** · *Lane Addition* (P0) | O pavimento do sentido em geral se alarga; uma faixa adicional surge até a largura útil | Pode ocorrer num trecho, numa transição ou junto a um nó | Surge uma faixa sem antecessora; as existentes continuam | O percurso continua, com uma faixa a mais. Os veículos podem passar à faixa nova. |
| **Redução de faixa** · *Lane Reduction* (P0) | O pavimento do sentido em geral se estreita no taper de redução | Pode ocorrer num trecho, numa transição ou junto a um nó | Uma faixa termina | O percurso continua com uma faixa a menos. Quem está na faixa que termina **precisa convergir** para outra faixa do mesmo percurso. |
| ***Lane Drop*** (P1) | Pode não haver estreitamento no ponto de término; a separação pode ser gradual ou acontecer mais à frente | Em geral ligada a uma divergência ou a uma junção, mas não necessariamente no mesmo ponto | Uma faixa do percurso principal termina **nesse percurso** | O fluxo da faixa é direcionado a **outro percurso ou destino**, como saída, ramal ou conversão. Quem quer seguir no percurso principal muda de faixa antes; não há convergência no fim da faixa. |

**Termos que não viram operação própria.**
- ***Lane Merge*** é a **manobra** de convergência dos veículos, e não necessariamente uma operação geométrica independente. Na redução de faixa, ela é o resultado esperado; o catálogo não cria um ID separado. A convergência de dois percursos distintos, como entrada de ramal ou junção de vias, é outra situação e fica como extensão futura.
- ***Exit/Departure Lane*** não ganha ID no P0. Dependendo da geometria e da topologia, pode ser:
  - uma adição de faixa seguida de um *lane drop*;
  - um *lane drop* de uma faixa existente;
  - outra composição.

  A sinalização própria fica com o *lane drop*, em P1.

**Limitação do modelo atual (pendência futura).** A redução e o *lane drop* diferem pelo **percurso e pelo destino** da faixa que termina, e não pela geometria nem pela presença de ramificação.
- **O que o modelo representa hoje:** a continuidade física entre trechos, pelo pareamento de faixas nas transições e pelos nós em linha.
- **O que ele não representa:** percursos nem destinos de faixa.
- **Consequência:** uma faixa que termina numa transição não pode ser classificada com segurança só pelos dados da rede.

Por isso:
- a classificação **não é uma regra rígida do motor** baseada em topologia: não se afirma que uma transição em linha só tenha adição ou redução, nem que todo *lane drop* dependa de ramificação no mesmo ponto;
- no P0, a operação é **declarada** pelo cenário de aceitação, e não inferida;
- enquanto não for declarada, o tratamento de sinalização da redução não se aplica automaticamente: a marcação fica no estado 1 da §2.4;
- representar percursos e destinos de faixa depende de trabalho futuro do modelo de rede (U05 em diante) e está fora desta versão.

**Fontes.** As referências dessas operações continuam as da tabela anterior: F5 §3B.12 e Fig. 3B-14 para a redução, e F2 §3B.07 para faixas sem continuidade no percurso. As definições acima são do catálogo (**P**) e não acrescentam requisito normativo.

**Redução no sentido oposto.** Uma transição que acrescenta faixa para quem vai da seção estreita para a larga é, para o fluxo oposto, uma redução de faixa. Cada sentido recebe a sua própria operação: `lane-addition` num sentido e `lane-reduction` no outro. Essa é uma análise direcional própria, não a mesma marca lida ao contrário.

### 4.2. Referências transversais

| Referência | Papel | Observação |
|---|---|---|
| **Eixo viário** | Datum de projeto do trecho: estaqueamento e deslocamentos | A marca central pode estar deslocada dele quando a regra aplicável permite |
| **Eixo do canteiro** | Centro do corpo do canteiro (§3) | Pode coincidir ou não com o eixo viário |
| **Envelope** | Limite total de ocupação transversal | Inclui elementos laterais como ciclovias e calçadas |

As três referências são distintas e não são deduzidas umas das outras. Com a `avenida-canteiro` atual ([catálogo de vias](../../packs/usa/roads.json)), centralizar o envelope de 27,2 m com ciclovia unilateral de 2 m desloca o centro do canteiro 1 m para o lado sem ciclovia.

Um cenário simétrico pode seguir dois caminhos:
- usar uma seção espelhada;
- ancorar as pistas e o canteiro ao eixo viário, mantendo a **simetria das pistas e do canteiro com envelope assimétrico**. Nesse caso, a interface declara que a simetria se refere às pistas.

### 4.3. Cenários de aceitação

| Prioridade e cenário | Composição e referências | Sinalização, entradas e aceite |
|---|---|---|
| **P0** `usa.scenario.tx-two-undivided-to-four-divided` | Via 1+1 indivisa → 2+2 dividida. Compõe `symmetric-widening`, `lane-addition` no sentido que se afasta da via estreita, `lane-reduction` no sentido oposto e `median-introduction`. O eixo original é o datum das duas pistas. Referência: TxDOT, Figura 3-16, Diagrama 2, e §7.2.3, Figura 7-7 (T1), **como referência de geometria rural**. Antes chamado `usa.transition.two-undivided-to-four-divided`. | Linha central da aproximação indivisa com regime declarado (§2.4). Na aproximação ao nariz, a proibição nos dois sentidos de F5 §3B.13.05 se aplica quando o tráfego deve passar pela direita da obstrução. Fontes de sinalização: F2–F5 e F7. Validar nos dois sentidos a sequência de marcas, a área pavimentada antes do nariz, a continuidade das faixas e a reabertura da rede. |
| **P0** variante com ciclovia unilateral | Mesmo cenário terminando na Divided Avenue atual | Pistas e canteiro simétricos em relação ao datum, com envelope assimétrico (§4.2). Medir o centro do canteiro e os bordos em várias estacas. É um caso de teste separado da seção simétrica. |

Na captura do responsável, a transição Standard Local Street → Divided Avenue mostra a grama afunilada até a ponta. Esse formato vem da interpolação geométrica atual da U04.2. O cenário de referência precisa distinguir três trechos:
- o pavimento de aproximação;
- o nariz com meio-fio;
- o corpo plantado.

Isso é contexto de produto: não autoriza mudar a geometria agora.

## 5. Rastreabilidade e jurisdição

| Referência | Documento, seção e página impressa | Âmbito e conferência |
|---|---|---|
| F1 | FHWA MUTCD 11ª ed., rev. 1, §3A.04, p. 538. [Parte 3](https://mutcd.fhwa.dot.gov/pdfs/11th_Editionr1/part3r1.pdf#page=2) | Federal. Dimensões e padrões conferidos no [texto federal de 2023, p. 538](https://mutcd.fhwa.dot.gov/pdfs/11th_Edition/mutcd11thedition.pdf#page=578) e na Parte 3 texana, §3A.04, p. 601. |
| F2 | FHWA MUTCD 11ª ed., rev. 1, §§3B.06–07, pp. 546 e seguintes. [Linhas brancas](https://mutcd.fhwa.dot.gov/pdfs/11th_Editionr1/part3r1.pdf#page=10) · [Faixas sem continuidade](https://mutcd.fhwa.dot.gov/pdfs/11th_Editionr1/part3r1.pdf#page=12) | Federal. Trechos consultados na revisão 1. Cada tipo de ramal P1 precisa do parágrafo e desenho próprios. |
| F3 | FHWA MUTCD 11ª ed., rev. 1, §§3B.01–03, Figs. 3B-1 e 3B-2, pp. 540–543. [Parte 3](https://mutcd.fhwa.dot.gov/pdfs/11th_Editionr1/part3r1.pdf#page=4) | Federal. Configuração e critérios consultados. A §3B.02 condiciona a obrigatoriedade em determinadas arteriais/coletoras de duas faixas a classe, largura e volume. Nenhum default geral para ruas de mão dupla. |
| F4 | FHWA MUTCD 11ª ed., rev. 1, §§3B.09–10, pp. 562–563. [Parte 3](https://mutcd.fhwa.dot.gov/pdfs/11th_Editionr1/part3r1.pdf#page=26) | Federal. Dispositivos utilizados consultados no [texto de 2023, p. 562](https://mutcd.fhwa.dot.gov/pdfs/11th_Edition/mutcd11thedition.pdf#page=602) e na Parte 3 texana, pp. 627–628. |
| F5 | FHWA MUTCD 11ª ed., rev. 1, §§3B.12–13, Figs. 3B-14–15, pp. 566–570. [Parte 3](https://mutcd.fhwa.dot.gov/pdfs/11th_Editionr1/part3r1.pdf#page=31) | Federal. Fig. 3B-14 verificada na revisão 1. O texto detalhado da aproximação a obstruções foi cotejado entre a [edição de 2023, p. 568](https://mutcd.fhwa.dot.gov/pdfs/11th_Edition/mutcd11thedition.pdf#page=608) e o texto estadual, p. 634. Conferência direta da página federal consolidada ainda pendente. |
| F6 | FHWA MUTCD 11ª ed., rev. 1, §3B.19, p. 573 e seguintes, Fig. 3B-16. [Parte 3](https://mutcd.fhwa.dot.gov/pdfs/11th_Editionr1/part3r1.pdf#page=37) | Federal. Forma e largura confrontadas no [texto federal original, p. 573](https://mutcd.fhwa.dot.gov/pdfs/11th_Edition/mutcd11thedition.pdf#page=613) e na edição texana, pp. 639–640. Resolver diferenças de sinalização associada por jurisdição antes de ampliar o cenário. |
| F7 | FHWA MUTCD 11ª ed., rev. 1, §§3J.01–05, Figs. 3J-1–5, pp. 635–638. [Parte 3](https://mutcd.fhwa.dot.gov/pdfs/11th_Editionr1/part3r1.pdf#page=99) | Federal. Revisão 1 consultada para §§3J.01–03. As demais foram confrontadas na Parte 3 texana, pp. 711–712. |
| F8 | FHWA MUTCD 11ª ed., rev. 1, §§3C.02–05, Figura 3C-1, pp. 589–591. [Parte 3](https://mutcd.fhwa.dot.gov/pdfs/11th_Editionr1/part3r1.pdf#page=54) | Federal. Conferidos o [texto e figura federais de 2023, pp. 590–591](https://mutcd.fhwa.dot.gov/pdfs/11th_Edition/mutcd11thedition.pdf#page=630) e a Parte 3 texana, pp. 658–660. Não ativar variantes fora do escopo controlado com base só nesta ficha. |
| F9 | FHWA MUTCD 11ª ed., rev. 1, §3B.25, Figura 3B-23, pp. 580–581. [Parte 3](https://mutcd.fhwa.dot.gov/pdfs/11th_Editionr1/part3r1.pdf#page=45) | Federal. Trechos da revisão 1 e Parte 3 texana, pp. 648–649. Sem tamanho único aprovado para a hachura P1. |
| T1 | TxDOT *Roadway Design Manual*, maio de 2022, cap. 3 §5, p. 3-53, Figura 3-16, Diagrama 2. [Figura histórica](https://ftp.txdot.gov/pub/txdot/crossroads/des/documents/roadway-and-hydraulics-design/rdw-may-2022.pdf#page=178) · [Novembro de 2024, §7.2.3, Figura 7-7](https://www.txdot.gov/manuals/des/rdw/chapter-7--arterials--4r-/7-2-rural-design-elements/7-2-3-transitions-to-four-lane-divided-highways.html) | Texas. Referência estadual de projeto rural. O desenho estabelece o conceito simétrico, sem detalhar toda a pintura. O estudo anterior identificou cotas que ainda exigem alinhamento aos intervalos da figura. |
| T2 | TxDOT *Roadway Design Manual*, novembro de 2024, [§4.10.15, Medians](https://www.txdot.gov/manuals/des/rdw/chapter-4--basic-design-criteria/4-10-cross-sectional-elements/4-10-15-medians.html). | Texas. Critérios geométricos estaduais. Forma para abertura e veículo de projeto não definem um nariz universal. |
| T3 | TxDOT *Landscape and Aesthetics Design Manual*, [§3.2](https://www.txdot.gov/manuals/des/lad/chapter-3--landscape-development/section-2--clear-zones.html) e [§3.4.2, p. 3-8](https://www.txdot.gov/content/dam/txdotoms/des/lad/lad.pdf#page=46). | Texas. Guia de implantação e manutenção. Confirmar parâmetros locais e edição/distrito antes de incorporá-los como dados específicos. |

A [publicação federal](https://mutcd.fhwa.dot.gov/previous_editions.htm) confirma a revisão 1 em vigor desde 5 de março de 2026. O [Texas MUTCD 2025, revisão 1](https://www.txdot.gov/business/resources/traffic-design-standards/tmutcd.html) vigora desde 18 de novembro de 2026. A [Parte 3 estadual publicada](https://www.txdot.gov/content/dam/docs/division/trf/tmutcd/part-3-markings.pdf) é o cotejo estadual acima. AASHTO *A Policy on Geometric Design of Highways and Streets*, 2018, é referência técnica citada em F7, sem extração direta de parâmetros nesta proposta. Nenhuma regra estadual vira default nacional.

## 6. P2 e outras expansões

| Prioridade e ID proposto | Motivo para adiar |
|---|---|
| **P2** `usa.marking.hov` e `usa.marking.reversible` | Precisam de operação preferencial, horários, designação de faixa ou controle de sentido. Estudar F3 §3B.04 e Cap. 3E nas variantes aplicáveis. |
| **P2** `usa.marking.contraflow` e `usa.marking.transit.specialized` | Exigem modelar o regime operacional e separar faixas preferenciais do fluxo geral. Perfis existentes com faixa de ônibus não comprovam esse suporte. Estudar Cap. 3E e dispositivos associados. |
| **P2** `usa.marking.rail-crossing` | Depende de infraestrutura ferroviária, dispositivos, avisos e controle de passagem. Referência inicial no MUTCD Parte 8, sem regras detalhadas nesta proposta. |
| **P2** `usa.marking.channelizing.advanced` | Rampas, bifurcações complexas e zonas neutras com movimentos específicos demandam uma regra por arranjo. F5 e F9 são ponto de partida. |
| **P2** `usa.transition.median-crossover.specialized` | Conexão controlada através do canteiro e estratégias de movimento dependem de regras próprias. T2 é referência inicial para geometria e veículo de projeto. |

## 7. Estrutura de dados e motor

- **Domínio universal.**
  - Fatos de largura e sentido, alinhamento, seções, pareamento, adição e redução, conectividade e limites.
  - Primitivas de traço simples, tracejado, pontilhado, composto, diagonais e máscara.
  - Corpo de canteiro, limite elevado, superfície e geometria terminal como componentes independentes.
  - O motor distingue as três referências transversais da §4.2 e a faixa que converge da faixa que segue para outro destino (§4.1).
- **Entradas do pacote regional.** São cinco tipos, todos com `id`, `displayName`, `technicalName`, `sources`, `allowedOverrides`, `validation` e versão de esquema:
  1. **definições visuais:** traços com deslocamento relativo, largura, *token* de cor e padrão. As compostas declaram que cada traço governa o fluxo do seu lado (§2.4);
  2. **funções**, do esquema comum;
  3. **condições de aplicação:** função, predicados de contexto, dados exigidos, definição resultante, prioridade, fonte e categoria;
  4. **componentes físicos**, com parâmetros e estado;
  5. **operações e cenários.**

  Cada valor de regra traz unidade de origem, categoria, jurisdição, edição, seção, figura ou página e URL. A conversão para SI acontece na resolução. Nenhum tipo reproduz campos de outro que não lhe servem.
- **Regime de ultrapassagem.** Quando existir, é expresso por sentido de circulação (`forward`/`backward`), nunca por lado. A mão de circulação é fato do pacote. Onde esse dado vive e se é persistido continua pendente (§7.1).
- **Jurisdição.**
  - Só sobrepõe propriedades expressamente permitidas pela regra fonte e pela ADR. Pode, por exemplo, alterar a largura de `role.right-edge` sem alterar `role.lane-boundary`.
  - O carregamento é determinístico, e um conflito não declarado é erro.
  - Antes de desenhar, verificar unidades, faixa de valores, IDs únicos, padrões válidos, precondições e compatibilidade com o contexto.
  - Diante de um requisito desconhecido, emitir o diagnóstico de dados insuficientes e manter qualquer `dev-default` isolado e reconhecível.
  - Prioridade P0 não autoriza inventar uma norma.
- **Versão e persistência.**
  - IDs não mudam com tradução e não são reutilizados com outro significado.
  - Os renomeados na v0.2 ainda eram propostas: nenhum está persistido, e o [`markings.json`](../../packs/usa/markings.json) atual seleciona por banda e fluxo, sem esses IDs.
  - Referências normativas podem ser versionadas sem renomear a entrada.
  - O UWR1 continua como está.
  - Pacotes comunitários futuros só entram pelo mecanismo validado da ADR 0007, com identidade própria e sem desativar regras do motor.

### 7.1. Regime de ultrapassagem: alternativas sem alterar o UWR1 (pendente)

A v0.2 propunha representar o regime por **variantes de perfil**. A proposta foi retirada como recomendação.
- **O perfil descreve a composição transversal da via:** bandas, larguras e sentidos.
- **O regime de ultrapassagem é uma condição operacional.** Ele pode variar ao longo do trecho sem nenhuma mudança na seção, como acontece no início e no fim de uma zona de proibição.

**Três tipos de dado.**

| Tipo | Definição | Exemplo |
|---|---|---|
| **Persistido** | Gravado no save e recuperado ao reabrir. No UWR1, os trechos guardam o `ProfileId`, e não há campo de condição operacional. | Perfil do trecho |
| **Derivado** | Recalculado a partir da rede e das regras, nunca gravado (ADR 0007 §2.2) | Traços resolvidos, contexto da divisa |
| **`dev-default`** | Valor provisório do laboratório, isolado e sem conformidade | Comprimento de transição da U04.2 |

O regime de ultrapassagem não é derivável da geometria (§2.4). Para existir numa rede do jogador e sobreviver à reabertura, ele precisa ser persistido. Hoje, o UWR1 não tem onde guardá-lo.

| Alternativa | Vantagens | Desvantagens | Impacto na arquitetura | Persistência e UWR1 | ADR futura |
|---|---|---|---|---|---|
| **1. Variantes de perfil** (proposta da v0.2) | Usa o `ProfileId` já persistido; nenhum campo novo | Mistura condição operacional com composição transversal. Multiplica os perfis (três regimes por seção). Trocar o regime vira trocar de perfil, o que dispara transições de seção sem mudança física. Não representa variação dentro do trecho. | Contamina o catálogo de vias com dados operacionais | Compatível com o UWR1 | Não exige ADR de formato; exige decisão de produto para aceitar a mistura |
| **2. Camada operacional separada, por trecho** | Mantém o perfil só com a seção. O regime fica como condição ligada ao trecho, ou a intervalos de estaca, e pode variar ao longo dele. É o modelo coerente com a natureza do dado. | Exige gravar dados novos no save | Nova camada conceitual no modelo da rede, independente do perfil e do pacote | **Incompatível com o UWR1 sem mudança de formato** | Exige ADR de formato (ADR 0007 §4) |
| **3. Default regional com variação por trecho** | O pacote ou a jurisdição forneceria um regime inicial por contexto, e o trecho poderia sobrepô-lo | O MUTCD não fornece um regime padrão: as zonas dependem de estudo de visibilidade (F3 §3B.03). Qualquer default seria **P** ou `dev-default`, com risco de parecer norma. A sobreposição por trecho tem o mesmo custo de persistência da alternativa 2. | Acrescenta ao pacote um valor sem fonte normativa | O default em si é derivado; a sobreposição exige persistência nova | Exige decisão sobre defaults sem fonte; a sobreposição exige ADR de formato |
| **4. Configuração de cenário de aceitação** | O cenário declara o regime de cada trecho que monta, só para teste. Não toca o save nem o perfil. | Vale só dentro do cenário: a rede do jogador não tem regime. Ao salvar e reabrir, o dado se perde. | Nenhum: o cenário já é dado de teste (§4.3) | Compatível; nada é persistido | Não exige |
| **5. Regime ausente com diagnóstico** (estado atual) | Nenhum dado inventado; coerente com a ADR 0007 §2.6 | Redes do jogador não exibem linha amarela de regime, só o diagnóstico de dados insuficientes (§2.4) | Nenhum | Compatível; nada é persistido | Não exige |

**Papel provisório, sem decisão nova.** As alternativas 4 e 5 coexistem, sem mudar o UWR1 nem acrescentar campos:
- **alternativa 5** é o comportamento provisório das **redes do jogador**: regime ausente e estado 1 da §2.4;
- **alternativa 4** vale para os **cenários de teste**: o cenário declara o regime.

Qualquer mudança no UWR1 exige decisão arquitetural antes.

**O que continua pendente.** Como o regime passa a existir nas redes do jogador exige uma decisão arquitetural. As opções são a alternativa 1, a 2 ou a 2 combinada com a 3. Este catálogo **não escolhe** entre elas (dúvida 2 da §8.2).

## 8. Lacunas, dúvidas abertas e ordem de implementação proposta

### 8.1. Ordem proposta

1. **Marcas reutilizáveis.**
   - Validar as definições visuais, as funções e as condições de aplicação da §2.
   - Dar ao resolvedor os fatos de classe, sentido, autorização de cruzamento, função da divisa e regime de ultrapassagem por sentido.
   - O [`markings.json` atual](../../packs/usa/markings.json) cobre três seletores e ainda não expressa todas essas condições.
   - Medir a distância pelo próprio traço em curva, preservando a fase nas emendas.
   - Conferir o texto federal consolidado nas linhas assinaladas em F4–F8.
2. **Canteiro e transição.**
   - Fechar os subcomponentes do canteiro: geometria do nariz, meio-fio, estacas da marca de aproximação e largura plantável.
   - Determinar o comprimento de transição com velocidade, deslocamento, visibilidade e contexto. O comprimento geométrico de laboratório da U04.2 continua provisório.
   - Ensaiar em planta e em perspectiva, nos dois sentidos e após reabrir a rede.
3. **Interseção urbana controlada.**
   - Aplicar linha de retenção e travessia simples com âncora de aproximação e máscaras.
   - Casos sem controle ou em meio de quadra aguardam regra de implantação própria.
   - Dimensionar e verificar a posição relativa da travessia, da linha de retenção e das linhas longitudinais.
4. **Ampliar por demanda.** P1 começa onde um cenário comprovado requer pontilhado, canteiro pintado, *lane drop* ou abertura. P2 entra com capacidade operacional e fontes completas.

**Continuação posterior (U04.3d).**
- Os bordos amarelos internos junto ao canteiro entraram e passaram nas checagens do modelo; a inspeção visual está pendente.
- Os bordos externos e a sinalização de redução de faixas continuam pendentes.
- A U04.3d retoma depois da aprovação do catálogo, com as funções `role.right-edge` e `role.left-edge` e a operação `lane-reduction` como referência.

### 8.2. Dúvidas que ficaram abertas

1. **Onde vivem as funções semânticas.** A proposta é o esquema comum dos pacotes, sem prefixo regional e fora do domínio. A alternativa seria incluí-las no vocabulário do motor. A decisão é do responsável.
2. **Como o regime de ultrapassagem passa a existir nas redes do jogador.** A proposta de variantes de perfil foi retirada como recomendação. As alternativas estão comparadas na §7.1.
   - Sem decisão nova, só valem o regime declarado em cenários de aceitação e o regime ausente com diagnóstico.
   - A camada operacional por trecho exige ADR de formato.
   - A decisão é do responsável.
3. **Variação do regime ao longo do trecho:** zonas de proibição por visibilidade (F3 §3B.03). Fica fora do P0, por falta de dados de velocidade e visibilidade.
4. **Dimensões do nariz:** largura, raio, altura e estacas do nariz e da marca de aproximação. Não há fonte para um default geral, e cada cenário precisa declará-las.
5. **Alinhamento de IDs com a U04.3 §4.5.** A especificação usa outros IDs propostos, como `usa.marking.center.*` e `usa.marking.edge.right`. Esta revisão não altera a especificação; o alinhamento fica para quando o catálogo for aprovado.
6. **Conferência consolidada:** a das páginas federais assinaladas em F4–F8 e na §5 continua pendente.
7. **Classificação da regra da arterial indivisa de quatro faixas no pacote.**
   - O [`markings.json`](../../packs/usa/markings.json) classifica como `standard` a dupla contínua selecionada pelo perfil `four-lane-arterial`.
   - Pelas fontes registradas, a fundamentação está incompleta. O catálogo a trata como **Unverified**, e o visual atual como escolha explícita do cenário (§2.5).
   - A revisão do pacote decide se a regra é reclassificada ou convertida numa condição de aplicação, depois de conferir §3B.01.06 e §3B.02.

   Esta versão não altera o arquivo.
8. **Necessidade da linha central.** Os dados de aplicação de F3 §3B.02 (classe, largura trafegável e volume) também não existem no modelo. Eles têm o mesmo problema de origem e persistência do regime de ultrapassagem (§2.4, §7.1).
9. **Redução de faixa e *lane drop*.** Distinguir os dois exige representar percurso e destino de cada faixa, que o modelo atual não tem (§4.1). Enquanto isso, a operação é declarada pelo cenário. A representação fica para trabalho futuro do modelo de rede, fora deste catálogo.
10. **Regras de não aplicação.** Nenhuma condição de não aplicação (estado 3 da §2.4) está validada no pacote USA. Cada uma precisará de fonte conferida antes de existir.

### 8.3. Observações mantidas da v0.1

- A matriz viária anterior ainda tratava a revisão estadual texana como pendente. Esta proposta registra a data efetiva publicada, sem revisar aquela matriz.
- A [U04.3 §4.4](../especificacoes/u04.3-sinalizacao-horizontal.md#44-comportamento-geométrico) usa a pontilhada como resumo de supressão. Na especificação aplicável, é preciso distinguir a permissão de §3B.12.16 do tratamento de §3B.07.
- A presença de uma marca na lista de elementos do Early Access não é um requisito normativo para todos os trechos.
