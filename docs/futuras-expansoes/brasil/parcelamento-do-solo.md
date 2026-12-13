# Parcelamento do solo no Brasil (futura expansão)

> Transferido do Plano Estratégico (regras de lote válido, 5.2) em 12/12/2026. Planejamento do pacote Brazil (DLC
> pós-EA): não faz parte do Early Access nem é decisão aprovada. Ver o [índice da expansão](README.md).

Os valores de referência das regras de lote da Fase 1 tinham origem na legislação brasileira de parcelamento do solo.
As observações originais da tabela, sem alteração:

| Regra | Valor de referência | Observação |
|---|---|---|
| Área mínima | 125 m² | Lei 6.766/1979; municípios podem aumentar |
| Frente mínima para rua | 5 m | Lei 6.766/1979; a frente é o trecho de borda encostado na linha da calçada (tolerância 0,5 m) |

**Situação no código hoje:** 125 m² e 5 m (com recuos de 3 / 1,5 / 2 m) seguem como **valores de teste da Fase 1**,
fornecidos de fora do Core às cenas e aos testes. O pacote ativo do Early Access é o `packs/usa`, com regras de lote
próprias (`zoning.json`). Regras brasileiras de parcelamento entram como dados do pacote Brazil quando a expansão for
planejada.
