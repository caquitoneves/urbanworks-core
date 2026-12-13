# Urbanworks — Sistema 02: Gestão Fundiária e Parcelas

> **Base Unity.** Este documento define o domínio e mantém seu status de aprovação. Consulte o [plano operacional](../plano-operacional-de-desenvolvimento.md) para verificar o que existe em código. Nomes de tipos e operações aqui descrevem o modelo pretendido.

**Status:** Proposta de documento mestre de produto e arquitetura, sujeita a revisão e aprovação. As diretrizes propostas ainda não foram aprovadas.

**Fase principal:** 2, com evolução nas Fases 3, 3.5+ e 5.

**Prioridade:** Alta.

**Sistemas diretamente relacionados:** 01 — Ciclo de Vida das Construções; 03 — Lot Layout e Implantação; 05 — Obras e Licenciamento; 08 — Patrimônio e Preservação; 09 — Propriedade e Agentes Urbanos.

**Referências:**
- [Sistema 01 — Ciclo de Vida das Construções](01-ciclo-de-vida-das-construcoes.md).
- [Reconfiguração fundiária, demolição e realocação urbana](../especificacoes/reconfiguracao-fundiaria.md).
- [Ocupação de lotes (Lot Layout v2)](../especificacoes/ocupacao-de-lotes.md).
- [Arquitetura territorial e integração regional](../referencias/arquitetura-territorial-e-integracao-regional.md).
- [Matriz de propriedade de dados, responsabilidades e tempo](../referencias/matriz-de-propriedade-de-dados.md).
- [Plano Estratégico](../00-plano-estrategico.md).

---

## 1. Objetivo e responsabilidade

O Sistema 02 é responsável pela representação, organização, identidade e transformação fundiária das parcelas que compõem o território urbano.

Seu papel é permitir que o jogador compreenda e administre como o solo está dividido, quais são os limites das parcelas, como elas se relacionam espacialmente e quais transformações podem ocorrer por meio de desmembramentos, remembramentos, reparcelamentos e outras operações fundiárias.

O sistema deve representar tanto a geometria das parcelas quanto sua identidade ao longo do tempo.

Uma parcela não é apenas um polígono desenhado no mapa. Ela representa uma unidade territorial que pode possuir identidade cadastral, regras de parcelamento, relações com vias, construções, direitos, restrições e outras parcelas.

**Princípio central: a geometria de uma parcela pode mudar, mas sua identidade fundiária, suas relações e sua história precisam ser tratadas explicitamente.**

O Sistema 02 deve permitir que o território evolua sem confundir:

- geometria com identidade;
- parcela com construção;
- parcela com propriedade;
- parcela com ocupação;
- limite fundiário com limite administrativo;
- planejamento geométrico com transformação efetivamente executada;
- lote operacional com unidade cadastral ou jurídica, quando forem conceitos distintos no pacote regional.

O sistema é responsável pela estrutura fundiária, não por todas as consequências das intervenções sobre ela.

## 2. Escopo e limites de responsabilidade

### 2.1. Pertence ao Sistema 02

- Identidade das parcelas.
- Geometria e limites fundiários.
- Área e características geométricas derivadas.
- Relações espaciais entre parcelas.
- Adjacência e continuidade territorial.
- Frentes e relações com vias.
- Desmembramento.
- Remembramento.
- Reparcelamento.
- Ajustes de limites.
- Criação e encerramento de parcelas.
- Validação fundiária e geométrica.
- Histórico de transformações fundiárias, em integração com o Sistema 11.
- Identificação de parcelas atingidas por intervenções.
- Preparação de operações fundiárias para aprovação e execução.
- Relações com servidões, acessos e restrições fundiárias, conforme os recursos regionais disponíveis.

### 2.2. Não pertence ao Sistema 02

| Responsabilidade | Sistema responsável |
|---|---|
| Construções e seu ciclo de vida físico | 01 |
| Implantação de construções e organização interna do lote | 03 |
| Rede viária, cruzamentos e mobilidade | 04 |
| Licenças, aprovações e execução administrativa de obras | 05 |
| Redes e serviços de infraestrutura | 06 |
| Avaliação de impactos de vizinhança | 07 |
| Proteção patrimonial | 08 |
| Proprietários, titulares, incorporadores e agentes | 09 |
| Riscos, danos e recuperação | 10 |
| Memória histórica persistente | 11 |
| Comunicação entre sistemas | 12 |
| Resolução e agregação multiescala | 13 |

O Sistema 02 pode consultar dados desses sistemas, identificar entidades afetadas e fornecer informações fundiárias. Não deve assumir suas responsabilidades.

## 3. Conceitos fundamentais

### 3.1. Parcela fundiária

Unidade territorial identificável que representa uma divisão do solo para fins fundiários, cadastrais ou urbanísticos.

Pode possuir:

- identificador;
- geometria;
- área;
- limites;
- frentes;
- acessos;
- relações de adjacência;
- situação cadastral;
- jurisdição;
- restrições;
- servidões;
- vínculos com outras parcelas;
- histórico de transformações.

A lista representa conceitos que podem ser necessários. Não determina que todos sejam campos obrigatórios do modelo inicial.

### 3.2. Lote

O termo lote é utilizado atualmente no Urbanworks para a unidade espacial manipulada pelo editor e utilizada como referência para implantação de construções.

O lote operacional representa a geometria. O desenho da identidade cadastral e a separação entre lote e parcela continuam sujeitos à revisão da Fase 2.

A relação entre lote e parcela fundiária deverá admitir diferentes configurações regionais:

