# C2 · U08.7 — nota de decisões

**Data** 17/12/2026. **Base** `1773b145`. O checkpoint de escopo e esta nota foram aprovados. Os cenários e as medições abaixo definem os critérios de aceite.

## 1. Aceitação individual de frente candidata

A operação aceita **um candidato**, identificado pelo lote, pela aresta do contorno canônico, pelo intervalo completo `[s0, s1]` em metros e pela via de apoio. O pedido carrega também a revisão da sessão da qual veio a avaliação. O Core resolve a tupla na avaliação vigente e valida o contato da via selecionada. Uma mudança de revisão torna a proposta obsoleta, inclusive se os números da tupla ainda coincidirem. Um candidato ausente da avaliação também é recusado. A chave `(LotId, edgeIndex, s0)` pode mudar com a edição e não é usada como identidade persistente. Um ID listado apenas como alternativa diagnóstica numa faixa ambígua requer contato verificado antes de virar apoio determinado.

A aceitação confirmada entra no histórico composto como uma operação única. O Core preserva o lote e o contorno, mantém os apoios fora do intervalo escolhido e recalcula a avaliação e suas dependências. Undo restaura os vínculos e a avaliação anteriores. Redo restaura a aceitação. Uma recusa ou cancelamento deixa estado e histórico intactos.

**Representação em LOTS v2.** No trecho escolhido, o Core grava um vínculo determinado (`kind = 0`) com o `supportRoadId` aceito. Se o candidato cobrir parte de uma frente canônica existente, o Core corta as faixas de vínculo em `s0` e `s1` conforme necessário e substitui somente os vínculos dentro do trecho, inclusive quando a faixa anterior era perdida ou ambígua. Preserva a referência canônica existente (`edgeIndex`, limites e `roadId`) e a identidade dos apoios restantes. Para a parte do candidato que ainda não tem frente canônica, cria uma referência limitada a essa parte, com o `roadId` aceito e seu vínculo determinado. Ordena as frentes e coalesce as faixas adjacentes equivalentes conforme o ADR 0011. Assim cada frente mantém uma partição válida e nenhuma referência canônica se sobrepõe a outra.

**Gate.** Confirmar um candidato menor que a aresta, com outro apoio na mesma aresta, e verificar que só o intervalo escolhido mudou. Cobrir candidato em trecho antes sem referência e candidato no interior de uma faixa existente, incluindo uma faixa ambígua com alternativas. Verificar recusa de proposta obsoleta e de alternativa sem contato confirmado. Comparar o estado após a aceitação com o estado reaberto sob o mesmo catálogo e as mesmas regras, incluindo contorno, referências, vínculos, avaliação e dependências. A reabertura recalcula o contato a partir dos vínculos lidos. Regravar o `UWS1` sem edição deve reproduzir todos os bytes, com Undo/Redo iniciando vazio na nova sessão. O contrato cabe em `LOTS` v2. [ADR 0010, §§3–4](../../decisoes/0010-lote-territorial-e-contrato-rua-lote.md) · [ADR 0011, §§1–2](../../decisoes/0011-lots-v2-apoios-de-frente.md)

## 2. Prévia

### Contrato e histórico

O Core calcula e valida a proposta. A Unity coleta a intenção e desenha o resultado. A visualização persistente lê a avaliação confirmada. A prévia lê a proposta, incluindo as avaliações antes e depois em `Change.LotAssessments` nas propostas viárias aceitas. Rascunhar, revisar, cancelar ou recusar deixa o estado confirmado e o histórico intactos.

Confirmar consome a **mesma proposta exibida**, vinculada à revisão em que foi calculada. Se a revisão mudou, o Core recusa a proposta como obsoleta. Para tentar novamente, o cliente solicita nova proposta e a apresenta antes de uma nova confirmação. Só a confirmação aceita entra no histórico composto. Undo/Redo restaura o estado exato. Uma prévia pode ser recalculada a partir das mesmas entradas enquanto sua revisão estiver vigente. O gate compara a avaliação prevista com o efeito da confirmação e verifica identidade byte a byte dos estados serializáveis quando aplicável.

### Conteúdo e estados

