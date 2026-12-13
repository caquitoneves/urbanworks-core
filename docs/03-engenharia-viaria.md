# Urbanworks — Visão de engenharia viária

> Visão de produto e critérios de engenharia. O [laboratório em Unity](plano-operacional-de-desenvolvimento.md) cobre apenas o desenho em planta. O [Sistema 04](sistemas/04-mobilidade-e-transporte.md) responde pela operação.
>
> **Documentos irmãos:** [00-plano-estrategico.md](00-plano-estrategico.md) (regras de rua válida na seção 5.1, fases e critérios), [01-estrutura-do-projeto.md](01-estrutura-do-projeto.md) (onde fica cada parte do código) e [02-modelo-de-produto.md](02-modelo-de-produto.md) (experiência e escopo de lançamento).
>
> **Data:** 11/12/2026.

**Objetivo.** O jogador tem liberdade para desenhar ruas, avenidas, rodovias, viadutos, túneis e acessos. O jogo avalia o traçado pela geometria, pelo terreno, pela estrutura e pelo funcionamento da rede. Quando uma proposta falha, a prévia mostra onde está o conflito, por que ele acontece e quais alternativas o jogador pode tentar.

---

## Da intenção ao funcionamento da rede

| Representação | Autoridade e responsabilidade |
|---|---|
| Traçado | O domínio determina eixo, comprimento, perfil de altura e seção variável. Controles de edição não são interseções. |
| Infraestrutura física | Trechos, pontas e junções compartilham identidade. Domínio ocupado inclui pistas, passeios, estruturas, apoios e volumes livres. |
| Operação | O Sistema 04 deriva faixas dirigidas, conectores de conversão, travessias, restrições por modo e horário e transferências. |
| Simulação | Demanda, filas, capacidade disponível e escolha de rota variam no tempo. Uma célula de tráfego pode abranger parte de um trecho físico. |
| Apresentação | A Unity converte superfícies em malhas, exibe guias e localiza recusas. Alterar o nível de detalhe nunca altera os cálculos. |

### Contrato de uma intervenção

Uma intenção referencia a versão do estado, os IDs afetados e o perfil regional. Amostrar o eixo por distância e avaliar curvatura, greide e largura em conjunto. Usar uma busca espacial para selecionar candidatos e confirmar geometricamente os conflitos. Resolver a área de cada junção antes de recortar as faixas. Localizar o fim do canteiro pela pista conflitante e tratar aberturas em T conforme os movimentos autorizados.

A proposta deve incluir o conjunto de alterações, a correspondência entre trechos originais e sucessores, os acessos impactados e diagnósticos localizados. Antes de aplicar, conferir a versão, revalidar e gravar tudo em uma transação. Em caso de recusa, nenhum efeito permanente. O cliente pode descartar uma prévia sem alterar a história da cidade.

### Critérios para o novo motor

- Distinguir amostras da malha, controles de forma, nós de passagem, variantes de perfil, acessos e junções reais. Para um traçado livre de 350 m, o objetivo inicial é obter quatro trechos de 87,5 m com tangentes contínuas. Em presença de cruzamento, preservar a topologia e evitar trechos residuais degenerados.
- Validar T, X, Y, esquina, rotatória e múltiplos braços por contornos fechados, separação das bordas, orientação e comprimento útil. Cruzar exatamente um nó existente exige reutilizá-lo. Um ângulo isolado não decide a integridade.
- Distinguir interseção em nível, passagem em desnível e colisão volumétrica. Uma via acima da outra precisa de altura livre, estrutura viável e acessos próprios. Uma alça cria conexão explícita.
- Preservar a geometria e os IDs fora da intervenção. Reavaliar cada frente de lote e cada vínculo com uma edificação. Uma alteração de largura pode remover acesso mesmo sem mover o eixo.

### Mobilidade e evolução

Uma viagem pode usar calçada, ônibus, terminal e metrô. Cada troca exige acesso real, tempo, oferta e capacidade. Considerar vagas e filas nos acessos às garagens. Transporte de cargas, ferrovia e terminais usam os contratos comuns de ligação com restrições próprias. A representação de vias não deve obrigar rotas marítimas e aéreas a usar faixas rodoviárias.

