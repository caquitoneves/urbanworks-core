# URBANWORKS — SISTEMA 08: PATRIMÔNIO E PRESERVAÇÃO

> **Base Unity.** Este documento define o domínio e mantém seu status de aprovação. Consulte o [plano operacional](../plano-operacional-de-desenvolvimento.md) para verificar o que existe em código. Nomes de tipos e operações aqui descrevem o modelo pretendido.

**Caminho:** `docs/sistemas/08-patrimonio-e-preservacao.md`

**Sistema:** 08 — Patrimônio e preservação

**Status:** Proposta de documento mestre — sujeita a revisão e aprovação.

**Fase prevista:** 3+

**Prioridade:** Média, conforme o catálogo dos sistemas.

**Escopo:** Identificação, reconhecimento, proteção, conservação, transformação e acompanhamento de bens, conjuntos e paisagens de interesse patrimonial.

**Natureza:** Diretriz de produto e arquitetura de longo prazo; não autoriza implementação antecipada.

**Pacote regional ativo no Early Access:** USA.

---

# 1. IDENTIDADE E PROPÓSITO

O Sistema 08 — Patrimônio e Preservação — representa como uma cidade reconhece, protege, conserva e transforma elementos que possuem valor histórico, arquitetônico, cultural, social, científico, arqueológico ou paisagístico.

Uma cidade não é composta apenas por construções novas e terrenos disponíveis.

Parte de sua identidade está nas construções antigas, nos bairros históricos, nos conjuntos arquitetônicos, nas paisagens culturais, nos espaços públicos, nos marcos urbanos e nos lugares associados à memória coletiva.

A preservação não deve significar congelar a cidade no tempo. Uma cidade histórica também precisa continuar habitável, economicamente viável, acessível e funcional.

O Urbanworks deve permitir que o jogador compreenda:

- Quais elementos possuem valor patrimonial.
- Por que esses elementos são importantes.
- Quem reconhece e protege esse patrimônio.
- Qual é o nível de proteção aplicável.
- Quais intervenções são permitidas, condicionadas ou proibidas.
- Como preservar uma construção sem necessariamente impedir sua utilização.
- Como adaptar edifícios antigos a novos usos.
- Como equilibrar preservação, desenvolvimento e necessidades públicas.
- Quais consequências existem quando o patrimônio é negligenciado, danificado ou destruído.
- Como a identidade histórica de uma área evolui ao longo do tempo.

**Princípio central:**

> Preservar o patrimônio não significa impedir a transformação da cidade. Significa reconhecer o valor do que existe, proteger aquilo cuja perda seria relevante e permitir mudanças compatíveis com a continuidade de sua identidade.

O sistema deve evitar dois extremos:

1. Uma cidade em que qualquer construção antiga possa ser demolida sem consideração patrimonial.
2. Uma cidade em que qualquer elemento histórico se transforme em obstáculo absoluto ao desenvolvimento, independentemente de sua relevância ou condição.

A proteção deverá ser proporcional ao valor reconhecido, à natureza do bem, à legislação aplicável e às características do território.

# 2. OBJETIVOS DO SISTEMA

O Sistema 08 deverá:

1. Identificar bens e áreas com potencial interesse patrimonial.
2. Representar inventários, estudos, reconhecimentos e designações oficiais.
3. Diferenciar valor histórico, reconhecimento cultural e proteção jurídica.
4. Registrar os atributos que justificam a importância de cada bem.
5. Representar edifícios, conjuntos urbanos, paisagens e sítios históricos.
6. Aplicar restrições sobre demolição, reforma, ampliação, volumetria e intervenções.
7. Considerar relações entre bens protegidos e seus entornos.
8. Permitir conservação, restauração, reabilitação e adaptação para novos usos.
9. Integrar proteção patrimonial aos processos de licenciamento.
10. Representar fiscalização, irregularidades e danos ao patrimônio.
11. Permitir incentivos e instrumentos de preservação conforme o pacote regional.
12. Considerar a distribuição territorial dos benefícios e custos da preservação.
13. Preservar os registros das transformações patrimoniais ao longo do tempo.
14. Permitir que o jogador compreenda os efeitos de suas decisões sobre a identidade histórica da cidade.
15. Evitar que a preservação seja reduzida a um simples modificador de valor imobiliário.

# 3. ESCOPO E FRONTEIRAS

## 3.1. O que pertence ao Sistema 08

- Inventários patrimoniais.
- Estudos de relevância histórica, arquitetônica, cultural e paisagística.
- Reconhecimento e classificação patrimonial.
- Designações e regimes de proteção.
- Proteção de edifícios individuais.
- Proteção de conjuntos arquitetônicos e áreas históricas.
- Proteção de paisagens culturais e sítios históricos.
- Proteção arqueológica, quando representada.
- Regras de intervenção em bens protegidos.
- Restrições de demolição e transformação.
- Proteção de fachadas, volumetria, materiais e elementos característicos.
- Proteção de relações visuais e contextuais.
- Conservação, restauração e reabilitação patrimonial.
- Adaptação de construções históricas a novos usos.
- Acompanhamento da condição de conservação.
- Fiscalização de intervenções incompatíveis.
- Incentivos e instrumentos de preservação.
- Monitoramento de bens e áreas protegidas.

## 3.2. O que não pertence diretamente ao Sistema 08

| Tema | Sistema ou domínio responsável |
|---|---|
| Existência física e ciclo de vida da construção | Sistema 01 |
| Identidade e geometria de lotes e parcelas | Sistema 02 |
| Implantação e organização espacial | Sistema 03 |
| Mobilidade e acessibilidade operacional | Sistema 04 |
| Projetos, licenças, obras e fiscalização construtiva | Sistema 05 |
| Redes e serviços urbanos | Sistema 06 |
| Avaliação de impactos sobre o entorno | Sistema 07 |
| Propriedade, titulares e agentes econômicos | Sistema 09 |
| Riscos, danos e recuperação após desastres | Sistema 10 |
| Histórico completo e memória urbana | Sistema 11 |
| Comunicação técnica entre sistemas | Sistema 12 |
| Resolução da simulação | Sistema 13 |

O Sistema 08 é responsável pelo domínio patrimonial: valores reconhecidos, classificações, regimes de proteção, restrições e acompanhamento patrimonial.

Não deve assumir o ciclo de vida físico das construções, o licenciamento geral, a propriedade ou o arquivo histórico completo da cidade.

## 3.3. Proteção patrimonial não é ciclo de vida da construção

O Sistema 01 representa a existência e as transformações físicas de uma construção.

O Sistema 08 determina se uma construção possui relevância patrimonial e quais condições especiais devem ser consideradas em suas intervenções.

Uma construção pode:

- Existir sem possuir qualquer reconhecimento patrimonial.
- Possuir valor histórico identificado, mas ainda não possuir proteção oficial.
- Estar inventariada sem estar formalmente protegida.
- Ser protegida por uma autoridade local.
- Estar sujeita a mais de um regime de proteção.
- Deixar de existir fisicamente, mas continuar possuindo relevância histórica.

O Sistema 08 não cria, reforma ou demole construções. Ele fornece informações e restrições patrimoniais para os sistemas responsáveis por essas operações.

## 3.4. Proteção patrimonial não é licenciamento

O Sistema 05 administra os processos de autorização e execução de obras.

O Sistema 08 fornece as regras e condições patrimoniais que devem ser consideradas nesses processos.

Uma obra em bem protegido poderá exigir análise especializada, autorização adicional ou condições específicas, conforme o regime regional.

O Sistema 05 continua responsável pela tramitação administrativa da intervenção.

Uma licença geral de construção não deve ignorar uma restrição patrimonial vigente.

# 4. CONCEITOS FUNDAMENTAIS

## 4.1. Bem patrimonial

É um elemento ao qual foi atribuído ou reconhecido valor histórico, arquitetônico, cultural, científico, arqueológico, social ou paisagístico.

