# Urbanworks — USA Regional System Reference

## Documento de referência funcional para o pacote regional dos Estados Unidos

**Status:** especificação de referência para o desenvolvimento do `packs/usa`.
**Objetivo:** documentar como funcionam os principais sistemas institucionais, fiscais, urbanísticos e administrativos
dos Estados Unidos que podem afetar a simulação de uma cidade no Urbanworks.

> **Dados de referência do pacote USA.** A presença de arquivos JSON não implica execução das regras. A Unity lê apenas identificação, nome e largura dos perfis de via.
> - a estrutura da seção 12;
> - os níveis de governo da seção 2.3 (condado, município, *township*, distrito escolar e distrito especial);
> - receitas com quem institui, quem arrecada e quem recebe (seção 3.4);
> - o imposto predial dividido entre várias entidades, inclusive o distrito escolar (seção 3.3 e adendo da seção 18);
> - os perfis estaduais da seção 10.
>
> O resto deste documento orienta as próximas fases. Os dados do pacote estão em [`packs/usa`](../../packs/usa/README.md).

---

## 1. Objetivo e princípios

O pacote americano deve representar uma cidade inserida no sistema institucional dos Estados Unidos, respeitando a
distribuição de competências entre governo federal, estadual e governos locais.

Não existe um modelo municipal único para todo o país. A organização dos governos locais, suas competências, fontes de
receita e responsabilidades variam conforme a legislação estadual.

O pacote deve seguir cinco princípios:

1. O Core permanece independente de países.
2. As regras específicas dos Estados Unidos ficam nos arquivos do pacote regional.
3. O modelo nacional representa estruturas comuns, não uma legislação municipal universal.
4. Diferenças estaduais devem ser configuráveis por perfis.
5. Dados simplificados para gameplay devem ser identificados como aproximações, nunca apresentados como estatísticas
   oficiais.

**Regra fundamental:** o pacote representa os Estados Unidos, mas não deve transformar Texas, Califórnia ou qualquer
outro estado em padrão nacional.

## 2. Organização territorial e governamental

### 2.1. Governo federal

O governo federal possui competências nacionais, incluindo:
- defesa nacional;
- relações exteriores;
- imigração e cidadania;
- política monetária;
- tributação federal;
- programas nacionais de assistência;
- regulamentação de atividades econômicas federais;
- financiamento de infraestrutura por programas federais;
- proteção ambiental em matérias de competência federal;
- financiamento de programas estaduais e locais.

O governo federal não administra diretamente a rotina de uma cidade comum. Para o Urbanworks, sua influência municipal
deve ocorrer principalmente por:
- transferências e subsídios federais;
- programas de infraestrutura;
- financiamento de habitação;
- programas de desenvolvimento econômico;
- regulamentações que condicionam determinadas atividades;
- exigências ambientais e de segurança aplicáveis.

**Importante:** imposto federal de renda não é receita municipal. Subsídios federais destinados a uma cidade são
transferências intergovernamentais, não arrecadação tributária municipal.

### 2.2. Governo estadual

Cada um dos 50 estados possui governo próprio, com competências importantes sobre:
- tributação estadual;
- legislação municipal;
- organização dos governos locais;
- educação pública;
- transporte estadual;
- segurança pública estadual;
- saúde pública;
- regulamentação de atividades econômicas;
- regras de construção e segurança;
- autorização e limitação dos poderes municipais;
- transferências estaduais para governos locais.

O estado pode determinar quais poderes uma cidade possui e quais procedimentos deve seguir. Alguns municípios possuem
maior autonomia por meio de mecanismos como *home rule* e cartas municipais (*city charters*). Essa autonomia não é
idêntica em todos os estados.

### 2.3. Governos locais

O Census Bureau reconhece cinco tipos básicos de governos locais:

| Tipo | Função geral |
|---|---|
| County | Governo do condado |
| Municipal | Cidade ou município incorporado |
| Township | Governo territorial local, onde existente |
| School District | Governo ou entidade educacional com autonomia própria |
| Special District | Distrito especializado em determinados serviços |

Os três primeiros são classificados como governos de propósito geral. School districts e special districts são
governos de propósito específico quando possuem autonomia suficiente para serem classificados como governos
independentes.

