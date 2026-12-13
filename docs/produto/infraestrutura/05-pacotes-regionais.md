# URBANWORKS — PACOTES REGIONAIS DE INFRAESTRUTURA

**Arquivo:** `docs/produto/infraestrutura/05-pacotes-regionais.md`  
**Identificador:** `DOC-URB-INFRA-006`  
**Versão:** 0.1 — Diretrizes de organização e expansão regional  
**Data:** 13/12/2026  
**Status:** Proposta documental para revisão  
**Natureza:** Documento complementar ao Catálogo Mestre de Infraestrutura.

---

# 1. Propósito

Este documento define como o Urbanworks deverá organizar, representar, distribuir e expandir as particularidades regionais de sua infraestrutura.

O objetivo é permitir que o jogo represente diferentes países e contextos territoriais com fidelidade visual, geométrica e funcional, sem criar um motor independente para cada região.

As diferenças regionais podem envolver:

- Tipologias viárias.
- Classificações funcionais.
- Nomenclaturas.
- Dimensões de referência.
- Unidades de medida.
- Regras de circulação.
- Sinalização vertical e horizontal.
- Infraestrutura cicloviária e pedonal.
- Transporte coletivo e ferroviário.
- Estruturas especiais.
- Materiais e características construtivas.
- Elementos urbanos característicos.
- Convenções visuais e recursos de apresentação.
- Referências técnicas e normativas.

Um pacote regional deverá reunir essas informações de maneira organizada, rastreável e compatível com os recursos disponíveis no produto.

**Princípio central: o Urbanworks deverá adaptar a representação da infraestrutura ao contexto regional, sem fragmentar sua arquitetura em motores nacionais independentes.**

# 2. Relação com os documentos do catálogo

Este documento integra a estrutura oficial:

```text
docs/
└── produto/
    └── infraestrutura/
        ├── 00-catalogo-mestre-infraestrutura.md
        ├── 01-tipologias-e-referencias.md
        ├── 02-elementos-e-secoes-transversais.md
        ├── 03-conexoes-e-intersecoes.md
        ├── 04-estruturas-especiais.md
        └── 05-pacotes-regionais.md
```

Cada documento possui uma responsabilidade distinta:

| Documento | Responsabilidade |
|---|---|
| `00` | Princípios, inventário e organização geral do catálogo. |
| `01` | Tipologias reais, classificações e referências técnicas e visuais. |
| `02` | Elementos modulares, dimensões e seções transversais. |
| `03` | Conexões, interseções, rampas e intercâmbios. |
| `04` | Pontes, viadutos, túneis e estruturas especiais. |
| `05` | Organização das particularidades regionais e expansão internacional. |

O pacote regional não deverá duplicar o inventário universal nem substituir as definições técnicas dos demais documentos.

Ele deverá identificar quais informações regionais se aplicam às tipologias, elementos, conexões e estruturas documentadas nos outros arquivos.

# 3. Princípios fundamentais

## 3.1. Separação entre regras universais e particularidades regionais

O Urbanworks deverá distinguir dois grupos de informações.

**Camada universal:**

- Conceitos geométricos.
- Sistemas de coordenadas.
- Construção e edição de infraestrutura.
- Composição modular.
- Conectividade.
- Representação de superfícies e estruturas.
- Regras fundamentais de integridade.
- Sistemas de persistência.
- Operações geométricas e comportamentos gerais.

**Camada regional:**

- Nomes e classificações locais.
- Perfis predefinidos.
- Dimensões de referência.
- Convenções de sinalização.
- Regras regionais de circulação.
- Elementos característicos.
- Materiais e estilos visuais.
- Preferências de apresentação.
- Referências técnicas e normativas.

Uma particularidade regional não deverá ser incorporada ao motor como uma exceção permanente quando puder ser representada por dados e regras configuráveis.

Entretanto, uma característica regional que exija geometria, comportamento ou operação ainda não suportada deverá ser tratada como uma lacuna real de engenharia.

## 3.2. Nenhuma região deverá limitar o catálogo universal

Um pacote regional não poderá restringir a capacidade de composição do jogador.

O jogador deverá continuar podendo:

- Criar seções transversais próprias.
- Alterar dimensões.
- Combinar elementos compatíveis.
- Construir infraestruturas incomuns.
- Reproduzir referências de outras regiões.
- Criar cidades fictícias com combinações não convencionais.
- Utilizar elementos de diferentes tradições de infraestrutura.

Os pacotes regionais deverão oferecer referências e configurações prontas, não impor fronteiras artificiais à construção.

## 3.3. Regionalização não significa homogeneidade territorial

Um país não deverá ser tratado como se possuísse uma única infraestrutura uniforme.

Diferenças podem existir entre:

- Estados e províncias.
- Municípios.
- Regiões metropolitanas.
- Áreas rurais.
- Áreas históricas.
- Regiões industriais.
- Regiões climáticas.
- Contextos topográficos.
- Períodos históricos.

Um pacote nacional poderá conter referências gerais e permitir subdivisões ou variantes locais.

