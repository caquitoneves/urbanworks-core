# URBANWORKS — SISTEMA 12: EVENTOS E INTEGRAÇÃO ENTRE SISTEMAS

> **Base Unity.** Este documento define o domínio e mantém seu status de aprovação. Consulte o [plano operacional](../plano-operacional-de-desenvolvimento.md) para verificar o que existe em código. Nomes de tipos e operações aqui descrevem o modelo pretendido.

**Status:** Proposta arquitetural e diretriz de produto — sujeita a revisão.  
**Escopo:** Comunicação entre sistemas, eventos de domínio, integração transversal, coordenação de processos, contratos de mensagens, dependências e consistência entre subsistemas.  
**Dependências principais:** Core, SimulationClock, Sistemas 01–11 e Sistema 13.  
**Princípio central:** Os sistemas devem permanecer responsáveis pelos próprios domínios, mas precisam cooperar por meio de contratos explícitos, rastreáveis, temporalmente coerentes e compatíveis com a evolução da simulação.

**Caminho:** `docs/sistemas/12-eventos-e-integracao-entre-sistemas.md`  
**Fase no catálogo:** 5+. A seção 21 propõe capacidades preliminares anteriores, sem alterar o catálogo nem autorizar a implementação integral.

---

## 1. Identidade e propósito

O Sistema 12 define como os diferentes sistemas do Urbanworks se comunicam e cooperam.

O Urbanworks possui domínios independentes que precisam interagir continuamente.

Exemplos:

- Uma construção concluída pode alterar a demanda por infraestrutura.
- Uma mudança de zoneamento pode afetar permissões de construção.
- Uma nova avenida pode alterar acessibilidade e fluxos de mobilidade.
- Um desastre pode interromper serviços, danificar construções e provocar deslocamentos.
- Uma desapropriação pode permitir uma obra pública.
- Uma decisão administrativa pode iniciar processos em vários sistemas.
- Uma alteração territorial pode exigir atualização de referências espaciais.
- Um crescimento populacional pode modificar demanda por serviços e infraestrutura.

Essas interações não devem depender de chamadas diretas indiscriminadas entre todos os sistemas.

O Sistema 12 estabelece os mecanismos pelos quais os sistemas comunicam acontecimentos, solicitam operações, recebem resultados e mantêm coerência entre seus modelos.

### 1.1 Objetivos

- Reduzir acoplamento entre sistemas.
- Padronizar contratos de comunicação.
- Preservar a propriedade dos dados.
- Permitir processamento temporal e assíncrono.
- Garantir rastreabilidade.
- Evitar duplicação de processamento.
- Permitir recuperação após falhas.
- Suportar múltiplos municípios e regiões.
- Permitir evolução independente dos sistemas.
- Integrar eventos históricos ao Sistema 11.
- Coordenar operações que atravessam múltiplos domínios.
- Respeitar diferentes níveis de resolução da simulação.

### 1.2 O que o sistema não pretende fazer

O Sistema 12 não deve:

- Tornar-se proprietário de todos os eventos de domínio.
- Substituir a lógica de negócio dos sistemas.
- Executar diretamente as regras de todos os domínios.
- Transformar qualquer alteração interna em evento público.
- Exigir que todos os sistemas sejam implementados simultaneamente.
- Substituir o SimulationClock.
- Substituir o SimulationScheduler.
- Substituir mecanismos de persistência.
- Tornar todas as operações assíncronas.
- Criar uma arquitetura distribuída de microsserviços sem necessidade.
- Confundir eventos com comandos.
- Confundir integração com centralização de responsabilidades.

---

## 2. Conceitos fundamentais

### 2.1 Evento

Representa algo que aconteceu ou foi confirmado dentro de determinado domínio.

Exemplos:

- `BuildingConstructionCompleted`
- `BuildingDemolished`
- `RoadOpened`
- `ZoneRegulationChanged`
- `InfrastructureServiceInterrupted`
- `DisasterDeclared`
- `PropertyOwnershipTransferred`

Um evento comunica um fato. Não representa uma ordem para que outro sistema execute determinada ação.

### 2.2 Comando

Representa uma solicitação para executar uma operação.

Exemplos:

- Solicitar demolição.
- Iniciar processo de desapropriação.
- Solicitar avaliação de impacto.
- Iniciar recuperação de infraestrutura.
- Reavaliar uma área de zoneamento.

Um comando pode ser aceito, rejeitado, adiado ou condicionado.

### 2.3 Consulta

Solicita informações a um sistema responsável por determinado conjunto de dados.

Exemplos:

- Consultar situação atual de um lote.
- Consultar capacidade de uma rede.
- Consultar titularidade de uma propriedade.
- Consultar avaliação vigente de risco.

Uma consulta não deve modificar o estado do domínio.

### 2.4 Resultado

Representa o resultado de um comando, processo ou avaliação.

Exemplos:

- Demolição autorizada.
- Avaliação concluída.
- Desapropriação recusada.
- Serviço restabelecido.
- Obra concluída.

### 2.5 Integração

É a cooperação entre dois ou mais domínios por meio de contratos definidos.

Pode ocorrer por:

- Eventos.
- Comandos.
- Consultas.
- Respostas.
- Processos coordenados.
- Referências compartilhadas.
- Interfaces explícitas.

### 2.6 Consumidor

Sistema que recebe e utiliza determinada informação ou evento.

### 2.7 Produtor

Sistema responsável por emitir um evento ou disponibilizar determinado contrato.

### 2.8 Orquestração

Coordenação explícita de um processo que envolve várias etapas e domínios.

### 2.9 Coreografia

Cooperação em que os sistemas reagem a eventos sem depender de um coordenador central para cada etapa.

O Urbanworks poderá utilizar ambos os padrões, conforme a natureza da operação.

---

## 3. Princípios arquiteturais

### Princípio 1 — O produtor é responsável pela verdade do domínio

O sistema que produz um evento é responsável pela validade do fato comunicado.

Um consumidor não pode modificar retroativamente a verdade do domínio de origem.

### Princípio 2 — Eventos representam fatos

Um evento não deve ser usado como comando disfarçado.

`BuildingDemolished` significa que uma demolição ocorreu.

`RequestBuildingDemolition` significa que alguém solicitou uma demolição.

São conceitos diferentes.

### Princípio 3 — Comunicação não transfere propriedade de dados

Um sistema pode consumir informações de outro sem se tornar proprietário delas.

### Princípio 4 — Integrações precisam ser explícitas

Dependências importantes não devem surgir de referências ocultas, chamadas arbitrárias ou efeitos colaterais.

### Princípio 5 — Eventos devem ser rastreáveis

Deve ser possível identificar sua origem, versão, contexto e processamento.

