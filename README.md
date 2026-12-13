# Urbanworks · Unity

Nova implementação em C# para o editor 6000.7.0f1. O projeto Unity é esta pasta. Abra o projeto com o editor instalado em `C:\Unity\6000.7.0f1\Editor`. A primeira versão foi aberta em Play pelo usuário. A nova câmera e as prévias aguardam verificação em Play.

## Primeiro uso

1. Execute **Abrir-Urbanworks-Unity.bat** ou adicione esta pasta no Unity Hub. Aguarde a importação inicial.
2. No menu **Urbanworks → Abrir laboratório viário**, crie ou abra a cena Urbanworks. A cena começa vazia. O cenário é montado ao entrar em Play.
3. Pressione **Play** e use a aba **Game**. Clique em **Infrastructure → Roads** (PT-BR: **Infraestrutura → Vias**). O perfil atual já permite desenhar. Use os dois atalhos recentes ou **+** para escolher entre os perfis USA. O seletor EN/PT no topo direito indica o idioma ativo. Para retas, clique no início e no fim. Para curvas, clique no início, na alça e no fim.
4. O fim vira o início seguinte. Botão direito sai da ferramenta. A roda aproxima o ponto sob o cursor. Arraste com o botão central para deslocar ou com o direito para girar e inclinar. Fora do desenho, arrastar com o esquerdo longe de nós também desloca a câmera. No touchpad, ative **Girar / Orbit**, arraste com o botão principal sobre o terreno e clique novamente em **Girar / Orbit** para retomar o traçado. O movimento horizontal gira e o vertical inclina. Alterne entre perspectiva e planta com **2D/3D** e restaure a vista inicial com **Reset/Voltar**. O ícone de guias no dock liga ou desliga o alinhamento. Traçados encadeados compartilham a ponta.
5. Encerre o desenho. Passe o mouse sobre uma ponta ou o encontro de dois traçados encadeados. Arraste com o botão esquerdo, solte e escolha **Confirmar** ou **Cancelar**. Desfazer reverte o movimento inteiro.
6. Em Play, fora do desenho, use **Urbanworks → Rede → Salvar...** ou **Abrir...** no menu do editor. O arquivo experimental `.uwr` guarda a rede confirmada. Abrir substitui a sessão após confirmação. A câmera e o histórico de desfazer não são gravados.

O laboratório usa o renderizador embutido e uma interface provisória. O catálogo é lido de [packs/usa/roads.json](packs/usa/roads.json) na raiz do projeto. O empacotamento para distribuição ainda não foi feito.

### Edição e travessias · Etapa E

