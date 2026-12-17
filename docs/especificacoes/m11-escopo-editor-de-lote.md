# M1.1 — Escopo do editor de lote

A barra expõe catálogo, atalhos residencial/comercial/industrial, desenho livre, retângulo, fileira junto à via, exclusão, encaixe, recuos, acompanhamento da via e configuração do lote. Undo e Redo ficam no dock.

## Backlog de parcelamento

Operações em conjunto removidas da UI do editor de lote. Reconsiderar divisão, união e pintura quando houver fluxo de parcelamento dedicado. O Core conserva as três operações e a cobertura de persistência e histórico. Cancelados neste recorte os fluxos de interface **Apply split**, **Apply merge**, **Apply paint**, **Accept split** e **Split confirmation required**.

**Apply row** e **Apply fit** permanecem no planejamento de confirmação da fileira e ajuste de testada.