### Princípio 6 — A simulação deve permanecer determinística

A velocidade de jogo, o FPS ou a ordem acidental de execução não podem alterar os resultados lógicos da simulação.

### Princípio 7 — Nem tudo precisa ser um evento

Consultas, comandos e operações síncronas continuam válidos quando forem a solução arquitetural mais adequada.

### Princípio 8 — Falhas precisam ser recuperáveis

A perda temporária de um consumidor não pode tornar o mundo incoerente ou exigir reconstrução manual de todos os sistemas.

### Princípio 9 — Eventos possuem contexto temporal e territorial

A comunicação deve preservar quando e onde o acontecimento ocorreu, considerando as escalas do mundo.

### Princípio 10 — Integração não significa dependência universal

Um sistema não precisa conhecer todos os demais para funcionar.

---

## 4. Classificação dos contratos de comunicação

O Sistema 12 deverá diferenciar os contratos de acordo com sua finalidade.

### 4.1 Eventos de domínio

Comunicam fatos confirmados.

Exemplos:

- Construção concluída.
- Serviço interrompido.
- Propriedade transferida.
- Área protegida.
- Desastre declarado.

### 4.2 Comandos de domínio

Solicitam operações.

Exemplos:

- Iniciar construção.
- Solicitar licenciamento.
- Executar desapropriação.
- Iniciar recuperação.
- Recalcular avaliação.

### 4.3 Consultas

Obtêm informações sem modificar o domínio consultado.

Exemplos:

- Situação de determinada propriedade.
- Capacidade disponível de infraestrutura.
- Regras regionais aplicáveis.
- Condições de uma área.

### 4.4 Eventos técnicos

Comunicam acontecimentos internos relevantes para a infraestrutura de execução.

Exemplos:

- Processamento concluído.
- Falha recuperável.
- Save concluído.
- Migração de dados finalizada.

Eventos técnicos não devem ser apresentados automaticamente como acontecimentos históricos da cidade.

### 4.5 Eventos de apresentação

Informações destinadas à interface, notificações, indicadores ou efeitos visuais.

Exemplos:

- Nova obra concluída.
- Alerta de serviço interrompido.
- Marco histórico alcançado.

A interface não deve precisar consumir diretamente todos os eventos internos dos domínios.

### 4.6 Eventos históricos

São acontecimentos selecionados para preservação pelo Sistema 11.

Um evento de domínio pode originar um registro histórico, mas não existe obrigação de que todos os eventos sejam arquivados.

---

## 5. Contrato de evento

Todo evento relevante deverá possuir uma estrutura conceitual comum.

```text
DomainEvent
  EventId
  EventType
  SchemaVersion

  SourceSystem
  SourceEntityReference
  SourceVersion

  WorldId
  RegionId
  AdministrativeUnitReferences[]
  TerritorialReferences[]

  OccurredAt
  ValidFrom
  ValidUntil
  RecordedAt
  PublishedAt

  CorrelationId
  CausationId
  ProcessId
  TransitionId      (somente eventos técnicos de transição do Sistema 13)

  Payload
  Metadata
```

A estrutura é ilustrativa e não representa uma decisão definitiva sobre implementação.

### 5.1 Identidade do evento

Cada evento deve possuir identificador persistente e único dentro do contexto definido pelo Core.

A identidade não deve depender da posição em uma fila ou da ordem de consumo.

### 5.2 Origem

Deve ser possível identificar:

- Sistema produtor.
- Entidade de origem.
- Versão da entidade.
- Contexto territorial.
- Versão do contrato.

### 5.3 Temporalidade

O evento deve distinguir:

- Quando o fato ocorreu.
- Quando passou a produzir efeitos.
- Quando foi registrado.
- Quando foi publicado.

Nem todos os campos precisam ser utilizados em todos os eventos, mas a semântica deve ser explícita.

#### 5.3.1 Contrato temporal comum (proposta)

Os Sistemas 11 e 12 usam a mesma semântica temporal. Todos os campos são instantes de **tempo lógico de jogo** fornecidos pelo `SimulationClock`, nunca tempo real. O calendário e o passo fixo continuam sendo decisão do Core e do produto.

| Campo | Significado | Quem preenche | Onde aparece |
|---|---|---|---|
| `OccurredAt` | Quando o fato ocorreu no mundo simulado | Domínio de origem | Evento e registro histórico |
| `ValidFrom` / `ValidUntil` | Intervalo em que o fato ou a condição produz efeitos no domínio | Domínio de origem | Evento e registro histórico, quando aplicável |
| `RecordedAt` | Quando o domínio de origem persistiu o fato no seu estado consolidado | Domínio de origem | Evento e registro histórico (copiado da origem) |
| `PublishedAt` | Quando o fato foi disponibilizado para integração | Mecanismo de integração | Evento |
| `ReceivedAt` | Quando um consumidor recebeu o evento | Cada consumidor | Estado do consumidor; registro histórico |
| `RegisteredAt` | Quando o Sistema 11 confirmou o registro histórico, após validar referências e classificar a relevância | Sistema 11 | Registro histórico |

Relações esperadas em fluxo normal: `OccurredAt ≤ RecordedAt ≤ PublishedAt`, e, para cada consumidor, `PublishedAt ≤ ReceivedAt`. A relação `ReceivedAt ≤ RegisteredAt` vale apenas no caminho de recebimento do próprio Sistema 11: compara o `ReceivedAt` do 11 com o seu `RegisteredAt`. O `RegisteredAt` não depende do recebimento por nenhum outro consumidor. `ValidFrom` pode ser anterior a `OccurredAt` (efeito retroativo previsto em regra) ou posterior (efeito futuro agendado). Correções retroativas preservam os valores originais e registram a retificação (seção 12.3).

`ReceivedAt` pertence ao consumidor: o mesmo evento tem um `ReceivedAt` por consumidor e não é campo do evento publicado.

**Condição de `RegisteredAt`.** O campo só se justifica se o Sistema 11 mantiver a distinção entre registro recebido e registro confirmado (Sistema 11, §23.1, questão 3). Se essa distinção não for adotada, `RegisteredAt` coincide com `ReceivedAt` e deve ser removido.

### 5.4 Correlação e causalidade

`CorrelationId` permite relacionar mensagens de um mesmo processo.

`CausationId` identifica o evento ou comando que originou determinado acontecimento.

`ProcessId` relaciona etapas de um processo mais amplo.

Esses campos não devem ser usados para afirmar causalidade quando existe apenas correlação operacional.

### 5.5 Payload

O conteúdo específico pertence ao domínio produtor.

O contrato compartilhado não deve se tornar um objeto genérico que contém todos os campos de todos os sistemas.

---

## 6. Versionamento e evolução de contratos

