# Urbanworks — Sistema 03: Lot Layout e Implantação

> **Base Unity.** Este documento define o domínio e mantém seu status de aprovação. Consulte o [plano operacional](../plano-operacional-de-desenvolvimento.md) para verificar o que existe em código. Nomes de tipos e operações aqui descrevem o modelo pretendido.

**Status:** Proposta de documento mestre — sujeita a revisão e aprovação.

**Fase principal:** 2, com integrações futuras nas Fases 3, 3.5+ e 5.

**Prioridade:** Alta.

**Referências principais:**
- [Ocupação Configurável de Lotes — Lot Layout v2](../especificacoes/ocupacao-de-lotes.md)
- [Sistema 01 — Ciclo de Vida das Construções](01-ciclo-de-vida-das-construcoes.md)
- [Sistema 02 — Gestão Fundiária e Parcelas](02-gestao-fundiaria-e-parcelas.md)
- [Reconfiguração Fundiária, Demolição e Realocação Urbana](../especificacoes/reconfiguracao-fundiaria.md)
- [ADR 0002 — Globo e Terreno Real na v1](../decisoes/0002-terreno-real.md)
- [ADR 0003 — Desempenho e Escalabilidade](../decisoes/0003-desempenho-e-escalabilidade.md)

---

## 1. Objetivo e responsabilidade

O Sistema 03 é responsável por organizar a ocupação espacial interna de uma parcela, definindo como construções, áreas abertas, estacionamentos, pátios, jardins e demais elementos são distribuídos no terreno.

O jogador não deve ficar limitado a colocar uma construção padronizada que preenche automaticamente toda a área edificável. Ele deve poder organizar a implantação de maneira semelhante a um pequeno projeto arquitetônico e urbanístico.

Um mesmo lote pode receber:
- Uma única construção.
- Várias construções independentes.
- Construções separadas por pátios.
- Estacionamentos.
- Jardins e áreas permeáveis.
- Áreas de circulação interna.
- Combinações de usos e espaços abertos.

O sistema transforma uma área edificável em uma composição espacial coerente.

**Princípio central: o lote define onde se pode construir; o Lot Layout define como o espaço será ocupado; a construção representa aquilo que efetivamente existe.**

O Sistema 03 deve equilibrar liberdade de criação, regras urbanísticas, coerência arquitetônica, geometria válida e facilidade de utilização.

## 2. Limites de responsabilidade

O Sistema 03 não deve absorver responsabilidades dos demais sistemas.

| Domínio | Responsabilidade |
|---|---|
| Sistema 01 — Construções | Identidade, criação, existência, reforma, ampliação e demolição das edificações. |
| Sistema 02 — Parcelas | Geometria fundiária, limites, desmembramento, remembramento, identidade e relações entre parcelas. |
| Sistema 03 — Lot Layout | Organização espacial interna da parcela e implantação pretendida ou efetiva. |
| Sistema 04 — Mobilidade | Rede viária, circulação e mobilidade operacional. |
| Sistema 05 — Obras e Licenciamento | Aprovação, autorização e execução de intervenções conforme as regras aplicáveis. |
| Sistema 06 — Infraestrutura | Redes e serviços urbanos, incluindo suas relações com as construções e áreas ocupadas. |
| Sistema 07 — Impacto de Vizinhança | Avaliação dos efeitos territoriais e ambientais das intervenções. |
| Sistema 08 — Patrimônio e Preservação | Restrições e condições de preservação patrimonial. |
| Sistema 09 — Propriedade e Agentes Urbanos | Titularidade, direitos e relações entre agentes e imóveis. |
| Sistema 10 — Riscos e Desastres | Riscos territoriais e consequências de eventos adversos. |
| Sistema 11 — Histórico e Memória Urbana | Registro das transformações e da evolução da ocupação. |
| Sistema 12 — Eventos e Integração | Comunicação de mudanças relevantes entre domínios. |
| Sistema 13 — Simulação Multiescala | Resolução e representação da simulação em diferentes escalas. |

O Sistema 03 pode consultar informações desses domínios, mas não deve duplicar suas fontes de verdade.

Por exemplo:
- Uma restrição patrimonial pode limitar a implantação, mas sua definição pertence ao Sistema 08.
- Uma autorização pode ser necessária para construir, mas sua decisão pertence ao Sistema 05.
- A propriedade do terreno pode limitar quem pode realizar a intervenção, mas sua gestão pertence ao Sistema 09.
- A declividade pode influenciar a implantação, mas a fonte de altura pertence ao `ITerrain`.

## 3. Conceitos fundamentais

### 3.1 Lot

O lote operacional representa a geometria de implantação. A relação com a parcela cadastral permanece em estudo no Sistema 02.

Possui geometria, identidade e regras próprias. O Lot Layout é associado a esse lote, mas não substitui sua geometria fundiária.

### 3.2 Buildable Area

É a região na qual a implantação pode ocorrer depois da aplicação das regras de recuo, afastamento e demais restrições espaciais conhecidas.

Não deve ser confundida com:
- Área total do lote.
- Área construída.
- Área ocupada no solo.
- Área permeável.
- Área disponível para estacionamento.

A Buildable Area pode ser composta por mais de uma região geométrica, especialmente em lotes irregulares, com recuos especiais ou restrições internas.

### 3.3 LotLayout

É a composição espacial interna do lote.

Pode conter:
- `BuildingFootprint[]`
- `Courtyard[]`
- `ParkingArea[]`
- `LandscapeArea[]`
- `InternalCirculationArea[]`
- Outros tipos de área que venham a ser necessários.

O Lot Layout deve existir no Core, independentemente da apresentação visual.

### 3.4 BuildingFootprint

É a projeção horizontal de uma construção no terreno.

Define a área e a forma ocupada pela construção, mas não representa, isoladamente:
- Altura.
- Número de pavimentos.
- Estrutura.
- Materiais.
- Unidades internas.
- Ocupação residencial ou comercial.

Esses atributos pertencem ao Sistema 01 e aos domínios correspondentes.

Um footprint pode estar associado a uma construção existente ou representar uma implantação planejada ainda não executada.

### 3.5 Áreas abertas

São regiões que organizam o espaço sem representar uma edificação convencional.

| Tipo | Finalidade |
|---|---|
| `Courtyard` | Pátios internos e áreas de convivência. |
| `ParkingArea` | Estacionamento descoberto. |
| `LandscapeArea` | Jardins, vegetação e áreas paisagísticas. |
| `InternalCirculationArea` | Acessos, circulação de veículos e pedestres dentro do lote. |

Essas categorias podem evoluir, mas não devem ser confundidas com construções ou parcelas fundiárias independentes.

### 3.6 Implantação planejada e implantação existente