O Urbanworks não deverá transformar uma característica observada em uma cidade específica em uma regra universal para todo o país.

## 3.4. Fidelidade baseada em referências

Toda particularidade apresentada como característica real de uma região deverá possuir referência identificável.

Não deverão ser inventados padrões nacionais, dimensões normativas ou convenções de sinalização para preencher lacunas documentais.

Quando uma informação ainda não estiver confirmada, deverá ser classificada como pesquisa pendente ou hipótese de trabalho.

---

# 4. Modelo de organização regional

A organização regional deverá admitir diferentes níveis de abrangência.

## 4.1. Níveis territoriais

| Nível | Escopo | Exemplo |
|---|---|---|
| Global | Convenções e conceitos compartilhados | Unidades internas e conceitos geométricos. |
| Continental ou supranacional | Referências compartilhadas por diferentes países | European Baseline. |
| Nacional | Particularidades de um país | USA, Brazil, Canada. |
| Subnacional | Estado, província ou divisão equivalente | Estados norte-americanos ou províncias canadenses. |
| Local | Município, região metropolitana ou contexto específico | Centro histórico, área metropolitana ou distrito. |

Esses níveis representam uma organização conceitual. Não significam que todos precisarão existir como pacotes independentes desde a primeira versão.

## 4.2. Herança e sobreposição

Um pacote mais específico poderá complementar um pacote mais abrangente.

Exemplo conceitual:

```text
Global Baseline
    └── United States
          ├── California
          │     └── San Francisco
          ├── Texas
          └── New York
```

A relação não deverá significar que todas as propriedades sejam herdadas automaticamente.

Cada propriedade deverá declarar seu comportamento de composição:

- Herança direta.
- Substituição.
- Complementação.
- Restrição.
- Incompatibilidade.
- Ausência de definição.

Uma configuração local poderá substituir uma dimensão de referência, acrescentar uma tipologia ou definir uma convenção visual específica, desde que isso seja explicitamente permitido.

## 4.3. Conflitos entre pacotes

Quando dois pacotes aplicarem definições diferentes à mesma propriedade, o sistema deverá identificar o conflito.

Não deverá resolver divergências silenciosamente por ordem de carregamento ou por preferência implícita.

O resultado deverá ser determinístico e verificável.

A política definitiva de resolução de conflitos deverá ser formalizada em decisão arquitetural antes de sua implementação.

---

# 5. Pacotes regionais candidatos

O Catálogo Mestre identifica os seguintes candidatos iniciais:

| Código | Região | Nome |
|---|---|---|
| `USA` | Estados Unidos | United States |
| `CAN` | Canadá | Canada |
| `BRA` | Brasil | Brazil |
| `GBR` | Reino Unido | United Kingdom |
| `EUR` | Referência europeia | European Baseline |
| `AUS` | Austrália | Australia |
| `JPN` | Japão | Japan |

Esses identificadores são uma proposta de organização inicial, não uma declaração de cobertura já existente.

A ordem de desenvolvimento deverá considerar a estratégia de produto, a disponibilidade de referências, a relevância para o jogador e a capacidade de validação.

## 5.1. USA — United States

**Prioridade inicial do produto: US-First.**

O primeiro pacote regional deverá servir como referência de organização e validação para a arquitetura regional.

Sua cobertura de pesquisa deverá contemplar:

- Nomenclaturas norte-americanas.
- Classificação funcional da FHWA.
- Ruas urbanas e suburbanas.
- Rodovias e vias de acesso controlado.
- Sistemas de transporte coletivo.
- Infraestrutura ferroviária.
- Infraestrutura cicloviária e pedonal.
- Estacionamento e organização do meio-fio.
- Sinalização e controle de tráfego.
- Acessibilidade.
- Infraestrutura rural, industrial e metropolitana.
- Pontes, viadutos, túneis e intercâmbios.

O pacote não deverá representar uma cidade norte-americana idealizada como padrão de todo o território.

Deverá permitir diferentes contextos, incluindo centros urbanos densos, bairros residenciais, áreas suburbanas, cidades históricas, corredores comerciais e regiões metropolitanas.

A classificação funcional deverá manter sua relação com as referências norte-americanas, sem confundir hierarquia funcional com seção transversal.

## 5.2. CAN — Canada

A pesquisa deverá considerar as particularidades canadenses e as diferenças entre províncias e municípios.

Áreas de investigação:

- Nomenclaturas e classificações locais.
- Unidades de medida utilizadas em diferentes contextos.
- Infraestrutura urbana e rodoviária.
- Sistemas de transporte coletivo.
- Infraestrutura cicloviária e pedonal.
- Sinalização.
- Acessibilidade.
- Materiais e soluções construtivas.
- Infraestrutura adaptada a condições climáticas específicas.

Não se deverá presumir que todas as províncias adotem as mesmas convenções ou referências técnicas.

## 5.3. BRA — Brazil

A pesquisa deverá contemplar a diversidade da infraestrutura brasileira.

Áreas de investigação:

- Ruas locais e vias de bairro.
- Avenidas e corredores urbanos.
- Vias arteriais e coletoras.
- Rodovias federais, estaduais e municipais.
- Infraestrutura de ônibus.
- Corredores e faixas exclusivas.
- BRT.
- Sistemas ferroviários urbanos.
- Ciclovias e ciclofaixas.
- Calçadas e travessias.
- Estacionamento e meio-fio.
- Sinalização vertical e horizontal.
- Acessibilidade.
- Pontes, viadutos e túneis.
- Infraestrutura urbana em áreas densas e informais.
- Particularidades regionais de materiais e construção.

A pesquisa deverá considerar referências nacionais e também as diferenças entre estados e municípios.

Não se deverá tratar o padrão de uma capital como representação suficiente de todo o Brasil.

## 5.4. GBR — United Kingdom

A pesquisa deverá considerar as convenções próprias do Reino Unido.

Áreas de investigação:

- Hierarquia e classificação das vias.
- Ruas residenciais e comerciais.
- Estradas e vias de acesso controlado.
- Rotatórias.
- Infraestrutura cicloviária.
- Transporte coletivo.
- Infraestrutura ferroviária.
- Sinalização.
- Travessias e acessibilidade.
- Elementos de desenho urbano.
- Particularidades de centros históricos e áreas densas.

O pacote deverá preservar a nomenclatura e as classificações próprias do contexto britânico, sem convertê-las artificialmente em equivalentes norte-americanos.

## 5.5. EUR — European Baseline

O European Baseline deverá funcionar como uma camada de referência supranacional, não como a representação de um país inexistente.

Sua finalidade será organizar referências e convenções compartilhadas quando houver fundamento para isso.

A pesquisa deverá distinguir:

- Elementos comuns entre diferentes países.
- Recomendações ou diretrizes supranacionais.
- Normas nacionais.
- Práticas municipais.
- Particularidades locais.

O pacote não deverá apagar as diferenças entre países europeus.

Quando uma solução depender de uma norma nacional ou municipal, deverá ser associada ao pacote correspondente, e não apresentada como padrão europeu universal.

## 5.6. AUS — Australia

Áreas de investigação:

- Classificação viária.
- Ruas urbanas e suburbanas.
- Rodovias.
- Interseções e rotatórias.
- Infraestrutura cicloviária.
- Transporte coletivo.
- Infraestrutura ferroviária.
- Sinalização.
- Acessibilidade.
- Materiais e características construtivas.
- Particularidades territoriais e climáticas.

A pesquisa deverá considerar diferenças entre estados e territórios.

## 5.7. JPN — Japan

Áreas de investigação:

- Ruas locais e residenciais.
- Vias urbanas de diferentes hierarquias.
- Ruas estreitas.
- Infraestrutura de acesso local.
- Rodovias e vias expressas.
- Interseções e conexões.
- Infraestrutura ferroviária.
- Estações e acessos.
- Infraestrutura pedonal.
- Ciclovias e circulação compartilhada.
- Sinalização.
- Elementos urbanos característicos.
- Infraestrutura em áreas de alta densidade.

O pacote deverá contemplar a diversidade entre centros urbanos densos, áreas residenciais, cidades menores e regiões rurais.

---

# 6. Conteúdo obrigatório de um pacote regional

Cada pacote deverá possuir uma ficha de identificação e um conjunto organizado de dados.

## 6.1. Identificação

Informações mínimas:

- Identificador único.
- Nome oficial.
- Nome localizado.
- Código regional.
- Nível territorial.
- Idiomas suportados.
- Descrição.
- Versão.
- Estado de maturidade.
- Data de criação.
- Data da última revisão.
- Responsável pela curadoria, quando aplicável.

## 6.2. Unidades e apresentação dimensional

O pacote deverá declarar:

- Unidade de apresentação preferencial.
- Unidades alternativas suportadas.
- Formatação de valores.
- Precisão decimal apresentada.
- Convenções de arredondamento.
- Nomes localizados das unidades.

A unidade de apresentação não deverá determinar a precisão interna da geometria.

**Diretriz proposta:** o domínio deverá manter uma representação dimensional consistente e independente da unidade regional apresentada na interface.

A conversão de unidades deverá ocorrer nas fronteiras de entrada, apresentação e importação, sem acumular erros de arredondamento na geometria.

A unidade interna definitiva ainda deverá ser confirmada pela arquitetura e formalizada em ADR, se necessário.

## 6.3. Classificação funcional e hierarquia

O pacote poderá fornecer:

- Sistemas regionais de classificação.
- Categorias funcionais.
- Nomenclaturas.
- Relações entre categorias.
- Critérios de aplicação.
- Referências técnicas.

A classificação funcional deverá ser independente da composição física.

Uma via arterial, por exemplo, poderá apresentar diferentes seções transversais, desde que sua função e suas condições operacionais sejam coerentes.

O pacote não deverá impor equivalência automática entre classificações de países diferentes.

Quando existir uma correspondência aproximada, ela deverá ser documentada como mapeamento de referência, não como identidade técnica.

