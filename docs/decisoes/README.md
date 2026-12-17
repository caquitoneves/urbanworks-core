# Decisões arquiteturais (ADRs)

Decisões técnicas aprovadas. Cada ADR registra contexto, decisão, consequências e situação. **Um ADR aceito não é
alterado em silêncio:** uma atualização fica numa seção própria e datada, e uma decisão que substitua outra registra a
relação nos dois documentos.

| ADR | Decisão | Situação |
|---|---|---|
| [0001](0001-dotnet-10.md) | .NET 10 em vez de .NET 8 | Escopo limitado pelo ADR 0006 |
| [0002](0002-terreno-real.md) | Globo e terreno real na v1 | Aceita (11/12/2026); revisão de terreno natural × greide de projeto em 16/12/2026 |
| [0003](0003-desempenho-e-escalabilidade.md) | Desempenho adaptativo e escalabilidade | Aceita (11/12/2026) |
| [0003 — pendências](0003-pendencias-fase2.md) | Anexo do 0003: lacunas a resolver na Fase 2 (não é um ADR) | Nota de pendências |
| [0004](0004-pacote-usa.md) | Pacote regional dos EUA como validação da Fase 1 | Aceita (12/12/2026) |
| [0005](0005-validade-geometrica-e-viabilidade-viaria.md) | Validade geométrica separada de viabilidade viária; 10° provisório | Aceita (12/12/2026) |
| [0006](0006-unity.md) | Unity e domínio C# independente | Direção de plataforma, 13/12/2026 |
| [0007](0007-regras-regionais-e-jurisdicao.md) | Regras regionais, jurisdição e consumo pelo motor (sinalização como dado) | Aceita com ressalva (14/12/2026) |
| [0008](0008-persistencia-territorial.md) | Persistência territorial: contêiner `UWS1` com rede, terreno e lotes | Aceita (15/12/2026); condição satisfeita pela revisão do ADR 0002 de 16/12/2026; não autoriza implementação |
| [0009](0009-idioma-do-codigo.md) | Idioma do código: identificadores, comentários e textos ao desenvolvedor em inglês; documentação em pt-BR | Aceita (15/12/2026); migração dos identificadores `Trecho` → `Run` executada em 16/12/2026 |
| [0010](0010-lote-territorial-e-contrato-rua-lote.md) | Lote territorial e contrato rua → lote: `Lot` único, frentes sem tipo, revalidação sem recriação, `NetworkDelta` com linhagem | Aceita (16/12/2026, U08.0); não autoriza implementação |

Os registros originais mantêm seu contexto histórico. Para a plataforma atual, aplicar a atualização 0006. A próxima numeração é 0011.
