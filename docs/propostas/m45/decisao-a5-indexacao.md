# Frente A5 — Encerramento e adoção de V

**Decisão do responsável, 16/12/2026.** A Frente A5 está concluída. A variante V, um vetor contíguo de envelopes com percurso linear, foi adotada e integrada ao Domain. A referência congelada da frente é o commit e405eaf14ddc1a83c31ab1d0d2a926989fe7f9103cc5a8f3bcd7bda1ace0062c (B+E, [decisão da A4](decisao-a4-envelopes.md)). Esta decisão sucede a da A4 e preserva o aceite histórico do [M4.5](encerramento-m45.md), da A4 e da validação de G.

## Escopo da frente

A A5 comparou quatro formas de descobrir as peças candidatas de `PatchConflict`:

| Variante | Descrição |
|---|---|
| R | B+E vigente |
| V | Vetor contíguo de envelopes |
| G | Grade esparsa |
| H | BVH estática por proposta |

Todas preservaram as origens, os filtros geométricos, as tolerâncias e a precedência dos diagnósticos. Validação regional, sobreposição de propostas, índice persistente entre revisões e infraestrutura espacial universal ficaram fora do escopo.

## Evidência .NET

Configuração:
- oráculo de equivalência aprovado nas quatro variantes, sem falsos negativos, com a mesma sequência de candidatos e o primeiro diagnóstico idêntico bit a bit;
- parâmetros de G e H congelados no piloto (grade de 48 m e até 32 células por peça; BVH com até 16 peças por folha);
- coleta definitiva com 5.440 chamadas limpas e 2.176 instrumentadas, em ordem de Williams e oito blocos.

Economia pareada sobre R:

| Cenário | V | G | H |
|---|---:|---:|---:|
| A-1057 local | +11,1% | +14,5% | +11,3% |
| irregular | +10,5% | +7,7% | +5,2% |
| recusa `first` | −6,9% | −6,5% | −4,4% |
| recusa `later` | −5,8% | −5,9% | −6,2% |
| B-G / B-T | ≈0 | ≈0 | ≈0 |

A alocação por chamada no A-1057 subiu +2% com V, +11% com G e +3% com H. A análise .NET levou G à Unity como finalista. O relatório final recomendou não adotar G diretamente: a vantagem sobre V era marginal e mudava de sinal conforme o cenário, e G acrescentava parâmetros, fallback, deduplicação, reordenação e mais alocação.

## Validação na Unity

Ambiente: Unity 6000.7.0f1, Mono, PlayMode. Cada sessão teve 80 pares em 8 blocos, com ordem alternada, 10 aquecimentos por versão e GC natural. A rodada de latência foi feita sem Profiler.

| Sessão | R (ms) | V (ms) | Economia pareada | Q1–Q3 | Blocos favoráveis |
|---|---:|---:|---:|---:|---:|
| A-1057 local | 20,2129 | 18,1446 | **+10,35%** | 7,78–12,91% | 8/8 |
| irregular | 10,9487 | 10,5259 | **+4,46%** | 1,63–6,91% | 8/8 |
| recusa `first` | 15,7713 | 16,0198 | −1,08% | −3,14–1,86% | 1/8 |
| recusa `later` | 16,3885 | 16,5098 | −0,20% | −4,28–3,05% | 3/8 |

As 9 etapas passaram. Layout, vias, diagnóstico, Commit, Undo, Redo e reabertura foram idênticos a R no A-1057 e no irregular. Nas recusas, o texto de erro e o primeiro diagnóstico foram idênticos bit a bit, e o estado não foi alterado.

### Critérios aplicados

| Critério | A-1057 | irregular |
|---|---|---|
| Ganho pareado ≥5% | atende | **não atende (4,46%)** |
| ≥6/8 blocos favoráveis | atende | atende |
| Q1 do contraste ≥0 | atende | atende |
| Sem regressão consistente nas recusas acima de 5% | atende | — |

**Caso intermediário reconhecido.** No irregular, o ganho ficou 0,54 ponto percentual abaixo do limiar. Três ressalvas acompanham esse resultado:
- houve uma única sessão por cenário;
- a mediana de R variou cerca de 3% entre as sessões de G e de V;
- caíram 13 coletas de GC dentro das chamadas de V, contra 4 dentro das de R.

