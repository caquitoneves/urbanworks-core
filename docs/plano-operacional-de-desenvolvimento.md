# Plano operacional de desenvolvimento · Unity

**Posição em 13/12/2026.** A implementação começou do zero. Há código para um laboratório em plano. A primeira versão abriu em Play. O usuário relatou resultado positivo nas primeiras junções e dificuldades de câmera. Nenhuma fase está aceita nesta base. As pendências do [Marco 0](roadmap-de-desenvolvimento.md) permanecem abertas até evidência específica.

## 1. Ponto de partida

**U01 · Evidência do usuário, 13/12/2026.** A captura inicial mostra a aba Game em Play com três estudos e uma falha diagonal no chão. Foi corrigida a ordem dos índices da segunda face. A nova versão acrescenta zoom junto ao cursor, deslocamento e órbita. A verificação manual destas alterações está pendente.

**U02 · Implementação parcial.** O [eixo](../Assets/Urbanworks/Domain/Alignment.cs) usa integração por quadratura, inversão por distância e subdivisão adaptativa com tolerância de 2,5 cm para eixo, bordas e [greide](../Assets/Urbanworks/Domain/VerticalProfile.cs). O perfil vertical de Hermite usa distância horizontal, alturas e inclinações nas pontas. A malha lê a altura. A edição visual segue plana.

**U03 · Primeira integração, sem aceite.** A [via física](../Assets/Urbanworks/Domain/PhysicalRoad.cs) conserva perfil, eixo, IDs de pontas e passagens. [Propostas e histórico](../Assets/Urbanworks/Application/Sketchbook.cs) trabalham sobre uma revisão da sessão. Mover uma ponta recalcula os braços incidentes. Cancelar não consome IDs. Mudanças de quantidade de subdivisões substituem as passagens internas. Um cruzamento pode promover uma passagem a extremo compartilhado. A busca de pontas é linear. A malha consolidada é reconstruída após edições.

O [arquivo UWR1](../Assets/Urbanworks/Application/NetworkSnapshot.cs) registra geometria, greide, perfil por ID e largura, vínculos e contadores de IDs. A soma SHA-256 detecta corrupção acidental. Abrir reconstrói outra sessão e confere perfil e largura antes da troca. Mudanças internas do catálogo que mantenham o mesmo ID e largura não são detectadas.

**U05 · Parcial, sem aceite.** Na criação, [encontros em nível](../Assets/Urbanworks/Application/RoadConnections.cs) dividem os eixos em uma transação. O [recorte](../Assets/Urbanworks/Domain/JunctionLayout.cs) reserva espaço para esquinas, T e X e a [superfície](../Assets/Urbanworks/Client/JunctionSurface.cs) é derivada na prévia e após confirmar. O arraste não subdivide vias. A detecção usa cordas com refinamento nas curvas. Faltam validar tangências, curvas próximas, perfis mistos e conflitos globais de borda. Sem migração de sobreposições antigas ou conexões operacionais. Casos automatizados e inspeção em Play das novas prévias pendentes.

**U06 · Interação parcial (13/12/2026).** [Câmera](../Assets/Urbanworks/Client/CameraGestures.cs) com perspectiva e planta, deslocamento, órbita e zoom ancorado no cursor. [Ponteiro](../Assets/Urbanworks/Client/RoadPointer.cs) com realce, largura e encaixe. Ao atravessar duas ruas em nível, esperar dois X antes do clique, sem alterar a rede. Confirmar, desfazer e revisar um nó com a câmera girada. O C# compilou externamente com referências da Unity 6000.7.0f1, sem erros ou avisos. Shader, gestos e resultado visual aguardam Play. A prévia é uma sobreposição sobre a malha atual. Travessias de pedestres e movimentos operacionais continuam fora dessa entrega.

**U05/U06 · Guias e marcadores (13/12/2026).** Os anéis recebem núcleo claro, halo de contato e feixe atenuado em perspectiva. As marcas menores têm três pontos. Com guias ativas, testar uma segunda rua ao lado de uma reta oblíqua, conferir a distância entre eixos e iniciar um ramal perpendicular. O encaixe direto no nó ou eixo tem precedência. Em B-05, testar duas vias de 12 m a 11 m e 12 m entre eixos. Espera-se recusa no primeiro caso e contato admitido no segundo. A verificação cobre os retângulos de trechos retos após recorte, sem validar o interior das junções, curvas próximas ou desníveis. C# compilado externamente sem erros ou avisos. Casos automatizados e inspeção visual desta rodada pendentes.

**U06 · Encaixe de precisão (13/12/2026).** Com o ímã ativo, aproximar o cursor de um nó intermediário ou do ponto a meia distância do eixo. O segundo é uma referência virtual até confirmar. Testar uma via de 200 m com ramal central e uma curva de três subdivisões, onde metade do comprimento difere dos nós internos. Conferir o ID da passagem em T e X (B-08). Ao chegar com uma reta em outra reta, a sugestão de 45° ou 90° cede à posição do nó ou do meio. Conferir a saída diagonal em relação à tangente local. C# compilado externamente, sem execução dos casos ou inspeção em Play nesta rodada.

**U05/U06 · Diagnóstico espacial em planta (13/12/2026).** [RoadFootprint](../Assets/Urbanworks/Domain/RoadFootprint.cs) substitui o teste exclusivo de retas. A criação e o movimento verificam a largura total dos trechos editados contra a rede proposta. A validação e a malha compartilham as seções já aparadas. O recorte de células convexas localiza a primeira invasão e admite contato de bordas. A prévia exibe X, legenda e orientação para afastar os eixos. Em B-05, ensaiar uma curva de 12 m cuja distância mínima ao eixo reto de outra via de 12 m seja 10 m e repetir com 13 m. Esperam-se recusa sem mutação e aceitação, respectivamente. C# compilado externamente sem avisos ou erros. Casos automatizados e Play pendentes. A aproximação depende da amostragem. Não cobre a superfície interna das junções, autointerseções de um mesmo trecho ou volumes em desnível.

**U05 · Esquinas por concordância circular (13/12/2026, Claude).**

- **Diagnóstico.** A esquina era formada por duas Béziers independentes, uma para o meio-fio e outra para a borda externa, com controles empíricos. O passeio estreitava em funil (larguras diferentes, T curvo) e havia degraus nas esquinas obtusas.
- **Correção em [JunctionPatch](../Assets/Urbanworks/Domain/JunctionPatch.cs).**
  - O meio-fio é uma concordância circular tangente às bordas das bocas, prolongadas pela tangente real após o recorte. O raio é o maior que cabe no recorte; não vem de uma norma.
  - A borda externa é a concordância das bordas externas, procurada entre os dois raios concêntricos (pela maior e pela menor largura) para maximizar o passeio no ponto mais estreito. Com larguras iguais, o passeio fica constante.
  - O arco respeita a tolerância de corda do eixo (2,5 cm).
  - Casos degenerados mantêm a construção anterior.
- **Evidência automatizada** ([casos](../Tools/Urbanworks.Model.Checks/JunctionChecks.cs)). A qualidade da esquina passou a ser verificada:
  - passeio ≥ menor largura das bocas;
  - tangência nas bocas;
  - deflexão ≤ 8° entre amostras.
  
  Cenários aprovados (bandas, orientação, persistência e histórico em cada um):
  - X local × local;
  - X avenida × avenida;
  - X avenida × coletora assimétrica;
  - X oblíquo de 60°;
  - T avenida × local a 45°, 60°, 90°, 120° e 135°;
  - três larguras;
  - T curvo com ciclovia;
  - nó compartilhado deslocado;
  - recusa de transição em linha.
- **Evidência visual.** Capturas da Unity 6000.7.0f1 em batchmode, numa cópia isolada, em planta e perspectiva. O funil e os degraus sumiram.
- **Desempenho.** Mediana de 4,2 a 4,5 ms por prévia (antes, 2,5 ms) e p95 de 4,7 ms, com 31 junções e uma reconstruída por operação.
- **Limitações e pendências.**
  - Em ângulos agudos (45°), o raio do meio-fio fica pequeno porque a reserva do recorte é fixa (2,8 m). O passeio não estreita, mas forma um gancho com a quina do lote viva. Definir o raio de esquina por perfil ou contexto é decisão de produto pendente.
  - Os canteiros centrais terminam retos na boca, sem nariz arredondado.
  - Inspeção em Play pelo dono pendente.

**U06 · Seleção contextual (13/12/2026, Claude).**

- **Comportamento.** Fora da ferramenta de desenho, um clique curto seleciona e um clique arrastado continua movendo a câmera. Há quatro alvos, nesta ordem de prioridade:
  - nó (extremidade ou intermediário);
  - superfície da junção (leito comum, calçada da esquina ou faixa na boca);
  - faixa da via, com o segmento.
- **Domínio e aplicação.** A consulta `Sketchbook.Pick` ([NetworkPick](../Assets/Urbanworks/Application/NetworkPick.cs)) devolve identidades persistentes e medidas, sem referências mutáveis. A [seleção](../Assets/Urbanworks/Client/SelectionPanel.cs) é refeita a cada revisão e desaparece se o alvo deixar de existir.
- **Interface.** O cartão mostra perfil, extensão, largura, segmento, estaca, faixa e sentido do perfil, ou o tipo da junção, o menor ângulo e a área. O realce contorna a via com a faixa no segmento, a junção ou só a esquina escolhida. Esc, o botão direito ou × limpam a seleção.
- **Evidência.**
  - Casos automatizados: nó em T, faixa e segmento com estaca e afastamento, calçada, canteiro, ciclofaixa, ponto fora da rede, calçada da esquina, leito comum, desfazer e refazer.
  - Compilação na Unity 6000.7.0f1 sem erros.
  - Capturas de um player Windows gerado numa cópia isolada, com a HUD: faixa, canteiro, esquina, leito e nó.
- **Pendências.**
  - Inspeção em Play pelo dono.
  - A consulta é em planta e não distingue desníveis sobrepostos.
  - Seleção múltipla, alças e edição a partir da seleção ficam para a Etapa B.

**U06 · Edição da curva por alça (13/12/2026, Claude).**

- **Comportamento.** A via selecionada mostra a alça da Bézier quadrática e as guias até as pontas. Arrastar a alça gera uma prévia descartável; ao soltar, a barra Confirmar/Cancelar do movimento de nós aparece. Uma curva que cria cruzamento, sobrepõe vias ou ocupa uma saída é recusada em coral, com o motivo. **Retificar** aparece no cartão de vias curvas.
- **Domínio.** [`Sketchbook.Reshape`/`Straighten`](../Assets/Urbanworks/Application/RoadReshape.cs) preservam pontas, perfil, greide e IDs das pontas. Só a alça muda; o UWR1 já grava esse dado, então o formato fica intacto. Se o número de segmentos muda, as passagens internas recebem IDs novos, como no arraste de pontas.
- **Decisão.** A curva cúbica não foi adotada. Mudaria o formato UWR1 e exigiria migração. A quadrática cobre curvar e retificar. O ganho da cúbica (curva em S, tangentes independentes nas pontas) é decisão pendente.
- **Evidência.**
  - Casos automatizados: prévia isolada, pontas e IDs preservados, reabertura UWR1 com a mesma alça, recusa de cruzamento sem mutação, retificar, desfazer e refazer.
  - Compilação na Unity sem erros.
  - Capturas de player Windows: alça, recusa, prévia com T a 59°, revisão e via aplicada com raio mínimo.
- **Pendências.**
  - Inspeção em Play pelo dono.
  - A prévia mantém os recortes antigos dos outros braços das junções das pontas até confirmar.

**Etapa C · Prolongamentos e continuidade tangencial (13/12/2026, Claude).**

- **Comportamento.** Com o ímã ativo, cada ponta livre (nó de grau 1 em nível) projeta o prolongamento do eixo no sentido de saída, até 160 m. O alcance é parâmetro deste laboratório, não norma. Ao desenhar, o cursor encaixa:
  - no prolongamento ("Prolongamento do eixo");
  - no encontro de dois prolongamentos ("Cruzamento de prolongamentos"), que tem precedência.
  
  Começar uma via numa ponta livre herda a tangente de chegada. A guia de alinhamento e a alça da curva passam a seguir essa direção. O encaixe em nó ou eixo existente continua prevalecendo, e o desenho livre segue possível.
- **Código.** [VirtualGuides](../Assets/Urbanworks/Application/VirtualGuides.cs) contém `Extensions`, `SnapToExtension` e `FreeEnd`, sem Unity e sem estado novo. Ponta conectada deixa de ser referência.
- **Evidência.**
  - Casos automatizados: prolongamento, cruzamento de dois prolongamentos, ponto fora, ausência de prolongamento sobre a própria via, continuidade e nova ponta após continuar.
  - Compilação na Unity sem erros.
  - Capturas de player Windows com os dois encaixes. Os pontos registrados foram (20; 0) e (60; 0).
- **Pendências.**
  - Inspeção em Play pelo dono.
  - Conferência pelo dono, em Play no editor, do alinhamento global e dos diagnósticos registrados abaixo.

**Etapa C · Divisão e fusão de segmentos (13/12/2026, Claude).**

- **Divisão** ([SegmentTopology](../Assets/Urbanworks/Application/SegmentTopology.cs)).
  - Usa a subdivisão exata da Bézier quadrática e do greide de Hermite.
  - A primeira parte mantém o ID da via e a segunda recebe o próximo ID. O nó de divisão é novo, ou é a passagem existente no ponto. Nenhum ID é reutilizado.
  - O nó em linha não recebe recorte, então a superfície fica contínua.
  - Recusa a menos de 1 m das pontas, fora da via e dentro da reserva de uma junção. O valor de 1 m é parâmetro do laboratório.
