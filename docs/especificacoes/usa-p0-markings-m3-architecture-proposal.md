# Urbanworks — M3: proposta arquitetural do resolvedor semântico e do USA Pack

**Situação:** contrato arquitetural com as decisões A e B **aprovadas** (14/12/2026; §13). Falta a aprovação definitiva dos nomes de arquivo (§13.2). Nenhum código, dado de pacote, ADR ou persistência foi alterado. A implementação só começa depois da aprovação do responsável.

**Base:**
- [especificação de implementação USA P0](usa-p0-markings-implementation-spec.md), com M1 e M2 encerrados;
- [catálogo USA P0, v0.4](../produto/usa-p0-road-elements-catalog.md);
- [ADR 0007](../decisoes/0007-regras-regionais-e-jurisdicao.md) e [ADR 0004](../decisoes/0004-pacote-usa.md);
- [05 — pacotes regionais](../produto/infraestrutura/05-pacotes-regionais.md).

**Local:** fica em `docs/especificacoes/`, como pedido, ao lado da especificação de implementação. É a pasta das especificações técnicas, e não há outra convenção para propostas de marco.

## 1. Diagnóstico da arquitetura atual

### 1.1. Estado do código (após o M2)

| Camada | O que existe | Observação |
|---|---|---|
| Domain | `StrokePattern`, `StrokeSpec`, `StrokeGroup` (M1); `MarkingState`, `BoundaryRef`, `ResolvedMarking` (M2); `BoundaryContext` com `LeftKind`, `RightKind`, `Flow`, `MedianEdge`; `DividerPlacement` | `MedianEdge` decide posicionamento dentro do Domain: é o acoplamento herdado (§7) |
| Application | `MarkingCatalog` (esquema 1), `RegionalRules` (seleção por tipo de banda + fluxo + ID de perfil), `MarkingResolver` (adaptador: só `Drawn` ou nada; transição por metade) | Nenhum conceito de função, aparência nomeada, condição de aplicação ou dado declarado |
| Client | `StripBuffers` e `TransitionLines` desenham só resultados `Drawn`. `SketchView` carrega `packs/usa/markings.json` e `packs/usa/roads.json` por caminho fixo. | O cliente não decide mais a aplicação |
| Testes | Checagens .NET (M1, M2, U04.3a–d) e sondas de malha e GPU na cópia isolada | Não há teste de estados não `Drawn` em uso real, porque eles ainda não são produzidos |

### 1.2. Divergências entre a documentação e o repositório

Estes pontos ficam registrados aqui, sem correção.

1. **O manifesto existe, mas a Unity não o lê.** `packs/usa/pack.json` (`schemaVersion` 1, lista de `files`) é o manifesto da ADR 0004. O código Unity não o lê: nenhum arquivo C# referencia `pack.json`, e o `PackLoader` era da base Godot (ADR 0007 §1.1).
2. **O manifesto não lista o `markings.json`.** A lista `files` tem `roads`, `zoning`, `classes`, `buildings`, `taxTable` e `subdivisions`.
3. **Os `states/*.json` só têm dados fiscais.** Pela ADR 0007, a camada de jurisdição de sinalização entraria ali, mas hoje não há nenhuma propriedade de sinalização nesses arquivos, e `generic.json` não vale para regras viárias (ADR 0007 §1.2).
4. **Três sistemas de identificadores de fonte.**
   - O esquema 1 guarda a fonte como **texto livre** (`"MUTCD 11th ed. rev. 1 §§3A.04, 3B.06.01–05"`).
   - A matriz de referências usa IDs (`US.FHWA.MUTCD.11`, `US.FHWA.MUTCD.11.R1`, `US.TX.TMUTCD.2025`).
   - O catálogo usa rótulos locais (F1–F9, T1–T3).

   Nenhum dos três está ligado aos outros por dado.
5. **Os estados do esquema 1 não registram verificação.** O esquema tem `ruleStatus`/`widthStatus`/`patternStatus` (`standard`/`guidance`/`option`/`dev-default`), mas nada indica se a fonte foi conferida. A regra da arterial indivisa está como `standard`, enquanto o catálogo §2.5 a classifica como **Unverified**.
6. **O `.R1` da matriz ainda não está conferido.** A matriz trata a Revisão 1 do MUTCD como "conteúdo da Parte 3 não verificado". O catálogo v0.4 §5 cita páginas da rev. 1 para F1–F9, com conferências pendentes em parte delas. As duas fontes precisam ser conciliadas antes de qualquer status ser promovido.
7. **`BoundaryContext.FromBands(..., reverseDirections)`:** o sinal é usado na leitura das transições para o canteiro. Na proposta, passa a ser parte do cálculo dos fatos, sem significado de regra.

## 2. Decisão A — onde vivem as funções semânticas

| Critério | A. Vocabulário no motor | B. Só nos pacotes (opaco) | C. Híbrido |
|---|---|---|---|
| Outros países | Fraco: a lista no código tende a refletir o caso americano (UK e JP têm marcas sem equivalente direto) | Forte | Forte |
| Compatibilidade entre pacotes | Forte | Fraca: cada pacote inventa IDs, e uma decisão declarada (`Disabled` de linha central) não se transfere entre pacotes | Forte para o vocabulário comum; extensões ficam com namespace próprio |
| Extensibilidade | Exige código a cada função nova | Livre | Livre, com namespace |
| Validação | Em compilação | Fraca: qualquer string vale | Por esquema: função existente, predicado sobre fatos conhecidos |
| Manutenção | O motor muda junto com o catálogo | Duplicação entre pacotes | Vocabulário comum mantido pelo projeto; regras por pacote |
| Versionamento | Junto com o código | Por pacote | Vocabulário comum versionado, pacotes declaram compatibilidade |
| Pacotes comunitários | Limitados às funções do motor | Livres, sem coerência | Livres, com coerência mínima |
| Acoplamento Domain × legislação | **Alto:** o Domain passaria a conhecer "linha central" e "bordo", contra a ADR 0007 §2.1 e §2.3 (o motor descreve fatos, nunca obrigações) | Nenhum | Nenhum, se o Domain não tiver a lista |

**Arquitetura real que pesa na decisão.**
- O Domain já trata alguns tipos de banda como texto conhecido (`Sidewalk`, `TravelLane`, `Median`). É um vocabulário de **fatos**, não de **significados**.
- O contrato do M2 já guarda `Role` como **string opaca**.
- A candidatura de uma função é um predicado sobre fatos. Avaliá-lo não exige que o Domain conheça a função: basta que a Application avalie predicados de uma **linguagem fechada** sobre `BoundaryFacts`.

**Recomendação: C, nesta forma concreta.**
1. **O Domain não conhece nenhuma função.** Fornece só fatos (§5) e guarda `Role` como string opaca.
2. **A Application define o contrato** de `RoleDefinition` e a **linguagem fechada de predicados** de candidatura, que só referencia fatos derivados e calculáveis (§5). Função com predicado desconhecido é recusada na carga.
3. **Vocabulário comum em dados, mantido pelo projeto:** as seis funções P0 (`role.lane-boundary`, `role.center-line`, `role.right-edge`, `role.left-edge`, `role.stop-line`, `role.crosswalk`). Cada uma tem candidatura geométrica e nenhuma regra. Os pacotes o referenciam.
4. **Funções próprias de um pacote** usam o namespace do pacote (`usa.role.*`) e declaram a sua candidatura.

**Por que não A, mesmo sendo a mais simples para seis funções:** violaria a ADR 0007, que proíbe significado de sinalização no motor. Também faria o M3 depender de código para cada função nova.

**Por que não B:** perderia a transferência das decisões declaradas e a coerência entre pacotes, que são o ganho de ter funções nomeadas.

**Decisão C1 (aprovada, §13.1):** o vocabulário comum fica em `packs/common/`. Texto original da proposta: Proposta: um diretório de dados compartilhado fora de `packs/usa/`, por exemplo `packs/common/`. Nada é criado antes da aprovação.

## 3. Decisão B — formato do USA Pack