Os sistemas evoluirão em momentos diferentes.

Por isso, os contratos precisam permitir mudanças sem invalidar automaticamente saves e registros anteriores.

### 6.1 Versionamento explícito

Cada contrato deve possuir uma versão identificável.

### 6.2 Compatibilidade

Mudanças aditivas podem ser compatíveis quando não alteram a interpretação dos campos existentes.

Mudanças semânticas, remoções e alterações incompatíveis exigem tratamento explícito.

### 6.3 Migração

Quando um contrato antigo deixar de ser aceito:

- A migração deve ser documentada.
- A versão original deve continuar identificável.
- A transformação deve ser reproduzível.
- Saves antigos devem ter tratamento definido.
- Registros históricos não podem ser reinterpretados silenciosamente.

### 6.4 Pacotes regionais

Pacotes regionais podem adicionar eventos, campos e regras específicos.

Entretanto, não devem modificar silenciosamente a semântica dos contratos fundamentais.

### 6.5 Contratos opcionais

Um consumidor não deve falhar apenas porque um evento contém uma informação opcional que ele não utiliza.

A ausência de dados obrigatórios, porém, deve ser tratada como erro de contrato.

---

## 7. Publicação, entrega e consumo

O sistema deve definir como os eventos são disponibilizados e processados.

### 7.1 Publicação

O produtor publica um evento após confirmar o acontecimento correspondente.

Um evento de conclusão não deve ser emitido antes da conclusão efetiva.

### 7.2 Entrega

O mecanismo de integração deverá permitir que os consumidores recebam eventos de forma confiável.

A estratégia concreta pode variar conforme o tipo de evento e o estágio de desenvolvimento.

### 7.3 Consumo

O consumidor valida:

- Tipo de evento.
- Versão.
- Origem.
- Contexto.
- Referências.
- Requisitos de processamento.

### 7.4 Confirmação

O processamento deve possuir um resultado identificável.

O sistema precisa distinguir evento recebido, evento validado, evento processado e evento rejeitado.

### 7.5 Ordem de entrega

Não se deve assumir que todos os eventos do mundo serão processados em uma única ordem global.

A ordem relevante deve ser definida conforme o domínio, a entidade e o processo.

### 7.6 Eventos fora de ordem

Quando um consumidor receber um evento posterior antes de outro necessário:

- Deve verificar a versão e a sequência do domínio.
- Pode adiar o processamento.
- Pode solicitar dados atualizados ao produtor.
- Pode reconstruir uma projeção a partir de uma fonte confiável.
- Deve registrar a inconsistência quando não puder resolvê-la.

Não deve simplesmente aplicar qualquer evento recebido e presumir que o estado resultante é válido.

---

## 8. Idempotência, duplicação e recuperação

A entrega de eventos pode ser repetida.

O processamento deve considerar essa possibilidade.

### 8.1 Idempotência

Consumir o mesmo evento novamente não deve produzir efeitos duplicados.

### 8.2 Identidade de processamento

O consumidor deverá conseguir identificar que determinado evento já foi processado.

### 8.3 Falha parcial

Se um evento provocar atualizações em vários consumidores e um deles falhar, os demais não devem ser obrigados a desfazer automaticamente operações válidas.

A recuperação deve ocorrer conforme as regras do processo.

**Exceção: transição coordenada do Sistema 13.** A regra acima vale para a integração comum, que admite consistência eventual e recuperação por consumidor. Uma transição de resolução do [Sistema 13](13-simulacao-multiescala.md) não é integração comum: os domínios participantes preparam seus resultados isoladamente e publicam juntos uma nova versão consolidada, ou nenhum publica (Sistema 13, §2.3 e §6.3). Nessa operação não existe falha parcial publicada. O Sistema 12 apenas comunica a transição depois da publicação; não executa nem coordena as regras dos domínios. A seção 15.7 registra a distinção.

### 8.4 Retentativas

O sistema poderá tentar novamente eventos que falharam por motivos transitórios.

A política de retentativas deve considerar:

- Tipo de falha.
- Relevância do evento.
- Prazo.
- Dependências.
- Consequências de atraso.
- Possibilidade de recuperação.

### 8.5 Eventos não processáveis

Eventos incompatíveis, inválidos ou permanentemente não processáveis devem ser identificados e isolados para investigação.

Não devem desaparecer silenciosamente.

### 8.6 Reconciliação

O sistema deve possuir mecanismos para comparar o estado esperado e o estado efetivamente observado pelos consumidores.

A reconciliação poderá:

- Reprocessar eventos.
- Atualizar projeções.
- Consultar o produtor.
- Corrigir referências.
- Registrar divergências.

A reconciliação não deve modificar arbitrariamente o estado de origem.

---

## 9. Coordenação de processos entre sistemas

Algumas operações atravessam vários domínios e possuem etapas, prazos, decisões e possíveis compensações.

Esses processos não devem ser tratados como eventos independentes sem relação.

### 9.1 Processos coordenados

Exemplos:

- Construção de infraestrutura pública.
- Desapropriação seguida de obra.
- Recuperação após desastre.
- Implantação de equipamento público.
- Reorganização territorial.
- Aprovação de empreendimento complexo.

### 9.2 Orquestração

Um coordenador explícito pode ser necessário quando:

- A sequência das etapas é obrigatória.
- Existem dependências formais.
- É necessária decisão central.
- Existem prazos.
- O processo pode ser recusado ou interrompido.
- Há consequências compensatórias.

### 9.3 Coreografia

A coreografia é adequada quando os sistemas podem reagir independentemente a um fato.

Exemplo:

Uma nova construção concluída pode gerar:

- Atualização de indicadores urbanos.
- Reavaliação de demanda por serviços.
- Atualização de informações territoriais.
- Registro histórico.
- Atualização de apresentação.

Nenhum coordenador precisa comandar cada reação se as dependências forem independentes e bem definidas.

### 9.4 Processos de longa duração

Um processo pode permanecer ativo por dias, meses ou anos de tempo simulado.

Seu estado precisa ser persistente.

Deve possuir:

- Identidade.
- Etapa atual.
- Participantes.
- Dependências.
- Prazos.
- Condições.
- Resultados.
- Histórico.
- Regras de cancelamento.
- Tratamento de falhas.

### 9.5 Compensação

Nem toda operação pode ser revertida.

Quando uma sequência falhar após algumas etapas concluídas, o sistema deverá definir se:

- A operação pode ser cancelada.
- É necessária uma compensação.
- É necessário iniciar um novo processo.
- O estado parcial precisa ser mantido.
- A intervenção de uma autoridade é obrigatória.

Não presumir que transações distribuídas podem ser desfeitas como uma única operação atômica.