- **Fusão.**
  - Só vale num nó de grau 2, com o mesmo perfil e o mesmo sentido de traçado. Sem ângulo, os dois trechos precisam formar, dentro de 1 µm, uma única Bézier: a alça é reconstruída pela interseção das tangentes externas.
  - Sobrevive o menor ID de via. A operação registra `Replaced` (removido → sobrevivente), `RemovedRoads` com a posição original e `RetiredNodes`. `Successor` segue as fusões aplicadas.
  - Recusas com diagnóstico: ramificação, ponta livre, ângulo, reta seguida de curva tangente, perfis diferentes, sentidos opostos e anel.
- **Histórico.** A operação passou a remover vias e a reinseri-las na posição original ao desfazer. A ordem da rede e o UWR1 voltam idênticos. O formato não mudou.
- **Interface.** O cartão de via oferece **Dividir aqui**, com o ponto marcado no eixo, e seleciona o novo nó. O cartão de nó mostra o diagnóstico de fusão e **Fundir vias** quando é seguro.
- **Evidência.**
  - Afastamento entre a geometria original e as partes: 5,7·10⁻¹⁴ m na reta e 1,6·10⁻¹¹ m na Bézier.
  - Casos automatizados: retas, Bézier, incompatíveis, ramificação, Undo/Redo e UWR1. Comparam ordem, IDs, nós, geometria e greide em representação exata.
  - Compilação na Unity sem erros. Player Windows: divisão, nó com fusão possível, fusão, T com recusa e desfazer até o estado inicial.
- **Limitação.** As passagens internas (nós automáticos a cada 100 m no máximo, sem conexões) são recalculadas pela geometria de cada parte. O ID é mantido quando a posição coincide; caso contrário a passagem é registrada em `RetiredNodes` e Desfazer a restaura. A substituição de IDs não é gravada no UWR1, porque o histórico não é persistido.

**U06 · Seleção pela via entre junções (13/12/2026, Claude).**

- **Decisão do dono.** A unidade visual de seleção é a via entre junções. O segmento interno de até 100 m é unidade técnica e não aparece ao jogador.
- **Comportamento.**
  - O quadro vai de calçada a calçada em toda a via. Ele atravessa nós em linha, como os criados por Dividir aqui, e fecha nas junções, nas esquinas em L e nas pontas livres. A regra está em [`Sketchbook.Stretch`](../Assets/Urbanworks/Application/NetworkPick.cs).
  - O cartão mostra a extensão "entre junções", ou "de extensão" quando há ponta livre, e a estaca ao longo do trecho. A faixa clicada aparece só no cartão. O marcador de divisão fica no ponto clicado.
  - Passagens internas deixaram de ser selecionáveis como nó.
- **Evidência.**
  - Casos automatizados: o trecho atravessa o nó de divisão e para na esquina em L e na junção em T; passagem interna não é selecionável.
  - Play no editor Unity 6000.7.0f1, cópia isolada, Game view de 880×434: via curva, a mesma via dividida em 2 partes, avenida de 350 m com 4 segmentos internos, bulevar curvo de 426,7 m em perspectiva girada, e coletora e bulevar de larguras diferentes.
  - O dono aprovou o resultado ("tudo suave e lindo").

**Etapa C · Inversão do sentido de traçado (13/12/2026, Claude).**

- `Sketchbook.Reverse` conserva o ID, troca as pontas, mantém a alça, inverte os nós e transforma o greide para a nova orientação. Só aceita perfis simétricos ao espelhamento: bandas em ordem inversa, com `Forward` e `Backward` trocados. Assim, a seção física e a mão de tráfego não mudam. Perfis assimétricos recebem diagnóstico sem mutação.
- A fusão de duas vias em sentidos opostos inverte internamente a via removida quando o perfil permite; a geometria e o sentido da sobrevivente são preservados. Perfis assimétricos continuam recusados. O UWR1 não mudou.
- O cartão da via oferece **Inverter sentido** ao lado de **Dividir aqui**. A faixa selecionada mantém a posição física, e o cartão atualiza a indicação entre “contra o sentido do traçado” e “no sentido do traçado”.
- **Evidência do modelo:** `dotnet run --project Tools\Urbanworks.Model.Checks -p:EnableSourceLink=false`, executado na raiz `base`, aprovado. Os casos cobrem reversão dupla e estado exato (incluindo larguras e inclinações do greide), geometria em planta e elevação, recortes, IDs, UWR1, Undo/Redo, recusa assimétrica sem mutação e fusão oposta simétrica com geometria preservada.
- **Evidência visual:** Play no editor Unity 6000.7.0f1, cópia isolada, Game view 880×434. O cartão passou de “contra o sentido do traçado” para “no sentido do traçado”, mantendo a via selecionada; o botão aparece junto de **Dividir aqui**. Capturas: `play-1a-curva-antes-inversao.png` e `play-1b-curva-depois-inversao.png` na cópia `uw-visual-claude-1`. Sem erros de compilação; o log também contém a exceção interna conhecida de `UnityEditor.Search`.

**Etapa C · Dimensões dinâmicas (13/12/2026, Claude).**

- `SurveyOverlay` compartilha as pílulas de comprimento e raio do desenho e da edição de curvas, ângulos com arco sutil, deslocamento `Δ` em relação ao nó original e espaçamento perpendicular da guia paralela. As cotas acompanham as prévias calculadas; o posicionamento busca evitar áreas reservadas do HUD e colisões entre pílulas. O raio é omitido quando a alça é numericamente indistinguível de reta. Não há largura flutuante nem entrada numérica direta.
- **Evidência automatizada:** `dotnet run --project Tools\Urbanworks.Model.Checks -p:EnableSourceLink=false`, executado na raiz `base`, aprovado.
- **Evidência de compilação:** Unity 6000.7.0f1 em modo batch na cópia isolada `uw-visual-claude-1`, compilação concluída sem erros. O log mantém o aviso preexistente `CS0618` em `Editor/Workspace.cs` para `FindFirstObjectByType`.
- **Validação visual:** inspeção em Play aprovada pelo dono (“Está ótimo!”).

**Etapa C · Alinhamento global e angular (13/12/2026, Claude).**

- `AlignmentGuides` escolhe até três eixos próximos dentro de 120 m, elimina referências colineares duplicadas e fornece guias de 45°/90° e suas interseções. O encaixe preserva a prioridade nó > eixo existente > interseção > guia única. As sugestões só aparecem durante desenho e arraste; o traçado livre continua disponível.
- O mesmo cálculo orienta a construção e o ajuste da alça Bézier, além do movimento de nós. Sem referências locais, não há linhas persistentes no mapa.
- **Evidência automatizada:** os checks do modelo cobrem limite e ordenação das referências, deduplicação, direções e interseções de guias; `dotnet run --project Tools\Urbanworks.Model.Checks -p:EnableSourceLink=false`, na raiz `base`, aprovado.
- **Evidência Unity:** compilação/player Windows na cópia isolada `uw-visual-claude-1`, 1280×800, sem erros. As capturas `Build\play-6-alignment-parallel.png`, `Build\play-7-alignment-90.png` e `Build\play-8-alignment-bezier-45.png` mostram paralela, perpendicular e sugestão angular Bézier. Play no editor ainda aguarda conferência do dono.

**Etapa C · Diagnósticos espaciais localizados (13/12/2026, Claude).**

- Propostas inválidas retornam `SpatialDiagnostic` com posição e IDs disponíveis: sobreposição de seção, conflito de nível, cruzamento não intencional ao mover/curvar, conexão ocupada, transição de perfil, falta de espaço e contorno de junção inválido. A camada de interface só mostra o marcador durante a prévia inválida; ao corrigir ou cancelar, ele some. Nenhuma regra operacional de tráfego é inferida.
- **Evidência automatizada:** checks validam localização, tipo e ausência de mutação para sobreposição, conflito de nível, transição de perfil, espaçamento e cruzamento em edição.
- **Evidência visual:** na cópia isolada, `Build\play-9-diagnostic-overlap-preview.png` registra a exceção durante a prévia e `Build\play-10-preview-valid-silence.png` registra a prévia válida sem erro. O Play do editor aguarda conferência do dono.

**Etapa C · Alinhamento relacional entre extremidades de vias (13/12/2026, Devin).**

- **Problema.** As guias de 45°/90° e os prolongamentos já orientavam o traçado. Ainda não havia sugestão da relação entre a ponta em edição e outra ponta livre: pontas frente a frente, pontas lado a lado e tangente da curva alinhada ao eixo de uma ponta vizinha.
- **Interpretação.** São tratados quatro casos.
  - Prolongamento da ponta existente: comportamento anterior, sem direção de chegada.
  - Duas pontas livres: frente a frente ou lado a lado.
  - Ponta livre × eixo de via: o encaixe no eixo existente continua prevalecendo.
  - Melhor referência local: escolha determinística entre as linhas e os cruzamentos disponíveis.
- **Comportamento** ([EndAlignment](../Assets/Urbanworks/Application/EndAlignment.cs)).
  - `Sketchbook.AlignEnd` deriva linhas de referência das pontas livres em nível (grau 1, mesmo critério de `FreeEnd`) dentro de `ExtensionReach` (160 m).
  - **Prolongamento:** raio no sentido de saída da referência.
  - **Frente a frente:** o mesmo raio, quando a chegada da ponta editada é oposta ao sentido de saída.
  - **Lado a lado:** perpendicular à referência que passa pela própria ponta, só quando as direções são paralelas.
  - `Sketchbook.AlignHandle` cobre a alça Bézier: a linha passa pela ponta da curva (início e/ou fim) com a direção do eixo da referência. O resultado é tangente paralela ou tangente no eixo da ponta, quando essa ponta já está sobre o eixo da referência.
  - A sugestão devolve apenas posição e relação. Não conecta pontas nem cria ID. A confirmação continua passando por `Propose`, `Move` ou `Reshape` e pela revisão Confirmar/Cancelar existente.
- **Decisões geométricas.**
  - A direção de chegada é a tangente local real da Bézier na ponta: `End − Control` no desenho de curva, ponta oposta ou controle preservado no arraste (`Sketchbook.ArrivalAt`, igual a `PhysicalRoad.MoveEndpoint`).
  - A tolerância angular de compatibilidade (`RelationAngle` = 12°) e a histerese (`RelationHysteresis` = 1,5 × tolerância, com vantagem de meia tolerância para a sugestão mantida) são parâmetros de laboratório, não norma.
  - Os cálculos permanecem em `double` no núcleo.
- **Seleção.**
  - São excluídas a ponta arrastada, as vias incidentes a ela (mesma via), a ponta inicial do traçado, pontas conectadas (grau ≠ 1), pontas elevadas e a via cuja alça está sendo editada.
  - Linhas equivalentes são deduplicadas: mesma linha infinita; nos raios, também o mesmo sentido.
  - Cruzamentos (relação × relação ou relação × guia angular) vencem linhas isoladas. Dentro de cada grupo vence a menor distância. Os empates seguem a ordem estável por nó, âncora e tipo.
  - A chave da sugestão anterior (`EndAlignmentKey`) mantém o candidato atual enquanto ele continua competitivo, o que evita alternância entre quadros.
- **Integração com snapping.**
  - A ordem nó existente > eixo existente > interseção de guias > guia individual foi preservada. `AlignEnd` e `AlignHandle` recusam quando há nó ou eixo dentro da tolerância.
  - No cliente, as interseções de guias dos eixos próximos são avaliadas antes. Depois vêm os cruzamentos relacionais, as linhas relacionais e, por fim, as guias angulares individuais. A linha relacional ocupa o lugar que o prolongamento já tinha.
  - `SnapToExtension` passou a ser o caso sem direção de chegada de `AlignEnd`: não há segundo mecanismo.
  - O desligamento das guias (ímã) desativa a relação.
  - Custo: uma varredura linear das pontas por consulta, como `NearestEndpoint`, e uma lista reutilizada sem alocação por candidato. Sem índice espacial.
- **Visual.**
  - Ponta de referência em âmbar com o sentido de saída.
  - Linha proposta tracejada em ciano e posição de encaixe em ciano.
  - A ponta em movimento mantém o marcador existente; a conexão confirmada continua marcada pela junção da prévia.
  - Pílula com a relação (“Pontas frente a frente · 60 m”, “Pontas lado a lado · eixos 60 m”, “Tangente paralela à ponta”, “Cruzamento de prolongamentos”).
- **Arquivos.** `Application/EndAlignment.cs` (novo) e `Application/VirtualGuides.cs`. No cliente: `SurveyOverlay.cs`, `RoadPointer.cs`, `SketchView.cs` e `EndpointInteraction.cs`. Checks em `Tools/Urbanworks.Model.Checks/JunctionChecks.cs`.
- **Evidência automatizada (testado).** `dotnet run --project Tools/Urbanworks.Model.Checks -p:EnableSourceLink=false` foi aprovado, com os checks anteriores inalterados (incluindo os prolongamentos, agora delegados). O novo bloco “Alinhamento relacional” cobre:
  - frente a frente, mesmo sentido e direção a 30°;
  - chegada degenerada, lado a lado, direções incompatíveis e tolerância angular;
  - mesma via, ponta inicial, rede vazia, ausência de candidatos, alcance de 160 m e entradas degeneradas;
  - precedência de nó e de eixo, cruzamento antes de linha isolada e cruzamento com guia angular;
  - mudança de direção, ponta conectada, referências concorrentes, desempate, histerese e deduplicação;
  - reta (prévia sem mutação, cancelamento, confirmação sem conexão automática, UWR1, Undo/Redo);
  - Bézier (tangente local e alça do traçado);
  - ajuste de alça (tangente paralela e no eixo, IDs, UWR1, Undo/Redo);
  - movimentação de ponta (sugestão, prévia, confirmação sem fusão, UWR1, Undo/Redo, tangente local da curva).