| Critério | A. Evoluir `markings.json` (esquema 2) | B. Arquivos separados | C. Estrutura modular com manifesto |
|---|---|---|---|
| Carregamento | Simples: um arquivo | Vários arquivos sem ponto de entrada | Ponto de entrada único |
| Validação | Boa, mas o arquivo cresce e mistura tipos | Boa por tipo, sem verificação cruzada declarada | Boa por tipo e cruzada (o manifesto declara o que existe) |
| Rastreabilidade | Fontes repetidas em cada regra | Arquivo de fontes compartilhado | Arquivo de fontes compartilhado |
| Versionamento | Uma versão para tudo | Sem versão de conjunto | Versão do pacote no manifesto, esquema por arquivo |
| Dependências | Internas | Implícitas | Explícitas no manifesto |
| Outros países | Repetir um arquivo grande | Repetir o conjunto sem padrão | Mesmo padrão em todo pacote |
| Jurisdição futura | Sobreposição sobre um arquivo misto | Sobreposição por arquivo | Sobreposição por arquivo, declarada no manifesto (`states/*.json` já é listado lá) |
| Esquema 1 | Leitura dupla no mesmo arquivo: risco de misturar | Preservado intacto | Preservado intacto |
| Criação de pacotes | Fácil no início, difícil depois | Média | Média, com padrão claro |

**O repositório já tem metade da alternativa C:** `packs/usa/pack.json` é um manifesto com `id`, `version`, `schemaVersion` e `files`, e a 05 §8.1 pede um manifesto. Criar um segundo manifesto (`manifest.json`) duplicaria a fonte de verdade.

**Recomendação: C com os arquivos de B, usando o manifesto existente.**
- O `pack.json` ganha uma entrada `markings`, com arquivos separados por tipo: aparências, regras, fontes e, se o pacote tiver funções próprias, funções.
- O vocabulário comum de funções fica fora do pacote (decisão A).
- O `markings.json` com **esquema 1 continua intacto**, como entrada do adaptador do M2. O carregador usa os arquivos semânticos **só** quando o manifesto os declarar.
- Remover a entrada do manifesto devolve o comportamento do M2. A migração é reversível.
- **Leitura do manifesto:** a Unity passa a ler o `pack.json` **só para a seção de sinalização** no M3. O carregador completo da ADR 0004 continua fora do escopo.
- **Fontes:** o arquivo de fontes adota os IDs da [matriz de referências](../referencias/usa-referencias-viarias.md) (`US.FHWA.MUTCD.11.R1` e outros). As regras referenciam esse ID + seção + figura ou página. Os rótulos F1–F9 do catálogo passam a ser apelidos documentais.

**Decisão B1 (nomes concretos na §13.2, aguardando aprovação):** a lista exata de arquivos e os seus nomes. O exemplo do pedido (`appearances.json`, `rules.json`, `sources.json`) serve; `roles.json` só existiria para funções `usa.role.*`. Nenhum arquivo é criado antes da aprovação.

## 4. Recomendações finais

| Decisão | Recomendação |
|---|---|
| A — funções | **Híbrido C:** o Domain só tem fatos; contrato e linguagem fechada de candidatura na Application; vocabulário comum P0 em dados mantidos pelo projeto; extensões com namespace do pacote |
| B — formato | **Manifesto existente (`pack.json`) + arquivos separados por tipo**; o esquema 1 continua como entrada do adaptador do M2 até a troca; migração reversível pelo manifesto |

## 5. Modelo semântico proposto

| Entidade | Camada | Responsabilidade | Entrada → saída | Invariantes | Não deve conhecer |
|---|---|---|---|---|---|
| `BoundaryFacts` | Domain | Fatos neutros de uma divisa ou de uma metade de transição | Bandas, direções, posição, lado → fatos | Três categorias (espec. §4.3). Fato não representado é **desconhecido** (tipo de três estados), nunca falso ou zero. Sem `MedianEdge`. | Funções, regras, cores, ancoragem |
| `AppearanceDefinition` | Application (dados do pacote) | Como os traços são desenhados | JSON em unidades de origem → `StrokeGroup` do M1 | ID estável; traços com largura > 0; padrão válido; *token* de cor declarado no pacote; composição mista declarada na **orientação canônica** (espec. §4.1) | Função, condição de aplicação, ancoragem de contexto |
| `RoleDefinition` | Application (contrato) + dados do vocabulário comum | O que a marcação representa e onde é **candidata** | Candidatura (predicado fechado sobre fatos derivados e calculáveis) → conjunto de alvos candidatos | ID estável; geometria (`longitudinal`/`transversal`); o predicado não usa fatos não representados | Aparência, regra regional, fonte normativa |
| `ApplicationRule` | Application (dados do pacote) | **Se** a função se aplica, **com qual** aparência e **onde** se apoia | `role`, `when` (contexto), `requires` (fatos não representados e dados declarados), `outcome` (aplicar com aparência ou mapa por regime / não se aplica), `placement` (modo de âncora relativo a fatos, por exemplo "por dentro da faixa de circulação"), `priority`, `source` (ID + seção), `status`, `verification` | ID estável; `outcome = não se aplica` só com `status ∈ {standard, guidance, option}` **e** `verification = verified`; nenhuma referência pendente | Geometria do motor; posição de cliente |
| `RegionalFacts` | Application (dados do pacote) | Fatos regionais que não são marcação | `trafficKeepsRight` → validação dos perfis na carga | Fonte única; não entra no resolvedor nem no Domain | Marcações |
| `DeclaredData` | Application, em memória | O que o produto não deduz | `FlowKey` → regime de ultrapassagem, operação de faixa, controle de parada; `BoundaryRef` + função → desativação | Toda entrada tem `Origin` (por exemplo `scenario:<nome>`); nunca persistido | Persistência, UWR1 |
| `MarkingResolver` | Application | Executa candidatura, regras e a máquina de estados | Fatos, pacote, vocabulário, dados declarados → `ResolvedMarking` por (alvo, função[, metade]) | Ordem fixa da espec. §4.5; determinismo; `Origin` sempre que um dado declarado foi lido | Malha, cores do cliente, persistência |
| `ResolvedMarking` | Domain (contrato do M2) | Resultado | — | Fábricas do M2. **Mudança proposta:** `Drawn` passa a exigir `Role` quando o adaptador do M2 sair (espec. §9.2, divergência 1) | — |
| `ResolvedStroke` | — | Polilinha com arco por traço | — | **Reservado ao M4** (não entra no M3) | — |

**Três dimensões que não se cruzam:**
- **Aparência:** como desenhar. Nunca determina a função: `usa.marking.solid-white` serve a `lane-boundary` e a `right-edge`.
- **Função:** o que representa e onde é candidata. Não sabe como é desenhada nem se é obrigatória.
- **Regra:** quando se aplica e com que aparência. Só ela liga função e aparência.

**Configuração da arterial indivisa.** O seletor por ID de perfil do esquema 1 (catálogo §2.5) migra como **configuração explícita de perfil**, separada das regras regionais, com `status = unverified`. A sua reclassificação continua pendente (catálogo §8.2, dúvida 7).

## 6. Contrato do resolvedor e dos estados

**Garantias do carregador (antes de qualquer resolução):**
- IDs únicos;
- referências existentes entre arquivos: regra → função, aparência e fonte;
- unidades e faixas válidas;
- predicados só com fatos conhecidos pela linguagem;
- nenhuma regra empatada em prioridade para a mesma função e contexto;
- `NotApplicable` só a partir de regra validada e verificada;
- *tokens* de cor declarados.

Qualquer falha recusa o pacote com o caminho e a entrada. Não existe carga parcial silenciosa.

**Garantias do resolvedor:** a ordem de passos da espec. §4.5. Os pontos pedidos:
- **Ausência de regra ≠ ausência de necessidade:** o passo 2 dá `Unsupported` (`pack:`), nunca "sem marcação".
- **`PendingData` ≠ regra inexistente:** só ocorre nos passos 4 e 5, sempre com `RuleRef`.
- **`NotApplicable`** exige regra validada **e** verificada. O carregador impede o caso contrário.
- **`Unsupported`** tem dois prefixos: `pack:` (sem regra) ou `engine:` (capacidade do motor, por uma lista fechada mantida no código).
- **`Disabled`** só a partir de `DeclaredData` com `Origin`.
- **`Origin` obrigatório** sempre que um dado declarado foi lido. Esse é o invariante que a fábrica não consegue impor (espec. §9.2). Ele passa a ser garantido pelo resolvedor e verificado em teste: o resolvedor carrega a lista de dados declarados lidos e a transforma em `Origin`.

