# ADR 0004 — Pacote regional dos EUA como validação da Fase 1

> **Aplicação na Unity · 13/12/2026.** Consulte o [ADR 0006](0006-unity.md). O registro abaixo conserva a motivação e as decisões originais. Exemplos técnicos e evidências da base anterior têm valor histórico.

**Situação:** aceita (12/12/2026, passo 9 da Fase 1)

## Contexto

O plano previa `packs/brazil` como pacote de validação do passo 9. A estratégia de produto passou a ser **USA-first** no
Early Access (Modelo de Produto, seção 11.2): o pacote americano é a experiência regional completa e oficialmente
suportada no lançamento do EA; o Brasil vira o primeiro DLC planejado depois do EA.

O passo 9 precisa provar duas coisas ao mesmo tempo:
- o modelo de dados regional não é brasileiro;
- o Core não conhece país nenhum.

## Decisão

1. **`packs/usa` é o pacote ativo** nos testes e nas cenas do passo 9. `packs/brazil` tem só um `pack.json` com
   `status: "future"`, sem dados; os documentos de estratégia descrevem o conteúdo planejado.
2. **Hierarquia de governo genérica no Core.** Os níveis são federal, estadual, condado, município, *township*,
   distrito escolar e distrito especial; cada pacote usa os que o país tem. Cada receita declara:
   - quem a institui (a competência);
   - quem a arrecada;
   - quem a recebe, com a parte de cada entidade.

   Quem arrecada não é necessariamente quem recebe. Por exemplo, o condado cobra o imposto predial e o divide entre
   cidade, distrito escolar e distritos especiais. `FlowsToMunicipalTreasury` e `TransferShare` são **derivados** dos
   beneficiários, não declarados à parte, e assim não podem contradizê-los.
3. **Perfis estaduais sobrepõem o pacote nacional.** Um perfil troca alíquotas e desliga receitas que lá não existem
   (o Texas desliga o imposto de renda estadual). Nenhum estado vira padrão nacional.
4. **Generic US State** (`states/generic.json`, perfil padrão do pacote) é um perfil plausível e documentado. Não é um
   estado real nem a média dos 50 estados:
   - imposto predial de 1,0%;
   - vendas estadual de 4,0%;
   - renda estadual de 5%;
   - financiamento escolar híbrido.

   Texas e Califórnia são aproximações documentadas.
5. **O carregador não inventa nada.** `PackLoader.Load` é síncrono e recebe `caminho → Stream` (o Core não abre
   arquivos). Devolve o pacote **ou** a lista de erros (arquivo, caminho JSON, linha); nunca lança exceção por dado ruim
   nem troca dado inválido por um valor que pareça válido. As seções seguem duas regras:
   - seção não listada no `pack.json` é ausência legítima;
   - seção listada e com problema é erro.

   Campo desconhecido também é erro, o que pega erro de digitação.
6. **Fonte única das regras de lote.** Uma cidade de pacote só nasce por `RegionalPack.CreateCity`, que copia as regras
   do `zoning.json` e grava a referência (pacote, versão, perfil). O construtor público de `CityState` é a fonte
   explícita para mapas inventados e cenas de teste e não aceita referência regional. O save guarda uma cópia das regras
   (é autossuficiente, passo 8). `Divergences` compara a cidade com o pacote instalado e devolve a lista do que difere;
   quem chama decide o que fazer.
7. **Save versão 2** guarda a referência regional e as construções. A migração v1 → v2 só acrescenta campos: sem pacote
   e sem construções.
8. **Teste de agnosticismo:** o código do Core (sem os comentários) e os nomes de tipos e membros (por reflexão) não
   contêm `usa`, `brazil` nem `brasil` como palavra.

## Alternativas descartadas

- **Manter `packs/brazil` como validação e acrescentar o pacote americano depois.** Contraria o USA-first e deixaria o
  modelo de dados ser desenhado em torno de IPTU/ISS/FPM.
- **`FlowsToMunicipalTreasury` como booleano declarado no JSON.** Pode divergir das partes declaradas; derivado não
  pode.
- **Pacote vazio com valores padrão quando o carregamento falha.** Seria regra regional inventada no Core.
- **Regras de lote no `CityState` independentes do pacote.** Duas fontes de verdade que podem divergir.

## Consequências

- Na Fase 3 o orçamento escolar fica naturalmente separado do municipal: a escola é beneficiária própria do imposto
  predial e dos repasses estaduais de educação.
- O Brasil entra como outro pacote, sem mudança no Core: IPTU, ISS e ITBI municipais; FPM e cota do ICMS como
  repasses; IR federal sem parte municipal.
- Perfis de via ainda moram no código das cenas (`ReferenceProfiles`). Passá-los para o pacote fica pendente (abaixo).

## Pendências

1. **Tabela tributária no save (Fase 3):** decidir se o save copia a tabela inteira ou só a referência. Depende de como
   as políticas municipais vão alterar alíquotas por cidade.
2. **Perfis de via como dado do pacote:** o plano previa `road-profiles.json` no pacote. O passo 9 não o incluiu
   (perfis continuam em `ReferenceProfiles`). Entra quando a Fase 2 gerar malhas a partir dos perfis ou antes, se a UI
   de escolha de perfil pedir.
3. **Zonas por lote (Fase 2):** as zonas do `zoning.json` já carregam recuos, pavimentos e taxa de ocupação, mas na
   Fase 1 todo lote usa as regras de lote da cidade. Aplicar a zona de cada lote é do Lot Layout.
4. **Condições de aplicação de uma receita** (ex.: imposto local sobre renda só onde permitido), formas de governo
   municipal, *home rule*, códigos de construção, dívida e zonas de matrícula: fases futuras
   ([referência funcional](../referencias/usa-regional-reference.md)).
