# Proposta de ADR — `UWS1` versão 2: infraestrutura física adicional e oferta de mobilidade

> **Situação:** proposta para revisão (16/12/2026). **Não é ADR aceito** e não autoriza implementação. Não altera o [ADR 0008](../../decisoes/0008-persistencia-territorial.md).
>
> **Decisões do responsável que esta proposta aplica:**
> - um único ADR com este título; cada seção atribuída ao seu dono; a versão do contêiner é um fato único do arquivo;
> - nome **`UWS1` versão 2** ("UWS2" não é nome válido);
> - seções sempre presentes, gravadas vazias quando não há conteúdo;
> - trem urbano fora do EA;
> - pelo menos um perfil sem degraus no EA.
>
> **Base:** [04 §6](04-matriz-dependencias-e-decisoes.md), [05 §4](05-fechamento-contratos.md), [ADR 0008](../../decisoes/0008-persistencia-territorial.md) §1–§11.

## Contexto

- O ADR 0008 definiu o contêiner `UWS1` versão 1. Ele tem cabeçalho com assinatura, **versão do contêiner** (`uint16`) e `flags`, e exatamente três seções obrigatórias em ordem canônica: `NETW` (carga UWR intacta), `TERR` e `LOTS`. Seção desconhecida ou duplicada é recusada; não há seções opcionais. Uma classificação nova "com versão nova do contêiner" foi prevista (ADR 0008 §3).
- O transporte coletivo é obrigatório no EA (ônibus, BRT como modalidade do ônibus, VLT, metrô subterrâneo). Ele exige persistir entidades que a versão 1 não comporta: estruturas, rede ferroviária, elementos pedonais explícitos, paradas e estações, linhas e serviços.
- **Donos dos dados [Fato]:**
  - a **infraestrutura física** pertence à Engenharia Viária / Core viário (matriz de propriedade, linha 50, aprovada; S04 §2.2 e §3; Engenharia Viária, linha 38);
  - a **oferta** pertence ao S04 (S04 §2.1).
- **Restrição permanente:** não alterar a UWR1 nem criar persistência nova sem ADR.

## Problema

Persistir as novas redes físicas e a oferta de mobilidade:
- sem alterar o formato da rede viária nem o ADR 0008;
- com dono único por dado;
- com versionamento independente por seção;
- com compatibilidade total com UWR1–UWR6 e `UWS1` versão 1;
- sem gravar o que é derivado.

## Decisão proposta

### 1. Contêiner

| Campo | Valor na versão 2 |
|---|---|
| Assinatura | `UWS1` (inalterada) |
| Versão do contêiner | **2** |
| `flags` | 0 |
| Tabela de seções | mesmo formato do ADR 0008 §1: identificador de 4 bytes ASCII, versão do esquema, deslocamento, tamanho |
| `sectionCount` | **exatamente 8** na versão 2 |

**A versão do contêiner é única para o arquivo.** Uma seção nova ou uma mudança de obrigatoriedade sobe a versão do contêiner. Uma mudança de esquema dentro de uma seção sobe só a versão do esquema dessa seção (ADR 0008 §9).

### 2. Seções, ordem canônica e donos

| Ordem | Seção (candidata) | Conteúdo | Dono do dado | Esquema inicial |
|---|---|---|---|---|
| 1 | `NETW` | rede viária: carga UWR intacta, como na versão 1 | Core viário | inalterado |
| 2 | `TERR` | terreno natural | Território / Core | inalterado |
| 3 | `LOTS` | lotes | S02 (C2) | inalterado |
| 4 | `STRC` | estruturas (pontes, viadutos, túneis, portais), rodoviárias e ferroviárias, e a relação "carrega" (estrutura → trecho que sustenta ou envolve) | **infraestrutura física** | 1 |
| 5 | `RAIL` | rede ferroviária: nós, trechos (eixo e greide pelo mesmo núcleo de traçado), AMVs com movimentos permitidos, embutimento numa via (`roadId` + intervalo + linhagem) | **infraestrutura física** | 1 |
| 6 | `PEDX` | elementos pedonais **explícitos**: caminhos fora da via, travessias no meio da quadra, passarelas, circulação vertical com atributos físicos (degrau, rampa, elevador) | **infraestrutura física** | 1 |
| 7 | `STOP` | parte **física** de paradas e estações: plataformas, caixa da estação, acessos físicos e suas ligações pedonais, modelo parametrizado | **infraestrutura física** | 1 |
| 8 | `SERV` | **oferta:** pontos de serviço (que plataforma atende que linhas), linhas, itinerários, padrões de serviço (frequência por período, com referência a um conjunto de períodos), tipo de veículo por linha, estado da linha (ativa ou suspensa, com motivo) | **S04** | 1 |

