# ADR 0007 — Regras regionais, jurisdição e consumo pelo motor

**Situação:** **aceita** (14/12/2026), com a ressalva do responsável do projeto registrada na §2.6. Esta ADR não altera a ADR 0004, a ADR 0006 nem o formato UWR.

Relacionados:
- [ADR 0004](0004-pacote-usa.md) — pacote USA e perfis estaduais;
- [ADR 0006](0006-unity.md) — Unity e domínio em C#;
- [05-pacotes-regionais](../produto/infraestrutura/05-pacotes-regionais.md) — modelo conceitual;
- [matriz de referências](../referencias/usa-referencias-viarias.md);
- [especificação da U04.3](../especificacoes/u04.3-sinalizacao-horizontal.md).

## 1. Contexto

O realismo técnico é o diferencial do produto. O Early Access é **USA-first**, com uma arquitetura preparada para outras regiões. Duas separações já estão decididas no plano conceitual:
- a [05-pacotes-regionais](../produto/infraestrutura/05-pacotes-regionais.md) separa o motor sem país (§3.1, §11.1), a herança declarada por propriedade (§4.2), os conflitos sem resolução silenciosa (§4.3), a rastreabilidade por propriedade (§7) e o conteúdo do comportamento (§8.3);
- a [ADR 0004](0004-pacote-usa.md) separa o pacote nacional dos perfis estaduais (`states/*.json`) e impede o carregador de inventar valores.

### 1.1. Divergências entre documentação e código

A implementação Unity (pós-ADR 0006) **ainda não segue** essas decisões no domínio viário:

| Documentado | Implementado em `b218f14`/`cdfb803` |
|---|---|
| Pacote carregado e validado por manifesto (`pack.json`), com perfis estaduais (ADR 0004, §5) | `SketchView` lê `packs/usa/roads.json` diretamente com `JsonUtility`. `pack.json` e `states/*.json` não são lidos pela Unity. O carregador da ADR 0004 (`PackLoader`) era da base Godot e não existe na base atual. |
| Regras de sinalização como dado regional (05, §6.5) | As regras de pintura estão no cliente Unity (`StripBuffers.SectionBoundary`) e no shader (`Landscape.shader`, período de tracejado de 7 m). |
| Save com referência ao pacote (ADR 0004, §7; 05, §11.6) | UWR1 não guarda pacote, versão nem subdivisão. Os perfis são referenciados por `ProfileId`. |
| Parâmetros regionais fora do motor (05, §11.1) | `CrosswalkProfile.Default` (`Domain/Crosswalk.cs`) define dimensões de travessia no domínio. Como o valor é injetável (`JunctionLayout.TryPlan(..., rules)`), o padrão está correto, mas o default fica no lugar errado. |

Essas divergências não são defeitos da U04.1 nem da U04.2: o laboratório priorizou a geometria. Esta ADR propõe como fechá-las **sem** uma camada abstrata grande.

### 1.2. Conflito com a visão "não usar Generic Pack"

A ADR 0004 aceitou um *Generic US State* (`states/generic.json`), declarado "ilustrativo" e restrito a tributos. Ele continua válido para o domínio fiscal. Para a infraestrutura viária, esta ADR propõe que **não exista** estado genérico: a referência padrão é o **MUTCD nacional**. Um valor sem fonte fica marcado como `dev-default`, não como "genérico". Não é preciso alterar a ADR 0004: a restrição vale só para regras técnicas viárias.

## 2. Decisão

### 2.1. Três responsabilidades

| Camada | Onde vive | O que contém | O que **não** contém |
|---|---|---|---|
| **Motor universal** | `Assets/Urbanworks/Domain` (sem Unity) | Geometria, seções, transições, junções, validação espacial, persistência. Primitivas de marcação: traço com deslocamento lateral, largura, padrão comprimento/vão em metros, composição de traços paralelos e recorte por máscaras. Também um **vocabulário de contexto** neutro derivado da geometria. | Cores legais, larguras normativas, limites de volume, nomes de países ou estados e qualquer "se for EUA…" |
| **Pacote regional** | `packs/<região>/` (dados) mais o carregador e o resolvedor em `Assets/Urbanworks/Application` (sem Unity) | Catálogo de marcações (semântica, aparência e padrão), tabela de aplicação (contexto → tipo de marcação), unidades de origem, referências por propriedade e estado de cada valor. | Código executável. Regras que exijam comportamento novo entram como capacidade do motor e só depois como dado (05, §8.3). |
| **Jurisdição** | `packs/<região>/states/*.json` (mecanismo existente da ADR 0004) | Sobreposição **explícita** de propriedades permitidas, como a largura de linha dentro da faixa nacional ou outra proporção de tracejado. Cada propriedade declara o modo de composição. | Redefinição livre do catálogo; estados genéricos para regras técnicas. |

O cliente Unity só renderiza: recebe traços já resolvidos (geometria, largura, cor como *token* de aparência, padrão). Não decide qual marcação se aplica.