- um lote correspondendo a uma parcela;
- uma parcela cadastral contendo mais de uma unidade de implantação;
- uma unidade fundiária que abrange diferentes áreas funcionais;
- situações em que a divisão cadastral e a divisão urbanística não sejam equivalentes.

**Diretriz proposta:** não presumir que lote, parcela cadastral, propriedade e unidade de implantação sejam universalmente sinônimos.

Para o Early Access, o modelo poderá manter uma relação simplificada, desde que a arquitetura não impeça sua evolução.

A necessidade de entidades separadas deve ser demonstrada pelos requisitos reais dos pacotes regionais, sem criar complexidade desnecessária antecipadamente.

### 3.3. Geometria fundiária

Representação espacial dos limites de uma parcela.

Pode ser modificada por operações de edição, divisão, união ou reparcelamento.

A geometria deve ser validada e armazenada em unidades métricas, respeitando as convenções geométricas do Core.

Área, perímetro, frentes, profundidade e demais propriedades geométricas são informações derivadas da geometria e das relações espaciais.

Não devem ser armazenadas como verdades independentes quando puderem ser calculadas de maneira confiável.

### 3.4. Identidade fundiária

A identidade identifica a continuidade de uma parcela ao longo de sua existência.

Não deve depender exclusivamente:

- do formato do polígono;
- da posição no mapa;
- do endereço;
- da área;
- do número cadastral externo;
- da quantidade de vértices.

Uma alteração geométrica não deve produzir automaticamente uma nova identidade.

Entretanto, uma divisão ou união pode encerrar identidades anteriores e criar novas parcelas.

O sistema precisa distinguir continuidade, alteração, sucessão e criação de novas entidades.

### 3.5. Frente e acesso

A frente representa a relação geométrica e urbanística de uma parcela com uma via ou outro espaço de acesso reconhecido pelas regras aplicáveis.

Acesso representa a possibilidade efetiva de chegar à parcela.

Uma parcela pode ter uma frente geométrica sem possuir acesso adequado ou autorizado.

O sistema deve distinguir:

- contato geométrico com uma via;
- frente reconhecida;
- acesso físico;
- acesso juridicamente válido;
- acesso compartilhado;
- servidão de passagem;
- acesso condicionado.

A existência de uma frente não garante, isoladamente, que a parcela seja edificável.

### 3.6. Servidão e restrição fundiária

Uma parcela pode possuir limitações ou direitos que afetam sua utilização.

Exemplos:

- passagem;
- acesso compartilhado;
- faixa de infraestrutura;
- direito de passagem;
- restrição de construção;
- faixa de proteção;
- área de preservação;
- restrição de altura;
- limitação de uso.

O Sistema 02 identifica a relação espacial e fundiária. A origem jurídica, o titular e a competência administrativa dependem dos sistemas e pacotes regionais correspondentes.

### 3.7. Propriedade

A parcela não é a propriedade em si.

Uma parcela pode ter um ou mais titulares, diferentes direitos associados e relações contratuais ou administrativas.

O Sistema 09 será responsável por proprietários, titulares, posse, direitos, agentes e relações econômicas.

O Sistema 02 fornece a identidade territorial à qual essas relações podem estar vinculadas.

## 4. Identidade e ciclo de vida das parcelas

### 4.1. Identificador estável

Cada parcela deve possuir uma identidade própria.

O identificador não deve ser derivado da geometria, do endereço ou do número de vértices.

A identidade deve permitir:

- persistência em save/load;
- referência por outros sistemas;
- histórico de transformações;
- associação com construções;
- associação com relações fundiárias;
- rastreabilidade de operações;
- integração com identificadores cadastrais externos, quando aplicável.

O nome técnico definitivo do identificador deverá respeitar o modelo existente do Core. A adoção de um novo tipo, como `ParcelId`, não deve ser presumida antes da auditoria de compatibilidade com `LotId` e as entidades já existentes.

### 4.2. Estados conceituais

Uma parcela pode passar por diferentes situações:

1. Planejada.
2. Criada.
3. Ativa.
4. Em processo de reconfiguração.
5. Substituída por divisão ou união.
6. Encerrada.
7. Histórica.

Esses estados são conceituais e não definem uma máquina de estados definitiva.

Uma parcela ativa pode ter sua geometria alterada sem perder sua identidade, desde que a operação represente continuidade da mesma unidade fundiária.

Quando uma divisão ou união criar uma nova configuração fundiária, as parcelas anteriores poderão ser encerradas e substituídas por novas identidades.

### 4.3. Continuidade de identidade

A continuidade deve depender da natureza da operação, não apenas da semelhança geométrica.

Exemplos:

| Operação | Tratamento conceitual da identidade |
|---|---|
| Ajuste pequeno de limite | Pode preservar a identidade |
| Correção geométrica | Pode preservar a identidade |
| Alteração de vértice | Pode preservar a identidade |
| Desmembramento | Encerra a parcela original e cria parcelas sucessoras, conforme a regra regional |
| Remembramento | Encerra as parcelas anteriores e cria uma nova parcela resultante |
| Reparcelamento | Pode encerrar várias parcelas e criar novas identidades |
| Mudança de endereço | Não altera a identidade |
| Mudança de proprietário | Não altera a identidade |
| Mudança de uso | Não altera automaticamente a identidade |

O sistema deve preservar a relação entre entidades anteriores e sucessoras.

### 4.4. Linhagem fundiária

Uma parcela resultante de uma divisão deve manter referência às parcelas de origem.

Uma parcela resultante de uma união deve registrar as parcelas que a originaram.