### 9.6 Relação com o SimulationScheduler

O Sistema 12 não deve criar um scheduler independente.

Prazos e etapas temporais devem utilizar o mecanismo temporal compartilhado pelo Core.

### 9.7 Relação com o CommandHistory e o Undo

O [histórico do laboratório](../../Assets/Urbanworks/Application/Sketchbook.cs) desfaz e refaz estudos em memória. Comandos compostos ainda precisam de reversão atômica. Histórico de edição, integração entre sistemas e memória urbana têm responsabilidades distintas.

| Situação | Tratamento |
|---|---|
| Prévia de construção | Sem evento de domínio e sem registro histórico |
| Comando rejeitado | Diagnóstico técnico, quando necessário |
| Operação composta que falhou | Reversão sem efeitos consolidados |
| Edição desfeita antes da consolidação | Reversão técnica, sem evento de domínio publicado |
| Construção efetivamente incorporada ao mundo | Evento de domínio |
| Demolição posterior durante a simulação | Novo evento de domínio, relacionado ao original |
| Revogação administrativa | Novo ato do domínio responsável, relacionado ao original |

Regras:

- Eventos de domínio só são publicados para fatos consolidados (seção 7.1). Uma edição ainda reversível pelo Undo não gera evento de domínio.
- Um evento já publicado não é retirado por Undo. Se a política de reversão depois do avanço do tempo vier a permitir desfazer um fato consolidado, o desfazer será um novo fato, comunicado como evento próprio. Essa política permanece em aberto (matriz, seção VII, questão 24).
- Nem todo comando executado vira acontecimento histórico. O Sistema 11 decide a relevância histórica (seção 12.1).

---

## 10. Integração temporal

A integração entre sistemas precisa respeitar a temporalidade do mundo.

### 10.1 Tempo lógico

Os eventos devem utilizar o tempo lógico da simulação.

A velocidade visual não altera o significado dos eventos.

### 10.2 Frequências diferentes

Sistemas podem processar informações em frequências distintas.

Um evento pode ser produzido em determinado instante e consumido em uma etapa posterior, conforme as regras do domínio.

### 10.3 Eventos agendados

Alguns acontecimentos podem ser programados para o futuro.

Exemplos:

- Encerramento de contrato.
- Vencimento de licença.
- Conclusão prevista de processo.
- Início de operação de serviço.
- Revisão programada.
- Etapa de obra.

A programação pertence ao processo ou domínio responsável, utilizando o scheduler compartilhado.

### 10.4 Eventos atrasados

Um evento atrasado não deve ser tratado automaticamente como se tivesse ocorrido no momento do processamento.

Sua data original precisa ser preservada.

### 10.5 Avanço acelerado

Ao acelerar a simulação, todos os eventos logicamente necessários devem ser processados.

O jogo pode agrupar ou otimizar processamento, mas não pode ignorar acontecimentos intermediários cujos efeitos alterem o resultado final.

### 10.6 Determinismo

O resultado de um intervalo simulado deve ser equivalente quando forem iguais:

- Estado inicial.
- Intervalo lógico.
- Regras.
- Semente aleatória.
- Eventos externos.
- Ordenação determinística.
- Versões dos contratos.

A velocidade de jogo não pode alterar o resultado lógico.

### 10.7 Avançar até o próximo evento

O avanço até o próximo evento segue a [matriz de propriedade de dados, seção 6.6](../referencias/matriz-de-propriedade-de-dados.md), e o Sistema 10, §20.9. Para a integração:

- O avanço é dividido em blocos que terminam no primeiro limite seguro: próximo evento elegível, aviso protegido, desaceleração ou pausa obrigatória (matriz, seção 6.12).
- Rotinas sem identidade própria, como acumulações econômicas, podem ser processadas em bloco quando houver equivalência demonstrada com a execução normal. Seus resultados são publicados como estado consolidado do bloco.
- Acontecimentos com identidade e consequências (desastre, eleição, desapropriação, entrega de obra) nunca são absorvidos por um bloco. Cada um é publicado como evento próprio, com seu `OccurredAt` original, mesmo que comece e termine dentro do intervalo.
- O resultado publicado deve ser equivalente ao da execução em velocidade normal sob as mesmas condições e decisões: estado canônico, agenda, saldos, históricos, eventos e sequências aleatórias.

---

## 11. Integração territorial e multiescala

O Urbanworks poderá administrar regiões inteiras com municípios operando em diferentes níveis de resolução.

A comunicação deve respeitar essa arquitetura.

### 11.1 Contexto territorial

Eventos relevantes devem identificar o território ao qual pertencem.

Um evento pode envolver:

- Lote.
- Quadra.
- Bairro.
- Município.
- Região.
- Rede intermunicipal.
- Território suprarregional.

### 11.2 Eventos que atravessam limites

Um acontecimento não precisa respeitar fronteiras administrativas.

Exemplos:

- Interrupção de abastecimento que afeta vários municípios.
- Congestionamento que atravessa limites municipais.
- Desastre que atinge múltiplas cidades.
- Poluição que se propaga entre regiões.
- Serviço de transporte intermunicipal.
- Decisão regional com efeitos locais.

### 11.3 Autoridade e influência

O território afetado não determina automaticamente quem possui competência para decidir.

O sistema deve distinguir:

- Território de origem.
- Território afetado.
- Autoridade competente.
- Autoridade participante.
- Autoridade responsável pela execução.

### 11.4 Diferentes resoluções

Um município pode operar com detalhamento individual enquanto outro utiliza simulação agregada.

Os eventos precisam ser compatíveis com a resolução de origem e de destino.

### 11.5 Conversão de granularidade

Quando um evento detalhado atingir um consumidor agregado, poderá ser necessário consolidar suas informações.

Quando um evento agregado atingir um consumidor detalhado, o sistema não deve inventar detalhes individuais.

A conversão deve preservar o significado e explicitar a perda de granularidade.

### 11.6 Municípios autônomos

Eventos de municípios autônomos não devem permitir que outro município altere seus dados apenas por consumir uma notificação.

A integração deve respeitar competências, delegações e acordos.

### 11.7 Delegação e cooperação

A comunicação entre autoridades deve distinguir:

- Delegação administrativa.
- Cooperação intermunicipal.
- Contrato ou acordo.
- Transferência de competência.
- Decisão autônoma.

Essas relações não são equivalentes.

---

## 12. Integração com o Sistema 11 — História e Memória Urbana

O Sistema 12 deverá fornecer contratos adequados para que o Sistema 11 receba acontecimentos relevantes.

### 12.1 Preservação histórica

O Sistema 11 decide quais acontecimentos devem gerar registros históricos conforme seus critérios.

O Sistema 12 não deve determinar sozinho a relevância histórica.