#### County

Pode ser responsável por:
- tribunais e administração judicial local;
- prisões e serviços correcionais;
- serviços policiais do condado;
- serviços de emergência;
- estradas do condado;
- saúde pública;
- registros imobiliários;
- avaliação e cobrança de tributos;
- planejamento territorial em áreas não incorporadas;
- serviços sociais.

A distribuição efetiva dessas funções varia por estado e condado.

#### Municipal Government

A cidade pode administrar:
- planejamento urbano;
- zoneamento;
- licenciamento de construções;
- ruas municipais;
- parques;
- saneamento;
- coleta de resíduos;
- abastecimento de água;
- bombeiros;
- polícia municipal;
- transporte local;
- desenvolvimento econômico;
- habitação;
- serviços administrativos.

Nem toda cidade presta diretamente todos esses serviços. Alguns podem ser fornecidos pelo condado, pelo estado, por
distritos especiais ou por empresas privadas e concessionárias.

#### Township

É uma estrutura territorial que existe em determinados estados. Pode exercer funções de:
- administração territorial;
- manutenção de estradas;
- serviços locais;
- planejamento;
- serviços comunitários.

Não deve ser obrigatório em todas as cidades do jogo.

#### School District

Os distritos escolares são uma característica particularmente importante do sistema americano. Podem possuir:
- administração própria;
- conselho escolar;
- orçamento próprio;
- arrecadação de *property tax*;
- receitas estaduais;
- transferências federais;
- responsabilidade pela educação pública local.

Nem todo distrito escolar é independente: em alguns estados e localidades, a educação é administrada por outro governo.

#### Special District

São entidades criadas para administrar funções específicas. Exemplos:
- Water District;
- Sewer District;
- Fire District;
- Transit District;
- Library District;
- Park District;
- Airport District;
- Hospital District;
- Flood Control District;
- Port District.

Podem possuir orçamento, receitas, administração e governança próprios.

**Diretriz para o jogo:** não obrigar o prefeito a controlar diretamente todos os serviços. A cidade deve poder
conviver com entidades externas ou compartilhadas.

## 3. Sistema tributário americano

O sistema tributário deve ser dividido em três níveis, mas sem presumir que todos os impostos sejam aplicáveis a todos
os municípios.

### 3.1. Federal taxes

Principais categorias:
- Federal Individual Income Tax;
- Federal Corporate Income Tax;
- Payroll Taxes;
- Excise Taxes;
- Customs Duties.

Para a simulação municipal, esses tributos não devem ser contabilizados diretamente como receita da prefeitura. O
governo federal pode transferir recursos para os governos locais por meio de programas e subsídios. Exemplos de
transferências:
- infraestrutura;
- transporte;
- habitação;
- desenvolvimento comunitário;
- programas sociais;
- recuperação de desastres.

### 3.2. State taxes

Dependendo do estado:
- State Individual Income Tax;
- State Corporate Income Tax;
- State Sales Tax;
- Motor Fuel Tax;
- Vehicle Registration Fees;
- Excise Taxes;
- Severance Taxes;
- Franchise Taxes.

Nem todos os estados cobram imposto estadual de renda individual. Alguns estados também permitem que governos locais
adicionem parcelas próprias a determinados tributos.

### 3.3. Municipal e local taxes

#### Property Tax

Tributação recorrente sobre imóveis e propriedades imobiliárias. É uma das principais fontes de receita dos governos
locais americanos. Pode financiar:
- governo municipal;
- condado;
- distrito escolar;
- distritos especiais;
- outras entidades tributárias locais.

**Atenção:** o órgão que avalia ou cobra o imposto não é necessariamente o único beneficiário da arrecadação. Em muitos
lugares, o condado participa da avaliação, cobrança e distribuição entre diferentes entidades tributárias. O modelo deve
permitir que uma propriedade gere receitas para mais de uma entidade. **A parte do distrito escolar não é despesa nem
receita do município** (adendo da seção 18).

#### Local Sales Tax

Tributação sobre determinadas vendas de bens e serviços. Pode existir em níveis estadual, municipal, de condado ou de
outras jurisdições autorizadas. A soma das parcelas estaduais e locais pode formar a alíquota total aplicada ao
consumidor. Nem todos os produtos e serviços possuem o mesmo tratamento tributário.