O sistema deve distinguir duas situações:

**Planejada:** a composição está sendo desenhada ou editada. Ainda não significa que as construções foram criadas ou que uma obra foi autorizada.

**Existente:** representa uma composição associada ao estado efetivo do território, com vínculos às construções existentes.

Uma prévia não pode modificar silenciosamente o mundo simulado.

---

## 4. Arquitetura: Core e apresentação

O Lot Layout possui geometria, regras e relações espaciais. Portanto, pertence ao Core.

A Unity é responsável pela apresentação e pela interação visual.

```text
Lot
 ├── LotId
 ├── Polygon
 ├── Frontages[]
 ├── BuildableArea
 └── LotLayout
      ├── BuildingFootprints[]
      │    ├── FootprintId
      │    ├── Geometry
      │    ├── ArchetypeReference
      │    ├── FacadeOrientation
      │    └── BuildingReference?
      │
      ├── Courtyards[]
      ├── ParkingAreas[]
      ├── LandscapeAreas[]
      └── InternalCirculationAreas[]
```

A estrutura é conceitual. Os nomes e os tipos definitivos devem ser compatibilizados com as classes já existentes no Core.

### 4.1 Independência da Unity

O Core deve conseguir:
- Criar um Lot Layout.
- Adicionar e remover footprints.
- Modificar suas geometrias.
- Validar a composição.
- Calcular áreas.
- Detectar sobreposições.
- Validar relações com a Buildable Area.
- Gerar sugestões determinísticas.
- Persistir e restaurar o layout.

Nenhuma dessas operações pode depender de nós, cenas, recursos ou APIs da Unity.

A Unity apresenta as geometrias, oferece ferramentas de desenho e mostra o resultado da validação.

#### 4.1.1 Compatibilidade com o lote operacional

Na Fase 2 inicial, o `LotLayout` pertence ao Core e se vincula diretamente ao `Lot` existente. A investigação sobre separar `Lot` e `Parcel` cabe ao [Sistema 02, seção 3.2](02-gestao-fundiaria-e-parcelas.md). O Sistema 03 deve funcionar sem exigir `Parcel`, criar um cadastro paralelo ou presumir equivalência permanente entre as duas entidades.

Uma eventual separação exige decisão arquitetural explícita, migração compatível com os saves e testes que demonstrem a continuidade das identidades e referências de layouts e elementos.

### 4.2 Identidade dos elementos

Cada elemento editável deve possuir identidade estável.

O sistema deverá distinguir:
- Identidade do lote.
- Identidade do layout.
- Identidade de cada footprint.
- Identidade de cada área aberta.
- Identidade da construção associada, quando existir.

Alterar a geometria de um footprint não deve criar automaticamente uma nova identidade.

A identidade de um footprint também não substitui o `BuildingId`: são entidades diferentes.

### 4.3 Versionamento

O modelo do Lot Layout deverá possuir versão de esquema para persistência.

Mudanças futuras na estrutura dos elementos, curvas, regras de validação ou referências a construções não podem tornar saves anteriores ilegíveis.

Migrações devem ser explícitas, testadas e preservar os dados que ainda tenham significado.

---

## 5. Geometria e representação espacial

### 5.1 Geometria em planta

O sistema utiliza a geometria horizontal em metros locais, compatível com o modelo do Core.

A representação geométrica deve continuar coerente com:
- `Polygon2`.
- Operações do Clipper2.
- Interseções.
- Diferenças.
- União de polígonos.
- Testes de contenção.
- Detecção de sobreposições.

O Clipper2 permanece como ferramenta de operações poligonais, não como fonte de verdade da geometria paramétrica original.

### 5.2 Segmentos retos e curvos

Um footprint deve admitir:
- Segmentos retos.
- Curvas Bézier.
- Arcos, caso sua adoção se mostre útil.
- Combinações de segmentos retos e curvos.

A representação paramétrica original deve ser preservada para edição.

Para cálculos de área, interseção, contenção e sobreposição, as curvas são discretizadas em polígonos.

A tolerância de discretização deve ser definida e consistente.

O sistema não deve substituir permanentemente a curva original por sua aproximação poligonal, pois isso prejudicaria futuras edições.

### 5.3 Precisão geométrica

O sistema deve observar as convenções de precisão já adotadas pelo Core.

- Dimensões expressas em metros.
- Coordenadas de trabalho em `double`.
- Conversão interna para as operações do Clipper2 conforme a convenção existente.
- Tolerâncias explícitas para validação.
- Nenhuma comparação de igualdade geométrica baseada em arredondamento visual.

Tolerâncias de discretização, área mínima e distância mínima devem ser configuráveis ou definidas tecnicamente após testes.

Não se deve introduzir um conjunto independente de tolerâncias que entre em conflito com o Sistema 02.

### 5.4 Geometria irregular

O sistema deve funcionar com lotes:
- Retangulares.
- Triangulares.
- Em L.
- Estreitos e profundos.
- Curvos.
- Irregulares.
- Com múltiplas frentes.
- Com regiões edificáveis separadas.

Um footprint retangular não pode ser imposto como solução universal.

O jogador deve conseguir criar edificações cuja geometria acompanhe as características do terreno.

### 5.5 Orientação de fachada

Cada `BuildingFootprint` pode possuir uma orientação de fachada própria.

A orientação pode referenciar:
- Uma frente específica do lote.
- Um trecho da frente.
- Um ponto de acesso.
- Uma direção explicitamente escolhida pelo jogador.

Em lotes de esquina, o jogador pode escolher a fachada principal ou utilizar mais de uma fachada.

Em lotes com frentes curvas, a orientação poderá acompanhar a curvatura ou utilizar uma referência principal.

A orientação de fachada não deve ser inferida exclusivamente pelo centroide do lote.

### 5.6 Relação com a geometria do terreno

O Lot Layout trabalha em planta.

A elevação e as características do relevo são consultadas por meio de `ITerrain`, conforme o ADR 0002.

O sistema não deve armazenar uma elevação fixa como verdade quando ela puder ser calculada a partir do terreno.

A implantação em encostas deverá considerar, nas fases correspondentes:
- Declividade.
- Diferença de cotas ao longo do footprint.
- Necessidade de corte e aterro.
- Embasamento.
- Contenções.
- Apoios em diferentes níveis.

O detalhamento construtivo dessas soluções pertence à evolução do Sistema 01 e às regras de construção.

**A geometria horizontal do footprint não deve ser confundida com a geometria tridimensional da edificação.**

---

## 6. Organização do espaço interno

### 6.1 Composição múltipla

Um lote não deve ser limitado a um único edifício.

