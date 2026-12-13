# Urbanworks — Referências de construção

Material de estudo para a Fase 2, reunido em 12/12/2026. A especificação de Ocupação Configurável de Lotes (*Lot Layout*) terá documento próprio. As questões abaixo orientam a observação dos exemplos e deixam as decisões de implementação em aberto.

> **Prioridade da Fase 2.** Para o *Lot Layout*, estudar primeiro as imagens de **Citystate Metropolis**, em especial a implantação dos edifícios em lotes irregulares. Usar **Cities: Skylines II** para estudar ferramentas de construção, encaixes, medições e avisos. O Urbanworks mantém o zoneamento por lotes poligonais livres, independente da grade visível nas capturas.

## Direção visual aprovada do Urbanworks

Artes conceituais fornecidas pelo autor em 12/12/2026. O mundo permanece realista. Os efeitos de luz e transparência pertencem às ferramentas de planejamento.

- [Prévia viária](imagens/urbanworks-previa-viaria.png) — faixa azul translúcida, bordas luminosas, eixo tracejado, nós em anéis, alças distinguíveis e medidas junto ao traçado. Os valores da ilustração são exemplos.
- [Seleção residencial](imagens/urbanworks-selecao-residencial.png) — terreno natural em repouso, contorno suave ao apontar e arestas ciano neon ao clicar. Preenchimento quase invisível à distância, adaptado ao perímetro e ao relevo. Sem pin central. Painel contextual com uso, área, acesso e construção.

Reservar âmbar para advertências e vermelho com explicação para recusas. Combinar cor, forma e texto. As demais cores de uso continuam em aberto.

## Construção e edição pelo mouse

**Diretriz de UX do Urbanworks.** O jogador deve conseguir construir e ajustar uma malha viária complexa usando apenas o mouse. Toda operação essencial deve estar disponível na interface, sem exigir que o jogador memorize teclas ou combinações. Os atalhos aceleram as mesmas ações.

| Ação | Interação esperada |
|---|---|
| Traçar uma rua | Escolher a ferramenta e o perfil na interface. Clicar no ponto inicial e no final. Para curvas, posicionar pontos intermediários ou arrastar alças visíveis. |
| Editar a rede | Selecionar diretamente uma rua, extremidade, nó ou cruzamento. Mostrar os controles da seleção. Arrastar alças para ajustar o traçado e, quando o perfil permitir, a largura e outros parâmetros. |
| Avaliar a mudança | Atualizar a prévia durante o arraste. Exibir medidas, encaixes, conflitos e consequências para os acessos dos lotes antes de confirmar. Identificar o trecho afetado com texto ou símbolos além da cor. |
| Confirmar ou cancelar | Oferecer controles visíveis para ambas as ações. Cancelar restaura o estado anterior, sem criar uma entrada no histórico. Se o botão direito também cancelar, distinguir o clique do arraste para girar a câmera. |
| Rever a edição | Manter **Desfazer** e **Refazer** acessíveis pela interface e indicar quando cada ação está disponível. |

**Ensaio de usabilidade sugerido.** Sem tocar no teclado, desenhar uma curva, conectar uma rua lateral e ajustar o cruzamento. Arrastar uma alça até a prévia indicar que um lote perderá acesso. Cancelar e conferir se o acesso permaneceu. Repetir, confirmar uma alteração válida, desfazer e refazer. Registrar qualquer ponto que exija teclado ou deixe o jogador sem entender o resultado.

No ensaio inicial `AvenueLab`, o mouse controla a câmera e o teclado aciona a edição da curva. Esses controles são provisórios. A diretriz orienta a evolução da ferramenta e preserva as regras da [Engenharia Viária](../03-engenharia-viaria.md).

## Avenida de referência visual

**Objetivo futuro de qualidade.** Buscar realismo urbano contemporâneo com identidade própria. A avenida deve permitir avaliar numa mesma cena a continuidade da rua curva, os lotes irregulares e a liberdade de compor fachadas com paredes curvas ou edifícios circulares. A aparência simplificada do primeiro ensaio 3D é provisória.

