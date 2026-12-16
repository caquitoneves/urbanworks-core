# Anexo A · Ciclo de vida da mobilidade: Sistema 01, "cidade que envelhece" e escopo do EA

> **Situação:** anexo de investigação da [segunda rodada](03-investigacao-arquitetural.md) (16/12/2026), somente leitura.
> - Atende a três refinamentos pedidos depois da entrega do relatório principal.
> - Não decide escopo nem aprova fundações.
>
> **Marcadores:** [Fato] · [Interp.] · [Hip.] · [Rec.] · [Decisão do usuário] · [Pend.] · [Limitação]

## A.1 O que o Sistema 01 cobre, e o que não cobre

| Ponto | O que o S01 documenta | Fonte |
|---|---|---|
| Objeto | "ciclo de vida físico das **construções**" | S01 §1 **[Fato]** |
| Envelhecimento | idade ≠ condição; "não deve ser representado apenas como um contador de idade"; fatores: idade, materiais, manutenção, ambiente, riscos, intensidade de uso, danos | S01 §3.5 **[Fato]** |
| Tempo | relógio lógico; frequência própria; incremental; preservado em save/load "quando a simulação existir" | S01 §8 **[Fato]** |
| Fase | envelhecimento, depreciação, manutenção e conservação na **Fase 5** | S01 §9; especificação do ciclo de vida, item 3 **[Fato]** |
| Não objetivos | "assumir a operação de infraestrutura urbana"; "implementar envelhecimento antes da fase definida" | S01 §11 **[Fato]** |
| Questões abertas | contínua, por etapas ou por eventos; fatores; como a manutenção reverte; quando interditar | S01 §12.2 **[Fato]** |

**Conclusão [Interp.]:** o S01 **não** cobre ativos de mobilidade (vias, trilhos, estruturas, paradas, estações). Pelo próprio §11, também não deve cobri-los. Mas o S01 já contém os **princípios** que um fundamento comum precisa:
- idade ≠ condição;
- condição por fatores;
- frequência própria;
- incremental;
- manutenção como recuperação.

### Outros documentos com ciclo de vida de ativos

| Fonte | O que diz | Fase |
|---|---|---|
| S06 §1 (linha 17) | "ativos físicos … operação, manutenção, envelhecimento, falhas" pertencem ao S06 | — |
| S06 §3 (linha 42) | "falhas agregadas por idade, sobrecarga ou manutenção" | **Fase 3** (dentro do EA, roadmap Marco 2) **[Fato]** |
| S06 §6.3 | envelhece; preventiva reduz falha; corretiva é mais cara | — |
| S04 §4.4 | "construída, aberta, mantida, degradada, interditada, reformada e reconstruída"; condição física ≠ operacional | sem fase própria **[Fato]** |
| Proposta de ADR de idade e condição | condição por ativo; idade derivada; dono da condição do pavimento em aberto (S04 × S06) | proposta, não aprovada **[Fato]** |
| Visão do jogo (`origin/main`, linha 31) | "um edifício pode envelhecer, ser mantido, reformado…"; a cidade "acumula história" (linha 69) | direção **[Fato]** |

**Divergência de fase registrada [Fato]:**
- infraestrutura (S06): falhas por idade e manutenção na **Fase 3**;
- construções (S01): envelhecimento na **Fase 5**;
- mobilidade (S04): **sem fase**.

Um fundamento comum precisa servir às três fases sem forçar a mais cedo a esperar a mais tarde.

## A.2 A direção "cidade que envelhece"

**[Limitação]** A direção visual citada ("geometricamente precisa, visualmente imperfeita, historicamente viva", com idade, desgaste, tráfego acumulado e última manutenção por segmento) **não foi encontrada** em nenhuma fonte consultada:
- árvore de desenvolvimento;
- base;
- `origin/main`;
- branch `docs/reestruturacao-documental`;
- propostas fora da árvore;
- memória desta assistência.

Ela é tratada aqui como **direção do usuário transmitida no pedido**, ainda sem registro documental. **[Rec.]** Registrá-la num documento de produto quando o usuário decidir, para que não dependa de histórico de conversa.

**Mesma fundação ou duas? [Interp.]**

| Camada | "Cidade que envelhece" (aparência e memória) | Ciclo de vida da mobilidade (condição e operação) | Compartilha? |
|---|---|---|---|
| Identidade estável do ativo (segmento de via, trilho, estrutura, parada, estação, edifício) | necessária: o desgaste visual precisa de "quem" | necessária | **sim**: a mesma fundação |
| Momento de criação e última intervenção | idade aparente | idade, intervalo de manutenção | **sim** |
| Uso acumulado (tráfego, passageiros) | marcas de uso | desgaste | **sim**, se vier do mesmo contador derivado da mobilidade |
| Condição física | aparência derivada da condição | efeito operacional | **sim**: a aparência **lê** a condição; não deve haver uma "condição visual" separada |
| Efeito operacional (velocidade, capacidade, interdição) | — | S04 | não: só mobilidade |
| Pátina puramente estética (variação sem efeito) | apresentação | — | não: só cliente, derivada e não persistida |
| Memória histórica | S11 | S11 | **sim**, por eventos |

**Conclusão [Interp.]:** é **uma** fundação de dados e **duas** leituras. A aparência deriva da condição e da idade; nunca grava uma condição própria. Assim evita:
- duas fundações paralelas;
- a contradição "parece novo, mas está interditado".

Isso respeita o ADR 0003: a apresentação não altera a simulação.