Pode representar:

- Edifício.
- Estrutura.
- Monumento.
- Conjunto arquitetônico.
- Espaço público.
- Sítio arqueológico.
- Paisagem cultural.
- Infraestrutura histórica.
- Área urbana.
- Elemento natural associado à história e à identidade de uma comunidade.

O bem patrimonial não precisa ser necessariamente uma construção.

## 4.2. Valor patrimonial

Representa a razão pela qual determinado elemento merece reconhecimento ou proteção.

Possíveis dimensões:

| Dimensão | Exemplo |
|---|---|
| Histórica | Associação a um acontecimento ou período importante |
| Arquitetônica | Linguagem, técnica construtiva, composição ou autoria |
| Cultural | Relação com tradições e práticas culturais |
| Social | Importância para a identidade de uma comunidade |
| Científica | Potencial de pesquisa ou produção de conhecimento |
| Arqueológica | Presença de vestígios materiais de ocupação anterior |
| Paisagística | Relação visual e espacial com o território |
| Tecnológica | Técnica, material ou solução construtiva relevante |
| Associativa | Relação com pessoas, instituições ou acontecimentos importantes |

Um bem pode possuir mais de um tipo de valor.

O sistema não deverá reduzir a relevância patrimonial a uma pontuação única e universal.

## 4.3. Inventário patrimonial

É o registro de elementos identificados como potenciais ou efetivos bens de interesse patrimonial.

O inventário pode conter:

- Identificação.
- Localização.
- Geometria.
- Período histórico.
- Tipologia.
- Características físicas.
- Estado de conservação.
- Valores identificados.
- Evidências documentais.
- Fontes de informação.
- Responsável pelo levantamento.
- Situação do estudo.
- Relação com outros bens.

**Estar inventariado não significa necessariamente estar protegido por lei.**

O inventário é uma ferramenta de conhecimento e gestão. Sua consequência jurídica depende do pacote regional e da autoridade competente.

## 4.4. Reconhecimento patrimonial

Representa o reconhecimento de que determinado elemento possui importância patrimonial.

Pode resultar de:

- Estudos técnicos.
- Pesquisa histórica.
- Levantamento arquitetônico.
- Participação comunitária.
- Consulta pública.
- Decisão administrativa.
- Reconhecimento institucional.

O reconhecimento pode existir antes de uma designação formal de proteção.

## 4.5. Designação ou proteção oficial

É o ato ou condição administrativa que estabelece um regime de proteção sobre determinado bem ou área.

Pode ser instituída por diferentes autoridades, níveis de governo ou instrumentos jurídicos.

A designação deverá registrar sua origem, competência, alcance, vigência e condições.

Uma mesma construção pode estar sujeita a diferentes designações simultâneas.

## 4.6. Área de proteção ou entorno protegido

É uma área cuja transformação pode afetar a integridade, a leitura, a ambiência ou a relação contextual de um bem patrimonial.

Pode envolver:

- Terrenos adjacentes.
- Perspectivas visuais.
- Espaços públicos.
- Paisagens.
- Corredores históricos.
- Relações entre construções.
- Características urbanísticas do conjunto.

A área protegida não deve ser definida automaticamente por um raio universal.

Seu formato e alcance dependem do bem, de sua justificativa e das regras regionais.

## 4.7. Integridade patrimonial

Representa a capacidade de um bem conservar os elementos e relações necessários para expressar os valores que justificaram seu reconhecimento.

Pode considerar:

- Forma.
- Materiais.
- Composição.
- Volumetria.
- Implantação.
- Relação com o entorno.
- Elementos construtivos.
- Organização espacial.
- Características paisagísticas.

A integridade não exige necessariamente que todos os elementos permaneçam intocados.

## 4.8. Autenticidade

Representa a credibilidade e a continuidade das características pelas quais o bem expressa seus valores patrimoniais.

Pode envolver materiais originais, técnicas construtivas, configuração espacial, uso, tradição ou relação com o lugar.

Não deve ser confundida com a obrigação de manter um edifício em seu estado original, sem qualquer adaptação.

A interpretação depende da natureza do bem e dos critérios regionais aplicáveis.

# 5. CATEGORIAS DE PATRIMÔNIO

O sistema deverá permitir diferentes categorias, sem exigir que todas estejam disponíveis em todas as regiões.

## 5.1. Patrimônio arquitetônico

Edifícios e estruturas com relevância arquitetônica ou construtiva.

Exemplos:

- Residências históricas.
- Edifícios institucionais.
- Igrejas e templos.
- Estações ferroviárias.
- Mercados.
- Fábricas antigas.
- Pontes históricas.
- Construções de técnicas ou materiais relevantes.

A proteção pode abranger o edifício inteiro ou elementos específicos.

## 5.2. Patrimônio urbano

Conjuntos e áreas cuja importância resulta da relação entre diferentes elementos urbanos.

Exemplos:

- Centros históricos.
- Ruas tradicionais.
- Praças históricas.
- Bairros operários.
- Conjuntos residenciais.
- Áreas portuárias antigas.
- Núcleos urbanos originais.

O valor pode estar na composição do conjunto, não apenas em construções individuais.

## 5.3. Patrimônio paisagístico

Paisagens cuja configuração possui valor cultural, histórico ou identitário.

Exemplos:

- Frentes marítimas históricas.
- Paisagens agrícolas tradicionais.
- Parques históricos.
- Jardins projetados.
- Paisagens industriais.
- Relações visuais entre cidade e relevo.
- Corredores de observação de monumentos.

A preservação poderá envolver limites de altura, visibilidade, ocupação e transformação do entorno.

## 5.4. Patrimônio arqueológico

Sítios, vestígios e áreas com potencial arqueológico.

Pode incluir:

- Vestígios de ocupações anteriores.
- Estruturas soterradas.
- Sítios históricos.
- Áreas de escavação.
- Locais de interesse arqueológico ainda não investigados.

O sistema deverá permitir áreas de potencial arqueológico ainda não confirmadas.

Uma descoberta poderá exigir interrupção ou revisão de uma obra, conforme as regras regionais.

## 5.5. Patrimônio cultural e associativo

Elementos físicos associados a práticas, tradições, acontecimentos e identidades comunitárias.

Exemplos:

- Locais de celebração.
- Espaços tradicionais de encontro.
- Mercados associados a práticas culturais.
- Áreas de importância comunitária.
- Lugares de memória coletiva.

O Sistema 08 representa a dimensão territorial e patrimonial desses lugares.

A dinâmica social, as práticas culturais e a memória coletiva pertencem aos domínios correspondentes, especialmente ao Sistema 11 e aos sistemas sociais futuros.

## 5.6. Patrimônio industrial e infraestrutura histórica

Estruturas relacionadas à história da produção, da tecnologia e da infraestrutura urbana.

Exemplos:

- Fábricas.
- Ferrovias.
- Estações.
- Armazéns.
- Portos.
- Pontes.
- Sistemas antigos de abastecimento.
- Estruturas de energia.
- Equipamentos industriais.

A adaptação para novos usos deverá considerar a preservação dos elementos que justificam seu reconhecimento.

# 6. INVENTÁRIO, AVALIAÇÃO E RECONHECIMENTO

O sistema deverá representar um processo de conhecimento patrimonial que não confunda identificação preliminar com proteção jurídica.

## 6.1. Fluxo conceitual

1. Identificação de um elemento potencialmente relevante.
2. Registro preliminar.
3. Levantamento documental e físico.
4. Avaliação de valores patrimoniais.
5. Identificação de elementos característicos.
6. Análise de integridade e condição.
7. Consulta a fontes e autoridades.
8. Reconhecimento, recomendação ou encerramento do estudo.
9. Eventual abertura de processo de designação.
10. Decisão da autoridade competente.
11. Registro do regime de proteção resultante.
12. Monitoramento e atualização.