O sistema precisa permitir:
- Uma construção isolada.
- Duas ou mais construções independentes.
- Construção principal e anexos.
- Edificações separadas por pátios.
- Edificações com estacionamento próprio.
- Composições mistas de áreas construídas e abertas.

Cada construção deve possuir seu próprio footprint e sua própria identidade no Sistema 01.

A relação entre as construções não deve ser representada como se fossem partes de uma única construção quando forem entidades físicas independentes.

### 6.2 Distribuição de áreas

O sistema deve calcular a distribuição espacial do lote.

Indicadores conceituais:
- Área total do lote.
- Área edificável.
- Área ocupada por footprints.
- Área de estacionamento.
- Área de circulação interna.
- Área paisagística.
- Área de pátios.
- Área não utilizada.
- Área permeável estimada, quando houver regra aplicável.

As categorias precisam ser tratadas com cuidado para evitar dupla contagem.

Por exemplo, uma área de paisagismo não pode ser somada novamente como área permeável se os indicadores representarem a mesma superfície.

A classificação das superfícies deve permitir que uma região possua atributos complementares sem duplicar sua geometria.

### 6.3 Áreas residuais

Nem toda parte do lote precisa ser ocupada por uma categoria explícita.

O sistema deve reconhecer regiões:
- Sem utilização definida.
- Reservadas para expansão.
- Não edificáveis.
- Incompatíveis com a implantação atual.
- Disponíveis para futura reorganização.

Não se deve preencher automaticamente todo espaço livre.

Espaços vazios podem ser intencionais e fazer parte da composição arquitetônica.

### 6.4 Acessos internos

O sistema deve permitir representar circulação interna entre:
- Rua e construção.
- Rua e estacionamento.
- Estacionamento e construção.
- Construções independentes.
- Áreas de serviço e carga.

A representação geométrica de uma circulação não significa que sua capacidade ou operação estejam simuladas.

A circulação de pedestres, veículos, serviços e emergência poderá ter exigências diferentes, conforme as regras aplicáveis.

O Sistema 04 poderá consumir informações de acesso quando a simulação operacional estiver disponível.

---

## 7. Regras de validação

A validação deve ser dividida em categorias. Uma única resposta genérica de "layout inválido" não é suficiente.

### 7.1 Validação geométrica

Verificar:
- Footprint inteiramente contido na região permitida.
- Ausência de sobreposição indevida entre footprints.
- Ausência de auto-interseção inválida.
- Geometrias fechadas e consistentes.
- Áreas positivas.
- Dimensões mínimas quando configuradas.
- Integridade dos limites.
- Relação entre áreas internas e o polígono do lote.

### 7.2 Validação fundiária

Consultar o Sistema 02 para identificar:
- Limites da parcela.
- Situação cadastral.
- Servidões.
- Restrições espaciais.
- Condições de acesso.
- Regras de parcelamento relevantes.

O Sistema 03 não deve alterar limites fundiários para fazer um footprint caber.

### 7.3 Validação urbanística

Quando houver regras disponíveis, verificar:
- Recuos.
- Afastamentos.
- Taxa de ocupação.
- Coeficiente de aproveitamento.
- Altura.
- Pavimentos.
- Área mínima.
- Área permeável.
- Restrições de uso.
- Regras específicas do pacote regional.

A ausência de uma regra não deve ser interpretada como aprovação automática.

O resultado da validação deve distinguir:
1. Regra conhecida e cumprida.
2. Regra conhecida e violada.
3. Regra não aplicável.
4. Regra não disponível.
5. Análise inconclusiva.

### 7.4 Validação de acesso

O sistema deve identificar se a composição possui acesso espacialmente válido.

Acesso pode envolver:
- Frente para via.
- Passagem compartilhada.
- Servidão.
- Circulação interna.
- Acesso de serviço.
- Acesso de emergência, quando exigido.

A existência de uma linha desenhada não comprova, por si só, a viabilidade operacional.

### 7.5 Validação de áreas abertas

O sistema deve verificar:
- Se as áreas abertas estão dentro do lote.
- Se não ocupam indevidamente footprints.
- Se as relações de circulação são coerentes.
- Se as categorias de superfície são compatíveis.
- Se existem conflitos entre áreas destinadas a usos diferentes.

### 7.6 Resultado estruturado

A validação deve retornar problemas identificáveis, em vez de apenas um booleano.

Conceitualmente:

```text
LayoutValidationResult
 ├── IsValid
 ├── Errors[]
 ├── Warnings[]
 ├── UnavailableRules[]
 ├── AffectedElements[]
 └── CalculatedMetrics
```

A estrutura definitiva deverá seguir os contratos do domínio.

Erros impeditivos devem ser diferenciados de alertas que permitem continuar com consequências conhecidas.

---

## 8. Edição e experiência do jogador

### 8.1 Princípio de interação

O jogador deve sentir que está organizando um terreno, não preenchendo um formulário técnico.

A edição deve ser visual, direta e previsível.

As ferramentas devem oferecer:
- Desenho de footprint.
- Edição de vértices.
- Edição de segmentos.
- Criação de curvas.
- Ajuste de dimensões.
- Rotação.
- Orientação de fachada.
- Divisão de áreas.
- Criação de pátios.
- Criação de estacionamentos.
- Criação de áreas paisagísticas.
- Sugestões automáticas.
- Prévia das alterações.

### 8.2 Modos de edição

O sistema pode oferecer modos de trabalho distintos:

**Implantação:** criar e organizar footprints.

**Áreas abertas:** desenhar pátios, jardins, estacionamentos e circulação.

**Ajuste:** modificar elementos existentes.

**Visualização:** inspecionar a composição e seus indicadores sem alterar os dados.

Os modos são uma proposta de organização da interface, não uma exigência de estrutura interna do Core.

### 8.3 Prévia transacional

Toda operação relevante deve possuir prévia antes da confirmação.

A prévia deve mostrar:
- Geometria proposta.
- Elementos afetados.
- Problemas encontrados.
- Áreas recalculadas.
- Regras violadas.
- Avisos.
- Consequências conhecidas.

O jogador deve poder cancelar sem modificar o estado atual.

A confirmação deve aplicar a operação de maneira atômica.

### 8.4 Edição não destrutiva

Alterar o Lot Layout não deve demolir automaticamente construções existentes.

A edição deve distinguir:
- Planejamento de um layout futuro.
- Ajuste de um layout existente.
- Alteração efetiva da implantação de uma construção.

Quando uma operação afetar um footprint associado a uma construção existente, o Sistema 03 deve solicitar o tratamento apropriado ao Sistema 01.

Não se deve deslocar uma construção existente silenciosamente.

A edição de áreas abertas que não afete construções pode seguir um fluxo independente, desde que as demais validações sejam cumpridas.

### 8.5 Undo e Redo

