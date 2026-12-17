# 0012 · LOTS v3 e parâmetros de pré-construção

**Estado:** aprovado condicionalmente na especificação M1.1 Complete Editor. Esta revisão explicita o contrato fornecido para L4. Complementa ADR 0008 e ADR 0011. O L1 mantém LOTS v2.

## Propriedade e estados

O lote mantém identidade, contorno em planta e frentes. O Core valida um tipo estável por lote, incluindo um tipo de uso misto. O tipo determina o uso canônico. Nomes, cores e miniaturas pertencem à apresentação. A intenção pode carregar altura máxima em metros, cobertura como razão e estacionamento. `PreConstruction` permite editar a configuração. A confirmação gera `BuiltLocked`, que neste marco representa o lote com snapshot travado após a ação do jogador. O edifício, sua obra e ocupação pertencem ao Sistema 01. Implantação e acesso físico pertencem ao Sistema 03. O valor 0 representa lote legado ou ainda sem tipo.

Confirmar consome a proposta vigente, grava os valores efetivos e entra uma vez no histórico composto. Uma revisão diferente recusa a proposta. O jogador vê os valores congelados mesmo que defaults do catálogo mudem. O botão **Confirm and build** inicia o estado travado do protótipo territorial. A futura ordem de obra será um comando do sistema proprietário.

## Registro proposto

O contêiner UWS1 preserva sua versão. LOTS passa a v3 e mantém os campos e a ordenação do registro v2. Ao fim de cada lote, acrescentar `state:uint8` (0 sem configuração, 1 PreConstruction, 2 BuiltLocked). Estados 1 e 2 incluem `typeId:uint32`, `use:uint8`, `maxHeight:binary64`, `coverage:binary64`, `parking:uint8`. Todos os campos seguem a ordem de bytes do ADR 0008. IDs nunca são reaproveitados pelo catálogo. Estacionamento: 0 None, 1 Side, 2 Rear, 3 Basement, 4 Structure. Altura deve ser finita e positiva. Cobertura deve ser finita e estar em [0,1]. Tipo e uso devem respeitar o registro estável. Leitura estrita recusa ID desconhecido, combinação incoerente, valores fora de faixa e bytes excedentes, com diagnóstico e sem alterar a sessão.

| typeId | Nome US-English | use |
|---:|---|---:|
| 1 | Single-family | 1 Residential |
| 2 | Duplex | 1 Residential |
| 3 | Multifamily | 1 Residential |
| 4 | Mixed use | 2 Mixed use |
| 5 | Local retail | 3 Commercial |
| 6 | General retail | 3 Commercial |
| 7 | Light industry | 4 Industrial |
| 8 | Civic | 5 Civic |
| 9 | Park | 6 Green |

Altura, cobertura e estacionamento são parâmetros do jogador. Defaults e intervalos de slider são valores de interação do M1.1, sem efeitos normativos.

Os vínculos, os intervalos e as geometrias retêm a forma canônica do 0011. O arquivo guarda os valores efetivos. Avaliações de contato, recuos e envelope continuam derivadas na abertura. `NETW` e `TERR` permanecem independentes desta proposta.

## Compatibilidade e operações

- LOTS v2 abre em memória com o estado 0 para cada lote e conserva geometria, IDs e todos os vínculos. A gravação seguinte produz v3 canônico. Leitores v2 existentes devem recusar v3 pelo mecanismo de versão, com o arquivo de origem preservado.
- UWR1–UWR6 conservam os controles legados: terreno plano zero, greide persistido, zero lotes e `nextLotId=1`. LOTS v1 conserva a política do ADR 0011.
- Divisão e união de lote sem configuração seguem o contrato atual. Para configuração editável, herdar tipo e parâmetros nas peças por padrão. União requer tipo e parâmetros iguais. Um conflito exige escolha expressa na prévia, com decisão em L5. Propor recusa de pintura, divisão ou união em lote travado até que uma política de ciclo de vida autorize o efeito.
- Pintura integral troca o tipo na proposta. Pintura parcial gera proposta composta com `SplitLot` e só aplica o tipo na peça coberta **após confirmação explícita**. Geometria, vínculos, tipo e parâmetros mudam de forma atômica. Undo/Redo restaura o estado exato.

## Gates para L4 e L5

Migração v2, UWR1–UWR6, rejeição de registros malformados, gravação atômica, round-trip v3 byte a byte, compatibilidade dos apoios múltiplos e equivalência após reabertura. Medir preservação de snapshot quando defaults mudarem. No L5, cobrir pintura parcial recusada, concorrência de revisão, divisão confirmada, Undo e Redo. A mudança de formato fica para o L4.
