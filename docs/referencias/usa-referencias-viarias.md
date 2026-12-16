# USA Pack — matriz de referências viárias e de sinalização

**Situação:** referência de pesquisa (14/12/2026). Uma referência não é decisão aprovada ([README](README.md)). Este documento apoia a [especificação da U04.3](../especificacoes/u04.3-sinalizacao-horizontal.md) e a [ADR 0007 (aceita com ressalva)](../decisoes/0007-regras-regionais-e-jurisdicao.md).

## 1. Como ler

O documento usa a classificação de [05-pacotes-regionais §7.1](../produto/infraestrutura/05-pacotes-regionais.md), estendida assim:

| Estado | Significado nesta matriz |
|---|---|
| **Confirmada no texto oficial** | Lida no documento oficial, com seção identificada. |
| **Confirmada por busca, conferir no PDF** | Aparece em trechos do texto oficial retornados por buscas restritas a domínios oficiais. O PDF integral não pôde ser aberto nesta rodada: as conexões a `mutcd.fhwa.dot.gov` e `mutcd-dr.fhwa.dot.gov` foram recusadas. Precisa ser conferida no PDF antes de virar dado do pacote. |
| **Pesquisa pendente** | Ainda sem fonte lida. |
| **Default de desenvolvimento** | Valor do laboratório sem pretensão normativa. Nunca pode ser apresentado como conformidade. |

O MUTCD distingue três categorias de texto:
- **Standard:** "shall", obrigatório.
- **Guidance:** "should", recomendação.
- **Option:** "may", permissão.

Essas categorias não podem ser trocadas entre si: uma Guidance não vira obrigação no jogo.

Os valores do MUTCD estão em unidades americanas. O motor é métrico; a conversão fica no pacote, com o valor original guardado. Por exemplo, 4 in = 0,1016 m.

## 2. Documentos de referência

