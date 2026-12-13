# URBANWORKS — SISTEMA 09: PROPRIEDADE E AGENTES URBANOS

> **Base Unity.** Este documento define o domínio e mantém seu status de aprovação. Consulte o [plano operacional](../plano-operacional-de-desenvolvimento.md) para verificar o que existe em código. Nomes de tipos e operações aqui descrevem o modelo pretendido.

**Caminho:** `docs/sistemas/09-propriedade-e-agentes-urbanos.md`
**Sistema:** 09 — Propriedade e agentes urbanos
**Status:** Proposta de documento mestre — sujeita a revisão e aprovação.
**Fase prevista:** 3–5
**Prioridade:** Baixa, conforme o catálogo dos sistemas.
**Escopo:** Titularidade, direitos sobre imóveis, relações contratuais, agentes urbanos, interesses, responsabilidades e transformações da propriedade.
**Natureza:** Diretriz de produto e arquitetura de longo prazo; não autoriza implementação antecipada.
**Pacote regional ativo no Early Access:** USA.

---

# 1. IDENTIDADE E PROPÓSITO

O Sistema 09 — Propriedade e Agentes Urbanos — representa quem possui, utiliza, administra, controla, investe, aluga, financia ou mantém relações jurídicas e econômicas com os imóveis e demais elementos do território.

Uma cidade não é composta apenas por lotes, construções, vias e infraestrutura.

Cada imóvel pode envolver diferentes pessoas, empresas, instituições e governos, com direitos, interesses e responsabilidades que nem sempre pertencem ao mesmo agente.

Uma construção pode pertencer a uma empresa, estar alugada para outra, ser utilizada por dezenas de pessoas, possuir financiamento bancário e estar sujeita a uma servidão ou restrição administrativa.

Uma parcela pode ter vários titulares. Um edifício pode possuir unidades com proprietários diferentes. Uma propriedade pública pode ser administrada por uma entidade distinta daquela que a utiliza.

O sistema deve permitir que o jogador compreenda:

- Quem possui determinado imóvel.
- Quem possui direitos sobre ele.
- Quem utiliza ou ocupa o imóvel.
- Quem administra sua operação.
- Quem recebe receitas relacionadas à propriedade.
- Quem possui obrigações contratuais.
- Quem financia ou investe no imóvel.
- Quais direitos limitam ou condicionam sua utilização.
- Como uma propriedade pode ser transferida, dividida ou compartilhada.
- Como decisões públicas afetam proprietários e ocupantes.
- Como diferentes agentes reagem às transformações da cidade.

**Princípio central: propriedade, posse, uso, ocupação, administração e responsabilidade são relações distintas e não devem ser representadas como uma única entidade ou atributo.**

O sistema deverá representar uma cidade na qual os agentes possuem interesses próprios, recursos limitados, direitos, obrigações e diferentes capacidades de influência.

O jogador não deve poder tratar todo imóvel como se fosse propriedade municipal ou como se qualquer intervenção pública pudesse alterar livremente os direitos de terceiros.

Da mesma forma, a existência de propriedade privada não deve impedir automaticamente todas as políticas e intervenções públicas. O sistema deverá representar os instrumentos, procedimentos, competências e limites aplicáveis.

# 2. OBJETIVOS DO SISTEMA

O Sistema 09 deverá:

1. Representar a titularidade de imóveis e propriedades.
2. Diferenciar propriedade, posse, ocupação, uso e administração.
3. Representar múltiplos titulares e diferentes formas de propriedade.
4. Representar direitos reais, servidões, restrições e obrigações vinculadas aos imóveis.
5. Representar relações de locação, arrendamento e outros contratos de uso.
6. Representar agentes individuais, empresas, organizações e entidades públicas.
7. Permitir que agentes possuam interesses e objetivos distintos.
8. Representar aquisições, alienações, transferências e sucessões de titularidade.
9. Integrar propriedade com parcelamento, construções e unidades imobiliárias.
10. Representar investimentos e decisões imobiliárias.
11. Permitir negociações, aquisições voluntárias e instrumentos de aquisição compulsória quando legalmente aplicáveis.
12. Representar relações entre proprietários, locatários, ocupantes e administradores.
13. Permitir que intervenções urbanas identifiquem agentes e direitos afetados.
14. Representar conflitos, negociações, inadimplência e descumprimento contratual quando a simulação correspondente existir.
15. Preservar a continuidade dos direitos e das relações durante transformações territoriais.
16. Permitir a evolução de agentes e estruturas de propriedade ao longo do tempo.
17. Integrar os efeitos econômicos, sociais e políticos aos sistemas responsáveis por esses domínios.

# 3. ESCOPO E FRONTEIRAS

## 3.1. O que pertence ao Sistema 09

- Identidade dos agentes relacionados ao território.
- Titularidade de imóveis.
- Relações de copropriedade.
- Participações e frações de propriedade.
- Propriedade pública e privada.
- Propriedade institucional e empresarial.
- Propriedade condominial.
- Direitos de uso e ocupação.
- Locação e arrendamento.
- Administração de imóveis.
- Direitos e obrigações vinculados a propriedades.
- Servidões e direitos de passagem, em integração com o Sistema 02.
- Hipotecas, garantias e gravames, quando aplicáveis.
- Transferências de titularidade.
- Aquisições e alienações.
- Relações entre proprietários, investidores, administradores e ocupantes.
- Agentes imobiliários e incorporadores.
- Decisões e estratégias dos agentes.
- Negociação e aquisição de imóveis.
- Identificação de agentes afetados por intervenções urbanas.
- Relações patrimoniais e imobiliárias de entidades públicas.
- Histórico de relações de propriedade, em integração com o Sistema 11.

## 3.2. O que não pertence diretamente ao Sistema 09

| Tema | Sistema responsável |
|---|---|
| Geometria e identidade fundiária | Sistema 02 |
| Ciclo de vida físico das construções | Sistema 01 |
| Implantação e organização espacial | Sistema 03 |
| Mobilidade e transporte | Sistema 04 |
| Projetos, licenças e execução de obras | Sistema 05 |
| Redes e serviços urbanos | Sistema 06 |
| Avaliação de impactos de vizinhança | Sistema 07 |
| Proteção e restrições patrimoniais | Sistema 08 |
| Riscos, desastres e recuperação | Sistema 10 |
| Histórico e memória urbana | Sistema 11 |
| Eventos e integração entre sistemas | Sistema 12 |
| Simulação multiescala | Sistema 13 |

O Sistema 09 representa quem possui direitos, interesses e responsabilidades.

Não deve assumir a geometria fundiária, o ciclo de vida físico das construções, a simulação completa da economia ou a administração pública.

## 3.3. Propriedade não é geometria

O Sistema 02 administra parcelas e suas relações fundiárias.

O Sistema 09 representa os agentes e os direitos associados a essas unidades.

Uma parcela não é o proprietário. Seu identificador não deve depender do nome de uma pessoa ou empresa.

A alteração dos limites de uma parcela pode afetar as relações de propriedade, mas não deve transferir automaticamente os direitos para outro agente.

O sistema deverá receber informações sobre operações fundiárias e reconciliar as relações correspondentes.

## 3.4. Propriedade não é construção

O Sistema 01 representa a existência física da construção.

O Sistema 09 representa a titularidade e as relações jurídicas ou econômicas associadas a ela, quando essas relações forem distintas da propriedade do terreno.

O proprietário de um terreno não deve ser presumido como proprietário de todas as construções, unidades ou estruturas associadas a ele sem considerar as regras regionais.

O pacote regional poderá definir situações como propriedade separada de unidades, direitos de superfície, leasehold e outros instrumentos.

## 3.5. Propriedade não é ocupação

O Sistema 09 representa direitos e relações sobre imóveis.

Ocupação representa quem efetivamente utiliza as unidades ou espaços.

Uma pessoa pode:

- Ser proprietária e morar no imóvel.
- Ser proprietária e alugar o imóvel.
- Ser locatária e morar no imóvel.
- Ocupar um imóvel sem possuir título de propriedade.
- Administrar um imóvel pertencente a terceiros.
- Utilizar um espaço comercial sem ser seu proprietário.

O Sistema 09 não deve inferir ocupação a partir da titularidade.

## 3.6. Propriedade não é economia

O sistema registra relações patrimoniais e informações necessárias às decisões imobiliárias.

A simulação de preços, renda, produção, emprego, crédito, consumo e mercado de trabalho deverá pertencer aos domínios econômicos correspondentes.

O Sistema 09 pode fornecer informações de titularidade, contratos e ativos para esses domínios, mas não deverá implementar um modelo econômico paralelo.