## 6.4. Tipologias e perfis predefinidos

O pacote deverá poder fornecer:

- Tipologias regionais.
- Perfis prontos.
- Variações de composição.
- Configurações de seção transversal.
- Regras de aplicação.
- Referências visuais.
- Dimensões de referência.
- Compatibilidades.

Os perfis deverão reutilizar os elementos e sistemas definidos no catálogo geral.

Um pacote não deverá criar uma nova implementação de uma avenida apenas porque a nomenclatura local é diferente.

Quando duas tipologias forem conceitualmente equivalentes, mas apresentarem diferenças dimensionais, operacionais ou geométricas, essas diferenças deverão ser registradas.

## 6.5. Sinalização e marcações

O pacote poderá fornecer:

- Placas.
- Símbolos.
- Marcações viárias.
- Linhas de separação.
- Faixas de pedestres.
- Símbolos cicloviários.
- Sinalização de orientação.
- Sinalização de advertência.
- Sinalização regulamentar.
- Elementos de controle de tráfego.

Cada recurso deverá possuir identificação, contexto de uso, referência e variante visual.

A aparência não deverá ser confundida com comportamento.

Uma placa poderá possuir representação visual regional, enquanto sua regra de aplicação deverá ser definida por um sistema operacional compatível.

## 6.6. Transporte coletivo e ferroviário

O pacote poderá definir referências regionais para:

- Ônibus convencional.
- Faixas exclusivas.
- Corredores de ônibus.
- BRT.
- Bonde.
- VLT.
- Metrô.
- Trem urbano.
- Trem regional.
- Infraestrutura ferroviária de superfície.
- Estações e plataformas.
- Paradas e abrigos.

A existência de uma nomenclatura regional não deverá obrigar o sistema a tratar tecnologias diferentes como se fossem equivalentes.

As diferenças de operação, geometria, infraestrutura e prioridade deverão continuar representadas pelos sistemas especializados correspondentes.

## 6.7. Infraestrutura cicloviária e pedonal

O pacote poderá fornecer referências para:

- Ciclovias segregadas.
- Ciclofaixas.
- Faixas compartilhadas.
- Rotas cicláveis.
- Calçadas.
- Travessias.
- Áreas de pedestres.
- Ruas compartilhadas.
- Acessos e rampas.
- Elementos de acessibilidade.

As definições deverão preservar as diferenças entre infraestrutura segregada, compartilhada e integrada ao tráfego geral.

## 6.8. Estruturas especiais

Os pacotes poderão fornecer variantes regionais de:

- Pontes.
- Viadutos.
- Túneis.
- Passagens inferiores.
- Estruturas de contenção.
- Elementos de drenagem.
- Acabamentos e componentes estruturais.

O pacote regional deverá fornecer referências, parâmetros e recursos específicos, mas não substituir os sistemas estruturais definidos no documento `04`.

## 6.9. Materiais e apresentação visual

O pacote poderá conter referências para:

- Pavimentação.
- Calçadas.
- Meios-fios.
- Pisos táteis.
- Revestimentos.
- Elementos de separação.
- Acabamentos.
- Vegetação característica.
- Mobiliário urbano.
- Postes e iluminação.
- Elementos de sinalização.

A regionalização visual deverá contribuir para a identidade das cidades.

Entretanto, materiais e recursos visuais deverão permanecer desacoplados das regras geométricas e operacionais sempre que possível.

Uma textura regional não deverá exigir uma nova implementação do sistema de construção da via.

---

# 7. Metadados e rastreabilidade

Todo dado técnico regional deverá possuir procedência rastreável.

Uma ficha de referência deverá contemplar, conforme aplicável:

| Campo | Descrição |
|---|---|
| `reference_id` | Identificador único da referência. |
| `title` | Nome da referência. |
| `publisher` | Instituição ou entidade responsável. |
| `document_type` | Manual, norma, guia, projeto, estudo ou referência visual. |
| `jurisdiction` | Abrangência territorial. |
| `publication_date` | Data de publicação, quando conhecida. |
| `revision` | Edição ou revisão consultada. |
| `source_url` | Endereço de origem, quando disponível. |
| `accessed_at` | Data de consulta. |
| `supports` | Dados ou decisões sustentados pela referência. |
| `limitations` | Limitações de aplicação. |
| `license` | Condições de utilização, quando aplicável. |
| `confidence` | Grau de confiança da informação. |

Uma referência deverá estar associada às propriedades que efetivamente sustenta.

Não será suficiente incluir uma lista genérica de manuais no final do pacote sem indicar quais definições foram obtidas de cada fonte.

## 7.1. Classificação da informação

As informações deverão possuir uma classificação explícita:

| Estado | Significado |
|---|---|
| Confirmada por fonte oficial | Sustentada por documentação oficial aplicável. |
| Confirmada por fonte técnica | Sustentada por publicação técnica identificável. |
| Observada em referência real | Identificada em projeto, fotografia ou infraestrutura existente. |
| Estimativa documentada | Valor aproximado com justificativa e limites conhecidos. |
| Hipótese de trabalho | Proposta ainda não confirmada. |
| Pesquisa pendente | Informação insuficiente para especificação. |

