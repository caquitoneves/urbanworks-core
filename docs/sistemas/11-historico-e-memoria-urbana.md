# URBANWORKS — SISTEMA 11: HISTÓRICO E MEMÓRIA URBANA

> **Base Unity.** Este documento define o domínio e mantém seu status de aprovação. Consulte o [plano operacional](../plano-operacional-de-desenvolvimento.md) para verificar o que existe em código. Nomes de tipos e operações aqui descrevem o modelo pretendido.

**Status:** Proposta arquitetural e diretriz de produto — sujeita a revisão.  
**Escopo:** Registro histórico, memória territorial, rastreabilidade de transformações, decisões, acontecimentos, evidências e evolução urbana.  
**Dependências principais:** Core, Sistema 01, Sistema 02, Sistema 05, Sistema 07, Sistema 08, Sistema 09, Sistema 10, Sistema 12 e Sistema 13.  
**Princípio central:** O mundo do Urbanworks possui uma história persistente. Suas transformações deixam registros coerentes, rastreáveis e consultáveis, sem exigir que cada detalhe da simulação seja armazenado individualmente para sempre.

**Caminho:** `docs/sistemas/11-historico-e-memoria-urbana.md`  
**Fase no catálogo:** 5. A seção 21 propõe capacidades preliminares anteriores, sem alterar o catálogo nem autorizar a implementação integral.

---

## 1. Identidade e propósito

O Sistema 11 é responsável pela preservação da história e da memória do mundo simulado.

Sua função é registrar, organizar, relacionar e disponibilizar informações históricas sobre:

- Formação e transformação dos territórios.
- Fundação, expansão, reorganização e declínio de cidades.
- Construções, reformas, ampliações, demolições e reconstruções.
- Mudanças de uso e ocupação do solo.
- Obras públicas e privadas.
- Alterações de infraestrutura e serviços.
- Decisões administrativas, políticas e institucionais.
- Aquisições, transferências e transformações patrimoniais relevantes.
- Desastres, crises, recuperação e reconstrução.
- Transformações ambientais e territoriais.
- Mudanças demográficas e econômicas relevantes.
- Conflitos, negociações, acordos e consequências.
- Acontecimentos que alteram a identidade de bairros e municípios.

O sistema deve permitir que o jogador compreenda não apenas o estado atual da cidade, mas também **como e por que ela chegou até ali**.

A memória urbana não será somente uma cronologia. Ela deverá conectar acontecimentos, lugares, entidades, decisões, agentes, consequências e períodos históricos.

### 1.1 Objetivo principal

Construir uma memória histórica persistente, consultável e coerente com a evolução do mundo, preservando a relação entre:

1. O acontecimento original.
2. O contexto em que ocorreu.
3. Os agentes e autoridades envolvidos.
4. O território e as entidades afetadas.
5. As decisões que antecederam ou sucederam o acontecimento.
6. As consequências observadas.
7. As evidências e fontes disponíveis.
8. A interpretação histórica construída posteriormente.

### 1.2 O que o sistema não pretende fazer

O Sistema 11 não deve:

- Simular novamente acontecimentos passados.
- Substituir os sistemas que produzem os dados originais.
- Tornar-se proprietário de todos os dados históricos dos demais sistemas.
- Armazenar indiscriminadamente cada atualização interna da simulação.
- Confundir registros históricos com notificações da interface.
- Garantir que todos os acontecimentos sejam conhecidos pelo jogador.
- Inventar histórias individuais quando só existem dados agregados.
- Transformar automaticamente todo acontecimento em uma narrativa escrita.
- Recalcular o passado quando parâmetros ou regras atuais forem alterados.
- Substituir o sistema de eventos e integração.

---

## 2. Conceitos fundamentais

### 2.1 Acontecimento

Algo que ocorreu no mundo simulado em determinado contexto temporal e territorial.

Exemplos:

- Uma construção foi concluída.
- Uma avenida foi inaugurada.
- Uma área sofreu inundação.
- Um município alterou seu zoneamento.
- Uma propriedade mudou de titular.
- Um serviço público deixou de funcionar.
- Um bairro passou por transformação econômica relevante.

Um acontecimento pode ser produzido por um ou mais sistemas.

### 2.2 Registro histórico

Representação persistente de um acontecimento ou de uma informação histórica relevante.

O registro preserva referências ao fato original, ao seu contexto e às informações necessárias para sua interpretação futura.

Nem todo acontecimento transitório precisa gerar um registro histórico permanente.

### 2.3 Memória urbana

Conjunto organizado de registros históricos, relações, evidências, informações territoriais e interpretações referentes ao mundo simulado.

A memória permite compreender a evolução de lugares, instituições e comunidades.

### 2.4 Evidência histórica

Informação que sustenta a existência, a descrição ou a interpretação de um acontecimento.

Exemplos:

- Registro administrativo.
- Decisão formal.
- Documento de licenciamento.
- Avaliação de impacto.
- Relatório de desastre.
- Registro de conclusão de obra.
- Indicador estatístico consolidado.
- Registro de transferência patrimonial.

A evidência não precisa ser necessariamente um documento visual. Pode ser uma referência persistente a dados produzidos por outro domínio.

### 2.5 Marco histórico

Acontecimento ou período de importância especial para a trajetória de uma unidade territorial, instituição ou entidade.

Exemplos:

- Fundação de uma cidade.
- Criação de um município.
- Inauguração de infraestrutura estruturante.
- Grande desastre.
- Alteração institucional.
- Transformação urbanística de grande escala.
- Recuperação de uma região anteriormente degradada.

### 2.6 Período histórico

Intervalo utilizado para organizar e interpretar acontecimentos.

Pode representar:

- Um mandato.
- Uma administração.
- Uma fase de expansão urbana.
- Um ciclo econômico.
- Um período de crise.
- Uma etapa de transformação territorial.
- Um intervalo definido pelo jogador ou pela simulação.

Períodos históricos não devem depender exclusivamente de calendários políticos. Uma transformação urbana pode atravessar vários mandatos.

### 2.7 Narrativa histórica

Apresentação interpretativa de acontecimentos e relações históricas.

Pode ser produzida por regras determinísticas, modelos de síntese ou sistemas de apresentação, desde que permaneça vinculada aos registros e evidências que a sustentam.

Uma narrativa não substitui o registro histórico original.

---

## 3. Separação entre acontecimento, evento, histórico e narrativa

Esta separação é obrigatória para evitar sobreposição com o Sistema 12.

| Conceito | Responsabilidade |
|---|---|
| Acontecimento | Fato ocorrido no mundo simulado. |
| Evento | Representação estruturada utilizada para comunicar ou integrar acontecimentos entre sistemas. |
| Registro histórico | Preservação persistente de um acontecimento relevante. |
| Evidência | Fonte ou referência que sustenta o registro. |
| Memória urbana | Organização das informações históricas ao longo do tempo. |
| Narrativa | Interpretação e apresentação de informações históricas. |

### 3.1 Relação com o Sistema 12

O Sistema 12 deverá estabelecer os contratos de eventos e integração.

O Sistema 11 poderá consumir eventos históricos relevantes e produzir registros persistentes a partir deles.