## 3.7. Propriedade não é governança

Uma entidade pública pode ser proprietária de um imóvel, administradora de um serviço ou autoridade competente sobre determinada área.

Essas funções não são equivalentes.

O Sistema 09 representa as relações patrimoniais das entidades públicas.

A governança transversal representa competências, decisões institucionais, mandatos e relações entre governos.

# 4. CONCEITOS FUNDAMENTAIS

## 4.1. Agente urbano

É uma pessoa, organização, empresa ou entidade institucional que possui direitos, responsabilidades, interesses ou participação nas transformações do território.

Exemplos:

- Pessoa física.
- Família ou domicílio, quando a modelagem permitir.
- Empresa.
- Incorporadora.
- Proprietário institucional.
- Associação.
- Cooperativa.
- Organização sem fins lucrativos.
- Governo.
- Agência pública.
- Entidade de administração imobiliária.
- Instituição financeira.

Um agente pode atuar em diferentes papéis simultaneamente.

## 4.2. Propriedade

Representa o conjunto de direitos reconhecidos sobre um bem ou imóvel, conforme o regime jurídico aplicável.

A propriedade não deve ser tratada como simples atributo textual associado a um lote.

Deverá possuir relações identificáveis entre:

- Titular ou titulares.
- Bem ou imóvel.
- Natureza do direito.
- Participação.
- Origem.
- Vigência.
- Restrições.
- Obrigações.
- Instrumento de comprovação, quando disponível.

## 4.3. Titularidade

Representa a relação pela qual um agente é reconhecido como titular de determinado direito.

Um imóvel pode possuir:

- Um único titular.
- Vários coproprietários.
- Participações diferentes entre titulares.
- Titularidade compartilhada por entidade.
- Titularidade pública.
- Direitos distintos distribuídos entre agentes diferentes.

O sistema deverá suportar essas possibilidades sem exigir que todas sejam implementadas na primeira fase.

## 4.4. Posse

Representa uma situação de controle ou ocupação de fato ou de direito sobre um bem, conforme a legislação regional.

Posse e propriedade não são necessariamente equivalentes.

Uma pessoa pode exercer posse sem ser proprietária.

A natureza jurídica da posse, seus efeitos e sua proteção deverão ser definidos pelo pacote regional.

O Core não deverá impor uma interpretação jurídica universal.

## 4.5. Uso

Representa a finalidade ou atividade exercida em determinado imóvel ou espaço.

Exemplos:

- Residencial.
- Comercial.
- Industrial.
- Institucional.
- Público.
- Recreativo.
- Misto.

O uso efetivo é diferente da propriedade e da ocupação.

## 4.6. Ocupação

Representa a presença e utilização efetiva de pessoas, organizações ou atividades em uma unidade ou construção.

Uma unidade pode estar:

- Ocupada pelo proprietário.
- Ocupada por locatário.
- Ocupada por organização.
- Vazia e disponível.
- Vazia e indisponível.
- Temporariamente desocupada.
- Ocupada irregularmente, conforme o modelo regional.

A disponibilidade física e a situação jurídica deverão ser representadas separadamente.

## 4.7. Administração imobiliária

Representa a responsabilidade operacional pela gestão de um imóvel.

O administrador pode ser:

- O proprietário.
- Uma empresa especializada.
- Uma associação condominial.
- Uma entidade pública.
- Um agente contratado.

Administrar um imóvel não transfere automaticamente sua titularidade.

## 4.8. Direito imobiliário

Representa uma relação jurídica ou econômica reconhecida sobre um imóvel.

Exemplos:

- Propriedade.
- Copropriedade.
- Leasehold.
- Servidão.
- Direito de passagem.
- Usufruto ou instrumento equivalente, quando aplicável.
- Direito de superfície.
- Hipoteca.
- Garantia real.
- Restrição de uso.
- Direito de desenvolvimento transferível, quando previsto regionalmente.

O sistema deverá permitir diferentes tipos de direito sem presumir que todos existem em todas as jurisdições.

# 5. CATEGORIAS DE AGENTES

## 5.1. Pessoas físicas

Representam indivíduos que possuem, utilizam, administram ou mantêm relações com imóveis.

Podem atuar como:

- Proprietários.
- Coproprietários.
- Locatários.
- Arrendatários.
- Investidores.
- Empresários.
- Administradores.
- Herdeiros.
- Beneficiários.
- Representantes legais.

A modelagem de identidade individual, família, domicílio, renda e relações pessoais deverá respeitar o planejamento do Sistema 13 e dos domínios sociais correspondentes.

Não se deve criar um sistema demográfico paralelo.

## 5.2. Empresas e organizações

Representam entidades com personalidade ou estrutura organizacional própria, conforme o pacote regional.

Exemplos:

- Empresas comerciais.
- Indústrias.
- Incorporadoras.
- Construtoras.
- Administradoras imobiliárias.
- Fundos imobiliários.
- Cooperativas.
- Associações.
- Organizações sem fins lucrativos.

Uma empresa pode possuir imóveis, administrar imóveis de terceiros, ocupar espaços ou investir em empreendimentos.

Esses papéis devem ser registrados separadamente.

## 5.3. Entidades públicas

Representam governos, departamentos, agências e instituições públicas que possuem ou administram propriedades.

Exemplos:

- Governo municipal.
- Governo estadual.
- Governo federal.
- Distrito público.
- Agência de transporte.
- Autoridade de habitação.
- Agência de infraestrutura.
- Instituição pública.

A entidade pública poderá ser proprietária, administradora, ocupante ou responsável por um imóvel.

A titularidade pública não significa necessariamente que o imóvel esteja disponível para qualquer finalidade governamental.

## 5.4. Instituições financeiras

Podem participar de relações imobiliárias por meio de:

- Financiamento.
- Hipoteca.
- Garantias.
- Crédito para aquisição.
- Crédito para desenvolvimento.
- Execução de garantias.
- Reestruturação de dívidas.

O sistema deverá representar a relação com o imóvel e o agente credor sem transformar o Sistema 09 em um simulador bancário completo.

## 5.5. Associações e entidades coletivas

Podem representar:

- Associações de moradores.
- Condomínios.
- Cooperativas habitacionais.
- Associações de proprietários.
- Entidades de preservação.
- Organizações comunitárias.
- Organizações de gestão territorial.

A existência de uma associação não significa que ela seja proprietária dos imóveis de seus integrantes.

Sua autoridade depende da natureza jurídica, dos contratos e das regras regionais.

# 6. FORMAS DE PROPRIEDADE

O sistema deverá permitir diferentes configurações de titularidade.

## 6.1. Propriedade individual

Um único agente detém a propriedade reconhecida do imóvel.

O imóvel poderá estar ocupado, alugado, administrado por terceiros ou vazio.

## 6.2. Copropriedade

Dois ou mais agentes possuem participações ou direitos sobre o mesmo imóvel.

O sistema deverá registrar:

- Titulares.
- Frações ou participações.
- Natureza do direito.
- Regras de decisão, quando aplicáveis.
- Obrigações.
- Restrições.
- Instrumento de origem.

A participação de cada agente não deverá ser presumida como igual.

## 6.3. Propriedade condominial

Representa uma estrutura em que unidades individuais e áreas comuns possuem regimes de propriedade e administração relacionados.

Exemplos:

- Condomínio residencial.
- Condomínio comercial.
- Condomínio de uso misto.
- Condomínio de unidades independentes.

O sistema deverá permitir distinguir:

- Unidade individual.
- Áreas comuns.
- Participação nas áreas comuns.
- Associação ou entidade administradora.
- Obrigações coletivas.
- Regras de utilização.

O modelo jurídico específico depende do pacote regional.

## 6.4. Propriedade pública

Representa imóveis pertencentes a entidades públicas.

Poderá incluir:

- Terrenos públicos.
- Edifícios administrativos.
- Escolas.
- Hospitais.
- Parques.
- Instalações de infraestrutura.
- Áreas institucionais.
- Imóveis adquiridos para projetos futuros.

A propriedade pública deverá identificar qual entidade detém o direito e qual entidade administra ou utiliza o imóvel.

## 6.5. Propriedade institucional

Representa imóveis pertencentes a instituições privadas, organizações sem fins lucrativos, entidades religiosas, fundações, universidades e outras organizações.

A titularidade institucional não deve ser confundida com propriedade pública.

## 6.6. Propriedade compartilhada ou coletiva

Representa situações em que diferentes agentes ou uma entidade coletiva possuem direitos sobre um mesmo imóvel.