## 7. Solução para `MedianEdge`

**Hoje:**
- `BoundaryContext.FromBands` calcula `MedianEdge = InRightBand` quando a banda esquerda é `Median` e a direita é uma faixa no sentido do referencial, e simetricamente.
- `RegionalRules` converte isso em âncora.
- Ou seja, o Domain decide que o bordo fica "por dentro da faixa".

**Proposta:**
1. **`BoundaryFacts` expõe só fatos:** tipo de cada lado; fluxo de cada lado; se a divisa é a borda esquerda ou direita do fluxo adjacente; adjacência (lado com `Median`).
2. **A regra `role.left-edge` do pacote declara a condição de contexto e o posicionamento:** contexto "um lado é canteiro, o outro é faixa cujo fluxo tem esta divisa à esquerda"; posicionamento "por dentro da faixa de circulação". O resolvedor converte o posicionamento em `InsideLeft`/`InsideRight` olhando qual lado é a faixa.
3. **Remoção em duas etapas:** primeiro, um teste prova que os fatos novos reproduzem o `MedianEdge` em todas as divisas do catálogo e nas transições. Só depois `MedianEdge` e `DividerPlacement` saem do Domain.

## 8. Transições e ciclovias

**Transições.**
- **Identidade compartilhada e resolução por metade:** mantidas (`BoundaryRef` da transição + `TransitionMarkings`). Os fatos de cada metade vêm das bandas daquele lado.
- **Continuação do bordo ancorado:** o comportamento do M2 em que a linha ancorada continua pela metade onde o canteiro ainda não existe passa a ser uma **regra de continuidade geométrica do resolvedor**, independente de região. Isso porque ele expressa continuidade de traço (U04.3a), não aplicação normativa. **Decisão T1 (aprovada com ressalva, §13.1):** a continuação é só geométrica; aplicação, cor, aparência e função continuam decididas pelo pacote.
- **Redução de faixa e *lane drop*:** não são inferidos. A banda que nasce ou some é fato calculável, mas a operação depende de dado declarado (`DeclaredData` por `FlowKey`). Sem ele, a marcação correspondente fica em `PendingData` (`declared:operation@…`).

**Ciclovias.**
- A candidatura de `role.right-edge`/`role.left-edge` cobre "borda do fluxo motorizado junto a banda que não é faixa do mesmo fluxo", o que inclui a ciclovia.
- A regra USA P0 de bordo **exclui** o contexto vizinho = `BikeLane`. Nesse contexto, o resultado é `Unsupported` (`pack:role.right-edge`), sem pintura.
- A divisa ciclovia \| calçada não tem candidata.
- Nenhuma regra da Parte 9 entra sem conferência da fonte.

**Referências normativas.** Cada regra declara duas coisas independentes:
- **`status`:** `standard` (obrigatório), `guidance` (orientação), `option` (opção permitida), `engineering-proposal` (proposta de engenharia) ou `dev-default`;
- **`verification`:** `verified` (texto oficial conferido) ou `unverified` (confirmado só por busca ou com conferência pendente).

A regra existente da arterial migra como `unverified`. Nenhuma regra nova vira `standard`, `guidance` ou `option` sem conferência. Isso inclui as de centro com regime, bordo direito e retenção, que são conteúdo do M5.

## 9. Compatibilidade com M1 e M2

| Contrato | Efeito do M3 |
|---|---|
| `StrokeSpec`, `StrokeGroup` | Sem mudança: a aparência é convertida neles |
| `MarkingState`, `BoundaryRef` | Sem mudança |
| `ResolvedMarking` | Sem mudança de forma. Restrição futura: `Role` obrigatório em `Drawn` quando o adaptador sair (justificada na espec. §9.2) |
| `MarkingResolver` | Mesma API pública (`ResolveRoad`, `ResolveTransition`). Internamente, escolhe a fonte semântica se o manifesto a declarar, senão o adaptador do esquema 1. Volta a devolver uma lista por divisa (pode haver mais de uma função candidata). |
| Client | Sem mudança de responsabilidade; só lê a lista em vez de um resultado único |
| Esquema 1 | Carregado como hoje, enquanto o manifesto não declarar os arquivos semânticos |

**Reversibilidade:** um único ponto de escolha (a seção do manifesto) e o adaptador do M2 preservado até a paridade comprovada.

**Critério de troca:** os dois caminhos produzem os mesmos traços desenhados em todo o catálogo e nas transições, e as malhas da cópia isolada continuam idênticas byte a byte à linha de base anterior ao M1. Os novos diagnósticos (`PendingData`, `Unsupported`) não desenham nada, então a paridade visual é exigível.

## 10. Dados declarados

| Decisão | Chave | Origem |
|---|---|---|
| Regime de ultrapassagem | `FlowKey` (via + nó de destino) | `scenario:<nome>` |
| Operação de faixa (adição, redução, *drop*) | `FlowKey` | `scenario:<nome>` |
| Controle de parada na aproximação | `FlowKey` do fluxo que chega | `scenario:<nome>` |
| Desativação de função | `BoundaryRef` + `role` | `scenario:<nome>` |

**Comportamento ao longo das operações:**
- **Inversão:** a `FlowKey` e o ordinal canônico da `BoundaryRef` não mudam.
- **Undo/Redo:** os dados declarados ficam fora do histórico e continuam valendo para as mesmas chaves.
- **Divisão:** a primeira parte mantém a via, mas o nó de destino de um dos fluxos muda; a segunda parte tem via nova. Os dados não são propagados no P0; as marcações afetadas voltam a `PendingData` (espec. §10).
- **Reabrir uma rede:** os dados declarados não existem no UWR1, então as marcações dependentes voltam a `PendingData`. Isso é esperado e diagnosticado.

Persistir esses dados exige ADR de formato.

## 11. Plano incremental

| Subtarefa | Objetivo | Arquivos prováveis | Depende de | Testes e aceite | Risco de regressão |
|---|---|---|---|---|---|
| **M3.0** Decisões | Aprovar A, B e as pendências C1, B1, T1 | Este documento | — | Aprovação | — |
| **M3.1** Fatos neutros | `BoundaryFacts` com três categorias, lado do fluxo e adjacência, ao lado do `BoundaryContext` existente | `Domain/BoundaryContext.cs` ou arquivo novo | M3.0 | Fatos ⇔ `MedianEdge` em todo o catálogo e nas transições; desconhecidos nunca viram falso | Baixo (sem consumo ainda) |
| **M3.2** Formato e carregador | Seção `markings` no `pack.json`; aparências, regras e fontes; vocabulário comum; validações da §6 | `packs/usa/*` (novos), dados comuns, `Application/*` (carregador) | M3.0 | Recusa de cada erro de carga com caminho; conversão de unidades; esquema 1 intacto | Médio (formato novo) |
| **M3.3** Resolvedor semântico | Candidatura, regras, máquina de estados, `DeclaredData` em memória, continuação nas transições | `Application/MarkingResolver.cs` e auxiliares | M3.1, M3.2 | Cada passo da §4.5 com o seu estado; `Origin` quando há dado declarado; ciclovia → `Unsupported`; centro sem regime → `PendingData` | Médio |
| **M3.4** Paridade e troca | Os dois caminhos lado a lado; troca pelo manifesto | Client (lista por divisa), checagens, sondas da cópia | M3.3 | Mesmos `Drawn` em todo o catálogo e nas transições; malhas idênticas byte a byte; renderização com GPU | Médio |
| **M3.5** Limpeza | Remover `MedianEdge`/`DividerPlacement`; `Role` obrigatório em `Drawn`; adaptador mantido só como reserva ou removido, a decidir | Domain, Application | M3.4 | Suíte completa; malhas idênticas | Baixo |