#### Local Income Tax

Algumas cidades e localidades cobram imposto local sobre renda ou salários. Não é uma regra nacional.

#### Business Taxes

Dependendo da jurisdição:
- Business License Tax;
- Gross Receipts Tax;
- Business and Occupation Tax;
- Franchise Tax;
- outros tributos locais sobre atividades comerciais.

#### Hotel and Tourism Taxes

Podem existir tributos sobre hospedagem e atividades turísticas.

#### Fees and Licenses

Receitas por serviços e autorizações:
- licenças comerciais;
- alvarás;
- licenças de construção;
- taxas de inspeção;
- licenças de ocupação;
- permissões especiais;
- taxas administrativas.

#### Special Assessments

Cobranças vinculadas a melhorias ou benefícios específicos, como obras de infraestrutura que valorizam ou atendem
determinadas propriedades. Não devem ser confundidas automaticamente com impostos gerais.

### 3.4. Como representar a arrecadação

Cada tributo deve possuir, no mínimo:
- identificador;
- nome;
- nível de competência;
- entidade arrecadadora;
- base tributável;
- alíquota ou regra de cálculo;
- entidade ou entidades beneficiárias;
- parcela transferida;
- destino da receita;
- condições de aplicação.

A arrecadação deve permitir distinguir:
1. receita própria municipal;
2. receita estadual;
3. receita federal;
4. receita recebida por transferência;
5. receita pertencente a distrito escolar ou especial;
6. receita proveniente de taxas e serviços.

O sistema não deve somar toda a arrecadação gerada no território como se pertencesse à prefeitura.

> **No passo 9**, as condições de aplicação ficaram de fora (pendência do ADR 0004). Os demais itens estão no formato:
> `id`, `name`, `leviedBy`, `collectedBy`, `base`, `rate`, `beneficiaries[]` com `share`, e `kind` (tributo,
> repasse, taxa, contribuição de melhoria).

## 4. Despesas e serviços públicos

Uma cidade americana pode possuir despesas em diferentes categorias.

### 4.1. Administração

- salários de servidores;
- administração municipal;
- manutenção de prédios públicos;
- serviços jurídicos;
- tecnologia;
- fiscalização;
- atendimento ao cidadão;
- gestão financeira.

### 4.2. Public Safety

- polícia;
- bombeiros;
- serviços de emergência;
- prevenção de incêndios;
- fiscalização de segurança;
- gestão de emergências.

Esses serviços podem ser municipais, do condado, de distritos especiais ou compartilhados.

### 4.3. Public Works

- manutenção de ruas;
- pavimentação;
- pontes;
- drenagem;
- iluminação pública;
- manutenção de espaços públicos;
- sinalização;
- limpeza urbana.

### 4.4. Utilities

- abastecimento de água;
- tratamento de esgoto;
- drenagem pluvial;
- energia;
- gás;
- resíduos sólidos.

Nem todos são administrados pela prefeitura. Podem ser prestados por empresas privadas, empresas públicas, autoridades
regionais ou special districts.

### 4.5. Parks and Recreation

- parques;
- áreas verdes;
- playgrounds;
- instalações esportivas;
- centros comunitários;
- bibliotecas;
- espaços culturais.

### 4.6. Education

A educação pública deve ser tratada com atenção especial. Em muitos lugares, a escola pública é financiada por uma
combinação de:
- property taxes;
- recursos estaduais;
- recursos federais;
- outras receitas educacionais.

O orçamento escolar não deve ser automaticamente incorporado ao orçamento municipal.

### 4.7. Transportation

- manutenção de ruas;
- transporte público;
- infraestrutura de ônibus;
- terminais;
- corredores de transporte;
- infraestrutura cicloviária;
- pontes e vias regionais.

O financiamento pode envolver recursos municipais, estaduais, federais e de autoridades de transporte.

## 5. Planejamento urbano e zoneamento

O zoneamento é um dos sistemas mais importantes para o Urbanworks. Nos Estados Unidos, o planejamento territorial e o
zoneamento são predominantemente regulamentados em nível estadual e local. A autoridade municipal deriva da legislação
estadual. Em áreas incorporadas, a cidade normalmente possui papel central. Em áreas não incorporadas, o condado pode
exercer essa função.