Exemplos:

- Cooperativas habitacionais.
- Entidades de propriedade coletiva.
- Fundos ou veículos de investimento.
- Estruturas comunitárias.
- Arranjos institucionais específicos.

O sistema deverá permitir essas configurações sem pressupor uma única estrutura jurídica.

## 6.7. Separação entre terreno e construção

Alguns regimes jurídicos podem permitir que o terreno e a construção possuam titulares ou direitos distintos.

O Core não deverá assumir que o proprietário do terreno é necessariamente o titular de todos os direitos sobre as construções nele implantadas.

Essa relação deverá ser configurada pelo pacote regional.

# 7. DIREITOS, RESTRIÇÕES E OBRIGAÇÕES

A propriedade não representa liberdade irrestrita de utilização.

Um imóvel pode possuir direitos, gravames, obrigações e restrições que condicionam suas transformações.

## 7.1. Direitos de uso

Representam a autorização ou o direito de utilizar determinado imóvel.

Podem decorrer de:

- Propriedade.
- Locação.
- Arrendamento.
- Concessão.
- Licença ou autorização específica.
- Servidão.
- Instrumento regional equivalente.

## 7.2. Servidões

Representam direitos ou limitações que afetam imóveis em benefício de outros imóveis, agentes ou serviços.

Exemplos:

- Passagem.
- Acesso compartilhado.
- Drenagem.
- Redes de infraestrutura.
- Faixas de manutenção.
- Acesso a áreas internas.
- Corredores técnicos.

O Sistema 02 administra a dimensão fundiária e geométrica das servidões.

O Sistema 09 representa os agentes e direitos relacionados a elas.

O Sistema 06 poderá consumir as informações necessárias à operação das redes.

## 7.3. Gravames e garantias

Podem limitar ou condicionar a transferência e utilização de um imóvel.

Exemplos:

- Hipoteca.
- Garantia real.
- Penhor ou instrumento equivalente, quando aplicável.
- Penhora.
- Restrição judicial.
- Garantia vinculada a financiamento.
- Outros gravames previstos regionalmente.

O sistema deverá identificar a natureza, origem, titular do direito, vigência e efeitos aplicáveis.

## 7.4. Obrigações vinculadas ao imóvel

Algumas obrigações podem acompanhar a propriedade ou decorrer de contratos e instrumentos específicos.

Exemplos:

- Manutenção.
- Conservação.
- Pagamentos.
- Cumprimento de condicionantes.
- Obrigações condominiais.
- Responsabilidades de acesso.
- Restrições ambientais.
- Obrigações patrimoniais.

O sistema deverá distinguir obrigações do imóvel, obrigações do titular e obrigações do ocupante.

## 7.5. Restrições administrativas

Uma autoridade pode estabelecer limitações sobre o uso ou a transformação de um imóvel.

Exemplos:

- Zoneamento.
- Proteção patrimonial.
- Proteção ambiental.
- Faixas de infraestrutura.
- Áreas de risco.
- Restrições de acesso.
- Limitações urbanísticas.

Os sistemas responsáveis por essas restrições deverão fornecer as regras aplicáveis.

O Sistema 09 não deverá duplicar os modelos de zoneamento, patrimônio, infraestrutura ou risco.

# 8. LOCAÇÃO, ARRENDAMENTO E DIREITOS DE OCUPAÇÃO

O sistema deverá representar situações em que o agente que utiliza o imóvel não é seu proprietário.

## 8.1. Locação

Representa uma relação contratual na qual um agente concede a outro o direito de utilizar um imóvel ou unidade mediante condições acordadas.

O contrato poderá conter:

- Locador.
- Locatário.
- Imóvel ou unidade.
- Início e término.
- Valor contratual.
- Periodicidade.
- Garantias.
- Condições de reajuste.
- Obrigações.
- Regras de renovação.
- Condições de encerramento.

A existência de contrato não significa que o locatário seja proprietário.

## 8.2. Arrendamento

Representa uma relação de utilização e exploração de um imóvel ou área mediante condições contratuais.

Poderá ser aplicado a:

- Terrenos.
- Áreas agrícolas.
- Instalações.
- Imóveis comerciais.
- Ativos produtivos.
- Outras modalidades previstas regionalmente.

A diferença jurídica entre locação, arrendamento e instrumentos equivalentes deverá ser fornecida pelo pacote regional.

## 8.3. Ocupação sem contrato formal

O sistema deverá admitir situações em que existe ocupação sem contrato formal ou sem título de propriedade reconhecido.

Exemplos:

- Ocupação informal.
- Ocupação irregular.
- Permanência tolerada.
- Uso comunitário.
- Situações em regularização.

A representação não deverá transformar automaticamente ocupação em propriedade.

Também não deverá tratar todas as situações informais como equivalentes ou ilegítimas.

Sua classificação e seus efeitos dependem do contexto regional.

## 8.4. Encerramento de contrato

O encerramento de uma relação contratual não deve remover automaticamente os ocupantes ou alterar a titularidade.

O sistema deverá distinguir:

- Contrato encerrado.
- Ocupação ainda existente.
- Entrega do imóvel.
- Desocupação efetiva.
- Disputa contratual.
- Renovação.
- Transferência da relação.

A retirada de moradores ou atividades deverá seguir os sistemas de ocupação e as regras regionais.

## 8.5. Aluguel e disponibilidade

O imóvel pode estar:

- Disponível para locação.
- Alugado.
- Reservado.
- Em negociação.
- Vago.
- Indisponível.
- Em reforma.
- Interditado.
- Ocupado por seu proprietário.

Disponibilidade comercial, situação física e ocupação efetiva são dimensões independentes.

# 9. MERCADO IMOBILIÁRIO E TRANSAÇÕES

O sistema deverá representar as relações de aquisição, venda, transferência e negociação de imóveis.

Não deverá, porém, implementar isoladamente todo o mercado econômico da cidade.

## 9.1. Aquisição

Representa a transferência de direitos sobre um imóvel para um agente.

Pode decorrer de:

- Compra.
- Doação.
- Herança.
- Permuta.
- Transferência institucional.
- Aquisição pública.
- Outros instrumentos regionais.

A aquisição deverá registrar a origem e o destino dos direitos.

## 9.2. Alienação

Representa a transferência de direitos ou propriedade de um imóvel para outro agente.

Deverá considerar:

- Titular atual.
- Novo titular.
- Direitos transferidos.
- Restrições.
- Gravames.
- Contratos existentes.
- Condições da transferência.
- Data de efetivação.

Uma negociação iniciada não significa que a propriedade já foi transferida.

## 9.3. Transações parciais

O sistema deverá permitir estudar operações que envolvam apenas parte dos direitos.

Exemplos:

- Transferência de participação.
- Venda de unidade condominial.
- Cessão de direito de uso.
- Transferência de contrato.
- Alienação de parte de uma propriedade, quando juridicamente possível.

A transação não deverá alterar automaticamente a geometria fundiária.

## 9.4. Preço e valor imobiliário

O preço de uma transação e o valor estimado de mercado são conceitos diferentes.

O sistema poderá consumir ou fornecer informações como:

- Preço de venda.
- Valor estimado.
- Valor cadastral.
- Valor de avaliação.
- Valor de aluguel.
- Histórico de transações.

O modelo de formação de preços pertence à economia ou ao domínio de mercado correspondente.

O Sistema 09 deverá preservar a origem e o significado de cada valor.

Não se deve tratar preço anunciado como preço efetivamente negociado.

## 9.5. Negociação

Uma negociação pode envolver:

- Proposta.
- Contraproposta.
- Aceitação.
- Recusa.
- Condições suspensivas.
- Financiamento.
- Verificação de titularidade.
- Regularização.
- Conclusão.
- Cancelamento.

A negociação deverá possuir estado próprio e não alterar a titularidade antes de sua conclusão válida.

**Fluxo de referência em tempo de jogo**

Manifestação de interesse → proposta de aquisição → análise pelo proprietário → aceitação, contraproposta ou recusa → verificação de direitos e garantias → cumprimento das condições → pagamento e transferência → registro histórico.

Uma contraproposta reabre a análise. Cada etapa tem prazo, validade e consequências próprios. O pacote regional configura as durações, sujeitas a balanceamento. Dias ou semanas para uma negociação e meses para uma desapropriação são exemplos de escala.

## 9.6. Especulação e retenção de imóveis

Agentes poderão adquirir ou manter imóveis com objetivos diferentes.

Exemplos:

- Uso próprio.
- Renda de aluguel.
- Revenda.
- Desenvolvimento imobiliário.
- Investimento de longo prazo.
- Reserva patrimonial.
- Expansão empresarial.
- Retenção especulativa.

A especulação não deverá ser representada por uma regra universal segundo a qual todo imóvel vazio está sendo retido intencionalmente.

É necessário distinguir imóvel vazio, indisponível, em reforma, aguardando negociação e efetivamente mantido como investimento.

**Concentração imobiliária e poder econômico**

Um agente que controla 35% dos terrenos do centro ou 20% dos apartamentos para locação pode ter interesse direto em uma mudança de zoneamento. Para investigar quem se beneficia, o jogador deve poder consultar a concentração fundiária por titular, a participação no mercado de locação, os terrenos sem desenvolvimento, a valorização associada a investimentos públicos, os vínculos societários, os beneficiários econômicos das mudanças e potenciais conflitos de interesse.

Cada participação deve indicar território, período, universo de bens e critério de contagem. Concentração mede a distribuição da propriedade. Vacância indica falta de ocupação. Nenhuma delas prova especulação. A investigação apresenta evidências e consequências observáveis, respeitando as regras de acesso.

# 10. AGENTES, INTERESSES E COMPORTAMENTO

O sistema deverá permitir que agentes tomem decisões coerentes com seus objetivos, recursos, direitos e restrições.

## 10.1. Perfil do agente

Um agente poderá possuir:

- Identidade.
- Categoria.
- Capacidade financeira.
- Ativos.
- Obrigações.
- Interesses.
- Estratégia.
- Tolerância a risco.
- Preferências territoriais.
- Relações contratuais.
- Histórico de decisões.
- Relações institucionais.

Essas informações são conceituais. Nem todas precisam existir na primeira implementação.

## 10.2. Objetivos possíveis

Exemplos:

- Morar.
- Alugar.
- Investir.
- Construir.
- Expandir uma empresa.
- Preservar um imóvel.
- Explorar atividade comercial.
- Desenvolver um empreendimento.
- Adquirir terrenos.
- Manter patrimônio.
- Prestar serviços.
- Realizar projetos públicos.

Um agente pode possuir mais de um objetivo e alterar suas prioridades ao longo do tempo.

## 10.3. Restrições de decisão

As decisões deverão considerar:

- Recursos disponíveis.
- Direitos existentes.
- Obrigações contratuais.
- Condições do mercado.
- Acesso a infraestrutura.
- Regras urbanísticas.
- Restrições patrimoniais.
- Riscos.
- Localização.
- Expectativas.
- Alternativas disponíveis.

O agente não deve executar uma ação simplesmente porque ela oferece o maior retorno estimado.

## 10.4. Comportamento heterogêneo

Agentes semelhantes não devem necessariamente tomar decisões idênticas.

Dois proprietários podem reagir de formas diferentes à mesma situação devido a:

- Recursos.
- Objetivos.
- Tolerância a risco.
- Necessidade de liquidez.
- Relações familiares ou empresariais.
- Horizonte de investimento.
- Condições contratuais.
- Preferências.

A heterogeneidade deverá ser determinística quando a simulação exigir reprodutibilidade.

Não se deve gerar decisões aleatórias sem justificativa ou estado persistente.

## 10.5. Decisões e resultados

O sistema deverá distinguir:

- Intenção.
- Proposta.
- Negociação.
- Decisão.
- Compromisso.
- Execução.
- Resultado.

Um agente pode desejar adquirir um imóvel sem conseguir comprá-lo.

Uma empresa pode planejar um empreendimento sem obter financiamento ou licença.

Uma entidade pública pode anunciar aquisição sem concluir o procedimento.

# 11. INCORPORADORES E DESENVOLVIMENTO IMOBILIÁRIO

Incorporadores e desenvolvedores são agentes relevantes para a transformação urbana.

O sistema deverá permitir representar operações de desenvolvimento imobiliário.

## 11.1. Aquisição de terrenos

Um incorporador poderá:

- Identificar áreas de interesse.
- Negociar com proprietários.
- Adquirir parcelas.
- Reunir terrenos.
- Contratar estudos.
- Buscar financiamento.
- Preparar projetos.
- Solicitar licenças.

A aquisição de terrenos não implica autorização automática para construir.

## 11.2. Formação de empreendimentos

Um empreendimento poderá envolver:

- Um ou vários terrenos.
- Vários proprietários.
- Investidores.
- Incorporadores.
- Construtores.
- Financiadores.
- Projetistas.
- Administradores.

O empreendimento não deve ser confundido com o edifício final.

O Sistema 05 representa o processo de projeto, licenciamento e execução.

O Sistema 01 representa as construções resultantes.

O Sistema 09 representa os agentes e as relações patrimoniais e contratuais.

## 11.3. Riscos de desenvolvimento

Um incorporador poderá enfrentar:

- Aumento de custos.
- Falta de financiamento.
- Atrasos.
- Dificuldade de aquisição.
- Restrições urbanísticas.
- Exigências patrimoniais.
- Impactos de vizinhança.
- Mudanças de mercado.
- Falta de demanda.
- Conflitos entre titulares.

O sistema deverá permitir que esses fatores influenciem as decisões sem duplicar os modelos dos demais domínios.

## 11.4. Empreendimentos públicos e privados

O sistema deverá permitir projetos desenvolvidos por:

- Empresas privadas.
- Parcerias.
- Cooperativas.
- Organizações sem fins lucrativos.
- Entidades públicas.
- Estruturas de desenvolvimento regional.

A origem do investimento e a titularidade do imóvel devem permanecer distintas.

Um empreendimento financiado publicamente não precisa ser necessariamente propriedade pública.

# 12. PROPRIEDADE PÚBLICA E AQUISIÇÃO PELO PODER PÚBLICO

A administração pública poderá possuir, adquirir, administrar ou transferir imóveis conforme as competências e instrumentos regionais.

## 12.1. Ativos públicos

O sistema poderá representar:

- Terrenos públicos.
- Edifícios administrativos.
- Escolas.
- Hospitais.
- Parques.
- Equipamentos comunitários.
- Instalações de infraestrutura.
- Imóveis de reserva.
- Áreas destinadas a projetos.

A propriedade pública deverá identificar o ente titular e, quando diferente, a entidade administradora.

## 12.2. Aquisição voluntária

A aquisição voluntária ocorre por negociação e transferência acordada de direitos.

Deverá considerar:

- Identificação dos titulares.
- Avaliação.
- Proposta.
- Negociação.
- Aceitação.
- Condições.
- Formalização.
- Transferência.

## 12.3. Desapropriação e aquisição compulsória

O sistema deverá permitir instrumentos de aquisição compulsória quando previstos no pacote regional.

A desapropriação não deve ser tratada como simples comando de transferência de proprietário.

Pode exigir:

- Base legal.
- Autoridade competente.
- Justificativa de interesse público.
- Procedimento administrativo ou judicial.
- Avaliação.
- Indenização.
- Notificação.
- Direito de contestação.
- Registro da transferência.
- Tratamento dos ocupantes e contratos afetados.

A desapropriação da propriedade não resolve automaticamente a ocupação, a realocação ou a continuidade de atividades.

O Sistema 09 representa a dimensão patrimonial e os direitos afetados.

O Sistema 05 poderá representar procedimentos administrativos relacionados a obras.

Os domínios de ocupação e governança deverão tratar as consequências correspondentes.

## 12.4. Imóveis públicos sem uso

Um imóvel público vazio não deve ser automaticamente considerado disponível para construção ou venda.

Pode estar:

- Reservado para projeto futuro.
- Protegido.
- Em processo de transferência.
- Vinculado a um serviço.
- Indisponível por restrição.
- Aguardando decisão administrativa.
- Subutilizado.

O sistema deverá distinguir disponibilidade, titularidade e finalidade institucional.

## 12.5. Integração com a Central de Decisões

A [Central de Decisões](../referencias/matriz-de-propriedade-de-dados.md) distingue decisões executivas do jogador, decisões delegadas, atos de outros governos, operações administrativas automáticas, questões que admitem investigação, influência ou contestação e fatos de simples registro. Exemplos conforme competência, delegação e urgência:

| Situação | Nível |
|---|---|
| Compra rotineira dentro de orçamento delegado | Execução administrativa (Nível 4) |
| Venda entre particulares | Registro silencioso (Nível 4) |
| Aquisição pública de grande valor | Decisão pendente (Nível 2) |
| Desapropriação controversa que exige intervenção pessoal antes de prosseguir | Pausa obrigatória (Nível 1) |
| Contestação apresentada por proprietário | Notificação ou decisão (Nível 3 ou 2) |
| Concentração imobiliária relevante | Notificação investigável (Nível 3) |