O fluxo não precisa ser idêntico em todos os pacotes regionais.

## 6.2. Estados de conhecimento

Estados conceituais possíveis:

- Não identificado.
- Identificado preliminarmente.
- Em inventário.
- Em estudo.
- Reconhecido como relevante.
- Recomendado para proteção.
- Em processo de designação.
- Designado e protegido.
- Proteção revisada.
- Proteção encerrada, quando juridicamente possível.
- Registro histórico.

Esses estados representam o conhecimento e o procedimento patrimonial, não o estado físico da construção.

Uma construção pode estar em bom estado de conservação enquanto seu reconhecimento patrimonial ainda está em estudo.

## 6.3. Evidências e fontes

O reconhecimento deverá poder registrar evidências.

Exemplos:

- Documentos históricos.
- Fotografias.
- Plantas.
- Levantamentos arquitetônicos.
- Mapas antigos.
- Estudos arqueológicos.
- Registros públicos.
- Depoimentos e fontes comunitárias.
- Pesquisas acadêmicas.
- Relatórios de conservação.

As evidências devem manter referência à sua origem.

O sistema não deverá apresentar uma hipótese ou estimativa como fato histórico confirmado.

## 6.4. Incerteza e qualidade da informação

O sistema deverá distinguir:

- Informação confirmada.
- Informação provável.
- Hipótese em investigação.
- Informação incompleta.
- Informação contestada.
- Informação desatualizada.

A ausência de informação não significa ausência de valor patrimonial.

Da mesma forma, a idade de uma construção não comprova automaticamente sua relevância.

# 7. REGIMES DE PROTEÇÃO

O sistema deverá suportar regimes diferentes, definidos pelo pacote regional.

## 7.1. Proteção individual

Aplicada a um bem específico.

Pode proteger:

- Toda a construção.
- Fachadas.
- Estrutura.
- Cobertura.
- Elementos decorativos.
- Ambientes internos relevantes.
- Materiais.
- Implantação.
- Relação com o espaço público.

O escopo precisa ser explícito.

Uma proteção de fachada não deve ser interpretada automaticamente como proteção integral de todos os ambientes internos.

## 7.2. Proteção de conjunto

Aplicada a uma área ou conjunto urbano.

Pode controlar:

- Demolição.
- Altura.
- Volumetria.
- Recuos.
- Tipologia.
- Fachadas.
- Materiais.
- Ocupação.
- Relação entre edifícios.
- Características de ruas e espaços públicos.

A proteção do conjunto não significa que todas as construções possuam o mesmo valor ou estejam submetidas a regras idênticas.

## 7.3. Proteção de entorno

Aplica restrições a intervenções que possam prejudicar a leitura, a paisagem ou a integridade contextual de um bem protegido.

Exemplos:

- Limites de altura.
- Controle de volumetria.
- Restrições de implantação.
- Preservação de perspectivas.
- Controle de elementos visuais.
- Condições especiais para publicidade e sinalização.

As regras deverão ser específicas para cada regime.

**Patrimônio e terreno real (Fase 3.5+).** A delimitação de áreas de proteção e corredores visuais deve considerar a topografia. Um raio em planta, isoladamente, não distingue uma intervenção ocultada por uma encosta de outra que interrompe a vista de uma paisagem cultural. Quando o regime depender da visibilidade, considerar as cotas do observador, da intervenção e do bem, além do relevo entre eles. Consultar o terreno conforme o [ADR 0002](../decisoes/0002-terreno-real.md). Se faltarem dados necessários, registrar a limitação na avaliação do [Sistema 07](07-impacto-de-vizinhanca.md).

Sítios arqueológicos podem estar associados a formações geológicas específicas. O relevo pode orientar a investigação, mas não comprova a geologia local ou a existência de um sítio.

## 7.4. Proteção arqueológica

Pode estabelecer:

- Área de potencial arqueológico.
- Área de ocorrência confirmada.
- Necessidade de avaliação prévia.
- Monitoramento de escavações.
- Procedimentos diante de descobertas.
- Restrições temporárias ou permanentes.

O sistema deverá diferenciar potencial arqueológico de sítio confirmado.

## 7.5. Proteções sobrepostas

Um mesmo bem pode estar sujeito a mais de um regime.

Exemplo:

- Designação municipal.
- Reconhecimento estadual.
- Registro nacional.
- Proteção arqueológica.
- Regras de paisagem histórica.

O sistema deverá preservar as diferentes origens e competências.

Não se deve substituir uma designação por outra simplesmente porque uma autoridade possui nível administrativo superior.

As relações jurídicas e eventuais prevalências serão fornecidas pelo pacote regional.

# 8. REGRAS DE INTERVENÇÃO

As restrições patrimoniais deverão ser aplicadas conforme o regime vigente.

## 8.1. Demolição

A demolição de um bem protegido pode ser:

- Proibida.
- Permitida mediante autorização especial.
- Permitida apenas em situações excepcionais.
- Condicionada a estudos, documentação ou medidas de salvaguarda.

O sistema não deverá presumir que todo bem inventariado possui proibição de demolição.

Para demolir um bem oficialmente protegido, é necessária a autorização excepcional prevista pelo regime regional, conforme a seção 14.2. Estudos e medidas de salvaguarda podem ser exigidos adicionalmente. Se o regime não admitir exceção, a demolição fica bloqueada.

### 8.1.1. Integração com o Sistema 01

O Sistema 01 continua responsável por executar e representar a demolição física.

O Sistema 08 fornece as restrições e condições patrimoniais.

Quando uma demolição for incompatível com a proteção vigente, o processo deverá ser bloqueado ou encaminhado para autorização excepcional, conforme a regra regional.

O Sistema 08 não deve alterar diretamente o estado físico da construção.

### 8.1.2. Emergências

Uma situação de risco imediato poderá exigir medidas excepcionais.

O sistema deverá permitir que regimes regionais definam procedimentos para:

- Estabilização emergencial.
- Escoramento.
- Isolamento.
- Remoção de partes instáveis.
- Desmontagem controlada.
- Demolição emergencial, quando legalmente permitida.

A emergência não deve apagar automaticamente o valor patrimonial ou o histórico do bem.

## 8.2. Reforma e restauração

Uma intervenção poderá ser permitida quando preservar os atributos relevantes do bem.

Exemplos:

- Recuperação de fachadas.
- Reparação de cobertura.
- Reforço estrutural.
- Recuperação de elementos originais.
- Tratamento de umidade.
- Substituição tecnicamente necessária de componentes.
- Adequação de instalações.

O sistema deverá distinguir uma intervenção de conservação de uma alteração que descaracterize o bem.

## 8.3. Ampliação

A ampliação poderá ser:

- Proibida.
- Permitida em áreas específicas.
- Permitida com limites de altura e volumetria.
- Permitida quando não prejudicar os atributos protegidos.
- Condicionada a avaliação especializada.

Não deve existir uma regra universal segundo a qual qualquer ampliação de bem histórico seja proibida.

## 8.4. Alterações de fachada

Podem existir restrições específicas sobre:

- Materiais.
- Esquadrias.
- Revestimentos.
- Ornamentação.
- Cores.
- Coberturas.
- Letreiros.
- Publicidade.
- Elementos técnicos visíveis.

O nível de proteção depende dos elementos identificados como relevantes.

## 8.5. Intervenções internas

A proteção interna deverá ser explicitamente definida.

Um edifício pode ter proteção externa sem que todos os ambientes internos estejam protegidos.

Quando houver proteção interna, o sistema poderá considerar:

- Escadarias.
- Salões.
- Elementos estruturais.
- Revestimentos.
- Mobiliário integrado.
- Organização espacial.
- Elementos decorativos.

A proteção não deverá ser presumida apenas a partir da designação externa.

## 8.6. Mudança de uso