### 5.1. Comprehensive Plan

É o plano diretor ou planejamento abrangente da localidade. Pode tratar de:
- uso do solo;
- habitação;
- transporte;
- desenvolvimento econômico;
- infraestrutura;
- preservação ambiental;
- parques;
- crescimento urbano;
- expansão territorial.

Sua força jurídica varia de acordo com o estado e a legislação local.

### 5.2. Zoning

O zoneamento determina usos permitidos e parâmetros de ocupação. Categorias que podem ser representadas:
- Residential;
- Commercial;
- Industrial;
- Mixed Use;
- Agricultural;
- Public / Institutional;
- Open Space;
- Special Purpose.

Exemplos de parâmetros:
- usos permitidos;
- usos condicionais;
- densidade;
- altura máxima;
- recuos;
- ocupação do terreno;
- área construída;
- estacionamento;
- lotes mínimos;
- restrições ambientais.

Não existe uma tabela nacional única de zoneamento.

### 5.3. Subdivision Regulations

Regulamentam a divisão de terrenos e criação de lotes. Podem controlar:
- dimensões dos lotes;
- acesso viário;
- infraestrutura;
- servidões;
- drenagem;
- ruas internas;
- espaços públicos.

### 5.4. Zoning Variance e Special Use Permit

A legislação local pode permitir exceções ou autorizações específicas. Exemplos:
- *variance*: exceção a determinado parâmetro do zoneamento;
- *conditional use permit*: autorização condicionada para um uso específico;
- *special use permit*: autorização especial prevista na regulamentação local.

Não implementar todo o processo jurídico no passo 9. Entretanto, o formato do pacote deve permitir expandir as regras
posteriormente.

## 6. Construção e códigos técnicos

Os Estados Unidos não possuem um único código nacional de construção aplicável uniformemente a todas as cidades. Os
estados e governos locais adotam, modificam e fiscalizam códigos técnicos. Entre os principais referenciais:
- International Building Code (IBC);
- International Residential Code (IRC);
- International Fire Code (IFC);
- International Mechanical Code (IMC);
- International Plumbing Code (IPC);
- National Electrical Code (NEC);
- International Energy Conservation Code (IECC).

Esses códigos são referências técnicas que precisam ser adotadas pela jurisdição competente para produzir efeitos locais.
O pacote regional deve futuramente permitir diferenças relacionadas a:
- segurança estrutural;
- incêndios;
- instalações elétricas;
- instalações hidráulicas;
- eficiência energética;
- acessibilidade;
- resistência a terremotos;
- resistência a furacões;
- riscos de inundação;
- condições climáticas.

Não implementar um sistema completo de códigos de construção no passo 9.

## 7. Habitação e tipos de construção

O pacote deve reconhecer diferentes categorias de uso e construção.

### 7.1. Residential

- Single-Family Detached;
- Single-Family Attached;
- Townhouse;
- Duplex;
- Multifamily;
- Apartment Building;
- Condominium;
- Manufactured Housing.

### 7.2. Commercial

- Retail;
- Office;
- Restaurant;
- Hotel;
- Shopping Center;
- Service Establishment.

### 7.3. Industrial

- Warehouse;
- Manufacturing;
- Distribution Center;
- Industrial Facility.

### 7.4. Institutional and Public

- School;
- University;
- Hospital;
- Government Building;
- Library;
- Police Station;
- Fire Station;
- Community Center.

Essas categorias são classificações funcionais para o jogo, não uma lista universal de classes legais. O arquivo
`buildings.json` deve descrever padrões de construção e usos compatíveis, sem implementar economia ou demanda nesta
etapa.

## 8. Infraestrutura e entidades regionais

O pacote deve reconhecer que parte da infraestrutura pode ser administrada fora da prefeitura. Entidades possíveis:
- Water Authority;
- Sewer Authority;
- Transit Authority;
- Regional Planning Commission;
- Port Authority;
- Airport Authority;
- Public Utility District;
- Fire Protection District;
- School District.

Essas entidades podem possuir:
- área de atuação;
- orçamento;
- receitas próprias;
- transferências;
- autoridade administrativa;
- serviços prestados.