- Para selecionar vários elementos, saia do desenho e ative **Seleção múltipla / Multi-select**. Clique em eixos e nós para alterná-los ou arraste um retângulo a partir de uma área vazia. Arraste a seleção e revise antes de confirmar. Clique no vazio para limpar. Botão direito encerra o modo.
- Na seleção individual, arraste a alça para ajustar uma curva. Para substituir o perfil, escolha o destino no catálogo de vias, saia do desenho e selecione a via. **Aplicar** exibe a largura do perfil ativo. **Remover** se refere ao eixo identificado pelo número no cartão. Confira a prévia antes de confirmar.
- Em uma junção com três ou mais braços, cada acesso compatível recebe uma faixa automática. Clique no nó para consultar a quantidade. Consulte a [Etapa E](docs/plano-operacional-de-desenvolvimento.md#etapa-e) para critérios, testes e limites.

### Rotatórias

1. Clique em **Infrastructure → Roundabout**. Marque o centro no terreno, mova o mouse, clique de novo para fixar o raio e pressione **Confirm**. Zero acessos é válido. Sobre uma rua, o editor propõe dois acessos por divisão da via. Em um cruzamento, aproveita os braços existentes.
2. Clique em **Roads**. Encoste na borda externa até aparecer **Roundabout**, clique e trace a rua para fora. O **×** encerra a sequência de desenho sem remover a rua. Repita em outro ângulo.
3. Para editar, reabra **Roundabout** e clique no centro. Ajuste **R**, faixas e largura. Arraste os acessos ou selecione pontas livres. Confira a prévia antes de confirmar. O contorno vermelho indica conflito.
4. O dock reúne construção, seleção múltipla e histórico. Clique de novo em **Infrastructure** para ocultá-lo. Trocar de ferramenta descarta o rascunho. **Undo / Redo** atua sobre a rede confirmada.
5. Fora do desenho, clique na pista circular para selecionar um dos oito arcos. **Multi-select** permite marcar vários por clique ou caixa. **Remover arco** recorta os trechos marcados numa operação. O terreno do centro fica exposto. Para remover o último arco, retire antes os acessos.
6. O leitor abre UWR1 até UWR4. Anéis com aberturas requerem UWR4. [Escopo e capturas](docs/plano-operacional-de-desenvolvimento.md#pós-e--b--rotatórias-paramétricas).



### Categorias e catálogo

O topo reúne Infraestrutura, Governo, Operações e Análises. Passe o ponteiro pelos ícones ou use **Alt + 1** a **Alt + 4**. Clicar outra vez na categoria ativa fecha o dock e descarta a prévia. Governo e Operações anunciam recursos futuros. Análises mostra as contagens da rede. Em **Vias → +**, escolha a família, mantenha o ponteiro sobre uma miniatura para conferir a seção e clique para selecionar.

## Escopo real

- [Domínio](Assets/Urbanworks/Domain) calcula a curva, amostra o eixo e deriva bordas da tangente analítica em metros. A tolerância de 2,5 cm limita a aproximação do eixo por cordas. O comprimento é integrado ao longo da curva. Os anéis intermediários representam divisões de igual comprimento, com IDs internos de passagem. O teste de curvatura detecta o dobramento local da borda interna. Propostas verificam sobreposição de seções, conflitos de nível e conexões comprovados pelo modelo; os diagnósticos são transitórios e localizados.
- [Aplicação](Assets/Urbanworks/Application) mantém vias imutáveis com IDs monotônicos e um cursor de histórico. A prévia é descartável. Uma alteração depois de desfazer encerra o ramo de refazer.
- [Cliente](Assets/Urbanworks/Client) projeta o mouse, lê os perfis e monta as malhas. O histórico inteiro é convertido em uma malha após uma alteração confirmada. Ainda não há divisão espacial nem orçamento de desempenho validado.
- [Modelo fora da Unity](Tools/Urbanworks.Model/Urbanworks.Model.csproj) usa os mesmos fontes de domínio e aplicação em net10.0 e netstandard2.1. As definições de assembly da Unity separam as camadas.

Passe o cursor pela rua para revelar eixo e pontas. Na ferramenta de vias, o círculo representa a largura do perfil. O anel de encaixe marca o ponto efetivo. Para desenhar uma paralela, comece ao lado da rua de referência e aproxime a direção do traçado da direção da rua. A guia tracejada indica o alinhamento e a distância entre eixos aparece quando há espaço. Para um ramal, comece no eixo e aproxime o traçado da perpendicular. Durante desenho e arraste, até três referências locais em 120 m orientam encaixes em 45°/90° e interseções de guias; pontas livres próximas sugerem a relação com a ponta em edição (prolongamento, eixo para trás, frente a frente, lado a lado, perpendicular ou tangente da alça alinhada ao eixo da ponta) e o canto a 90° onde a projeção de uma ponta cruza a linha em construção, o que fecha quadras e retângulos sem conectar automaticamente; fora dessas ações, as guias ficam ocultas. Diagnósticos geométricos aparecem somente durante uma prévia inválida e apagam quando ela fica válida ou é cancelada. A prévia destaca os encontros e indica o menor ângulo entre braços em T e X. Vermelho indica uma proposta recusada.

Com o ímã ligado, comece ou termine no eixo de uma via para formar um T. Atravesse a via para formar um X em nível. Ao confirmar, o editor recorta as aproximações e desenha a junção. Desfazer restaura os trechos anteriores juntos. O arraste de um nó preserva as ligações existentes. Cruzamentos interiores de arquivos antigos sem nó não são migrados. Ainda não há validação volumétrica, lotes ou rede operacional.

## Continuidade documental

Comece pelo [índice](docs/README.md) e pelo [plano operacional](docs/plano-operacional-de-desenvolvimento.md). Os [13 sistemas](docs/sistemas/00-visao-geral.md) descrevem o produto pretendido. Os [ADRs](docs/decisoes/README.md) registram as decisões e a transição para Unity.

| Sistemas | Limite a preservar nas próximas entregas |
|---|---|
| [01](docs/sistemas/01-ciclo-de-vida-das-construcoes.md), [02](docs/sistemas/02-gestao-fundiaria-e-parcelas.md), [03](docs/sistemas/03-lot-layout-e-implantacao.md) | Manter distintas a construção, a parcela e a implantação. Suportar contornos livres e fachadas curvas sem impor grade. |
| [04](docs/sistemas/04-mobilidade-e-transporte.md) | Separar geometria, rede física e movimentos autorizados. Manter a viabilidade viária separada da integridade geométrica. |
| [05](docs/sistemas/05-obras-e-licenciamento.md), [06](docs/sistemas/06-infraestrutura-e-servicos-urbanos.md) | Distinguir projeto, licença, obra e disponibilidade dos serviços. |
| [07](docs/sistemas/07-impacto-de-vizinhanca.md), [08](docs/sistemas/08-patrimonio-e-preservacao.md) | Preservar avaliação técnica, restrições e decisão administrativa como informações distintas. |
| [09](docs/sistemas/09-propriedade-e-agentes-urbanos.md), [10](docs/sistemas/10-riscos-desastres-e-recuperacao.md) | Vincular direitos, exposição e danos a entidades estáveis, independentemente da cena. |
| [11](docs/sistemas/11-historico-e-memoria-urbana.md), [12](docs/sistemas/12-eventos-e-integracao-entre-sistemas.md) | Separar histórico do editor, memória da cidade e notificações de alterações confirmadas. |
| [13](docs/sistemas/13-simulacao-multiescala.md) | Começar por agregados. Preservar totais entre escalas. Câmera e FPS não governam a simulação. |

A validação de U02/U03 está pendente. Consulte os [casos do modelo](Tools/Urbanworks.Model.Checks/Program.cs).