Entretanto:

- Receber um evento não significa que ele deva ser arquivado permanentemente.
- A existência de um registro histórico não depende de uma notificação ao jogador.
- O Sistema 11 não deve assumir a propriedade do evento original.
- A ausência de notificação não significa ausência de registro histórico.
- Um mesmo acontecimento pode produzir vários eventos de integração, mas não deve gerar duplicações históricas indevidas.

### 3.2 Exemplo

Uma obra pública é concluída.

1. O Sistema 01 confirma a conclusão física da construção.
2. O Sistema 05 mantém o registro administrativo e de licenciamento pertinente.
3. O Sistema 06 registra a disponibilidade operacional do serviço, quando aplicável.
4. O Sistema 12 disponibiliza os eventos correspondentes aos sistemas interessados.
5. O Sistema 11 registra o marco histórico da conclusão da obra, relacionando as referências de origem.

O Sistema 11 não decide se a obra foi concluída, não valida o licenciamento e não determina quando o serviço entra em operação.

---

## 4. Princípios arquiteturais

### Princípio 1 — A história não é reescrita silenciosamente

Um registro histórico confirmado não pode desaparecer ou ser alterado sem rastreabilidade.

Correções devem preservar o registro anterior e documentar a retificação.

### Princípio 2 — A memória não é uma cópia integral da simulação

O sistema não precisa armazenar cada variável, atualização ou passo temporal.

Deve preservar informações historicamente relevantes, referências e consolidações adequadas.

### Princípio 3 — A origem dos fatos permanece nos sistemas responsáveis

O Sistema 11 registra referências aos dados originais, sem duplicar a autoridade sobre eles.

### Princípio 4 — O passado deve permanecer coerente com as regras da época

Alterações posteriores de regras, parâmetros, legislação regional ou modelos econômicos não devem reescrever acontecimentos anteriores.

### Princípio 5 — A identidade das entidades deve ser preservada

Quando uma construção, propriedade, unidade territorial ou instituição possuir identidade persistente, os registros históricos devem referenciar essa identidade.

Quando uma entidade deixar de existir, sua história não deve ser apagada automaticamente.

### Princípio 6 — Agregação não significa perda de coerência

O sistema deve preservar registros agregados quando o mundo for simulado em escala agregada.

Não deve inventar indivíduos, famílias, proprietários ou acontecimentos específicos para preencher lacunas.

### Princípio 7 — História e conhecimento são dimensões diferentes

Um acontecimento pode ter ocorrido sem que todas as autoridades, agentes ou o jogador tenham conhecimento dele.

O sistema deve separar a existência histórica de um fato da disponibilidade de informações sobre ele.

### Princípio 8 — A memória deve ser útil para investigação

O jogador precisa conseguir descobrir relações, causas, consequências e transformações, e não apenas consultar uma lista cronológica.

---

## 5. Escopo funcional

O Sistema 11 deverá contemplar os seguintes domínios.

### 5.1 História territorial

- Formação e transformação de territórios.
- Criação e reorganização de unidades administrativas.
- Alterações de limites territoriais.
- Expansão urbana.
- Formação e transformação de bairros.
- Mudanças de centralidade.
- Alterações de uso do solo.
- Transformações de áreas rurais e urbanas.
- Reorganizações territoriais e intermunicipais.

### 5.2 História das construções

- Fundação e implantação.
- Construção e conclusão.
- Ocupação inicial, quando houver fonte válida.
- Reformas.
- Ampliações.
- Mudanças relevantes de uso.
- Danos.
- Recuperações.
- Demolições.
- Reconstruções.
- Preservação e tombamento, quando aplicáveis.

A identidade da construção deve respeitar as regras do Sistema 01.

Uma reconstrução após demolição pode representar uma nova entidade, mesmo que ocupe o mesmo local.

A história deverá permitir relacionar a construção anterior, a demolição e a nova construção sem confundir suas identidades.

### 5.3 História da infraestrutura

- Implantação de redes.
- Ampliação de capacidade.
- Desativação.
- Interrupções relevantes.
- Modernização.
- Falhas estruturais.
- Recuperação.
- Mudanças de cobertura e atendimento.
- Integração entre municípios.

### 5.4 História administrativa e institucional

- Criação de órgãos.
- Mudanças de competências.
- Alterações administrativas.
- Aprovação e revogação de políticas.
- Mudanças de zoneamento.
- Licenciamentos relevantes.
- Contratos públicos.
- Concessões.
- Decisões de autoridades.
- Eleições e transições de governo, quando implementadas.
- Processos institucionais relevantes.

### 5.5 História patrimonial e imobiliária

- Aquisições.
- Transferências.
- Desapropriações.
- Constituição e encerramento de direitos.
- Mudanças de titularidade.
- Alterações relevantes de concentração patrimonial.
- Conflitos de interesse.
- Negociações e acordos.

O Sistema 09 permanece responsável pelas relações patrimoniais e contratuais. O Sistema 11 preserva referências históricas e acontecimentos relevantes.

### 5.6 História ambiental e de riscos

- Transformações ambientais.
- Alterações de exposição territorial.
- Desastres.
- Danos.
- Interrupções de serviços.
- Deslocamentos e perdas.
- Resposta emergencial.
- Recuperação.
- Reconstrução.
- Mudanças na vulnerabilidade territorial.

O Sistema 10 continua responsável pelo modelo de riscos, desastres e recuperação.

### 5.7 História social e econômica

- Mudanças demográficas relevantes.
- Crescimento e redução populacional.
- Migração agregada.
- Transformações de emprego e atividade econômica.
- Alterações de renda e distribuição.
- Mudanças de ocupação.
- Desigualdade territorial.
- Transformações de bairros e centralidades.

A granularidade depende dos dados efetivamente disponíveis nos sistemas responsáveis e do nível de simulação vigente.

---

## 6. Critérios de relevância histórica

Não é viável nem desejável transformar cada alteração interna da simulação em um registro histórico permanente.

O sistema deve possuir critérios para determinar quais acontecimentos merecem preservação.

### 6.1 Categorias de relevância

**Categoria A — Marcos estruturantes**

Acontecimentos que alteram significativamente a trajetória do mundo.

Exemplos:

- Fundação de cidade.
- Criação de município.
- Construção de infraestrutura estruturante.
- Grande desastre.
- Alteração institucional importante.
- Reorganização territorial.
- Transformação urbanística de grande escala.

**Categoria B — Acontecimentos relevantes**

Acontecimentos com consequências duradouras ou importância territorial, administrativa, econômica ou social.

Exemplos:

- Conclusão de obra pública relevante.
- Alteração de zoneamento.
- Desapropriação.
- Encerramento de equipamento público.
- Mudança significativa de atividade econômica.
- Recuperação de bairro.

**Categoria C — Registros periódicos e consolidados**

Informações que descrevem a evolução do território ao longo de períodos.

Exemplos:

- Crescimento populacional anual.
- Evolução do estoque habitacional.
- Evolução da arrecadação.
- Mudanças de densidade.
- Indicadores de mobilidade.
- Evolução da infraestrutura.

**Categoria D — Registros operacionais temporários**