A classificação deverá acompanhar os dados relevantes, não apenas o pacote inteiro.

## 7.2. Dimensões e variações

Uma dimensão não deverá ser registrada sem seu contexto.

A documentação deverá identificar, quando aplicável:

- Valor.
- Unidade.
- Tipo de dimensão.
- Elemento associado.
- Contexto de aplicação.
- Faixa de referência, quando sustentada.
- Condição mínima, recomendada ou observada.
- Fonte.
- Limitações.

Uma medida observada em uma infraestrutura específica não deverá ser apresentada como exigência normativa de toda a região.

---

# 8. Modelo de dados e organização dos pacotes

A estrutura definitiva de armazenamento ainda depende da arquitetura e não está aprovada.

Entretanto, o conteúdo deverá ser organizado de maneira que permita separação, validação, versionamento e expansão.

Uma estrutura conceitual possível:

```text
regional-pack/
├── manifest
├── localization/
│   ├── names
│   └── units
├── classifications/
├── typologies/
├── profiles/
├── dimensions/
├── traffic-control/
│   ├── signs
│   └── markings
├── transit/
├── cycling/
├── pedestrian/
├── structures/
├── materials/
├── presentation/
├── references/
├── compatibility/
└── validation/
```

Os nomes acima representam agrupamentos conceituais. Não estabelecem extensão de arquivo, tecnologia de serialização ou estrutura definitiva de diretórios.

## 8.1. Manifesto do pacote

O manifesto deverá identificar:

- Código do pacote.
- Nome.
- Versão.
- Versão mínima do catálogo compatível.
- Dependências.
- Pacotes relacionados.
- Idiomas.
- Abrangência territorial.
- Estado de maturidade.
- Recursos incluídos.
- Referências.
- Condições de licença.
- Integridade dos dados.

## 8.2. Identificadores estáveis

Os elementos deverão possuir identificadores estáveis e independentes dos nomes localizados.

Exemplo conceitual:

```text
USA.ROAD.LOCAL.RESIDENTIAL
USA.ROAD.ARTERIAL.DIVIDED
BRA.ROAD.COLLECTOR.URBAN
GBR.ROAD.ROUNDABOUT
JPN.RAIL.URBAN.METRO
```

Os identificadores acima são ilustrativos.

A convenção definitiva deverá ser padronizada antes da implementação.

Alterar o nome de exibição de uma tipologia não deverá alterar sua identidade persistida.

## 8.3. Separação entre conteúdo e comportamento

O pacote deverá declarar o que é dado e o que depende de comportamento implementado.

Exemplos:

- Um novo nome localizado pode ser apenas conteúdo.
- Uma nova dimensão de referência pode ser apenas conteúdo.
- Um novo perfil composto por elementos existentes poderá ser configurável por dados, se as regras atuais suportarem sua composição.
- Um novo elemento físico poderá exigir implementação geométrica e visual.
- Uma nova regra operacional poderá exigir implementação no domínio correspondente.
- Uma nova conexão poderá exigir um sistema especializado.
- Uma nova estrutura poderá exigir capacidades geométricas, estruturais e de apresentação.

Não se deverá prometer que qualquer pacote regional poderá ser criado exclusivamente por arquivos de configuração.

---

# 9. Compatibilidade entre pacotes

O sistema deverá permitir a identificação de compatibilidades e incompatibilidades.

Exemplos:

- Pacote regional que depende de uma versão específica do catálogo.
- Perfil que exige determinado elemento modular.
- Sinalização que depende de um sistema de controle de tráfego.
- Estrutura que exige suporte a geometria elevada.
- Elemento visual que depende de um recurso de apresentação.
- Pacote local que complementa um pacote nacional.

A compatibilidade deverá ser explícita.

O sistema não deverá carregar silenciosamente um pacote incompleto e apresentar uma infraestrutura diferente da especificada.

Quando um recurso estiver ausente, deverá existir uma estratégia clara:

- Impedir a utilização do conteúdo dependente.
- Indicar a dependência ausente.
- Apresentar alternativa compatível, quando definida.
- Permitir carregamento parcial somente quando isso não comprometer a integridade.

A política definitiva de fallback deverá ser formalizada posteriormente.

---

# 10. Experiência do jogador

Os pacotes regionais deverão ampliar as possibilidades do jogador sem tornar a interface complexa ou fragmentada.

## 10.1. Seleção de região

O jogador deverá poder escolher o contexto regional da cidade quando essa configuração fizer parte do fluxo de criação.

A interface deverá apresentar:

- Nome da região.
- Breve descrição.
- Idioma ou convenção de nomenclatura.
- Sistema de unidades apresentado.
- Características principais.
- Conteúdo disponível.
- Avisos sobre conteúdo experimental ou incompleto.

A escolha regional não deverá bloquear a criação de infraestrutura personalizada.