A oposição pode investigar, contestar e influenciar dentro de suas competências. A autoridade executiva permanece com o governo competente. A Central apresenta a pendência e o Sistema 09 mantém o processo patrimonial.

# 13. CONFLITOS, NEGOCIAÇÃO E DIREITOS AFETADOS

A cidade poderá apresentar conflitos entre agentes e interesses.

Exemplos:

- Proprietário e locatário.
- Coproprietários.
- Proprietário e autoridade pública.
- Incorporador e proprietário de terreno.
- Associação condominial e moradores.
- Proprietários de imóveis vizinhos.
- Titular de servidão e proprietário do imóvel serviente.
- Credor e devedor.
- Entidade pública e concessionária.

## 13.1. Natureza dos conflitos

Podem envolver:

- Titularidade contestada.
- Descumprimento contratual.
- Acesso.
- Servidões.
- Uso incompatível.
- Pagamentos.
- Manutenção.
- Danos.
- Desapropriação.
- Direitos de ocupação.
- Limites e confrontações.

O sistema deverá identificar as relações envolvidas e o estado do conflito.

Não deve decidir automaticamente questões jurídicas complexas por meio de uma pontuação genérica.

## 13.2. Negociação

Uma negociação poderá permitir:

- Propostas.
- Contrapropostas.
- Compensações.
- Ajustes de condições.
- Acordos.
- Mediação.
- Recusa.
- Encerramento.

A aceitação deverá considerar as condições e os interesses dos agentes.

Dinheiro não deve garantir aceitação automática.

Propostas concorrentes mantêm prazos independentes. A expiração de uma oferta, a desistência ou a recusa de financiamento pode encerrar uma negociação sem eliminar custos já assumidos. O descumprimento contratual produz as consequências previstas no instrumento aplicável. Uma disputa pode suspender o processo e alterar a contagem dos prazos conforme o regime regional. A conclusão segue as garantias da seção 18.

## 13.3. Contestação e disputa

Uma relação de propriedade poderá ser contestada.

O sistema deverá distinguir:

- Titularidade registrada.
- Titularidade alegada.
- Direito contestado.
- Disputa em andamento.
- Decisão provisória.
- Decisão final.
- Transferência efetivada.

A existência de uma disputa não deve apagar os registros anteriores.

## 13.4. Inadimplência

O sistema poderá representar obrigações não cumpridas, conforme os contratos e regras regionais.

Exemplos:

- Aluguel não pago.
- Financiamento em atraso.
- Obrigações condominiais.
- Manutenção não executada.
- Pagamentos contratuais pendentes.

Inadimplência não deve provocar perda automática do imóvel.

A consequência depende dos instrumentos jurídicos e dos procedimentos aplicáveis.

# 14. RELAÇÕES COM A TRANSFORMAÇÃO URBANA

Intervenções territoriais podem afetar múltiplos agentes e direitos.

O sistema deverá fornecer aos demais domínios informações sobre quem será afetado e quais relações precisam ser consideradas.

## 14.1. Reconfiguração fundiária

Uma divisão, união ou alteração de parcela pode afetar:

- Titulares.
- Coproprietários.
- Direitos de passagem.
- Servidões.
- Contratos.
- Gravames.
- Acessos.
- Construções.
- Unidades imobiliárias.

O Sistema 02 administra a operação fundiária.

O Sistema 09 identifica as relações patrimoniais afetadas e as condições necessárias para sua continuidade, alteração ou encerramento.

Uma mudança geométrica não deverá transferir silenciosamente a titularidade.

## 14.2. Demolição e reconstrução

A demolição de uma construção não encerra automaticamente todos os direitos e contratos relacionados ao imóvel.

O sistema deverá identificar:

- Proprietário do terreno.
- Titular da construção, quando distinto.
- Proprietários de unidades.
- Locatários.
- Administradores.
- Credores.
- Direitos de terceiros.
- Obrigações pendentes.

O Sistema 01 continua responsável pela demolição física.

A autorização e as consequências administrativas pertencem aos sistemas correspondentes.

## 14.3. Realocação

A realocação de moradores e atividades não deve ser tratada como simples alteração de endereço.

Poderá envolver:

- Direitos de ocupação.
- Contratos.
- Indenizações.
- Alternativas habitacionais.
- Continuidade de atividades.
- Distância de serviços.
- Vínculos territoriais.

O Sistema 09 fornece os dados patrimoniais e contratuais.

Os sistemas de ocupação e simulação social deverão representar os moradores, domicílios, destinos e consequências correspondentes.

## 14.4. Obras públicas

Uma obra pública pode afetar imóveis privados e públicos.

O sistema deverá permitir identificar:

- Proprietários.
- Titulares de direitos.
- Ocupantes.
- Contratos.
- Áreas necessárias.
- Aquisições.
- Servidões.
- Indenizações.
- Obrigações.

A existência de interesse público não significa que a aquisição ou ocupação do imóvel possa ocorrer sem procedimento.

**Venda durante desapropriação**

No regime proposto, quando a venda é permitida, a desapropriação em curso prevalece e o comprador assume a obrigação vinculada ao bem. Se o processo for concluído, o novo proprietário recebe a indenização. Se for cancelado, conserva o imóvel. O vendedor deve comunicar o processo ao comprador e a omissão pode levar à anulação da venda. O pacote regional define a aplicabilidade, os efeitos da transferência e quem tem direito à indenização.

## 14.5. Impactos de vizinhança

Transformações urbanas podem afetar valores, usos e interesses imobiliários.

O Sistema 07 avalia os impactos territoriais.

O Sistema 09 representa os agentes e suas relações com os imóveis afetados.

Não se deve presumir que toda valorização beneficie igualmente os proprietários ou que toda desvalorização produza o mesmo efeito para todos.

# 15. INTEGRAÇÃO COM OS DEMAIS SISTEMAS

## 15.1. Sistema 01 — Ciclo de vida das construções

O Sistema 01 representa as construções físicas.

O Sistema 09 fornece informações sobre:

- Titularidade.
- Direitos associados.
- Proprietários.
- Relações contratuais.
- Obrigações.
- Agentes afetados.

Uma construção pode possuir titularidade diferente da parcela ou de suas unidades, conforme as regras regionais.

A demolição física não deve apagar automaticamente as relações patrimoniais e os registros necessários.

## 15.2. Sistema 02 — Gestão fundiária e parcelas

O Sistema 02 administra parcelas, geometrias, limites e operações fundiárias.

O Sistema 09 administra titularidade, direitos e relações entre agentes.

Uma parcela pode ter múltiplos titulares.

Uma alteração fundiária deverá identificar as relações afetadas e aplicar as regras regionais para continuidade, divisão, união ou transferência dos direitos.

A relação entre `Lot` e `Parcel` permanece sujeita à proposta do Sistema 02. O Sistema 09 não deverá assumir que o `Lot` operacional é necessariamente a unidade jurídica de propriedade.

## 15.3. Sistema 03 — Lot Layout e implantação

O Sistema 03 organiza a implantação no lote.

O Sistema 09 poderá fornecer informações sobre direitos e restrições de uso que condicionem a implantação.

A titularidade de um imóvel não significa que qualquer implantação seja permitida.

O Sistema 03 continua responsável pela organização espacial e validação geométrica.

## 15.4. Sistema 04 — Mobilidade e transporte

O Sistema 04 representa redes e operação de mobilidade.

O Sistema 09 poderá fornecer relações patrimoniais necessárias à aquisição de áreas, implantação de infraestrutura e negociação de direitos de passagem.

A titularidade de um terreno não define automaticamente a operação de uma via ou serviço de transporte.

## 15.5. Sistema 05 — Obras e licenciamento

O Sistema 05 administra projetos, licenças, obras e fiscalização.

O Sistema 09 fornece informações sobre:

- Titularidade.
- Responsáveis.
- Direitos de uso.
- Autorizações privadas.
- Contratos.
- Agentes envolvidos.
- Aquisições necessárias.

Uma licença pública não deve ser confundida com consentimento do proprietário ou transferência de titularidade.

A necessidade de autorização do titular e os efeitos da licença dependem das regras regionais.

## 15.6. Sistema 06 — Infraestrutura e serviços urbanos

O Sistema 06 representa redes, ativos e serviços.

O Sistema 09 poderá fornecer informações sobre:

- Titularidade de áreas.
- Direitos de passagem.
- Servidões.
- Acesso para manutenção.
- Contratos de uso.
- Imóveis de prestadores.