**Notas:**
- Os nomes são **candidatos**, a confirmar no aceite.
- As calçadas ao longo das vias **não** vão para `PEDX`: são derivadas das bandas `Sidewalk` da rede viária.
- O grafo pedonal, o grafo operacional, a alocação e a acessibilidade **não** são persistidos.

### 3. Obrigatoriedade

- As oito seções são **obrigatórias** na versão 2.
- Uma cidade sem transporte coletivo grava `STRC`, `RAIL`, `PEDX`, `STOP` e `SERV` **vazias**, com os contadores presentes.
- "Ausência" de uma seção só existe em arquivos de versões anteriores.
- Seções opcionais ou ignoráveis continuam **não existindo**.

### 4. Identidade

- Um contador monotônico por tipo de entidade, gravado na seção do dono mesmo sem entidades:
  - `nextStructureId`;
  - `nextRailNodeId` e `nextRailSegmentId`;
  - `nextPedElementId`;
  - `nextStopId`;
  - `nextServicePointId`;
  - `nextLineId`.
  
  Os nomes seguem o ADR 0009.
- IDs nunca reutilizados. Propostas não consomem IDs (mesma prova de alocador do ADR 0008 §5.3, a repetir para cada contador).
- **Linhagem:** divisão e fusão de trechos ferroviários publicam linhagem (`Same`, `Split`, `Merge`, `New`), no mesmo padrão das vias (C2 §5.4). Referências de outras seções seguem a linhagem.

### 5. Referências entre seções

| De → para | Forma |
|---|---|
| `STRC` → `NETW` / `RAIL` | ID do trecho e intervalo `[s0, s1]` carregado |
| `RAIL` → `NETW` (embutimento) | `roadId` + intervalo + lado |
| `PEDX` → `NETW` / `STOP` / `LOTS` | ID do nó ou elemento de ligação |
| `STOP` → `NETW` / `RAIL` / `STRC` / `PEDX` | ID do trecho e posição; estrutura que contém a estação; ligações dos acessos |
| `SERV` → `STOP` | ID da plataforma, para o ponto de serviço |
| `SERV` → `NETW` / `RAIL` | itinerário como sequência de IDs de trecho com sentido |

**Leitura:**
- Referência a ID inexistente = **recusa do arquivo** (integridade), sem estado parcial.
- Uma linha **semanticamente** inválida (por exemplo, depois de mudar a versão do algoritmo de validação) abre **suspensa com diagnóstico**. **Nunca é apagada.**

### 6. Serialização

- Ordem canônica das seções (§2).
- Dentro de cada seção, entidades por ID crescente.
- `double` conforme as regras do ADR 0008 §5.2.
- Sem texto livre, salvo nomes de exibição de linhas e pontos de serviço, em UTF-8 com tamanho limitado (a decidir).
- Duas serializações do mesmo estado produzem os mesmos bytes.

### 7. Compatibilidade e migração

| Arquivo aberto | Abertura | Ao salvar (P1) |
|---|---|---|
| UWR1–UWR6 | regras do ADR 0008 (terreno plano, sem lotes) + seções novas vazias | `UWS1` versão 2 |
| `UWS1` versão 1 | `NETW`, `TERR`, `LOTS` + seções novas vazias | `UWS1` versão 2 |
| `UWS1` versão 2 | completo | idempotente |
| `UWS1` com versão > 2 | **recusa** com mensagem ("arquivo de versão mais nova") | — |