## 10.2. Catálogo contextual

O catálogo poderá apresentar primeiro as tipologias mais relevantes para a região selecionada.

Exemplo:

- Uma cidade norte-americana poderá priorizar referências do pacote USA.
- Uma cidade brasileira poderá priorizar referências do pacote BRA.
- Uma cidade japonesa poderá priorizar referências do pacote JPN.

Essa priorização deverá ser uma organização de interface, não uma restrição do domínio.

O jogador deverá conseguir pesquisar, visualizar e utilizar outros elementos compatíveis.

## 10.3. Busca e descoberta

O catálogo deverá permitir localizar infraestrutura por:

- Nome.
- Nomenclatura regional.
- Categoria.
- Família.
- Hierarquia.
- Usuário permitido.
- Elementos presentes.
- Características operacionais.
- Contexto de utilização.

Sinônimos e traduções deverão apontar para o mesmo identificador quando representarem a mesma tipologia.

## 10.4. Transparência técnica

Quando o jogador selecionar uma tipologia, deverá conseguir compreender:

- Para que serve.
- Onde costuma ser utilizada.
- Quais elementos a compõem.
- Quais dimensões estão configuradas.
- Quais regras operacionais se aplicam.
- Quais variações estão disponíveis.
- Quais informações são referências e quais são personalizações.

O pacote regional deverá enriquecer a compreensão da infraestrutura, não apenas alterar sua aparência.

## 10.5. Personalização sem perda de identidade

O jogador deverá poder alterar dimensões e composições sem perder a referência original utilizada como ponto de partida.

Uma configuração personalizada poderá preservar:

- Pacote de origem.
- Perfil de origem.
- Elementos utilizados.
- Dimensões originais.
- Alterações realizadas.
- Identificação da configuração resultante.

Isso permitirá que o jogador utilize uma tipologia real como referência e construa uma variante própria.

---

# 11. Arquitetura e responsabilidades

A organização regional deverá respeitar a separação de responsabilidades do Urbanworks.

## 11.1. Core

O Core deverá permanecer independente de convenções nacionais específicas.

Suas responsabilidades incluem os conceitos e operações fundamentais necessários para representar a infraestrutura.

Não deverá conter condicionais específicas para países, estados ou municípios quando essas diferenças puderem ser representadas por dados.

## 11.2. Domínios especializados

Os domínios responsáveis por infraestrutura, mobilidade, conectividade e demais comportamentos deverão interpretar as definições regionais quando isso fizer parte de suas responsabilidades.

Um pacote regional não deverá assumir a propriedade de comportamentos que pertencem a outro domínio.

## 11.3. Integração e composição

A integração deverá garantir que:

- Pacotes sejam carregados e identificados.
- Dependências sejam verificadas.
- Dados sejam validados.
- Compatibilidades sejam avaliadas.
- Conflitos sejam identificados.
- Recursos sejam disponibilizados aos sistemas consumidores.

## 11.4. Presentation

A camada de apresentação deverá utilizar as informações regionais para oferecer:

- Nomes localizados.
- Unidades formatadas.
- Ícones.
- Recursos visuais.
- Organização contextual do catálogo.
- Informações explicativas.

A Presentation não deverá se tornar proprietária de regras geométricas ou operacionais.

## 11.5. Unity

A camada Unity deverá consumir os recursos disponibilizados pela arquitetura e realizar sua representação visual e interação.

Não deverá conter uma implementação independente de cada pacote regional.

A seleção de um pacote não deverá exigir duplicação de cenas, editores ou sistemas de construção.

## 11.6. Persistência

A cidade deverá preservar a identidade das referências utilizadas.

O salvamento deverá considerar:

- Pacote regional de origem.
- Versão do pacote.
- Identificadores das tipologias.
- Configurações utilizadas.
- Dimensões personalizadas.
- Dependências relevantes.

A persistência não deverá depender apenas do nome exibido na interface.

---

# 12. Versionamento e evolução

Os pacotes deverão evoluir sem tornar os projetos dos jogadores vulneráveis a mudanças silenciosas.

## 12.1. Versionamento

Cada pacote deverá possuir versão própria.

A atualização poderá envolver:

- Inclusão de novas tipologias.
- Correção de dimensões.
- Revisão de referências.
- Novos elementos.
- Alteração de recursos visuais.
- Mudança de nomenclatura.
- Correções de compatibilidade.

Mudanças que afetem identificadores, composição, geometria ou comportamento deverão receber atenção especial.

## 12.2. Compatibilidade retroativa

A atualização de um pacote não deverá modificar silenciosamente uma cidade já construída.

O projeto deverá preservar a configuração utilizada no momento da construção ou possuir uma estratégia explícita de migração.

## 12.3. Migrações

Quando uma atualização exigir mudança de estrutura ou identificadores, deverá existir um processo de migração documentado.

A migração deverá:

1. Identificar a versão de origem.
2. Identificar a versão de destino.
3. Validar os dados existentes.
4. Aplicar transformações previstas.
5. Preservar informações personalizadas.
6. Registrar incompatibilidades.
7. Permitir identificar falhas.
8. Evitar perda silenciosa de dados.