As operações de edição devem ser compatíveis com o mecanismo de comandos e reversão do Core.

O desfazer deve restaurar:
- Geometria anterior.
- Identidades dos elementos.
- Referências entre elementos.
- Indicadores calculados.
- Relações com construções.

A reversão técnica de uma edição não representa um acontecimento inverso dentro do mundo simulado.

O comportamento de histórico persistente e eventos já consolidados deve permanecer sob responsabilidade do Sistema 11 e da arquitetura transversal de eventos.

A política exata de Undo/Redo após o avanço da simulação deverá ser harmonizada com o modelo global de comandos e histórico.

---

## 9. Sugestão automática de ocupação

A sugestão automática é um dos recursos centrais do Sistema 03.

Ela deve reduzir o esforço de implantação sem retirar do jogador o controle da composição.

**Princípio: o sistema sugere uma solução plausível, não uma solução obrigatória.**

Na implementação básica, cada solicitação explícita atua em **um único lote selecionado**. A geração simultânea de todos os lotes da cidade ou região fica fora desse escopo.

### 9.1 Entradas da sugestão

A geração deve considerar:
- Geometria do lote.
- Buildable Area.
- Frentes disponíveis.
- Orientação das vias.
- Arquétipo pretendido.
- Uso previsto.
- Regras de zoneamento.
- Dimensões permitidas.
- Restrições espaciais.
- Áreas já ocupadas.
- Seed determinística da cidade.
- Preferências de composição do jogador, quando disponíveis.

### 9.2 Respeito à forma do lote

A sugestão deve considerar a geometria real da área edificável.

| Geometria | Possibilidade de implantação |
|---|---|
| Retangular | Footprint reto, alinhado à frente ou com orientação escolhida. |
| Em L | Footprint em L ou composição de edifícios menores com pátio. |
| Triangular | Footprint adaptado, parede diagonal ou composição de volumes menores. |
| Curva | Fachada curva ou segmentada acompanhando a frente. |
| Estreita e profunda | Construção alongada, com áreas abertas nas partes disponíveis. |
| Irregular | Composição adaptada aos limites e às regiões edificáveis. |

O algoritmo não deve ignorar a geometria do lote para produzir uma solução padronizada.

### 9.3 Contexto e arquétipo

A implantação deve refletir o arquétipo escolhido.

Exemplos:

| Arquétipo | Características possíveis |
|---|---|
| Single-Family Detached | Recuo frontal, quintal, garagem lateral ou anexa. |
| Duplex | Duas unidades, implantação compacta e acesso coerente. |
| Townhouse | Volumes estreitos, alinhamento e relação com unidades vizinhas. |
| Mid-Rise Apartment | Footprint compacto ou articulado, pátio e áreas de acesso. |
| Mixed-Use Mid-Rise | Frente comercial, acesso residencial e circulação diferenciada. |
| Industrial / Warehouse | Grande footprint, pátio de carga e circulação de serviço. |
| Civic / Institutional | Acessos públicos, áreas de serviço e espaços de circulação. |

Esses exemplos não determinam o catálogo definitivo de arquétipos.

### 9.4 Orientação da fachada

A sugestão deve respeitar as frentes disponíveis.

Em lotes com uma frente, essa frente tende a orientar a implantação.

Em lotes de esquina, o algoritmo pode:
- Utilizar uma fachada principal.
- Criar fachadas para duas vias.
- Considerar a largura e a importância das frentes, se as regras permitirem.

Em lotes com frentes curvas, a solução deve considerar a geometria da curva.

A sugestão não deve posicionar automaticamente a fachada principal de costas para a rua.

### 9.5 Variação determinística

Dez lotes semelhantes não devem produzir dez cópias idênticas.

A variação deve ocorrer na geometria da implantação, e não apenas na aparência da malha 3D.

Possíveis dimensões de variação:
- Dimensões do footprint.
- Recuos.
- Posição no lote.
- Orientação.
- Quantidade de volumes.
- Configuração de pátios.
- Distribuição de áreas abertas.

A variação deve respeitar as regras e os limites do lote.

A seed determinística da cidade deve ser a fonte de variação. O mesmo estado de entrada, a mesma seed, a mesma versão do algoritmo e a mesma versão das regras regionais devem reproduzir uma sugestão equivalente. Quando o jogador pede outra variação, a escolha da variação passa a integrar a entrada.

A implementação deve evitar chamadas aleatórias sem seed e resultados dependentes da ordem de execução não controlada.

### 9.6 Não sobrescrever decisões do jogador

Se o jogador editar manualmente uma implantação, a sugestão automática não poderá substituir seu trabalho silenciosamente.

A sugestão deve ser uma operação explícita.

O jogador pode:
- Aceitar.
- Ajustar.
- Rejeitar.
- Solicitar outra variação.
- Voltar à composição anterior.

### 9.7 Qualidade da sugestão

A sugestão automática deve ser avaliada por:
- Validade geométrica.
- Conformidade com regras disponíveis.
- Aproveitamento coerente do lote.
- Orientação de fachada.
- Diversidade plausível.
- Coerência com o arquétipo.
- Qualidade visual.
- Facilidade de edição posterior.

Não se deve otimizar apenas a área construída. Uma implantação que maximiza a ocupação pode produzir um resultado urbano ruim.

### 9.8 Geração sob demanda

1. Ler o lote selecionado e as entradas da seção 9.1.
2. Gerar a sugestão determinística e validar a composição.
3. Mostrar a prévia sem alterar o layout ativo.
4. Permitir aceitar, ajustar ou rejeitar. Revalidar os ajustes antes da confirmação.
5. Persistir a geometria aceita no `LotLayout`. Rejeitar ou cancelar mantém a composição anterior.

Se o processamento ultrapassar **100 ms**, a interface deve indicar que a geração continua e permanecer responsiva. Esse limiar define quando informar o jogador. A duração total depende do lote e da complexidade da composição.

---

## 10. Relação com construções e ciclo de vida

### 10.1 Criação de uma construção

Um footprint planejado não é automaticamente uma construção existente.

A criação efetiva deve passar pelo fluxo correspondente do Sistema 01.

O processo conceitual é:

1. O jogador cria ou aceita um footprint.
2. O Sistema 03 valida a implantação.
3. As regras aplicáveis são consultadas.
4. O Sistema 05 participa quando houver necessidade de autorização ou execução de obra.
5. O Sistema 01 cria a construção e atribui seu `BuildingId`.
6. O footprint passa a possuir referência à construção existente.
7. O layout atualizado é persistido.

A ordem definitiva depende do fluxo de execução e licenciamento das fases correspondentes.

### 10.2 Múltiplos edifícios