### 12.2 Referências de origem

Eventos consumidos pelo Sistema 11 devem permitir identificar:

- Sistema produtor.
- Entidade original.
- Versão.
- Data do acontecimento.
- Contexto territorial.
- Relações causais ou de processo disponíveis.

### 12.3 Retificações

Se um domínio corrigir um evento ou uma informação de origem:

- A correção deve possuir identidade própria.
- O evento original deve permanecer rastreável.
- O Sistema 11 deve receber a informação de retificação.
- A memória deve preservar a relação entre versões.

### 12.4 Eventos históricos não são todos os eventos

Notificações de interface, atualizações transitórias e eventos técnicos não precisam ser arquivados.

### 12.5 Consistência

O Sistema 11 não deve considerar um evento como confirmação de um fato quando o domínio produtor o identificou apenas como previsão, solicitação ou hipótese.

---

## 13. Integração com os sistemas de domínio

### 13.1 Sistema 01 — Construção

Possíveis eventos:

- Construção iniciada.
- Construção concluída.
- Construção reformada.
- Construção ampliada.
- Construção demolida.
- Construção reconstruída.

O Sistema 12 transporta os fatos; o Sistema 01 mantém a verdade sobre o ciclo de vida da construção.

### 13.2 Sistema 02 — Território e lotes

Possíveis eventos:

- Lote criado.
- Lote dividido.
- Lotes unidos.
- Limites alterados.
- Acesso territorial alterado.
- Unidade territorial reorganizada.

A identidade e a validade das operações continuam sob responsabilidade do Sistema 02.

### 13.3 Sistema 03 — Lot Layout

Possíveis eventos:

- Implantação alterada.
- Layout validado.
- Ocupação espacial planejada modificada.
- Referência de construção atualizada.

O Sistema 12 não deve assumir a responsabilidade pelo modelo de implantação.

### 13.4 Sistema 04 — Mobilidade

Possíveis eventos:

- Trecho viário aberto.
- Serviço de transporte iniciado.
- Serviço interrompido.
- Capacidade alterada.
- Rede reorganizada.
- Restrição operacional ativada.

### 13.5 Sistema 05 — Obras e licenciamento

Possíveis eventos:

- Licença solicitada.
- Licença concedida.
- Licença recusada.
- Licença suspensa.
- Obra autorizada.
- Processo encerrado.

Solicitação e decisão devem ser eventos distintos.

### 13.6 Sistema 06 — Infraestrutura e serviços

Possíveis eventos:

- Serviço disponibilizado.
- Rede ampliada.
- Falha detectada.
- Serviço interrompido.
- Capacidade alterada.
- Serviço restabelecido.

### 13.7 Sistema 07 — Impacto urbano

Possíveis eventos:

- Avaliação concluída.
- Impacto significativo identificado.
- Reavaliação necessária.
- Medida mitigadora avaliada.

Uma avaliação não equivale automaticamente a uma decisão administrativa.

### 13.8 Sistema 08 — Patrimônio

Possíveis eventos:

- Proteção patrimonial criada.
- Restrição alterada.
- Tombamento aprovado.
- Proteção revogada.
- Intervenção autorizada.
- Dano patrimonial identificado.

### 13.9 Sistema 09 — Propriedade e agentes

Possíveis eventos:

- Negociação iniciada.
- Transferência concluída.
- Aquisição pública realizada.
- Desapropriação concluída.
- Direito constituído.
- Contrato encerrado.

Uma negociação iniciada não deve ser comunicada como transferência concluída.

### 13.10 Sistema 10 — Riscos e desastres

Possíveis eventos:

- Risco atualizado.
- Alerta emitido.
- Desastre declarado.
- Área afetada identificada.
- Resposta emergencial iniciada.
- Recuperação concluída.

### 13.11 Sistema 11 — História e memória

Possíveis eventos:

- Registro histórico confirmado.
- Registro retificado.
- Marco histórico reconhecido.
- Consolidação histórica concluída.

O Sistema 11 continua responsável pela memória e pelos registros históricos.

### 13.12 Sistema 13 — Multiescala

Uma mudança de resolução altera a **representação** do mundo, não o mundo. Por isso, as comunicações do Sistema 13 são **eventos técnicos de integração** (seção 4.4), não eventos de domínio nem acontecimentos históricos da cidade. O Sistema 11 não as arquiva como história; recebe apenas os metadados de granularidade e proveniência de que precisa (Sistema 13, §17).

Eventos técnicos propostos:

| Evento técnico | Conteúdo mínimo |
|---|---|
| Resolução alterada | Células, domínios, resolução anterior e nova, motivo |
| Individualização concluída | Entidade, referência de materialização, distribuição de origem |
| Consolidação concluída | Entidades adormecidas e entidades mantidas por âncora |
| Materialização de entidade | Entidade, chave de geração, versão do gerador |
| Conflito de reconciliação | Grandeza, célula, valores divergentes, domínio autoritativo |

Todo evento técnico de transição possui identidade, versão do contrato, sistema de origem, instante efetivo (fronteira de consolidação), referências territoriais e o **`TransitionId`**: identificador próprio da transição coordenada que o produziu. O `TransitionId` identifica a transição de forma inequívoca, sustenta a idempotência e reúne os eventos diferentes produzidos pela mesma transição. O `CorrelationId` mantém o significado geral da seção 5.4 (correlação entre mensagens de um processo) e pode reunir várias transições do mesmo processo causal; ele não substitui o `TransitionId`. Os eventos só são publicados depois da publicação conjunta da transição; uma transição descartada não gera evento, apenas diagnóstico.

O Sistema 13 define as regras de resolução; o Sistema 12 permite comunicar as transições.

---

## 14. Integrações transversais

Além dos sistemas numerados, o Urbanworks possui domínios transversais.

### 14.1 Governança e política

Eventos possíveis:

- Decisão administrativa aprovada.
- Delegação concedida.
- Competência transferida.
- Acordo intermunicipal firmado.
- Política pública implementada.
- Mandato iniciado ou encerrado.

O Sistema 12 não decide quem possui competência.

#### 14.1.1 Central de Decisões

A [Central de Decisões](../referencias/matriz-de-propriedade-de-dados.md) (matriz, seção 6.11) é uma **projeção** organizada das decisões pendentes. Não é proprietária das decisões, não as origina e não executa regras de domínio.

Fluxo de referência:

1. O domínio responsável (por exemplo, o Sistema 05 num licenciamento) abre o processo e identifica que uma decisão é necessária.
2. A Central apresenta a pendência à autoridade competente, com prazo e contexto lidos do domínio de origem.
3. A autoridade competente (jogador, autoridade delegada ou IA dentro da delegação) delibera.
4. O domínio responsável valida e registra o resultado no seu estado.
5. O Sistema 12 comunica o resultado como evento de domínio do sistema de origem.
6. O Sistema 11 preserva o que for historicamente relevante.