Informações que podem ser úteis durante a execução, mas não precisam integrar permanentemente a memória histórica.

Exemplos:

- Atualizações intermediárias de cálculo.
- Reavaliações temporárias.
- Estados transitórios.
- Mensagens técnicas.
- Atualizações de interface.
- Eventos de rotina sem relevância histórica.

### 6.2 Regras de classificação

A classificação deve considerar:

- Magnitude.
- Duração.
- Reversibilidade.
- Quantidade e importância das entidades afetadas.
- Impacto territorial.
- Impacto social e econômico.
- Relevância institucional.
- Interesse histórico.
- Necessidade de auditoria.
- Regras do pacote regional, quando aplicáveis.

A classificação não deve depender exclusivamente da intensidade visual do acontecimento.

Uma decisão administrativa aparentemente pequena pode ter consequências históricas importantes.

### 6.3 Configuração regional

Pacotes regionais poderão definir categorias e critérios complementares.

Entretanto, não poderão remover os princípios fundamentais de rastreabilidade, integridade e preservação de registros confirmados.

---

## 7. Estrutura de um registro histórico

O registro histórico deverá possuir estrutura conceitual suficiente para permitir consultas, relações e auditoria.

A estrutura abaixo é ilustrativa e não representa um contrato definitivo de código.

```text
HistoricalRecord
  Id
  RecordType
  Category
  Significance
  Status

  SubjectReferences[]
  RelatedEntityReferences[]
  TerritorialReferences[]

  SourceDomain
  SourceEventReference
  SourceRecordReferences[]

  OccurredAt
  ValidFrom
  ValidUntil
  RecordedAt
  ReceivedAt
  RegisteredAt

  GranularityReference
  MaterializationReference

  Description
  ContextReference
  EvidenceReferences[]

  CausalRelations[]
  ConsequenceRelations[]

  HistoricalPeriodReference
  VisibilityPolicyReference

  SchemaVersion
  SourceVersion
  RuleVersion

  CorrectionReferences[]
  SupersedesReference
```

### 7.1 Identidade

Cada registro confirmado deve possuir identidade persistente.

A identidade não deve depender de:

- Posição na lista.
- Data de exibição.
- Ordem de consulta.
- Identidade temporária da interface.

### 7.2 Referências de entidades

Um registro pode relacionar-se com várias entidades.

Exemplos:

- Uma obra pode envolver diversos lotes, edifícios e unidades administrativas.
- Um desastre pode afetar bairros, construções, infraestrutura e serviços.
- Uma alteração de zoneamento pode afetar centenas de lotes.
- Uma desapropriação pode envolver vários titulares e direitos.

Não assumir relação um-para-um entre registro e entidade.

### 7.3 Referências territoriais

A localização histórica deve ser preservada de maneira que continue compreensível após alterações territoriais.

Um acontecimento ocorrido em determinado bairro não deve perder seu contexto quando o bairro for reorganizado ou quando seus limites forem alterados.

### 7.4 Datas e temporalidade

É necessário distinguir:

- Quando o acontecimento ocorreu.
- Quando determinada condição passou a valer.
- Quando o sistema recebeu a informação.
- Quando o registro foi efetivamente persistido.

Essas datas podem ser diferentes.

O Sistema 11 deverá utilizar o modelo temporal compartilhado pelo Core e pelo SimulationClock, sem criar um relógio próprio.

**Contrato temporal comum (proposta).** Os campos seguem a semântica definida no [Sistema 12, §5.3.1](12-eventos-e-integracao-entre-sistemas.md), em tempo lógico de jogo:

| Campo | Significado no registro histórico |
|---|---|
| `OccurredAt` | Quando o acontecimento ocorreu no mundo simulado (copiado da origem) |
| `ValidFrom` / `ValidUntil` | Período em que a condição registrada produziu efeitos |
| `RecordedAt` | Quando o domínio de origem persistiu o fato (copiado da origem) |
| `ReceivedAt` | Quando o Sistema 11 recebeu a informação |
| `RegisteredAt` | Quando o Sistema 11 confirmou o registro histórico, depois de validar referências e classificar a relevância |

`RegisteredAt` existe porque um registro pode ser recebido e permanecer provisório até que suas referências de origem estejam válidas (seção 9.5; questão 3). Se a distinção entre registro provisório e confirmado não for adotada, `RegisteredAt` coincide com `ReceivedAt` e deve ser removido. A ordem `ReceivedAt ≤ RegisteredAt` refere-se ao recebimento pelo próprio Sistema 11; o recebimento por outros consumidores do mesmo evento não condiciona o `RegisteredAt`.

**Granularidade e proveniência.** `GranularityReference` indica a resolução em que os dados de origem estavam representados ([Sistema 13](13-simulacao-multiescala.md), §17). `MaterializationReference`, quando presente, indica que a entidade referenciada foi individualizada a partir de uma distribuição agregada, e em qual instante. Esses metadados pertencem ao Sistema 13 e são apenas referenciados aqui.

---

## 8. Temporalidade histórica

A história precisa representar acontecimentos que possuem duração, alterações sucessivas e consequências posteriores.

### 8.1 Acontecimentos instantâneos

Exemplos:

- Aprovação de uma decisão.
- Transferência patrimonial concluída.
- Fundação formal de uma instituição.
- Inauguração de uma infraestrutura.

### 8.2 Processos históricos com duração

Exemplos:

- Construção de uma avenida.
- Recuperação de uma área.
- Transformação econômica de um bairro.
- Processo de expansão urbana.
- Reorganização administrativa.
- Recuperação após desastre.

O sistema deverá permitir relacionar o início, as etapas relevantes e a conclusão de um processo.

Não é necessário criar um registro permanente para cada atualização de progresso.

### 8.3 Validade temporal

Uma informação histórica pode possuir período de validade.

Exemplo:

Uma determinada regra de zoneamento entrou em vigor em determinado momento e deixou de valer posteriormente.

O registro deve preservar ambos os períodos, sem fazer a regra atual parecer aplicável retroativamente.

### 8.4 Tempo histórico e tempo de processamento

O registro histórico não deve depender do momento em que o sistema conseguiu processar uma informação.

A data do acontecimento deve permanecer distinta do instante de processamento e persistência.

### 8.5 Calendário regional

A apresentação de datas e períodos deve respeitar a configuração regional aplicável, quando existir.

O calendário interno da simulação não deve ser confundido automaticamente com o calendário civil, fiscal, eleitoral ou religioso de uma região.

---

## 9. Integridade, correções e retificações

A memória histórica precisa preservar confiança.

### 9.1 Registro confirmado

Depois de confirmado, o registro histórico não deve ser sobrescrito silenciosamente.

Uma atualização posterior deve ser representada por uma nova versão, retificação ou relação de substituição.

### 9.2 Correção de erro

Se um sistema de origem corrigir uma informação:

1. O Sistema 11 recebe a referência à correção.
2. Identifica o registro histórico afetado.
3. Preserva a informação anterior.
4. Registra a correção e sua origem.
5. Mantém a relação entre a informação original e a corrigida.
6. Atualiza as consultas e apresentações que dependem da versão vigente.

### 9.3 Correção não significa apagamento

Uma demolição não apaga a história de uma construção.