Cada edifício independente deve possuir:
- Um footprint próprio.
- Um `BuildingId` próprio.
- Relação com o lote.
- Identidade independente.

Uma composição arquitetônica visualmente conectada não significa necessariamente uma única entidade física. A classificação deve seguir a definição do Sistema 01.

### 10.3 Alteração de footprint existente

Quando o jogador altera o footprint associado a uma construção:
- A mudança deve ser identificada como intervenção física.
- O Sistema 01 deve determinar se a operação é reforma, ampliação ou outra transformação.
- A identidade da construção deve seguir as regras do Sistema 01.
- As regras urbanísticas devem ser reavaliadas.
- O sistema não deve substituir a construção por uma nova entidade sem decisão explícita.

### 10.4 Demolição

Quando uma construção é demolida:
- O `BuildingId` deixa de representar uma construção ativa.
- O footprint correspondente não pode continuar sendo tratado como construção existente.
- A área pode ficar disponível para nova organização.
- O histórico da construção não deve ser apagado.

Na proposta, demolir a construção mantém o `BuildingFootprint` no `LotLayout` como geometria planejada, com `BuildingReference = null`. O jogador pode reutilizar o contorno, modificá-lo, tomá-lo como referência ou excluí-lo e desenhar outro.

| Situação | BuildingReference | Significado |
|---|---|---|
| Construção existente | Referência válida | Footprint associado a uma construção ativa. |
| Construção demolida | `null` | Geometria preservada como implantação planejada. |
| Implantação ainda não construída | `null` | Footprint planejado sem construção associada. |
| Footprint removido | Não aplicável | Elemento excluído da composição ativa. |

O valor nulo indica ausência de vínculo ativo. Ele não permite concluir se já houve uma construção no local. A memória histórica cabe ao Sistema 11. O Sistema 01 encerra a existência física da construção e o Sistema 03 limpa a referência na mesma transação. Em caso de falha, ambos retornam ao estado anterior. Desfazer recupera o vínculo e o identificador originais.

### 10.5 Reconstrução

A reconstrução cria uma nova construção, conforme o Sistema 01.

O novo footprint pode ser:
- Reaproveitado geometricamente.
- Redesenhado.
- Adaptado à geometria atual.
- Gerado por sugestão automática.

O Sistema 01 cria um novo `BuildingId`, mesmo quando o jogador reutiliza a geometria. A nova associação só passa a valer após a criação da construção. Para transformações do lote, ver a seção 14.2.

---

## 11. Relação com acesso e mobilidade

**Perder acesso não destrói a ocupação.**

Essa regra já consta na especificação atual de Lot Layout e deve ser preservada.

Se uma via for alterada e o lote perder acesso:
- O lote continua existindo.
- O Lot Layout continua existindo.
- Os footprints continuam geometricamente preservados.
- As construções não são demolidas automaticamente.
- O sistema registra a condição de acesso comprometido.
- Operações dependentes de acesso podem ser bloqueadas ou suspensas.
- O jogador recebe informação clara e pode corrigir a situação.

A perda de acesso pode afetar:
- Novas construções.
- Novas ocupações.
- Serviços.
- Circulação.
- Operações de emergência.
- Atividades econômicas.

Essas consequências devem ser calculadas pelos sistemas responsáveis.

O Sistema 03 registra a organização espacial e fornece informações sobre os acessos internos. O Sistema 04 determina as condições operacionais da mobilidade.

---

## 12. Relação com terreno, relevo e implantação 3D

### 12.1 Fonte de altura

O Sistema 03 não cria um sistema próprio de terreno.

A elevação deve ser consultada por meio de `ITerrain`, respeitando o ADR 0002.

O modelo continua sendo:
- Planta em 2D.
- Perfil de altura consultado separadamente.
- Geometria horizontal preservada.
- Apresentação tridimensional na Unity.

### 12.2 Footprint sobre terreno inclinado

O mesmo footprint horizontal pode atravessar cotas diferentes.

A visualização 3D deve permitir compreender:
- Inclinação do terreno.
- Diferença de nível entre fachadas.
- Relação entre construção e terreno.
- Necessidade de embasamento.
- Possíveis intervenções no solo.

### 12.3 Corte e aterro

A representação de corte e aterro deve ser tratada como uma intervenção física, não como uma simples alteração visual do terreno.

O sistema poderá fornecer informações sobre a região de implantação, mas a definição de execução e seus custos pertence aos domínios correspondentes.

### 12.4 Qualidade visual

O footprint precisa ser suficiente para gerar construções não ortogonais.

A malha 3D deve acompanhar:
- Paredes diagonais.
- Fachadas curvas.
- Volumes articulados.
- Geometrias irregulares.

A geração procedural não pode pressupor que toda construção é um prisma retangular.

Detalhes como varandas, marquises, interiores e materiais sofisticados podem evoluir depois que a geometria estrutural estiver comprovada.

---

## 13. Persistência e histórico

O Lot Layout deve ser salvo como parte do estado territorial.

A persistência deve considerar:
- Identidade do layout.
- Identidade do lote associado.
- Geometria paramétrica.
- Geometria discretizada ou dados suficientes para regenerá-la de maneira determinística.
- Tipos de áreas.
- Referências aos footprints.
- Referências às construções existentes.
- Orientações de fachada.
- Seed e versão do algoritmo de sugestão, quando aplicável.
- Versão do esquema.

O save não deve depender da execução de uma nova sugestão automática para reconstruir o layout.

**A geometria aceita pelo jogador é parte do estado persistente do mundo.** Abrir o lote, recarregar a cidade, carregar um save ou voltar à edição deve restaurar esse estado. Seed e versões servem à rastreabilidade. Uma nova versão do gerador não pode alterar layouts salvos. Recriar uma discretização derivada da curva persistida é diferente de gerar outra implantação.

O histórico de transformações relevantes deve ser integrado ao Sistema 11.

Exemplos:
- Construção implantada.
- Footprint alterado.
- Pátio criado.
- Estacionamento reorganizado.
- Área paisagística modificada.
- Construção demolida.
- Nova construção implantada.

Nem toda edição de vértice precisa virar um evento histórico do mundo. A granularidade histórica deve ser definida conforme a relevância da transformação e o modelo de eventos.

---

## 14. Integração com os 13 sistemas