**Fora do M3:**
- **M4:** arco por traço, `ResolvedStroke`, âncora da fase.
- **M5:** conteúdo P0 restante, com status conferido: linha central com regime, bordo direito, regime declarado nos cenários do laboratório.
- **M6:** marcas transversais, `PavementRect`, alvo de aproximação.
- **M7:** validação final.
- **Fora de todos:** jurisdição e persistência.

**Divergência com o pedido.** O pedido descreve o M3 como introduzindo "as regras regionais do USA Pack". A especificação separa o **mecanismo** (M3) do **conteúdo** P0 (M5). Esta proposta segue a especificação:
- **no M3**, só o comportamento que já existe no esquema 1 migra para o formato novo, mais as regras **sem desenho** necessárias aos diagnósticos (ciclovia, centro sem regime);
- **no M5**, as regras que desenhariam algo novo.

Se você preferir antecipar conteúdo para o M3, isso precisa de aprovação explícita.

## 12. Riscos, pendências e critérios de aceite

| Risco | Mitigação |
|---|---|
| Dois carregadores convivendo (esquema 1 e semântico) | Escolha única pelo manifesto; paridade antes da troca; o adaptador fica como reserva |
| Linguagem de predicados crescer até virar código | Lista fechada de fatos e operadores; função nova que exija fato novo é capacidade do motor (05 §8.3) |
| Status normativos incorretos | `verification` separado de `status`; `NotApplicable` só com verificação; a arterial fica `unverified` |
| Ruído de diagnósticos (muitas divisas `PendingData`/`Unsupported`) | Sem interface nesta etapa (decisão 5 da espec.); contagens registradas nos testes |
| Divergência de fontes (texto livre × IDs da matriz × F1–F9) | Arquivo de fontes com os IDs da matriz; F1–F9 como apelidos |

**Decisões (situação em 14/12/2026; detalhes na §13):** aprovadas A, B, C1, T1 (com ressalva), escopo e arterial. Pendente: B1 (nomes, §13.2). Lista original:
1. **A:** modelo híbrido C.
2. **B:** manifesto `pack.json` + arquivos separados.
3. **C1:** local do vocabulário comum de funções.
4. **B1:** nomes dos arquivos.
5. **T1:** continuação do bordo ancorado como regra geométrica universal.
6. **Escopo:** confirmar que o conteúdo P0 que desenha algo novo fica no M5.
7. **Arterial:** reclassificação da regra da arterial (catálogo, dúvida 7). Permanece pendente; migra como `unverified`.

**Critérios de aceite do M3:**
- **Domain:** sem funções, cores, normas ou `MedianEdge`.
- **Carga:** pacote recusado por qualquer violação da §6.
- **Resolução:** cada estado produzido nas condições da espec. §4.5, com os campos obrigatórios.
- **Paridade:** malhas idênticas byte a byte à linha de base anterior ao M1, e mesma renderização com GPU.
- **Esquema 1:** continua carregável e reversível pelo manifesto.
- **Dados:** UWR1, `roads.json` e `markings.json` inalterados; dados declarados só em memória.

## 13. Decisões aprovadas e nomes dos arquivos

### 13.1. Registro da aprovação (14/12/2026)

| Item | Decisão do responsável |
|---|---|
| A — funções | **Aprovada:** modelo híbrido. O Domain não interpreta funções; a Application define os contratos e a candidatura; `packs/common/` mantém o vocabulário compartilhado; os pacotes acrescentam funções próprias com prefixo. |
| B — formato | **Aprovada:** reutilizar `packs/usa/pack.json`, sem outro manifesto; o formato novo é ativado explicitamente; o adaptador do esquema 1 fica preservado (migração reversível). |
| C1 — vocabulário em `packs/common/` | **Aprovado** |
| B1 — nomes dos arquivos | **Pendente:** os nomes concretos estão na §13.2, para aprovação definitiva |
| T1 — continuação do bordo nas transições | **Aprovado com ressalva** (abaixo) |
| Escopo — conteúdo P0 que desenha algo novo só no M5 | **Aprovado:** o M3 consolida o mecanismo semântico, sem antecipar conteúdo normativo |
| Arterial — regra permanece `unverified` | **Aprovado** |

**Ressalva do item T1.**
- **O motor é responsável só pela continuidade geométrica:** prolongar, pela metade da transição onde a banda ainda não existe, a **geometria** de um traço que o pacote já resolveu na outra metade.
- **O motor não decide** aplicar uma marcação, nem a sua cor, aparência ou função.
- **A continuação só ocorre** quando a outra metade tem um resultado `Drawn` vindo de uma regra do pacote. O resultado prolongado mantém a mesma função, a mesma aparência e o mesmo `RuleRef`.
- **Sem resultado do pacote em nenhuma das metades, nada é prolongado.**

**Natureza da aprovação.** É uma aprovação do **contrato arquitetural** do M3, não uma autorização para implementar tudo de uma vez. Cada subtarefa (M3.1 a M3.5) é executada e revisada separadamente, e a seguinte só começa depois da revisão da anterior.

### 13.2. Nomes concretos propostos (item B1)

**Convenções.**
- Os arquivos de sinalização têm o prefixo `markings-`, para não colidir com outros domínios do mesmo pacote que também venham a ter regras ou fontes (zoneamento, tributos).
- Cada tipo de arquivo novo tem o seu próprio `schemaVersion`, começando em 1.
- O `markings.json` existente continua sendo o **esquema 1** do adaptador do M2 e não muda.

| Caminho | Conteúdo | Criado em | Observação |
|---|---|---|---|
| `packs/common/pack.json` | Manifesto do pacote comum: `id` `common`, versão e `files.markings.roles` | M3.2 | Mesmo formato dos manifestos existentes (`packs/usa/pack.json`, `packs/brazil/pack.json`) |
| `packs/common/markings-roles.json` | Vocabulário comum: `role.lane-boundary`, `role.center-line`, `role.right-edge`, `role.left-edge`, `role.stop-line`, `role.crosswalk`, cada um com geometria e candidatura, sem regra | M3.2 | As funções transversais (`stop-line`, `crosswalk`) são declaradas, mas a geração fica no M6 |
| `packs/usa/markings-appearances.json` | Aparências `usa.marking.*` em unidades de origem, com *tokens* de cor declarados | M3.2 | No M3, só as aparências de que as regras migradas precisam |
| `packs/usa/markings-rules.json` | Regras `usa.rule.*` com `role`, `when`, `requires`, `outcome`, `placement`, `priority`, `source`, `status` e `verification`; configuração de perfil da arterial separada das regras regionais | M3.2 | No M3, só as regras que reproduzem o esquema 1 e as regras sem desenho dos diagnósticos |
| `packs/usa/markings-sources.json` | Fontes pelos IDs da [matriz de referências](../referencias/usa-referencias-viarias.md) (`US.FHWA.MUTCD.11.R1` e outros), com edição, seção e URL; os rótulos F1–F9 e T1–T3 do catálogo como apelidos | M3.2 | Nenhuma fonte vira "verificada" sem conferência |
| `packs/usa/markings-roles.json` | Funções próprias `usa.role.*` | **Não criado no M3** | Só existirá se o pacote USA precisar de uma função fora do vocabulário comum |

**Mudanças no `packs/usa/pack.json` (em M3.2, com aprovação).**

```json
{
  "dependencies": ["common"],
  "traffic": { "keepsRight": true },
  "files": {
    "markings": {
      "schemaVersion": 1,
      "appearances": "markings-appearances.json",
      "rules": "markings-rules.json",
      "sources": "markings-sources.json"
    }
  }
}
```

- **`dependencies`:** declara o uso do pacote comum (05 §8.1, "Dependências").
- **`traffic.keepsRight`:** é a fonte única de `RegionalFacts.trafficKeepsRight`. Fica no manifesto porque é um fato do pacote inteiro, que também valida as direções dos perfis do `roads.json`.
- **`files.markings`:** quando existe, ativa o resolvedor semântico. Quando não existe, vale o adaptador do esquema 1 com `markings.json`.
- As demais entradas do manifesto não mudam.