Os eventos de decisão pertencem ao domínio que detém o processo. A Central consome os estados de pendência e os eventos correspondentes para manter a sua projeção. Revogação, anulação e retificação são atos distintos, comunicados como novos eventos relacionados ao original.

### 14.2 Economia

Eventos possíveis:

- Alteração econômica relevante.
- Crise setorial.
- Mudança fiscal.
- Alteração de demanda.
- Processo de investimento.

Indicadores econômicos devem continuar sob responsabilidade do domínio econômico.

### 14.3 Demografia

Eventos possíveis:

- Consolidação demográfica concluída.
- Mudança populacional relevante.
- Atualização de distribuição territorial.
- Migração agregada identificada.

O nível de detalhamento deve respeitar o Sistema 13.

### 14.4 Ocupação urbana

Eventos possíveis:

- Ocupação efetiva iniciada.
- Desocupação.
- Alteração de disponibilidade.
- Mudança de ocupação de unidade.

O domínio transversal de Ocupação deverá ser identificado como responsável pela origem dessas informações.

Não atribuir essa responsabilidade automaticamente ao Sistema 09 ou ao Sistema 12.

### 14.5 Engenharia e geografia

Eventos de alteração geométrica e territorial podem exigir atualização de sistemas dependentes.

Entretanto, a existência de uma alteração espacial não significa que todos os consumidores devam recalcular imediatamente todos os seus modelos.

A invalidação deve ser seletiva e orientada pelas dependências.

---

## 15. Consistência entre sistemas

A integração deve preservar coerência sem exigir transações globais para todas as operações.

### 15.1 Consistência imediata

É necessária quando uma operação depende de validação conjunta antes de ser confirmada.

Exemplo:

Uma construção não pode ser considerada concluída se o próprio sistema responsável não confirmou a conclusão.

### 15.2 Consistência eventual

Pode ser adequada quando sistemas consumidores precisam atualizar indicadores ou projeções após um acontecimento.

Exemplo:

Uma construção concluída pode provocar atualização posterior de indicadores agregados.

### 15.3 Consistência temporal

O sistema deve preservar a ordem lógica necessária para interpretar processos e acontecimentos.

### 15.4 Consistência referencial

Referências a entidades devem permanecer válidas ou possuir tratamento explícito para entidades encerradas.

### 15.5 Projeções

Um consumidor pode manter uma projeção local de dados de outro domínio para facilitar consultas.

Essa projeção:

- Não substitui a fonte original.
- Deve identificar sua origem.
- Deve possuir versão ou referência temporal.
- Pode ficar temporariamente desatualizada.
- Deve permitir reconstrução ou reconciliação.

### 15.6 Atualizações em cascata

Uma alteração pode provocar diversas consequências.

O sistema deve evitar cascatas infinitas de eventos e dependências circulares.

Deve existir uma distinção entre:

- Evento original.
- Reação do consumidor.
- Consequência da reação.
- Novo evento de domínio.

### 15.7 Integração comum e transição coordenada

| Característica | Integração comum | Transição multiescala coordenada (Sistema 13) |
|---|---|---|
| Consistência | Imediata quando exigida pelo domínio; eventual nos demais casos | Publicação conjunta de um estado coerente |
| Falha de um participante | Os demais mantêm operações válidas; recuperação por consumidor (seção 8.3) | Nenhum participante publica; a transição é descartada |
| Quem coordena | O processo ou o domínio responsável | Sistema 13, com publicação pelo Core na fronteira de consolidação |
| Papel do Sistema 12 | Entregar eventos, comandos e resultados | Comunicar a transição depois de publicada |

O Urbanworks não exige transações globais para as integrações comuns. A transição coordenada é uma operação especial, restrita às mudanças de resolução, e não serve de modelo para outras integrações.

---

## 16. Dependências e prevenção de ciclos

A arquitetura deve controlar dependências entre os sistemas.

### 16.1 Dependências explícitas

Cada integração relevante deve documentar:

- Produtor.
- Consumidor.
- Contrato.
- Dados compartilhados.
- Condições.
- Frequência.
- Consequências de falha.

### 16.2 Dependências circulares

Evitar situações em que:

- Sistema A depende de B.
- Sistema B depende de C.
- Sistema C depende de A.

Quando a interação for inevitável, deve existir um contrato intermediário ou processo coordenado explícito.

### 16.3 Integração por interfaces

Quando um sistema precisar consultar outro diretamente, deve utilizar uma interface explícita e estável.

Não deve acessar indiscriminadamente estruturas internas do outro domínio.

### 16.4 Eventos não substituem todas as interfaces

Uma consulta síncrona pode ser mais adequada do que publicar um evento para obter um dado que precisa ser validado imediatamente.

A escolha deve considerar o tipo de operação.

---

## 17. Persistência e recuperação

A integração precisa sobreviver a saves, loads, falhas e evolução do projeto.

### 17.1 Persistência de eventos

Eventos ainda relevantes para processos ou consumidores devem possuir persistência adequada.

Nem todo evento precisa permanecer indefinidamente.

### 17.2 Estado dos consumidores

O sistema deve preservar informações suficientes para identificar:

- Eventos processados.
- Eventos pendentes.
- Eventos rejeitados.
- Eventos em retentativa.
- Eventos em reconciliação.

### 17.3 Save e Load

Após carregar um save:

- Eventos já processados não podem produzir efeitos duplicados.
- Processos em andamento devem continuar corretamente.
- Prazos devem preservar sua continuidade lógica.
- Consumidores devem recuperar seu estado.
- Eventos pendentes devem ser processados segundo regras determinísticas.
- Referências devem permanecer válidas.

### 17.4 Recuperação após falha

O sistema deve permitir recuperar consumidores sem perder a coerência do mundo.

### 17.5 Migração

Mudanças de contratos e estruturas devem possuir estratégias documentadas de migração.

### 17.6 Persistência não significa retenção infinita

A política de retenção deverá considerar relevância, necessidade de recuperação, auditoria e memória histórica.

O Sistema 11 continua responsável por definir a preservação histórica.

---

## 18. Observabilidade e diagnóstico

A integração precisa ser compreensível para desenvolvimento, testes e manutenção.

### 18.1 Rastreabilidade

Deve ser possível seguir um processo desde sua origem até seus efeitos.

Exemplo:

Solicitação de obra → decisão administrativa → autorização → início de construção → conclusão → atualização de infraestrutura → registro histórico.

### 18.2 Diagnóstico

O sistema deverá permitir identificar:

- Eventos não processados.
- Falhas de contrato.
- Duplicações.
- Eventos atrasados.
- Processos bloqueados.
- Dependências indisponíveis.
- Divergências entre projeções e fontes.
- Ciclos de integração.

### 18.3 Métricas

Métricas futuras poderão incluir:

- Quantidade de eventos produzidos.
- Quantidade de eventos consumidos.
- Tempo de processamento lógico.
- Retentativas.
- Falhas.
- Profundidade de filas.
- Eventos pendentes.
- Processos em execução.
- Tempo de reconciliação.

Essas métricas não devem ser confundidas com indicadores de desempenho da simulação.

### 18.4 Ferramentas de desenvolvimento

Poderão existir ferramentas para:

- Inspecionar eventos.
- Consultar contratos.
- Reproduzir cenários de integração.
- Identificar consumidores.
- Visualizar processos.
- Detectar dependências.
- Simular falhas.
- Verificar idempotência.

Não é necessário expor todas essas ferramentas ao jogador.

---

## 19. Segurança, autoridade e integridade

Mesmo em uma simulação, a integração precisa respeitar autoridade e competência.

### 19.1 Autoridade

Um evento não concede ao consumidor poder para executar qualquer operação.

### 19.2 Validação

Comandos devem ser validados pelo domínio responsável.

### 19.3 Integridade

Um consumidor não pode alterar dados de origem por meio de uma mensagem de integração.

### 19.4 Contexto regional

Regras regionais podem determinar quais operações são permitidas, quem possui competência e quais procedimentos são necessários.

### 19.5 Auditoria

Operações relevantes devem preservar origem, responsável, contexto e resultado.

### 19.6 Falhas e dados inválidos

Mensagens inválidas devem ser rejeitadas ou isoladas conforme sua natureza.

Não devem provocar alterações parciais silenciosas.

---

## 20. Critérios preliminares de aceitação

Os critérios abaixo orientam a futura implementação e validação.

### CA-01 — Separação de contratos

Eventos, comandos, consultas e resultados são distinguíveis.

### CA-02 — Origem identificável

Todo evento relevante permite identificar seu produtor e sua origem.

### CA-03 — Identidade persistente

Eventos possuem identidade estável e não dependem da ordem de entrega.

### CA-04 — Versionamento

Contratos possuem versões explícitas.

### CA-05 — Idempotência

O reprocessamento de um evento não duplica efeitos.

### CA-06 — Ordem lógica

Eventos fora de ordem são identificados e tratados conforme as regras do domínio.

### CA-07 — Falha recuperável

Falhas transitórias não provocam perda silenciosa de eventos relevantes.

### CA-08 — Isolamento

Mensagens inválidas podem ser identificadas sem comprometer todo o sistema.

### CA-09 — Processos duradouros

Processos entre sistemas preservam identidade e estado após Save/Load.

### CA-10 — Tempo lógico

A integração utiliza o tempo da simulação, não o relógio de renderização.

### CA-11 — Determinismo

A velocidade de execução não altera o resultado lógico.

### CA-12 — Multiescala

Eventos podem ser consumidos por sistemas com granularidades diferentes sem inventar dados.

### CA-13 — Limites territoriais

Eventos intermunicipais preservam origem, territórios afetados e autoridades relevantes.

### CA-14 — Propriedade de dados

O consumidor não substitui o sistema responsável pelo dado original.

### CA-15 — Histórico

Eventos relevantes podem ser encaminhados ao Sistema 11 sem arquivamento obrigatório de todos os eventos.

### CA-16 — Retificação

Correções preservam a referência ao evento e à informação original.

### CA-17 — Reconciliação

Projeções locais podem ser comparadas e corrigidas com base na fonte autorizada.

### CA-18 — Ciclos

Dependências circulares e cascatas infinitas são detectadas ou prevenidas.

### CA-19 — Persistência

Eventos e processos relevantes permanecem coerentes após Save/Load.

### CA-20 — Consultas

Consultas não provocam alterações involuntárias no domínio consultado.

### CA-21 — Orquestração

Processos que exigem sequência explícita possuem coordenação identificável.

### CA-22 — Coreografia

Consumidores independentes podem reagir a eventos sem coordenação desnecessária.

### CA-23 — Autoridade

Um evento não substitui a validação de competência exigida pelo domínio responsável.

### CA-24 — Observabilidade

Falhas e atrasos relevantes podem ser diagnosticados.

---

## 21. Evolução por fases

> **Capacidades preliminares, não implementação integral.** O catálogo mantém o Sistema 12 na Fase 5+. Os itens das Fases 2, 3 e 3.5 abaixo são capacidades preliminares propostas (contratos simples e mecanismos internos ao Core), sujeitas a aprovação. Antes do sistema completo, os domínios podem usar consultas diretas, indicadores e estados consolidados (Sistema 04, §17.1; Sistema 10, §17.2). Nada aqui constitui compromisso de implementação.

### Fase 1 — Fundação arquitetural

- Preservar separação de domínios.
- Não introduzir infraestrutura de eventos complexa sem necessidade.
- Manter contratos simples e explícitos.
- Não alterar o escopo do Editor de precisão.

### Fase 2 — Construção visual

Integrações futuras:

- Construção concluída.
- Demolição.
- Alteração de implantação.
- Mudanças geométricas.
- Atualização de referências espaciais.

O mecanismo inicial poderá ser simples e interno ao Core, desde que preserve contratos e identidade.

### Fase 3 — Primeira simulação

Escopo inicial recomendado:

- Contratos básicos de eventos.
- Publicação e consumo internos.
- Identidade e versionamento.
- Idempotência.
- Processamento determinístico.
- Integração com SimulationClock.
- Persistência de processos relevantes.
- Integração com o Sistema 11.
- Consultas e interfaces explícitas.
- Diagnóstico básico.

### Fase 3.5 — Globo e regiões

- Eventos territoriais.
- Integração entre unidades administrativas.
- Mudanças de granularidade.
- Referências regionais.
- Contexto de autoridade.

### Fase 4 — Estacionamento e estruturas específicas

Integrar alterações operacionais e estruturais pertinentes sem criar dependências desnecessárias.

### Fase 5 — Simulação aprofundada

- Processos de longa duração mais complexos.
- Orquestrações institucionais.
- Integrações econômicas e demográficas detalhadas.
- Eventos de agentes.
- Integrações intermunicipais avançadas.
- Reconciliação e processamento agregado mais sofisticados.

### Pós-Early Access

Possíveis evoluções:

- Ferramentas avançadas de diagnóstico.
- Sistemas regionais mais complexos.
- Integrações com modelos externos.
- Simulações de processos institucionais avançados.
- Histórico de integração detalhado.
- Ferramentas de análise de dependências.
- Mecanismos avançados de recuperação.