Uma construção histórica pode receber novo uso, desde que a adaptação respeite os atributos protegidos e as regras aplicáveis.

Exemplos:

- Fábrica transformada em centro cultural.
- Estação antiga transformada em equipamento público.
- Residência histórica adaptada para uso institucional.
- Mercado antigo reativado para atividades comerciais.
- Edifício histórico adaptado para habitação.

A mudança de uso pertence ao processo de licenciamento e aos sistemas de ocupação correspondentes.

O Sistema 08 avalia sua compatibilidade patrimonial.

## 8.7. Conflito entre proteção patrimonial e obras públicas

Quando uma obra pública afeta um bem protegido, o processo deve identificar quatro elementos.

1. **Nível de proteção.** O Sistema 08 identifica o bem, os atributos protegidos e todos os regimes vigentes.
2. **Interesse público.** O proponente registra a finalidade da obra, os benefícios esperados e as consequências de adiá-la.
3. **Alternativas técnicas.** Comparar traçados, métodos de execução e medidas de preservação. Consultar os Sistemas 04 e 06 sobre efeitos operacionais e o Sistema 07 sobre impactos no entorno, quando pertinentes.
4. **Autorização excepcional.** Verificar se a intervenção exige exceção, se o regime a admite e qual autoridade pode concedê-la.

O pacote regional define autoridades, procedimentos e consequências. O interesse público, por si só, não dispensa a proteção. O Sistema 08 fornece as restrições. O [Sistema 05, §11.7](05-obras-e-licenciamento.md) registra a decisão da autoridade, a justificativa, as alternativas examinadas, as autorizações e as condicionantes. Se faltar autorização exigida, a intervenção incompatível não prossegue. Para risco imediato, consultar também a seção 8.1.2.

# 9. CONSERVAÇÃO, RESTAURAÇÃO E REABILITAÇÃO

O sistema deverá distinguir diferentes tipos de intervenção patrimonial.

| Tipo | Objetivo |
|---|---|
| Conservação | Manter as condições existentes e evitar deterioração |
| Manutenção | Executar cuidados periódicos e reparos necessários |
| Restauração | Recuperar características e valores patrimoniais |
| Reabilitação | Recuperar a capacidade de utilização de um bem |
| Adaptação | Ajustar o bem a um novo uso compatível |
| Reconstrução | Recriar elementos ou estruturas perdidas, quando justificado e permitido |
| Estabilização | Reduzir riscos imediatos de deterioração ou colapso |

Essas categorias não são intercambiáveis.

Uma reconstrução que imita visualmente um edifício antigo não equivale automaticamente à preservação da construção original.

## 9.1. Estado de conservação

O sistema poderá representar condições como:

- Excelente.
- Bom.
- Regular.
- Degradado.
- Muito degradado.
- Em risco.
- Parcialmente perdido.
- Irrecuperável, segundo avaliação aplicável.

Esses estados são categorias conceituais. Sua escala definitiva deverá ser configurável e fundamentada.

## 9.2. Deterioração

Possíveis fatores:

- Falta de manutenção.
- Infiltração.
- Umidade.
- Corrosão.
- Degradação de materiais.
- Alterações incompatíveis.
- Abandono.
- Poluição.
- Incêndios.
- Inundações.
- Instabilidade estrutural.
- Danos por obras próximas.

O Sistema 08 acompanha a condição patrimonial e os atributos afetados.

A simulação física da deterioração e os danos estruturais pertencem aos sistemas responsáveis pelo ciclo de vida e pelos riscos.

## 9.3. Perda de atributos

Uma intervenção pode preservar a construção fisicamente, mas eliminar características que justificam seu valor patrimonial.

Exemplos:

- Remoção de fachada original.
- Substituição de materiais característicos.
- Alteração de volumetria.
- Destruição de elementos internos protegidos.
- Descaracterização de um conjunto.
- Interrupção de uma relação paisagística.

O sistema deverá registrar quais atributos foram afetados e a gravidade da alteração.

# 10. ADAPTAÇÃO A NOVOS USOS

A preservação deve considerar a viabilidade de utilização dos bens.

Um edifício histórico sem uso pode se deteriorar. Um uso compatível pode ajudar a manter sua conservação.

O sistema deverá permitir avaliar:

- Compatibilidade funcional.
- Capacidade de adaptação.
- Necessidades de acessibilidade.
- Segurança.
- Instalações.
- Circulação.
- Exigências operacionais.
- Impactos sobre elementos protegidos.
- Viabilidade de manutenção.

## 10.1. Compatibilidade entre uso e patrimônio

Exemplos:

- Uma antiga estação pode receber uso cultural ou comercial.
- Uma residência histórica pode receber uso institucional.
- Uma fábrica pode ser adaptada para atividades criativas.
- Um edifício histórico pode receber habitação contemporânea.
- Um mercado tradicional pode manter seu uso original com instalações atualizadas.

O sistema não deverá definir uma lista universal de usos permitidos.

A compatibilidade depende das características do bem, do projeto e das regras regionais.

## 10.2. Acessibilidade e segurança

A adaptação deverá considerar as necessidades contemporâneas de acesso e segurança.

A preservação não deve ser utilizada como justificativa automática para excluir pessoas ou impedir melhorias.

O projeto deverá buscar soluções compatíveis com os atributos protegidos, considerando:

- Acesso físico.
- Circulação.
- Rotas de saída.
- Segurança contra incêndio.
- Instalações.
- Condições sanitárias.
- Acessibilidade universal.

Quando houver conflito entre exigências contemporâneas e elementos protegidos, o processo deverá identificar o conflito e permitir análise de alternativas.

## 10.3. Uso sem descaracterização

O sistema deverá reconhecer que uma adaptação pode preservar o valor patrimonial mesmo quando o uso original deixa de existir.

A continuidade funcional não exige necessariamente a manutenção da atividade original.

O que deve permanecer são os atributos relevantes definidos para o bem.

# 11. PATRIMÔNIO E DESENVOLVIMENTO URBANO

A preservação produz benefícios, custos e conflitos territoriais.

O sistema deverá permitir que o jogador compreenda esses efeitos sem assumir a responsabilidade pelos modelos econômicos ou de impacto.

## 11.1. Benefícios potenciais

- Continuidade da identidade urbana.
- Atração turística.
- Valorização cultural.
- Reutilização de estruturas existentes.
- Fortalecimento de atividades locais.
- Preservação de técnicas construtivas.
- Qualificação de espaços públicos.
- Continuidade de referências comunitárias.
- Redução de demolições e desperdício de materiais, quando aplicável.

Esses benefícios não são garantidos. Dependem do contexto e das políticas adotadas.

## 11.2. Custos e dificuldades

- Manutenção especializada.
- Materiais específicos.
- Restrições de intervenção.
- Adequações de segurança.
- Dificuldade de adaptação.
- Custos de restauração.
- Necessidade de estudos técnicos.
- Conflitos com projetos de infraestrutura.
- Restrições de aproveitamento imobiliário.

O sistema não deve presumir que todo bem protegido seja economicamente inviável.

## 11.3. Efeitos sobre o entorno

A proteção de um bem pode afetar:

- Desenvolvimento imobiliário.
- Valor do solo.
- Atividades comerciais.
- Turismo.
- Mobilidade.
- Uso do espaço público.
- Identidade de bairros.
- Distribuição de investimentos.

O Sistema 07 avalia os impactos territoriais dessas transformações.

O Sistema 09 representa os agentes e os efeitos sobre propriedade e atividade econômica.

O Sistema 08 fornece os dados de proteção e relevância patrimonial.

## 11.4. Gentrificação e pressão econômica

A valorização de uma área histórica pode produzir efeitos positivos e negativos.

Possíveis consequências:

- Atração de investimentos.
- Recuperação de edifícios.
- Aumento de atividade turística.
- Crescimento de comércio.
- Aumento de aluguéis.
- Pressão sobre moradores e atividades tradicionais.
- Substituição de usos.
- Perda de diversidade social.