| Sistema | Integração com o Sistema 03 |
|---|---|
| 01 — Construções | Recebe e atualiza footprints associados às edificações. |
| 02 — Parcelas | Consulta limites, geometria, frentes, restrições e Buildable Area. |
| 03 — Lot Layout | Mantém a composição espacial interna da parcela. |
| 04 — Mobilidade | Fornece acessos internos e relações espaciais relevantes para circulação. |
| 05 — Obras e Licenciamento | Fornece a implantação pretendida para análise, autorização e execução. |
| 06 — Infraestrutura | Permite identificar áreas ocupadas e necessidades espaciais relacionadas às redes. |
| 07 — Impacto de Vizinhança | Fornece localização, footprint e composição espacial para avaliações. |
| 08 — Patrimônio e Preservação | Consulta restrições patrimoniais e de entorno. |
| 09 — Propriedade e Agentes Urbanos | Consulta relações de propriedade e direitos quando necessários. |
| 10 — Riscos e Desastres | Fornece a localização das construções e áreas para análise de exposição. |
| 11 — Histórico e Memória Urbana | Registra transformações relevantes da implantação. |
| 12 — Eventos e Integração | Publica alterações relevantes para os domínios interessados. |
| 13 — Simulação Multiescala | Fornece composição espacial e referências necessárias à simulação em diferentes escalas. |

### 14.1 Fluxo de dependências

O Sistema 03 não deve ser o centro de todas as operações urbanas.

Ele fornece uma composição espacial que outros sistemas consomem.

Exemplo:

```text
Sistema 02
   │
   ├── Limites do lote
   ├── Frentes
   └── Buildable Area
          │
          ▼
      Sistema 03
          │
          ├── BuildingFootprints
          ├── Courtyards
          ├── ParkingAreas
          └── LandscapeAreas
                 │
        ┌────────┼─────────┐
        ▼        ▼         ▼
    Sistema 01 Sistema 05 Sistema 06
    Construção Licença    Infraestrutura
        │        │         │
        └────────┼─────────┘
                 ▼
        Sistemas de avaliação,
        simulação e histórico
```

As dependências devem ser implementadas por contratos claros, sem acoplamento circular entre projetos.

### 14.2 Transformações fundiárias e compatibilidade

A composição básica considera lotes estáveis. A evolução posterior abrange deslocamento integral, desmembramento, remembramento, reparcelamento e alterações relevantes de limites. O Sistema 02 identifica as parcelas envolvidas, o Sistema 03 trata a composição e o Sistema 01 responde pelas construções.

**Decisão D-01 (aprovada em 12/12/2026).** Em operações fundiárias vale a preservação condicionada à compatibilidade ([Sistema 01, seção 4.2](01-ciclo-de-vida-das-construcoes.md); [Sistema 02, seção 7.3](02-gestao-fundiaria-e-parcelas.md)). Uma construção compatível com uma parcela sucessora é preservada, e o footprint associado passa ao layout dessa parcela com a mesma referência à construção. Uma construção incompatível exige solução explícita do jogador. Transferir geometria planejada entre layouts continua não decidindo, por si só, a permanência de um edifício físico: quem decide é a verificação de compatibilidade do Sistema 01.

#### 14.2.1. Deslocamento integral do lote

Quando um lote for deslocado:

1. O `LotLayout` deverá acompanhar a transformação espacial do lote.
2. Os footprints deverão preservar sua geometria relativa à composição, conforme a transformação aplicada.
3. A regra vigente do Sistema 01 para construções em lotes deslocados deverá ser respeitada.
4. No deslocamento integral de lote construído, a demolição exige confirmação explícita mesmo que o prédio ainda caiba. Os footprints correspondentes deverão passar ao estado planejado, com `BuildingReference = null`.
5. Nenhuma construção existente poderá ser deslocada silenciosamente pelo Sistema 03.

A operação deverá manter a consistência entre lote, layout, footprints e referências às construções.

#### 14.2.2. Desmembramento

Quando um lote com `LotLayout` for dividido:

- O layout original deverá ser considerado na operação.
- Footprints integralmente contidos em uma das novas áreas poderão ser candidatos à transferência para o layout correspondente.
- Áreas abertas e demais elementos deverão ser avaliados de acordo com suas geometrias e relações espaciais.
- Elementos que cruzem a nova divisa exigirão tratamento explícito.

Um footprint que atravesse uma nova divisa não deverá ser recortado automaticamente como se isso preservasse a construção original.

O tratamento poderá envolver:
- Manter a implantação associada a uma unidade operacional específica, se o modelo permitir.
- Redesenhar a implantação.
- Reorganizar os layouts resultantes.
- Solicitar decisão do jogador.

A preservação ou demolição da construção segue a decisão D-01 (seção 14.2). O tratamento dos elementos de layout que cruzam a nova divisa ainda depende da resolução das relações entre `Lot`, `Parcel` e construções.

#### 14.2.3. Remembramento

Quando dois ou mais lotes forem unidos:

- Os layouts de origem deverão ser identificados.
- Os footprints e áreas abertas deverão ser considerados na composição resultante.
- A geometria relativa dos elementos deverá ser preservada quando possível.
- Sobreposições e conflitos deverão ser apresentados ao jogador.
- Nenhum elemento deverá ser descartado silenciosamente.

Quando houver sobreposição entre elementos, a operação deverá apresentar as alternativas disponíveis e exigir uma solução válida antes da confirmação.

#### 14.2.4. Reparcelamento

O reparcelamento poderá combinar deslocamento, divisão, união e reorganização de geometrias.

Deverá considerar todos os layouts e elementos afetados, sem executar transformações parciais.

A operação deverá ser transacional e apresentar previamente:
- Lotes afetados.
- Layouts afetados.
- Footprints preservados.
- Footprints que exigem reorganização.
- Referências às construções afetadas.
- Conflitos geométricos.
- Elementos que não podem ser transferidos automaticamente.

#### 14.2.5 Alterações de limites e integração com o editor

Ao editar limites, revalidar contenção, recuos, acessos e relações internas dos elementos atingidos. A prévia mostra os conflitos. Uma operação sem solução válida deve ser recusada sem perda de geometria. A tolerância do Editor de precisão para a área edificável não substitui essa análise.

A integração com o editor deve respeitar D-01. Lote, layout, footprints e vínculos devem mudar juntos ou permanecer intactos. Ao desfazer ou refazer, restaurar o conjunto correspondente. O mesmo contrato se aplica às futuras operações de divisão, união e reparcelamento.

---

## 15. Regras regionais e pacotes

O Core deve oferecer os mecanismos genéricos de geometria, composição e validação.

Os pacotes regionais fornecem as regras específicas de cada contexto.

Podem incluir:
- Recuos.
- Afastamentos.
- Taxa de ocupação.
- Coeficiente de aproveitamento.
- Altura máxima.
- Pavimentos.
- Áreas mínimas.
- Permeabilidade.
- Tipologias construtivas.
- Regras de implantação.
- Restrições ambientais.
- Regras patrimoniais.

A arquitetura deve permitir que regiões diferentes tenham regras diferentes sem criar condicionais específicas de país dentro do Core.

