# C2 · Nota de alinhamento ao kickoff

> **Situação:** proposta para revisão (16/12/2026). Complementa o [kickoff](kickoff-c2.md). Não altera decisões, sequência, ADRs nem código e não inicia nenhum marco.
> **Legenda:** **[Fato]** verificado no documento · **[Interp.]** interpretação · **[Rec.]** recomendação · **[Pend.]** decisão do responsável.

## Resultado

| Ponto | Situação | Exige revisão de decisão? |
|---|---|---|
| 1. Várias frentes independentes por lote | **lista de frentes confirmada**; o **tipo por frente** (pedestre, veículo, principal) entra em conflito com a decisão 6 e com o formato `LOTS` v1 | **sim, só no tipo** → §1.3 |
| 2. A rua não apaga o lote | **confirmado**; já está nas regras aprovadas e aqui vira regra de contrato | não |
| 3. Liberdade geométrica das edificações | **confirmado**, com três esclarecimentos de contrato no U08.1 e no U08.5 | não |
| 4. Lote com história | **confirmado como direção**; uma linhagem de lotes **persistida** entraria em conflito com o ADR 0008 §6 e com a decisão 9 | **sim, só na persistência** → §4.3 |

Pela regra de parar diante de conflito com decisão tomada, os pontos 1 e 4 ficam **parcialmente pendentes**. As partes compatíveis estão registradas abaixo. As partes em conflito trazem alternativas e recomendação e aguardam sua decisão.

## 1. Várias frentes independentes por lote

### 1.1 O que o contrato já modela [Fato]

- **Lista de frentes por lote, não arestas:** a `LOTS` v1 (ADR 0008 §5.1) grava, para cada lote, uma lista de frentes. Cada frente tem `edgeIndex`, `s0`, `s1` e `roadId`.
- **Uma mesma aresta pode ter várias frentes**, sem sobreposição.
- **Cada frente tem a sua via de apoio**, que segue a linhagem da via de forma independente (relatório §5.4).
- Um lote pode ter N frentes em N vias diferentes, inclusive frentes não adjacentes e mais de uma por aresta.
- O lote de esquina é só um caso particular.

### 1.2 Como o exemplo cabe

**Exemplo:** um lote com entrada de veículos pela Rua A e de pedestres pela Rua B.

- **Na C2:** o lote tem duas frentes, F1 apoiada na Rua A e F2 apoiada na Rua B.
- **Depois da C2, no Sistema 03 (implantação e acesso, decisão 6):** os acessos ficam fora do `Lot`. Cada acesso:
  - aponta para uma frente;
  - tem tipo pedestre ou veículo;
  - tem posição;
  - é consumido pelo Sistema 04.
- **Principal × secundária:** é designação de endereçamento e implantação, não de território. Também fica fora do `Lot`.

### 1.3 Conflito e alternativas [Pend.]

Pôr o tipo (pedestre, veículo, principal, secundária) **dentro da frente** contraria duas decisões:
- a **decisão 6**: frente é relação territorial; acesso é relação física e operacional, do S03; S02 §3.5 e S03 §7.4;
- o **formato `LOTS` v1** do ADR 0008: a frente não tem tipo, e mudar isso exigiria uma emenda, o que contraria a **decisão 9**.

| Alternativa | Efeito | Decisões afetadas |
|---|---|---|
| **A. Lista de frentes sem tipo na C2; tipos nos acessos do S03, que referenciam frentes (recomendada)** | o exemplo cabe; nenhuma decisão muda | nenhuma |
| B. Tipo por frente já no `Lot` | a C2 passa a afirmar acesso, que não pode verificar | reabre as decisões 6 e 9 (emenda à `LOTS`) |
| C. Tipo por frente com um único valor `unspecified` na v1 | reserva campo sem consumidor | reabre a decisão 9; contraria a regra de não reservar campos (D-04b) |

**[Rec.] A.**

**Lacuna real a registrar:** para o S03 apontar para uma frente, ela precisa de uma referência estável. Hoje a frente é identificada pela posição `(LotId, edgeIndex, s0)`, que é remapeada quando se edita o contorno (ADR 0008 §5, edição de vértices).

