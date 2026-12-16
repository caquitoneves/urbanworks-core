# 0009 — Idioma do código: inglês

**Data:** 2026-12-15 · **Situação:** aceita (instrução expressa do responsável, 15/12/2026)

> **Aplicação na Unity.** Vale para a base Unity ([ADR 0006](0006-unity.md)): domínio, aplicação, cliente, editor, ferramentas e verificações. Registrado na pasta de desenvolvimento.

## Contexto

- **Identificadores:**
  - o levantamento de 15/12/2026 cobriu 86 arquivos C# de `Assets/Urbanworks`, `Assets/Tests` e `Tools`;
  - os identificadores já estão quase todos em inglês;
  - a única família em português é a de `Trecho`, em `Domain/StrokePhases.cs`: `Trecho`, `Trechos`, `ReusedTrechos`, `InheritedTrechos`, `RecomputedTrechos`, `TrechoOrder` e variáveis locais `trecho` / `trechos`;
  - essa família é usada em `Tools/Urbanworks.Model.Checks/JunctionChecks.cs`.
- **Comentários e textos:** estão em português. São cerca de 600 linhas de comentário e cerca de 900 literais de texto. Entre os literais:
  - mensagens de exceção;
  - mensagens das verificações;
  - registros;
  - mensagens do domínio mostradas ao jogador.
- **Tradução atual:** o domínio devolve frases em português, e o cliente as traduz comparando o texto literal (`Client/InfrastructureHud.cs`, 69 casos). Traduzir uma frase do domínio sem atualizar o cliente quebra a tradução em silêncio.
- **Interface:** a especificação de interface pede inglês por padrão e pt-BR selecionável, com mensagens de domínio traduzíveis ([interface-e-hud](../especificacoes/interface-e-hud.md), seção de idioma).
- **Documentação e comunicação:** o projeto se documenta e se comunica em pt-BR (`CODEX-CONTINUIDADE.md`). Isso não muda.
- **Séries do M4.5:**
  - os instrumentos das séries A/B/B′, numa cópia isolada, referenciam `StrokePhases.Result.Trechos`, `RecomputedTrechos` e `InheritedTrechos`;
  - as evidências gravadas usam nomes de contador como `4.phase_trechos` e `5.phase_inherited_trechos`.

## Decisão

1. **Identificadores em inglês, sempre:**
   - tipos, membros, variáveis, parâmetros e namespaces;
   - valores de enum, constantes e símbolos de compilação;
   - nomes de arquivos de código e de testes.
2. **Comentários de código em inglês** em todo código novo ou alterado.
3. **Textos para o desenvolvedor em inglês:** mensagens de exceção, de verificação e de asserção, registros e diagnósticos.
4. **Textos para o jogador não ficam fixos no código do domínio:**
   - o domínio publica **códigos** (identificador estável, em inglês, com parâmetros);
   - o cliente os traduz pela localização, em inglês por padrão e pt-BR;
   - a comparação de frases literais (Contexto) é substituída por esses códigos na migração.
5. **Formatos persistidos e chaves de dados em inglês:**
   - chaves, nomes de seção e de campo seguem o item 1;
   - o que já está gravado (*magic* `UWR1`–`UWR6`, chaves dos pacotes, nomes de contador nas evidências) **não é renomeado retroativamente**;
   - um rótulo gravado em evidência é dado histórico.
6. **Documentação em pt-BR:**
   - os documentos citam os elementos de código pelo nome em inglês;
   - nomes em português que aparecem como tipos ou estados em propostas anteriores são **descritivos**;
   - a implementação usa o equivalente em inglês. Os já identificados estão na tabela abaixo.

| Proposta | Nome no documento | Nome no código |
|---|---|---|
| C2 · estados de avaliação | `Válido`, `VálidoComFrentesPerdidas`, `Inválido`, `Pendente`, `Inconclusivo`, `RegraIndisponível` | `Valid`, `ValidWithLostFrontages`, `Invalid`, `Pending`, `Inconclusive`, `RuleUnavailable` |
| C2 · estado em revisão (consolidação do S04, §4.2) | `SemAcesso` | `NoValidFrontage`, com `RequiresOtherSystemAnalysis` |
| C2 · linhagem das vias | `Mesma`, `Divisão`, `Fusão`, `Nova` | `Same`, `Split`, `Merge`, `New` |
| Código atual | `StrokePhases.Trecho` e derivados | `StrokePhases.Run` e derivados (§ Migração) |