**Identificadores.**

| Tipo | Forma | Exemplo |
|---|---|---|
| Função comum | `role.<nome>` | `role.left-edge` |
| Função de pacote | `<pacote>.role.<nome>` | `usa.role.<nome>` (nenhuma no M3) |
| Aparência | `<pacote>.marking.<nome>` | `usa.marking.solid-yellow` |
| Regra | `<pacote>.rule.<função>.<contexto>` | `usa.rule.left-edge.median` |
| Fonte | ID da matriz de referências | `US.FHWA.MUTCD.11.R1` |
| Token de cor | `marking.<nome>`, declarado pelo pacote | `marking.yellow` |

**Tokens de cor.** O formato novo **mantém** os *tokens* atuais (`marking.white`, `marking.yellow`), agora **declarados** no `markings-appearances.json` em vez de derivados pelo carregador do esquema 1 (espec. §9.1, desvio 1). Assim o mapeamento do cliente não muda e a paridade de malhas continua exigível. Os *tokens* são de apresentação, não de região: outro pacote pode reutilizá-los ou declarar os seus.

### 13.3. Aprovação definitiva e ressalvas do contrato (14/12/2026)

O responsável aprovou integralmente os seis caminhos e as convenções de identificadores da §13.2. O `markings.json` fica intacto como entrada do adaptador legado. **A arquitetura do M3 está aprovada.** As ressalvas abaixo fazem parte do contrato:

1. **`packs/common/` sem conteúdo regional:** não contém regras regionais nem cores específicas de países.
2. **Candidatura só com fatos disponíveis:** os critérios das funções comuns usam exclusivamente fatos que o produto tem, sem pressupor informação ainda não representada.
3. **Apelidos não são identidade:** F1–F9 e T1–T3 servem só como referências documentais. Os IDs oficiais da matriz são a identidade das fontes.
4. **`traffic.keepsRight` é do pacote:** uma característica regional, nunca uma propriedade de cada via nem do Domain.
5. **Arterial separada:** a configuração visual da arterial fica separada das regras normativas e identificada como não verificada.
6. **Ativação só com pacote completo:** a presença de `files.markings` ativa o resolvedor novo só depois da validação completa dos arquivos e das dependências. Um pacote incompleto não produz resultados parcialmente válidos.

**Autorização:** só o **M3.1** (fatos geométricos neutros) está autorizado. O M3.2 só começa depois da revisão e aprovação do M3.1. Commit e push não estão incluídos.

## 14. Registro do M3.1 — fatos geométricos neutros (14/12/2026)

**Implementado (aguardando revisão).** O novo arquivo [BoundaryFacts.cs](../../Assets/Urbanworks/Domain/BoundaryFacts.cs) fica no Domain, ao lado do `BoundaryContext` existente, **sem nenhum consumidor ainda**. Ele contém:
- `FlowSide`, o sentido da banda no referencial;
- `FlowEdge`, de que lado **do fluxo** a divisa fica, que é físico e não muda com a inversão do referencial;
- `Fact<T>`, de três estados (`Unknown`, `Known`, `Declared`). Ler o valor de um fato desconhecido é erro, e um fato declarado exige origem;
- `BandSide`: presença, tipo, largura, fluxo e borda do fluxo;
- `BoundaryFacts`, com:
  - os dois lados e a relação de fluxo;
  - a indicação de borda externa;
  - as faixas por sentido, conhecidas só quando a seção inteira é lida;
  - a lista fechada `NotRepresented`, que nunca tem valor: classe funcional, volume, velocidade de projeto, regime de ultrapassagem, percurso da faixa, operação de faixa e controle de parada.

O arquivo não conhece funções, regras, cores, ancoragem nem `Median` como conceito: o tipo de banda é só um texto lido do perfil.

**Testes (.NET).** Toda a suíte do modelo passou. A única linha nova na saída é a do M3.1:
- **196 leituras de divisa** (todas as divisas internas do catálogo, nas leituras direta e invertida) com tipos e relação iguais aos do `BoundaryContext`;
- **o `MedianEdge` reproduzido só a partir dos fatos** pelo predicado que a regra do pacote vai declarar (canteiro de um lado, faixa cujo fluxo tem a divisa à esquerda do outro), igual nas 196 leituras, 6 delas com âncora;
- **55 metades de transição** iguais, nas seis transições de referência;
- **inversão física:** a mesma divisa lida na seção espelhada mantém tipo e borda do fluxo, com o sentido invertido;
- **bordas externas e contagem de faixas por sentido;**
- **os 7 fatos não representados** são sempre desconhecidos, e um nome fora da lista é recusado.

`netstandard2.1`: 0 avisos e 0 erros.

**Unity, na cópia isolada:** o projeto compilou sem erros com o arquivo novo, e as malhas das 102 peças continuam **idênticas byte a byte** à linha de base anterior ao M1. Isso era esperado, porque nada consome os fatos ainda.

**Divergências e itens adiados.**
1. **O Domain usa o texto `TravelLane` para contar faixas por sentido.** É o mesmo vocabulário de tipos de banda que o Domain já usa (`ProfileTransition`, `BoundaryContext`), um fato de composição, não um significado de sinalização.
2. **Bandas com direção que não são faixas de circulação** (por exemplo `BikeLane` com direção em `bike-collector`) têm `FlowSide`, como na relação de fluxo legada. A candidatura do M3.3 precisa testar o tipo, além do fluxo.
3. **Sem `FlowKey` nos fatos:** ele exige a via e os nós. Será montado pelo resolvedor (M3.3).
4. **Continuidade física das bandas na transição:** a banda que nasce ou some ainda não é um campo de `BoundaryFacts`. O dado já existe nos `Strips` (índice −1) e será exposto ao montar os fatos por metade no M3.3.
5. **`MedianEdge` e `DividerPlacement` continuam no Domain** até a limpeza do M3.5, como aprovado.

**Arquivos alterados no M3.1:**
- `Assets/Urbanworks/Domain/BoundaryFacts.cs` (novo, com `.meta`);
- `Tools/Urbanworks.Model.Checks/JunctionChecks.cs` (checagem do M3.1);
- esta proposta (§13.3 e §14);
- o plano operacional.

Nenhum arquivo de pacote, `markings.json`, `roads.json` ou UWR1 foi alterado. O M3.2 não foi iniciado.

## 15. Registro do M3.2 — formato do pacote e carregador (14/12/2026)

**Implementado (aguardando revisão).**

*Dados (novos):*
- `packs/common/pack.json`: manifesto sem dependências e sem fatos regionais;
- `packs/common/markings-roles.json`: as seis funções comuns. As quatro longitudinais têm candidatura só sobre fatos disponíveis; as duas transversais ficam sem candidatura até o M6;
- `packs/usa/markings-sources.json`: `US.FHWA.MUTCD.11` e `US.FHWA.MUTCD.11.R1`, com F1–F9 como apelidos documentais;
- `packs/usa/markings-appearances.json`: `usa.marking.broken-white`, `usa.marking.solid-yellow` e `usa.marking.double-solid-yellow`, com os *tokens* `marking.white` e `marking.yellow` declarados;
- `packs/usa/markings-rules.json`:
  - regra `usa.rule.lane-boundary.same-direction` (`guidance`);
  - regra `usa.rule.left-edge.median` (`standard`, posicionamento `inside-self`);
  - configuração de perfil `usa.rule.center-line.four-lane-arterial`, separada das regras e sem estado normativo;
  - todas `unverified`.

*Manifesto:* `packs/usa/pack.json` ganhou `dependencies: ["common"]`, `traffic.keepsRight: true` e `files.markings`. As outras entradas não mudaram.

*Código (novo, na Application):*
- `StrictJson.cs`: leitor JSON estrito, que recusa chaves desconhecidas e duplicadas;
- `MarkingPack.cs`: o modelo validado;
- `MarkingPackLoader.cs`: o carregador.