O Sistema 08 não deve assumir que valorização imobiliária equivale a preservação bem-sucedida.

A continuidade da identidade patrimonial pode depender também da permanência das comunidades e atividades associadas ao lugar.

# 12. INCENTIVOS E INSTRUMENTOS DE PRESERVAÇÃO

O sistema deverá permitir que os pacotes regionais disponibilizem instrumentos de incentivo.

Exemplos conceituais:

- Subsídios de restauração.
- Créditos ou benefícios tributários.
- Empréstimos específicos.
- Fundos de preservação.
- Assistência técnica.
- Apoio a materiais e técnicas tradicionais.
- Programas de recuperação de fachadas.
- Transferência de direitos de desenvolvimento, quando aplicável.
- Aquisição pública de bens.
- Servidões de preservação.
- Parcerias público-privadas.

Esses instrumentos não devem ser implementados como regras universais do Core.

Sua existência, elegibilidade, condições e efeitos dependem do pacote regional.

## 12.1. Incentivos e responsabilidades

Um incentivo deverá registrar:

- Autoridade responsável.
- Beneficiário.
- Bem ou área atendida.
- Objetivo.
- Condições.
- Recursos disponíveis.
- Obrigações assumidas.
- Prazo.
- Critérios de acompanhamento.
- Consequências do descumprimento.

O recebimento de recursos não deve significar automaticamente que a intervenção foi executada ou que o patrimônio foi preservado.

## 12.2. Prioridade de investimento

O jogador poderá precisar escolher entre diferentes bens que necessitam de intervenção.

A prioridade poderá considerar:

- Relevância patrimonial.
- Estado de conservação.
- Risco de perda.
- Importância comunitária.
- Custo estimado.
- Viabilidade técnica.
- Disponibilidade de recursos.
- Potencial de reutilização.
- Urgência.

O sistema deverá evitar que uma pontuação única substitua a avaliação de cada contexto.

# 13. FISCALIZAÇÃO E DESCUMPRIMENTO

A proteção patrimonial deverá possuir mecanismos de acompanhamento.

## 13.1. Situações irregulares

Exemplos:

- Demolição sem autorização.
- Alteração incompatível de fachada.
- Remoção de elemento protegido.
- Ampliação não autorizada.
- Obra em área protegida sem análise exigida.
- Danos por intervenção vizinha.
- Abandono em desacordo com obrigações aplicáveis.
- Descumprimento de condicionantes.
- Destruição de vestígios arqueológicos.

## 13.2. Processo de fiscalização

Fluxo conceitual:

1. Identificação de possível irregularidade.
2. Abertura de ocorrência.
3. Verificação da proteção vigente.
4. Inspeção ou análise documental.
5. Registro de evidências.
6. Avaliação do dano ou da alteração.
7. Identificação dos responsáveis, conforme o Sistema 09 e as regras regionais.
8. Notificação.
9. Determinação de medidas corretivas ou sanções.
10. Acompanhamento.
11. Encerramento ou continuidade do procedimento.

## 13.3. Medidas possíveis

Conforme o pacote regional:

- Advertência.
- Notificação.
- Suspensão da obra.
- Embargo.
- Multa.
- Exigência de reparação.
- Restauração.
- Recuperação de elementos.
- Compensação.
- Revogação de autorização.
- Outras medidas administrativas ou judiciais.

O Sistema 08 registra as condições patrimoniais e os resultados de sua fiscalização.

O Sistema 05 administra os procedimentos de fiscalização de obras quando aplicáveis.

## 13.4. Irreversibilidade de perdas

A destruição de um bem patrimonial não deve ser tratada como simples redução temporária de um indicador.

A perda de uma construção histórica, de um conjunto ou de um elemento relevante pode ser irreversível.

Uma eventual reconstrução visual não deve restaurar automaticamente o valor patrimonial perdido.

O Sistema 11 deverá preservar a memória do bem e de sua destruição.

# 14. INTEGRAÇÃO COM OS DEMAIS SISTEMAS

## 14.1. Sistema 01 — Ciclo de vida das construções

O Sistema 01 mantém:

- Identidade física.
- Estado de existência.
- Footprint.
- Reforma.
- Ampliação.
- Demolição.
- Reconstrução.

O Sistema 08 fornece:

- Designação patrimonial.
- Elementos protegidos.
- Restrições de intervenção.
- Condições de conservação patrimonial.
- Requisitos específicos de preservação.

Uma construção protegida não deixa de obedecer ao ciclo de vida do Sistema 01.

A diferença é que suas operações físicas estarão sujeitas às restrições patrimoniais aplicáveis.

## 14.2. Sistema 02 — Gestão fundiária e parcelas

O Sistema 02 administra a identidade e a geometria fundiária.

O Sistema 08 fornece restrições que podem incidir sobre parcelas, áreas, conjuntos e entornos protegidos.

Operações de desmembramento, remembramento ou reparcelamento deverão identificar bens e áreas patrimoniais afetados.

Uma operação fundiária não deve apagar uma designação patrimonial.

**Prevalência da proteção patrimonial.** Nesta proposta, as restrições do Sistema 08 prevalecem sobre as regras internas de demolição dos Sistemas 01 e 02. Uma operação de lote, reforma ou reconstrução não pode demolir um bem oficialmente protegido sem autorização excepcional prevista no regime regional aplicável. A confirmação do jogador não substitui esse ato. O inventário, por si só, não confere proteção oficial.

Se mover um lote exigir demolir um bem protegido e a exceção não estiver autorizada, a operação inteira deve ser recusada ou revista antes da execução. O prédio não acompanha o lote e a validação não deixa alterações parciais. Uma exceção concedida não dispensa as demais verificações nem obriga a demolição.

Para bens não protegidos, vale a decisão D-01 (aprovada em 12/12/2026): preservação condicionada à compatibilidade em desmembramento, remembramento e reparcelamento ([Sistema 01, §4.2](01-ciclo-de-vida-das-construcoes.md); [Sistema 02, §7.3](02-gestao-fundiaria-e-parcelas.md)). Para bens protegidos, a preservação compatível é o caminho natural, e a demolição de um bem incompatível continua sujeita à autorização excepcional descrita acima. A preparação da consulta fundiária na Fase 3 (questão 27 do Sistema 02) antecede a oferta de dados patrimoniais na Fase 3+. Esta proposta preserva o Editor de precisão.

## 14.3. Sistema 03 — Lot Layout e implantação

O Sistema 03 organiza a ocupação espacial do lote.

O Sistema 08 fornece restrições sobre:

- Implantação.
- Altura.
- Volumetria.
- Relações visuais.
- Afastamentos.
- Áreas de proteção.
- Características de conjuntos históricos.

Uma sugestão automática de implantação deverá respeitar as regras patrimoniais disponíveis.

A existência de um footprint planejado não significa que a implantação esteja autorizada.

## 14.4. Sistema 04 — Mobilidade e transporte

O Sistema 04 representa a mobilidade operacional.

O Sistema 08 poderá fornecer informações sobre:

- Ruas históricas.
- Traçados protegidos.
- Pontes e estruturas históricas.
- Áreas de interesse patrimonial.
- Restrições a intervenções em espaços públicos.

O Sistema 04 continua responsável por circulação, demanda e operação dos transportes.

A preservação de uma rua histórica não define automaticamente sua capacidade ou política de circulação.

## 14.5. Sistema 05 — Obras e licenciamento

O Sistema 05 administra projetos, licenças, obras e fiscalização.

O Sistema 08 fornece:

- Restrições patrimoniais.
- Exigências de avaliação.
- Condições de intervenção.
- Necessidade de autorização patrimonial.
- Elementos que devem ser preservados.

O licenciamento deverá consultar o regime patrimonial aplicável antes de aprovar intervenções que afetem bens protegidos.