Como resolver:
- **não é preciso resolver na C2**, porque ainda não existe consumidor;
- quando o S03 existir, ele terá duas opções:
  - ancorar o acesso por posição na borda do lote, que é estável sob edições de via;
  - pedir um identificador de frente numa versão futura da `LOTS`, por ADR próprio.

**Para a C2 [Rec.]:** basta manter a frente como **lista ordenada e determinística** (já garantida) e não supor uma frente única ou principal.

## 2. A rua não apaga o lote: regra de contrato

### 2.1 Base já aprovada [Fato]

| Fonte | O que diz |
|---|---|
| Relatório C2 R4 | rua sobre lote é recusada |
| Relatório C2 §5.2-5 | "nada é demolido ou alterado nos lotes sem comando" |
| Relatório C2 §5.4 | as referências mudam só por comando de lote, por aceitação do jogador ou pela linhagem |
| ADR 0008 §6 | `LotId` nunca é reaproveitado |
| Invariantes | I3 (lote fora dos candidatos fica idêntico) e I4 (nenhuma `Change` confirmada deixa invasão) |

### 2.2 Regra de contrato explícita

Proposta para o U08.0 registrar no contrato rua → lote:

1. **Revalidação não é recriação.** Uma `Change` da rede só pode alterar a **avaliação** derivada de um lote e, pela linhagem, a via de apoio das frentes. Ela nunca altera `LotId`, contorno nem intervalos das frentes, e nunca exclui, recria ou substitui um lote.
2. **Invasão:** a `Change` que faria uma via invadir um lote além do limite é **recusada inteira**. O lote fica intacto, e o diagnóstico informa o lote, a área e o local.
3. **Perda de frente:** a `Change` é aceita com **aviso** na prévia e na confirmação. O lote mantém identidade e referência, a frente aparece como perdida, e o Undo a restaura.
4. **Os avisos e estados são derivados:** aparecem na prévia, na avaliação e no histórico da sessão. Um registro **persistente** de eventos (o que aconteceu, quando) é dos Sistemas 11 e 12 e se liga ao ponto 4.
5. **Futuro:** desapropriação, demolição ou indenização serão **comandos explícitos** de outros sistemas, sobre o mesmo veto. Nunca efeito colateral de editar uma rua.

**Marcos:** U08.4 (regra, veto e testes I3, I4 e I6) e U08.7 (apresentação do conflito e do aviso). Não exige revisão de decisão.

## 3. Liberdade geométrica das edificações

### 3.1 O que o contrato da C2 assume [Fato]

- **Contorno do lote:** polígono simples, côncavo aceito, sem furos; curvas na borda ficam para a Fase 2 (relatório §4.2; ADR 0008 §5.2).
- **Área edificável:** derivada, montada por faixas de recuo por aresta com união e diferença (relatório §9.3). Nada no contrato supõe retângulo ou caixa.
- **Edificação:** a C2 não define implantação, volume nem estilo (kickoff §6).

### 3.2 Esclarecimentos de contrato

São confirmações, sem revisão de decisão.

1. **`BuildableArea` (U08.5) é um limite em planta, não uma implantação.**
   - Pode ser qualquer região plana resultante: côncava, não ortogonal ou com **várias partes** (multipolígono), por exemplo quando um recuo estrangula o lote.
   - O tipo de retorno deve representar **vários anéis, com furos**.
   - Furos na área edificável podem surgir de restrições futuras dentro do lote, mesmo com o contorno do lote sem furos.
2. **A fachada `PolygonOps` (U08.1) aceita regiões com furos e várias partes.**
   - Isso corresponde ao `PolyTree`/`Paths` do Clipper2.
   - Pátios internos, recortes e implantações irregulares de edificações futuras usam a mesma fachada.
   - **Não confundir** com o contorno do *lote*, que continua simples.