**Contrato do carregador.**
- `Load(packsRoot, packId, profiles)` devolve o modo `Legacy` quando o manifesto não declara `files.markings`. Nesse caso carrega o esquema 1 (`markings.json`) pelo mesmo `MarkingCatalog` do M2.
- Com `files.markings`, devolve o modo `Semantic` **só** depois de validar tudo:
  - dependências existentes, sem dependências próprias e sem conteúdo regional no pacote comum (só `files.markings.roles`);
  - chaves e versões de esquema;
  - namespaces de IDs, IDs únicos e referências cruzadas (regra → função, aparência e fonte oficial);
  - *tokens* de cor declarados;
  - unidades e padrões;
  - estado normativo de cada valor da aparência;
  - predicados da linguagem fechada: fatos não representados recusados na candidatura, `self.`/`other.` só dentro de `side`;
  - requisitos (`fact:` só da lista não representada, `declared:` só de chaves conhecidas);
  - não aplicação só com estado `standard`, `guidance` ou `option` **e** `verified`;
  - configuração de perfil sempre `unverified` e com perfil existente;
  - regras empatadas (mesma função, prioridade e contexto) recusadas;
  - `traffic.keepsRight` obrigatório e coerente com os perfis.
- Qualquer falha lança `InvalidDataException` com o caminho do arquivo e o ponto do documento. **Não há carga parcial nem recaída no esquema 1.**

**Testes.**
- **Suíte do modelo (.NET):** passou inteira, e a única linha nova é a do M3.2:
  - carga do pacote real no modo semântico;
  - as três aparências **iguais** aos grupos do esquema 1;
  - modo legado sem `files.markings`, igual ao esquema 1;
  - **28 defeitos** recusados por inteiro, com o arquivo e o motivo na mensagem. Cobrem dependência ausente, conteúdo regional no comum, função, aparência ou perfil inexistentes, apelido usado como fonte, fato não representado, `self` fora de `side`, não aplicação não verificada, configuração verificada ou com estado normativo, cor não declarada, largura zero, tracejado sem vão, estado ausente, `traffic` ausente ou incoerente, ID duplicado, regra empatada, posicionamento lateral em função sem lado, arquivo ausente, JSON inválido, chave duplicada, chave desconhecida, requisito desconhecido e esquema não suportado;
  - uma regra de não aplicação válida, aceita.
- **`netstandard2.1`:** 0 avisos e 0 erros.
- **Unity, na cópia isolada:**
  - o projeto compilou;
  - uma sonda carregou o pacote semântico no runtime da Unity (6 funções, 3 aparências, 2 regras, 1 configuração, 2 fontes);
  - as malhas das 102 peças continuam **idênticas byte a byte** à linha de base anterior ao M1.
- **Dados existentes:** `markings.json` e `roads.json` estão inalterados.

**Divergências e decisões deste passo.**
1. **O cliente ainda não consome o carregador.** O manifesto declara `files.markings`, e o carregador já seleciona o modo semântico, mas o jogo continua carregando o esquema 1 diretamente (`SketchView` → `MarkingCatalog`) até a troca do M3.4. Isso é explícito e não mistura formatos numa mesma carga.
2. **O leitor JSON estrito não estava previsto na proposta.** Foi necessário porque o `DataContractJsonSerializer` ignora chaves desconhecidas, o que impediria cumprir as ressalvas 1 e 6.
3. **Validação do manifesto restrita às chaves de sinalização:** `dependencies`, `traffic` e `files.markings` são validadas de forma estrita. As chaves dos outros domínios (tributos, zoneamento) não são.
4. **Sem regras de linha central por regime, bordo direito nem ciclovia.** Evita conteúdo normativo antes do M5. No M3.3, essas funções resultarão em `Unsupported (pack:)`, e não em `PendingData`, até o M5 trazer as regras.
5. **Intervalo da dupla amarela como `engineering-proposal`:** o catálogo §2.3 o classifica como **P**, enquanto o esquema 1 o chama de `option`. O valor (6 pol) é o mesmo, e a paridade está provada.
6. **Regras migradas como `unverified`:** a conferência no texto federal consolidado continua pendente (catálogo §8.2, dúvida 6).
7. **Empate só detectado com contexto estruturalmente igual.** Sobreposições semânticas entre contextos diferentes ficam para o resolvedor (M3.3) detectar em tempo de resolução, como erro.
8. **Dependências com um nível de profundidade:** o pacote comum não pode depender de outro.

**Arquivos alterados no M3.2:**
- **dados:** os 5 arquivos novos em `packs/` e `packs/usa/pack.json`;
- **Application:** `StrictJson.cs`, `MarkingPack.cs` e `MarkingPackLoader.cs`, com `.meta`;
- **checagens:** `JunctionChecks.cs`;
- **documentação:** esta proposta (§15) e o plano operacional.

O M3.3 não foi iniciado. Nenhum resolvedor semântico, consumo de `BoundaryFacts` ou mudança de cliente foi feito.

## 16. Registro do M3.3 — resolvedor semântico (14/12/2026)

**Implementado (aguardando revisão).** Na Application, ao lado do adaptador do M2 e **sem uso pelo cliente** (a troca é do M3.4), entraram:
- `DeclaredData.cs`:
  - `FlowKey` (via + nó de destino), montado com a via e independente do sentido de desenho;
  - `DeclaredData` em memória, para regime de ultrapassagem, operação de faixa, controle de parada e desativação por `BoundaryRef` + função. Toda entrada exige origem.
- `SemanticMarkingResolver.cs`:
  - `Create(pack, profiles, declared)` só cria o resolvedor depois de varrer o catálogo;
  - `ResolveRoad` devolve uma lista por divisa (0…n);
  - `ResolveTransition` devolve uma lista por borda e por metade, com a mesma `BoundaryRef` nas duas metades.

O carregador ganhou mais uma recusa: `side` no contexto de uma regra (é permitido só na candidatura).

**Ordem de resolução de cada candidato (função, lado):**
1. desativação declarada → `Disabled` com `Origin`;
2. configuração de perfil, se existir para a função e o perfil (prevalece sobre as regras regionais nesse perfil) → `Drawn`;
3. regras efetivamente aplicáveis: nenhuma → `Unsupported` (`pack:<função>`), sem `RuleRef`. Duas aplicáveis empatadas na maior prioridade → erro;
4. capacidade do motor independente dos dados → `Unsupported` (`engine:`);
5. requisitos:
   - `fact:` é sempre desconhecido;
   - `declared:` é procurado pelo `FlowKey` dos fluxos do candidato;
   - um lado sem fluxo dá `geometry:flow`;
   - faltando qualquer um → `PendingData`, com `RuleRef` e com `Origin` dos dados já lidos;
6. não aplicação, só de regra verificada (reforço do carregador) → `NotApplicable`;
7. capacidade para o resultado → `Unsupported` (`engine:`);
8. `Drawn`, com função, `RuleRef` estável, âncora pelo `placement` (`inside-self` → lado da faixa candidata) e `Origin` quando houve dado declarado.

**Candidatura e sobreposição.**
- **Candidatura:** só as funções com critério são avaliadas; as transversais não geram resultado nem diagnóstico. Nas funções "por lado", cada lado é testado como `self`, e se os dois lados casarem a candidatura é ambígua e dá erro.
- **Sobreposição efetiva:** `Create` avalia todas as divisas de todos os perfis, nas leituras direta e espelhada. Isso cobre os pares de bandas das metades de transição. Qualquer empate efetivo recusa o pacote, e durante a resolução um empate também é erro.

**Transições.**
- Cada metade é resolvida com os fatos das suas bandas.
- A continuação do traço ancorado ocorre **só onde a banda não existe naquela metade** (ressalva T1). Ela reutiliza o resultado `Drawn` ancorado da outra metade, com a mesma função, aparência e `RuleRef`.