Uma autorização patrimonial e uma licença de construção são atos conceitualmente diferentes, mesmo quando o pacote regional permitir que sejam processados em conjunto.

## 14.6. Sistema 06 — Infraestrutura e serviços urbanos

O Sistema 06 representa redes e serviços.

O Sistema 08 poderá fornecer restrições sobre intervenções em áreas patrimoniais e estruturas históricas.

Exemplos:

- Instalação de redes em ruas históricas.
- Modernização de iluminação pública.
- Substituição de tubulações.
- Intervenções em pontes antigas.
- Instalação de equipamentos em fachadas protegidas.

O Sistema 06 permanece responsável pelo funcionamento das redes.

## 14.7. Sistema 07 — Impacto de vizinhança

O Sistema 07 avalia os efeitos territoriais.

O Sistema 08 fornece informações sobre bens, áreas e paisagens patrimoniais que podem atuar como receptores sensíveis.

Exemplos:

- Impacto visual de uma construção alta.
- Vibração de obras próximas a estruturas históricas.
- Alteração de paisagem.
- Pressão turística.
- Mudança de atividades em um centro histórico.
- Efeitos cumulativos sobre conjuntos protegidos.

O Sistema 07 calcula os impactos. O Sistema 08 determina os valores e regimes de proteção patrimonial.

## 14.8. Sistema 09 — Propriedade e agentes urbanos

O Sistema 09 representa titulares, proprietários, investidores, incorporadores e demais agentes.

O Sistema 08 registra a proteção patrimonial.

A propriedade de um bem não implica liberdade irrestrita de intervenção.

O proprietário também não deve ser presumido como responsável por todos os custos de preservação sem considerar os instrumentos e regras aplicáveis.

## 14.9. Sistema 10 — Riscos, desastres e recuperação

O Sistema 10 representa riscos, danos, resposta e recuperação.

O Sistema 08 fornece informações sobre a relevância patrimonial dos bens atingidos.

Após um desastre, a recuperação deverá considerar:

- Elementos patrimoniais perdidos.
- Possibilidades de estabilização.
- Restauração.
- Recuperação de materiais.
- Reconstrução permitida.
- Registro de danos irreversíveis.

Uma emergência não deve apagar automaticamente as obrigações de preservação.

## 14.10. Sistema 11 — Histórico e memória urbana

O Sistema 11 preserva o histórico consultável da cidade.

O Sistema 08 fornece informações sobre reconhecimento, proteção, intervenções e alterações patrimoniais.

O Sistema 11 deverá poder registrar:

- Data de construção.
- Reconhecimentos.
- Designações.
- Mudanças de proteção.
- Reformas.
- Restaurações.
- Danos.
- Demolições.
- Perdas de atributos.
- Reconstruções.
- Mudanças de uso.

O Sistema 08 não deve duplicar o arquivo histórico completo.

## 14.11. Sistema 12 — Eventos e integração

O Sistema 12 deverá permitir a comunicação desacoplada entre os sistemas.

Possíveis acontecimentos futuros:

- Bem identificado como potencialmente relevante.
- Inventário concluído.
- Bem oficialmente protegido.
- Regime de proteção alterado.
- Intervenção patrimonial proposta.
- Intervenção aprovada.
- Dano patrimonial identificado.
- Bem restaurado.
- Bem demolido.
- Proteção encerrada.

Esses nomes são exemplos conceituais, não contratos técnicos aprovados.

## 14.12. Sistema 13 — Simulação multiescala

O Sistema 13 define a resolução de representação e simulação.

O Sistema 08 poderá precisar de diferentes níveis de detalhe:

- Bens individuais com dados completos.
- Conjuntos históricos representados por indicadores agregados.
- Áreas patrimoniais com restrições territoriais.
- Paisagens e corredores visuais.
- Indicadores regionais de preservação.

A mudança de resolução não deve eliminar designações, restrições ou registros patrimoniais.

Um bem protegido não pode deixar de ser protegido apenas porque sua região está sendo simulada de forma agregada.

# 15. PACOTES REGIONAIS E VARIAÇÃO JURÍDICA

O Core deverá permanecer independente de países.

As categorias legais, autoridades, instrumentos, procedimentos e consequências jurídicas serão fornecidos pelos pacotes regionais.

O pacote USA deverá representar a diversidade institucional dos Estados Unidos sem presumir que todas as cidades e estados utilizem os mesmos instrumentos.

## 15.1. Referências institucionais dos Estados Unidos

O pacote poderá considerar estruturas como:

- National Register of Historic Places.
- National Historic Landmarks.
- State Registers of Historic Places.
- Local Historic Districts.
- Local Landmark Designations.
- Historic Preservation Commissions.
- State Historic Preservation Offices (SHPOs).
- Tribal Historic Preservation Offices (THPOs), quando aplicáveis.
- Easements e instrumentos de preservação.
- Historic Preservation Tax Incentives.
- Certified Local Governments.

Essas referências não devem ser tratadas como uma única hierarquia universal.

O National Register of Historic Places, por exemplo, é um instrumento federal de reconhecimento e não deve ser interpretado automaticamente como uma proibição geral de demolição em propriedade privada.

As consequências dependem do instrumento, da autoridade, da propriedade, do financiamento, das permissões e das leis aplicáveis.

## 15.2. Variação estadual e local

O pacote deverá permitir que estados e governos locais tenham:

- Critérios diferentes de reconhecimento.
- Processos próprios de designação.
- Diferentes níveis de proteção.
- Comissões e autoridades específicas.
- Procedimentos de revisão.
- Incentivos distintos.
- Regras sobre demolição e alteração.
- Relações próprias entre proteção local, estadual e federal.

O Core não deve codificar uma legislação americana única.

## 15.3. Relações com povos indígenas e patrimônio tribal

O sistema deverá permitir reconhecer territórios, lugares, estruturas e elementos de importância para povos indígenas e comunidades tribais.

O pacote regional deverá respeitar as autoridades, competências e procedimentos aplicáveis.

Não se deve tratar todo patrimônio indígena como simples objeto turístico ou como propriedade municipal.

Informações sensíveis sobre localização de sítios, práticas ou elementos culturais poderão exigir restrições de acesso e divulgação, conforme as regras aplicáveis.

## 15.4. Proteção e confidencialidade

Nem todas as informações patrimoniais devem ser públicas.

Alguns dados arqueológicos ou culturais podem exigir acesso restrito para evitar vandalismo, saque ou exploração indevida.

O sistema deverá distinguir:

- Informação pública.
- Informação administrativa.
- Informação técnica restrita.
- Informação sensível protegida.

O modelo de permissões e divulgação deverá ser compatível com o pacote regional.

# 16. INTERFACE E EXPERIÊNCIA DO JOGADOR

A preservação deverá ser compreensível e visualmente identificável.

O jogador não deve precisar conhecer legislação patrimonial para compreender por que determinada intervenção está condicionada.

## 16.1. Identificação no mapa

O jogador poderá visualizar:

- Bens protegidos.
- Bens inventariados.
- Áreas históricas.
- Entornos protegidos.
- Sítios arqueológicos.
- Paisagens culturais.
- Elementos em risco.
- Intervenções pendentes.

As categorias devem possuir identificação visual distinta.

A apresentação não deve confundir inventário preliminar com proteção legal.

## 16.2. Ficha patrimonial

Ao selecionar um bem, a interface poderá apresentar:

- Nome.
- Categoria.
- Período.
- Localização.
- Descrição.
- Valores reconhecidos.
- Elementos protegidos.
- Autoridade responsável.
- Regime vigente.
- Estado de conservação.
- Intervenções realizadas.
- Restrições aplicáveis.
- Fontes e evidências disponíveis.

## 16.3. Prévia de intervenção

Ao propor uma obra em área protegida, o jogador deverá receber informações sobre:

- Bem ou conjunto afetado.
- Regime de proteção.
- Elementos que podem ser afetados.
- Restrições aplicáveis.
- Necessidade de autorização adicional.
- Alternativas compatíveis.
- Consequências de não conformidade.

## 16.4. Explicabilidade

Uma restrição deverá indicar sua origem.

Exemplo:

"Ampliação não permitida: o projeto ultrapassa a altura máxima estabelecida para a área histórica protegida."

Ou:

"Intervenção condicionada: a fachada principal está protegida. A proposta altera esquadrias identificadas no inventário."

O sistema deverá distinguir:

- Regra violada.
- Autorização necessária.
- Informação insuficiente.
- Regra não aplicável.
- Regra indisponível no pacote regional.

A ausência de dados não deve ser apresentada como aprovação.

# 17. DADOS E MODELO CONCEITUAL

Os conceitos abaixo organizam o domínio. Não determinam classes, interfaces, tabelas ou APIs definitivas.

| Conceito | Responsabilidade |
|---|---|
| `HeritageAsset` | Bem ou elemento de interesse patrimonial |
| `HeritageInventoryRecord` | Registro de inventário e levantamento |
| `HeritageAssessment` | Avaliação dos valores e atributos patrimoniais |
| `HeritageValue` | Dimensão de valor reconhecida |
| `HeritageDesignation` | Ato ou condição formal de reconhecimento/proteção |
| `ProtectionRegime` | Regras aplicáveis ao bem ou área |
| `ProtectedArea` | Área submetida a proteção patrimonial |
| `HeritageAttribute` | Característica relevante que deve ser preservada |
| `HeritageEvidence` | Fonte documental, técnica ou comunitária |
| `ConservationAssessment` | Avaliação de condição e conservação |
| `HeritageIntervention` | Intervenção patrimonial proposta ou realizada |
| `HeritageRestriction` | Restrição aplicável a uma intervenção |
| `HeritageIncentive` | Instrumento de apoio à preservação |
| `HeritageInspection` | Registro de inspeção ou fiscalização |
| `HeritageRelationship` | Relação entre bens, conjuntos, áreas e paisagens |

Os nomes são propostas conceituais. O modelo final deverá ser compatibilizado com as entidades já existentes no Core.

## 17.1. Identidade e vínculos

Um bem patrimonial deverá possuir identidade própria, distinta da construção física quando necessário.

Exemplos:

- Um edifício pode possuir um `BuildingId` e um identificador patrimonial.
- Um conjunto histórico pode abranger várias construções.
- Uma paisagem pode abranger áreas, construções e elementos naturais.
- Um sítio arqueológico pode existir sem construção ativa.
- Um bem pode permanecer historicamente relevante após sua demolição.

A identidade patrimonial não deverá depender exclusivamente da existência de uma construção.

## 17.2. Designações e versões

As designações deverão preservar sua origem e evolução.

Uma alteração de proteção não deve apagar a designação anterior.

O sistema deverá conseguir identificar:

- Autoridade responsável.
- Instrumento.
- Data de início.
- Vigência.
- Área abrangida.
- Elementos protegidos.
- Condições.
- Revisões.
- Encerramento, quando aplicável.

## 17.3. Regras regionais

O Core deverá interpretar condições patrimoniais genéricas.

O pacote regional fornecerá:

- Tipos de designação.
- Autoridades competentes.
- Critérios de reconhecimento.
- Restrições.
- Procedimentos.
- Exceções.
- Incentivos.
- Regras de fiscalização.
- Requisitos documentais.

Não se deve implementar regras legais nacionais diretamente no domínio central.

# 18. INTEGRIDADE, CONSISTÊNCIA E INVARIANTES

O Sistema 08 deverá respeitar os seguintes princípios:

1. Inventário não significa automaticamente proteção legal.
2. Reconhecimento patrimonial não equivale necessariamente a designação oficial.
3. Uma designação deverá identificar sua autoridade e origem.
4. Um bem pode possuir várias designações e regimes de proteção.
5. A proteção não depende necessariamente de uma construção ativa.
6. Um conjunto patrimonial pode abranger vários bens e parcelas.
7. A proteção de entorno não deve ser reduzida a um raio universal.
8. As restrições devem identificar os atributos que justificam sua aplicação.
9. A idade de uma construção não comprova, isoladamente, valor patrimonial.
10. A ausência de informação não significa ausência de valor.
11. O Sistema 08 não cria, reforma ou demole construções.
12. O Sistema 01 continua responsável pelo ciclo de vida físico.
13. O Sistema 05 continua responsável pelo licenciamento e execução de obras.
14. Uma intervenção deverá consultar todos os regimes aplicáveis.
15. Uma proteção não poderá ser removida silenciosamente por operações fundiárias.
16. A mudança de uso não significa automaticamente perda de valor patrimonial.
17. A reconstrução visual não restaura automaticamente a autenticidade de um bem perdido.
18. Danos e perdas patrimoniais deverão permanecer consultáveis.
19. A simulação agregada não poderá eliminar restrições patrimoniais vigentes.
20. A proteção de um bem não deve ser apresentada como garantia de conservação física.
21. A informação sensível deverá respeitar as regras de acesso e divulgação.
22. Uma regra indisponível no pacote regional não deverá ser tratada como inexistente ou aprovada.

# 19. EVOLUÇÃO POR FASES

O Sistema 08 está previsto para a Fase 3+ no catálogo.

A divisão abaixo é uma proposta de organização, não autorização para antecipar implementação.

| Etapa | Capacidade proposta |
|---|---|
| Fase 1 | Nenhuma capacidade patrimonial adicional no Editor de precisão. Preservar seu escopo. |
| Fase 2 | Manter compatibilidade arquitetural entre construção, implantação, geometria e futuras restrições patrimoniais, sem reservar campos no Core (D-04b). Não implementar o sistema completo. |
| Fase 3 | Preparar contratos de integração com licenciamento, impacto de vizinhança e dados territoriais, conforme as dependências reais. |
| Fase 3+ | Inventário, designações, regimes de proteção, restrições básicas, visualização no mapa e consulta de bens protegidos. |
| Fase 4 | Avaliar integração mais profunda com infraestrutura subterrânea, intervenções físicas e estruturas históricas. |
| Fase 5 | Evoluir conservação, incentivos, fiscalização, memória patrimonial e relações com atividades e agentes urbanos. |
| Fase 5+ | Avaliar paisagens complexas, patrimônio cultural associado a comunidades, arqueologia aprofundada e efeitos regionais. |

A ordem definitiva dependerá da maturidade dos sistemas relacionados e das prioridades do produto.

## 19.0. Preparação da Fase 2

> **Decisão D-04b (aprovada em 12/12/2026, revisão integrada): nenhum campo patrimonial é reservado no Core durante a Fase 2.**
>
> - Os campos listados em 19.0.1 **não devem ser adicionados** ao Core na Fase 2.
> - Não existem valores padrão (`null`, listas vazias) para campos que não existem.
> - A incorporação futura depende de um novo modelo de dados do Sistema 08, aprovado antes da implementação.
> - O Sistema 08 apresenta seu contrato de integração (consultas, vínculos e versões) antes de qualquer integração com os Sistemas 01, 02 e 03.

### 19.0.1 Proposta original (não adotada)

Registro histórico. A proposta abaixo foi **rejeitada** pela decisão D-04b e não deve orientar implementação.

| Campo que havia sido proposto | Tipo proposto | Motivo da rejeição |
|---|---|---|
| `Building.HeritageDesignationId` | `long?` | Uma referência singular não representa os regimes simultâneos das seções 7.5 e 17.2 |
| `LotLayout.HeritageRestrictions` | `List<HeritageRestrictionId>` | Restrições podem ser consultadas no domínio responsável em vez de copiadas para o layout |
| `Lot.HeritageAreaIds` | `List<HeritageAreaId>` | Áreas de proteção exigem relações espaciais e temporais próprias, independentes de construção ativa |