- **Compilação.**
  - Domínio e aplicação compilados em `net10.0` e `netstandard2.1`.
  - Cliente compilado fora da Unity, em `netstandard2.1`/C# 9, contra os módulos UnityEngine 2021.3, sem erros nem avisos novos.
  - **Não executada** a compilação na Unity 6000.7.0f1: a sessão rodou em Linux, sem o editor.
- **Validação visual.** **Não executada** e sem aprovação do dono. Pendente em Play:
  - aproximação de duas pontas e sugestão relacional;
  - ignorar e aceitar/confirmar;
  - alinhamento com eixo;
  - reta, Bézier e ajuste de pontas;
  - referências concorrentes;
  - rotação/movimentação da câmera;
  - desativação das guias e saída do modo de construção.
- **Limitações.**
  - A relação considera pontas livres em nível. Não cobre nós de grau ≥ 2 como referência nem pontas elevadas.
  - Na alça, o lado a lado não se aplica.
  - O raio de busca usa a tolerância em pixels convertida para metros (máximo de 10 m).
  - A legibilidade das cores e pílulas em cenas densas não foi conferida.

**Etapa C.1 · Inteligência geométrica avançada (13/12/2026, Devin).**

- **Problema.** Na cadeia em U (rua inferior com a ponta esquerda livre, lateral direita e a rua superior em construção a partir da ponta da lateral), o canto da quadra não encaixava. A interseção das guias dos eixos próximos era avaliada antes da relação entre pontas. Essa interseção nasce no pé da projeção do cursor sobre a via de baixo e desliza com ele, então marcava um ponto que não era o canto. Além disso, a ponta livre só projetava a perpendicular quando as direções eram paralelas.
- **Endpoint Axis Guides** (implementado, testado). Em `Sketchbook.AlignEnd` ([EndAlignment](../Assets/Urbanworks/Application/EndAlignment.cs)), cada ponta livre em nível (grau 1) projeta, relativo à tangente local da via na ponta:
  - eixo longitudinal à frente (0°): o prolongamento anterior, que continua frente a frente quando a chegada é oposta;
  - eixo longitudinal para trás (180°, `Rearward`): só além da própria via (comprimento + tolerância) e fora da via da ponta inicial do traçado, onde repetiria a continuação já coberta pela tangente de chegada;
  - eixo perpendicular (90°/270°): lado a lado com chegada paralela; `Perpendicular` quando a chegada segue a própria perpendicular.
  - Com chegada indefinida (primeira ponta) ou incompatível, as projeções novas entram só nos cruzamentos (`EndReference.CrossOnly`). Isoladas, valem apenas com a chegada alinhada a elas, o que mantém o comportamento da Etapa C fora dos cantos.
  - Nas Bézier, a direção é a tangente efetiva na ponta (`End − Control` ou `Control − Start`), não o controle. Pontas conectadas não projetam.
  - O alcance continua `ExtensionReach` (160 m, parâmetro de laboratório). As projeções aparecem apenas como a linha tracejada da sugestão ativa, nunca como linhas permanentes.
  - `SnapToExtension` usa `ExtensionsOnly`: os prolongamentos anteriores não mudaram.
- **Corner Snap** (implementado, testado).
  - O canto é o cruzamento exato entre uma projeção e uma linha de construção da âncora. `AlignmentGuides.Construction` monta essas linhas: tangente de chegada e direções das referências próximas, a 0°/±45°/90°; sem chegada, o eixo X. Antes essa montagem ficava no cliente.
  - No arraste, `Sketchbook.Pivot` acrescenta as linhas que partem da ponta fixa da via arrastada, com a chegada da via vizinha nela; numa curva, partem do controle preservado. O canto da quadra aparece também ao arrastar a ponta da rua superior.
  - Cruzamentos perpendiculares são marcados com `EndAlignment.Square`. Paralelas, coincidentes e pontos fora do alcance ou da tolerância não geram cruzamento. Duplicatas são removidas, mantendo a linha utilizável isoladamente e o tipo mais simples. Sem relação segura, o comportamento anterior é preservado.
  - A sugestão só ajusta a posição. Confirmar/Cancelar, `Propose`, `Move` e `Reshape` seguem iguais: nenhuma conexão ou ID antes da confirmação, e o canto não se liga à ponta A.
- **Alinhamento múltiplo** (implementado, testado).
  - A ordem nó existente > eixo existente > interseção > guia individual foi mantida: `AlignEnd` continua recusando com nó ou eixo na tolerância.
  - No nível das interseções, `EndAlignment.Precedes` decide entre o cruzamento relacional e a interseção de guias: vence o cruzamento fixo sobre a interseção que desliza com o cursor (`AlignmentGuideIntersection.Sliding`, pé interno à via); depois, a sugestão mantida (histerese); depois, a menor distância.
  - A disputa vale no desenho (primeira ponta e seguintes), no ajuste de alça e no arraste. Dentro da relação seguem as regras da Etapa C: cruzamentos antes de linhas isoladas, distância, chave anterior e ordem estável por nó, âncora e tipo.
- **Fechamento ortogonal** (implementado como resultado das frentes anteriores, testado; sem ferramenta exclusiva). Retângulos, quadrados, U, U invertido, cadeias rotacionadas e oblíquas fecham pelo canto a 90° e, depois, pelo encaixe normal no nó A. As dimensões não são forçadas. Um fechamento com Bézier usa a tangente efetiva no canto.
- **Visual.**
  - Canto com esquadro branco voltado às duas linhas e cruz ciano iluminada, distinto dos anéis de nó.
  - Linha de construção tracejada branca da âncora ao canto, e projeção tracejada em ciano a partir da ponta de referência em âmbar.
  - Pílula “Canto a 90° · Pontas lado a lado” (em inglês, “90° Corner”) e os novos nomes “Perpendicular à ponta” e “Eixo da ponta (180°)”.
- **Paralelas por deslocamento** (analisado, **não implementado**, decisão pendente).
  - A paralela de uma reta é imediata, mas a de uma Bézier quadrática não é outra quadrática: exigiria aproximação por subdivisão ou nova representação, com impacto em UWR1 e na topologia.
  - Faltam definições de produto: entrada da distância (não há campo numérico no HUD), referência da distância (eixo a eixo ou borda a borda conforme perfis), lado, comportamento em nós e junções da via original, conflitos com vias existentes e se o deslocamento cria uma via ou várias.
  - O lado a lado e as guias paralelas existentes já permitem desenhar paralelas manualmente com precisão.
  - Proposta: começar só por retas, com distância eixo a eixo digitada, lado pelo cursor, prévia, confirmação atômica e um passo de Undo; curvas depois de decidida a representação.
- **Arquivos.** Application: `EndAlignment.cs`, `AlignmentGuides.cs`, `VirtualGuides.cs`. Cliente: `SurveyOverlay.cs`, `RoadPointer.cs`. Checks: `JunctionChecks.cs`. UWR1 não mudou.
- **Evidência automatizada (testado).** `dotnet run --project Tools/Urbanworks.Model.Checks -p:EnableSourceLink=false` foi aprovado com os checks anteriores. Um único check anterior foi ajustado ao novo comportamento: “ponta conectada” agora confirma que a ponta conectada não serve de referência e que resta o eixo para trás da ponta livre oposta. O novo bloco “Inteligência geométrica” cobre:
  - projeções perpendiculares nos dois lados, para trás, via rotacionada, sentido invertido, tangentes Bézier inicial e final, ponta conectada, alcance máximo, chegada incompatível ou indefinida e entradas degeneradas;
  - canto no cenário em U, incluindo a prova de que a interseção anterior deslizava, fora da tolerância, paralelas, coincidentes, desenho livre sem encaixe, precedência de nó e eixo, rede sem referência compatível, interseção fixa mais próxima e estabilidade;
  - referências concorrentes, cruzamento com prolongamento de outra ponta, histerese, histerese limitada e desempate determinístico;
  - fechamento de retângulo, quadrado, U invertido, cadeia rotacionada e cadeia oblíqua: prévia sem mutação, confirmação sem conexão, ID novo, fechamento no nó A, cantos ortogonais, UWR1, Undo e Redo;
  - cadeia sem ângulo reto em B, fechamento com Bézier, alça cruzando guia a 45°, arraste com pivô (prévia, confirmação, ID preservado, ortogonalidade, UWR1, Undo e Redo).