**Testes.**
- **Suíte do modelo (.NET):** passou, e a única linha nova é a do M3.3. A linha do M3.2 subiu de 28 para 29 defeitos, com a recusa de `side` na regra. A suíte verificou:
  - **desenho igual ao adaptador** em todas as divisas do catálogo, nas duas orientações (29 desenhadas), e nas seis transições por metade (**31 metades**);
  - **estados no pacote real:** 29 `Drawn`; `Unsupported pack:` em 8 linhas centrais, 8 bordos esquerdos e 32 bordos direitos; nenhum `PendingData`, `NotApplicable` ou `Disabled`, porque o pacote real não tem regras desse tipo nem dados declarados;
  - **ciclovia:** faixa \| ciclovia dá `Unsupported (pack:role.right-edge)` sem pintura, e ciclovia \| calçada não produz resultado;
  - **com pacotes sintéticos em cópias temporárias,** sem mudar o pacote real:
    - `PendingData` com os dois fluxos ausentes, depois com um só e com `Origin`;
    - `Drawn` com `Origin` quando os dois fluxos estão declarados;
    - a mesma divisa com o eixo invertido, que dá o mesmo resultado;
    - a configuração da arterial prevalecendo sem `Origin`;
    - `Disabled` com origem, precedendo a regra;
    - `NotApplicable` de regra verificada;
    - `PendingData` por fato não representado (`fact:volume`);
    - a ciclovia sem regra, mesmo com regras de outros contextos;
    - a maior prioridade vencendo;
    - a **sobreposição efetiva** (contextos diferentes que valem juntos) recusada, citando as duas regras;
  - invariantes em todos os resultados e determinismo.
- **`netstandard2.1`:** 0 avisos e 0 erros.
- **Unity, na cópia isolada:**
  - o resolvedor rodou no runtime (29 `Drawn` e 48 `Unsupported`, como no .NET);
  - as malhas das 102 peças continuam **idênticas byte a byte** à linha de base anterior ao M1.

**Divergências e limites registrados.**
1. **Precedência da configuração de perfil:** fica antes das regras regionais (depois só da desativação). É uma decisão do M3.3, a confirmar.
2. **Bordas externas das transições** (*k* = 0 e *m*) não são resolvidas, porque não há par de bandas. Nas vias, as bordas externas são resolvidas.
3. **Caminho `engine:` sem exercício:** está implementado, mas o carregador só aceita padrões que o motor executa, então ele não ocorre hoje.
4. **Valores declarados não escolhem a aparência:** o esquema de regras não tem mapa por regime, que é conteúdo do M5. Hoje os dados declarados só liberam o requisito e registram a origem.
5. **`Role` continua opcional na fábrica de `Drawn`.** O resolvedor semântico sempre o preenche (testado). A restrição da fábrica é do M3.5.
6. **O cliente, `MedianEdge`, `DividerPlacement` e o adaptador do M2 não mudaram.**

**Arquivos alterados no M3.3:**
- **Application:** `DeclaredData.cs` e `SemanticMarkingResolver.cs` (novos, com `.meta`); `MarkingPackLoader.cs` (recusa de `side` na regra);
- **checagens:** `JunctionChecks.cs`;
- **documentação:** esta proposta (§16) e o plano operacional.

Nenhum dado de pacote, `markings.json`, `roads.json` ou UWR1 foi alterado. O M3.4 não foi iniciado.

## 17. Registro do M3.4 — integração e troca controlada (14/12/2026)

**Condição do M3.3 (rastreabilidade da configuração de perfil).**
- O resultado produzido pela configuração da arterial agora traz `Origin = profile-configuration:usa.rule.center-line.four-lane-arterial`.
- `SemanticMarkingResolver.Provenance(ruleRef)` informa se o `RuleRef` é regra regional ou configuração de perfil, com a verificação. Para a arterial, devolve configuração, sem estado normativo e `Unverified`.
- O resultado não aparenta vir de regra regional verificada (testado).

**Implementado.**
- **Application, novo `MarkingResolvers.cs`:**
  - `IMarkingResolver`, o contrato que o cliente consome: listas de `ResolvedMarking` por divisa e por metade de transição;
  - `MarkingTransition`, o resultado comum das transições;
  - `MarkingResolvers.Load`, que seleciona pelo manifesto: semântico com `files.markings`, depois da validação completa e da varredura de sobreposições; adaptador do esquema 1 sem a seção; recusa explícita se o pacote declarado for inválido.
- **Os dois resolvedores implementam `IMarkingResolver`.** O adaptador do M2 embrulha os seus resultados únicos em listas, sem mudar a resolução. O `TransitionResult` interno do semântico deu lugar a `MarkingTransition`.
- **Client:**
  - `SketchView` carrega a sinalização por `MarkingResolvers.Load` (não chama mais `MarkingCatalog` diretamente);
  - `StripBuffers` e `TransitionLines` consomem `IMarkingResolver` e desenham cada resultado `Drawn` da lista, na ordem;
  - como o manifesto USA declara `files.markings`, **o jogo passa a usar o resolvedor semântico**;
  - o adaptador do esquema 1 continua disponível pelo manifesto (reversível).

**Testes.**
- **Suíte do modelo (.NET):** passou, e a única linha nova é a do M3.4. Ela verificou:
  - **seleção pelo manifesto:** semântico com `files.markings`, esquema 1 sem a seção, recusa explícita quando o pacote declarado é inválido;
  - **os dois caminhos lado a lado** num cenário de 15 trechos (laboratório, curvas, transição em curva e junção em T), em seis estágios: construída, dividida, desfeita, refeita, eixo invertido e **reaberta do UWR1**. **1.216** divisas e metades comparadas, com **294** desenhos iguais em grupo e alvo.
- **`netstandard2.1`:** 0 avisos e 0 erros.
- **Unity, na cópia isolada, com GPU real, nos dois modos** (esquema 1 forçado × semântico pelo manifesto):
  - malhas dos seis estágios **idênticas byte a byte** entre os modos;
  - os estágios 1–5 **idênticos byte a byte** à linha de base anterior ao M1;
  - o estágio reaberto do UWR1 idêntico ao estágio invertido;
  - **7 ladrilhos renderizados** (40 × 20 m a 2 cm/px, cobrindo as três transições do laboratório, curvas e a junção em T) com PNGs **idênticos byte a byte** entre os modos.

**Divergências e limites.**
1. **Contrato comum novo** (`IMarkingResolver`/`MarkingTransition`): é o que permite a troca sem o cliente conhecer o resolvedor concreto.
2. **Vários `Drawn` numa divisa:** o cliente desenha todos, na ordem da lista. Hoje nenhuma divisa tem mais de um.
3. **Troca só pelo manifesto:** não há alternância do resolvedor dentro do jogo, como aprovado.
4. **Diagnósticos sem interface:** `Unsupported` e outros estados não aparecem para o jogador (decisão 5 da espec. pendente).
5. **`MedianEdge`, `DividerPlacement` e a obrigatoriedade de `Role` em `Drawn`** continuam para o M3.5.

**Arquivos alterados no M3.4:**
- **Application:** `MarkingResolvers.cs` (novo, com `.meta`); `MarkingResolver.cs` e `SemanticMarkingResolver.cs` (contrato comum, origem e proveniência da configuração);
- **Client:** `SketchView.cs`, `StripBuffers.cs` e `JunctionSurface.cs`;
- **checagens:** `JunctionChecks.cs`;
- **documentação:** esta proposta (§17) e o plano operacional.

Nenhum dado de pacote, `markings.json`, `roads.json` ou UWR1 foi alterado. O M3.5 não foi iniciado.

## 18. Registro do M3.5 — limpeza arquitetural (14/12/2026)

**Implementado (aguardando revisão).**
- **Adaptador do esquema 1 sobre fatos neutros:** `RegionalRules.Resolve`/`TryResolve` passam a receber `BoundaryFacts`. O seletor `Median` do esquema 1 é interpretado **no adaptador legado (Application)**, a partir dos fatos: canteiro de um lado e, do outro, faixa cujo fluxo tem a divisa à esquerda; o traço fica por dentro dessa faixa. É a mesma condição que a regra `usa.rule.left-edge.median` declara no pacote semântico. `MarkingResolver` lê `BoundaryFacts`.
- **Removidos do Domain:** `BoundaryContext` (com `MedianEdge`) e `DividerPlacement`. Depois da migração do adaptador, nada mais os usava. O enum `BoundaryFlow` foi para `BoundaryFacts.cs`, que o usa. Uma cópia do arquivo removido foi guardada fora do repositório.
- **Checagens:** o M3.1 passa a comparar os fatos com um **oráculo congelado** da lógica removida, e a checagem nova do M3.5 confirma:
  - que os três tipos legados (`BoundaryContext`, `DividerPlacement`, `DividerMarking`) não existem mais no assembly do Domain;
  - que o adaptador decide o canteiro pelos fatos igual ao oráculo em 196 leituras, 6 ancoradas.