O mesmo vale para operações de reparcelamento que envolvam múltiplas parcelas.

A linhagem permite responder perguntas como:

- De quais parcelas esta parcela surgiu?
- Quais parcelas foram encerradas para criá-la?
- Quando ocorreu a transformação?
- Qual operação foi executada?
- Qual era a geometria anterior?
- Quais construções e relações foram afetadas?
- Qual decisão autorizou a transformação, quando aplicável?

A linhagem não deve ser confundida com a propriedade atual ou com a ocupação.

## 5. Operações fundiárias

### 5.1. Criação de parcela

Cria uma nova unidade fundiária.

Deve considerar:

- geometria válida;
- limites;
- sobreposições;
- relação com vias;
- acesso;
- regras de parcelamento;
- restrições ambientais e patrimoniais disponíveis;
- jurisdição;
- compatibilidade com as parcelas vizinhas.

A criação de uma parcela não cria automaticamente uma construção.

### 5.2. Ajuste geométrico

Modifica a geometria de uma parcela existente sem necessariamente alterar sua identidade.

Pode incluir:

- movimentação de vértices;
- ajuste de arestas;
- correção de limites;
- alteração de frente;
- ajuste de profundidade;
- correção de sobreposição;
- adequação de alinhamento.

O ajuste deve respeitar a integridade das parcelas vizinhas.

Não pode produzir lacunas ou sobreposições involuntárias quando a configuração territorial exigir continuidade.

### 5.3. Desmembramento

Divide uma parcela em duas ou mais parcelas.

O resultado deve gerar geometrias individualizadas, respeitando:

- área mínima;
- frente mínima;
- profundidade;
- acesso;
- configuração territorial;
- zoneamento;
- restrições;
- servidões;
- regras regionais.

Uma divisão geometricamente possível pode ser urbanisticamente inválida.

O sistema deve explicar a razão da restrição e, quando possível, sugerir ajustes.

### 5.4. Remembramento

Une duas ou mais parcelas em uma unidade fundiária resultante.

Deve verificar:

- compatibilidade espacial;
- continuidade dos limites;
- adjacência ou conexão juridicamente admitida;
- restrições;
- servidões;
- diferenças cadastrais;
- relações com construções;
- regras regionais.

A união geométrica não deve apagar automaticamente direitos, contratos, restrições ou relações anteriores.

Essas relações devem ser avaliadas pelos sistemas responsáveis.

### 5.5. Reparcelamento

Reorganiza os limites de um conjunto de parcelas.

Pode envolver:

- divisão;
- união;
- ajuste de limites;
- criação de novas parcelas;
- encerramento de parcelas anteriores;
- criação de áreas de circulação;
- reserva de áreas públicas;
- criação de áreas destinadas a equipamentos;
- adequação de acessos;
- reorganização de quadras.

O reparcelamento é uma operação composta e deve ser validado como um conjunto.

O sistema não deve validar cada polígono isoladamente e ignorar o resultado territorial global.

### 5.6. Aquisição, transferência e desapropriação

O Sistema 02 identifica as parcelas envolvidas e fornece suas informações territoriais.

Não executa sozinho a transferência de propriedade, a aquisição ou a desapropriação.

Esses processos dependem do Sistema 09, das regras regionais e dos processos administrativos do Sistema 05, conforme a natureza da intervenção.

### 5.7. Criação de áreas públicas

O sistema deve permitir que operações fundiárias resultem em áreas destinadas a:

- ruas;
- calçadas;
- praças;
- parques;
- equipamentos públicos;
- infraestrutura;
- áreas de preservação;
- outras finalidades definidas pelo pacote regional.

A classificação e a administração dessas áreas não devem ser confundidas com a geometria fundiária.

Uma área pública pode ter gestão municipal, estadual, privada ou outra configuração prevista regionalmente.

## 6. Regras de validação

A validação deve ocorrer em diferentes dimensões.

### 6.1. Validação geométrica

Verificar:

- geometria inválida;
- polígono degenerado;
- área nula ou insuficiente;
- auto-interseção;
- sobreposição indevida;
- lacunas involuntárias;
- limites inconsistentes;
- interseção com vias;
- conflito com áreas protegidas;
- precisão e tolerância geométrica;
- compatibilidade topológica.

As regras geométricas devem ser determinísticas e testáveis.

A precisão interna deve respeitar as convenções já adotadas pelo Core, incluindo o uso de geometria métrica e operações robustas.

Não introduzir tolerâncias arbitrárias em cada ferramenta. As tolerâncias devem ser centralizadas e justificadas.

### 6.2. Validação fundiária

Verificar, quando os dados estiverem disponíveis:

- área mínima;
- área máxima;
- frente mínima;
- profundidade mínima;
- quantidade de frentes;
- acesso;
- servidões;
- restrições de divisão;
- restrições de união;
- situação cadastral;
- jurisdição;
- regras de parcelamento.

### 6.3. Validação urbanística

Verificar, quando aplicável:

- zoneamento;
- uso permitido;
- taxa de ocupação;
- coeficiente de aproveitamento;
- recuos;
- altura;
- permeabilidade;
- densidade;
- restrições de implantação;
- áreas ambientais;
- patrimônio;
- faixas de proteção.

O Sistema 02 pode fornecer a geometria e os atributos necessários, mas não deve assumir o cálculo completo de implantação das construções, que pertence ao Sistema 03.

### 6.4. Validação de acessibilidade territorial

A parcela deve ser analisada em relação à possibilidade de acesso.

A validação pode considerar:

- frente para via;
- acesso físico;
- continuidade do acesso;
- largura disponível;
- acesso compartilhado;
- servidão;
- restrições de circulação;
- acessibilidade exigida pelo pacote regional.

A geometria de uma parcela não deve ser considerada suficiente para garantir acesso funcional.

### 6.5. Validação de restrições externas

Uma operação fundiária pode afetar:

- construções;
- vias;
- redes de infraestrutura;
- patrimônio;
- áreas ambientais;
- equipamentos públicos;
- servidões;
- áreas de risco;
- atividades e ocupações.

O Sistema 02 deve identificar os elementos atingidos e encaminhar as verificações aos respectivos sistemas.

### 6.6. Estados de validação

O sistema deve distinguir:

- válido;
- inválido;
- válido com condicionantes;
- não aplicável;
- informação indisponível;
- análise inconclusiva;
- requer análise de outro sistema;
- requer aprovação externa.

**Ausência de informação não significa aprovação.**

Uma regra não fornecida pelo pacote regional não deve ser apresentada como cumprida.

## 7. Relação entre parcelas e construções

### 7.1. Independência de identidade

Parcela e construção são entidades independentes.

Uma parcela pode existir sem construção.

Uma construção deve possuir vínculo espacial e fundiário válido, conforme as regras de implantação.

A construção não é uma parte móvel da geometria da parcela.

O Sistema 01 continua responsável pela identidade e pelo ciclo de vida físico das construções.

### 7.2. Construções atingidas por operações fundiárias

Toda operação que altera a geometria de uma parcela deve identificar as construções potencialmente afetadas.

A análise deve considerar:

- footprint;
- limites da parcela;
- acesso;
- recuos;
- afastamentos;
- servidões;
- zoneamento;
- restrições patrimoniais;
- regras de implantação;
- relações com parcelas vizinhas.

**Caber geometricamente não é suficiente para concluir que uma construção pode ser preservada.**

Da mesma forma, uma alteração de limite não deve ser tratada automaticamente como incompatibilidade física sem análise.

### 7.3. Regra de preservação e demolição — decisão D-01

**Decisão aprovada em 12/12/2026 (revisão integrada, D-01): preservação condicionada à compatibilidade.** A questão 26 está encerrada. O texto vigente da regra está no [Sistema 01, §4.2](01-ciclo-de-vida-das-construcoes.md), harmonizado com a [especificação de reconfiguração fundiária](../especificacoes/reconfiguracao-fundiaria.md). O Editor de precisão mantém a demolição confirmada ao mover um lote construído inteiro; a decisão vale para desmembramento, remembramento e reparcelamento.

Na operação fundiária:

1. A operação identifica todas as construções atingidas.
2. Verifica a compatibilidade de cada construção com a configuração resultante: contenção numa parcela sucessora, acesso, implantação, recuos, restrições e relações fundiárias aplicáveis.
3. A construção compatível é preservada, com o mesmo `BuildingId`, e passa a se vincular à parcela sucessora na mesma transação.
4. A construção incompatível exige solução explícita do jogador: alterar a operação, demolir quando permitido ou cancelar.
5. A confirmação do jogador não substitui autorizações administrativas, direitos de terceiros ou procedimentos exigidos nas fases correspondentes.
6. Nenhuma construção é deslocada automaticamente para outra posição.
7. O Sistema 01 executa as operações físicas de demolição e preservação; o Sistema 02 executa a transformação fundiária.

A proposta de preservação feita originalmente nesta seção foi a base da decisão.

#### Critérios de integração com o Sistema 01

Na nova base, lotes, parcelas e construções ainda aguardam implementação. Antes de materializar vínculos, validar os casos seguintes.

| Fronteira | Requisito |
|---|---|
| Identidade | A identidade cadastral e a linhagem sobrevivem independentemente da representação do polígono. |
| Vínculos | Modelar a relação da implantação com parcelas sucessoras e avaliar construções que atravessam um novo limite. |
| Acesso | Distinguir frente, conexão física e direito de passagem. |
| Movimento | Mover integralmente um lote construído exige confirmar a demolição. Aplicar D-01 às transformações fundiárias correspondentes. |
| Reconfiguração | Revalidar cada footprint, recuos e acessos. Uma tolerância de área não constitui prova de compatibilidade. |
| Transação | Conservar todos os vínculos ou reverter a operação inteira. A memória da cidade é distinta do histórico técnico. |

### 7.4. Vários lotes e construções

O sistema deve admitir que uma construção ou empreendimento possa ter relações com mais de uma parcela, quando o modelo regional ou urbanístico exigir.

Exemplos:

- empreendimento que ocupa parcelas remembradas;
- construção que possui acesso por outra parcela;
- passagem compartilhada;
- estacionamento em parcela distinta;
- infraestrutura de apoio;
- servidão de acesso.

A relação entre construção e parcela não deve ser simplificada a ponto de impedir esses cenários.

A representação exata deverá respeitar a implementação do Sistema 01 e do Sistema 03.

## 8. Relação com Lot Layout e implantação

O Sistema 03 utiliza as informações fundiárias para organizar a ocupação espacial do lote.

O Sistema 02 fornece:

- geometria;
- limites;
- área;
- frentes;
- acessos;
- restrições fundiárias;
- relações espaciais;
- informações necessárias à validação.

O Sistema 03 utiliza essas informações para avaliar:

- implantação;
- footprint;
- recuos;
- pátios;
- jardins;
- estacionamentos;
- áreas livres;
- circulação interna;
- organização espacial das construções.