No U08.7, a prévia mostra o contorno livre proposto, área em m², testada e medidas de aresta em metros, recuos tracejados e a região edificável **em planta**. Distingue frentes válidas, perdidas e candidatas e apoios inconclusivos. Para invasão viária, mostra área e localização do conflito fornecidas pelo Core. Para sobreposição entre lotes, destaca o lote conflitante por `OtherLotId` e mostra área e localização quando disponíveis no diagnóstico existente.

| Estado | Comportamento |
|---|---|
| Válida | Contorno em ciano no mundo, recuos e região edificável quando disponíveis, com confirmação habilitada. |
| Inválida | Contorno ou conflito destacado em vermelho, com o diagnóstico do Core junto ao ponto ou lote afetado quando identificado. A confirmação fica indisponível. |
| Obsoleta | O Core recusa a confirmação se a revisão mudou. O cliente indica que é preciso revisar novamente. |
| Pendente ou inconclusiva | A interface identifica a faixa ou frente e apresenta o diagnóstico. A ambiguidade mantém a identidade anterior e os apoios candidatos. A possibilidade de confirmar a operação segue o resultado do Core. |

Contorno, vértices e recuos usam ciano neon `#22E6FF` no mundo 3D. Cotas e mensagens usam vidro escuro, texto claro e poucos elementos simultâneos. A interface usa o ciano do HUD em estados ativos.

**Visão pós-C2.** Retângulo e Fileira na via acrescentam seus contornos propostos. Divisão mostra as peças com área e testada. Mescla mostra o contorno da união. Pintura de uso mostra as cores sobre os lotes tocados e a divisão na fronteira quando houver corte. O volume fantasma translúcido de um prédio depende do tipo e dos parâmetros de construção e cabe no futuro envelope volumétrico. Esses elementos descrevem as prévias das ferramentas futuras.

### Cadência e medição

Durante o gesto, apenas o encaixe contínuo e a validade geométrica barata, via `LotPolygon.TryCreate` no Core, podem acompanhar o cursor por quadro. Ao soltar o mouse ou concluir o gesto, a Application calcula recuos, frentes, invasão, sobreposição e região edificável, antes da confirmação.

Os **47,7542 ms** do U08.4 são a mediana da revalidação territorial em `MoveGroup` no .NET, no cenário A-1057, com 160 lotes e seis revalidados. A comparação da A5 para uma operação viária em A-1057 registrou cerca de 5,4 ms no .NET e 20,3 ms na Unity. Esses resultados descrevem operações e ambientes específicos. A decisão sobre a cadência do desenho de lote depende de sua própria medição na Unity. [Relatório U08.4](../../../../experimentos/c2-u08-4/publicacao-20261217T024741Z/relatorio.md) · [Relatório A5](../../../../experimentos/frente-a5/relatorio-final.md)

**Medição no U08.7.** Medir, em Play na Unity, da solicitação de prévia de um lote individual até o retorno da proposta ou da recusa do Core. Repetir a mesma intenção sobre um estado confirmado fixo, descartar a prévia entre amostras e registrar separadamente cenários válidos e de sobreposição. Documentar fixture, configuração da Unity, backend, quantidade de lotes, aquecimentos e número de amostras, com GC natural. Publicar mediana, P95 e alocação por chamada, a partir dos dados brutos. A janela medida exclui o desenho da malha e a confirmação. Qualquer prévia de consequências por quadro depende dessa evidência e de decisão posterior.

### Nós de âncora na borda viária

Os extremos dos intervalos de contato calculados pelo Core (`ContactIntervals`) são pontos de ancoragem da testada. Cada extremo combina halo suave laranja `#FF8A3D`, alma branco-quente e um anel de estado quando necessário. A alma indica a posição exata e se apaga quando o ponto fica indisponível ou em conflito. A borda continua com encaixe contínuo. O Core informa as posições e a validade. O cliente apresenta os nós e envia a intenção do clique ou do arrasto, sem criar pontos em grade ou por metro.

| Estado | Aparência e interação |
|---|---|
| Disponível | Halo laranja translúcido e alma acesa. O intervalo precisa cobrir o mínimo vigente de testada, hoje 5 m no cenário de teste. |
| Sob o cursor | Halo mais intenso, alma ampliada e anel no ciano do HUD. A medida em metros aparece junto ao nó. |
| Indisponível | Halo dessaturado e alma apagada. A cota informa a medida e o mínimo. O nó fica indisponível para ancorar. |
| Conflito ou ocupado | Halo vermelho `#E5484D` e alma apagada. O diagnóstico continua sob responsabilidade do Core. |
| Ancorado | Halo reduzido, alma fixa e anel de confirmação. Clicar em um extremo ancora o início ou o fim. Arrastar ajusta o intervalo. |