**Decisão: adotar V.** O limiar de 5% era uma referência prática, não uma barreira dura. Motivos:
- 8/8 blocos favoráveis nos dois cenários aceitos;
- Q1 positivo nos dois;
- alocação apenas +2%;
- nenhuma regressão relevante nas recusas na Unity;
- V é a variante mais simples, sem parâmetros.

Não haverá ativação condicional: a regressão nas recusas que a justificaria não apareceu na Unity. Também não haverá nova rodada de validação.

## Integração à base oficial

O único arquivo de produção alterado é [RoadFootprint.cs](../../../Assets/Urbanworks/Domain/RoadFootprint.cs). Mudanças:
- Na primeira consulta de uma chamada de `PatchConflict`, nasce um vetor `Candidate[]` com ID, peça e envelope. Primeiro entram as peças isoladas, depois as dos nós com peça, na ordem de enumeração do layout.
- Cada origem percorre esse vetor linearmente. Para cada peça, aplica a mesma exclusão da própria origem e o mesmo `Bounds.Meets` de antes.
- O vetor substitui a tabela de envelopes da B+E e sai de escopo ao fim da validação, tanto no aceite quanto na recusa.

O que ficou igual:
- `Bounds`, `Bounds.Meets`, `Clip`, `Envelope`, as tolerâncias, a margem das rotatórias (`TotalWidth - Width - CurbWidth`) e a ordem dos conflitos;
- a API pública;
- nenhuma coleção mutável é exposta.

A implementação oficial não tem parâmetros, índice, fallback, deduplicação, reordenação nem cache entre propostas.

**Diferença de forma em relação à variante medida.** O código experimental de V ficou dentro da estrutura comum às variantes. Ele tinha três elementos que não fazem parte da ideia de V e não foram integrados:
- um pré-teste de caixa fechada antes de `Meets`. Ele é redundante, porque `Meets` exige desigualdades estritas, e todo par aprovado por `Meets` também passa no pré-teste. Com NaN, os dois testes falham;
- um retorno ao percurso original quando algum envelope não era finito ou estava invertido. O retorno usava o mesmo predicado na mesma ordem, então o resultado era igual;
- uma lista intermediária de ordinais.

Sem esses elementos, o conjunto e a ordem dos candidatos são os mesmos, e o trabalho por candidato é igual ou menor. A equivalência foi verificada com os controles da validação pós-integração.

## Validação pós-integração

- **Modelo:** a suíte existente passou em Release. A saída foi idêntica à da referência e405eaf compilada da mesma árvore. Só mudaram as linhas de tempo das medições internas da suíte.
- **Controles A5:** 105 assinaturas idênticas entre e405eaf e a integração, cobrindo:
  - limites dos envelopes bit a bit;
  - borda, recusa de transição, rotatórias conectadas e isoladas, recusa de rotatória isolada e proposta sem candidatos;
  - as 17 fixtures da A5 em quatro movimentos cada, incluindo B-M, B-G, B-T, `early`, `first` e `later`;
  - propostas descartadas sem mutação;
  - confirmação, recusa de prévia obsoleta e proposta sucessiva;
  - Undo, Redo e reabertura UWR1;
  - recusas por concorrente independente;
  - mutações de adição, adjacência, troca de perfil, remoção e desfazer.
- **Unity:** o compilador da Unity 6000.7.0f1 aceitou Domain, Application, Client e Hub Tests sem erros. O PlayMode da suíte existente passou com 1/1 (`pos-integracao/unity-playmode-20261217T001251Z`).

## Referência de desempenho do modelo em PlayMode

A referência oficial vem da verificação pós-integração (§6). Ela comparou a V integrada (8a7e215) com a B+E integrada (e405eaf, congelada em namespaces próprios) na mesma sessão. O protocolo foi o da A4:
- Unity 6000.7.0f1, Mono e PlayMode;
- A-1057 local;
- 80 pares em 8 blocos, alternando ±2 m e invertendo a ordem por bloco;
- 10 aquecimentos por versão e GC natural;
- funcional aprovado antes da medição, com equivalência em cada par.