Retas, arcos, Bézier cúbicas, clotoides, cálculo adaptativo de comprimentos e triangulação restrita são opções de projeto a validar por finalidade. A escolha dos modelos de tráfego cabe ao [Sistema 04](sistemas/04-mobilidade-e-transporte.md). Os [casos de regressão](planos/registro-de-bugs-editor-viario.md) orientam a validação.

## 1. Traçado, perfil e altura

- **Traçado horizontal.** O eixo define o caminho da via, com retas e curvas livres. Ao editar, preservar os trechos e acessos que continuarem válidos.
- **Perfil transversal.** O perfil pode combinar faixas de tráfego, calçadas, acostamentos, estacionamento, ciclovias, corredores de ônibus e canteiros. Os dois lados podem ter configurações diferentes. A largura total e as bordas são derivadas da composição.
- **Perfil vertical.** Avaliar a altura ao longo de todo o trecho. A via pode acompanhar o terreno, subir, descer ou passar por uma estrutura. Uma rampa muda de altura continuamente ao longo do percurso.
- **Transições.** Alterar largura, iniciar ou terminar uma faixa ou abrir um canteiro exige espaço. Mostrar esse espaço na prévia e manter coerentes as conexões de veículos, ciclistas e pedestres.

## 2. Cruzamentos, sobreposições e conexões

- **Vias no mesmo nível.** A geometria do cruzamento define onde as áreas das vias podem se encontrar. Se houver conflito além dessa área, mostrar o trecho atingido e oferecer alternativas como deslocar o eixo, ajustar o perfil ou mudar de nível.
- **Vias em níveis diferentes.** Permitir tanto um viaduto cruzando uma avenida quanto uma via elevada passando por cima de outra ao longo de vários metros. Verificar a altura livre ao longo de toda a sobreposição, considerando a espessura do tabuleiro, o espaço de passagem da via inferior e a interferência de pilares e apoios com faixas, calçadas, ciclovias e acessos.
- **Conexão no grafo.** Duas vias aparecem conectadas quando há uma junção utilizável ou uma ligação física construída, como uma rampa. Uma passagem por cima ou por baixo mantém as vias independentes até que o jogador construa essa ligação.
- **Junções próximas.** Calcular o espaço útil entre os contornos dos cruzamentos. Se faltar espaço, permitir afastar as junções, combinar as conexões numa solução única ou alterar o desenho.
- **Travessias e conversões.** O modelo de trânsito conhece os movimentos permitidos em cada junção. O jogador pode configurar conversões, mãos de circulação, travessias e semáforos ou escolher uma rotatória. Ilhas de refúgio e retornos podem ser incluídos quando a geometria comportar.

## 3. Curvas, rampas, relevo e estruturas

- **Curvas.** Verificar se a seção transversal cabe ao longo da curva e se suas bordas permanecem válidas. Considerar a velocidade de projeto e os veículos que precisam circular. Quando viável, uma via mais estreita, uma velocidade menor ou uma restrição de veículos pode preservar o traçado desejado.
- **Rampas.** Verificar a inclinação e as transições entre trechos planos, subidas e descidas. Se a proposta precisar de mais espaço, mostrar onde é possível alongar a rampa, alterar a altura ou refazer a aproximação.
- **Terreno.** Permitir acompanhar a encosta, contornar, cortar, aterrar, construir contenções, elevar ou tunelar. A prévia indica a área afetada e os conflitos com água, lotes, vias e estruturas.
- **Pontes e viadutos.** Considerar vãos, encontros, apoios, rampas e o uso do espaço embaixo. Se um apoio invadir a circulação ou bloquear um acesso, permitir ajustar a posição, escolher outra solução estrutural ou mudar o traçado, conforme as opções disponíveis.
- **Túneis.** Considerar a cobertura, os portais, as rampas e o espaço ocupado no subsolo. Verificar interferências com outras estruturas subterrâneas quando elas estiverem disponíveis.
- **Parâmetros de projeto.** Metros e parâmetros configuráveis por perfil, velocidade, estrutura e regras regionais, calibrados em cenas de referência. Ângulo, raio e distância entre junções ajudam a explicar a viabilidade; o contorno e o espaço disponível determinam o conflito concreto.