Começar pela infraestrutura que se repete pela cidade. Comparar capturas do mesmo trecho ao nível da calçada, em vista oblíqua e do alto, mantendo o enquadramento e o horário entre versões. Repetir a passagem em diferentes horários para avaliar a iluminação.

| Aspecto | O que observar |
|---|---|
| Geometria | Continuidade das faixas, calçadas, canteiros, rampas e meios-fios nas curvas e nos cruzamentos. |
| Materiais | Escala e transições entre asfalto, concreto, pintura, metal, vidro e vegetação. Verificar se as texturas acompanham a curva. |
| Luz | Sombras de contato, oclusão, reflexos e legibilidade das marcações ao sol e à sombra. |
| Detalhes | Escala e posição de árvores, postes, placas e mobiliário em relação à circulação de pedestres e aos acessos. |
| Câmera | Legibilidade das alças, limites e avisos durante o zoom e a rotação, inclusive sobre áreas iluminadas. |
| Desempenho | Registrar hardware, perfil, resolução, objetos visíveis, instâncias, transições de LOD e tempos de CPU e GPU no mesmo percurso. |

A Intel UHD do ensaio inicial é uma referência de compatibilidade. Avaliar a qualidade visual máxima separadamente dos ajustes por hardware. Priorizar a coerência da rua antes de investir em interiores simulados, fachadas complexas ou grandes catálogos de modelos.

Esta referência não acrescenta critérios de aceite à Fase 2 nem encerra as [pendências do ADR 0003](../decisoes/0003-pendencias-fase2.md) no Marco 0.

## Como ocupar um lote junto a uma curva

![Vista superior de lote entre vias curvas, com dois conjuntos de edifícios, áreas verdes e estacionamento na borda superior e à direita](imagens/citystate-metropolis-lote-curvo.png)

*Citystate Metropolis. Captura enviada pelo autor do projeto como referência visual externa.*

Na imagem, as bordas do lote acompanham as ruas. Os edifícios têm contornos mais regulares. Entre eles, árvores e caminhos ocupam parte do espaço livre. As fileiras de vagas seguem outras bordas do terreno.