Uma transferência não apaga a titularidade anterior.

Uma revogação não apaga a decisão original.

Uma anulação não deve fazer parecer que o acontecimento nunca existiu.

A memória precisa registrar o fato original e seu desfecho jurídico, administrativo ou operacional.

### 9.4 Idempotência

A mesma origem não pode gerar registros históricos duplicados apenas porque um evento foi entregue novamente.

O sistema deve reconhecer a identidade da origem e a versão do acontecimento.

### 9.5 Consistência

O Sistema 11 deve detectar referências inválidas, ausentes ou incompatíveis.

Quando um sistema de origem estiver temporariamente indisponível, o registro não deve ser completado com informações inventadas.

---

## 10. Relações causais e consequências

Uma das principais funcionalidades do Sistema 11 será permitir que o jogador compreenda relações históricas.

A memória não deve se limitar à cronologia.

### 10.1 Relações possíveis

- Causou.
- Contribuiu para.
- Foi consequência de.
- Foi resposta a.
- Foi autorizado por.
- Foi contestado por.
- Substituiu.
- Ampliou.
- Interrompeu.
- Reverteu.
- Recuperou.
- Ocorreu simultaneamente a.
- Afetou.
- Foi afetado por.

Essas relações são categorias conceituais. A lista definitiva deverá ser refinada durante a revisão.

### 10.2 Causalidade comprovada e associação

O sistema deve distinguir:

**Relação causal confirmada:** existe uma regra, decisão ou evidência que sustenta a relação.

**Contribuição provável:** há evidências de influência, mas não de causalidade exclusiva.

**Associação temporal ou territorial:** os acontecimentos estão relacionados por período ou local, sem comprovação causal.

O sistema não pode apresentar simples correlação como causalidade comprovada.

### 10.3 Múltiplas causas

Um acontecimento pode resultar de vários fatores.

Exemplo:

A perda de atividade econômica de um bairro pode estar relacionada a:

- Mudanças de acessibilidade.
- Transformações imobiliárias.
- Alterações de demanda.
- Encerramento de equipamentos.
- Crises econômicas.
- Decisões administrativas.

O sistema deve permitir relações múltiplas sem reduzir fenômenos complexos a uma única causa.

### 10.4 Consequências tardias

Uma decisão pode produzir consequências meses ou anos depois.

A memória deve permitir conectar a decisão original aos resultados posteriores, preservando a diferença entre previsão, hipótese e consequência efetivamente observada.

---

## 11. Identidade histórica e ciclo de vida das entidades

O Sistema 11 precisa respeitar a identidade persistente das entidades mantidas pelos sistemas de domínio.

### 11.1 Construções

Uma construção pode:

- Ser implantada.
- Ser concluída.
- Ser reformada.
- Ser ampliada.
- Ter seu uso alterado.
- Ser danificada.
- Ser recuperada.
- Ser demolida.
- Ser reconstruída.

O histórico deverá preservar a sequência e as relações entre essas etapas.

Uma construção reconstruída após demolição não deve ser confundida com a construção anterior apenas por ocupar o mesmo terreno.

### 11.2 Lotes e territórios

Mudanças de geometria, divisão, união ou reorganização territorial não podem apagar referências históricas.

Quando um lote for dividido, por exemplo, registros anteriores devem continuar vinculados ao território histórico original e, quando houver informação suficiente, relacionados aos novos territórios derivados.

A forma de representar genealogia territorial deverá ser compatível com o Sistema 02 e o Sistema 03.

### 11.3 Propriedades e direitos

O Sistema 09 permanece proprietário dos dados patrimoniais.

O Sistema 11 deverá preservar acontecimentos como:

- Aquisição.
- Transferência.
- Desapropriação.
- Alteração de direitos.
- Encerramento de contratos.
- Mudança de titularidade.

A memória deve permitir reconstruir a sequência de relações patrimoniais sem assumir que a propriedade atual explica automaticamente a propriedade passada.

### 11.4 Instituições e unidades administrativas

Mudanças de nome, competência, estrutura, limites ou condição administrativa não devem apagar a identidade histórica.

Quando uma unidade administrativa for incorporada, dividida ou reorganizada, o histórico deverá preservar a relação entre a entidade anterior e suas sucessoras.

### 11.5 Entidades encerradas

Uma entidade que deixou de existir continua podendo ser referenciada historicamente.

A inexistência operacional não significa inexistência histórica.

---

## 12. Memória em diferentes escalas

O Sistema 11 deve funcionar em conjunto com o Sistema 13.

A memória histórica não pode exigir detalhamento individual em todo o território.

### 12.1 Escalas de registro

**Escala individual**

Registros relacionados a entidades identificadas, como construções, unidades, instituições, agentes ou propriedades, quando sua identidade persistente existir.

**Escala local**

Registros de lotes, quadras, bairros, zonas ou áreas específicas.

**Escala municipal**

Registros de políticas, indicadores, decisões, obras e transformações de municípios.

**Escala regional**

Registros de acontecimentos que afetam múltiplos municípios, redes e territórios.

**Escala suprarregional**

Registros de acontecimentos de alcance mais amplo, quando o mundo simulado exigir esse nível.

### 12.2 Agregação histórica

Quando os dados de origem forem agregados, o registro histórico deverá preservar essa característica.

Exemplo:

O sistema pode registrar que determinado bairro apresentou crescimento populacional de 18% em um período.

Isso não autoriza a criação retroativa de indivíduos identificados para explicar esse crescimento.

### 12.3 Promoção de escala

Quando uma região passar de representação agregada para detalhada:

- Os registros agregados anteriores continuam válidos.
- Novas entidades identificadas podem começar a gerar registros detalhados.
- O histórico anterior não deve ser preenchido artificialmente.
- As novas informações devem manter vínculo com os agregados de origem, quando possível.
- Os totais históricos devem continuar coerentes.
- A individualização é registrada como **proveniência** da entidade ("individualizada a partir da distribuição da célula em T"), nunca como acontecimento passado. Uma entidade individualizada não recebe registros históricos anteriores ao instante da individualização.
- A mudança de resolução, em si, é evento técnico do Sistema 13 e não gera registro histórico da cidade ([Sistema 12, §13.12](12-eventos-e-integracao-entre-sistemas.md)).

### 12.4 Relegação de escala

Quando uma região voltar a uma representação mais agregada:

- A memória individual já produzida não deve ser apagada automaticamente.
- Os registros podem continuar preservados mesmo que a simulação deixe de manter os agentes em detalhe.
- Novas informações devem ser consolidadas conforme os contratos de agregação.
- A consolidação não deve restaurar valores antigos nem apagar transformações posteriores.
- Entidades adormecidas ou encerradas continuam referenciáveis pelos registros que as mencionam.
- Quando a continuidade de uma entidade não puder ser determinada após um período agregado, a memória não afirma que ela permaneceu nem que saiu ([Sistema 13](13-simulacao-multiescala.md), §6.6).

### 12.5 Resolução diferente entre municípios

Municípios distintos podem operar com níveis diferentes de detalhamento.

A memória deve permitir consultas regionais sem exigir que todos os municípios possuam a mesma resolução.

