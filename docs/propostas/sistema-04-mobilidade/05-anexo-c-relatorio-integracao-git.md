# Anexo C · Relatório da integração Git (opção C): resultado no clone, **aguardando autorização para o push**

> **Data:** 16/12/2026. Executada a opção (C) autorizada pelo responsável: um clone novo do remoto.
> - **Sem push.**
> - A base e a árvore de desenvolvimento **não foram tocadas**.
> - O plano de origem é o [Anexo B](05-anexo-b-plano-integracao-git.md).

## 1. O que foi feito

| Passo | Comando (resumo) | Resultado |
|---|---|---|
| 1. Clone | `git clone https://github.com/caquitoneves/urbanworks-core.git C:/dev/urbanworks/integracao-git` | `main` = `a002e67`; formato **SHA-256** confirmado |
| 2. Trazer o `main` local | `git fetch C:/dev/urbanworks/base main:local-main` (só leitura na base) | `local-main` = `9542f5d` |
| 3. Comparação | interseção dos arquivos alterados desde `cdfb803` | **só `docs/README.md`**, confirmado |
| 4. Branch | `git switch -c integracao/visao-e-m43 local-main` | criada no clone |
| 5. Merge | `git merge --no-ff --no-commit main` | um conflito, em `docs/README.md` |
| 6. Resolução | linha de links: os dois lados juntos | sem marcadores remanescentes |
| 7. Commit do merge (no clone) | mensagem em pt-BR, com coautoria | **`d799a59`**, pais `9542f5d` (local) e `a002e67` (remoto) |

## 2. Resolução do conflito

**Antes**, dois lados:
- **Local:** `Engenharia e mobilidade · Catálogo de infraestrutura · Catálogo inicial USA · Integração com o editor`
- **Remoto:** `Produto: visão e conteúdo · Engenharia e mobilidade · Catálogo de infraestrutura · Integração com o editor`

**Depois:**
> `[Produto: visão e conteúdo](produto/README.md) · [Engenharia e mobilidade](03-engenharia-viaria.md) · [Catálogo de infraestrutura](produto/infraestrutura/00-catalogo-mestre-infraestrutura.md) · [Catálogo inicial USA](produto/usa-p0-road-elements-catalog.md) · [Integração com o editor](planos/plano-reestruturacao-editor-viario-hud.md)`

O resto de `docs/README.md` mesclou automaticamente: o aviso "Direção do jogo" e a linha da Visão do Jogo na tabela de autoridade.

## 3. Validação

| Verificação | Resultado |
|---|---|
| Diferença do resultado em relação ao `main` local | **exatamente os 4 arquivos do remoto**: `M docs/02-modelo-de-produto.md`, `M docs/README.md`, `A docs/produto/README.md`, `A docs/produto/visao-do-jogo.md` |
| `docs/02-modelo-de-produto.md` | idêntico à versão do remoto (o lado local não o alterou) |
| Documentos do lado local íntegros (hash do *blob* igual ao do `main` local) | ADR 0007, plano operacional, especificação U04.3, catálogo inicial USA: **iguais** |
| Links relativos em `docs/README.md`, `docs/produto/README.md`, `docs/produto/visao-do-jogo.md` e `docs/02-modelo-de-produto.md` | **64 verificados, 0 quebrados** (verificação de existência de arquivo, não de âncoras) |
| `visao-do-jogo.md` presente | sim, em `docs/produto/` |
| Envio futuro | `origin/main` é ancestral de `d799a59`: o push para `main` será **fast-forward** |
| Diferença total em relação ao `origin/main` | 188 arquivos (o trabalho local do M4.3 que nunca foi enviado) |
| Árvore de trabalho do clone | limpa |

**Observação de consistência (não corrigida):**
- O `docs/produto/README.md` do remoto lista os documentos da pasta `produto/`, mas **não** cita o `usa-p0-road-elements-catalog.md`, que o lado local criou na mesma pasta.
- Não é conflito de Git. A resolução se limitou ao conflito.
- **[Rec.]** Acrescentar o item num commit documental posterior, com autorização.

## 4. Estado das árvores (não tocadas)

| Árvore | HEAD | Alterações pendentes |
|---|---|---|
| `C:/dev/urbanworks/base` | `9542f5d` | **18** (as do M4.5), sem mudança |
| `C:/dev/urbanworks/desenvolvimento` | `9542f5d` | as mesmas **18** do M4.5 (13 rastreadas + 5 novas); além delas, fora de commit, o `docs/decisoes/README.md` alterado, os ADRs 0008 e 0009 e as propostas |
| Worktree do Codex (`docs/reestruturacao-documental`) | `a002e67` | não tocado |
| `C:/dev/urbanworks/integracao-git` (novo) | `d799a59` em `integracao/visao-e-m43` | limpo |

O `origin/main` da base continua `a002e67`: o *fetch* foi feito no clone, não na base.

## 5. O que depende de autorização

1. **Push** (pedido agora): `git -C C:/dev/urbanworks/integracao-git push origin integracao/visao-e-m43:main`. É um avanço direto de `a002e67` para `d799a59`, sem forçar nada. Uma alternativa é enviar a branch e abrir um PR.
2. **Depois do push confirmado** (passo 2 do plano):
   - atualizar a base e a desenvolvimento para `d799a59`, preservando as 18 alterações do M4.5;
   - os quatro arquivos do remoto não coincidem com nenhum arquivo do M4.5, portanto a atualização não conflita com o trabalho local. **[Interp.]**
3. **Passo 3 (commit do M4.5 com `Trecho` → `Run`):** espera a aprovação formal do M4.5. O §1.4 do pedido ficou com o marcador "[INSIRA AQUI]", sem escolha entre as opções A e B. O M4.5 é tratado como **aberto**.
4. **Passo 4:** ADRs 0008 e 0009 na linha principal, propostas, registro da "cidade que envelhece" e o item do catálogo no `produto/README.md`.