A propriedade da área e a propriedade da infraestrutura instalada podem pertencer a agentes diferentes.

## 15.7. Sistema 07 — Impacto de vizinhança

O Sistema 07 avalia os efeitos territoriais.

O Sistema 09 fornece informações sobre os agentes, imóveis, contratos e relações patrimoniais potencialmente afetados.

O Sistema 07 não deve depender de dados individuais de propriedade para calcular todos os impactos.

Informações agregadas poderão ser suficientes para avaliações territoriais, respeitando privacidade e escala.

## 15.8. Sistema 08 — Patrimônio e preservação

O Sistema 08 define valores patrimoniais e regimes de proteção.

O Sistema 09 representa os titulares, administradores, relações contratuais e direitos relacionados aos bens protegidos. A ocupação efetiva é consultada no domínio responsável pela Ocupação Urbana.

| Informação | Responsável |
|---|---|
| Existência física do apartamento | Sistema 01 |
| Identidade fundiária | Sistema 02 |
| Implantação no terreno | Sistema 03 |
| Proprietário | Sistema 09 |
| Contrato de aluguel | Sistema 09 |
| Aluguel contratado | Sistema 09 |
| **Ocupação efetiva** | **Ocupação Urbana** |
| **Disponibilidade habitacional** | **Ocupação Urbana** |
| Valor de mercado | Economia |
| Identidade dos moradores | Demografia |
| Resolução da simulação | Sistema 13 |

Ocupação Urbana é um domínio transversal em investigação. Sua atribuição institucional permanece aberta na matriz, sem criar um Sistema 14.

Ser proprietário de um bem patrimonial não significa poder intervir nele livremente.

A proteção patrimonial não transfere automaticamente a propriedade para o poder público.

## 15.9. Sistema 10 — Riscos, desastres e recuperação

O Sistema 10 representa ameaças, danos, resposta e recuperação.

O Sistema 09 fornece informações sobre titulares, direitos, contratos e agentes afetados.

Um desastre pode destruir fisicamente uma construção sem extinguir automaticamente todas as relações jurídicas associadas ao imóvel.

O tratamento de seguros, indenizações, crédito e responsabilidades dependerá das regras e domínios econômicos correspondentes.

## 15.10. Sistema 11 — Histórico e memória urbana

O Sistema 11 preserva os registros históricos.

O Sistema 09 fornece fatos e relações que deverão poder ser consultados historicamente:

- Aquisições.
- Alienações.
- Mudanças de titularidade.
- Contratos.
- Direitos.
- Gravames.
- Aquisições públicas.
- Desapropriações.
- Encerramentos.
- Disputas e decisões.

O Sistema 09 mantém o estado atual das relações.

O Sistema 11 mantém a memória histórica correspondente.

## 15.11. Sistema 12 — Eventos e integração

O Sistema 12 deverá permitir comunicação desacoplada entre os sistemas.

Possíveis acontecimentos futuros:

- Imóvel adquirido.
- Titularidade transferida.
- Contrato iniciado.
- Contrato encerrado.
- Direito registrado.
- Gravame constituído.
- Gravame encerrado.
- Propriedade contestada.
- Aquisição pública iniciada.
- Desapropriação concluída.
- Agente criado ou encerrado.
- Imóvel disponibilizado para negociação.

Esses nomes são exemplos conceituais, não contratos técnicos aprovados.

## 15.12. Sistema 13 — Simulação multiescala

O Sistema 13 define os níveis de resolução da simulação.

O Sistema 09 deverá permitir representar:

- Propriedades e agentes detalhados em áreas relevantes.
- Titularidade agregada por zona.
- Estruturas institucionais e empresariais.
- Indicadores regionais de concentração de propriedade.
- Relações imobiliárias simplificadas em áreas distantes.

A mudança de resolução não deverá apagar titularidades, direitos ou obrigações relevantes.

A agregação deverá preservar os totais e as relações necessárias à continuidade da simulação.

**Níveis de representação**

| Nível | Representação |
|---|---|
| **Agregado** | Distribuições estatísticas territoriais |
| **Identificado** | Agente persistente com direitos, obrigações e patrimônio |
| **Comportamental** | Agente com estratégias e decisões próprias |

O Sistema 09 promove uma participação agregada a um agente identificado quando pelo menos um destes gatilhos ocorre:

1. O jogador ou a IA interage diretamente com o agente em uma compra, desapropriação ou processo de licenciamento.
2. O agente está entre os N maiores proprietários da zona, com N definido pelo pacote regional.
3. Um evento histórico menciona o agente.

Sem esses gatilhos, a representação inicialmente agregada permanece agregada. Para identificar o agente, reconciliar sua participação com o saldo agregado, preservando os totais e a titularidade. Reutilizar a identidade existente em interações posteriores. A redução de detalhe não apaga vínculos persistentes.

# 16. PACOTES REGIONAIS E VARIAÇÃO JURÍDICA

O Core deverá permanecer independente de países.

As categorias jurídicas, instrumentos, procedimentos e efeitos serão fornecidos pelos pacotes regionais.

O pacote USA deverá representar a diversidade dos regimes de propriedade e das relações imobiliárias nos Estados Unidos.

## 16.1. Referências dos Estados Unidos

O pacote poderá considerar conceitos e instrumentos como:

- Fee simple ownership.
- Leasehold.
- Joint tenancy.
- Tenancy in common.
- Tenancy by the entirety, quando aplicável.
- Condominium ownership.
- Homeowners Associations (HOAs).
- Cooperative housing.
- Easements.
- Deed restrictions.
- Liens.
- Mortgages.
- Property trusts.
- Public ownership.
- Eminent domain.
- Property tax liens.
- Transfer of development rights, quando disponível.

Essas referências não devem ser interpretadas como uma lista de instrumentos disponíveis em todos os estados ou jurisdições.

A legislação estadual e local deverá determinar sua disponibilidade, estrutura e efeitos.

## 16.2. Registros imobiliários e titularidade

O pacote deverá considerar que os Estados Unidos possuem diferentes práticas estaduais e locais de registro, documentação e publicidade imobiliária.

O Core não deverá presumir um registro nacional único que resolva todas as relações de propriedade.

Deverão ser representadas, conforme os dados e regras disponíveis:

- Titularidade.
- Instrumentos de transferência.
- Registros públicos.
- Gravames.
- Direitos de terceiros.
- Restrições.
- Disputas.

## 16.3. Tributos sobre propriedade

A tributação imobiliária deverá ser tratada em integração com o domínio fiscal e as regras regionais.

O Sistema 09 poderá fornecer:

- Titular.
- Imóvel tributável.
- Natureza do direito.
- Valor cadastral ou avaliação recebida.
- Situação de titularidade.

O sistema fiscal deverá determinar:

- Base tributária.
- Alíquota.
- Isenções.
- Responsável tributário.
- Calendário.
- Cobrança.
- Inadimplência.
- Consequências legais.

Não se deve codificar uma regra tributária nacional única.

## 16.4. Foreclosure e execução de garantias

O pacote regional poderá representar procedimentos de execução de garantias e perda de propriedade decorrentes de inadimplência.

Esses procedimentos não devem ser reduzidos a um comando automático de transferência.

Devem considerar:

- Credor.
- Devedor.
- Garantia.
- Obrigações vencidas.
- Notificações.
- Procedimentos.
- Contestação.
- Resultado.
- Transferência efetivada.

A disponibilidade e o fluxo dependem da legislação estadual e dos instrumentos envolvidos.

## 16.5. Eminent domain

O pacote deverá permitir representar a aquisição compulsória de propriedade para finalidades públicas quando juridicamente prevista.

O procedimento deverá considerar a autoridade competente, a finalidade, a base legal, a avaliação, a indenização e as possibilidades de contestação.

Não se deve tratar eminent domain como autorização genérica para o governo assumir qualquer imóvel.

## 16.6. Confidencialidade e proteção de dados

Nem todas as informações sobre agentes e propriedades deverão ser públicas.

O sistema deverá distinguir:

- Dados públicos de registros imobiliários.
- Dados administrativos.
- Dados contratuais privados.
- Dados pessoais.
- Dados financeiros.
- Dados sensíveis ou restritos.

A interface e os relatórios deverão respeitar as permissões e regras regionais.

O jogo poderá apresentar indicadores agregados sem revelar informações individuais desnecessárias.

# 17. DADOS E MODELO CONCEITUAL

Os conceitos abaixo organizam o domínio. Não determinam classes, interfaces, tabelas ou APIs definitivas.