O Sistema 02 não deve controlar a organização interna do lote.

Uma proposta de Lot Layout não modifica automaticamente a geometria fundiária.

Uma proposta de implantação também não representa uma construção existente.

## 9. Relação com vias e infraestrutura

### 9.1. Vias

A parcela mantém relação espacial com as vias, mas não é proprietária da geometria viária.

O Sistema 04 é responsável pela rede de mobilidade e suas características operacionais.

O Sistema 02 utiliza as informações viárias para avaliar frentes, acessos e relações territoriais.

Alterar o limite de uma parcela não pode deslocar ou deformar silenciosamente uma via.

A criação ou alteração de áreas destinadas a vias deve ser tratada como operação coordenada entre os sistemas responsáveis.

### 9.2. Infraestrutura

Uma parcela pode conter ou ser atravessada por redes e instalações de infraestrutura.

Exemplos:

- tubulações;
- cabos;
- galerias;
- dutos;
- faixas técnicas;
- acessos de manutenção;
- áreas de servidão.

O Sistema 06 é responsável pelos ativos e pela operação das redes.

O Sistema 02 deve identificar conflitos espaciais e fornecer informações para análise.

Uma operação fundiária não pode remover ou deslocar silenciosamente infraestrutura existente.

## 10. Relação com propriedade e agentes urbanos

O Sistema 09 será responsável pelas relações de propriedade, posse, direitos e agentes.

O Sistema 02 fornece a referência territorial.

Uma parcela pode possuir:

- um titular;
- múltiplos titulares;
- direitos compartilhados;
- servidões;
- arrendamentos;
- relações contratuais;
- restrições;
- disputas.

O sistema não deve presumir que a administração pública pode alterar livremente qualquer parcela privada.

A validade geométrica de uma operação não significa que ela esteja juridicamente autorizada.

## 11. Operações transacionais, confirmação e desfazer

### 11.1. Planejamento e prévia

Toda operação relevante deve possuir uma etapa de planejamento.

Durante a prévia:

- a geometria proposta é apresentada;
- as parcelas afetadas são identificadas;
- as parcelas resultantes são exibidas;
- as construções atingidas são destacadas;
- conflitos são identificados;
- restrições são apresentadas;
- alternativas podem ser comparadas;
- nenhuma alteração definitiva ocorre.

O jogador deve conseguir compreender o resultado antes de confirmar.

### 11.2. Confirmação

A confirmação deve apresentar um resumo da operação.

Conforme o tipo de intervenção, deve informar:

- parcelas encerradas;
- parcelas criadas;
- parcelas alteradas;
- mudanças de área;
- frentes e acessos afetados;
- construções preservadas;
- construções que exigem demolição;
- infraestrutura atingida;
- servidões afetadas;
- restrições;
- aprovações necessárias;
- consequências ainda não avaliadas.

A confirmação técnica do jogador não deve ser interpretada como autorização jurídica ou administrativa.

### 11.3. Execução atômica

Uma operação composta deve ser executada como uma unidade transacional.

Princípios:

1. Validar todos os elementos antes da execução.
2. Identificar todas as entidades afetadas.
3. Preparar o estado resultante.
4. Verificar as invariantes.
5. Executar a alteração de maneira consistente.
6. Se qualquer etapa falhar, preservar integralmente o estado anterior.
7. Não permitir resultados parcialmente aplicados.

Uma operação de reparcelamento não pode deixar metade das parcelas transformadas e metade no estado anterior.

### 11.4. Undo e Redo

O desfazer deve restaurar o estado anterior da operação.

Quando aplicável, deve recuperar:

- identidades;
- geometrias;
- relações entre parcelas;
- vínculos com construções;
- unidades;
- acessos;
- servidões;
- referências;
- dados afetados pela transação.

O Undo/Redo é uma reversão técnica do editor, não uma transformação ocorrida dentro do mundo simulado.

Não deve gerar uma reconstrução histórica artificial.

O sistema deve preservar a consistência dos comandos e do estado do Core.

### 11.5. Operações dependentes

Uma operação pode depender de outra.

Exemplo:

- criação de uma nova via;
- aquisição de área;
- divisão de parcelas;
- criação de acessos;
- implantação de infraestrutura;
- construção de novos edifícios.

Essas etapas podem fazer parte de um projeto maior, mas não devem ser confundidas com uma única operação geométrica.

A coordenação administrativa e a execução de projetos complexos pertencem ao Sistema 05 e aos demais sistemas responsáveis.

## 12. Relação com o tempo e histórico

O Sistema 02 deve trabalhar com o tempo lógico do jogo quando as simulações correspondentes estiverem disponíveis.

A geometria de uma parcela não muda apenas porque o tempo avançou.

Transformações fundiárias devem ocorrer por operações explícitas ou acontecimentos reconhecidos pelo modelo de simulação.

O sistema deve permitir que o histórico registre:

- criação;
- alteração geométrica;
- divisão;
- união;
- reparcelamento;
- mudança de classificação;
- alteração de acesso;
- encerramento;
- relação entre parcelas anteriores e sucessoras;
- motivo da intervenção;
- referência à decisão ou processo correspondente, quando disponível.

O Sistema 11 será responsável pela memória histórica persistente e consultável.

O Sistema 02 conserva os dados necessários à operação fundiária atual e fornece informações para a construção desse histórico.

## 13. Integração com os 13 sistemas