### 15.1 Prioridade regional inicial

O pacote inicial do projeto é o dos Estados Unidos, conforme a decisão regional já registrada.

As regras devem ser fornecidas pelo pacote regional, e não codificadas como pressupostos universais.

O sistema deve admitir regras ausentes sem inventar valores.

### 15.2 Arquétipos regionais

Os arquétipos podem variar entre regiões.

Exemplos de famílias de construção:
- Single-Family Detached.
- Duplex.
- Townhouse.
- Apartment Building.
- Mixed-Use.
- Commercial.
- Industrial.
- Civic / Institutional.

Essas categorias são referências iniciais, não um catálogo fechado.

A definição de quais arquétipos existem, suas características e suas regras de implantação deve pertencer aos dados regionais e aos modelos de construção correspondentes.

---

## 16. Desempenho e escalabilidade

O Sistema 03 deve suportar lotes com diferentes complexidades geométricas e quantidades de elementos.

O desempenho deve ser avaliado separadamente para:
- Edição interativa.
- Validação geométrica.
- Sugestão automática.
- Renderização.
- Persistência.
- Carregamento de regiões.

### 16.1 Validação seletiva

Uma pequena alteração não deve exigir a reconstrução e validação integral de toda a cidade.

O sistema deve identificar:
- Elementos modificados.
- Áreas afetadas.
- Regras dependentes.
- Relações que precisam ser recalculadas.

A invalidação deve ser seletiva.

### 16.2 Índices espaciais

O sistema pode aproveitar os índices espaciais existentes no Core para localizar elementos candidatos a interseção e conflito.

O índice espacial reduz o conjunto de candidatos, mas não substitui a validação geométrica exata.

### 16.3 Curvas e discretização

A discretização de curvas deve equilibrar:
- Precisão geométrica.
- Qualidade visual.
- Custo de cálculo.
- Quantidade de vértices.
- Memória.

O sistema deve evitar discretizações excessivamente densas sem necessidade.

### 16.4 Separação entre simulação e renderização

O Lot Layout não deve depender da câmera ou da taxa de quadros.

A câmera pode controlar a apresentação e o nível de detalhe visual, mas não pode modificar a composição espacial ou a lógica de validação.

Os dados geométricos e as regras devem permanecer consistentes independentemente da distância de visualização.

Os critérios numéricos de desempenho devem ser estabelecidos por benchmark, em conjunto com as diretrizes do ADR 0003.

---

## 17. Evolução por fases

### Fase 1 — Fundação geométrica

Não implementar o Lot Layout nesta fase.

A Fase 1 permanece protegida.

O editor de precisão não deve ser alterado por causa deste documento.

A validação das frentes pertence ao domínio de lotes. O layout deve consumir o resultado sem duplicar as regras.

### Fase 2 — Lot Layout funcional

Escopo principal:

- Modelo de dados no Core.
- Associação entre lote e Lot Layout.
- `BuildingFootprint`.
- `Courtyard`.
- `ParkingArea`.
- `LandscapeArea`.
- `InternalCirculationArea`, conforme necessidade.
- Geometria reta e curva.
- Discretização de curvas.
- Validação de contenção.
- Validação de sobreposição.
- Orientação de fachada.
- Ferramentas de edição na Unity.
- Prévia transacional.
- Sugestão automática.
- Variação determinística.
- Persistência.
- Integração com o Sistema 01.

A Fase 2 deve provar que um lote irregular pode receber uma composição arquitetônica coerente, com mais de um volume e áreas abertas.

#### Ordem de trabalho proposta

1. Modelo básico de dados.
2. Geometria e edição de footprints.
3. Áreas abertas.
4. Validação geométrica.
5. Orientação de fachada.
6. Associação com construções.
7. Persistência.
8. Sugestão automática básica e determinística.
9. Integração com o terreno e a apresentação 3D.
10. Refinamentos posteriores.

A base deve funcionar e ser testada com lotes estáveis antes dos refinamentos avançados. “Fase 2+” indica apenas a sequência de trabalho para as operações da seção 14.2. A expressão não cria uma fase oficial. O [plano estratégico](../00-plano-estrategico.md) continua regendo o cronograma.

#### Refinamentos sem fase própria

Possíveis evoluções:
- Sugestões mais sofisticadas.
- Regras mais completas de implantação.
- Ferramentas de alinhamento.
- Ajustes avançados de curvas.
- Melhorias de usabilidade.
- Composições arquitetônicas complexas.

A indicação anterior de “Fase 2.5” era provisória. Só os refinamentos indispensáveis ao aceite básico entram na Fase 2. Os demais ficam no backlog para avaliação em etapa oficial posterior. Criar uma fase própria requer decisão explícita, escopo e critérios de aceite. A Fase 3 mantém o foco na simulação agregada.

### Fase 3 — Simulação agregada

O Lot Layout passa a fornecer informações espaciais para:
- Capacidade construída.
- Distribuição de usos.
- Áreas de estacionamento.
- Áreas abertas.
- Indicadores territoriais.
- Relações com atividades econômicas.
- Avaliações agregadas de ocupação.

O Sistema 03 não deve assumir a simulação econômica, populacional ou de mobilidade.

### Fase 3.5 — Terreno real

O sistema deve funcionar com `HeightfieldTerrain`.

A implantação deverá consultar o relevo real e fornecer as informações espaciais necessárias para a construção sobre o terreno.

O pipeline geográfico continua pertencendo ao projeto `Urbanworks.Geo`, conforme o ADR 0002.

### Fase 5 — Ocupação detalhada

O Lot Layout poderá fornecer contexto espacial para:
- Famílias.
- Unidades habitacionais.
- Estabelecimentos.
- Relações de acesso.
- Distribuição interna de atividades.
- Ocupação detalhada das construções.

A distribuição de pessoas e atividades não deve ser responsabilidade do Sistema 03.

### Fase 6 ou polimento posterior

Possíveis recursos:
- Varandas.
- Sacadas.
- Marquises.
- Detalhes arquitetônicos.
- Materiais mais sofisticados.
- Fachadas mais complexas.
- Interiores visíveis, caso sejam úteis ao produto.

A prioridade é provar a geometria e a implantação antes de investir intensamente nesses detalhes.

---

## 18. Invariantes arquiteturais

As seguintes regras devem ser preservadas durante a implementação:

1. O Lot Layout pertence ao Core.
2. A Unity não é fonte de verdade da composição.
3. Lote, layout, footprint e construção são entidades distintas.
4. Um footprint planejado não é automaticamente uma construção existente.
5. Uma construção independente possui identidade própria no Sistema 01.
6. Alterar o layout não altera automaticamente os limites fundiários.
7. O sistema deve aceitar geometrias irregulares.
8. Curvas paramétricas devem ser preservadas para edição.
9. Operações poligonais podem utilizar discretização controlada.
10. A fachada pode possuir orientação própria.
11. Um lote pode possuir múltiplos edifícios.
12. Espaços vazios podem ser intencionais.
13. Perder acesso não apaga nem demole a ocupação.
14. A edição deve oferecer prévia e cancelamento.
15. A sugestão automática nunca substitui silenciosamente a decisão do jogador.
16. A variação procedural deve ser determinística.
17. O save preserva a implantação efetivamente aceita.
18. O relevo é consultado por `ITerrain`.
19. A câmera nunca determina a lógica do sistema.
20. Regras regionais não devem contaminar o Core.
21. A validação deve distinguir erro, alerta e regra indisponível.
22. Alterações de construções existentes devem respeitar o Sistema 01.
23. O histórico persistente não deve ser confundido com Undo/Redo técnico.
24. Nenhuma mudança deste documento autoriza alterar o editor de precisão da Fase 1.
25. A base opera com `Lot` sem exigir `Parcel`.
26. Demolir mantém o footprint planejado sem vínculo ativo. Só a exclusão explícita remove o elemento.
27. Transformações fundiárias preservam a consistência de todos os layouts afetados e expõem conflitos de divisa.
28. A geração básica atua por solicitação em um lote por operação. A interface informa processamento acima de 100 ms.

---

## 19. Critérios de aceite conceituais

O Sistema 03 estará conceitualmente completo quando a implementação demonstrar:

### Geometria

- Um lote retangular recebe um footprint válido.
- Um lote triangular recebe uma implantação que respeita seu formato.
- Um lote em L permite composição com volumes e pátio.
- Um lote curvo permite fachada curva ou segmentada.
- Um footprint fora da região permitida é recusado.
- Sobreposições indevidas são identificadas.

### Composição

- Um lote aceita múltiplos edifícios independentes.
- Um lote aceita pátio, estacionamento e jardim.
- Áreas livres não precisam ser preenchidas.
- Indicadores de área não apresentam dupla contagem.

### Orientação

- A fachada pode ser orientada para uma frente específica.
- Lotes de esquina permitem escolhas coerentes.
- A sugestão automática não posiciona a fachada principal de costas para a rua sem justificativa.

### Sugestão automática

- Dez lotes equivalentes podem gerar composições diferentes.
- As sugestões respeitam as geometrias.
- Arquétipos diferentes produzem implantações coerentes com seus usos.
- Com entradas, seed e versões de algoritmo e regras regionais iguais, a sugestão é equivalente.
- Cada solicitação processa apenas o lote escolhido. Acima de 100 ms, a interface indica o processamento sem congelar.
- Uma edição manual não é sobrescrita.

### Integração

- Um footprint pode ser associado a uma construção do Sistema 01.
- O layout funciona com o `Lot` operacional sem exigir `Parcel`.
- A demolição mantém o footprint planejado com `BuildingReference = null`. Reconstruir sobre o contorno atribui um novo `BuildingId`.
- Na evolução da seção 14.2, o deslocamento transforma a composição. Divisão, união e reparcelamento sinalizam elementos que cruzam divisas e não descartam footprints silenciosamente.
- A alteração de um lote não desloca automaticamente uma construção.
- A perda de acesso preserva o layout.
- O Sistema 02 continua sendo a fonte de verdade dos limites fundiários.

### Persistência

- Após salvar, fechar e reabrir, a geometria aceita permanece idêntica mesmo com uma versão nova do gerador.
- Identidades são preservadas.
- Curvas mantêm sua representação editável.
- Versões anteriores possuem caminho de migração definido.

### Experiência

- O jogador visualiza a prévia.
- Pode cancelar sem alterar o estado.
- Pode desfazer e refazer operações.
- Recebe explicações sobre erros e restrições.
- Não precisa compreender detalhes técnicos de geometria para organizar uma implantação básica.

---

## 20. Questões abertas para revisão

As questões abaixo não devem ser resolvidas por suposição durante a implementação.

| Questão | Ponto a decidir |
|---|---|
| Um lote poderá ter vários layouts alternativos salvos? | Definir se o jogador mantém versões ou apenas uma composição ativa e uma prévia. |
| Como representar anexos? | Definir quando um volume é uma construção independente e quando pertence à construção principal. |
| Qual é o limite de footprints por lote? | Medir desempenho e necessidade de produto antes de estabelecer limites. |
| Qual será a tolerância de discretização das curvas? | Definir por testes geométricos e visuais. |
| Quais ferramentas de curva entram na Fase 2? | Bézier é prevista; arcos e ferramentas adicionais dependem da avaliação. |
| Como representar áreas com usos sobrepostos? | Definir a semântica de atributos complementares sem dupla contagem. |
| Como lidar com áreas permeáveis? | Definir se serão atributos de superfície ou categorias geométricas próprias. |
| Como tratar acessos compartilhados entre lotes? | Harmonizar com Sistema 02, Sistema 04 e servidões. |
| Como classificar anexos e garagens? | Harmonizar com o catálogo de construções e arquétipos. |
| Como priorizar múltiplas frentes? | Definir critérios configuráveis e escolha manual. |
| Como sugerir layouts para terrenos inclinados? | Evoluir após os testes de relevo da Fase 2. |
| Como lidar com regras urbanísticas incompletas? | Definir o comportamento de avisos e operações inconclusivas. |
| Como versionar sugestões automáticas? | Definir quais metadados de versão e reprodução guardar junto à geometria aceita. |
| Como editar layouts após ocupação? | Harmonizar com Sistemas 01, 05, 09 e 11. |
| Como permitir expansão de uma construção? | Harmonizar o fluxo com a identidade e o ciclo de vida do Sistema 01. |

Essas questões podem ser resolvidas progressivamente, mas as decisões que afetam o modelo de dados devem ser registradas antes da implementação correspondente.

---

## 21. Diretriz final

O Sistema 03 não deve transformar a cidade em uma coleção de lotes preenchidos por edifícios padronizados.

Ele deve permitir que cada parcela tenha uma organização espacial própria, com construções, áreas abertas, circulação e características arquitetônicas coerentes com sua forma e contexto.

O jogador precisa ter liberdade para criar, enquanto o sistema garante que a composição respeite as regras geométricas e urbanísticas conhecidas.

**O Sistema 02 define a parcela. O Sistema 03 organiza sua ocupação. O Sistema 01 transforma os footprints em construções que passam a existir no mundo.**

A composição espacial continua editável e persistente mesmo sem construções físicas associadas. O jogador controla a geração e a reutilização das implantações. A proposta preserva a decisão pendente entre os Sistemas 01 e 02.