- O arquivo antigo nunca é alterado na leitura. A conversão só ocorre ao salvar.
- **Equivalência semântica obrigatória** de `NETW`, `TERR` e `LOTS` depois da migração.
- Contadores das seções novas em arquivos migrados: valor inicial 1.

### 8. Integridade e gravação

As mesmas do ADR 0008:
- SHA-256 sobre o conteúdo anterior aos 32 bytes finais;
- gravação atômica com flush, verificação do temporário e substituição;
- limites verificados antes de alocar memória.

Os limites por seção são provisórios e calibrados na implementação.

### 9. O que não é gravado

- Calçadas derivadas.
- Grafos pedonal e operacional.
- Matrizes de tempo.
- Alocação, filas e acessibilidade.
- Classificação da relação vertical (em nível, elevado, subterrâneo).
- Avaliações e diagnósticos.

Tudo isso é recalculado na abertura pela referência integral.

### 10. Condição de ativos

- **Não** há campos de condição nesta versão (D-04b).
- Quando o ADR de idade e condição for aceito, a condição entra como **versão nova do esquema** da seção do dono (por exemplo, `STRC` 2, `RAIL` 2). Isso não exige versão nova do contêiner, salvo se surgir uma seção nova.

### 11. Ferramentas

O extrator da carga `NETW` (pré-requisito do P1 no ADR 0008) passa a extrair também as seções novas para *dumps* e auditoria.

## Critérios de aceitação (para o marco de implementação, quando autorizado)

1. Ida e volta byte a byte para estados com e sem transporte coletivo.
2. Abrir e salvar sem alteração reproduz os mesmos bytes.
3. UWR1–UWR6 e `UWS1` versão 1 abrem e salvam como versão 2, com equivalência semântica das seções antigas e seções novas vazias.
4. Versão de contêiner desconhecida é recusada; seção desconhecida, duplicada, fora de ordem ou ausente é recusada.
5. Referência quebrada entre seções é recusada, sem estado parcial.
6. Os derivados recalculados (grafos, acessibilidade) são iguais antes de salvar e depois de reabrir.
7. Uma linha suspensa reabre suspensa, com o mesmo motivo.
8. Os contadores não regridem (salvar → reabrir → criar entidade nova = ID maior que todos os anteriores).
9. Serialização determinística (duas serializações independentes = mesmos bytes).
10. Tudo verificável sem a Unity (suíte do modelo).

## Alternativas consideradas

| Alternativa | Motivo da recusa |
|---|---|
| Dois ADRs (infraestrutura física × oferta) | modularidade falsa: a versão do contêiner é única por arquivo [Decisão do responsável] |
| Assinatura nova "UWS2" | o ADR 0008 já tem campo de versão; "UWS2" não é nome válido [Decisão do responsável] |
| Tudo na carga UWR (UWR7) | acopla domínios à versão da rede; contraria o ADR 0008 |
| Uma seção única de mobilidade | mistura físico com oferta; ritmos e donos diferentes |
| Seções opcionais | complica a validação; "ausência" deixaria de significar "arquivo antigo" |

## Consequências

- O leitor passa a aceitar as versões 1 e 2 do contêiner; o gravador grava só a versão 2.
- Cada nova seção tem um único escritor (o dono).
- O ADR 0008 continua válido para a versão 1 e para as três seções originais.

## Pontos ainda abertos

1. Nomes finais das seções.
2. Limites numéricos por seção.
3. Texto livre (nomes de linhas e pontos): codificação e tamanho máximo.
4. Se a referência a um "conjunto de períodos" em `SERV` usa um identificador do Core ou uma cópia da definição (depende de D-05).
5. Momento de aceite em relação ao marco de estruturas e ao primeiro marco de ônibus.