Uma consulta regional poderá combinar:

- Registros individuais de um município.
- Indicadores agregados de outro.
- Marcos institucionais de um terceiro.

A interface deve indicar a granularidade e as limitações dos dados apresentados.

### 12.6 Regra fundamental

**A escala da câmera não determina a granularidade histórica.**

A resolução histórica depende dos dados disponíveis, dos contratos dos sistemas e das regras do Sistema 13.

---

## 13. Conhecimento histórico, evidências e acesso

A memória do mundo e o conhecimento disponível ao jogador não são necessariamente iguais.

### 13.1 Existência histórica

Representa o que efetivamente ocorreu no mundo simulado, conforme os dados produzidos pelos sistemas responsáveis.

### 13.2 Evidência disponível

Representa as fontes que sustentam determinado acontecimento.

Nem todo acontecimento possui documentação completa.

### 13.3 Conhecimento institucional

Representa aquilo que uma instituição ou autoridade conhece formalmente, de acordo com seus registros e competências.

### 13.4 Conhecimento público

Representa informações disponíveis ao público, considerando regras regionais, transparência e eventuais restrições.

### 13.5 Conhecimento do jogador

Representa aquilo que a interface permite ao jogador consultar.

Não é obrigatório que o jogador conheça todos os acontecimentos imediatamente.

### 13.6 Limites

O Sistema 11 não deve criar uma simulação completa de sigilo, inteligência, imprensa ou investigação criminal.

Essas funcionalidades podem depender de outros sistemas e de expansões futuras.

Entretanto, a arquitetura deve evitar assumir que todos os registros históricos são automaticamente públicos.

### 13.7 Transparência e investigação

O jogador deverá ter meios de investigar acontecimentos relevantes, identificando:

- O que ocorreu.
- Onde ocorreu.
- Quando ocorreu.
- Quem participou.
- Qual autoridade estava envolvida.
- Quais decisões foram tomadas.
- Quais evidências existem.
- Quais consequências foram observadas.
- Quais informações permanecem desconhecidas.

---

## 14. Organização da memória e consulta

O Sistema 11 deverá oferecer uma estrutura de consulta histórica que funcione em diferentes escalas.

### 14.1 Linha do tempo global

Apresenta os acontecimentos mais importantes do mundo simulado.

Pode incluir:

- Fundação de cidades.
- Mudanças regionais.
- Crises.
- Desastres.
- Transformações econômicas.
- Mudanças institucionais.
- Grandes obras.

### 14.2 Linha do tempo municipal

Apresenta a evolução de um município.

Deve permitir filtrar:

- Administração e política.
- Construção e urbanismo.
- Infraestrutura.
- Economia.
- População.
- Meio ambiente.
- Desastres.
- Patrimônio.
- Serviços públicos.

### 14.3 História de bairros e territórios

Permite consultar a trajetória de áreas específicas.

Exemplos:

- Formação do bairro.
- Evolução da ocupação.
- Mudanças de uso.
- Obras.
- Crescimento populacional.
- Transformações imobiliárias.
- Alterações ambientais.
- Marcos históricos.

### 14.4 Histórico de entidades

Quando a entidade possuir identidade persistente, o jogador poderá consultar seu histórico.

Exemplos:

- Uma construção.
- Um lote.
- Uma instituição.
- Uma unidade administrativa.
- Uma infraestrutura.
- Uma propriedade identificada.

### 14.5 Busca histórica

A consulta deve permitir combinar critérios:

- Período.
- Território.
- Categoria.
- Relevância.
- Sistema de origem.
- Entidade relacionada.
- Autoridade.
- Tipo de acontecimento.
- Situação do registro.
- Existência de evidências.

### 14.6 Relações entre registros

O jogador deve poder navegar entre acontecimentos relacionados.

Exemplo:

Uma avenida foi construída → mudou a acessibilidade → alterou o fluxo comercial → pressionou bairros adjacentes → provocou mudanças de uso do solo → gerou novas decisões de planejamento.

A interface não deve afirmar que toda a cadeia é causalmente comprovada. Deve indicar a natureza das relações.

---

## 15. Visualização histórica e representação territorial

A memória precisa estar conectada ao espaço.

### 15.1 Linha do tempo associada ao mapa

O jogador poderá selecionar um período e visualizar transformações territoriais relevantes.

Exemplos:

- Expansão urbana.
- Implantação de infraestrutura.
- Demolições.
- Mudanças de zoneamento.
- Áreas atingidas por desastres.
- Transformações ambientais.
- Reorganização de bairros.

### 15.2 Comparação temporal

Quando existirem dados suficientes, o sistema poderá permitir comparar:

- Território em dois períodos.
- Indicadores de crescimento.
- Estoque de construções.
- Densidade.
- Uso do solo.
- Infraestrutura.
- Atividade econômica.
- Condições ambientais.

### 15.3 Mapas históricos

A visualização histórica não deve exigir que o mundo inteiro seja reconstruído em 3D para cada período passado.

Podem existir diferentes formas de representação:

- Indicadores históricos.
- Camadas territoriais.
- Geometrias históricas.
- Imagens ou representações estilizadas.
- Snapshots específicos.
- Visualização de mudanças entre períodos.

### 15.4 Reconstrução visual do passado

A possibilidade de reconstruir visualmente uma cidade em determinado período é desejável, mas depende da disponibilidade de dados históricos suficientes.

O sistema não deve prometer uma reconstrução exata quando só possui indicadores agregados ou registros parciais.

### 15.5 Limite de responsabilidade

O Sistema 11 fornece dados e referências históricas.

Renderização, câmera, geometria e apresentação visual continuam sob responsabilidade dos componentes correspondentes.

---

## 16. Snapshots, histórico e reconstrução do estado passado

É fundamental distinguir memória histórica de snapshots de estado.

### 16.1 Registro histórico

Preserva acontecimentos, relações, evidências e informações relevantes.

### 16.2 Snapshot de estado

Preserva uma representação do estado do mundo em determinado instante.

### 16.3 Histórico de execução

Representa informações técnicas necessárias à continuidade da simulação.

### 16.4 Histórico de comandos

Registra operações executadas pelo jogador e pelo sistema, quando aplicável.

### 16.5 Diferença de finalidade

| Estrutura | Finalidade |
|---|---|
| Memória histórica | Entender o passado e suas relações. |
| Snapshot | Recuperar ou consultar determinado estado. |
| Histórico de execução | Continuar a simulação corretamente. |
| CommandHistory | Suportar histórico de comandos e Undo/Redo conforme as regras do editor. |
| Registro de decisão | Preservar decisões e seus desfechos no domínio responsável. |

Essas estruturas não devem ser confundidas ou unificadas indiscriminadamente.

### 16.6 Reconstrução do passado

O Sistema 11 pode disponibilizar informações necessárias para reconstruções históricas.

Entretanto, reconstruir exatamente o estado passado de todo o mundo pode exigir snapshots, versões de regras, dados de domínio e informações de persistência que não pertencem ao Sistema 11.

A possibilidade de replay histórico completo permanece como investigação.

---

## 17. Relação com outros sistemas

O Sistema 11 é transversal na consulta e preservação histórica, mas não substitui a responsabilidade dos sistemas de domínio.