- **Sem mudança:** a proveniência da arterial, o adaptador do esquema 1 e a seleção pelo manifesto.

**Testes.**
- **Suíte do modelo (.NET):** passou. A saída é idêntica à do M3.4 mais a linha do M3.5.
- **`netstandard2.1`:** 0 avisos e 0 erros.
- **Unity com GPU real, nos dois modos** (esquema 1 forçado e semântico pelo manifesto), na cópia isolada:
  - compilação sem erros;
  - malhas dos seis estágios **idênticas byte a byte** às do M3.4 em cada modo e entre os modos;
  - estágios 1–5 idênticos à linha de base anterior ao M1;
  - os **7 ladrilhos renderizados idênticos byte a byte** aos do M3.4, em cada modo.

**Item 3 interrompido: `Role` obrigatório em `Drawn`.** Há uma incompatibilidade entre itens aprovados:
- o adaptador do esquema 1 deve ser mantido (item 5);
- o esquema 1 não tem funções;
- o M2 proibiu o adaptador de inventá-las.

Tornar `Role` obrigatório na fábrica de `Drawn` impediria o adaptador de desenhar. A fábrica não foi alterada. Opções:

| Opção | Como | Avaliação |
|---|---|---|
| **A** (recomendada) | `Drawn` passa a exigir `Role`. Uma fábrica separada, `DrawnLegacy`, cria resultados **explicitamente marcados como esquema 1** (sem função, com `RuleRef` do arquivo legado). Só o adaptador a usa, e o resolvedor semântico não a enxerga. | O menor. Não inventa funções e torna impossível um `Drawn` semântico sem função. |
| B | O adaptador rotula a função pelo seletor do esquema 1 (faixa/mesmo sentido → `role.lane-boundary`, e assim por diante) | Atribui semântica a regras legadas: contradiz a decisão do M2 |
| C | O adaptador obtém a função pela candidatura do vocabulário comum | Exige carregar `packs/common/` no modo legado, mesmo quando o manifesto não o declara: acopla o caminho legado ao novo |
| D | Remover o adaptador | Contradiz o item 5 |

**Arquivos alterados no M3.5:**
- **Application:** `RegionalRules.cs` e `MarkingResolver.cs`;
- **Domain:** `BoundaryFacts.cs` (recebe `BoundaryFlow`); `BoundaryContext.cs` e `.meta` removidos;
- **checagens:** `JunctionChecks.cs`;
- **documentação:** esta proposta (§18) e o plano operacional;
- **links para o arquivo removido**, repontados para `BoundaryFacts.cs`: plano operacional (1), especificação de implementação (2) e catálogo (1). Só o destino do link mudou; o texto aprovado do catálogo não foi alterado.

O M4 e o M5 não foram iniciados.

### 18.1. Item 3 concluído — opção A, separação estrutural (14/12/2026)

**Decisão aprovada:** opção A. `DrawnLegacy` existe **exclusivamente como mecanismo de compatibilidade** do esquema 1.

**Contratos.**
- **Domain:** nova base abstrata `MarkingResult` (alvo, `RuleRef`, traços a desenhar). `ResolvedMarking` continua sendo o resultado semântico de cinco estados e agora **exige função em `Drawn`** (`ResolvedMarking.Drawn(target, group, ruleRef, role, origin)`, com recusa de função nula ou vazia).
- **Application:** novo tipo `DrawnLegacy` (selado, **sem propriedade de função**, `Schema = 1`).
  - O único construtor não é público e exige uma `RegionalRules.SchemaRule`: a entrada de regra do esquema 1, que também não tem construtor público e só existe dentro de regras carregadas do `markings.json`.
  - O adaptador (`MarkingResolver`) passa a produzir `DrawnLegacy` em vez de `ResolvedMarking`, sem inventar funções.
- **Contrato do cliente:** `IMarkingResolver` devolve listas de `MarkingResult`. O resolvedor semântico expõe só `ResolvedMarking` (o `SemanticTransition` tipado) e nunca `DrawnLegacy`.
- **Client:** `StripBuffers.Drawable` trata os tipos em **ramos distintos**:
  - `ResolvedMarking` desenha só em `Drawn`;
  - `DrawnLegacy` desenha sempre;
  - qualquer outro tipo é erro.

  Os dois tipos não são tratados como semanticamente equivalentes.

**Garantia estrutural (verificada por teste de arquitetura).**
- `DrawnLegacy` e `SchemaRule` não têm construtor público, e o construtor de `DrawnLegacy` exige `SchemaRule`.
- `DrawnLegacy` não deriva de `ResolvedMarking` e não tem `Role`.
- **Varredura do IL do resolvedor semântico:** cobre 35 corpos de método, incluindo os tipos aninhados gerados por funções locais e lambdas. Não há nenhuma referência a `DrawnLegacy`, `SchemaRule`, `RegionalRules`, `MarkingResolver` ou `MarkingCatalog` em campos, assinaturas ou instruções.
- **Controle positivo:** o mesmo varredor **encontra** `DrawnLegacy` no adaptador legado, o que prova que a detecção funciona.
- **Limite:** os dois tipos estão no mesmo assembly (Application). A barreira é de tipo e de construção, mais esse teste de arquitetura, e não uma barreira de assembly.

**Testes repetidos depois da conclusão.**
- **Suíte do modelo (.NET):** passou. A saída é igual à da primeira parte do M3.5, com a linha do M3.5 ampliada; nos caminhos comparados, cada um usa o seu tipo de resultado (`DrawnLegacy` no legado, `ResolvedMarking` no semântico).
- **`netstandard2.1`:** 0 avisos e 0 erros.
- **Unity, na cópia isolada:**
  - compilação sem erros;
  - suíte PlayMode da Unity: 1 teste, aprovado;
  - sonda do resolvedor semântico: 29 `Drawn` e 48 `Unsupported`, como no .NET;
  - grupo misto com GPU: 11 verificações e PNG idêntico ao anterior;
  - **malhas dos seis estágios idênticas byte a byte às do M3.4 nos dois modos** e entre os modos;
  - **os 7 recortes renderizados com GPU idênticos byte a byte** aos do M3.4, nos dois modos.

**Arquivos alterados nesta conclusão:**
- **Domain:** `MarkingResolution.cs`;
- **Application:** `RegionalRules.cs`, `MarkingResolver.cs`, `MarkingResolvers.cs` e `SemanticMarkingResolver.cs`;
- **Client:** `StripBuffers.cs` e `JunctionSurface.cs`;
- **checagens:** `JunctionChecks.cs`;
- **documentação:** esta seção e o plano operacional.

O M3.5 aguarda a aprovação final. O M4 e o M5 não foram iniciados.

## 19. Encerramento do M3 (14/12/2026)

O responsável aprovou o M3.5 e considerou o **M3 concluído (M3.1 a M3.5)**, sem reabrir etapas anteriores.

**Ressalva registrada:** `ResolvedMarking` pertence ao Domain e `DrawnLegacy` à Application. A ressalva está no fato de que `DrawnLegacy` e o resolvedor semântico **compartilham o assembly Application**. A proteção é estrutural: tipos distintos, construção restrita (só a partir de `SchemaRule`) e teste de arquitetura sobre o IL, sem barreira física entre assemblies.

**Próximo passo recomendado pelo responsável:** planejamento técnico do **M4**, que cobre continuidade geométrica individual dos traços, cálculo de arco, fase dos tracejados e ancoragem entre vias e transições. Primeiro vêm a revisão do escopo e os critérios de aceitação; a implementação só começa depois de autorizada. Nenhum commit ou push foi autorizado.