A classificação comercial dessas funcionalidades dependerá da política de produto.

---

## 22. Questões arquiteturais em aberto

### 22.1 Modelo de eventos

1. Quais eventos precisam ser contratos públicos entre sistemas?
2. Quais eventos devem permanecer internos ao domínio?
3. Qual será a estrutura mínima obrigatória?
4. Como representar eventos compostos?
5. Como distinguir evento confirmado de evento provisório?
6. Como tratar eventos que representam processos com duração?

### 22.2 Entrega e processamento

7. Qual será o mecanismo inicial de publicação e consumo?
8. Quais eventos exigem entrega persistente?
9. Quais podem ser transitórios?
10. Como será implementada a idempotência?
11. Como será determinada a ordem lógica?
12. Como tratar eventos recebidos fora de ordem?
13. Quais políticas de retentativa serão utilizadas?
14. Como serão isolados eventos não processáveis?

### 22.3 Consistência

15. Quais operações exigem consistência imediata?
16. Quais podem utilizar consistência eventual?
17. Como serão reconciliadas projeções?
18. Como impedir ciclos e cascatas infinitas?
19. Como tratar falhas parciais?
20. Quais processos precisam de compensação?

### 22.4 Temporalidade

21. Como os contratos se relacionam com SimulationClock e SimulationScheduler?
22. Quais frequências de processamento são necessárias?
23. Como tratar eventos atrasados?
24. Como preservar resultados durante aceleração da simulação?
25. Como garantir determinismo com consumidores independentes?

### 22.5 Multiescala

26. Como um evento detalhado será convertido em informação agregada?
27. Como um consumidor detalhado receberá um evento agregado?
28. Quais eventos precisam ser preservados durante promoção de escala?
29. Como comunicar mudanças de resolução?
30. Como evitar que municípios com granularidades diferentes produzam resultados incompatíveis?

### 22.6 Processos e autoridade

31. Quais processos exigem orquestração?
32. Quais devem utilizar coreografia?
33. Onde residirá a autoridade dos processos intermunicipais?
34. Como representar delegações e competências?
35. Como interromper processos sem perder consistência?
36. Como tratar operações parcialmente concluídas?

### 22.7 Versionamento e persistência

37. Qual estratégia de versionamento será utilizada?
38. Como migrar eventos antigos?
39. Como manter compatibilidade com saves?
40. Quais eventos devem ser persistidos?
41. Por quanto tempo eventos técnicos serão retidos?
42. Como reconciliar consumidores após atualização do jogo?

### 22.8 Observabilidade

43. Qual será o modelo de rastreamento?
44. Quais informações estarão disponíveis no diagnóstico?
45. Como reproduzir falhas de integração?
46. Quais métricas são necessárias para detectar gargalos?
47. Como visualizar dependências entre sistemas?

---

## 23. Diretrizes para a matriz de integração

A matriz de propriedade de dados deverá ser complementada por uma matriz de integração.

Cada relação deverá identificar:

- Sistema produtor.
- Sistema consumidor.
- Evento, comando ou consulta.
- Contrato e versão.
- Dados envolvidos.
- Contexto temporal.
- Contexto territorial.
- Granularidade.
- Frequência ou condição de execução.
- Necessidade de persistência.
- Política de falha.
- Responsabilidade de reconciliação.
- Autoridade de escrita.

**Situação.** A [matriz de integração](../referencias/matriz-de-integracao.md) existe como documento próprio, na versão 0.4, a partir da [revisão integrada dos sistemas](../referencias/revisao-integrada-dos-sistemas.md). Relações que dependem de decisão pendente estão marcadas como em aberto. O modelo ilustrativo abaixo permanece como exemplo. A matriz é evidência própria da consolidação exigida pelo [Modelo de Produto, §12.9](../02-modelo-de-produto.md) e só cumpre essa condição depois de validada.

### 23.1 Modelo ilustrativo

| Produtor | Consumidor | Comunicação | Finalidade |
|---|---|---|---|
| Sistema 01 | Sistema 06 | Evento | Atualizar demanda por serviços após construção concluída. |
| Sistema 02 | Sistema 03 | Evento/consulta | Atualizar referências territoriais e de implantação. |
| Sistema 04 | Sistema 07 | Evento/dados | Atualizar avaliações de impacto da mobilidade. |
| Sistema 05 | Sistema 01 | Comando/resultado | Autorizar e acompanhar operações de construção. |
| Sistema 06 | Sistema 10 | Dados/evento | Disponibilizar informações de infraestrutura relevantes para risco. |
| Sistema 08 | Sistema 01 | Consulta/contrato | Validar restrições patrimoniais aplicáveis. |
| Sistema 09 | Sistema 05 | Consulta/evento | Disponibilizar informações patrimoniais necessárias a processos públicos. |
| Sistema 10 | Sistema 11 | Evento | Preservar ocorrências e recuperação de desastres. |
| Sistemas 01–10 | Sistema 11 | Eventos selecionados | Construir memória histórica. |
| Sistemas 01–12 | Sistema 13 | Contratos/dados | Alimentar a resolução e a coordenação multiescala conforme responsabilidades definidas. |

A matriz é preliminar e não representa autorização para implementar todas essas integrações.

### 23.2 Regra de propriedade

O Sistema 12 é responsável pelos contratos e mecanismos de integração que forem formalmente atribuídos a ele.

Não é proprietário dos dados operacionais dos sistemas produtores.

### 23.3 Matriz de dependências

Além das relações diretas, deve existir uma representação das dependências indiretas para identificar:

- Ciclos.
- Acoplamento excessivo.
- Dependências críticas.
- Consumidores redundantes.
- Eventos sem consumidor.
- Contratos sem produtor.
- Processos sem autoridade definida.

---

## 24. Diretriz final

O Sistema 12 deve permitir que os sistemas do Urbanworks cooperem sem perder sua autonomia conceitual.

Uma cidade não é formada por subsistemas isolados, mas a integração não deve transformar todos eles em um único bloco de responsabilidades.

O sistema deve garantir que:

- A construção comunique suas transformações.
- A infraestrutura responda às mudanças relevantes.
- A mobilidade atualize seus modelos.
- As avaliações de impacto recebam informações adequadas.
- As autoridades executem processos dentro de suas competências.
- Os desastres provoquem respostas coerentes.
- A memória histórica preserve acontecimentos relevantes.
- A simulação multiescala mantenha coerência entre diferentes níveis de resolução.

**O Sistema 12 não deve controlar o que cada sistema faz. Deve estabelecer como eles se comunicam, cooperam e preservam a coerência do mundo compartilhado.**