| Sistema ou domínio | Responsabilidade de origem | Relação com o Sistema 11 |
|---|---|---|
| Core / SimulationClock | Tempo lógico da simulação | Referência temporal histórica. |
| Sistema 01 — Construção | Identidade e ciclo de vida das construções | Histórico de implantação, transformação e demolição. |
| Sistema 02 — Território e lotes | Estrutura territorial e parcelamento | História das divisões, reorganizações e limites. |
| Sistema 03 — Lot Layout | Implantação e organização no lote | Referências às transformações espaciais relevantes. |
| Sistema 04 — Mobilidade | Redes e operação da mobilidade | Histórico de infraestrutura, serviços e transformações relevantes. |
| Sistema 05 — Obras e licenciamento | Processos e autorizações | Histórico de decisões, licenças, obras e desfechos. |
| Sistema 06 — Infraestrutura e serviços | Capacidade e operação dos serviços | Histórico de implantação, interrupções e expansão. |
| Sistema 07 — Impacto urbano | Avaliações e efeitos territoriais | Preservação de avaliações utilizadas em decisões e seus contextos. |
| Sistema 08 — Patrimônio | Proteção e preservação patrimonial | Histórico de proteção, alterações e conflitos patrimoniais. |
| Sistema 09 — Propriedade e agentes | Titularidade, direitos e relações patrimoniais | Histórico de transações e alterações relevantes. |
| Sistema 10 — Riscos e desastres | Risco, desastre, resposta e recuperação | Histórico de ocorrências, danos e recuperação. |
| Sistema 12 — Eventos e integração | Contratos e comunicação de eventos | Fonte de eventos integráveis à memória histórica. |
| Sistema 13 — Multiescala | Resolução e representação da simulação | Define granularidade, agregação e continuidade histórica. |
| Governança transversal | Competências e decisões institucionais | Histórico de decisões e transformações governamentais. |
| Economia e demografia | Indicadores e processos econômicos e populacionais | Séries históricas e consolidações compatíveis com os dados disponíveis. |
| Ocupação urbana transversal | Ocupação física e efetiva | Histórico de mudanças relevantes, sem assumir sua propriedade. |

### 17.1 Regra de propriedade dos dados

O Sistema 11 não deve assumir propriedade sobre dados de outros domínios apenas porque precisa preservá-los historicamente.

A matriz de propriedade de dados deve identificar:

- Quem produz o dado.
- Quem mantém a versão vigente.
- Quem publica eventos.
- Quem pode consultar.
- Quem preserva o registro histórico.
- Quem pode corrigir a origem.
- Como a correção chega à memória.

A responsabilidade transversal de ocupação urbana deverá permanecer explícita e não ser atribuída automaticamente ao Sistema 11.

### 17.2 Avaliações e decisões

Uma avaliação histórica do Sistema 07 deve preservar a versão e o contexto utilizados na decisão correspondente.

Uma avaliação recalculada posteriormente não deve substituir silenciosamente a avaliação original.

### 17.3 Patrimônio

Quando uma construção protegida for alterada, transferida ou demolida, a memória deverá preservar o contexto da proteção e das decisões, sem assumir a responsabilidade pelo modelo patrimonial do Sistema 08.

---

## 18. Persistência e desempenho

A memória histórica precisa crescer ao longo de anos de simulação sem comprometer a execução do jogo.

### 18.1 Persistência

Registros históricos confirmados devem ser persistidos de maneira compatível com o sistema de saves.

A persistência deve preservar:

- Identidade dos registros.
- Referências de origem.
- Relações entre acontecimentos.
- Datas.
- Versões.
- Evidências.
- Correções.
- Relações territoriais.
- Classificação histórica.

### 18.2 Save e Load

Após salvar e carregar:

- Registros históricos não podem ser duplicados.
- Relações entre registros devem continuar válidas.
- A cronologia deve permanecer coerente.
- Correções e versões devem ser preservadas.
- Referências a entidades encerradas devem continuar consultáveis.
- A agenda de integração não pode reaplicar acontecimentos já consolidados.

### 18.3 Crescimento de dados

A memória pode acumular muitos registros.

O sistema deverá avaliar:

- Índices por data e território.
- Índices por entidade.
- Consultas por categoria e relevância.
- Agrupamento de registros.
- Consolidação de séries temporais.
- Paginação.
- Carregamento sob demanda.
- Cache de consultas históricas.
- Estratégias de compactação.

### 18.4 Retenção e compactação

Compactar dados não significa apagar a história.

Uma série de atualizações intermediárias pode ser consolidada em um resultado histórico, desde que:

- A informação relevante seja preservada.
- A consolidação mantenha sua origem.
- A regra de agregação seja conhecida.
- Não sejam alterados acontecimentos confirmados.
- A precisão perdida seja explicitamente reconhecida.

A política de retenção definitiva ainda precisa ser estabelecida.

### 18.5 Consultas históricas não devem bloquear a simulação

A consulta de grandes períodos históricos não pode interromper desnecessariamente o processamento do mundo.

A arquitetura deverá permitir separar leitura histórica, apresentação e execução da simulação.

### 18.6 Determinismo

A geração automática de registros derivados deve respeitar os contratos determinísticos do Core.

O mesmo conjunto de fatos, versões, regras e condições deve produzir registros equivalentes, independentemente de velocidade de jogo ou taxa de quadros.

---

## 19. Narrativas históricas e apresentação ao jogador

A memória deve ser capaz de transformar registros estruturados em experiências compreensíveis.

### 19.1 Tipos de apresentação

- Linha do tempo.
- Relatório histórico.
- Perfil histórico de bairro.
- Histórico de construção.
- Histórico institucional.
- Resumo de mandato.
- Relatório de desastre e recuperação.
- Comparação entre períodos.
- Marcos da cidade.
- Retrospectiva de acontecimentos relevantes.

### 19.2 Narrativas geradas por regras

O jogo poderá produzir textos a partir de padrões e fatos registrados.

Exemplo:

"Durante o período, o bairro apresentou expansão residencial, aumento da atividade comercial e crescimento da demanda por transporte."

A afirmação deve ser sustentada por indicadores e registros disponíveis.

### 19.3 Narrativas interpretativas

Em etapas futuras, poderá existir interpretação mais avançada das relações históricas.

Essas interpretações devem:

- Referenciar fatos de origem.
- Diferenciar certeza e hipótese.
- Não inventar acontecimentos.
- Não atribuir intenção sem evidência.
- Não apresentar uma interpretação como verdade oficial quando houver divergência.
- Permitir consulta às fontes que sustentam o texto.

### 19.4 Múltiplas perspectivas

Um mesmo acontecimento pode ser interpretado de formas diferentes por agentes, instituições ou grupos.

Exemplo:

Uma grande avenida pode ser lembrada como:

- Modernização da infraestrutura.
- Melhoria de acessibilidade.
- Perda de áreas residenciais.
- Aumento de ruído.
- Transformação comercial.
- Intervenção controversa.

A memória deve permitir coexistência de perspectivas sem alterar os fatos básicos.

A simulação completa de opinião pública e memória coletiva é uma evolução futura, não um requisito para a primeira implementação.

