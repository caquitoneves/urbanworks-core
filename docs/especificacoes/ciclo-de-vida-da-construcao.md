# Urbanworks — Ciclo de vida da construção, demolição e reconstrução

**Status:** diretriz de produto e arquitetura (adendo de 12/12/2026).
**Documento mestre:** [Sistema 01 — Ciclo de vida das construções](../sistemas/01-ciclo-de-vida-das-construcoes.md).

**Escopo:** editor de precisão, Fase 2, Fase 3 e Fase 5. Complementa [Reconfiguração fundiária](reconfiguracao-fundiaria.md).

**Princípio central:** nenhuma construção é eterna. Mover um lote construído demole a construção, mesmo que o
footprint antigo coubesse na área nova. A construção não se desloca com o lote. O que existe é construção, demolição,
desfazer e reconstrução, como coisas separadas.

**Por que (decisão de projeto):** o Urbanworks não simula transporte de edificações, fundações móveis nem religação de
infraestrutura. Existem estruturas transportáveis e deslocamentos excepcionais de prédios no mundo real; a regra não
se apoia em "toda casa é imóvel", e sim em realismo e consistência do jogo. Assim ela fica simples, previsível e
extensível: **lote é terreno; edificação é uma entidade independente; reconstrução é uma nova construção.**

## 1. Conceitos

| Conceito | O que é | No editor de precisão |
|---|---|---|
| **Lote** | Terreno: polígono, frente, área, zoneamento, recuos. Sem fundação. | Pode ser arrastado (interação de editor); a arquitetura futura separa geometria, identidade fundiária, edificação e histórico |
| **Construção** | Estrutura implantada: footprint, altura, pavimentos, uso; `BuildingId` estável | Fixa; nunca acompanha o lote |
| **Ocupação** | Quem usa: famílias, estabelecimentos, equipamentos | Não existe; as unidades estão vazias |
| **Unidade** | Subdivisão interna: área, tipo, andar | Vazia |

## 2. O ciclo

1. **Construção inicial:** `AddBuildingCommand` com lote, arquétipo e projeção. Cria `BuildingId` novo, unidades
   vazias e o estacionamento próprio.
2. **Ocupação:** atividades agregadas na Fase 3; famílias na Fase 5.
3. **Envelhecimento e reforma:** desgaste e conservação na Fase 5. Reforma e ampliação preservam o `BuildingId`. O recorte dessas intervenções e da mudança de uso entre as Fases 2 e 5 permanece em análise (Sistema 01, seções 9 e 12). Fora do editor de precisão.
4. **Demolição voluntária:** `RemoveBuildingCommand`. O lote fica vazio. Desfazer restaura o prédio com o mesmo ID e
   os mesmos dados.
5. **Demolição por deslocamento do lote:**
   - qualquer movimento de lote construído exige aviso e confirmação explícita;
   - caber geometricamente não preserva a construção;
   - confirmado, o lote move e a construção é demolida numa única operação;
   - cancelado, nada acontece;
   - se a validação falhar, nada muda;
   - desfazer restaura o lote e a construção com os mesmos IDs e as mesmas unidades.
6. **Reconstrução:** um `AddBuildingCommand` novo, com ID novo, unidades vazias e footprint novo. A construção antiga
   não volta: desfazer recupera a antiga como reversão técnica da operação, não como reconstrução no mundo simulado.

## 3. Regras de negócio

1. Mover lote construído **sempre** demole a construção, com aviso e confirmação. O sistema não tenta "salvar" o prédio.
2. Desfazer não é restauração dentro do mundo: reverte a operação. Reconstruir cria uma entidade nova.
3. Demolir prédio não apaga lote. `RemoveLotCommand` só remove lote vazio.
4. A casa nova não é a casa antiga: `BuildingId` novo, unidades vazias, footprint novo.
5. Histórico do lote ("casa 1970–2026, demolida; casa 2026–hoje") fica para a Fase 5.

## 4. Por fase

- **Editor de precisão:**
  - lote vazio move com validação geométrica;
  - lote construído exige confirmar a demolição;
  - operação atômica e desfazer completo;
  - reconstruir é entidade nova;
  - sem ocupação, custos, indenização, realocação ou política.
- **Fase 2:**
  - sugestão de `LotLayout` depois de mover um lote demolido;
  - `RebuildBuildingCommand` opcional (mesmo arquétipo, footprint adaptado, um clique);
  - reforma, ampliação e mudança de uso, com escopo a confirmar conforme o Sistema 01;
  - desmembramento e remembramento;
  - identidade fundiária separada da geometria.
- **Fase 3:**
  - demolir e construir custam dinheiro;
  - demolir prédio ocupado afeta a aprovação;
  - realocação agregada de atividades.
- **Fase 5:**
  - demolir prédio residencial ocupado exige realocar as famílias;
  - indenização;
  - gentrificação;
  - histórico do lote;
  - envelhecimento e depreciação.

## 5. O que evitar

- **Prédio flutuante:** o prédio ir junto com o lote.
- **Preservação geométrica:** "cabe, então vai junto".
- **Prédio fantasma:** o antigo voltar fora do desfazer.
- **Demolição sem consequência:** prédio ocupado demolido sem realocação (Fase 5).
- **Reconstrução automática:** o jogo não reconstrói sozinho.
- **Custo zero:** demolir e construir têm custo (Fase 3).
- **Histórico perdido:** o lote guarda a memória (Fase 5).
- **Implementar envelhecimento ou reforma** agora só porque o ciclo foi descrito.

## 6. Critérios para o editor Unity

A operação ainda não existe no laboratório. Ao propor o deslocamento integral de um lote construído, listar edifícios, unidades, estabelecimentos e vagas que serão removidos. Validar o destino, vínculos e restrições patrimoniais antes de oferecer a intervenção.

- Recusar sem confirmação, mesmo se a construção couber no destino.
- Exibir a pergunta “Demolir para mover o lote?” com as ações Demolir e mover e Cancelar.
- Executar como transação única. Em falha ou cancelamento, preservar lote e dependências.
- Desfazer deve recuperar os mesmos IDs, unidades e vínculos. Refazer reaplica a transformação. Reconstrução posterior cria uma nova identidade.
- Em operações de parcelamento distintas do deslocamento, consultar a [decisão D-01](../sistemas/02-gestao-fundiaria-e-parcelas.md).
