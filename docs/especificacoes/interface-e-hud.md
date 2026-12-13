# HUD e ferramentas de construção · Unity

**Direção de produto.** O laboratório atual usa IMGUI provisória. Os estados abaixo orientam a futura experiência. As [artes](../hud%20images/) mostram situações diferentes. Objetivo de navegação livre com pelo menos 85% da cena descoberta.

## Estados e interação pelo mouse

| Estado | Visível | Transição |
|---|---|---|
| Navegação livre | Modos no topo central e sistema no topo direito | Infrastructure abre o dock. Clicar em uma entidade abre o inspetor. |
| Infrastructure | Dock inferior com +, Rua Local e Avenida | Perfil inicia desenho diretamente. + abre gaveta acima do dock. Novo clique em Infrastructure fecha ferramentas e limpa prévias. |
| Catálogo aberto | Famílias Local, Collector, Arterial e Highway, cartões com miniatura, largura, faixas e canteiro | Escolher fecha a gaveta e arma o traçado. Nenhuma confirmação intermediária. |
| Desenho | Perfil, reta ou curva, guias, encaixes, desfazer, refazer e sair | Dois cliques na reta, três na curva. Último clique válido grava uma operação e encadeia a ponta. Clique direito breve encerra e libera o cursor. Arrastar para orbitar não encerra. |
| Seleção | Cartão superior esquerdo e controles da entidade | Clicar fora ou em fechar limpa a inspeção. Uma seleção simples não gera barra causal. |
| Edição | Alças, nós, guia e prévia em tempo real | Soltar congela a proposta. Confirmar, reajustar ou cancelar pelo mouse. Confirmar indisponível em caso de bloqueio. |
| Inspeção de impacto | Barra de ação, efeito e consequência quando houver mudança real ou recusa de edição | Clicar no lote afetado mantém a proposta. Aplicar ou cancelar fecha a barra. |

O fim de cada novo traçado inicia o segmento seguinte. Uma futura extensão manual a partir de uma via existente requer uma extremidade válida. A criação normal dispensa botão Confirmar. Recusas durante o desenho aparecem junto ao conflito. A barra causal nunca ensina o próximo clique. Desfazer reverte a última transação completa. Teclado é opcional. A interface captura o gesto iniciado sobre ela.

## Organização e decisões

### Organização de referência · 13/12/2026

O vocabulário da interface anterior orienta a Unity. O seletor mostra o idioma atual. Os nomes dos modos descrevem o tipo de ação, enquanto as categorias indicam a infraestrutura envolvida.

| Modo | Português | Escopo |
|---|---|---|
| Infrastructure | Infraestrutura | Construir e transformar a rede física e o território. |
| Operations | Operações | Administrar serviços e operação do que existe. |
| Analytics | Análises | Investigar causas, mapas e indicadores. |
| Governance | Governança | Deliberar sobre políticas e decisões municipais. |

**Infrastructure** abre **Roads** (Vias) diretamente. A sequência seguinte é **Lots & Zoning** (Lotes e zoneamento), **Transit** (Transporte coletivo), **Utilities** (Redes de serviço) e **Landscape** (Paisagismo). Somente Infrastructure e Roads têm conteúdo nesta entrega. As outras opções mostram ícone discreto e aviso de disponibilidade futura. Não exibir dados de exemplo.

O dock inferior agrupa categorias, catálogo +, dois perfis recentes, reta, curva, guias, cancelamento e histórico. A gaveta abre acima do dock com as famílias declaradas pelos perfis. Selecionar fecha a gaveta. Clicar fora dispensa a gaveta sem desenhar. Desfazer e refazer ficam no dock mesmo após sair da construção quando houver histórico. Os controles de traçado pertencem ao dock. Reservar o painel lateral para inspeção ou consequências específicas, sem duplicar comandos.

A versão inicial usa IMGUI, fonte Figtree e pictogramas de referência importados. A seleção de idioma fica no canto superior direito. Opções de sessão, salvamento, controles de terreno, indicadores avançados e Central de Decisões aguardam seus respectivos sistemas. A central deve começar fechada e contar somente pendências confirmadas.

## Legibilidade

- Lote residencial sem marcador flutuante. Terreno natural em repouso, contorno ciano suave sob o cursor, brilho no perímetro e preenchimento translúcido ao selecionar. Âmbar para advertências e coral para bloqueios, sempre com explicação.
- Cartão com ícone, uso, área total, área edificável, frentes e estado de acesso. Detalhes recolhidos por padrão, com extensão e via de cada frente. Diferenciar acesso válido, perda parcial e perda total.
- Cenário realista, vidro escuro quente de referência rgba(38,29,22,0.64), desfoque de referência de 14 px nos perfis Médio e Alto. Baixo com 80% de opacidade e sem desfoque. Validar custo e contraste antes de fixar os parâmetros.
- Inglês por padrão e pt-BR selecionável na interface de produto. Mensagens de domínio devem ser traduzíveis. A unidade de exibição permanece aberta.
- A escolha de UI Toolkit ou outra tecnologia de apresentação será avaliada separadamente. O estado confirmado pertence ao domínio.


## Identidade dos instrumentos viários · 13/12/2026

Diretriz do responsável pelo projeto para Unity. Preservar a identidade da base original em todos os incrementos.

- Nós com anéis concêntricos, centro livre, halo ciano e realce branco. Tamanho legível em tela ao mudar o zoom. Alças menores e guias tracejadas. A referência completa inclui indicação vertical de altura e destaque de foco.
- Ciano principal `#38BDF8`, conflito `#EF4444`, cápsulas escuras de referência `#0F172AD9` com borda `#38BDF866`.
- Deflexão medida pela tangente de chegada e pela direção de saída em planta. Prolongamento reto equivale a 0° de deflexão. Distinguir do ângulo interno entre braços de um cruzamento. Projetar o arco branco na tela, com referência tracejada e direção candidata contínua.
- Prévia translúcida, bordas luminosas e eixo tracejado. Guias opcionais de alinhamento com tolerância inicial de 3°. Essa tolerância pertence à interação e não autoriza uma obra.
- Manter a identidade ao acrescentar alças P1/P2, elevação, cruzamentos e lotes. Os pontos intermediários do laboratório são marcas de distância e ainda não permitem edição.