Para o passo 9, basta garantir que a estrutura regional não pressuponha que tudo pertence ao governo municipal. A
simulação de suas operações pertence às fases futuras.

## 9. Formas de governo municipal

Não existe uma única estrutura administrativa para todas as cidades americanas. Modelos importantes:

### 9.1. Mayor-Council

- prefeito;
- conselho municipal;
- poderes executivos do prefeito;
- poderes legislativos do conselho.

O prefeito pode possuir poderes fortes ou limitados, dependendo da carta municipal e da legislação estadual.

### 9.2. Council-Manager

- conselho municipal eleito;
- prefeito frequentemente com papel político e cerimonial;
- *city manager* profissional responsável pela administração executiva.

Nesse modelo, o prefeito não necessariamente controla diretamente toda a administração municipal.

### 9.3. Commission

Modelo em que comissários eleitos administram diferentes áreas do governo, podendo acumular funções legislativas e
executivas.

### 9.4. Home Rule e City Charter

A autonomia municipal pode depender de:
- constituição estadual;
- legislação estadual;
- carta municipal;
- classificação da cidade;
- poderes delegados.

**Diretriz para o Urbanworks:** a estrutura política deve permitir diferentes distribuições de poder entre prefeito,
conselho e administração profissional. Não presumir que todo município funciona como uma prefeitura brasileira. A
implementação política detalhada pertence à Fase 3 e às fases posteriores.

## 10. Perfis estaduais

O pacote deve separar a estrutura nacional dos perfis estaduais. Estrutura prevista: `packs/usa/states/`.

### 10.1. Generic US State

Perfil ilustrativo para iniciar a validação do jogo. Características propostas:
- imposto estadual sobre vendas: 4,0%;
- property tax: 1,0%;
- financiamento escolar híbrido;
- combinação de property tax e transferências estaduais para educação;
- zoneamento predominantemente local;
- códigos de construção baseados em referências-modelo adotadas pela jurisdição.

**Identidade do perfil:** estado americano genérico, com tributação imobiliária moderada, imposto estadual sobre vendas
e financiamento escolar compartilhado. Não representa a média estatística dos 50 estados, nem corresponde a um estado
real. Os valores são parâmetros de gameplay para validação técnica.

### 10.2. Texas

Perfil ilustrativo simplificado:
- sem imposto estadual individual sobre renda;
- state sales tax: 6,25%;
- property tax aproximado: 1,8%;
- forte importância da tributação imobiliária local;
- financiamento escolar com participação de tributos imobiliários e recursos estaduais.

Os números são aproximações para o jogo, não uma descrição de uma alíquota efetiva universal. O property tax varia
conforme jurisdição, avaliação e entidades tributárias locais.

### 10.3. California

Perfil ilustrativo simplificado:
- imposto estadual individual sobre renda;
- state sales tax: 7,25%;
- property tax aproximado: 0,7%;
- regras estaduais importantes sobre tributação imobiliária;
- códigos de construção estaduais com atenção a riscos como terremotos e incêndios.

Os números são aproximações para o jogo. A alíquota efetiva de vendas pode incluir parcelas locais, e a tributação
imobiliária varia conforme regras e encargos aplicáveis.

### 10.4. Outros estados

Não criar perfis inventados para os demais estados no passo 9. A estrutura deve permitir que novos arquivos estaduais
sejam adicionados posteriormente, com documentação e dados verificados.

## 11. Estrutura econômica e financeira da cidade

O Urbanworks deve futuramente separar:
- orçamento municipal;
- orçamento estadual;
- orçamento federal;
- orçamento escolar;
- orçamento de distritos especiais;
- receitas de serviços e utilidades;
- transferências intergovernamentais.

Uma mesma cidade pode ter várias entidades públicas arrecadando e gastando recursos dentro de seu território. A
prefeitura não deve receber automaticamente toda receita produzida na cidade.

### 11.1. Receitas municipais possíveis

- Property Tax;
- Local Sales Tax;
- Local Income Tax, quando permitido;
- Business Taxes;
- Fees and Licenses;
- Utility Charges;
- Parking Fees;
- Fines and Penalties;
- Special Assessments;
- State Transfers;
- Federal Grants;
- Revenue Sharing.

### 11.2. Despesas municipais possíveis