3. **A C2 define só a área edificável 2D, no nível do solo.** Um **envelope edificável 3D** (alturas, recuos por pavimento, escalonamento, contornos diferentes por pavimento) é contrato **futuro**, do sistema de edificações e do pacote regional.
   - A C2 não cria esse contrato.
   - A C2 também não reserva nome nem campo para ele.
   - O nome `BuildableArea` (em planta) deixa `BuildableEnvelope` livre para esse uso.
4. **Curvas:** a geometria autoritativa é `double`, e as operações do Clipper2 usam polilinhas. Fachadas curvas e contornos Art Déco entram **discretizados** com tolerância documentada. É uma limitação conhecida da fachada, não do modelo.

**Marcos:** U08.1 (fachada com furos e multipolígonos, com testes próprios) e U08.5 (`BuildableArea` como região plana genérica, com casos em que o recuo divide o lote). Nada retangular é suposto em lugar algum.

## 4. Lote com história

### 4.1 O que a C2 já garante [Fato]

- Identidade estável: `LotId` monotônico, nunca reaproveitado.
- Dividir e unir **encerram** identidades e **criam** novas (Sistema 02 §4.3).
- Histórico de comandos com Undo e Redo exatos (U08.3).
- Revalidação sem recriação (ponto 2).
- Frente perdida e restaurada pelo Undo.

### 4.2 Direção registrada

Proposta para o escopo da C2:
- **O lote é uma entidade com história de transformação territorial**, e não apenas geometria com identidade.
- A C2 tem a obrigação de **não destruir** essa história:
  - nenhuma operação apaga e recria um lote;
  - toda transformação territorial (criar, editar contorno, dividir, unir, encerrar) é um comando identificável, com antecessores e sucessores conhecidos no momento do comando.
- Eventos de **ocupação, valorização, abandono e uso** pertencem a outros sistemas: S03 (implantação), economia e o registro de eventos dos Sistemas 11 e 12. Eles se ligam ao `LotId`.

**Marco:** U08.3 (comandos com antecessores e sucessores explícitos no histórico da sessão).

### 4.3 Conflito e alternativas [Pend.]

O ADR 0008 §6 diz [Fato]:
- a linhagem de lotes "fica só no histórico de comandos da sessão e **não é persistida** nesta versão";
- é "uma limitação consciente".

O relatório C2 §11 também põe "linhagem persistida" **fora da C2**.

Se "histórico de transformação" significar **gravar** a linhagem no save, isso reabre a **decisão 9** (sem emenda ao ADR 0008).

| Alternativa | Efeito | Decisões afetadas |
|---|---|---|
| **A. A C2 garante as precondições (§4.1 e §4.2); a linhagem persistida entra depois, numa seção própria do `UWS1` (por exemplo, `LHIS`), por ADR de emenda num marco posterior à C2 (recomendada)** | o contêiner já aceita seções novas (ADR 0008 §1); nada se perde se a C2 emitir antecessores e sucessores corretos | nenhuma agora |
| B. Persistir a linhagem já no U08.6 | a história sobrevive ao fechar o jogo desde a C2 | reabre a decisão 9 (emenda à `LOTS` ou seção nova); amplia o U08.6 |

**[Rec.] A.** Saves feitos entre a C2 e essa emenda não terão a linhagem anterior. Essa perda precisa ser aceita conscientemente. Se não for aceitável, a escolha é B.

## 5. O que permanece como está

- **Sequência:** U08.0 → (U07.0 ∥ U08.1) → U08.3 → U08.4 → medição → U08.2 condicional → U08.5 → U08.6 → U08.7.
- **Decisões aprovadas:** 1, 4, 5, 6, 8 e 9, sem revisão. Os pontos 1 e 4 desta nota só **apontam** onde uma leitura ampliada as reabriria.
- **Nota do ADR 0002, PoC do Clipper2 e escopo do U08.0:** sem revisão. O U08.0 passa a registrar também as regras dos pontos 2 e 3 e as partes compatíveis dos pontos 1 e 4.
- **Documentos:** ADRs, relatório C2, Plano, kickoff e código sem alteração.