- **Compilação.**
  - Domínio e aplicação em `net10.0` e `netstandard2.1`.
  - Cliente compilado fora da Unity (`netstandard2.1`/C# 9, módulos UnityEngine 2021.3), sem erros nem avisos.
  - **Não executada** na Unity 6000.7.0f1 (Linux, sem editor).
- **Validação visual.** **Não executada**, sem aprovação do dono. Pendente em Play:
  - quadra em U fechando pelo canto;
  - retângulo, quadrado e U invertido;
  - cadeia rotacionada;
  - arraste da ponta superior até o canto;
  - fechamento com curva;
  - referências concorrentes sem alternância;
  - legibilidade do esquadro e da pílula com a câmera girada;
  - guias desligadas.
- **Limitações.**
  - Só pontas livres em nível projetam eixos.
  - As linhas de construção partem da âncora do traçado ou do pivô do arraste; não há cruzamento entre projeções de duas pontas e guias de uma terceira via.
  - A tolerância continua a da Etapa C (14 px, máximo de 10 m).
  - Sem índice espacial.
  - Paralelas por deslocamento pendentes de decisão.

**Propostas de evolução, sem alteração do roadmap.** Primeiro conferir os aparos de perfis mistos e a continuidade de bordas. Em seguida, distinguir faixa, passeio, trecho e nó sob o cursor. Ao transformar perfil, dividir ou fundir, preservar o eixo, as identidades compatíveis e as conexões, com prévia, cancelamento e reversão por operação. Alças independentes exigem avaliar a representação quadrática e a compatibilidade UWR1. Investigar tangência, alinhamento múltiplo e geração de paralelas por deslocamento antes de rotatórias e ramificações. Medir consultas e alocações antes de escolher índice espacial. Separar avisos de bloqueios e distinguir sobreposição, descontinuidade, conflito de conexão, incompatibilidade de perfil, interrupção de acesso e circulação conforme os respectivos sistemas produzirem evidências.

**Identidade visual permanente.** Preservar a linguagem dos controles da base original. Ver [guia de interação](especificacoes/interface-e-hud.md). A aprovação da linguagem não equivale ao aceite visual desta implementação.

**HUD do laboratório.** A barra Infrastructure, Operations, Analytics e Governance e o dock Roads estão no cliente. O catálogo lê as famílias USA. Apenas vias permitem desenho. As demais categorias e modos são reservados. Integração visual e mudança de idioma aguardam conferência manual em Play.

**Próximas evidências.** Conferir terreno inteiro, órbita, guias, zoom e manutenção da medida numa curva. Verificar 350 m em quatro partes de 87,5 m, desfazer em um passo e confirmar ausência de quina. Validar os [casos quantitativos](../Tools/Urbanworks.Model.Checks/Program.cs). Em Play, conectar duas vias, mover a ponta compartilhada, cancelar, confirmar, desfazer, refazer e reabrir. Nenhuma dessas verificações foi executada nesta rodada. Para o alinhamento relacional: compilar na Unity 6000.7.0f1 em cópia isolada e conferir em Play os doze cenários listados na etapa correspondente, incluindo frente a frente, lado a lado, alça Bézier, referências concorrentes sem alternância, câmera girada, guias desligadas e saída da ferramenta. Para a inteligência geométrica avançada (Etapa C.1): compilar na Unity 6000.7.0f1 e conferir em Play os cenários listados na etapa, começando pela quadra em U.

## Etapa D — Spatial Interaction System & Visual Experience

### Auditoria e projeto de interação · 13/12/2026

Base auditada em `134440c` após sincronização por avanço direto. As evidências anteriores pertencem às versões indicadas nas etapas C e C.1.

| Área | Estado antes da D | Evidência e consequência |
|---|---|---|
| Retas, curvas, nós, junções, alça e histórico | Implementados, com checks e evidência visual parcial | `Alignment`, `Sketchbook`, `RoadReshape` e `SegmentTopology` cobrem desenho, projeção, edição, inversão, divisão e fusão. A quadrática tem uma alça. Duas tangentes independentes exigiriam decisão de representação. |
| Fechamento e extensões | Implementados sem validação visual da C.1 | `EndAlignment` testa U, quadrado, retângulo e cadeia oblíqua. Não há reconhecimento semântico de quadra. As referências livres usam tangentes nas extremidades. |
| Projeções, alinhamento múltiplo e prioridades | Duplicados no cliente, precisam de consolidação | `Pointer` pode aceitar uma interseção deslizante antes da disputa em `Guide`. `GuideCurveControl` repete a classificação e pode favorecer o primeiro conjunto. Histerese limitada a relações entre pontas. |
| Paralelismo e tangência | Parciais | A direção local vem de `TangentAt`. Projetar perto do cursor não garante tangência na extremidade fixa da curva editada. O rótulo da guia não pode prometer continuidade sem conferir a direção. |
| Seleção, hover e manipulação | Seleção individual entre junções validada pelo dono. Múltipla ausente | `NetworkPick` e `SelectionPanel` preservam o quadro de calçada a calçada. O arraste de alça pode indicar “conectar” embora só mova o controle. |
| Prévia, recusa e cancelamento | Implementados com validação parcial | `SpatialDiagnostic`, proposta por revisão, histórico e revisão de arraste já existem. Não inferir circulação. Evitar rótulos concorrentes no mesmo alvo. |
| HUD, guias e dimensões | Cotas aprovadas anteriormente. Legibilidade em densidade parcial | Manter barra inferior, painel contextual e pílulas. A classificação padrão de interseções como perpendicular é enganosa. A área reservada do cartão é excessiva durante o arraste. |
| Custo | Necessita de melhoria | Varreduras repetidas por evento para eixos, pontas e guias. Evitar buscas e listas idênticas com o ponteiro parado. |

**Integração escolhida.** Uma consulta transitória em Application recebe gesto, âncoras, exclusões e tolerância da vista. Reutiliza `AlignmentGuides`, `EndAlignment` e o domínio em vez de criar seis serviços. O cliente traduz o resultado em símbolos, texto e posição para a mesma prévia que será confirmada. Prioridade de nó, eixo, cruzamento de referências e guia simples, nessa ordem. Na disputa de cruzamentos, preservar o canto fixo da C.1 e desempatar de forma estável. Ímã desligado devolve o ponto livre. Alterar gesto, rede ou ferramenta invalida a retenção. Nenhuma referência provisória vai para o save.

**Fluxo.** Repouso → realce → seleção ou desenho encadeado. Clique de desenho confirma somente proposta válida. Arraste de nó ou controle → prévia → revisão → confirmar ou descartar. Durante a revisão, câmera disponível e desenho bloqueado. Conservar painel por contexto e mostrar apenas a relação vencedora e as medidas úteis. A etapa não altera ADR, formato de save ou a ordem dos marcos.

### Entrega D · fundação integrada, validação visual parcial

**Implementado.** `SpatialInteraction` arbitra o início, a reta, o controle e o fim da Bézier quadrática, o movimento de nó e a edição de alça. `SpatialQuery` informa o contexto e `SpatialResult` devolve a posição e a referência vencedora. A vista mede a distância em pixels. A geometria continua em double. `SpatialWindow` limita candidatos com uma janela conservadora por revisão e posição, sem filtrar a validação de propostas. A vista reutiliza o resultado enquanto consulta, câmera, área de desenho e revisão permanecem iguais. A atualização da janela ainda percorre a rede. Não há medição de escala nesta entrega.

- Em um eixo, a ferramenta distingue ponto médio por distância percorrida, passagem e, para reta sobre reta, projeções a 45° e 90°. Um controle alinhado a um nó recebe o rótulo de referência. Apenas uma proposta aceita determina conectividade.
- O canto fixo concorre com cruzamentos móveis antes de desenhar a guia. Interseções coincidentes favorecem referências fixas. A retenção angular entra até 3° e sai acima de 4°, também sujeita ao limite em pixels. São tolerâncias de interação. As direções incluem os sentidos opostos das diagonais.
- A projeção numérica na curva usa o parâmetro local e a tangente deriva da Bézier. Uma ponta livre pode fornecer a direção de chegada à próxima alça. Ao remodelar entre junções de dois braços, as tangentes vizinhas podem determinar em conjunto a posição do controle. Isso permite continuidade de direção quando compatível, sem garantir igualdade de curvatura.
- `RoadPointer`, `SurveyOverlay`, `CurveHandle` e `EndpointInteraction` compartilham a consulta. O cartão cede espaço ao arraste, as guias de um cruzamento usam duas cores e cotas sem espaço livre são omitidas. A revisão identifica a operação e bloqueia a seleção pela câmera. Soltar um nó sobre o HUD ou sem proposta válida descarta o gesto. O histórico, os IDs e o UWR1 continuam sob os contratos existentes.

**Testado automaticamente.** `dotnet run --project Tools/Urbanworks.Model.Checks -p:EnableSourceLink=false` passou com a suíte anterior e `SpatialChecks`. Casos integrados incluem U e fechamento no nó inicial, retenção e liberação, ímã desligado, eixo e ponto médio, projeção fora do meio da curva, duas curvas tangentes, edição por duas tangentes, propostas descartáveis, confirmação, desfazer/refazer e atualização da janela. Builds do modelo (net10.0 e netstandard2.1), checks e verificação C# com as referências da Unity passaram sem erros ou avisos. A suíte de modelo não injeta eventos de mouse.

**Validado visualmente em parte.** Unity 6000.7.0f1, Windows, Direct3D 11, cópia temporária instrumentada com catálogo USA e shader incluído explicitamente. O player compilou. A janela oculta devolveu quadros pretos. Uma câmera com RenderTexture e consulta explícita em 1280 × 800 permitiu inspecionar a malha translúcida do terceiro lado do U em planta (cursor −59, 39 → canto −60, 40) e a direção inicial da alça em perspectiva (cursor 35, −19 → Z −20). O ensaio desenhou apenas a faixa de prévia, sem IMGUI ou recorte final da junção. Não constitui validação ponta a ponta em Play.

**Pendente em Unity.** Repetir os dois cenários com mouse real, aproximar e afastar em perspectiva, conferir rótulos PT/EN e halos em quadras densas, soltar nó e alça sobre HUD e em posição inválida, cancelar e confirmar com câmera em movimento e conferir o histórico. Avaliar estabilidade em redes grandes. Seleção múltipla, reconhecimento semântico de formas, sugestões de curvatura contínua e edição altimétrica permanecem fora desta entrega.

## Etapa E

### Edição viária, refinamento geométrico e travessias · 13/12/2026

**Base auditada em `5b5621d`.** A etapa D já resolvia as referências de desenho, a edição de um nó ou alça e a retenção de guias. A seleção era individual. Os recortes e as bocas já pertenciam a `JunctionLayout` e `JunctionPatch`. A malha mantinha a pintura longitudinal contínua e faltavam tanto a travessia quanto sua associação com o nó. O cache identificava via e recortes, insuficientes quando muda a quantidade de braços.

**Curvas.** A alça de uma Bézier quadrática tem dois graus de liberdade. No encaixe de edição, uma tangente unitária u fixa a direção de saída. A distância d até o controle pode igualar a curvatura assinada k da vizinha se d² = cross(u, fim − início)/(2k) for positiva e finita. A extremidade final usa o sentido inverso. A sugestão só vale perto do cursor, abaixo de nó, eixo e interseção de guias. Sem vizinha tangente ativa, a mediatriz pode sugerir uma alça simétrica. O ímã pode ser desligado. A validação existente ainda recusa degenerações.

Na edição válida de uma junção com dois braços, G0 indica somente posição comum, G1 acrescenta direção tangente comum e G2 acrescenta curvatura assinada coincidente, com tolerâncias numéricas de 1e−6 na diferença de direções e 1e−8 m⁻¹ na curvatura. O raio indicado é o mínimo do trecho. Não há promessa de G2 nas duas pontas nem conversão automática para outro tipo de curva.

**Manipulação.** Seleção aditiva por clique e caixa em tela. A caixa considera os eixos amostrados integralmente contidos e as pontas internas das demais vias. O grupo usa IDs de eixos e nós. `MoveGroup` une as pontas, aplica a translação uma vez a cada nó e preserva o controle relativo quando ambas se movem. A vizinha com uma ponta fixa segue a regra de movimento individual. Contato novo, invasão ou recorte inviável rejeita a operação inteira. A translação é livre, sem rotação, escala ou encaixe automático do conjunto. O cartão individual permite revisar a troca pelo perfil ativo e a remoção do eixo por ID. Uma confirmação gera uma entrada de histórico.

### Crosswalk System · geometria derivada

1. **Elegibilidade.** [Crosswalk](../Assets/Urbanworks/Domain/Crosswalk.cs) avalia cada braço de nós com pelo menos três saídas após o cálculo dos recortes. Exige passeio nas duas bordas, ausência de barreira, espaço longitudinal entre recortes e pelo menos duas listras em cada trecho pintável. Não classifica a junção pela forma.
2. **Associação.** O layout indexa por ID de via e extremidade. A travessia informa nó, via, intervalo longitudinal, tangente, pontos de chegada e intervalos laterais. Se os dois lados disputam espaço insuficiente, ambos ficam sem pintura. O estado distingue falta de espaço, passeio, largura ou presença de barreira. Uma via válida pode ter um braço sem travessia.
3. **Parâmetros.** `CrosswalkProfile` é injetável na sessão e na reabertura. Valores de laboratório em metros — profundidade 3, afastamento 0,65 após a boca, listra e intervalo 0,45 cada, margem mínima 0,25 e reserva longitudinal 1. São escolhas de apresentação ajustáveis, sem valor normativo. UWR1 permanece inalterado. Reabrir com outro perfil pode alterar a pintura.
4. **Superfície.** A normal à tangente local define a travessia. As seções inicial, central e final integram a discretização compartilhada com a envoltória física. [StripBuffers](../Assets/Urbanworks/Client/StripBuffers.cs) particiona a superfície, interrompe a pintura longitudinal e centraliza as listras inteiras de cada pista. Passeio, faixa verde e canteiro recebem superfícies niveladas na passagem. As aproximações têm bordas de meio-fio no plano. Onde o passeio termina, o contorno da esquina e o meio-fio convergem para a mesma ponta. Não há rampa tridimensional, piso tátil ou validação normativa de acessibilidade.
5. **Atualização.** Uma proposta usa seu próprio layout. [ProposalSurface](../Assets/Urbanworks/Client/ProposalSurface.cs) substitui temporariamente as malhas afetadas e recompõe os acessos vizinhos. Cancelar revela a rede original. Confirmar, desfazer e refazer atualizam o cache considerando também as travessias de ambas as pontas. O formato do save guarda a via. As faixas são reconstruídas e não consomem IDs. Não se infere movimento, preferência de tráfego ou circulação de pedestres.

### Evidência e limites da Etapa E

**Implementado e testado no modelo.** [StageEChecks](../Tools/Urbanworks.Model.Checks/StageEChecks.cs) usa os perfis USA e os cenários de junções. Inclui T, X, Y, cinco braços, oblíquo, larguras diferentes, curva e remodelagem, troca de perfil, remoção e reconstrução, movimento de nó, duas travessias no mesmo eixo, acesso curto ou sem passeio, orientação das seções, simetria do espaçamento, reabertura, descarte, grupo e histórico. G0, G1 e G2 são verificados separadamente.

**Compilado.** Modelo em netstandard2.1 e net10.0, checks e compilação externa do cliente com referências Unity sem erros ou avisos. Passou `dotnet run --project Tools/Urbanworks.Model.Checks -p:EnableSourceLink=false`. Build Windows com Unity 6000.7.0f1 em cópia instrumentada temporária, shader incluído explicitamente para a captura.

**Inspeção visual de malhas.** Imagens do player em RenderTexture, 1000 × 720, sem HUD. As marcas acompanham o recorte na edição e os dois lados do canteiro permanecem separados. A inspeção inicial revelou resquícios de pintura longitudinal entre a faixa e a esquina. O acesso curto foi corrigido e o conjunto recapturado.

| Cenário | Evidências |
|---|---|
| T e edição | [Inicial](evidencias/etapa-e/t-avenida.png) · [Nó deslocado](evidencias/etapa-e/t-apos-mover.png) · [Outro T com perfil substituído](evidencias/etapa-e/t-perfil-alterado.png) |
| Encontros | [X oblíquo](evidencias/etapa-e/x-obliquo.png) · [Perspectiva](evidencias/etapa-e/x-perspectiva.png) · [Y](evidencias/etapa-e/y-assimetrico.png) · [Cinco braços](evidencias/etapa-e/cinco-bracos.png) |
| Passeios | [Curva com ciclovia](evidencias/etapa-e/curva-ciclovia.png) · [Transição para viela sem passeio](evidencias/etapa-e/viela.png) |
| Construção | [Prévia](evidencias/etapa-e/x-previa.png) · [X confirmado equivalente](evidencias/etapa-e/x-confirmado.png) |
| Movimento de grupo | [Cruzamento](evidencias/etapa-e/grupo-cruzamento.png) · [Paralelas](evidencias/etapa-e/grupo-paralelas.png) |

**Interação simulada.** O ensaio temporário enviou eventos ao manipulador de grupo para alternar duas vias por clique, selecionar em caixa, descartar ao soltar com bloqueio da interface e entrar em revisão com duas vias. Não exerceu a captura real de eventos pelo IMGUI.

**Pendente.** Validar com mouse e touchpad em Play a disputa entre HUD e mapa, a leitura dos rótulos e o ciclo de revisão em cenas densas. Medir custo em redes grandes. A seleção por caixa percorre a rede ao soltar e a validação de grupo ainda compara cada via afetada às demais. Não houve aceite de marco, simulação de pedestres ou edição manual de listras.

## Pós-E · A — Alinhamento angular Bézier

Implementado em SpatialInteraction e SurveyOverlay. A criação herda a direção de partida, o fim usa a direção início–controle, e a edição usa as tangentes locais nas duas pontas, preferindo a continuação vizinha quando disponível. A direção da segunda ponta aponta para o controle. As guias de 45°, 90°, 135° e sentidos opostos usam retenção de 4°/22 px para entrar e 5°/28 px para sair. Um alinhamento de 180° não autoriza uma Bézier degenerada. Nó, eixo, interseções e referências simples continuam antes das sugestões angulares.

SpatialChecks cobre quadrantes, as duas alças virtuais da mesma Bézier quadrática, retenção, liberação, ímã desligado e prioridades. Suíte do modelo e compilação externa com referências Unity passaram. Pendente em Play — começar numa rua oblíqua, marcar a alça perto de 45°, finalizar perto de 90°, selecionar a curva e arrastar a alça nos dois sentidos com e sem ímã. Conferir o T e o desfazer.

## Pós-E · B — Rotatórias paramétricas

O centro é o nó da junção. O domínio conserva o raio de referência no meio da pista e deriva os limites a meia largura para cada lado. A largura é o número de faixas vezes a largura de cada uma. A ilha ocupa o disco interno. A malha subdivide os arcos e liga as bordas por concordâncias tangentes. Cada acesso conserva o perfil até a boca. A validação recusa inversões, áreas inconsistentes, sobreposição e espaço insuficiente.

[EditRing](../Assets/Urbanworks/Application/RoundaboutEdit.cs) usa a mesma transação das vias. Ao conectar pontas livres, as vias passam a compartilhar o nó central, preservando os IDs viários. Desfazer restaura as pontas. Arrastar um acesso altera a tangente da Bézier quadrática, o que pode mudar a curva até a outra extremidade. As guias sugerem múltiplos de 45° em relação ao eixo global ou aos demais braços. O limite inicial de três vias foi removido na revisão abaixo. Para remover o anel mantendo as vias, use **Restaurar junção** e confirme.

**Compatibilidade.** Redes sem rotatórias continuam em UWR1. UWR2 acrescenta a tabela de nós com raio, contagem e largura de faixa, coberta pelo SHA-256. O leitor atual aceita os dois formatos. Leitores antigos só abrem UWR1. A orientação resulta dos eixos já persistidos. O histórico de edição continua restrito à sessão.

**Escopo.** Plano de referência com greide zero, sem barreira central. Uma a oito faixas são admitidas pela ferramenta, sujeitas à geometria. Não há simulação de circulação no anel. O teste em rede de grande porte permanece pendente.

**Verificação.** [CircleChecks](../Tools/Urbanworks.Model.Checks/CircleChecks.cs) e suíte completa do modelo passaram, incluindo área, raios, larguras, interferência com rua vizinha, acessos, movimento, cancelamento, histórico e reabertura. Compilação externa com referências Unity sem erros ou avisos. Player Windows isolado com cinco cenários e eventos sintéticos de centro e raio, arraste com guia no X e cancelamento da prévia. Os gestos foram injetados sem o painel. A validação manual no Play permanece pendente.

Capturas de superfície do Player sem HUD — [avenida](evidencias/rotatorias/avenida.png), [quatro acessos](evidencias/rotatorias/quatro-acessos.png), [oito acessos](evidencias/rotatorias/oito-acessos.png), [curva em perspectiva](evidencias/rotatorias/curva.png) e [prévia](evidencias/rotatorias/previa.png).

### Revisão do fluxo de rotatórias e do dock

O anel pode existir com zero acessos. O centro pertence à configuração da rotatória enquanto o ID não tiver pontas ligadas. A primeira via usa o mesmo ID. A geometria de ligação utiliza a posição escolhida na borda externa, prolonga a Bézier até o centro topológico e recorta a superfície pela concordância da junção. A implantação sobre um eixo reutiliza a divisão de via em uma transação. Novos acessos podem ser acrescentados após confirmar essa divisão.

O leitor aceita UWR1, UWR2 e UWR3. Sem rotatórias a gravação usa UWR1. Com todas ligadas, usa UWR2. Se houver anel isolado, UWR3 inclui X e Z por rotatória e mantém a soma SHA-256. Leitores anteriores não abrem UWR3.

**Validação no Unity 6000.7.0f1 em Play**, em cópia temporária, com cliques na aba Game. O dock abriu ao ativar Infrastructure. Confirm ficou indisponível com raio insuficiente e criou um anel isolado de raio 27,7 m após fixação. Duas ruas locais de 12 m partiram da borda em direções diferentes. Undo e Redo retiraram e restauraram o segundo acesso. Uma segunda rotatória de 17,9 m foi confirmada sobre a primeira rua com dois acessos. Multi-select ficou ativo e fechar Infrastructure ocultou o dock. O aviso de comprimento zero logo após o clique e a indicação da divisão foram ajustados depois desta execução.

### HUD contextual, catálogo e arcos independentes

A categoria ativa controla o dock. Desativar ou trocar de categoria limpa rascunhos e seleções, mantendo perfil e preferências de desenho. Infraestrutura contém as ferramentas de edição. Governo e Operações exibem funções planejadas e Análises lê as contagens da rede. O catálogo gera miniaturas isométricas em memória com as bandas ordenadas do perfil. As larguras relativas são do perfil e a escala de enquadramento varia entre miniaturas.

**Histórico da versão UWR4, substituída abaixo.** O centro da rotatória fica sem malha. Cada anel tem oito setores de 45° identificados pelo ID do centro e índice angular fixo. Os acessos continuam em posições livres. O recorte das faces usa o limite angular do setor, independentemente da subdivisão de desenho. A seleção usa NetworkPick e Multi-select. Uma remoção em grupo percorre a mesma validação transacional das vias. A abertura não recebe encaixe de novos acessos. Uma boca existente permanece até o limite externo mesmo se o arco adjacente for retirado. Para apagar o último arco é preciso remover os acessos primeiro. A referência comum de centro não define conectividade de tráfego entre arcos separados.

Arquivos com cortes usam UWR4, que acrescenta um byte por anel à tabela com centros explícitos. Sem cortes, a escolha entre UWR1, UWR2 e UWR3 permanece. Leitores anteriores não conhecem UWR4. CircleChecks cobre o centro livre, identidade do vizinho, corte no acesso, duas aberturas opostas, conexão posterior, histórico e reabertura.

**Verificação automatizada no Unity Player** em cópia temporária com estados e ponteiro simulados. Capturas de [arteriais](evidencias/hud-arcos/arteriais.png), [detalhes](evidencias/hud-arcos/detalhes.png), [seleção](evidencias/hud-arcos/selecao.png), [multisseleção](evidencias/hud-arcos/multisselecao.png) e [governo após cortes](evidencias/hud-arcos/governo.png). A interação manual desta revisão ainda precisa ser verificada em Play.

### Perímetro editável e guias de acesso · UWR5

A rotatória nasce com oito nós e oito arcos circulares de 45°. O `RingGraph` mantém os ângulos dos nós, os extremos de cada arco em sentido crescente no plano XZ e os vínculos entre via e nó. Centro, raio e largura pertencem à circunferência comum. O gizmo indica o contato na borda externa. A divisão preserva o ID do trecho inicial. Um acesso sobre um nó existente reutiliza seu ID dentro de 0,000001 m de distância angular medida na borda. O contador de IDs permanece avançado após desfazer.

Os eixos físicos continuam até o centro para recorte. Para consultar conectividade, usar `TopologicalEndpoint` e `Neighbors`. O grau do centro contabiliza braços para a ferramenta geométrica. As aberturas separam componentes e um corte que abandone um acesso é recusado. O último arco livre pode ser removido. A edição da curva de um acesso pode mudar seu contato, mantendo a subdivisão anterior. Não há simulação de circulação nesta entrega.

Com rotatórias, a gravação usa UWR5 e inclui nós, arcos e acessos. Sem anéis permanece UWR1. A abertura de UWR2 a UWR4 migra em memória. Um acesso legado em lacuna conserva seu contato isolado. Salvar em UWR5 exige leitor atualizado para reabrir.

A consulta de `SpatialInteraction` usa a janela espacial, nós existentes, projeção na borda, referências dos acessos e guias de construção. O raio no contato orienta a saída e a perpendicular indica a tangente. Os ângulos de aproximação e liberação são 4° e 5°, com limite adicional em pixels. A seleção individual e por caixa usa IDs. A remoção em grupo se aplica aos arcos selecionados.

**Verificação.** `CircleChecks` cobre divisões, cortes, isolamento, histórico, migração, ID duplicado, mudança de perfil entre acessos, Bézier e estrela em 0°, 45°, 90°, 180°, 225° e 270°, ampliada para oito acessos. Em cópia temporária, o Unity Player automatizado registrou seleção de arco e nó, seis acessos e doze arcos depois de dois cortes e Undo/Redo. A filtragem final da janela foi verificada pela suíte e compilação. Validação manual pendente.

**Centerline e gizmos · 13/12/2026.** A posição topológica dos nós passou a usar o raio do eixo central (`Radius`) em seleção, consulta, snapping, caixa de seleção, persistência e edição. O contato físico dos acessos continua usando `Outer`, preservando a concordância de boca. A prévia da ferramenta mostra apenas os nós principais no eixo central; fora dela, o hover destaca somente o arco atingido, sem polígonos de nós permanentes. `CircleChecks` passou com a posição de nó na centerline e a referência externa separada. A suíte completa do modelo e a compilação batch da Unity 6000.7.0f1 passaram. A inspeção manual em Play permanece pendente.

**Preview do nó e primeiro acesso · 13/12/2026.** O hover fora da ferramenta passou a mostrar o nó do perímetro na centerline quando o cursor coincide com ele. O `RoadFootprint` deixou de comparar o próprio acesso com a superfície da rotatória: a boca já é parte da superfície gerada, e a comparação antiga podia produzir um falso conflito no primeiro acesso. `CircleChecks` cobre o primeiro acesso de uma rua de 12 m a um anel de raio 20 m, além das recusas reais de sobreposição. A suíte completa do modelo passou. A compilação da Unity e a inspeção manual em Play permanecem pendentes.

**Alinhamento longo a partir da rotatória · 13/12/2026.** `SpatialInteraction` passou a reconhecer nó de perímetro na centerline, não só o contato externo. `DrawingDirection` conserva a direção radial do nó quando a rua começa nele. `CircleChecks` cobre encaixe do nó, direção radial e guias de 45°/90° a 170 m, mantendo a posição longa exata. **Aprovado pelo dono em testes manuais em Play**, incluindo alongamento em uma vez só. A suíte completa do modelo e a compilação da Unity passaram.

**Catálogo de perfis nas rotatórias · 13/12/2026.** O catálogo USA passa a ser reutilizado pela ferramenta Roundabout. A seleção cria uma seção circular coerente: faixas de tráfego, ônibus, conversão e bicicleta entram na circulação; calçadas, estacionamento, canteiros e barreiras não se tornam faixas conflitantes. O perfil fica identificado no domínio e persiste em UWR6. UWR1–UWR5 continuam lendo; UWR5 recebe perfil legado determinístico. Alterar o perfil de uma rotatória existente usa a mesma prévia transacional e mantém o raio. `CircleChecks` cobre adaptação local/avenida, persistência UWR6 e troca após construção. Suíte completa do modelo e compilação da Unity passaram. Validação manual em Play permanece pendente.

**Fluxo híbrido, Dock e acabamento · 13/12/2026.** A criação de vias e rotatórias passou a confirmar no clique esquerdo; clique direito ou Esc encerra a prévia atual sem sair da ferramenta. A dica de primeiro uso aparece por três segundos e some após a primeira construção. `Ctrl+Z`, `Ctrl+Y`, `Delete`, `Esc`, `Enter` e teclas 1/2/3 cobrem Undo, Redo, demolição, cancelamento, confirmação e modos de traçado. A seleção mostra a pílula compacta de Bulldoze/Undo ao lado do alvo. O Dock ficou em ícones puros, com perfil ativo, miniaturas recentes, Reta/Curva/Rotatória, Guias/Snap e histórico. A rotatória usa o perfil ativo, controle compacto de raio e meios-fios físicos; perfis com calçada recebem calçada externa e meio-fio interno, perfis sem calçada recebem meio-fios nos dois lados. `CircleChecks` cobre perfil sem calçada, meio-fio, calçada e centro aberto. Suíte completa do modelo e compilação da Unity passaram. Validação manual em Play permanece pendente.

**Restauração do Dock em duas camadas · 13/12/2026.** O Dock inferior voltou a mostrar Roads, Zoning/Lots, Transit, Utilities e Parks/Nature, com os futuros estados em breve e os controles de Multi-select, Undo e Redo. A barra contextual superior aparece ao selecionar Roads e mantém `[ + ]`, perfis recentes, Reta, Curva, Rotatória, Guias e Snap. O `[ + ]` agora abre a gaveta de perfis acima da barra contextual independentemente do modo de desenho ativo; escolher um perfil fecha a gaveta e o hover mantém o `RoadHoverPopup`. O Topbar preserva a marca URBANWORKS fixa à esquerda e a expansão horizontal interna dos quatro modos. Suíte completa do modelo e compilação batch da Unity passaram. Validação manual em Play permanece pendente.

**Espaçamento mínimo de junções · 13/12/2026.** A regra de encontro passou a aceitar um trecho de 17 m entre duas junções perpendiculares de rua local, mantendo a recusa de trechos realmente insuficientes. A reserva de canto ficou em 2,5 m e a validação só recusa quando os recortes ultrapassam o comprimento, não quando apenas se encontram no limite. `JunctionChecks` cobre o caso de 17 m e a suíte completa do modelo passou. Compilação da Unity passou. Validação manual em Play permanece pendente.

**Preview de interseção das guias · 13/12/2026.** A prévia de uma interseção de guias passou a desenhar cada linha desde sua origem até além do ponto de encontro, em vez de limitar o traço ao entorno de 18 m. Isso preserva o alinhamento visual ao alongar a rua e evita que uma guia desapareça quando o cursor fica longe da referência. `SpatialChecks` cobre a interseção longa e a suíte completa do modelo passou. Compilação da Unity passou. Validação manual em Play permanece pendente.

**Retenção da guia diagonal · 13/12/2026.** A sugestão diagonal de 45°/135° passou a sobreviver ao aproximar o cursor de uma referência relacional. `SpatialInteraction` mantém a guia anterior quando o novo cursor permanece dentro da tolerância angular de 5°, evitando que `AlignEnd` substitua a diagonal por uma relação genérica e altere o ângulo. `SpatialChecks` cobre a transição da guia diagonal para o alinhamento próximo. Suíte completa do modelo e compilação da Unity passaram. Validação manual em Play permanece pendente.

**Guia mundial de 45° ao alongar · 13/12/2026.** A criação a partir de uma ponta existente passou a manter as guias mundiais de 45°/90° mesmo quando há uma direção de chegada oposta. `SpatialInteraction` dá prioridade ao eixo mundial quando a posição do cursor coincide com ele, evitando que a guia de 135° da chegada ocupe a sugestão de 45° do triângulo. `SpatialChecks` cobre chegada oposta e guia mundial de 45°. Suíte completa do modelo e compilação da Unity passaram. Validação manual em Play permanece pendente.

**Play.** Criar um anel de raio 42 m. Clicar em um arco, dividir e selecionar o novo nó. Desfazer a divisão. Com alinhamento ativo, desenhar as seis saídas e conferir as cotas ao aproximar e afastar o cursor. Alternar reta e Bézier. Remover dois arcos livres por seleção múltipla, testar uma abertura e conferir Undo/Redo e reabertura.

## Pós-E · HUD de infraestrutura e entrada

**Implementado no laboratório.** O [HUD](../Assets/Urbanworks/Client/UI/UrbanworksHudController.cs) usa UI Toolkit, com dock contextual, catálogo de perfis e rotatória junto de reta e curva. O [gerador de miniaturas](../Tools/generate-hud-profiles.mjs) lê o catálogo USA. O [Input System](../Assets/Urbanworks/Client/WorldInput.cs) recebe mouse e teclado. O desenho de cotas e gizmos permanece em OnGUI. Para trocar o backend de entrada, reabra o editor se estava com o projeto aberto.

**Evidência em 13/12/2026.** Na cópia isolada da Unity 6000.7.0f1 em Play, eventos de interface abriram Infrastructure e o catálogo, escolheram a avenida de 27,2 m e ativaram a rotatória. Um mouse virtual com entrada direcionada à Game View sem foco criou um anel no terreno e selecionou um arco. A pílula apareceu, o histórico ficou disponível e o ensaio terminou sem erros. A suíte do modelo passou, incluindo conexão da avenida nos dois sentidos, persistência do vínculo, guia interna e desfazer/refazer. Faltam avaliação visual pelo jogador e teste com touchpad físico. A remoção individual atua em vias e arcos. Selecionar um nó não autoriza demolir os braços incidentes.

## U04.1 · Composição transversal (13/12/2026)

A [seção viária](../Assets/Urbanworks/Domain/RoadSection.cs) percorre o perfil em metros desde a borda esquerda. Desenho, seleção, travessias e bocas de junção usam os mesmos intervalos. A leitura invertida preserva o índice original. O cliente reserva a borda visual de 15 cm dentro do passeio e restringe a pintura a pares de elementos pavimentados. O formato persistido permanece igual.

**Evidência.** A suíte do modelo verificou os 17 perfis USA em reta e em duas curvas, incluindo a seleção de cada elemento em três posições. Em Play isolado, uma rua local cruzou uma avenida dividida curva e uma coletora com ciclovias, formando sete trechos. A captura em planta permitiu conferir as bandas, os refúgios e a interrupção das linhas nas travessias. O cenário foi montado por comandos do modelo. O ensaio com mouse virtual cobriu criação de rotatória e seleção de arco.

**Próximo incremento.** U04.2 trata da transição longitudinal entre perfis colineares diferentes, ainda recusada pela rede. U04.3 deve separar a sinalização parametrizável do desenho das bandas, incluindo linhas duplas, mistas, bordas e continuidade dos tracejados. A borda do passeio é visual, sem novo desnível físico. Ainda faltam o teste manual em perspectiva e a matriz completa de sinalização e junções. U05 e U06 mantêm o escopo registrado.


## U04.2 · Transição longitudinal entre perfis (13/12/2026)

**Comportamento.**
- **Onde:** no nó em linha com perfis diferentes, a rede deixa de recusar e gera uma [transição](../Assets/Urbanworks/Domain/ProfileTransition.cs) derivada.
- **Bandas:**
  - as seções são lidas no sentido do percurso;
  - bandas do mesmo tipo e fluxo são pareadas em ordem;
  - bandas sem par nascem ou somem a partir de largura zero entre as vizinhas.
- **Forma:**
  - interpolação smoothstep;
  - meia extensão de max(6 m; 3 × o maior deslocamento lateral das bordas). Os números são parâmetros do laboratório, sem pretensão normativa;
  - eixo amostrado por distância, com o greide preservado.
- **O que continua igual:** perfis compatíveis mantêm a continuidade direta, e o formato de save não mudou.

**Recusas, sem mutação.**
- "Sentidos incompatíveis para transição em linha" (`ProfileDiscontinuity`).
- "Espaço insuficiente para transição de perfil" (`JunctionSpacing`).
- "Transição inválida. Suavize a curva."
- "A transição invade outra superfície. Afaste as vias." A [verificação de colisão](../Assets/Urbanworks/Domain/RoadFootprint.cs) das rotatórias foi estendida às transições.

**Evidência automatizada.**
- Seis pares de perfis: local → avenida, avenida → local em sentido inverso, local → coletora com ciclovia em curva, arterial → avenida, mão única → mão única e arborizada → bulevar. Para cada par:
  - origem das bandas em cada face;
  - recortes simétricos;
  - área sem buracos;
  - seleção na transição;
  - reabertura UWR1;
  - Undo, que restaura geometria e vínculos sem devolver IDs, e Redo.
- Recusas por transição curta, mão única oposta e vizinho dentro do alargamento. Com o vizinho afastado, a mesma montagem é aceita.
- Troca de perfil de via existente: cria a transição e passa em prévia isolada, UWR1, Undo e Redo.
- Desempenho da prévia: mediana de 4,35–4,6 ms, contra 4,4–4,9 ms em b218f14. Sem regressão.

**Bloqueio do ensaio resolvido.** O Play em batch terminava com cinco trechos. No terceiro par, a rua local subia 32 m e terminava em Z = −16, com a borda em Z = −10 dentro da avenida do par central (borda em Z = −13,6). O motor recusou corretamente: `FootprintOverlap` entre as vias 6 e 4 em (113,0; −13,3). O caso virou teste negativo sem mutação. Só a cena positiva foi afastada (subida de 16 m).

**Evidência em Play.** Play em batch numa cópia isolada (Unity 6000.7.0f1, `-force-d3d11`), com cena montada por comandos: HUDTEST com seis trechos, zero erros e código de saída 0. A captura em planta mostra os três pares com as transições suaves. O canteiro e a ciclovia nascem de largura zero, as faixas verdes da arterial afunilam e as ciclovias da coletora terminam na rua local curva.

**Limitações.**
- A pintura é interrompida sobre a transição; a continuidade das linhas fica para U04.3.
- A interação manual pelo mouse, como criar a transição desenhando e trocar o perfil pelo cartão, aguarda teste do dono em Play.

**Roteiro para o dono testar em Play.**
1. Desenhe uma rua local reta e continue em linha com a Avenida: a transição deve alargar sem degrau.
2. Repita a partir da avenida, desenhando no sentido oposto.
3. Desenhe uma coletora com ciclovia, continue com a rua local em curva, e confira as ciclovias terminando sem bico.
4. Tente uma transição com menos de 23 m de via antes do nó: deve ser recusada com mensagem.
5. Desfaça e refaça cada passo e salve e reabra a rede.


## U04.3 · Sinalização horizontal: especificação (14/12/2026)

**Situação:** especificada, **sem implementação**. Nenhum código foi alterado.

**Documentos:**
- [especificação e plano](especificacoes/u04.3-sinalizacao-horizontal.md);
- [ADR 0007 (aceita com ressalva, 14/12/2026)](decisoes/0007-regras-regionais-e-jurisdicao.md);
- [matriz de referências](referencias/usa-referencias-viarias.md).

**Diagnóstico.** A regra de pintura está no cliente (`StripBuffers.SectionBoundary`), e o tracejado está fixo em 7 m no shader. A pintura termina no recorte de cada via, e as divisas das transições são calculadas e descartadas em `ProfileTransition`. Por isso há um vão de cerca de 2 × a meia extensão da transição, e a fase do tracejado reinicia em cada via.

**Divergências registradas:**
- larguras de 0,19 m e 0,28 m, acima da linha normal de 4 a 6 in do MUTCD;
- amarela simples entre sentidos opostos;
- a Unity não lê `pack.json` nem `states`;
- `CrosswalkProfile.Default` no domínio;
- a transição da U04.2 é `dev-default` e difere da Guidance de redução de faixa.

**Próximo passo.** U04.3a autorizada: dar continuidade às linhas nas transições e à fase do tracejado, preservando as regras atuais, sem regra normativa nova e sem alterar a U04.2. O default de linha central proposto foi recusado.

## U04.3a · Continuidade da sinalização nas transições (14/12/2026)

**Comportamento.**
- **Divisas da transição:** a transição expõe as divisas que antes descartava (`JunctionPatch.Strips`, `Rows`, `RoadA` e `RoadB` em [ProfileTransition](../Assets/Urbanworks/Domain/ProfileTransition.cs)). Faces, contorno e recortes da U04.2 continuam iguais.
- **Regra de pintura:** dentro da transição, cada metade usa a mesma regra das vias (`SectionBoundary`), com o perfil do seu lado. Uma linha só existe onde as duas bandas vizinhas existem naquele lado. Nenhuma regra nova foi introduzida.
- **Coordenada do tracejado:** [MarkingChains](../Assets/Urbanworks/Domain/MarkingChains.cs) dá uma coordenada longitudinal contínua. Ela atravessa nós em linha e transições, e para em junções, esquinas em L, rotatórias e pontas livres. A origem é a ponta de menor ID de nó, então o tracejado não reinicia em divisões e transições e não depende do sentido de desenho.
- **Cache:** o cliente refaz as malhas quando a fase da cadeia muda.

**Evidência automatizada.**
- Seis transições: local → avenida, avenida → local em sentido inverso, local → coletora com ciclofaixa em curva, arterial → avenida, mão única → mão única e arborizada → bulevar.
- Emenda máxima entre a divisa da transição e a da via: 3,6·10⁻¹⁵ m.
- Coordenada monótona e contínua no nó.
- Fase idêntica no mesmo ponto após divisão, Desfazer, Refazer e inversão do sentido.
- A cadeia para na esquina em L.
- A suíte completa passa, incluindo todos os testes da U04.2.
- Mediana da prévia de 6,5–6,8 ms contra 6,2–6,8 ms em `cdfb803`, na mesma condição da máquina. Sem regressão.

**Evidência em Play.** Play em batch numa cópia isolada: seis trechos, zero erros. As capturas aproximadas mostram:
- **Arterial → avenida:** linhas de faixa tracejadas contínuas pela transição, com ritmo constante.
- **Coletora → local em curva:** a linha amarela atravessa a transição e segue pela curva.
- **Local → avenida:** a amarela termina no início da transição, como antes, e as linhas da avenida começam no nó.

**Limitações (comportamento existente preservado, sem regra nova).**
- Linhas entre bandas separadas por uma banda que nasce, como a amarela quando o canteiro se abre, terminam no início da transição.
- Linhas que só existem de um lado começam ou terminam no nó, onde a banda nova tem metade da largura.
- A marcação normativa dessas situações fica para a U04.3c e a U04.3d, depois da conferência das fontes.
- Prévias continuam sem linhas.
- Interação manual pelo mouse: teste do dono pendente.

## U04.3b · Contexto e divisas no domínio (14/12/2026)

Trechos e transições usam `BoundaryContext` (removido no M3.5 e substituído por [BoundaryFacts](../Assets/Urbanworks/Domain/BoundaryFacts.cs)) para identificar as bandas vizinhas e a relação entre seus sentidos. A regra temporária `dev-default` resolve as mesmas marcações e larguras da U04.3a. O cliente traduz a marcação resolvida em cor e estilo de renderização.

A suíte .NET compilou sem avisos nem erros e conferiu 225 pares de bandas, incluindo sentidos ausentes, além das regressões de transições e do restante do modelo. A conferência visual em Unity permanece pendente. A U04.3c substitui a regra temporária pelos dados regionais após a conferência das referências oficiais.

## U04.3c · Sinalização longitudinal do pacote USA (14/12/2026)

O [catálogo USA](../packs/usa/markings.json) fornece as regras de divisa entre faixas de rolamento no mesmo sentido e a linha amarela dupla para o perfil bidirecional não dividido de quatro faixas. O pacote seleciona traços de 6 pol e o padrão branco de 10/30 pés, com referência às seções 3A.04, 3B.01 e 3B.06 do [MUTCD, 11ª edição, revisão 1](https://mutcd.fhwa.dot.gov/pdfs/11th_Editionr1/part3r1.pdf). O espaço de 6 pol entre os dois traços é uma escolha do pacote dentro da orientação da seção 3A.04. O carregador recusa valores inválidos, seletores duplicados e itens sem classificação.

A suíte do modelo passou, incluindo conversão para metros, alteração do padrão diretamente no JSON, dois traços independentes, ausência de linha central em perfis sem regra e rejeição de arquivo com classificação ausente. O alvo netstandard2.1 compilou sem avisos. O [lançador](../Testar-Urbanworks-Vias.bat) abre o cenário interativo de seis trechos com três transições e mantém a rede de demonstração na sessão de Play. Em uma cópia isolada, o comando do lançador entrou em Play e montou os seis trechos com código de saída 0.

A coordenada do tracejado continua baseada na estaca do eixo para preservar a fase nas emendas. A medição pelo comprimento de cada traço em curvas continua pendente nesta etapa, assim como a inspeção visual. Bordos, canteiros e supressão de faixas seguem na U04.3d. Máscaras regionais de travessias e junções seguem na U04.3e.

## U04.3d · Bordos internos junto ao canteiro (parcial, 14/12/2026)

O pacote USA declara a linha contínua amarela no bordo esquerdo de cada pista dividida junto ao canteiro. A regra usa o sentido da faixa. A linha fica no asfalto e acompanha a divisa ao longo do afunilamento existente, inclusive quando as duas bordas do canteiro coincidem na ponta. A forma e a superfície do canteiro seguem a transição geométrica U04.2.

Na suíte do modelo, os casos de avenida, inversão da seção e ponta com largura zero passaram. Os bordos externos, a sinalização de redução de faixas e a inspeção visual permanecem pendentes.

## HUD · Hub superior e catálogo de vias (14/12/2026)

As duas etapas foram aprovadas pelo dono após uso no projeto temporário e sincronizadas para a base. O hub reúne câmera, tempo e configurações, incluindo idioma e os comandos de salvar e abrir. O catálogo e os atalhos usam 17 miniaturas isométricas derivadas dos perfis USA. A gaveta mantém a animação de tamanho, a transição de abas, o hover e a resposta ao clique.

Na cópia isolada, a validação em Play registrou 49 verificações aprovadas e o teste de interação com ponteiro simulado passou. A base recebeu os arquivos aprovados e o pacote de testes. A validação registrada é a da cópia isolada.

## USA P0 · M1 · Primitivas de traço (14/12/2026)

O motor passou a representar a sinalização longitudinal por traços genéricos. Cada traço tem deslocamento, largura, padrão contínuo ou tracejado, token de cor opaco e lado governado. Os traços se agrupam com uma âncora, como descrito na [especificação do USA P0, §9.1](especificacoes/usa-p0-markings-implementation-spec.md#91-registro-do-m1-14122026). O Domain deixou de conhecer cores. O esquema 1 do `markings.json`, o UWR1 e a persistência não mudaram.

Toda a suíte do modelo passou, incluindo a paridade lateral com o modelo anterior. Na cópia isolada, as malhas de 102 peças, em cinco estágios de edição, ficaram idênticas byte a byte às da versão anterior. A remoção da decisão de aplicação do cliente segue no M2.

**Conclusão (14/12/2026).** O M1 foi revisado e concluído. Um grupo sintético misto, com traço contínuo e traço tracejado de larguras, deslocamentos e lados próprios, foi renderizado pelo caminho real do cliente com GPU, numa cópia isolada. Na malha e nos pixels, cada traço manteve padrão, fase e posição próprios, sem interferência entre eles. A ancoragem é geométrica e a conversão do contexto fica na Application. O acoplamento anterior de `BoundaryContext.MedianEdge` fica registrado para o M3. O diff ficou restrito aos sete arquivos de código do M1 e à documentação.

## USA P0 · M2 · Resolvedor de compatibilidade (14/12/2026)

A decisão de pintar uma divisa saiu do cliente. O novo contrato de resolução é neutro e fica no Domain: estados, identidade contextual da divisa e resultado com invariantes. O resolvedor de compatibilidade fica na Application e adapta o esquema 1 do `markings.json` sem alterá-lo. Ele só produz marcações desenhadas, com a referência da entrada, ou nenhum resultado, sem inventar funções. O caso do canteiro que nasce na transição também passou para o resolvedor. Detalhes e desvios estão na [especificação do USA P0, §9.2](especificacoes/usa-p0-markings-implementation-spec.md#92-registro-do-m2-14122026).

Toda a suíte do modelo passou. Isso inclui os invariantes do contrato, a igualdade com o esquema 1 em todas as divisas do catálogo e seis transições iguais ao oráculo do comportamento anterior. O alvo netstandard2.1 compilou sem avisos. Na cópia isolada, as malhas de 102 peças em cinco estágios ficaram idênticas byte a byte às da linha de base anterior ao M1. A renderização com GPU do grupo misto sintético se repetiu idêntica. UWR1, `roads.json` e `markings.json` não mudaram.

**Encerramento (14/12/2026).** O M2 foi revisado e encerrado. A revisão encontrou e corrigiu um defeito na identidade das transições: o nó era deduzido pela ponta comum às duas vias, o que é ambíguo quando duas vias compartilham as duas pontas. Agora ele é deduzido pela linha da transição no nó. O caso não foi reproduzido pelo motor, então a correção é preventiva. As quatro divergências foram aceitas como decisões do escopo do M2, com os riscos para o M3 e o M6 registrados na especificação. Depois da correção, a suíte do modelo, o alvo netstandard2.1 e a comparação de malhas foram repetidos com o mesmo resultado. O M3 e o M4 não foram iniciados.

## USA P0 · M3.1 · Fatos geométricos neutros (14/12/2026)

A arquitetura do M3 foi aprovada, com ressalvas registradas na [proposta do M3](especificacoes/usa-p0-markings-m3-architecture-proposal.md#133-aprovação-definitiva-e-ressalvas-do-contrato-14122026). Só o M3.1 foi autorizado. O Domain ganhou fatos neutros de cada divisa: tipo, fluxo e lado do fluxo de cada banda vizinha, relação de fluxo, borda externa, faixas por sentido, e fatos não representados sempre desconhecidos. Nada consome esses fatos ainda.

Toda a suíte do modelo passou. Os fatos reproduziram o `MedianEdge` legado em todas as divisas do catálogo e em 55 metades de transição, sem conhecer canteiro como conceito. O alvo netstandard2.1 compilou sem avisos. Na cópia isolada, a Unity compilou e as malhas continuaram idênticas byte a byte à linha de base anterior ao M1. O M3.2 aguarda revisão.

## USA P0 · M3.2 · Formato do pacote e carregador (14/12/2026)

O pacote USA declara o formato semântico de sinalização no próprio manifesto e depende de um vocabulário comum de funções em `packs/common/`. O carregador valida o pacote inteiro antes de aceitá-lo: dependências, chaves, referências, fontes oficiais, cores, unidades, predicados, não aplicação só com fonte verificada, configuração da arterial sempre não verificada e coerência da mão de circulação. Ele recusa qualquer defeito sem carga parcial e sem recair no esquema 1. Sem a declaração no manifesto, o esquema 1 carrega como no M2. Detalhes na [proposta do M3, §15](especificacoes/usa-p0-markings-m3-architecture-proposal.md#15-registro-do-m32--formato-do-pacote-e-carregador-14122026).

Toda a suíte do modelo passou, com 28 defeitos de pacote recusados e as aparências iguais ao esquema 1. O alvo netstandard2.1 compilou sem avisos. Na cópia isolada, a Unity carregou o pacote semântico e as malhas continuaram idênticas byte a byte à linha de base anterior ao M1. O jogo ainda usa o esquema 1 até a troca do M3.4. O M3.3 aguarda revisão.

## USA P0 · M3.3 · Resolvedor semântico (14/12/2026)

O resolvedor semântico decide cada divisa por função candidata, regra do pacote e dados declarados, nos cinco estados. Ele convive com o adaptador do M2, e o jogo ainda não o usa. A ausência de regra gera `Unsupported` do pacote. A falta de dado com regra existente gera `PendingData`. Só uma regra verificada conclui não aplicação. Resultados que usam dados declarados registram a origem. Regras que valem juntas na mesma divisa com a mesma prioridade são recusadas. As transições continuam resolvidas por metade, com a identidade da divisa compartilhada. Detalhes na [proposta do M3, §16](especificacoes/usa-p0-markings-m3-architecture-proposal.md#16-registro-do-m33--resolvedor-semântico-14122026).

Toda a suíte do modelo passou. O desenho foi igual ao do adaptador em todas as divisas do catálogo e em 31 metades de transição. A ciclovia ficou sem regra e sem pintura. Os demais estados foram verificados com pacotes sintéticos. Na cópia isolada, a Unity executou o resolvedor e as malhas continuaram idênticas byte a byte à linha de base anterior ao M1. O M3.4 aguarda revisão.

## USA P0 · M3.4 · Integração e troca controlada (14/12/2026)

O jogo seleciona o resolvedor de sinalização pelo manifesto do pacote. Com o formato semântico declarado, usa o resolvedor semântico, depois da validação completa. Sem a declaração, usa o adaptador do esquema 1. Um pacote declarado e inválido é recusado explicitamente. O cliente consome um contrato comum de resultados resolvidos. A configuração da arterial passou a registrar a sua origem e a ser identificada como não verificada. Detalhes na [proposta do M3, §17](especificacoes/usa-p0-markings-m3-architecture-proposal.md#17-registro-do-m34--integração-e-troca-controlada-14122026).

Toda a suíte do modelo passou, com os dois caminhos comparados em construção, divisão, Undo/Redo, inversão e reabertura do UWR1: 1.216 divisas e metades, 294 desenhos iguais. Na cópia isolada, com GPU real, as malhas dos dois modos ficaram idênticas byte a byte entre si e com a linha de base anterior ao M1, e os sete ladrilhos renderizados ficaram idênticos. O M3.5 aguarda revisão.

## USA P0 · M3.5 · Limpeza arquitetural (14/12/2026)

O Domain não decide mais o posicionamento do bordo junto ao canteiro. `BoundaryContext`, `MedianEdge` e `DividerPlacement` foram removidos. O adaptador do esquema 1 interpreta o seletor legado a partir dos fatos neutros. Toda a suíte do modelo passou, com um oráculo congelado da lógica removida. Na cópia isolada, com GPU real, as malhas e os sete ladrilhos renderizados ficaram idênticos byte a byte aos do M3.4 nos dois modos. A obrigatoriedade da função em resultados desenhados ficou interrompida por incompatibilidade com a manutenção do adaptador. As opções estão na [proposta do M3, §18](especificacoes/usa-p0-markings-m3-architecture-proposal.md#18-registro-do-m35--limpeza-arquitetural-14122026) e aguardam decisão.

**Conclusão do item 3 (opção A aprovada).** Resultados desenhados do resolvedor semântico passaram a exigir função. O desenho de compatibilidade do esquema 1 virou um tipo próprio, `DrawnLegacy`, que só nasce de uma entrada de regra do esquema 1 e não tem função. O cliente trata os dois tipos em ramos distintos. Um teste de arquitetura, com controle positivo, prova pelo IL que o resolvedor semântico nunca produz nem referencia o tipo legado. A suíte do modelo, o alvo netstandard2.1, a compilação e a suíte PlayMode da Unity passaram. As malhas e os sete recortes renderizados com GPU ficaram idênticos byte a byte aos do M3.4 nos dois modos. Detalhes na [proposta do M3, §18.1](especificacoes/usa-p0-markings-m3-architecture-proposal.md#181-item-3-concluído--opção-a-separação-estrutural-14122026). O M3.5 aguarda aprovação final.

## USA P0 · M3 concluído (14/12/2026)

O responsável aprovou o M3.5 e encerrou o M3 (M3.1 a M3.5): fatos neutros, formato do pacote e carregador, resolvedor semântico, troca controlada no jogo e limpeza arquitetural. Uma ressalva fica registrada: a separação entre o resultado semântico e o de compatibilidade do esquema 1 é garantida por tipos, construção e teste de arquitetura, dentro do mesmo assembly. Detalhes na [proposta do M3, §19](especificacoes/usa-p0-markings-m3-architecture-proposal.md#19-encerramento-do-m3-14122026). O próximo passo é o planejamento técnico do M4, antes de qualquer implementação.

## USA P0 · M4.0 e M4.1 · Contrato da continuidade e cadeias de divisa (14/12/2026)

O contrato do M4 foi aprovado com a fase contínua pelo arco próprio de cada traço (C1), a âncora pela cadeia, a semente no nascimento, a mudança visual restrita a curvas e transições, uma emenda nos anéis e o modo antigo só em testes. A validação de convergência do arco é obrigatória no M4.3. Detalhes na [proposta do M4](especificacoes/usa-p0-markings-m4-continuity-proposal.md#10-aprovação-do-m40-14122026).

O M4.1 ligou cada divisa de uma via à da transição e à da via seguinte por identidades estáveis, sem consumidores. Também tornou canônico o sentido dos anéis: antes, inverter a via de menor ID espelhava o padrão, e um controle negativo confirmou o defeito. A suíte do modelo passou, com 116 bordas de transição coincidindo com as vias nas emendas e as ligações iguais após reconstrução, inversão, Undo/Redo e reabertura do UWR1. Na cópia isolada, as malhas e os sete recortes com GPU ficaram idênticos aos do M3.5 nos dois modos. O M4.2 aguarda revisão.

## USA P0 · M4.2 · ResolvedStroke (14/12/2026)

Cada traço de sinalização passou a ser representado no Domain como um `ResolvedStroke`: bordas, alturas, especificação, coordenada (ainda a do eixo) e ligações geométricas das cadeias de divisa. O cliente só converte esses traços em malha. O corte por mudança de grupo nas transições saiu do cliente. A suíte do modelo passou, com a geometria igual à fórmula anterior e emendas contínuas. Na cópia isolada, com GPU, as malhas e os sete recortes ficaram idênticos byte a byte aos do M4.1 nos dois modos. Detalhes na [proposta do M4, §12](especificacoes/usa-p0-markings-m4-continuity-proposal.md#12-registro-do-m42--resolvedstroke-14122026). O M4.3 aguarda revisão.

## USA P0 · M4.3 · Arco individual e fase (14/12/2026)

O Domain calcula, sem uso pelo renderizador, o arco de cada traço e a fase contínua (C1) por trecho. Os traços são encadeados pela coincidência física das pontas, com o grupo comparado a menos do espelhamento do referencial; essa correção foi encontrada pelo teste do anel. A suíte do modelo passou. A defasagem na curva de 90° ficou em 10,995 m, para 10,996 m previstos, e zero na curva em S. A fase é invariante a inversão, Undo/Redo e reabertura. Na convergência, 403 traços e 403 vãos ficaram dentro de ±1 cm (pior 0,37 mm), contra uma referência com flecha de 0,053 mm. As malhas e os recortes não mudaram. Detalhes na [proposta do M4, §13](especificacoes/usa-p0-markings-m4-continuity-proposal.md#13-registro-do-m43--arco-individual-e-fase-c1-14122026). O M4.4 aguarda revisão.

## USA P0 · Revisão do M4.3

A revisão verifica identidade por divisa e coincidência geométrica, encerra correspondências ambíguas e mantém a procedência das amostras só no diagnóstico do teste. Os 25,03 mm são viés de discretização do arco, separado do desvio geométrico em relação ao eixo e da invariância após reabertura ou inversão. O controle misto coloca o nó de origem no interior de quatro traços de transição. A emenda topológica nesse caso aguarda decisão sobre o contrato de fase. [Proposta M4, §14](especificacoes/usa-p0-markings-m4-continuity-proposal.md#14-revisão-final-do-m43--identidade-emenda-e-precisão).

## USA P0 · Contrato do anel e ensaio de precisão do M4.3

A identidade dos traços foi aprovada. A proposta de emenda mantém o nó de menor ID e prevê chegada com fase final e saída com fase zero na mesma posição. O ensaio separa o erro terminal, o erro intermediário e os erros locais de traço e vão. A integração no Domain e o aceite final seguem pendentes, sem autorização para o M4.4. [Proposta M4, §15](especificacoes/usa-p0-markings-m4-continuity-proposal.md#15-contrato-proposto-para-a-emenda-e-ensaio-de-precisão-do-m43).

## USA P0 · M4.3 integrado no Domain, aguardando revisão final

A implementação combina arco adaptativo com o corte topológico da fase no menor ID do anel. A suíte valida a volta mista com duas marcas fechadas e dois bordos abertos, e um controle de quatro voltas contínuas na mesma geometria. Os 403 traços e 403 vãos históricos ficaram dentro de ±1 cm. O custo e a memória adicionais, as duas fases no mesmo nó e os erros separados estão no [registro integrado](especificacoes/usa-p0-markings-m4-continuity-proposal.md#16-m43-integrado-no-domain--aguardando-revisão-final). M4.4 permanece sem autorização.

## 2. Sequência proposta dentro dos marcos existentes

| Entrega | Dependência e resultado verificável |
|---|---|
| U01 · Laboratório | Em preparação. Abrir a cena, projetar o cursor e verificar a mesma distância em diferentes níveis de zoom. |
| U02 · Traçado | Medir por comprimento de arco, validar bordas e separar greide de planta. Dividir 350 m livres em quatro partes iguais sem quina. |
| U03 · Rede física | Identidades persistentes, histórico e transações. Mover uma ponta compartilhada atualiza os braços juntos. Recusar sem consumir IDs definitivos. Reabrir o mesmo estado. |
| U04 · Seções | Interpretar faixas, sentidos, calçadas e canteiros do catálogo. Uma troca de perfil recalcula a área ocupada e as transições vizinhas. |
| U05 · Junções | Construir T, X, esquina, bifurcação e passagem em nível. Verificar perfis mistos, ângulos agudos, separação de bordas e cruzamento sobre nó existente. |
| U06 · Interação | Expor a rede pelo mouse, com seleção, alças, cotas, confirmação, cancelamento e consequências. Manter as ferramentas utilizáveis a cada entrega anterior. |
| U07 · Terreno | Relevo de teste e validação volumétrica. Escalonar estruturas elevadas e subterrâneas conforme os marcos, com terreno real na Fase 3.5. |
| U08 · Quarteirão | Lotes livres, recuos, frentes, acessos e implantação configurável. Avaliar a demonstração do [Modelo §12.9](02-modelo-de-produto.md). Reservar garagens subterrâneas para a Fase 4. |
| U09 · Operação | Derivar movimentos e restrições da rede física. A Fase 2 prepara os dados. A operação inicia na Fase 3. |
| U10 · Mobilidade | Medir demanda agregada, oferta, filas, transferências e demanda não atendida. Modelos e calibração seguem abertos. |
| U11 · Integração | Relacionar acessibilidade, atividade econômica e efeitos sociais respeitando a autoridade dos 13 sistemas e o mínimo jogável do EA. |

**U08.4 · Contrato rua → lote.** O veto de invasão cobre também os comandos de lote que introduzem ou alteram contornos: criar, remodelar, mover vértice, dividir e unir. A mesma regra geométrica vale nos dois sentidos. Estimativa de trabalho revisada para **43–62 h**, incluindo **8–12 h** para integrar o veto aos comandos de lote, tratar a entrada no contrato e testar as fronteiras e o histórico. É uma estimativa de planejamento. A prioridade continua sendo a linhagem de divisão. [Checkpoint de decisões](propostas/c2-fundacao-territorial/nota-decisoes-u08-4.md)

**U08.5 · Desvio aprovado para os dados USA.** O relatório consolidado §12 inclui as regras de lote do pacote USA na entrega. A integração do `zoning.json` foi adiada porque sua fonte normativa e sua jurisdição aplicável ainda não estão definidas, o arquivo disponível é ilustrativo e ainda não existe um caminho de entrada de dados territoriais que selecione e injete regras regionais de lote. O U08.5 usa temporariamente **3 m de frente, 1,5 m de lateral e 2 m de fundo**, conforme a linha “Recuos frente / lateral / fundo” da tabela “Regras de lote válido” do Plano Estratégico §5.2. A integração do pacote é dependência do marco de dados regionais, que deve definir a fonte normativa e o status do pacote. [Nota de decisões, §2](propostas/c2-fundacao-territorial/nota-decisoes-u08-5.md#2-fonte-e-status-das-regras-para-o-marco) · [Relatório consolidado, §12](propostas/c2-fundacao-territorial/00-relatorio-consolidado.md)

A numeração U organiza dependências locais. As fases oficiais, os portões de aceite e o recorte de lançamento permanecem no [roadmap](roadmap-de-desenvolvimento.md). O terreno, as parcelas e os contratos de acesso precisam ser considerados já no projeto do eixo. Uma entrega parcial não antecipa o aceite de uma fase.

**C2 concluída · Fundação Territorial.** Aceite formal na árvore `5513ce5e`, com 10 critérios atendidos e 5 atendidos com ressalva. O U08.2 segue condicionado a medição em escala maior. `zoning.json` segue para dados regionais. Perfis assimétricos e apoio em faces de junção ficam para um marco posterior. O replay independente depende de histórico completo de linhagem. O acabamento das âncoras flutuantes e da dica viária fica para commit visual separado. A próxima etapa é o checkpoint de planejamento da próxima fatia do Marco 1. [Fechamento formal da C2](propostas/c2-fundacao-territorial/nota-fechamento-c2.md)

## 3. Evidência por incremento

Registrar versão, cenário, entrada, resultado esperado, observado, regressões e pendências. Separar verificação de domínio, integração Unity e avaliação visual. Usar os [casos de regressão](planos/registro-de-bugs-editor-viario.md) quando a capacidade correspondente existir. Medir antes de otimizar. Não usar resultados de outra base como evidência.

## 4. Decisões em aberto

**Decisão do dono · Pipeline de renderização (13/12/2026).** Permanecer no Built-in Render Pipeline com Unity 6000.7.0f1 (Unity 6.7 LTS); o aviso de depreciação é um risco acompanhado, não um bloqueador. Não migrar nesta fase. Antes de sair da versão ou janela em que o Built-in é suportado, validar uma migração isolada para URP, comparando `Urbanworks/Landscape`, transparência, halos, feixes e capturas em Play. Reavaliar se o suporte oficial ou os requisitos técnicos mudarem.

Consultar as divergências do roadmap, as [pendências de desempenho](decisoes/0003-pendencias-fase2.md) e a [matriz de propriedade](referencias/matriz-de-propriedade-de-dados.md). Permanecem em avaliação a tecnologia definitiva do HUD, o orçamento por plataforma e a persistência. Não há meta de FPS, população ou precisão calibrada nesta entrega.

## USA P0 · M4.4 · Fase dos traços na renderização

M4.3 aprovado com os limites medidos e a ressalva de desempenho. M4.4 aprovado após inspeção em Play. O cliente converte em UV a fase de cada traço calculada no Domain. O cache identifica alterações nessa fase. Malhas e recortes foram comparados nos dois modos e a emenda do anel misto foi verificada na Unity após inversão, Undo, Redo e reabertura. [Registro do M4.4](especificacoes/usa-p0-markings-m4-continuity-proposal.md#17-m44--fase-por-traço-na-malha). M4.5 autorizado para medição.

## USA P0 · M4.5 · Medição para revisão

O `Bake` do cenário histórico de 31 junções excedeu a margem de 20%, de 25,749 ms para 46,040 ms a frio e de 0,833 ms para 27,202 ms com edição local. A sonda comparou também redes com 16, 64 e 256 vias. O cache de malhas foi seletivo em edições locais e no histórico, inclusive quando só a fase mudou. A preparação do plano recalculou toda a rede. A precisão e as subdivisões da referência do M4.3 se repetiram. [Resultados e propostas do M4.5](especificacoes/usa-p0-markings-m4-continuity-proposal.md#18-m45--desempenho-memória-e-cache). M5 pendente.

## USA P0 · M4.5a–c · Otimização incremental (aprovado em 16/12/2026)

O arco e a fase agora são reaproveitados quando as entradas coincidem exatamente (M4.5a). O encadeamento usa um índice pelas relações de divisa (M4.5b), e o cache compartilha os dados da geração vigente (M4.5c). O resultado incremental ficou idêntico bit a bit ao calculado do zero, e as malhas e os recortes não mudaram. Na mesma rodada, a edição local nas 31 junções caiu de 33,5 ms para 17,6 ms; na rede grande, de 990 ms para 82 ms. O `Bake` a frio das 31 junções ainda fica 53% acima da versão pelo eixo, acima do limite de 20%. As propostas para o plano de sinalização e para o arco a frio aguardam aprovação. [Registro do M4.5a–c](especificacoes/usa-p0-markings-m4-continuity-proposal.md#19-m45ac--reaproveitamento-incremental-de-arco-e-fase). M5 pendente.

## USA P0 · M4.5d–f · Plano por peça e seções compartilhadas (aprovado em 16/12/2026)

O `Bake` a frio passou a ter um orçamento próprio, ainda a fixar; o limite de 20% continua valendo para as edições.
- **O que mudou:** o plano de sinalização reaproveita peças inteiras quando todas as entradas coincidem exatamente; as seções são calculadas uma vez e compartilhadas com a malha; o ponto comum entre intervalos do arco é avaliado uma vez, com o mesmo resultado bit a bit.
- **Resultados nesta sessão:**
  - a edição local nas 31 junções caiu de 17,6 ms para 1,68 ms. Ainda é 2,8 vezes o tempo pelo eixo, acima do limite;
  - o `Bake` a frio ficou em +31%;
  - na rede grande, a edição local levou 15,6 ms.
- **Validação:** 25 passos de equivalência bit a bit; malhas e recortes inalterados.

[Registro do M4.5d–f](especificacoes/usa-p0-markings-m4-continuity-proposal.md#20-m45df--plano-de-sinalização-por-peça-seções-compartilhadas-e-ponto-comum-do-arco). M5 pendente.

## USA P0 · M4.5 · Encerramento (16/12/2026)

O responsável aprovou o M4.5 como marco de **implementação incremental e equivalência**, com base no lote A/B/B′ (revisão 7).

- **Aprovado:** equivalência bit a bit (25 passos na Unity; asserções M4.5, M4.5d e M4.5e da suíte do modelo) e incrementalidade do `Bake` na Série A (A-40 → A-1057: 2,50 → 8,38 ms na edição local, com 26× mais vias). A propagação de fase é custo aceito (`MarkPhases` ≈ 1,1–1,3 ms a 64 ligações).
- **Gate de 0,71 ms:** encerrado como número absoluto; a substituição por alarme relativo, cauda e orçamento de produto fica para um ADR, se o responsável decidir.
- **Continua aberto:** desempenho da prévia em rede grande (A-1057: `book.moveGroup` 74 ms, `PlanConflict` 55 ms), edição global e alongamento (B-G 552 ms; B-T 1.739 ms), construção a frio (515 ms) e desempenho percebido pelo jogador. Aprovar o M4.5 não é aprovar "o editor está rápido".
- **Nomes:** `StrokePhases.Trecho` passou a `Run` e derivados (ADR 0009), sem mudança de comportamento (IL idêntico).

[Registro do encerramento](propostas/m45/encerramento-m45.md) · [Investigação posterior ao lote](propostas/m45/investigacao-pos-lote.md)