| Sistema | Integração |
|---|---|
| 01 — Construções | Identifica construções atingidas e coordena preservação, demolição e vínculos fundiários. |
| 02 — Gestão fundiária | Responsável pelas parcelas, limites, identidade e operações fundiárias. |
| 03 — Lot Layout | Consome limites, áreas, frentes, acessos e restrições para organizar a implantação. |
| 04 — Mobilidade | Fornece relações com vias e acessos; recebe informações sobre áreas destinadas à circulação. |
| 05 — Obras e licenciamento | Utiliza informações fundiárias em projetos, licenças, desapropriações e intervenções. |
| 06 — Infraestrutura | Identifica redes, servidões e interferências espaciais. |
| 07 — Impacto de vizinhança | Fornece alterações territoriais que podem modificar a distribuição espacial de atividades e receptores. |
| 08 — Patrimônio | Recebe e fornece restrições sobre áreas, parcelas, conjuntos e bens protegidos. |
| 09 — Propriedade e agentes | Associa titulares, direitos, posse e agentes às parcelas. |
| 10 — Riscos e desastres | Fornece informações sobre áreas atingidas, restrições e recuperação territorial. |
| 11 — Histórico e memória | Recebe a linhagem e as transformações fundiárias para preservar a memória urbana. |
| 12 — Eventos e integração | Poderá transportar acontecimentos e alterações entre sistemas sem acoplamento direto. |
| 13 — Simulação multiescala | Coordena a resolução da ocupação e das atividades sobre a camada física. Parcelas não mudam de resolução: identidade, geometria e linhagem permanecem com o Sistema 02; áreas sem parcelas individuais têm apenas grandezas fundiárias agregadas. |

## 14. Dimensão territorial e administrativa

O Sistema 02 não deve presumir que a parcela pertence a uma única cidade, administração ou unidade territorial universal.

A arquitetura territorial do Urbanworks admite:

- diferentes jurisdições;
- múltiplas unidades administrativas;
- municípios vizinhos;
- regiões com diferentes níveis de administração;
- áreas públicas e privadas;
- territórios com diferentes regimes fundiários;
- conexões entre jurisdições.

Uma parcela deve possuir referência territorial suficiente para identificar sua localização e as regras aplicáveis.

O limite de uma parcela não é necessariamente o limite de um município.

Uma divisão administrativa não deve alterar automaticamente a geometria fundiária.

Uma mudança de jurisdição pode alterar as regras aplicáveis sem criar uma nova parcela.

A gestão de múltiplos governos e a delegação administrativa pertencem à arquitetura territorial e à governança transversal, não ao Sistema 02 isoladamente.

## 15. Pacotes regionais

O Core deve fornecer mecanismos genéricos para representar parcelas e executar operações geométricas.

Os pacotes regionais fornecem regras específicas.

Podem definir:

- categorias fundiárias;
- tipos de parcela;
- nomenclatura cadastral;
- regras de parcelamento;
- áreas mínimas e máximas;
- frentes mínimas;
- profundidades;
- regras de acesso;
- servidões;
- restrições de divisão;
- restrições de união;
- requisitos de registro;
- classificações de áreas públicas;
- procedimentos administrativos;
- relações com zoneamento;
- restrições ambientais;
- restrições patrimoniais;
- competências de aprovação.

### 15.1. USA First

O Early Access utiliza o pacote regional dos Estados Unidos como referência inicial.

O sistema deve permitir que regras estaduais e municipais sejam representadas sem hardcode no Core.

Não presumir que todas as jurisdições americanas possuem as mesmas regras de parcelamento, cadastro, registro ou uso do solo.

O pacote deve distinguir regras federais, estaduais, locais e parâmetros de gameplay quando aplicável.

### 15.2. Regras indisponíveis

Quando uma regra não estiver disponível, o sistema deve informar essa condição.

Não deve inventar uma exigência jurídica nem declarar uma operação legalmente válida sem base.

A ausência de uma regra regional pode permitir uma análise geométrica, mas não significa aprovação fundiária ou administrativa.

### 15.3. Brasil e outras regiões

A arquitetura deve permitir pacotes regionais futuros.

Não implementar regras brasileiras como se fossem universais.

A inclusão de novos países deve ocorrer por meio de pacotes próprios, com suas categorias, competências, procedimentos e particularidades.

## 16. Interface e experiência do jogador

O jogador deve conseguir compreender a organização fundiária do território.

A interface deve permitir:

- selecionar parcelas;
- visualizar limites;
- consultar área;
- identificar frentes;
- consultar acessos;
- visualizar parcelas vizinhas;
- identificar construções relacionadas;
- consultar restrições;
- planejar divisões;
- planejar uniões;
- planejar reparcelamentos;
- visualizar áreas resultantes;
- comparar alternativas;
- consultar a linhagem fundiária;
- identificar conflitos.

### 16.1. Ferramentas de edição

Ferramentas possíveis:

- seleção de parcela;
- movimentação de vértices;
- edição de arestas;
- divisão;
- união;
- reparcelamento;
- ajuste de limites;
- criação de parcelas;
- consulta de propriedades;
- análise de frentes e acessos.

As ferramentas devem compartilhar regras de validação e comportamento transacional.

### 16.2. Feedback visual

O sistema deve distinguir:

- geometria atual;
- geometria proposta;
- operação válida;
- operação inválida;
- operação condicionada;
- informação indisponível;
- construção afetada;
- infraestrutura afetada;
- restrição fundiária;
- área pública;
- área privada;
- área protegida.

O jogador deve receber explicações específicas, não apenas uma indicação genérica de erro.

Exemplo:

"Divisão recusada: a parcela resultante não possui frente mínima conforme a regra regional disponível."

Outro exemplo:

"Operação condicionada: existe uma construção próxima ao novo limite. A compatibilidade de implantação precisa ser verificada."

A interface deve permitir entender o problema e explorar alternativas.

## 17. Tempo, desempenho e simulação

O Sistema 02 é predominantemente espacial e transacional nas fases iniciais.

Não deve recalcular todas as parcelas a cada atualização do relógio.

Operações geométricas devem ocorrer quando houver alteração relevante.

Princípios:

- geometria independente da câmera;
- validação incremental quando possível;
- atualização apenas das entidades afetadas;
- consultas espaciais eficientes;
- cache com invalidação controlada;
- separação entre geometria autoritativa e representação visual;
- persistência consistente;
- determinismo nas operações;
- compatibilidade com save/load.

O sistema deve utilizar as estruturas espaciais existentes no Core sempre que adequadas.

Não criar uma segunda infraestrutura espacial independente sem justificativa técnica.

A arquitetura de desempenho deve respeitar o ADR 0003 e suas pendências.

## 18. Evolução por fases

As fases representam planejamento de produto, não autorização automática de implementação.

### Editor de precisão

Escopo previsto para o editor inicial

- seleção de lotes;
- movimentação;
- edição geométrica;
- validação;
- frentes;
- área edificável;
- sobreposições;
- invasão de vias;
- prévia transacional;
- confirmação;
- Undo/Redo.

A proposta fundiária não amplia o escopo do editor inicial.

### Fase 2 — Gestão fundiária e Lot Layout

Evoluções previstas:

- consolidação das operações de desmembramento;
- remembramento;
- reparcelamento;
- identidade e linhagem fundiária;
- validação das parcelas resultantes;
- análise de frentes e acessos;
- identificação de construções afetadas;
- compatibilidade com Lot Layout;
- visualização de alternativas;
- integração com o Sistema 01;
- operações transacionais e reversíveis.

A regra de preservação e demolição está decidida (seção 7.3, D-01). A investigação de `Lot` e `Parcel` ocorrerá durante a fase.

Não implementar desapropriação, negociação ou realocação individual nesta fase.

### Fase 3 — Economia e administração territorial

Evoluções possíveis:

- custos agregados de aquisição;
- custos de transformação fundiária;
- valores estimados de terrenos;
- áreas públicas;
- receitas e despesas relacionadas;
- processos administrativos simplificados;
- restrições de propriedade;
- integração com agentes urbanos;
- consequências agregadas de intervenções.

Não presumir que valores fundiários são universais ou independentes do mercado e das regras regionais.

### Fase 3.5+ — Terreno real e contexto geográfico

Evoluções possíveis:

- integração com terreno real;
- compatibilidade com relevo;
- análise de encostas;
- restrições territoriais derivadas do terreno;
- integração com áreas ambientais;
- análise de limites e acessos em contexto geográfico real.

A geometria fundiária permanece distinta da superfície do terreno.

A parcela pode ter inclinação, desníveis e diferentes cotas ao longo de sua extensão.

### Fase 5 — Propriedade, ocupação e consequências sociais

Evoluções possíveis:

- relações detalhadas de propriedade;
- múltiplos titulares;
- contratos e direitos;
- desapropriação;
- negociação;
- indenização;
- realocação;
- ocupação residencial e comercial;
- efeitos sobre moradores e atividades;
- consequências econômicas e políticas;
- integração com a memória histórica.

O Sistema 02 não deve simular famílias ou agentes individuais por conta própria. Essas entidades pertencem aos sistemas responsáveis.

## 19. Princípios arquiteturais que não podem ser violados

1. Identidade fundiária não é geometria.
2. Alteração geométrica não cria automaticamente uma nova parcela.
3. Divisão e união devem preservar a linhagem das parcelas.
4. Parcela não é construção.
5. Parcela não é propriedade.
6. Parcela não é ocupação.
7. Lote operacional e parcela cadastral não devem ser presumidos universalmente idênticos.
8. Frente geométrica não garante acesso válido.
9. Validade geométrica não garante validade urbanística ou jurídica.
10. Planejamento não modifica o estado definitivo.
11. Operações compostas devem ser atômicas.
12. Falhas não podem deixar transformações parciais.
13. Undo/Redo deve preservar a integridade das entidades.
14. Construções não acompanham automaticamente parcelas deslocadas.
15. Infraestrutura e vias não podem ser removidas ou deformadas silenciosamente.
16. Regras regionais não devem ser hardcoded no Core.
17. Ausência de informação não significa aprovação.
18. O histórico fundiário não pode ser apagado pela transformação de uma parcela.
19. A simulação não depende da câmera.
20. A documentação de funcionalidades futuras não autoriza sua implementação antecipada.

## 20. Critérios de aceite conceituais

O sistema será considerado conceitualmente completo quando for possível demonstrar que:

- Uma parcela possui identidade independente de sua geometria.
- Uma alteração geométrica pode preservar a identidade quando representar continuidade.
- Uma divisão gera parcelas sucessoras identificáveis.
- Uma união registra a origem das parcelas resultantes.
- Um reparcelamento preserva a linhagem de todas as parcelas envolvidas.
- As operações respeitam a integridade geométrica.
- As regras fundiárias e urbanísticas são verificadas separadamente.
- A falta de regra regional é identificada, não inventada.
- Frentes e acessos são conceitos distintos.
- Construções atingidas são identificadas.
- A preservação ou demolição de construções é tratada em coordenação com o Sistema 01.
- A infraestrutura atingida é identificada.
- A relação com vias é preservada.
- O planejamento não modifica o estado definitivo.
- Operações compostas são atômicas.
- Undo/Redo restaura o estado anterior.
- O histórico permite reconstruir a linhagem fundiária.
- A propriedade é tratada pelo Sistema 09.
- O sistema funciona independentemente da câmera.
- A arquitetura admite evolução regional e territorial.