| Condição | V integrada (referência) | B+E integrada, mesma sessão | Economia pareada |
|---|---|---:|---:|
| Sem Profiler (tempo) | **19,2308 ms**, Q1–Q3 18,9145–21,6986 | 21,3201 ms | **+9,73%** (Q1–Q3 7,37–11,36%, 8/8 blocos) |
| Com Profiler (condição da A4) | **20,7861 ms**, Q1–Q3 20,0831–21,5092 | 22,9396 ms | **+9,48%** (Q1–Q3 8,37–11,15%, 8/8 blocos) |
| Alocação mediana por chamada (GC.Alloc) | **2.044.144 bytes** | 2.005.000 bytes | +1,95% |

O ganho medido na validação experimental (+10,35%, Q1–Q3 7,78–12,91%) se manteve depois da integração.

**Referência histórica preservada:** B+E integrada, **20,6441 ms**, Q1–Q3 de 20,1261–20,9597 ms e **2.005.000 bytes por chamada**, com Profiler ativo ([decisão da A4](decisao-a4-envelopes.md)).

**Variação entre sessões (fato medido).** A mesma implementação B+E, medida com Profiler, levou 20,6441 ms na sessão da A4 e 22,9396 ms na sessão do §6, cerca de 11% a mais. A alocação foi idêntica nas duas (2.005.000 bytes). Por isso, comparar tempos absolutos entre sessões não é confiável. Só valem as comparações de tempo dentro da mesma sessão, como a economia pareada. A alocação se mostrou estável entre sessões.

A referência do modelo é diferente do tempo de quadro e do FPS do jogo. Ela serve para comparações sob as mesmas condições e não é um limite obrigatório de desempenho.

## Memória para decisões futuras

- **G** (não adotada): na Unity, +8,67% no A-1057 e +9,24% no irregular. Alocação +12%. Recusas não medidas na Unity. Motivo: vantagem marginal sobre V, com mais complexidade e mais alocação.
- **H** (não adotada): ficou abaixo de V e G no .NET (3 de 6 cenários consistentes) e não foi à Unity.
- **V contra G na Unity:** V ganhou no A-1057 (10,35% contra 8,67%) e G no irregular (9,24% contra 4,46%). É a direção inversa à do .NET, e as diferenças ficam dentro da variação entre sessões.
- **Recusas:** a regressão de cerca de 6% no .NET não se repetiu na Unity, onde a recusa custa cerca de 16 ms e a construção do vetor pesa pouco. A ativação condicional não se justifica.
- **Crescimento:** nenhuma variante tem custo constante. O tempo cresce principalmente com o número de origens revalidadas, e esse ganho não deve ser atribuído à indexação.

## Limitações

- As fixtures são sintéticas, mais o irregular derivado do A-287. Não há mapas reais.
- Houve uma única sessão Unity por cenário.
- B-G e B-T não ganham nada, porque o custo deles está fora de `PatchConflict`.
- Os tempos absolutos variaram cerca de 11% entre sessões, para o mesmo código.

Seguem como dívida técnica futura, fora desta frente e da próxima:
- índice para `PatchRoadBoxTests`;
- a inconsistência do pré-filtro de `NewContact` com `ChangeOverlap`;
- `EditContacts` e `ChangeOverlap` em edições grandes;
- prévia encadeada.

## Evidências

As evidências ficam na pasta `experimentos/frente-a5`, ao lado do checkout oficial `base`:

| Conteúdo | Caminho |
|---|---|
| Relatório final da A5 | `relatorio-final.md` |
| Validação de V | `relatorio-validacao-v.md` |
| Método | `metodo-e-limites.md` |
| Oráculo | `runs/oracle-20261216T232646517920Z` |
| Piloto | `runs/pilot-20261216T232746300986Z` |
| Coleta .NET | `runs/definitive-20261216T232857648603Z` |
| Análise .NET | `runs/analysis-20261216T233152702480Z` |
| Unity de G | `runs/unity-20261216T233828249872Z` |
| Unity de V | `runs/unity-20261216T235316213921Z`, com `sha256-manifest.txt` |
| Validação pós-integração | `pos-integracao` |
| Verificação §6 | `relatorio-verificacao-s6.md` e `runs/s6-unity-20261217T002005324157Z`, com `sha256-manifest.txt` |

As tentativas falhas foram preservadas:
- builds `…231905` e `…232036`;
- preparação do §6 `s6-unity-20261217T001947027434Z`;
- oráculos `…232430` e `…232546`;
- Unity `…233221508648Z`, com `NOTA-tentativa-falha.md`.