## A.3 Fundamento comum de ciclo de vida dos ativos

Proposta conceitual **[Rec.]**, não contrato de código.

| Elemento | Comum | Específico por tipo de ativo |
|---|---|---|
| Identidade do ativo e linhagem | sim (padrão de C2 §5.4) | — |
| Momento de criação, intervenções registradas | sim | — |
| Condição física (faixas ou valor) | **forma comum** | escala e significado por tipo |
| Regra de desgaste | **interface comum** (por passo, na frequência do dono: ADR 0003) | fatores por tipo: idade, uso, ambiente, carga; uma ponte, um trilho e uma calçada não se desgastam igual |
| Falha | forma comum (evento com causa) | probabilidade e efeito por tipo |
| Intervenção | **tipos comuns:** preventiva, corretiva, modernização, substituição | custo, duração e efeito por tipo; executada como obra (S05) |
| Efeito operacional | **não comum**: cada dono traduz a condição em efeito (S04: velocidade, capacidade, interdição; S06: capacidade do serviço; S01: uso e interdição do edifício) | — |
| Propagação | relação "carrega" (estrutura → trecho → linha) | regras por relação |
| Persistência | cada dono grava a condição dos seus ativos na **sua** seção (proposta de ADR de idade: "cada sistema acrescenta sua seção") | — |

**Relação com os sistemas:**
- **S01** usa o fundamento na Fase 5 (edifícios).
- **S06** usa na Fase 3 (redes).
- **Mobilidade** usa conforme a decisão da §A.4.
- **S05** executa as intervenções.
- **Economia e Fiscal** custeiam.
- **S07** avalia os impactos da intervenção.
- **S09** cuida das responsabilidades institucionais.
- **S11** registra.
- **S13** recebe os efeitos sobre os grupos via acessibilidade.

## A.4 O envelhecimento da mobilidade é requisito do EA?

**Decisão de produto [Pend.].** A investigação fornece a evidência, não a resposta.

| Opção | O que entra no EA | A favor | Contra |
|---|---|---|---|
| **A** · só fundamento | identidade dos ativos, separação condição × estado operacional, intervenção como obra; **sem** desgaste | menor escopo; nenhuma reconstrução depois | o dilema expandir × conservar não existe no lançamento; diverge do S06, que tem falhas por idade na Fase 3 |
| **B** · fundamento + desgaste agregado | A + condição que evolui por faixas, efeito operacional simples (velocidade e capacidade reduzidas, interdição), intervenções preventiva e corretiva com custo e prazo | coerente com o S06 na Fase 3 e com a direção do usuário (a mobilidade envelhece; tempo × dinheiro × manutenção); cria decisões de governança | mais escopo; depende do agendador e do tempo persistido (Fase 3) e de calibração |
| **C** · detalhado | B + falhas probabilísticas por componente, modernização, vida útil por material | profundidade | antecipa a Fase 5 do S01; alto custo |

**Dependências de qualquer opção que envelheça (B ou C):**
- agendador e tempo de jogo persistido (Marco 2, Trilha A);
- ADR de idade e condição aprovado;
- **dono da condição dos ativos de mobilidade** (S04 × S06);
- orçamento (Economia e Fiscal);
- S05 simplificado para as intervenções.

**Consequência para a arquitetura (vale para todas as opções):**
- O fundamento da §A.3 (identidade de ativos e separação de estados) **precisa existir antes** de paradas, estações, trilhos e estruturas serem persistidos.
- Sem isso, acrescentar condição depois exigiria migrar identidades.
- **Por isso o fundamento não pode ser adiado**, mesmo na opção A. **[Interp.]**

**Estimativa [Hip.]:**
- **Opção A:** já incluída no relatório principal (§12.2, "fundamento de ciclo de vida", 45–85 h).
- **Opção B:** cerca de **+120–240 h** para o S04 (efeitos operacionais, diagnóstico, interface de condição e intervenção), além da parte do fundamento comum que o S06 também usaria.
- Sem medição.

## A.5 Itens acrescentados às decisões pendentes do relatório principal

| # | Decisão | Bloqueia |
|---|---|---|
| 13 | Envelhecimento da mobilidade no EA: opção A, B ou C (§A.4) | escopo do EA; estimativa |
| 14 | Registrar a direção "cidade que envelhece" num documento de produto | rastreabilidade |
| 15 | Fundamento de ciclo de vida **comum** (S01, S06, S04) ou por sistema | ADR de idade e condição |
| 16 | Divergência de fase S06 (Fase 3) × S01 (Fase 5) × S04 (sem fase) | planejamento |

## A.6 Fontes

- `docs/sistemas/01-ciclo-de-vida-das-construcoes.md` §1, §3.5, §8, §9, §11, §12.2
- `docs/especificacoes/ciclo-de-vida-da-construcao.md` (itens 3, 75 e 86)
- `docs/sistemas/06-infraestrutura-e-servicos-urbanos.md` (linhas 17 e 42; §6.3, §8)
- `docs/sistemas/04-mobilidade-e-transporte.md` §4.4
- `docs/propostas/c2-fundacao-territorial/adr-proposta-idade-condicao-manutencao.md`
- `docs/produto/visao-do-jogo.md` (`origin/main`, linhas 31 e 69), lido por `git show`
- Buscas sem resultado pela direção visual: árvore de desenvolvimento, base, `origin/main`, `docs/reestruturacao-documental`, `C:/dev/urbanworks/propostas`, memória