### 19.5 Relatórios de governo

Uma retrospectiva de administração poderá reunir:

- Obras concluídas.
- Decisões relevantes.
- Indicadores econômicos.
- Transformações territoriais.
- Crises enfrentadas.
- Desastres e recuperação.
- Políticas implementadas.
- Consequências observadas.

O relatório deve distinguir resultados efetivos, estimativas e atribuições políticas.

Não deve atribuir automaticamente todo resultado positivo ou negativo ao governante em exercício.

---

## 20. Integridade histórica e invariantes

Os seguintes princípios devem orientar a revisão e os futuros critérios de aceite.

1. Um registro histórico confirmado possui identidade persistente.
2. Registros históricos não desaparecem silenciosamente.
3. Correções preservam a rastreabilidade da informação anterior.
4. A data do acontecimento é distinta da data de processamento.
5. O Sistema 11 não altera o estado operacional dos sistemas de origem.
6. O Sistema 11 não reexecuta acontecimentos passados.
7. Um evento repetido não deve gerar duplicação histórica indevida.
8. A memória preserva referências a entidades encerradas.
9. Uma entidade reconstruída não deve herdar automaticamente a identidade histórica de outra.
10. Mudanças territoriais não apagam a localização histórica original.
11. A memória agregada não cria entidades individuais fictícias.
12. A mudança de escala não apaga registros históricos anteriores.
13. A granularidade histórica deve refletir a granularidade real dos dados.
14. Correlações não devem ser apresentadas automaticamente como causalidade.
15. Previsões não devem ser confundidas com consequências observadas.
16. Avaliações históricas não devem ser sobrescritas por avaliações recalculadas.
17. A memória não deve depender da câmera ou da taxa de quadros.
18. A consulta histórica não deve modificar a simulação.
19. A ausência de notificação não significa ausência de registro.
20. A existência de um registro não significa que ele seja público.
21. A memória deve preservar versões e proveniência dos dados.
22. A persistência deve manter coerência após Save/Load.
23. A compactação não pode eliminar informações historicamente relevantes.
24. O Sistema 11 não pode se tornar proprietário dos dados de todos os sistemas.
25. O sistema não deve apresentar como fato uma informação cuja origem ou confiabilidade seja insuficiente.
26. O histórico deve distinguir acontecimentos instantâneos de processos com duração.
27. Um registro pode estar relacionado a múltiplas entidades e territórios.
28. A história de uma unidade administrativa deve continuar consultável após sua reorganização ou extinção.
29. A história de uma construção deve continuar consultável após sua demolição.
30. A memória histórica deve ser compatível com simulação em diferentes escalas.

---

## 21. Evolução por fases

A evolução do Sistema 11 deve acompanhar a disponibilidade de dados e os objetivos de cada fase.

> **Capacidades preliminares, não implementação integral.** O catálogo mantém o Sistema 11 na Fase 5. Os itens das Fases 2, 3 e 3.5 abaixo são capacidades preliminares propostas (identificadores, referências de origem, registros mínimos e indicadores agregados), sujeitas a aprovação. Não constituem compromisso de implementação nem antecipam a memória detalhada.

### Fase 1 — Fundação arquitetural

- Preservar as fronteiras entre histórico, eventos e estado operacional.
- Não exigir implementação do Sistema 11 para concluir o editor.
- Proteger a compatibilidade com os sistemas e decisões existentes.
- Não alterar o escopo do Editor de precisão.

### Fase 2 — Construção e mundo visual

Possíveis registros futuros:

- Construção concluída.
- Edificação demolida.
- Transformação física relevante.
- Implantação de infraestrutura.
- Alterações espaciais importantes.

A implementação histórica não deve bloquear a construção física básica.

### Fase 3 — Primeira simulação

Escopo inicial recomendado:

- Fundação e evolução da cidade.
- Marcos de construção e infraestrutura.
- Registros administrativos relevantes.
- Acontecimentos importantes.
- Indicadores agregados por período.
- Linha do tempo municipal básica.
- Referências de origem.
- Persistência e consultas.
- Relações simples entre acontecimentos.
- Compatibilidade com dados agregados.

O objetivo é permitir que a cidade tenha uma história consultável desde seus primeiros períodos simulados.

### Fase 3.5 — Globo e contexto territorial real

Investigar:

- Memória de localização geográfica.
- Histórico de seleção territorial.
- Relação entre geografia real e transformações simuladas.
- Referências a municípios e regiões.
- Continuidade de identificadores geográficos.

A história simulada não deve ser confundida com a história real da cidade selecionada.

### Fase 4 — Estacionamento e estruturas específicas

Registrar transformações relevantes relacionadas à implantação, ampliação e alteração de estruturas de estacionamento quando houver eventos históricos pertinentes.

### Fase 5 — Memória detalhada e agentes

Evoluções possíveis:

- Histórico individual de entidades identificadas.
- Histórico de famílias e domicílios.
- Relações patrimoniais detalhadas.
- Trajetórias de agentes.
- Relações sociais.
- Histórico de empresas e instituições.
- Memória de grupos e comunidades.

A disponibilidade dependerá dos sistemas de origem e do modelo de simulação detalhado.

### Pós-Early Access

Investigações possíveis:

- Narrativas históricas avançadas.
- Múltiplas perspectivas.
- Memória coletiva.
- Reconstrução visual de períodos anteriores.
- Arquivos históricos e documentos.
- Relações causais complexas.
- Patrimônio cultural avançado.
- História regional e intermunicipal aprofundada.
- Ferramentas de comparação e pesquisa histórica.

Essas evoluções não devem ser tratadas automaticamente como DLC. A classificação comercial depende do modelo de produto.

---

## 22. Critérios preliminares de aceitação

Os critérios abaixo são diretrizes para testes futuros. Não autorizam implementação antecipada.

### CA-01 — Registro persistente

Um acontecimento histórico confirmado mantém sua identidade após Save/Load.

### CA-02 — Ausência de duplicação

A reentrega do mesmo evento de origem não cria registros históricos duplicados.

### CA-03 — Proveniência

Um registro permite identificar o sistema e a referência que originaram a informação.

### CA-04 — Correção rastreável

Uma informação corrigida preserva a versão anterior e a relação com a correção.

### CA-05 — Construção demolida

A demolição de uma construção não elimina sua história.

### CA-06 — Reconstrução

Uma nova construção no mesmo local não herda indevidamente a identidade histórica da construção demolida.

### CA-07 — Mudança territorial

Uma reorganização de limites não apaga o contexto territorial de acontecimentos anteriores.

### CA-08 — Histórico agregado

Um indicador populacional agregado pode ser preservado sem criação retroativa de indivíduos.

### CA-09 — Promoção de escala

A introdução de agentes identificados não modifica indevidamente os totais históricos anteriores.

### CA-10 — Relegação de escala

A redução do nível de detalhe não apaga os registros individuais já confirmados.

### CA-11 — Consulta temporal

O jogador consegue consultar acontecimentos de um período sem alterar o estado atual do mundo.

### CA-12 — Causalidade

Uma associação entre acontecimentos não é apresentada como causalidade comprovada sem sustentação.