### 2.2. Fluxo de consumo

```text
packs/usa/markings.json ──► Application: carregar + validar (erros com arquivo/caminho, nunca valor inventado)
states/<x>.json        ──►              compor (modos declarados) ──► RegionalRules imutável
                                                     │
Domain: geometria + vocabulário de contexto ─────────┤
                                                     ▼
                     Domain: gerador de marcações (função pura de geometria + RegionalRules)
                                                     ▼
                     Client: malha e material (sem regra)
```

- `RegionalRules` é um objeto imutável passado ao domínio, como o `CrosswalkProfile` já é passado a `JunctionLayout.TryPlan`. O domínio não abre arquivos nem conhece o pacote.
- A composição é determinística. Um conflito não declarado é erro de carregamento (05, §4.3).
- A geração é **derivada** e reconstruída de forma determinística a partir da rede e das regras. Nada de marcação é persistido no UWR.

### 2.3. Vocabulário de contexto (motor)

O motor descreve **fatos geométricos e de composição**, nunca obrigações:
- tipo das bandas vizinhas (`TravelLane`, `Median`, `BikeLane`…, os mesmos de `roads.json`);
- relação de fluxo (mesmo sentido, sentidos opostos, sem fluxo);
- posição (borda esquerda, borda direita, interior);
- adjacência a canteiro ou barreira;
- presença de transição;
- banda nascendo ou desaparecendo;
- variação do número de faixas no sentido.

O pacote mapeia combinações desse vocabulário para tipos de marcação. Fatos que o jogo ainda não modela, como volume diário (ADT), classe funcional oficial, zonas de ultrapassagem e área urbana ou rural, **não** são inventados. Uma regra que dependa deles fica marcada como dependente de dado ausente e **não** é aplicada como norma (§2.6).

### 2.4. Rastreabilidade obrigatória

Cada tipo de marcação e cada valor numérico do pacote leva:
- `reference_id`, apontando para a [matriz](../referencias/usa-referencias-viarias.md);
- seção;
- categoria (`standard`, `guidance`, `option` ou `dev-default`);
- valor e unidade originais.

O carregador recusa valor numérico sem estado declarado.

### 2.5. Pacotes personalizados (futuro)

Usam o mesmo esquema, com `official: false` e identificação visível no jogo. Não são implementados no EA. O esquema não deve impedir que existam.

### 2.6. Ressalva do aceite (responsável do projeto, 14/12/2026)

1. O pacote USA determina **explicitamente** a aplicação de cada marcação com base na referência técnica correspondente.
2. O motor universal apenas interpreta e executa essas definições.
3. Sem regra validada, nenhuma marcação é inventada nem apresentada como comportamento normativo.
4. Defaults provisórios ficam isolados, identificados como `dev-default` e nunca contam como conformidade com o MUTCD.
5. A aplicação de linhas centrais considera a configuração da via e as condições das referências aplicáveis, não só a quantidade de faixas.

Por isso, o default proposto para a linha central ("toda via de mão dupla com 2 ou mais faixas") **não foi aprovado**. A definição normativa das marcações do pacote USA fica para a etapa correspondente (U04.3c), depois da conferência das fontes oficiais. Até lá, o comportamento de pintura existente continua como está, sem regra nova.

## 3. Alternativas descartadas

- **Regras de pintura no cliente Unity** (situação atual): mistura apresentação e regra e impede outra região sem reescrita.
- **Scripts ou expressões arbitrárias no pacote:** viram código regional e não são verificáveis.
- **Um pacote completo por estado:** duplica o nacional e esconde divergências.
- **"Generic Pack" como base técnica:** criaria regras sem fundamento com aparência de padrão.
- **Gravar as marcações no save:** duplicaria dado derivado e quebraria o UWR1.

## 4. Consequências

- **U04.3:** a primeira entrega (continuidade nas transições) pode preservar as regras atuais. A migração das regras para o pacote vem em incrementos seguintes ([plano](../especificacoes/u04.3-sinalizacao-horizontal.md#6-entrega-6--plano-de-implementação)).
- **Save:** o UWR1 continua igual. Como as marcações são derivadas, trocar a versão do pacote muda a aparência de uma cidade salva. A referência regional no save (pacote, versão, subdivisão) exige uma ADR própria de formato antes de ser implementada.
- **`CrosswalkProfile.Default`:** o default passa a ser marcado como `dev-default`. Os valores de pacote passam a ser injetados como o restante de `RegionalRules`.

## 5. Pendências de implementação

1. Formato e localização dos arquivos: `packs/usa/markings.json` ou a subpasta `traffic-control/markings` (05, §8).
2. Lista fechada dos modos de composição por propriedade na jurisdição para o EA: proposta de usar só `replace` dentro de uma faixa declarada e `restrict`.
3. Validação de `pack.json` pela Unity (hoje ignorado).
4. ADR de formato para a referência regional no save.