- administração;
- segurança pública;
- obras públicas;
- transporte;
- saneamento;
- resíduos;
- parques;
- habitação;
- desenvolvimento econômico;
- manutenção;
- serviço da dívida.

### 11.3. Dívida municipal

Governos locais americanos podem utilizar instrumentos de financiamento e emissão de dívida, incluindo *municipal
bonds*. A dívida pode financiar projetos de capital e infraestrutura, observadas as regras legais e fiscais aplicáveis.
A implementação do sistema de dívida pertence à Fase 3.

## 12. O que deve ser implementado no passo 9

O objetivo imediato não é simular toda a sociedade americana. É criar a base de dados regional necessária para as
próximas fases.

### 12.1. Arquivos do pacote

`packs/usa/`:
- `pack.json`;
- `tax-table.json`;
- `zoning.json`;
- `classes.json`;
- `states/texas.json`;
- `states/california.json`;
- `states/generic.json`;
- `buildings.json`;
- `README.md`.

### 12.2. Conteúdo mínimo esperado

**pack.json:** ID `usa`; nome `United States`; versão do schema; status `ea`.

**tax-table.json:** representar:
- a competência federal, estadual e municipal;
- os impostos;
- a base tributável;
- as alíquotas;
- o destino das receitas;
- as transferências;
- a parcela destinada ao governo municipal.

Regras:
- Federal Income Tax não deve gerar receita municipal;
- Federal Grants podem gerar transferência municipal;
- State Sales Tax pode ter parcela municipal, quando configurada;
- Property Tax pode financiar diferentes entidades locais.

**zoning.json:** representar classes e parâmetros de zoneamento configuráveis. Não assumir que os parâmetros são
uniformes em todos os estados.

**classes.json:** representar as categorias de uso e classes construtivas previstas para o pacote.

**buildings.json:** representar padrões e categorias de edifícios compatíveis com as classes do pacote.

**states/:** conter os perfis genérico, Texas e Califórnia conforme os parâmetros ilustrativos documentados.

> **Como ficou no passo 9:** o `classes.json` traz as faixas de renda relativas à renda mediana da área (estrutura da
> Fase 5). As categorias de edifício (seção 7) ficam no campo `category` de cada arquétipo do `buildings.json`, e as
> categorias de uso do solo nas zonas do `zoning.json`.

## 13. O que NÃO deve ser implementado agora

Não antecipar:
- economia completa;
- mercado imobiliário;
- aluguel;
- famílias;
- residentes individuais;
- renda individual;
- demanda de moradia;
- empregos;
- tráfego;
- orçamento dinâmico;
- dívida municipal;
- sistema escolar operacional;
- simulação de polícia e bombeiros;
- sistema político completo;
- eleições;
- negociação política;
- legislação completa de cada estado;
- códigos técnicos completos de construção;
- integração com dados governamentais em tempo real;
- pacote brasileiro.

Esses sistemas serão desenvolvidos nas fases apropriadas.

## 14. Requisitos de arquitetura

1. O Core não pode conter referências específicas a `usa`, `brazil` ou `brasil`.
2. As regras americanas devem estar nos arquivos do pacote.
3. O Core deve interpretar modelos genéricos.
4. O carregador deve ser síncrono para pacotes locais.
5. O carregador recebe uma função que fornece Streams; o Core não acessa o sistema de arquivos diretamente.
6. Dados inválidos devem gerar erros estruturados, sem regras regionais fictícias.
7. O pacote deve ser versionado.
8. A referência ao pacote e ao perfil estadual deve ser persistida no save.
9. A migração do save v1 para v2 deve continuar abrindo os saves antigos.
10. O pacote regional não deve duplicar fontes de verdade das regras de lote.

## 15. Critérios de qualidade e testes

O pacote deve ser validado por testes que confirmem:
- carregamento completo do pacote USA;
- identificação do perfil estadual;
- carregamento da hierarquia tributária;
- distinção entre arrecadação e transferência;
- distinção entre receita municipal e receita de outras entidades;
- carregamento das categorias de zoneamento;
- carregamento das classes de construção;
- carregamento dos padrões de edifícios;
- funcionamento do perfil Generic US State;
- funcionamento dos perfis Texas e California;
- ausência de referências nacionais específicas no código-fonte do Core;
- compatibilidade dos saves antigos;
- ausência de regressões na geometria e nos lotes.

