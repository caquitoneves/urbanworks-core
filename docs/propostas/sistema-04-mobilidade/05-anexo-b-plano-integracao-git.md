# Anexo B · Plano de integração Git (`main` local × `origin/main`)

> **Situação:** plano **preparado, não executado** (16/12/2026). Nada aqui foi rodado, salvo comandos de leitura.
> - Nenhuma ação de escrita sem autorização expressa do responsável.
> - Proibido: `push`; `merge` na árvore de desenvolvimento; commit das 18 alterações do M4.5.
>
> **Contexto:** auditoria do [04 §7](04-matriz-dependencias-e-decisoes.md).

## 1. Estado verificado (somente leitura)

| Item | Valor |
|---|---|
| Formato de objetos | **SHA-256** (`git rev-parse --show-object-format`) |
| `main` local | `9542f5d` (14/12, 11:47), em `C:/dev/urbanworks/base` e na cópia `C:/dev/urbanworks/desenvolvimento` (que tem um `.git` **próprio**, cópia da base, com o mesmo remoto) |
| `origin/main` | `a002e67` (14/12, 20:16), merge do PR #1 |
| `docs/reestruturacao-documental` | `a002e67`, **aberto num worktree do Codex** (`C:/Users/Dinho/.codex/worktrees/reestruturacao-documental/urbanworks-core`), registrado no `.git` da **base** |
| Ancestral comum | `cdfb803` (13/12) |
| Exclusivo do remoto | `M docs/02-modelo-de-produto.md`, `M docs/README.md`, `A docs/produto/README.md`, `A docs/produto/visao-do-jogo.md` |
| Exclusivo do local | 188 arquivos (100 adicionados, 88 modificados): M4.3, HUD, ADR 0007, especificações de marcações, plano operacional, pacotes `packs/common` e `packs/usa/markings*`, verificações |
| Alterado nos dois lados | só `docs/README.md` |
| Fora de qualquer commit | 18 alterações do M4.5 (base e desenvolvimento); na desenvolvimento, também os ADRs 0008 e 0009, `docs/decisoes/README.md` (alterado) e as propostas (C2, Sistema 04) |

### Simulação do merge (`git merge-tree cdfb803 HEAD origin/main`, modo legado, só impressão)

- **Um único conflito**, num trecho de `docs/README.md`: a linha de links.
  - **Local:** "Engenharia e mobilidade · Catálogo de infraestrutura · **Catálogo inicial USA** · Integração com o editor".
  - **Remoto:** "**Produto: visão e conteúdo** · Engenharia e mobilidade · Catálogo de infraestrutura · Integração com o editor".
- Os demais trechos de `docs/README.md` (aviso de direção do jogo e linha da tabela de autoridade) e `docs/02-modelo-de-produto.md` mesclam sem conflito.
- **Resolução esperada:** juntar os dois, assim:
  > `[Produto: visão e conteúdo](produto/README.md) · [Engenharia e mobilidade](03-engenharia-viaria.md) · [Catálogo de infraestrutura](…) · [Catálogo inicial USA](produto/usa-p0-road-elements-catalog.md) · [Integração com o editor](…)`

## 2. Onde fazer a integração (decisão do responsável)

| Opção | Como | Toca a base? | Toca a desenvolvimento? | Risco |
|---|---|---|---|---|
| **A** · worktree da base | `git -C base worktree add …` | **sim**: grava metadados em `base/.git/worktrees` (não toca a árvore de trabalho) | não | contraria a regra antiga de não modificar a base original, ainda que só nos metadados |
| B · worktree da desenvolvimento | `git -C desenvolvimento worktree add …` | não | sim (`.git` da cópia) | o `.git` da cópia tem metadados **copiados** do worktree do Codex (`.git/worktrees/urbanworks-core`), que apontam para um worktree que pertence ao `.git` da base; um `worktree prune` ou `add` ali pode gerar estado inconsistente |
| **C** · clone isolado **[Rec.]** | clonar o `origin` numa pasta nova e **buscar** o `main` local da base como referência de leitura (`git fetch <caminho da base> main:local-main`) | **não** (a busca só lê a base) | **não** | nenhum sobre as árvores existentes; exige cópia de rede para o clone |

## 3. Plano de execução (opção C), para depois da autorização

**Comandos ilustrativos**, a revisar no momento da execução. Pasta sugerida: `C:/dev/urbanworks/integracao-git` (nova).

1. **Clone:** `git clone https://github.com/caquitoneves/urbanworks-core.git C:/dev/urbanworks/integracao-git`. Conferir que `main` = `a002e67` e o formato é SHA-256.
2. **Trazer o `main` local sem tocar a base:** `git -C …/integracao-git fetch C:/dev/urbanworks/base main:local-main`. Conferir que `local-main` = `9542f5d`.
3. **Comparação explícita:**
   - `git diff --name-status cdfb803 main` e `git diff --name-status cdfb803 local-main`;
   - confirmar que a interseção é só `docs/README.md`.
4. **Branch de integração:** `git switch -c integracao/visao-e-m43 local-main`.
5. **Merge:** `git merge --no-ff main`. Resolver `docs/README.md` conforme a §1 e commitar o merge (no clone, não na desenvolvimento).
6. **Validação documental:**
   - `docs/produto/visao-do-jogo.md` e `docs/produto/README.md` presentes;
   - ADR 0007, especificações de marcações e plano operacional íntegros (hash igual ao de `local-main`);
   - verificar os links relativos de `docs/README.md` e `docs/produto/README.md` (busca de arquivos citados).
   
   **Sem build nem testes** até autorização própria.
7. **Relatório de integração:** o que foi mesclado, a resolução do conflito, o estado resultante e o hash do merge.
8. **Decisões seguintes, cada uma com autorização separada:**
   - **(a)** `push` da branch de integração e PR (ou *fast-forward* do `origin/main`);
   - **(b)** atualizar a base e a desenvolvimento a partir do remoto, **preservando as 18 alterações do M4.5** sem commit;
   - **(c)** trazer para a linha principal os ADRs 0008 e 0009 e as propostas que hoje só existem na desenvolvimento;
   - **(d)** registrar a "cidade que envelhece" no `visao-do-jogo.md` (decisão 2.4).

## 4. Ordem recomendada em relação ao M4.5

1. Integração (este plano) e envio ao remoto, com autorização.
2. Atualizar a base e a desenvolvimento sobre a linha integrada. As 18 alterações do M4.5 são locais e não colidem com os quatro arquivos do remoto. **[Interp.]**
   - Verificado: nenhum dos quatro está entre os arquivos do M4.5.
   - **Atenção:** o M4.5 altera `docs/plano-operacional-de-desenvolvimento.md`, que o remoto não toca.
3. Consolidação do M4.5 (commit), quando as séries terminarem, com a renomeação `Trecho` → `Run` coordenada.
4. ADRs 0008 e 0009, as propostas e o registro da "cidade que envelhece", em commits documentais próprios.

## 5. Restrições respeitadas nesta preparação

Comandos executados, todos de leitura:
- `git log`;
- `git merge-base`;
- `git diff --name-status` e `--stat`;
- `git branch -vv`;
- `git worktree list`;
- `git rev-parse`;
- `git merge-tree` no modo legado, que só imprime e não grava objetos nem referências.

Também:
- nenhum clone, *fetch*, worktree, branch, commit, merge ou push;
- a base e a desenvolvimento continuam com as mesmas 18 alterações pendentes;
- o worktree do Codex não foi tocado.