## 21. Questões em aberto

A coluna **Fase** indica a etapa proposta para tratar cada questão, sem antecipar aprovação ou implementação. A questão 26 foi decidida antes da Fase 2 (D-01). A questão 13 trata da integração com a topografia real na Fase 3.5 e mantém os ensaios em relevo procedural da Fase 2 previstos no [ADR 0002](../decisoes/0002-terreno-real.md).

### Identidade e modelo de dados

| Nº | Questão | Fase |
|---:|---|---|
| 1 | O modelo atual `Lot` deve representar diretamente a parcela fundiária no Early Access ou devemos separar `Lot` e `Parcel`? | Fase 2 |
| 2 | Em quais pacotes regionais a relação entre lote e parcela cadastral realmente exige entidades distintas? | Fase 2 |
| 3 | Como representar parcelas com múltiplas unidades de implantação? | Fase 2 |
| 4 | Como representar uma construção que ocupa mais de uma parcela? | Fase 2 |
| 5 | Como tratar identificadores cadastrais externos e sua evolução? | Fase 3.5 |
| 6 | Como registrar a linhagem quando uma parcela é parcialmente incorporada a outra? | Fase 2 |

### Geometria e topologia

| Nº | Questão | Fase |
|---:|---|---|
| 7 | Como garantir continuidade territorial em operações de reparcelamento? | Fase 2 |
| 8 | Como representar limites compartilhados sem duplicação inconsistente de geometria? | Fase 2 |
| 9 | Como tratar lacunas territoriais legítimas? | Fase 2 |
| 10 | Como representar limites que seguem rios, ferrovias, vias ou acidentes naturais? | Fase 3.5 |
| 11 | Como tratar precisão e tolerância em dados geográficos importados? | Fase 3.5 |
| 12 | Como lidar com geometrias inválidas recebidas de fontes externas? | Fase 3.5 |
| 13 | Como representar parcelas em terrenos inclinados sem confundir geometria em planta e superfície topográfica? | Fase 3.5 |

### Acesso e direitos

| Nº | Questão | Fase |
|---:|---|---|
| 14 | Como representar acessos compartilhados? | Fase 2 |
| 15 | Como modelar servidões de passagem e faixas de infraestrutura? | Fase 3 |
| 16 | Como distinguir acesso físico de direito de acesso? | Fase 2 |
| 17 | Como tratar parcelas sem frente direta para via? | Fase 2 |
| 18 | Como representar parcelas com múltiplas frentes? | Fase 2 |
| 19 | Como tratar divergências entre cadastro, registro e situação física? | Fase 5 |

### Operações fundiárias

| Nº | Questão | Fase |
|---:|---|---|
| 20 | Como definir a continuidade de identidade em ajustes complexos de limites? | Fase 2 |
| 21 | Quais operações exigem criação obrigatória de novas identidades? | Fase 2 |
| 22 | Como tratar divisão parcial, incorporação de área e retificação de limites? | Fase 2 |
| 23 | Como coordenar reparcelamento com criação de vias e áreas públicas? | Fase 2 |
| 24 | Como tratar operações que atravessam jurisdições administrativas? | Fase 3.5 |
| 25 | Como executar transformações em etapas sem deixar o território em estado inconsistente? | Fase 2 |

### Integração

| Nº | Questão | Fase |
|---:|---|---|
| 26 | ~~Como harmonizar a regra de demolição e preservação com o Sistema 01?~~ Decidida: preservação condicionada à compatibilidade (D-01, seção 7.3) | Encerrada |
| 27 | Como identificar restrições patrimoniais antes de permitir uma transformação? | Fase 3 |
| 28 | Como consultar infraestrutura sem acoplar o Sistema 02 ao modelo interno do Sistema 06? | Fase 3 |
| 29 | Como integrar as regras fundiárias com o licenciamento do Sistema 05? | Fase 3 |
| 30 | Como representar direitos e titulares múltiplos sem duplicar o Sistema 09? | Fase 5 |

### Simulação e experiência

| Nº | Questão | Fase |
|---:|---|---|
| 31 | Como representar custos fundiários em diferentes escalas? | Fase 3 |
| 32 | Como apresentar incerteza jurídica ou cadastral ao jogador? | Fase 3 |
| 33 | Como comparar alternativas de reparcelamento? | Fase 2 |
| 34 | Como representar conflitos entre viabilidade geométrica, interesse público e direitos privados? | Fase 5 |
| 35 | Qual nível de detalhe é necessário para o Early Access sem comprometer a arquitetura futura? | Fase 2 |

Essas questões não precisam ser todas resolvidas agora. Devem ser investigadas conforme suas dependências e a fase de implementação.

## 22. Síntese do sistema

O Sistema 02 representa a estrutura fundiária que organiza o território urbano.

Ele permite criar, modificar, dividir, unir e reorganizar parcelas, preservando identidade, relações espaciais e histórico.

Sua função é garantir que a transformação do solo seja compreensível, validada e consistente, sem confundir geometria, construção, propriedade, ocupação ou administração pública.

**Princípio final:**

> No Urbanworks, o território não é apenas uma coleção de polígonos. Cada parcela possui identidade, relações, restrições e uma história. Transformar o solo significa reorganizar essas relações sem perder a integridade da cidade.