## 4. Lotes, acessos e edição

- Calcular as frentes a partir das bordas reais da via e das conexões possíveis. Um lote junto a um viaduto ou a uma via de acesso controlado precisa de uma ligação utilizável, como uma rua de serviço.
- Uma rampa de garagem precisa caber no terreno, vencer o desnível e acessar uma via que permita a conexão. Considerar a travessia da calçada e, quando houver simulação de tráfego, o efeito da fila de entrada.
- Preservar por padrão os vértices dos lotes ao editar a rua. Mostrar quais frentes, entradas e rampas foram afetadas. Permitir reposicionar acessos ou confirmar uma intervenção explícita no lote.
- Uma prévia pode mostrar um desenho inválido. A confirmação só altera a rede quando a proposta passa na validação. Na Unity, testar qual interação funciona melhor: travar o ponto no limite válido ou deixar o jogador arrastar além dele com o conflito em vermelho. **A mesma validação serve à prévia e à execução.**
- Se a obra exigir mudanças associadas, mostrar todas antes da confirmação e permitir desfazê-las como uma única ação.

## 5. Custo, consequências e qualidade visual

- **Orçamento da obra.** O custo responde à extensão, à largura, aos elementos do perfil e à área ocupada. Conforme os sistemas entrarem, inclui terraplenagem, drenagem, contenções, estruturas e desapropriações. Os principais itens aparecem na prévia, e a manutenção é considerada durante a operação.
- **Impedimentos e consequências.** Um conflito físico bloqueia a confirmação. Uma solução viável com menos capacidade, velocidade menor ou manutenção mais cara pode ser construída se couber no orçamento. As consequências aparecem para o jogador escolher.
- **Feedback no local.** Mensagens como "o tabuleiro invade o espaço necessário à via inferior", "a nova calçada bloqueia a entrada da garagem" ou "a rampa precisa de mais comprimento para atingir essa altura", com o trecho correspondente destacado.
- **Qualidade 3D.** A Unity usa a mesma geometria que fundamenta a validação. O quarteirão de prova visual em terreno inclinado (a definir para o EA; o original, de inspiração brasileira, está em [futuras expansões](futuras-expansoes/brasil/quarteirao-de-prova-visual.md)) permite julgar o acabamento na câmera normal de jogo e de perto: calçada e meio-fio contínuos, marcações acompanhando as curvas, cruzamentos bem resolvidos, materiais convincentes e térreos reconhecíveis. Reeditar a avenida faz parte do teste visual (Plano Estratégico, 6.1.1).

## 6. Marcos seguintes

| Marco | O que precisa ser demonstrado |
|---|---|
| Construção 3D com relevo | Desenhar e reeditar o quarteirão inclinado. A prévia mostra o contorno, a inclinação e os acessos afetados. As malhas acompanham a edição. |
| Obras em níveis diferentes | Uma sobreposição rejeitada no mesmo nível torna-se viável com um viaduto quando há altura livre e posição para os apoios. Testar um cruzamento e uma sobreposição longitudinal. Confirmar que os níveis só se conectam quando o jogador constrói a ligação. |
| Trânsito e orçamento | Comparar soluções para o mesmo problema. Um cruzamento no solo pode exigir mais área e gerar filas. Um viaduto pode manter os fluxos separados e exigir mais obra e manutenção. O jogador consegue entender os custos e efeitos de cada escolha. |

---

**Diretriz final.** O jogador pode insistir numa ideia criativa e descobrir o que precisa mudar para viabilizá-la. Se o traçado conflita, ele pode procurar mais espaço, ganhar altura, mudar o perfil, redesenhar o acesso ou investir em outra estrutura. Essas escolhas fazem parte da construção da cidade.