### 19.0.2 Requisitos para o futuro modelo de dados

O modelo que o Sistema 08 apresentar deverá:

- permitir consultar o conjunto completo de regimes por bem e por área, sem perder autoridades, vigências ou versões;
- representar proteção territorial sem edificação ativa;
- distinguir consulta concluída sem restrições de dados indisponíveis (ausência de dado não comprova ausência de proteção nem autoriza intervenção);
- prever revalidação após alteração de designação, lote ou implantação e na migração de saves;
- preservar a memória do bem quando um vínculo físico deixar de existir;
- respeitar a [matriz de propriedade de dados](../referencias/matriz-de-propriedade-de-dados.md): cada sistema mantém a integridade de sua entidade e o Sistema 08 mantém designações e restrições de origem.

## 19.1. Escopo mínimo futuro

Uma primeira implementação patrimonial deverá demonstrar:

1. Cadastro de um bem.
2. Identificação de seus valores e atributos.
3. Registro de inventário.
4. Designação de proteção.
5. Aplicação de restrições.
6. Consulta visual no mapa.
7. Integração com a validação de uma intervenção.
8. Preservação dos dados após salvar e carregar.

O sistema não precisa começar com uma simulação histórica completa, arqueologia avançada ou economia da preservação.

# 20. CRITÉRIOS DE ACEITE FUTUROS

Uma implementação futura deverá demonstrar:

- Um edifício pode ser inventariado sem ser oficialmente protegido.
- Um bem pode ser protegido sem depender de uma construção ativa.
- Um conjunto histórico pode abranger várias construções.
- Uma área protegida pode possuir geometria própria.
- Uma designação identifica sua autoridade e instrumento.
- Um bem pode possuir mais de um regime de proteção.
- Uma intervenção identifica os regimes aplicáveis.
- Uma demolição incompatível com a proteção não é autorizada silenciosamente.
- Uma obra condicionada apresenta as exigências patrimoniais.
- Uma construção pode receber novo uso quando compatível.
- A proteção de fachada não implica automaticamente proteção integral dos interiores.
- A proteção do entorno não utiliza um raio universal obrigatório.
- A perda física de um bem não apaga seu registro patrimonial.
- A alteração de uma designação preserva seu histórico.
- Informações sensíveis podem possuir acesso restrito.
- A indisponibilidade de regras não é confundida com autorização.
- O pacote regional pode fornecer regras sem modificar o Core.
- A simulação em escala agregada preserva as restrições patrimoniais relevantes.

# 21. QUESTÕES EM ABERTO

A coluna **Fase** propõe quando tratar cada questão. A Fase 3+ reúne contratos e proteção básica, a Fase 4 concentra interferências físicas e subterrâneas, e a Fase 5+ reúne o detalhamento social, econômico, histórico e multiescala. A classificação orienta a revisão e não altera o cronograma oficial. A questão 16 depende do relevo real da Fase 3.5+ quando a topografia afetar a visibilidade.

## 21.1. Produto e classificação

| Nº | Questão | Fase |
|---:|---|---|
| 1 | Quais categorias patrimoniais estarão disponíveis na primeira implementação? | Fase 3+ |
| 2 | Como o jogo diferencia relevância histórica, arquitetônica, cultural e social? | Fase 3+ |
| 3 | Como representar bens cujo valor decorre principalmente da relação com a comunidade? | Fase 5+ |
| 4 | Como representar patrimônio cultural imaterial sem duplicar os sistemas sociais e de memória? | Fase 5+ |
| 5 | Como lidar com bens cuja relevância é contestada? | Fase 5+ |
| 6 | Como representar informações históricas incompletas ou contraditórias? | Fase 3+ |
| 7 | Quais atributos são essenciais para caracterizar cada categoria? | Fase 3+ |

## 21.2. Reconhecimento e proteção

| Nº | Questão | Fase |
|---:|---|---|
| 8 | Quais autoridades poderão reconhecer e proteger bens? | Fase 3+ |
| 9 | Como representar designações municipais, estaduais, federais e tribais? | Fase 3+ |
| 10 | Como resolver conflitos entre diferentes regimes? | Fase 3+ |
| 11 | Como representar propostas de designação ainda não concluídas? | Fase 3+ |
| 12 | A proteção poderá ser temporária? | Fase 3+ |
| 13 | Como revisar, alterar ou encerrar uma designação? | Fase 3+ |
| 14 | Como representar bens protegidos por instrumentos diferentes dentro de uma mesma área? | Fase 3+ |

## 21.3. Restrições e intervenções

| Nº | Questão | Fase |
|---:|---|---|
| 15 | Como representar restrições sobre fachada, interior, estrutura e volumetria separadamente? | Fase 3+ |
| 16 | Como definir áreas de entorno e corredores visuais? | Fase 3+ |
| 17 | Como avaliar intervenções que afetam vários bens simultaneamente? | Fase 3+ |
| 18 | Como representar demolições excepcionais? | Fase 3+ |
| 19 | Como tratar descobertas arqueológicas durante obras? | Fase 4 |
| 20 | Como resolver conflitos entre acessibilidade, segurança e preservação? | Fase 4 |
| 21 | Como avaliar intervenções contemporâneas em conjuntos históricos? | Fase 5+ |

## 21.4. Conservação e economia

| Nº | Questão | Fase |
|---:|---|---|
| 22 | Como representar a condição física de um bem sem duplicar o Sistema 01? | Fase 5+ |
| 23 | Como priorizar intervenções em bens deteriorados? | Fase 5+ |
| 24 | Quais incentivos estarão disponíveis no pacote USA? | Fase 5+ |
| 25 | Como representar os custos adicionais de conservação? | Fase 5+ |
| 26 | Como avaliar a viabilidade de novos usos? | Fase 5+ |
| 27 | Como evitar que o turismo seja tratado como benefício automático? | Fase 5+ |
| 28 | Como representar a permanência de atividades tradicionais em áreas valorizadas? | Fase 5+ |

## 21.5. Dados, desempenho e interface

| Nº | Questão | Fase |
|---:|---|---|
| 29 | Como representar conjuntos patrimoniais extensos sem avaliar individualmente cada elemento a cada atualização? | Fase 5+ |
| 30 | Como versionar inventários, avaliações e designações? | Fase 3+ |
| 31 | Quais informações deverão ser públicas ou restritas? | Fase 3+ |
| 32 | Como representar a incerteza e a qualidade das fontes? | Fase 3+ |
| 33 | Como consultar regras patrimoniais de forma eficiente durante a validação de projetos? | Fase 3+ |
| 34 | Como preservar coerência entre escalas detalhadas e agregadas? | Fase 5+ |
| 35 | Como migrar dados quando o pacote regional atualizar critérios ou instrumentos? | Fase 3+ |

# 22. DIRETRIZ FINAL

O Sistema 08 deverá proteger a continuidade histórica e cultural da cidade sem transformar a preservação em uma proibição genérica de mudança.

Seu papel é reconhecer os valores patrimoniais, identificar o que precisa ser preservado, estabelecer as restrições aplicáveis e permitir que os demais sistemas considerem essas condições em suas decisões.

O Sistema 01 mantém a existência física das construções. O Sistema 05 administra as obras e autorizações. O Sistema 07 avalia os efeitos sobre o entorno. O Sistema 09 representa os agentes e a propriedade. O Sistema 10 trata dos riscos e danos. O Sistema 11 preserva a memória histórica.

O Sistema 08 conecta esses domínios a uma responsabilidade própria: garantir que o desenvolvimento urbano considere aquilo que torna cada lugar historicamente significativo.

**A cidade deve poder evoluir sem perder, por descuido ou ausência de informação, elementos que não podem ser substituídos depois de destruídos.**