Os valores tributários dos perfis ilustrativos devem ser testados como dados do pacote, não como constantes do Core.

## 16. Referências para pesquisa e validação

Priorizar fontes oficiais e institucionais.

**Organização governamental**
- U.S. Census Bureau — Government Organization & Structure: https://www.census.gov/topics/public-sector/government-organization/about.html
- U.S. Census Bureau — Individual State Descriptions: https://www.census.gov/programs-surveys/gus/data/datasets.html
- U.S. Census Bureau — Census of Governments: https://www.census.gov/programs-surveys/cog/about.html

**Tributação**
- USA.gov — State and Local Taxes: https://www.usa.gov/state-taxes
- U.S. Census Bureau — Quarterly Summary of State and Local Tax Revenue: https://www.census.gov/programs-surveys/qtax/about.html
- Tax Policy Center — Sources of State and Local Government Revenue: https://taxpolicycenter.org/briefing-book/what-are-sources-revenue-state-and-local-governments

**Zoneamento e planejamento**
- New York State — Local Government Handbook: https://dos.ny.gov/local-government-handbook
- Referência sobre planejamento e zoneamento nos EUA: https://www.dlapiperrealworld.com/law/index.html?c=US&s=legislation-and-planning-zoning-controls&t=zoning

**Construção**
- NIST — Understanding Building Codes: https://www.nist.gov/buildings-construction/understanding-building-codes
- FEMA — Building Codes Toolkit: https://www.fema.gov/emergency-managers/risk-management/building-science/building-codes
- U.S. Department of Energy — Building Energy Codes: https://www.energycodes.gov/codes-101/develop-adopt-implement-comply

**Transporte e infraestrutura**
- U.S. Department of Transportation — Funding and Financing: https://www.transportation.gov/grants/dot-navigator/overview-funding-and-financing-usdot
- Federal Highway Administration — Our Nation's Highways: https://www.fhwa.dot.gov/policyinformation/pubs/our_nations_highways_2026/funding_spending.cfm

## 17. Decisão final de produto

O pacote americano deve ser uma representação funcional e extensível dos Estados Unidos, não uma coleção de números
soltos. A cidade precisa existir dentro de uma estrutura em que:
- o governo federal influencia por legislação, programas e transferências;
- o estado define parte importante das competências e regras;
- a prefeitura administra os serviços e as políticas sob sua autoridade;
- condados, distritos escolares e distritos especiais podem possuir receitas e responsabilidades próprias;
- o zoneamento determina o desenvolvimento territorial;
- os códigos de construção condicionam as edificações;
- os impostos e as taxas financiam diferentes entidades;
- as decisões políticas municipais produzem consequências econômicas e espaciais.

**Princípio de implementação:** construir agora uma estrutura regional correta e suficiente para a Fase 1, sem
antecipar a simulação completa. O pacote deve permitir que o Urbanworks evolua para uma simulação municipal americana
convincente, sem precisar reescrever o Core quando novos estados e sistemas forem adicionados.

## 18. Adendo — sistema escolar americano

A educação pública americana é organizada em **distritos escolares**: entidades de governo muitas vezes independentes
da prefeitura, com orçamento próprio, poder de tributar via *property tax* e regras de matrícula. A mecânica descrita
no [Modelo de Produto, seção 11.4](../02-modelo-de-produto.md) parte disto:

- **o imposto predial financia várias entidades**: no `packs/usa`, 50% vai para o distrito escolar, e o restante é
  dividido entre cidade, condado e distrito especial;
- **a escola não é despesa do município**: o orçamento escolar vem da parte do imposto predial e dos repasses
  estaduais e federais de educação, e é separado do orçamento municipal (Plano Estratégico, Fase 3);
- **zonas de matrícula, qualidade da escola e *open enrollment*** são simulação (Fases 3 e 5), não dados do passo 9.

No passo 9 só se garante que a tabela tributária aceita o distrito escolar como beneficiário e que o perfil estadual
declara o financiamento escolar. Não há classes `School` nem `SchoolDistrict` no Core, nem lógica de zonas escolares.