7. **Fora do escopo deste ADR:**
   - **dados dos pacotes regionais** (`packs/*`): valores como nomes de perfis seguem as regras do pacote e o M5;
   - **textos de interface** já traduzidos por localização.

## Migração do código existente

**Identificadores** (pequeno, mecânico, decidido):

| Atual | Novo |
|---|---|
| `StrokePhases.Trecho` | `StrokePhases.Run` |
| `Result.Trechos`, `Work.Trechos`, campo `trechos` | `Runs`, `runs` |
| `ReusedTrechos`, `InheritedTrechos`, `RecomputedTrechos` | `ReusedRuns`, `InheritedRuns`, `RecomputedRuns` |
| `TrechoOrder` | `RunOrder` |
| locais `trecho`, `trechos` | `run`, `runs` |

- **Momento:** a troca precisa coincidir com a consolidação do M4.5 na base, ou acontecer depois dela.
  - O código do M4.5 ainda está sem commit e em medição.
  - Renomear antes disso faz a pasta de desenvolvimento divergir do código medido e quebra a compilação dos instrumentos das séries, que usam esses nomes.
  - Os nomes de contador já gravados nas evidências ficam como estão (item 5).
- **Comentários e textos para o desenvolvedor:** migram numa etapa própria, ou quando o arquivo é alterado.
- **Mensagens ao jogador:** migram junto com a troca da comparação de frases por códigos (item 4), numa única alteração. Assim a tradução não se perde.
- **Verificação:** cada etapa de migração exige as verificações do modelo (`Tools/Urbanworks.Model.Checks`) sem regressão e a compilação na Unity.

## Consequências

- O código novo de C2, U09 e etapas seguintes nasce em inglês. Os nomes das propostas são traduzidos ao implementar, sem alterar os documentos aprovados.
- Uma revisão de código pode recusar um identificador em português.
- A migração dos textos ao jogador exige o catálogo de códigos de mensagem, que hoje não existe. É trabalho próprio, com estimativa a fazer.
- **Nenhum documento existente é alterado por este ADR.** O ADR 0008 já usa identificadores em inglês nos campos do formato (`nextLotId`, `roadId`, `sectionCount`).

## Relacionados

- [ADR 0006](0006-unity.md) — Unity e domínio em C#;
- [ADR 0008](0008-persistencia-territorial.md) — persistência territorial;
- [interface-e-hud](../especificacoes/interface-e-hud.md) — idioma da interface;
- [consolidação do Sistema 04](../propostas/sistema-04-mobilidade/01-consolidacao.md) — estados `NoValidFrontage` e `RequiresOtherSystemAnalysis`.

## Atualização — 16/12/2026: migração dos identificadores executada

- A migração da família `Trecho` (§ Migração do código existente) foi feita no commit `3c42624`, junto com a consolidação do M4.5 aprovada pelo responsável.
- Nomes finais: `StrokePhases.Run`, `Runs`, `runs`, `run`, `RunOrder`, `ReusedRuns`, `InheritedRuns`, `RecomputedRuns`.
- **Conflito resolvido na migração:** a função local `Run` de `StrokePhases.Walk` passou a `TraceRun`, para não coincidir com o nome do tipo.
- **Verificação:** IL idêntico antes e depois (964 métodos do modelo e 498 das verificações; só os 20 nomes previstos mudaram nos metadados); suíte do modelo com a mesma saída; builds sem avisos.
- **Preservados:** textos, mensagens e os rótulos de contadores das evidências (`4.phase_trechos`, `5.phase_inherited_trechos`).
- **Fora da migração:** os instrumentos A/B/B′, na cópia isolada de medição, continuam com os nomes antigos e precisam ser atualizados se forem reutilizados.
- **Etapa própria:** comentários e mensagens em português seguem os itens 2 a 4 deste ADR.