No sistema descrito pelo desenvolvedor, o lote pode ser poligonal e a projeção do edifício sobre o solo (*footprint*) usa uma grade interna. Essa distinção ajuda a avaliar separadamente a liberdade para delimitar o terreno e o controle sobre a posição da construção. [Devlog de Andy Sztark, seção Buildings](https://www.citystategame.com/devlog)

### Perguntas para o protótipo do Urbanworks

- Ao girar ou deslocar o prédio, o jogador consegue identificar o limite do lote, os recuos e a área que continua disponível?
- Em uma esquina, como escolher a fachada principal e manter a entrada de veículos acessível pela rua lateral?
- Como a prévia distingue espaço ocupado por edifícios, circulação, vagas e paisagismo? O que muda quando o lote se estreita junto à curva?
- Quais guias ajudam a alinhar a construção e como o jogador pode dispensá-las para fazer um ajuste livre?

## Citystate Metropolis

> **Eficiência de assets.** A variedade visual do Citystate vem muito de reutilizar peças e instanciá-las. Isso é referência de **técnica** (reutilização e instancing), não um teto de tamanho para o Urbanworks: o tamanho da instalação é medido a partir do conteúdo produzido (Modelo de Produto, seção 8.8).

### Lotes e quadras

![Lotes em leque com edifícios, vagas e jardins na face interna de uma curva](imagens/citystate-metropolis-lotes-em-leque.png)

**Lotes em leque.** Observe como as divisas convergem para o interior da quadra e como o espaço disponível para vagas e árvores varia de um lote para outro.

![Vista superior de uma avenida curva com lotes nos dois lados e cruzamentos sucessivos](imagens/citystate-metropolis-quadras-avenida-curva.png)

**Quadras ao longo da avenida.** Compare a orientação dos edifícios e a posição dos estacionamentos nos lotes de esquina e nos lotes intermediários.

### Engenharia viária

![Prévia de uma alça curva com pontos de encaixe, linhas de orientação e seleção de perfil viário](imagens/citystate-metropolis-edicao-de-alca.png)

**Edição de uma alça.** Observe quais guias ajudam a prever o caminho da curva e como distinguir o trecho em edição das pistas existentes.

![Dois viadutos paralelos sobre uma via dividida, com alças curvas, pilares e vegetação](imagens/citystate-metropolis-viadutos-e-alcas.png)

**Viadutos e alças.** Acompanhe as setas de circulação para identificar onde as pistas se conectam. Observe como pilares, sombras e bordas dos tabuleiros ajudam a distinguir os níveis.

*As quatro capturas de Citystate Metropolis foram fornecidas pelo autor do Urbanworks para estudo visual.*

### Fontes e vídeos

| Material | O que observar |
|---|---|
| [Devlog oficial](https://www.citystategame.com/devlog) | Relação entre terreno, curvas das ruas, lotes e geração procedural. |
| [Edifício junto a uma rua curva](https://www.youtube.com/watch?v=c6AbZrsTMKQ) | Implantação de um volume regular em um lote irregular e uso do espaço restante. |
| [Página do jogo na Steam](https://store.steampowered.com/app/2828020/Citystate_Metropolis/) | Apresentação das ferramentas de zoneamento, recuos, edifícios, vagas e terreno. |

### Roteiro do vídeo em português

Marcações fornecidas com o [vídeo de gameplay](https://www.youtube.com/watch?v=JZDjUDq_Hv0).

| Trecho | Tema |
|---|---|
| [02:19](https://www.youtube.com/watch?v=JZDjUDq_Hv0&t=139s) | Ruas e curvas |
| [03:51](https://www.youtube.com/watch?v=JZDjUDq_Hv0&t=231s) | Lotes e zonas |
| [04:47](https://www.youtube.com/watch?v=JZDjUDq_Hv0&t=287s) | Construção |
| [06:46](https://www.youtube.com/watch?v=JZDjUDq_Hv0&t=406s) | Desenho manual de edifícios |
| [17:49](https://www.youtube.com/watch?v=JZDjUDq_Hv0&t=1069s) | Mapas |

## Cities: Skylines II

### Interação durante a construção de vias

![Prévia de uma curva com guias de alinhamento, ângulos, comprimentos, inclinação e custo](imagens/cities-skylines-ii-curva-guias-e-medidas.png)

**Ajuste da curva.** Observe como as linhas de orientação prolongam o traçado. Avalie quais medidas o jogador precisa ver junto ao cursor e quais podem ficar no painel para manter a curva visível.

![Prévia de rua em azul, edifício destacado em amarelo e aviso de sobreposição](imagens/cities-skylines-ii-previa-de-via-conflito-com-edificio.png)

**Conflito antes de confirmar.** A prévia destaca a edificação atingida. Para o Urbanworks, investigar se o jogador consegue identificar o obstáculo, entender o bloqueio e ajustar o traçado sem sair da ferramenta.

*Capturas de Cities: Skylines II fornecidas pelo autor do projeto para estudo de interação.*

### Documentação de apoio

| Material da Paradox | O que observar |
|---|---|
| [Road Tools](https://www.paradoxinteractive.com/games/cities-skylines-ii/features/road-tools) | Guias, ângulos, encaixe automático, curvas, paralelas, cruzamentos, cortes, aterros e edição. |
| [Map Editor](https://www.paradoxinteractive.com/games/cities-skylines-ii/modding/dev-diary-2-map-editor) | Escultura do relevo, mapas de altura, vegetação, objetos e conexões externas. |
| [Zones & Signature Buildings](https://www.paradoxinteractive.com/games/cities-skylines-ii/features/zones-signature-buildings) | Diferenças entre preencher uma área, selecionar por retângulo e pintar zonas. |

Ao comparar ferramentas, registre qual decisão o jogador está tomando, o que ele consegue prever antes de confirmar e como pode corrigir um erro. Relacione os achados à [engenharia viária](../03-engenharia-viaria.md) e ao [Modelo de Produto](../02-modelo-de-produto.md).