Com Encaixe ligado, os nós aparecem no desenho e na edição de lote do U08.7. Fora da borda, o desenho livre permanece disponível. Na visão pós-C2, o Retângulo pode reutilizá-los. Marcas internas menores e mais discretas ficam para a subdivisão de intervalos longos na Fileira na via, pintura e subdivisão de quadras.

Os nós são billboards no mundo 3D, com halo radial e núcleo, composição aditiva discreta e teste de profundidade. Manter escala legível conforme a distância da câmera e reutilizar as instâncias visíveis. Limitar os nós aos intervalos próximos do cursor e do viewport. O encaixe usa a consulta leve da borda viária. A avaliação completa de consequências permanece ao concluir o gesto.

## 3. Edição não destrutiva e área edificável

O aceite da C2 demonstra o diagnóstico da **frente territorial**. O acesso físico de veículos e pedestres pertence ao Sistema 03. A edição viária preserva o contorno do lote e o cliente apresenta a área edificável calculada pelo Core. Quando se perde a última frente válida, a área fica indisponível para **novas construções**. A interface distingue esse estado de uma área calculada que ficou vazia pelos recuos.

Vale o princípio **nada se demole sozinho** do Plano §5.5 e **perder acesso não destrói a ocupação** do Sistema 03 §11. Quando a ocupação estiver representada, a indisponibilidade da área edificável não poderá invalidar ou destruir uma ocupação existente. O relatório de entrega deve remeter ao registro no Plano e a esta seção. [Plano Estratégico, §5.5](../../00-plano-estrategico.md#55-edição-não-destrutiva) · [ADR 0010, §§3–4](../../decisoes/0010-lote-territorial-e-contrato-rua-lote.md) · [Decisões U08.5, §1](nota-decisoes-u08-5.md#1-classificação-por-aresta) · [Sistema 03, §11](../../sistemas/03-lot-layout-e-implantacao.md#11-relação-com-acesso-e-mobilidade)

## 4. Diagnóstico de sobreposição

Na recusa por sobreposição entre lotes, manter o diagnóstico existente. A Unity destaca o lote conflitante identificado por `OtherLotId`. É opcional preencher `Area` e `Location`, campos existentes de `LotDiagnostic`, se for possível reaproveitar a interseção da validação do Core sem repetir o cálculo. Se houver localização, o cliente pode marcar o ponto. Preservar tolerância e ordem de escolha do conflito.

O aceite verifica a recusa e o destaque do lote conflitante. Fica fora do escopo uma API para devolver ou desenhar a geometria da região de interseção. Se for necessário pintar a região exata para satisfazer o §12, pausar essa parte e reportar a dependência. O caso de invasão viária usa o diagnóstico do Core com lote, área e localização. [LotCommands.cs](../../../Assets/Urbanworks/Application/LotCommands.cs) · [Relatório C2, §12](00-relatorio-consolidado.md#12-estimativas-e-critérios-de-aceitação)

## 5. Casos B-xx e evidências de aceite

Os casos abaixo concretizam os casos B-xx previstos no relatório consolidado §11. Usar fixtures determinísticas. Para os casos viários, anotar antes de executar os IDs e os intervalos de frente esperados. O lote pode ser criado ou editado pela ferramenta, e as operações de rede usam o fluxo normal de prévia e confirmação.

| Caso | Cenário e passos | Resultado esperado | Cobertura do §12 |
|---|---|---|---|
| B-01 | Desenhar e confirmar um triângulo com frente válida. Repetir para um lote em L e um estreito longo, usando encaixe na borda e cotas em metros. Selecionar e mover um vértice em um deles. | As três formas válidas permanecem selecionáveis e conservam os contornos confirmados. O encaixe acompanha a borda. Na edição, o rascunho responde ao arrasto e a prévia territorial aparece ao soltar, antes de confirmar. | Lotes triangular, em L e estreito longo. |
| B-02 | Carregar um lote de esquina com duas frentes. Inserir um cruzamento que divide a via de uma das frentes. Conferir a prévia e confirmar. | A frente afetada acompanha os descendentes de apoio esperados. A outra frente continua válida. O lote mantém o contorno. | Esquina dividida que mantém as frentes válidas. |
| B-03 | Mover uma avenida junto a três lotes com expectativa pré-fixada de frente mantida, perda parcial com outra frente válida e perda da última frente. Soltar, conferir a prévia, confirmar e desfazer. | A prévia aponta os lotes e intervalos afetados antes de confirmar. Os contornos ficam fixos. A área fica indisponível apenas no caso da última perda entre os três resultados esperados. Undo restaura o estado anterior. | Avenida junto a três lotes, diagnóstico preciso e Undo. |
| B-04 | Propor uma rua que invade um lote acima do limite. Em seguida, desenhar um lote que sobrepõe outro acima da tolerância e soltar. | A primeira proposta é recusada com lote, área e localização do conflito. A segunda destaca o lote indicado em `OtherLotId`. Nenhuma altera a cidade confirmada. | Rua sobre lote recusada. Também cobre a detecção de sobreposição da ferramenta. |
| B-05 | Remover a via de apoio. Confirmar a perda. Criar outra via no trecho e confirmar que ela aparece como candidata. Aceitar somente um intervalo da lista de candidatos, por seleção explícita. | A perda fica visível até uma ação válida. A via nova não ganha apoio sozinha. A aceitação muda o apoio apenas no intervalo escolhido e não confirma nenhum outro candidato. | Diagnóstico de frente perdida e mudança de vínculo por ação explícita. |
| B-06 | Intercalar edição viária, edição de vértice e aceitação do candidato. Guardar os estados em cada revisão. Desfazer na ordem inversa e refazer na ordem original. | Cada passo restaura rede, contorno, vínculos e avaliação correspondentes. O comparador confirma identidade byte a byte do estado a cada restauração. | Undo exato e invariantes I1–I2. |
| B-07 | Salvar um território com frente determinada por aceitação, apoio perdido e faixa ambígua em outra frente. Reabrir, inspecionar e salvar sem edição. | Contornos e vínculos permanecem idênticos. Perdas e ambiguidades são reavaliadas com o mesmo resultado. O segundo `UWS1` reproduz o primeiro byte a byte. | Salvar e reabrir com os mesmos vínculos. |

**Inspeção em Play.** Verificar que o cursor e o encaixe identificam a borda correta, que as cotas são legíveis, que o lote permanece fixo durante a edição da rua e que rascunho, prévia e estado confirmado são distinguíveis. Conferir frente perdida tracejada em vermelho, indicação própria para candidata e inconclusão, destaque de conflito e distinção entre área edificável indisponível e vazia. Anexar ao relatório capturas nomeadas pelo caso e pelo estado, com o resultado esperado e o observado na legenda. Para B-03 e B-05, registrar a sequência antes, prévia e confirmação ou aceitação. Para B-04, capturar os dois diagnósticos. Para B-06 e B-07, anexar os logs de comparação junto às capturas dos estados restaurado e reaberto.

**Gates fora da Unity.** Manter o gate misto com edições viárias, criar, remodelar, mover vértice, excluir, dividir e unir lotes, Undo/Redo e reaberturas intercaladas com regravação byte a byte. Exercitar também a aceitação individual e a recusa por revisão obsoleta em controles dirigidos. Verificar regras e persistência no Core, com I1–I7 e equivalência entre avaliação incremental e reconstrução integral. Registrar os gates, os resultados de PlayMode e os avisos distintos em relação à base `1773b145`, cuja referência Unity 6000.7.0f1 é de 24 avisos distintos, todos herdados de `8220b39`, zero avisos novos. A referência .NET tem zero avisos. [Kickoff, §4.4](kickoff-c2.md#44-cliente-u087-e-a-direção-de-produto-das-ferramentas) · [Relatório C2, §§11–12](00-relatorio-consolidado.md#11-sequência-de-marcos-nomenclatura-do-plano-operacional)

## 6. Limites do marco

Ficam para os marcos correspondentes a interface dedicada de dividir e unir, a subdivisão automática, o U08.2, a integração de `zoning.json`, o replay independente da linhagem, a revisão de perfis assimétricos, a inclusão de faces de junção no apoio e a migração de comentários. As faces de junção continuam no veto de invasão.