| ID proposto | Documento | Editor | Edição | Situação legal | Link oficial |
|---|---|---|---|---|---|
| `US.FHWA.MUTCD.11` | Manual on Uniform Traffic Control Devices for Streets and Highways | FHWA | 11ª edição, dezembro de 2023. Regra final publicada em 19/12/2023, vigência em 18/01/2024 | Padrão nacional (23 CFR 655). Os estados tinham até 18/01/2026 para adotar o MUTCD nacional, com ou sem suplemento, ou um MUTCD estadual em conformidade substancial. | [mutcd.fhwa.dot.gov](https://mutcd.fhwa.dot.gov/) · [Parte 3 (PDF)](https://mutcd.fhwa.dot.gov/pdfs/11th_Edition/part3.pdf) · [Federal Register 2023-27178](https://www.federalregister.gov/documents/2023/12/19/2023-27178/national-standards-for-traffic-control-devices-the-manual-on-uniform-traffic-control-devices-for) |
| `US.FHWA.MUTCD.11.R1` | MUTCD 11ª edição, Revisão 1 | FHWA | Vigência em 05/03/2026 | Correções técnicas. O conteúdo das alterações na Parte 3 ainda não foi verificado. | [Federal Register 2026-04365](https://www.federalregister.gov/documents/2026/03/05/2026-04365/national-standards-for-traffic-control-devices-the-manual-on-uniform-traffic-control-devices-for) |
| `US.CA.CAMUTCD.2026` | California MUTCD 2026 | Caltrans | 2026, vigência em 18/01/2026. Substitui o CA MUTCD 2014 Rev. 9 | Manual estadual em conformidade substancial com o MUTCD 11. A adoção da Revisão 1 nacional ainda não foi confirmada. | [dot.ca.gov/camutcd](https://dot.ca.gov/programs/safety-programs/camutcd/camutcd-2026) |
| `US.TX.TMUTCD.2025` | Texas MUTCD 2025 | TxDOT | 2025. Adotado em 13/11/2025, vigência em 18/01/2026 | Manual estadual baseado no MUTCD 11. A Revisão 1 estava proposta (Texas Register, 30/07/2026), com adoção final não confirmada. | [txdot.gov/tmutcd](https://www.txdot.gov/business/resources/traffic-design-standards/tmutcd.html) |
| `US.AASHTO.GDHS.7` | A Policy on Geometric Design of Highways and Streets ("Green Book") | AASHTO | 7ª edição, 2018, com errata | Referência técnica de projeto geométrico. A aplicabilidade federal (23 CFR 625, rede NHS) e uma eventual edição mais nova estão em **pesquisa pendente**. Documento pago: só citar seções, sem reproduzir conteúdo. | [Anúncio AASHTO](https://aashtojournal.transportation.org/aashto-releases-7th-edition-of-its-highway-street-design-green-book/) · [Errata](https://downloads.transportation.org/GDHS-7-Errata.pdf) |
| `US.ACCESS.PROWAG.2023` | Accessibility Guidelines for Pedestrian Facilities in the Public Right-of-Way | U.S. Access Board | Regra final de 08/08/2023. A vigência aparece como 07/09/2023 no Federal Register e 07/10/2023 no preâmbulo, por causa de uma correção em 88 FR 61470 | Diretriz. Só é exigível onde for adotada. | [Federal Register 2023-16149](https://www.federalregister.gov/documents/2023/08/08/2023-16149/accessibility-guidelines-for-pedestrian-facilities-in-the-public-right-of-way) |
| `US.DOT.PROWAG.ADOPT.2024` | Adoção do PROWAG pelo DOT (49 CFR 37.9) | U.S. DOT | Regra final de 18/12/2024, vigência em 17/01/2025. Fiscalização adiada até 20/03/2025 (aviso de 19/02/2025) | Exigível pelo DOT para construção nova e alteração de **paradas de transporte coletivo** no espaço público. A adoção pelo DOJ está em **pesquisa pendente**. | [Federal Register 2024-29990](https://www.federalregister.gov/documents/2024/12/18/2024-29990/transportation-for-individuals-with-disabilities-adoption-of-accessibility-standards-for-pedestrian) · [Aviso 2025-02811](https://www.federalregister.gov/documents/2025/02/19/2025-02811/transportation-for-individuals-with-disabilities-adoption-of-accessibility-standards-for-pedestrian) |
| `US.NACTO.USDG` | Urban Street Design Guide | NACTO | Já citado em [01-tipologias](../produto/infraestrutura/01-tipologias-e-referencias.md) | Boa prática. Não tem força normativa. | [nacto.org](https://nacto.org/publication/urban-street-design-guide/) |

## 3. Matriz de rastreabilidade — sinalização horizontal (escopo da U04.3)

As seções do MUTCD 11 abaixo vêm de trechos oficiais retornados pela busca. **Todas** precisam ser conferidas no PDF antes de entrar como dado do pacote.

| Sistema | Regra ou valor | Referência técnica | Origem | Aplicabilidade | Estado |
|---|---|---|---|---|---|
| Linhas longitudinais | Linha normal de 4 a 6 in (0,102 a 0,152 m). A largura indica o grau de ênfase. | MUTCD 11, Cap. 3A, padrões e larguras de linhas longitudinais (3A.04 segundo a busca) | Federal | Nacional. Estados podem fixar valores dentro da faixa. | Confirmada por busca, conferir no PDF |
| Linhas longitudinais | Linha larga: pelo menos o dobro da largura da linha normal | MUTCD 11, Cap. 3A | Federal | Nacional | Pesquisa pendente (valor do MUTCD 2009; não lido no 11) |
| Linhas longitudinais | Linha dupla: duas linhas paralelas com espaço perceptível entre elas. Guidance do MUTCD 11: o espaço não deve passar de 2 vezes a largura de uma linha. | MUTCD 11, Cap. 3A | Federal | Nacional | Confirmada por busca, conferir no PDF |
| Linhas longitudinais | Linha tracejada: segmentos de 10 ft (3,048 m) e vãos de 30 ft (9,144 m), ou outra proporção semelhante conforme velocidade e necessidade de delineamento | MUTCD 11, Cap. 3A | Federal (Guidance) | Nacional. Estados e órgãos locais podem usar outra proporção. | Confirmada por busca, conferir no PDF |
| Linhas longitudinais | Pontilhada como linha de faixa (3B.07): segmentos de 3 ft e vãos de 9 ft. Pontilhada como extensão em interseção ou taper: segmentos de 2 ft e vãos de 2 a 6 ft. A extensão tem pelo menos a largura da linha que prolonga (Standard). | MUTCD 11, Cap. 3A e 3B.07 | Federal (Guidance e Standard) | Nacional | Confirmada por busca, conferir no PDF |
| Linhas longitudinais | Significado: a linha tracejada indica condição permissiva | MUTCD 11, Cap. 3A | Federal | Nacional | Confirmada por busca, conferir no PDF |
| Cores | Amarela separa fluxos opostos e marca a borda esquerda de pistas divididas e de mão única. Branca separa fluxos no mesmo sentido e marca a borda direita. | MUTCD 11, Cap. 3A (cores) | Federal | Nacional | Pesquisa pendente (regra conhecida das edições anteriores; não lida no 11) |
| Linha central | Standard: obrigatória em vias urbanas arteriais e coletoras pavimentadas, não divididas, de mão dupla, com pelo menos 20 ft e 6.000 veículos/dia ou mais, e em toda via não dividida de mão dupla com 3 ou mais faixas. Guidance: urbanas com 4.000 veículos/dia ou mais; rurais com pelo menos 18 ft e 3.000 veículos/dia ou mais. | MUTCD 11, 3B.02 | Federal | Depende de classe funcional e volume (ADT), que o jogo ainda não modela. Estados podem ser mais exigentes. | Confirmada por busca, conferir no PDF |
| Linha central | Padrões admitidos: dupla contínua, contínua com tracejada, tracejada simples. Inclui a regra para 4 ou mais faixas. | MUTCD 11, 3B.01 a 3B.03 | Federal | Nacional. Zonas de ultrapassagem dependem de estudo de distância de visibilidade. | Pesquisa pendente |
| Linha de faixa | Quando é obrigatória; contínua ou tracejada; linha larga contínua; pontilhada antes de supressão de faixa | MUTCD 11, 3B.04 a 3B.07 | Federal | Nacional | Pesquisa pendente (só a pontilhada de 3/9 ft foi confirmada) |
| Linha de bordo | Standard: em freeways e expressways, e em arteriais rurais com pelo menos 20 ft e 6.000 veículos/dia ou mais. Guidance: arteriais e coletoras rurais com pelo menos 20 ft e 3.000 veículos/dia ou mais. Não deve ser usada onde estudo de engenharia indicar perda de segurança. | MUTCD 11, 3B.10 | Federal | Depende de classe e volume. O uso em ruas com meio-fio fica a critério da jurisdição. | Confirmada por busca, conferir no PDF |
| Transição de redução de faixa | Guidance: L = W·S para limite de 45 mph ou mais; L = W·S²/60 abaixo de 45 mph (L em ft, W em ft, S em mph). Mínimo de 100 ft em área urbana e 200 ft em área rural. | MUTCD 11, Parte 3, seção de lane-reduction transition (3B.12 segundo a busca) | Federal (Guidance) | Nacional. A Parte 6 (obras) usa outro limite (40 mph) e **não se aplica** à via permanente. | Confirmada por busca, conferir no PDF |
| Canalização e aproximação de obstruções | Tipo, largura e cor da linha de canalização; fórmula do taper de aproximação | MUTCD 11, Cap. 3B | Federal | Nacional | Pesquisa pendente |
| Travessia de pedestres | Linhas transversais de 6 a 24 in (Standard). Largura mínima da faixa de 6 ft (Standard); 8 ft fora de interseção com limite de 40 mph ou mais. | MUTCD 11, 3C.01 | Federal | Nacional | Confirmada por busca, conferir no PDF |
| Linha de retenção e de "dê a preferência" | Larguras: 12 a 24 in no MUTCD 2009; seção 3B.19 no MUTCD 11 | MUTCD 11, 3B.19 | Federal | Nacional | Pesquisa pendente (valor só do MUTCD 2009) |
| Ciclofaixa | Linhas e símbolos de ciclofaixa | MUTCD 11, Parte 9 | Federal | Nacional | Pesquisa pendente |
| Suplementos estaduais | Diferenças do CA MUTCD 2026 e do TMUTCD 2025 na Parte 3 | CA MUTCD 2026; TMUTCD 2025 | Estadual | Só no perfil do estado correspondente | Pesquisa pendente (só a vigência foi confirmada) |

## 4. Matriz de rastreabilidade — engenharia geométrica relacionada

| Sistema | Regra ou valor | Referência técnica | Origem | Aplicabilidade | Estado |
|---|---|---|---|---|---|
| Largura de faixa | Faixas por classe funcional e contexto | AASHTO GDHS 7; manuais estaduais de projeto | Técnica e estadual | Varia por estado e órgão. A largura do `roads.json` é **default de desenvolvimento** (`dimensions: Experimental`). | Pesquisa pendente |
| Transição geométrica entre perfis (U04.2) | Meia extensão de max(6 m; 3 × deslocamento lateral) com smoothstep | Nenhuma | — | Laboratório | **Default de desenvolvimento**. Não equivale ao taper do MUTCD; ver §3. |
| Raio de esquina | Raio do meio-fio por tipo de veículo e contexto | AASHTO GDHS 7; manuais estaduais e locais | Técnica e local | Varia | Pesquisa pendente |
| Classificação funcional | Arterial, coletora, local; urbano e rural | FHWA Highway Functional Classification Concepts, Criteria and Procedures | Federal | Nacional | Pesquisa pendente (edição a identificar) |
| Acessibilidade | Rampas, largura de passeio e travessias acessíveis | PROWAG (Access Board, 2023) e adoção pelo DOT (2025) | Federal | Exigível pelo DOT em paradas de transporte coletivo. O restante depende de adoção pelo DOJ ou pela jurisdição. | Pesquisa pendente |

## 5. Pendências de pesquisa (ordem sugerida)

1. Abrir o PDF da Parte 3 do MUTCD 11 e conferir cada linha "Confirmada por busca" da §3: seção exata, categoria (Standard, Guidance ou Option) e texto.
2. Ler as alterações da Revisão 1 (2026) que tocam a Parte 3.
3. Ler as seções da linha central (3B.01 a 3B.03, incluindo 4 ou mais faixas), das linhas de faixa (3B.04 a 3B.07), da canalização e da cor.
4. Parte 9 (ciclofaixas) e 3B.19 (linhas de retenção).
5. CA MUTCD 2026 e TMUTCD 2025: listar só as diferenças da Parte 3 em relação ao nacional.
6. FHWA Functional Classification (edição vigente) e a aplicabilidade do GDHS 7 pelo 23 CFR 625.