A possibilidade de reversão deverá ser avaliada conforme o tipo de migração.

## 12.4. Pacotes indisponíveis

O sistema deverá definir como tratar uma cidade que dependa de um pacote que não esteja instalado ou disponível.

A cidade não deverá perder silenciosamente suas informações.

Deverá ser possível identificar:

- Pacote ausente.
- Versão necessária.
- Recursos dependentes.
- Possibilidade de recuperação.
- Restrições de edição.

---

# 13. Licenciamento e utilização de referências

A expansão regional exigirá cuidado com direitos de uso.

Fotografias, desenhos técnicos, mapas, modelos, texturas, sinais e documentos poderão possuir restrições distintas.

O pacote deverá registrar:

- Autor ou entidade responsável.
- Origem do material.
- Licença.
- Permissão de redistribuição.
- Permissão de modificação.
- Necessidade de atribuição.
- Restrições de uso comercial.

Uma referência técnica consultada não concede automaticamente direito de copiar seus desenhos, fotografias ou recursos gráficos.

Quando a licença não permitir redistribuição, a documentação poderá registrar a referência e seus dados bibliográficos sem incorporar o material protegido ao pacote.

Recursos criados especificamente para o Urbanworks deverão possuir procedência e condições de utilização próprias.

---

# 14. Pesquisa, validação e qualidade regional

Um pacote regional não deverá ser considerado completo apenas porque possui muitos perfis ou recursos visuais.

A qualidade dependerá da cobertura, precisão, rastreabilidade e coerência.

## 14.1. Etapas de desenvolvimento

**Fase A — Pesquisa territorial**

- Identificar as principais fontes oficiais.
- Identificar referências técnicas.
- Identificar classificações.
- Levantar tipologias.
- Identificar variações territoriais.
- Registrar lacunas.

**Fase B — Inventário regional**

- Relacionar tipologias ao catálogo mestre.
- Identificar nomenclaturas locais.
- Mapear equivalências e diferenças.
- Identificar dimensões de referência.
- Identificar elementos específicos.
- Separar particularidades nacionais e locais.

**Fase C — Especificação**

- Documentar perfis.
- Documentar composições.
- Definir metadados.
- Registrar regras de compatibilidade.
- Associar fontes.
- Classificar a maturidade dos dados.

**Fase D — Mapeamento arquitetural**

- Verificar elementos suportados.
- Verificar comportamentos disponíveis.
- Identificar lacunas geométricas.
- Identificar lacunas operacionais.
- Identificar requisitos de apresentação.
- Determinar quais informações podem ser configuradas.

**Fase E — Implementação e validação**

- Integrar o pacote.
- Validar carregamento.
- Validar dimensões.
- Validar composições.
- Validar conexões.
- Validar estruturas.
- Validar apresentação visual.
- Validar persistência.
- Testar compatibilidade e migração.

## 14.2. Critérios de qualidade

Um pacote deverá ser avaliado por:

| Critério | O que verificar |
|---|---|
| Cobertura | Representação das principais tipologias pesquisadas. |
| Precisão dimensional | Dimensões contextualizadas e rastreáveis. |
| Precisão funcional | Coerência entre finalidade e operação. |
| Precisão visual | Correspondência com referências reais. |
| Diversidade territorial | Representação de contextos distintos. |
| Acessibilidade | Inclusão das referências e elementos pertinentes. |
| Compatibilidade | Integração com os recursos do catálogo. |
| Rastreabilidade | Origem identificável dos dados. |
| Persistência | Preservação das configurações. |
| Extensibilidade | Possibilidade de evolução sem duplicação arquitetural. |

## 14.3. Validação por cenários

A validação deverá incluir cenários reais representativos.

Exemplos:

- Bairro residencial.
- Centro comercial.
- Avenida arterial.
- Corredor de transporte coletivo.
- Rodovia.
- Intercâmbio.
- Área industrial.
- Centro histórico.
- Região metropolitana.
- Área rural.

Os cenários deverão permitir avaliar se o pacote representa a infraestrutura regional de maneira coerente.

Uma coleção extensa de perfis não substitui a validação de cidades e redes completas.

---

# 15. Maturidade dos pacotes

Cada pacote deverá possuir um estado de maturidade.

| Estado | Significado |
|---|---|
| Identificado | Região definida como candidata. |
| Em pesquisa | Referências e tipologias em levantamento. |
| Inventariado | Principais famílias e tipologias identificadas. |
| Especificado | Dados e referências documentados. |
| Em integração | Conteúdo sendo integrado à arquitetura. |
| Validado parcialmente | Parte do conteúdo passou por validação. |
| Validado | Critérios definidos foram atendidos no escopo declarado. |
| Em manutenção | Pacote publicado e recebendo atualizações. |
| Descontinuado | Pacote não recebe novas atualizações, mas pode ser necessário para projetos antigos. |

O estado deverá ser acompanhado do escopo validado.

