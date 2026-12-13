# Editor viário · casos de regressão para Unity

Os identificadores preservam a rastreabilidade dos riscos. Todos os casos estão **sem verificação nesta base**. As ocorrências e correções anteriores não constituem defeitos confirmados da Unity.

| ID | Cenário | Evidência esperada |
|---|---|---|
| B-01 | Trocar inglês e pt-BR | Idioma ativo e opção de troca inequívocos, sem misturar rótulos. |
| B-02 | Esquina de duas larguras | Faixas, calçadas e canteiro terminam ou transitam sem frestas. |
| B-03 | T assimétrico | Braço secundário não invade passeio ou canteiro. Movimentos dependem de autorização. |
| B-04 | Arrastar junto a várias travessias | Registrar tempo de geração, alocações e área invalidada. Comparar no mesmo hardware. |
| B-05 | Paralelas próximas | Recusar sobreposição física além das junções. Aceitar desnível apenas com volumes livres. |
| B-06 | Alternar terreno | Preservar seleção e coerência entre projeção, eixo e altura. |
| B-07 | Interface em 1280 × 720 | Elementos acessíveis pelo mouse e controles sem sobreposição. Repetir em 1600 × 900, 1920 × 1080 e 2560 × 1440. |
| B-08 | Cruzar nó de passagem | Reutilizar a identidade na mesma cota. Sem duplicata, conexão fantasma ou trecho nulo. |
| B-09 | Travessias em vários braços | Conferir continuidade pedonal e sinalização em cada braço elegível. |

Registrar resultados com cenário, versão, condição inicial e consequência observada. Um teste precisa distinguir erro geométrico, regra regional e apresentação.
