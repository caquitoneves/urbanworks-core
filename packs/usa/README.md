# packs/usa — United States

Pacote regional do Early Access (ADR 0004). **Dados simplificados para validação técnica. Não substituem pesquisa
tributária, urbanística ou jurídica real.**

Referência funcional do sistema americano: [`docs/referencias/usa-regional-reference.md`](../../docs/referencias/usa-regional-reference.md).

## Arquivos

| Arquivo | Conteúdo |
|---|---|
| `pack.json` | Identidade (`usa`, versão 1, status `ea`), formato (`schemaVersion` 1), perfil padrão e lista de arquivos |
| `tax-table.json` | Entidades de governo e receitas: quem institui, quem arrecada, quem recebe |
| `zoning.json` | Regras de lote da cidade e as zonas (R-1, R-3, C-1, MU, I-1) |
| `classes.json` | Faixas de renda relativas à renda mediana da área (estrutura para a Fase 5) |
| `buildings.json` | Três arquétipos: casa isolada, apartamentos de 3 pavimentos, uso misto de 5 pavimentos |
| `states/*.json` | Perfis estaduais: `generic`, `texas`, `california` |

## O que é real, o que é aproximação, o que é genérico

**Estrutura (reflete o sistema real):**
- três níveis de governo e mais o condado, o distrito escolar e o distrito especial como entidades separadas;
- o imposto de renda federal não é receita municipal: o dinheiro federal e estadual chega à cidade como repasse;
- quem arrecada não é necessariamente quem recebe: o condado cobra o imposto predial e o divide;
- o distrito escolar recebe parte do imposto predial e repasses estaduais; **a escola não é despesa do município**;
- o imposto municipal sobre vendas é arrecadado pelo estado junto com o estadual e devolvido à cidade;
- não existe tabela nacional de zoneamento: as zonas aqui são um zoneamento euclidiano genérico.

**Aproximações (números de jogo):**
- alíquotas: uma alíquota efetiva por receita, sem faixas nem isenções;
- divisão do imposto predial: 50% distrito escolar, 30% cidade, 15% condado, 5% distrito especial;
- parte do imposto estadual sobre vendas devolvida à cidade: 20%;
- Texas e Califórnia: valores arredondados, conforme a nota em cada arquivo. A alíquota real varia por jurisdição,
  avaliação e entidades tributárias locais.

**Genérico (inventado de propósito):**
- `states/generic.json` — *Generic US State*: perfil plausível, **não é um estado real** e não é a média dos 50
  estados. Predial 1,0%, vendas estadual 4,0%, renda estadual 5%, financiamento escolar híbrido.

## Unidades

O Core é métrico: todo comprimento está em metros e toda área em m². Valores originais em pés:

| Valor | Pés | Metros |
|---|---|---|
| Lote mínimo da cidade | 2.500 ft² | 232,26 m² |
| Frente mínima | 25 ft | 7,62 m |
| Recuo de frente / fundo | 20 ft | 6,10 m |
| Recuo lateral | 5 ft | 1,52 m |
| Lote mínimo R-1 / R-3 | 5.000 / 6.000 ft² | 464,52 / 557,42 m² |
| Recuo de 10 ft / 25 ft | 10 / 25 ft | 3,05 / 7,62 m |

As alíquotas são frações (0,018 = 1,8%).

## O que ainda não está aqui

Ficam para fases futuras:
- formas de governo municipal: *mayor-council*, *council-manager*, *commission*;
- autonomia municipal (*home rule*);
- códigos de construção;
- impostos locais sobre renda e sobre hospedagem;
- *special assessments*;
- dívida municipal;
- zonas de matrícula escolar;
- os demais estados. Um estado novo só entra com dados verificados e documentados.