### CA-13 — Decisões administrativas

Uma decisão revogada ou anulada continua historicamente consultável, com seu desfecho registrado.

### CA-14 — Avaliação histórica

Uma avaliação utilizada em uma decisão permanece identificável mesmo quando uma nova avaliação é produzida.

### CA-15 — Múltiplas entidades

Um acontecimento pode referenciar várias entidades e territórios sem exigir uma relação exclusiva.

### CA-16 — Disponibilidade de conhecimento

Um registro histórico pode existir sem ser automaticamente apresentado como informação pública.

### CA-17 — Persistência das relações

As relações entre registros históricos continuam válidas após Save/Load.

### CA-18 — Consulta multiescala

Uma consulta regional consegue apresentar registros de granularidades diferentes, indicando suas limitações.

### CA-19 — Compactação

A consolidação de registros preserva as informações históricas relevantes e sua proveniência.

### CA-20 — Independência temporal

A produção de registros equivalentes não depende da taxa de quadros ou da velocidade visual de execução.

---

## 23. Questões arquiteturais em aberto

As questões abaixo devem ser investigadas durante a revisão do documento e a consolidação dos sistemas.

### 23.1 Modelo de registros

1. Quais categorias de registros históricos devem existir no modelo inicial?
2. Um acontecimento pode gerar múltiplos registros históricos independentes?
3. Como distinguir registro provisório, confirmado, retificado, contestado e invalidado?
4. Qual é o modelo definitivo de identidade dos registros?
5. Como versionar os contratos históricos?
6. Quais dados devem ser armazenados diretamente e quais devem permanecer como referências?

### 23.2 Relevância e retenção

7. Quais acontecimentos devem obrigatoriamente gerar registros permanentes?
8. Quais critérios determinam a relevância histórica?
9. Como evitar crescimento excessivo da memória?
10. Quais registros podem ser consolidados?
11. Como preservar precisão e proveniência durante a compactação?
12. Haverá políticas de retenção diferentes por categoria?

### 23.3 Temporalidade

13. Qual será o modelo definitivo de tempo válido, ocorrência e registro?
14. Como tratar acontecimentos recebidos fora de ordem?
15. Como representar processos que atravessam períodos e mandatos?
16. Como relacionar datas internas da simulação e calendários regionais?
17. Como tratar correções retroativas?

### 23.4 Relações e causalidade

18. Qual será o vocabulário definitivo de relações históricas?
19. Como representar múltiplas causas?
20. Como distinguir causalidade, contribuição e associação?
21. Como registrar consequências tardias?
22. Como evitar atribuições políticas ou causais indevidas?

### 23.5 Identidade e território

23. Como representar a genealogia histórica de lotes divididos ou unidos?
24. Como relacionar entidades sucessoras de unidades administrativas?
25. Como preservar a história de construções reconstruídas?
26. Como tratar mudanças de identificadores externos e referências regionais?
27. Como relacionar entidades históricas com representações agregadas?

### 23.6 Multiescala

28. Quais categorias históricas precisam existir em todas as escalas?
29. Quais registros devem ser agregados por período?
30. Como lidar com diferenças de granularidade entre municípios?
31. Como preservar o histórico individual quando a simulação voltar a ser agregada?
32. Como relacionar séries históricas com indicadores de origem diferentes?
33. Como garantir que a promoção de escala não invente acontecimentos passados?

### 23.7 Conhecimento e evidências

34. O que diferencia conhecimento institucional, público e do jogador?
35. Quais categorias de registros podem possuir acesso restrito?
36. Como representar evidências incompletas ou contraditórias?
37. Como permitir diferentes interpretações de um acontecimento?
38. Como indicar confiabilidade e origem das informações?
39. Como tratar documentos e arquivos históricos?

### 23.8 Interface e experiência

40. Quais consultas precisam existir na primeira versão?
41. A linha do tempo será global, municipal e territorial desde a Fase 3?
42. Como apresentar acontecimentos simultâneos?
43. Como representar processos históricos de longa duração?
44. Como conectar o mapa à linha do tempo?
45. Quais comparações temporais são viáveis na primeira implementação?
46. Como diferenciar marcos históricos de acontecimentos rotineiros?

### 23.9 Persistência e desempenho

47. Quais estruturas exigem índices específicos?
48. Como particionar grandes históricos territoriais?
49. Como garantir consistência entre registros históricos e eventos de origem?
50. Como tratar migração de saves e versões antigas?
51. Quais dados históricos devem ser incluídos nos snapshots?
52. Qual será a estratégia de compactação sem perda de informação relevante?

---

## 24. Diretrizes para a matriz de propriedade de dados

A matriz transversal deverá explicitar a responsabilidade sobre:

- Produção de acontecimentos.
- Emissão de eventos.
- Identidade das fontes.
- Preservação histórica.
- Evidências.
- Correções.
- Séries temporais.
- Consultas e projeções.
- Conhecimento e visibilidade.

**Diretriz:** o Sistema 11 é proprietário da organização e persistência dos registros históricos que lhe competem, mas não se torna proprietário do conteúdo operacional de outros sistemas.

A matriz deverá distinguir, pelo menos:

| Informação | Responsável primário | Papel do Sistema 11 |
|---|---|---|
| Estado atual da construção | Sistema 01 | Preservar transformações relevantes. |
| Estado atual do lote | Sistema 02 | Preservar mudanças territoriais relevantes. |
| Situação atual do licenciamento | Sistema 05 | Preservar decisões e desfechos. |
| Avaliação atual de impacto | Sistema 07 | Preservar a versão usada em decisões. |
| Proteção patrimonial atual | Sistema 08 | Preservar alterações e decisões históricas. |
| Titularidade atual | Sistema 09 | Preservar transações e mudanças relevantes. |
| Estado atual de risco e recuperação | Sistema 10 | Preservar ocorrências e recuperação. |
| Contrato de eventos | Sistema 12 | Consumir eventos compatíveis com a memória. |
| Resolução e granularidade | Sistema 13 | Preservar o nível de detalhe disponível. |
| Relógio e calendário lógico | Core | Referenciar o tempo da ocorrência. |
| Estado efetivo de ocupação | Domínio transversal de Ocupação | Preservar mudanças relevantes a partir de fonte autorizada. |

A tabela é uma diretriz inicial. Não substitui a revisão formal da matriz completa.

---

## 25. Diretriz final

O Sistema 11 deve permitir que o Urbanworks tenha uma história coerente e persistente.

O jogador deverá conseguir olhar para uma cidade e compreender:

- Como ela começou.
- Como seus bairros se formaram.
- Quais decisões transformaram seu território.
- Como sua infraestrutura evoluiu.
- Quais crises enfrentou.
- Como se recuperou.
- Quais instituições a governaram.
- Como sua economia e população mudaram.
- Quais construções desapareceram.
- Quais transformações deixaram consequências duradouras.

A memória histórica deve sobreviver às mudanças do mundo, às trocas de governo, às demolições, às reorganizações territoriais e às alterações de escala da simulação.

**O Sistema 11 não deve contar uma história inventada sobre a cidade. Deve organizar e tornar compreensível a história que a própria simulação produziu.**