Um pacote poderá estar validado para infraestrutura viária urbana, por exemplo, sem estar validado para ferrovias, rodovias ou estruturas especiais.

Não deverá existir declaração genérica de cobertura total quando apenas parte do conteúdo tiver sido verificada.

---

# 16. Estratégia de expansão

A estratégia regional deverá evitar a criação prematura de vários pacotes superficiais.

A primeira prioridade será construir um pacote suficientemente consistente para testar a arquitetura e a qualidade da experiência.

## 16.1. Primeira etapa — US-First

O pacote USA deverá ser utilizado como primeiro caso de validação.

Sua função será demonstrar que o catálogo consegue representar uma região com diversidade de tipologias, composições, classificações e referências.

Os 17 perfis inicialmente levantados para o editor não deverão ser tratados como limite de cobertura.

A quantidade de perfis deverá crescer conforme a pesquisa e as necessidades de representação.

## 16.2. Segunda etapa — Expansão por regiões

Após a validação da estrutura regional, poderão ser priorizados:

- Canada.
- Brazil.
- United Kingdom.
- Australia.
- Japan.
- European Baseline.

A ordem definitiva deverá considerar estratégia comercial, interesse do público, custo de pesquisa, disponibilidade de referências e esforço técnico.

## 16.3. Terceira etapa — Subdivisões locais

Com a estrutura consolidada, poderão ser desenvolvidas extensões específicas para:

- Estados.
- Províncias.
- Municípios.
- Regiões metropolitanas.
- Contextos históricos.
- Contextos climáticos.
- Áreas especiais.

A existência de uma subdivisão local deverá depender de diferenças relevantes e documentáveis, não de uma divisão administrativa por si só.

## 16.4. Conteúdo criado pela comunidade

A arquitetura poderá futuramente permitir pacotes criados por jogadores ou pela comunidade.

Essa possibilidade deverá considerar:

- Validação de integridade.
- Identificadores.
- Dependências.
- Compatibilidade.
- Licenciamento.
- Segurança de carregamento.
- Versionamento.
- Distribuição.
- Atualização.
- Avaliação de qualidade.

A possibilidade de conteúdo comunitário não significa que a distribuição de pacotes externos esteja aprovada ou implementada.

---

# 17. Questões pendentes

As questões abaixo permanecem abertas e não deverão ser tratadas como decisões aprovadas.

- Estrutura definitiva de diretórios e formatos de dados.
- Política de unidades internas.
- Política de herança entre pacotes.
- Resolução de conflitos entre definições regionais.
- Identificadores definitivos.
- Estratégia de carregamento e distribuição.
- Política de fallback.
- Política de migração.
- Compatibilidade entre versões.
- Escopo inicial de cada pacote.
- Critérios quantitativos de cobertura regional.
- Política de licenciamento e conteúdo comunitário.
- Estratégia de localização da interface.
- Integração de pacotes regionais com cidades já existentes.

As decisões que afetarem arquitetura, domínio, persistência ou compatibilidade deverão ser formalizadas nos documentos ou ADRs correspondentes.

---

# 18. Critérios de aceitação deste documento

Este documento poderá ser considerado suficientemente desenvolvido quando:

1. A separação entre regras universais e particularidades regionais estiver clara.
2. Os níveis territoriais estiverem definidos conceitualmente.
3. A estratégia de herança e sobreposição estiver documentada.
4. Os pacotes candidatos estiverem identificados.
5. O conteúdo mínimo de um pacote estiver especificado.
6. A rastreabilidade das referências estiver prevista.
7. As dimensões possuírem contexto e procedência.
8. A compatibilidade entre pacotes estiver contemplada.
9. A experiência do jogador estiver considerada.
10. As responsabilidades arquiteturais estiverem separadas.
11. O versionamento e as migrações estiverem previstos.
12. O licenciamento estiver contemplado.
13. Os critérios de validação estiverem definidos.
14. A expansão futura estiver prevista sem limites artificiais.

A conclusão deste documento não significa que os pacotes regionais estejam implementados ou que suas referências tenham sido integralmente pesquisadas.

---

# 19. Diretriz final

O Urbanworks deverá permitir que jogadores construam cidades com identidades territoriais distintas, sem limitar sua liberdade de criação a um conjunto fechado de padrões nacionais.

A infraestrutura de uma cidade norte-americana não deverá ser apenas uma versão renomeada da infraestrutura brasileira. Da mesma forma, uma referência japonesa, britânica ou australiana não deverá ser reduzida a uma simples alteração estética.

As diferenças regionais precisam aparecer na geometria, nas dimensões, nas tipologias, nas conexões, na operação, na sinalização e na apresentação visual, conforme o contexto e as referências disponíveis.

Ao mesmo tempo, essas diferenças deverão ser organizadas sobre uma arquitetura comum, reutilizável e extensível.

**Diretriz de produto: o Urbanworks deverá oferecer uma base universal para construir infraestrutura e pacotes regionais para representar como essa infraestrutura é concebida, organizada e utilizada em diferentes partes do mundo.**