| Conceito | Responsabilidade |
|---|---|
| `UrbanAgent` | Pessoa, organização ou entidade institucional |
| `AgentRole` | Papel desempenhado por um agente em determinada relação |
| `PropertyInterest` | Direito ou participação de um agente sobre um imóvel |
| `OwnershipRecord` | Registro de titularidade |
| `PropertyAsset` | Referência ao bem ou imóvel relacionado à propriedade |
| `PropertyRight` | Tipo de direito associado ao imóvel |
| `PropertyEncumbrance` | Gravame, garantia ou restrição |
| `PropertyObligation` | Obrigação associada ao imóvel ou à relação |
| `LeaseAgreement` | Relação contratual de locação |
| `LandTenureAgreement` | Relação de arrendamento ou direito de uso |
| `PropertyManagementAgreement` | Relação de administração imobiliária |
| `PropertyTransaction` | Negociação ou transferência de direitos |
| `AgentRelationship` | Relação entre agentes |
| `DevelopmentProject` | Referência a empreendimento ou iniciativa de desenvolvimento |
| `AcquisitionProcess` | Processo de aquisição voluntária ou compulsória |
| `PropertyDispute` | Contestação ou conflito relacionado a direitos |
| `PropertyValuationReference` | Referência a uma avaliação de valor |

Os nomes são propostas conceituais. O modelo final deverá ser compatibilizado com as entidades existentes no Core e com a arquitetura dos demais sistemas.

## 17.1. Identidade do agente

Um agente deverá possuir identidade própria, independente dos imóveis que possui ou administra.

A venda de um imóvel não encerra a identidade do agente.

A mudança de nome de uma empresa não deve necessariamente criar um novo agente se houver continuidade jurídica reconhecida.

O pacote regional poderá fornecer critérios de sucessão, fusão, incorporação e encerramento de entidades.

Na representação agregada, o território conserva distribuições. No nível identificado, o agente mantém patrimônio, direitos e obrigações sem exigir comportamento individual. O nível comportamental acrescenta estratégias e decisões próprias à mesma identidade. Usar referências às pessoas e empresas dos domínios de origem ao atribuir papéis patrimoniais.

## 17.2. Identidade do imóvel

A referência a um imóvel deverá utilizar a identidade fornecida pelo sistema responsável por sua existência fundiária ou física.

O Sistema 09 não deverá criar uma geometria paralela para representar propriedade.

Uma relação de propriedade deverá sobreviver a alterações de geometria quando houver continuidade jurídica.

## 17.3. Relações temporais

Direitos, contratos e titularidades possuem vigência.

O sistema deverá representar:

- Início.
- Término.
- Renovação.
- Suspensão.
- Contestação.
- Transferência.
- Encerramento.
- Continuidade.

O estado atual não deverá apagar relações anteriores necessárias à memória histórica.

O `SimulationClock` fornece o instante lógico comum. O `SimulationScheduler` agenda vencimentos e retomadas. A aceleração respeita a proteção de prazos da matriz. Salvar e carregar preserva etapa, ofertas concorrentes, vencimentos, suspensões, compromissos, custos e efeitos já registrados, sem reiniciar uma negociação ou repetir a liquidação.

## 17.4. Múltiplos direitos sobre o mesmo imóvel

Um mesmo imóvel poderá possuir várias relações simultâneas.

Exemplo conceitual:

- Uma empresa possui o terreno.
- Um banco possui uma garantia hipotecária.
- Outra empresa administra o imóvel.
- Um estabelecimento ocupa a unidade.
- Uma empresa de infraestrutura possui direito de passagem.
- Uma autoridade pública impõe restrição urbanística.

Essas relações devem permanecer separadas e identificáveis.

## 17.5. Hierarquia patrimonial e relações entre bens

Parcela → edificação → unidade → vaga ilustra uma configuração possível. Um estacionamento pode servir a dois edifícios, uma servidão pode atravessar várias parcelas e uma garagem pode ter titularidade própria. Direitos podem seguir regras distintas da organização física do imóvel.

Permitir relações muitos-para-muitos entre bens e direitos, inclusive em áreas comuns. Não há `OwnerId` singular em `Lot` ou `Building`. As listas de referências propostas antes para a Fase 2 não foram adotadas (seção 19.0, decisão D-04b); o modelo de vínculos será definido antes da incorporação ao Core.

# 18. INTEGRIDADE, CONSISTÊNCIA E INVARIANTES

O Sistema 09 deverá respeitar os seguintes princípios:

1. Propriedade, posse, uso, ocupação e administração são conceitos distintos.
2. Um agente pode desempenhar vários papéis.
3. Um imóvel pode possuir vários titulares e direitos.
4. A participação de coproprietários não deve ser presumida como igual.
5. Uma propriedade pública deve identificar a entidade titular.
6. A entidade administradora não é necessariamente a proprietária.
7. Uma alteração geométrica não transfere automaticamente a titularidade.
8. Uma transferência negociada não se torna efetiva antes de cumprir as condições aplicáveis.
9. Uma construção demolida não apaga automaticamente os direitos relacionados ao terreno.
10. A propriedade do terreno não implica necessariamente propriedade de todas as construções ou unidades.
11. Um contrato de locação não transfere automaticamente a propriedade.
12. O encerramento de contrato não remove automaticamente ocupantes.
13. Uma servidão não deve ser confundida com propriedade do imóvel serviente.
14. Uma licença administrativa não equivale a transferência de titularidade.
15. Uma desapropriação exige procedimento e fundamento conforme o pacote regional.
16. A inadimplência não provoca perda automática da propriedade.
17. Um imóvel vazio não deve ser presumido como disponível ou especulativo.
18. O Sistema 09 não deve duplicar o modelo econômico.
19. O Sistema 09 não deve duplicar a população ou a ocupação dos domínios correspondentes.
20. Os direitos e obrigações devem possuir vigência e origem identificáveis.
21. Uma disputa não apaga automaticamente os registros anteriores.
22. A simulação agregada deve preservar os vínculos necessários à continuidade.
23. Informações pessoais, financeiras e contratuais devem respeitar as regras de acesso.
24. Regras jurídicas não disponíveis no pacote regional não devem ser inventadas pelo Core.
25. Uma transferência deverá revalidar a titularidade, os direitos e as restrições vigentes antes de sua conclusão.
26. Operações incompatíveis sobre o mesmo direito não poderão produzir transferências contraditórias.
27. Uma operação composta deverá preservar a consistência entre patrimônio, pagamentos, contratos e registros.
28. O processamento repetido de uma mesma transferência não poderá duplicar pagamentos, direitos ou efeitos patrimoniais (idempotência).

**Conclusão atômica.** As etapas anteriores podem durar e manter estados intermediários. Na conclusão, validar em conjunto os efeitos patrimoniais, financeiros, contratuais e registrais. Uma falha não pode deixar o pagamento liquidado sem transferência ou a transferência sem seus efeitos jurídicos.

# 19. EVOLUÇÃO POR FASES

O Sistema 09 está previsto para as Fases 3–5 no catálogo.

A divisão abaixo é uma proposta de organização, não autorização para antecipar implementação.

| Etapa | Capacidade proposta |
|---|---|
| Fase 1 | Nenhuma capacidade patrimonial adicional no Editor de precisão. Preservar o escopo atual. |
| Fase 2 | Manter compatibilidade entre lotes, construções e futuras relações de propriedade, sem reservar campos no Core (D-04b). Não implementar o sistema completo. |
| Fase 3 | Introduzir agentes econômicos e institucionais agregados, titularidade básica e relações imobiliárias essenciais. |
| Fase 3+ | Evoluir contratos, propriedade pública, direitos de uso e integração com intervenções territoriais. |
| Fase 4 | Avaliar maior detalhamento de relações patrimoniais, financiamento, garantias e administração de imóveis. |
| Fase 5 | Evoluir agentes individuais, domicílios, locação detalhada, transações, negociações, conflitos e comportamento imobiliário. |
| Fase 5+ | Avaliar estruturas jurídicas mais complexas, sucessões, instrumentos coletivos e relações regionais aprofundadas. |

A ordem definitiva dependerá da maturidade dos sistemas relacionados e das prioridades do produto.

Na Fase 3, combinar distribuições agregadas com identificação persistente pelos gatilhos da seção 15.12. Na Fase 5, avaliar o comportamento individual seletivo sem exigir que todo titular identificado seja simulado ativamente.

## 19.0. Preparação da Fase 2

> **Decisão D-04b (aprovada em 12/12/2026, revisão integrada): nenhum campo patrimonial ou de ocupação é reservado no Core durante a Fase 2.**
>
> - Os campos listados em 19.0.1 **não devem ser adicionados** ao Core na Fase 2.
> - Não existem valores padrão (`[]`, `null`, `Vacant`) para campos que não existem.
> - A incorporação futura depende de um novo modelo de dados do Sistema 09, aprovado antes da implementação.
> - O Sistema 09 apresenta seu contrato de integração antes de qualquer integração com os Sistemas 01 e 02.
> - Ocupação efetiva não pertence ao Sistema 09: é do domínio de Ocupação Urbana, cujo dono institucional ainda será decidido (revisão integrada, D-02).

### 19.0.1 Proposta original (não adotada)

Registro histórico. A proposta abaixo foi **rejeitada** pela decisão D-04b e não deve orientar implementação.

| Campo que havia sido proposto | Tipo proposto | Motivo da rejeição |
|---|---|---|
| `Lot.PropertyInterestIds` | `List<long>` | Precede o modelo de direitos muitos-para-muitos (seção 17.5) e a decisão sobre `Lot` e `Parcel` (Sistema 02, questão 1) |
| `Building.PropertyInterestIds` | `List<long>` | Mesmo motivo; a titularidade da construção pode diferir da do terreno (seção 6.7) |
| `Unit.OccupancyStatus` | `enum` (Owned, Leased, Vacant) | Misturava titularidade, locação e ocupação; uma unidade pode estar alugada e vazia (seção 8.5); ocupação pertence à Ocupação Urbana (correção C-08) |
| `Unit.OccupancyContractId` | `long?` | Um vínculo singular não representa contratos simultâneos |

### 19.0.2 Requisitos para o futuro modelo de dados

O modelo que o Sistema 09 apresentar deverá:

- representar relações muitos-para-muitos entre bens e direitos, sem `OwnerId` singular em `Lot` ou `Building`;
- manter titularidade, locação e ocupação em dimensões independentes, com a ocupação no domínio responsável;
- admitir contratos simultâneos sobre a mesma unidade;
- distinguir relação ainda não consultada de relação inexistente;
- respeitar a [matriz de propriedade de dados](../referencias/matriz-de-propriedade-de-dados.md) e o modelo multiescala do [Sistema 13](13-simulacao-multiescala.md) (titularidade agregada, vagas de carteira e agentes identificados).

## 19.1. Escopo mínimo futuro

Uma primeira implementação deverá demonstrar:

1. Cadastro de um agente.
2. Associação de um agente a um imóvel.
3. Registro de titularidade.
4. Suporte a mais de um titular.
5. Distinção entre proprietário e ocupante.
6. Registro de uma relação contratual básica.
7. Transferência de titularidade com origem e destino.
8. Preservação das relações após salvar e carregar.
9. Consulta dos agentes afetados por uma operação fundiária.

Não é necessário começar com um mercado imobiliário completo, crédito bancário, comportamento individual avançado ou simulação jurídica detalhada.

# 20. CRITÉRIOS DE ACEITE FUTUROS

Uma implementação futura deverá demonstrar:

- Um agente pode possuir vários imóveis.
- Um imóvel pode possuir vários titulares.
- A propriedade pode ser pública ou privada.
- O proprietário pode ser diferente do ocupante.
- O administrador pode ser diferente do proprietário.
- Uma unidade pode possuir titularidade própria, conforme o pacote regional.
- Uma servidão pode existir sem transferência da propriedade.
- Uma garantia pode limitar a transferência de um imóvel.
- Uma locação pode existir sem transferência de titularidade.
- Um contrato encerrado não remove automaticamente a ocupação.
- Uma negociação não transfere direitos antes de sua conclusão.
- Uma aquisição pública identifica sua origem e instrumento.
- Uma desapropriação não ocorre sem o procedimento aplicável.
- Uma alteração fundiária identifica os direitos potencialmente afetados.
- Uma demolição não apaga automaticamente as relações patrimoniais do terreno.
- Uma disputa preserva a titularidade e as alegações anteriores.
- O estado atual pode ser reconstruído a partir das relações vigentes e dos registros necessários.
- O pacote regional fornece regras jurídicas sem modificar o Core.
- A simulação agregada não duplica agentes, propriedades ou relações.

# 21. QUESTÕES EM ABERTO

As questões abaixo deverão ser resolvidas antes das implementações correspondentes.

## 21.1. Identidade e estrutura dos agentes

1. Qual será o nível de detalhamento dos agentes na Fase 3?
2. Como representar empresas controladas por outras empresas?
3. Como representar fundos, trusts e estruturas coletivas?
4. Como representar sucessão, fusão, incorporação e encerramento de agentes?
5. Como relacionar agentes patrimoniais a pessoas, domicílios, famílias e empresas sem duplicar suas identidades nos domínios de Demografia, Economia e Ocupação, preservando a compatibilidade com os níveis de resolução definidos pelo Sistema 13?
6. Quais informações pessoais serão persistidas?
7. Como representar agentes externos ao território jogável?

## 21.2. Propriedade e direitos

8. Como o Core representará direitos simultâneos sobre um imóvel?
9. Como representar propriedade separada de terreno e construção?
10. Como tratar unidades condominiais e áreas comuns?
11. Como representar participações e frações de copropriedade?
12. Quais direitos serão suportados inicialmente pelo pacote USA?
13. Como resolver conflitos entre titularidade registrada e alegações de posse?
14. Como representar restrições e obrigações que acompanham o imóvel?
15. Como representar direitos que atravessam várias parcelas?

## 21.3. Contratos e relações de uso

16. Qual será o escopo inicial de locação e arrendamento?
17. Como representar contratos de duração indeterminada?
18. Como tratar renovação, reajuste e encerramento?
19. Como representar sublocação e transferência contratual?
20. Como tratar ocupação informal?
21. Como representar contratos com vários locadores ou locatários?
22. Como relacionar contratos a unidades, construções ou parcelas?

## 21.4. Mercado e comportamento

23. Quais decisões imobiliárias serão simuladas na Fase 3?
24. Como agentes identificam oportunidades de aquisição?
25. Como representar expectativa de valorização sem criar decisões deterministas demais?
26. Como separar preço anunciado, preço negociado e valor estimado?
27. Como representar imóveis vazios por diferentes motivos?
28. Como evitar que todos os incorporadores adotem a mesma estratégia?
29. Como relacionar investimento imobiliário a crédito e capacidade financeira?
30. Como representar concentração de propriedade?

## 21.5. Poder público e conflitos

31. Quais instrumentos de aquisição pública serão implementados primeiro?
32. Como representar desapropriação e contestação?
33. Como relacionar indenização à avaliação econômica?
34. Como tratar imóveis públicos administrados por outra entidade?
35. Como representar conflitos entre proprietários, ocupantes e autoridades?
36. Quais efeitos de inadimplência serão simulados?
37. Como representar decisões judiciais sem implementar um simulador jurídico?

## 21.6. Dados, desempenho e multiescala

38. Como representar milhares de titulares e contratos sem manter todos os agentes individualmente ativos?
39. Quais dados podem ser agregados por zona?
40. Quais relações precisam permanecer individualizadas?
41. Como preservar identidade e continuidade durante mudanças de resolução?
42. Como versionar direitos e contratos?
43. Como evitar duplicação de titularidade após desmembramentos e remembramentos?
44. Como controlar acesso a informações pessoais e financeiras?
45. Como garantir determinismo na geração e nas decisões dos agentes?

# 22. DIRETRIZ FINAL

O Sistema 09 deverá representar a dimensão humana, institucional e patrimonial da propriedade urbana.

Sua responsabilidade é mostrar quem possui direitos sobre os imóveis, quem os utiliza, quem os administra, quem investe, quem negocia e quem é afetado pelas transformações da cidade.

A propriedade não deve ser confundida com a geometria do terreno, a existência física da construção, a ocupação ou a autoridade administrativa.

O Sistema 02 organiza o território fundiário. O Sistema 01 mantém o ciclo de vida físico das construções. O Sistema 05 administra as obras e licenças. O Sistema 07 avalia os impactos territoriais. O Sistema 08 representa os valores e as proteções patrimoniais. O Sistema 13 coordena a resolução da simulação.

O Sistema 09 conecta esses domínios aos agentes e às relações que dão significado jurídico, econômico e institucional aos imóveis.

**A cidade não pertence automaticamente a quem a administra, não é utilizada apenas por quem a possui e não se transforma sem afetar os direitos e interesses de quem vive, trabalha e investe nela.**
