#  SISTEMA 06: INFRAESTRUTURA E SERVIÇOS URBANOS

> **Base Unity.** Este documento define o domínio e mantém seu status de aprovação. Consulte o [plano operacional](../plano-operacional-de-desenvolvimento.md) para verificar o que existe em código. Nomes de tipos e operações aqui descrevem o modelo pretendido.

**Status:** Documento mestre — visão de produto e arquitetura do domínio.

**Princípio central:** A infraestrutura existe espacialmente, tem topologia, envelhece, falha, tem custo e produz consequências. Capacidade não é qualidade. Governança e atendimento são dimensões separadas.

---

## 1. Identidade e Propósito

O sistema de infraestrutura permite a cidade existir. Sem água, esgoto, energia, drenagem e resíduos, não há construção, economia ou saúde pública. Ele conecta todos os outros sistemas. **Este sistema não controla tudo.** Ele fornece informações (capacidade, cobertura, falha) e executa operações (distribuição, manutenção). As consequências são calculadas pelos outros sistemas.

## 2. Escopo e Limites

**Pertence a este sistema:** Ativos físicos (tubulações, cabos, galerias), capacidade de transporte, operação, manutenção, envelhecimento, falhas e governança institucional.

**Não pertence:** Consumo interno por edifício (Sistema 01), população e saúde pública (Demografia e domínios sociais), preço de imóveis (Economia), aprovação e decisões políticas (Governança).

## 3. Decisões de Arquitetura Aprovadas

### 3.1. Representação no mapa: Híbrida

Redes físicas visíveis, cálculo agregado por trecho/zona. O jogador vê a tubulação; o Core não simula moléculas.

### 3.2. Governança Institucional vs. Prestação de Serviço

A governança é composta por quatro dimensões institucionais:

| Dimensão | O que define |
|---|---|
| **Propriedade** | Quem é dono dos ativos (município, estado, empresa). |
| **Operação** | Quem administra e mantém (prefeitura, concessionária). |
| **Regulação** | Quem fiscaliza e estabelece regras (agência municipal, estadual). |
| **Financiamento** | Quem paga (tarifa, imposto, empréstimo, PPP). |

**A prestação do serviço é uma dimensão separada e operacional:** define quem fornece o serviço ao usuário final e sob quais condições. Uma empresa pode ser dona, outra operar e uma terceira prestar o serviço via contrato. O pacote regional define o arranjo.

### 3.3. Falhas e Interrupções: Progressivo

- **Fase 3:** falhas agregadas por idade, sobrecarga ou manutenção.

- **Fase 3+:** propagação e dependência entre redes (com contingências, ex: geradores).

- **Fase 5+:** eventos extremos.

### 3.4. Crescimento: Bidirecional

O jogador planeja (capacidade antes da demanda) e reage (ampliação quando a demanda aperta). A infraestrutura induz o crescimento urbano (metrô atrai comércio).

## 4. Entidades e Conceitos

### 4.1. Ativos Físicos Específicos

Cada serviço tem seu modelo físico próprio:

| Serviço | Ativo | Modelo físico |
|---|---|---|
| Água | `WaterPipe`, `WaterFacility` | Pressão, vazão, bombeamento, perdas. |
| Esgoto | `SewerPipe`, `SewerFacility` | Gravidade, declive, bombeamento, extravasamento. |
| Energia | `PowerLine`, `Substation` | Potência, tensão, transformação, picos. |
| Drenagem | `DrainChannel`, `RetentionBasin` | Chuva, infiltração, escoamento superficial, terreno. |
| Resíduos | `CollectionRoute`, `TransferStation` | Rotas, capacidade de veículos, frequência. |

O que compartilham: identificação, localização, condição, histórico, custo. O que não compartilham: a física do cálculo.

### 4.2. Capacidade e Alocação

- **Capacidade Instalada:** vazão/potência máxima da fonte.

- **Capacidade de Transporte:** limite de cada trecho.

- **Capacidade de Atendimento:** o mínimo entre fonte, trechos e nós.

- **Demanda:** consumo agregado por zona.

- **Atendimento:** o que efetivamente chega ao destino.

**Regra de alocação:** quando a capacidade é insuficiente, a distribuição não é automaticamente proporcional. Depende de uma política configurável (prioridade para hospitais, bairros de baixa renda, contratos, etc.), definida pelo pacote regional ou pelas decisões do jogador.

### 4.3. Conservação e Risco

- **Idade:** tempo de existência.

- **Condição:** estado de conservação (desgaste, material, ambiente).

- **Desempenho:** como funciona atualmente.

- **Risco:** probabilidade × consequência de falha.

Idade não determina condição. Uma tubulação de 40 anos bem mantida pode estar melhor que uma de 20 anos negligenciada.

## 5. Os Oito Subsistemas

### 5.1. Abastecimento de Água

Captação → tratamento → reservação → distribuição → consumo.

- **Gargalo:** a estação pode ter capacidade, mas a ramificação não.

- **Perdas:** dependem da idade e condição.

- **Falhas:** rompimento, falta de energia (com contingência), manutenção.

### 5.2. Esgotamento Sanitário

Coleta → transporte → tratamento → descarte/reúso.

- **Gargalo:** a estação de tratamento pode não suportar a vazão de pico.

- **Falhas:** entupimento, extravasamento, sobrecarga.

### 5.3. Drenagem Urbana (Diferencial do Urbanworks)

**A drenagem depende do terreno real e evolui por fases:**

- **Fase 3:** indicadores agregados (impermeabilização, precipitação, capacidade de drenagem).

- **Fase 3+:** escoamento superficial simplificado, bacias de contribuição, interação com o relevo.

- **Evolução posterior:** modelos hidrológicos detalhados, retenção, infiltração e propagação de enchentes.

O terreno real (Fase 3.5) alimenta o modelo. O jogador vê a água escoar no mapa.

### 5.4. Energia Elétrica

Geração → transmissão → subestação → distribuição → consumo.

- **Gargalo:** a subestação pode não suportar o pico.

- **Falhas:** apagão, sobrecarga, falha de transformador.

### 5.5. Resíduos Sólidos

Coleta → transferência → tratamento → aterro/reciclagem.

- **Gargalo:** frequência de coleta pode não atender à geração.

- **Falhas:** coleta atrasada, aterro cheio, lixão irregular.

### 5.6. Telecomunicações

Central → fibra/antena → distribuição → consumo.

- **Gargalo:** a central pode não ter banda suficiente.

- **Falhas:** queda de conexão.

### 5.7. Iluminação Pública

Circuito → poste → lâmpada.

- **Gargalo:** a subestação pode não ter capacidade para o circuito.

- **Falhas:** lâmpada queimada, circuito rompido.

### 5.8. Infraestrutura Térmica/Complementar (Opcional)

Gás canalizado, aquecimento/resfriamento distrital. Só existe se o pacote regional definir.

## 6. Regras de Funcionamento

### 6.1. Capacidade, Topologia e Alocação

**Exemplo corrigido:**

- Fonte: capacidade 100.

- Trecho principal: capacidade 100.

- Ramificação A: capacidade 30.

- Ramificação B: capacidade 30.

- Bairro A: demanda 40. Bairro B: demanda 40.

- **Resultado:** cada bairro recebe 30 (gargalo é a ramificação). Déficit de 10 em cada.

O jogador vê o gargalo no mapa. A solução é ampliar a ramificação, não a estação.

**Quando a capacidade é insuficiente, o sistema aplica a política de alocação** (prioridade hospitalar, igualitária, etc.).

### 6.2. Dependência entre Redes e Contingência

A frase "sem energia, a água para" é um exemplo, não uma regra universal.

- Uma estação de bombeamento pode ter **gerador de emergência**, **reservatório elevado** ou **alimentação elétrica redundante**.

- O sistema modela a **dependência** e a **contingência**. Uma interrupção elétrica pode reduzir a capacidade de abastecimento sem interrompê-la por completo.

### 6.3. Manutenção e Ciclo de Vida

Infraestrutura envelhece. A condição piora com o tempo, mas a manutenção preventiva reduz a probabilidade de falha. Manutenção corretiva é mais cara.

## 7. Interações com Outros Sistemas

| Sistema | O que a infraestrutura fornece | O que consome |
|---|---|---|
| 01 — Construções | Disponibilidade de serviços | Demanda (consumo dos edifícios) |
| 04 — Mobilidade | Drenagem, iluminação, falhas que afetam a circulação | Energia para transporte |
| Economia e Fiscal | Custo de operação, disponibilidade | Investimento, tarifas |
| Demografia e Ocupação Urbana | Cobertura, qualidade | Demanda da população e das unidades ocupadas |
| Governança | Indicadores de falha e cobertura | Aprovação de investimento |
| 07 — Impacto de vizinhança | Drenagem, esgoto tratado, capacidade e déficit para avaliação | Avaliações de impacto das intervenções |
| 05 — Obras e licenciamento | Redes existentes e capacidade de conexão | Interferências temporárias e novas ligações |
| 10 — Riscos e desastres | Condição dos ativos, dependências, drenagem | Danos avaliados em ativos |

## 8. Dimensão Espacial e Temporal

- **Espacial:** Redes visíveis, cobertura por lote/zona, falhas no local, drenagem no terreno.

- **Temporal:** Construção (dias/semanas), operação (contínua), manutenção (dias/horas), envelhecimento (anos), falha (horas/dias).

## 9. Indicadores de Acesso, Desempenho e Características Operacionais

**Separar indicadores de qualidade de características operacionais:**

| Categoria | Indicador | O que mede |
|---|---|---|
| **Indicadores** | Cobertura | Quem tem acesso. |
| **Indicadores** | Disponibilidade | Tempo com serviço. |
| **Indicadores** | Atendimento | Quanto é entregue. |
| **Indicadores** | Qualidade | Padrão técnico (ex: pressão). |
| **Indicadores** | Confiabilidade | Frequência de falhas. |
| **Indicadores** | Eficiência | Perdas na rede. |
| **Características** | Capacidade Instalada | Potencial máximo da fonte. |
| **Características** | Capacidade Disponível | Potencial após falhas/manutenção. |
| **Características** | Capacidade de Transporte | Limite de cada trecho. |
| **Características** | Capacidade de Atendimento | Limite efetivo da rede (gargalo). |

Um bairro pode ter cobertura de 100% e qualidade péssima. São coisas diferentes.

## 10. Conflitos e Dependências Externas

- **Conflitos subterrâneos:** Tubulações, cabos e galerias ocupam espaço. Uma nova rede pode exigir desvio ou proteção de outra. O sistema precisa prever o espaço subterrâneo e os custos de conflito.

- **Dependência externa:** Uma cidade pode importar água, energia e serviços de municípios vizinhos. Nem toda fonte está dentro do território jogável. O sistema permite conexões externas e dependências regionais.

**Visão regional.** Redes físicas e áreas de atendimento podem atravessar divisas. Uma estação de água pode
atender outra jurisdição por acordo. Distinguir o alcance da rede das competências de cada governo.
Ver [Arquitetura territorial e integração regional](../referencias/arquitetura-territorial-e-integracao-regional.md) para o horizonte posterior ao EA.

## 11. Pacotes Regionais

Cada pacote regional define os itens abaixo. No Early Access, o pacote ativo é o `packs/usa`; o Brasil é [futura expansão](../futuras-expansoes/brasil/README.md) e não faz parte do escopo ativo.

- Modelo de governança (propriedade, operação, regulação, financiamento).

- Política de alocação de capacidade (igualitária, prioridade hospitalar).

- Consumo per capita, custo de energia, tarifas.

- Padrões de qualidade, capacidade de referência.

- Soluções para áreas sem rede (poço, fossa, gerador).

- Nível de detalhe da drenagem (fase 3 vs 3+).

- Arranjo de dependências externas.

## 12. Roadmap

| Fase | O que entra |
|---|---|
| **Editor de precisão** | Nada. Editor de geometria apenas. |
| **Fase 2** | Nada. Foco em 3D e mobilidade. |
| **Fase 3** | Capacidade agregada, topologia, cobertura, atendimento, falhas agregadas, 7 indicadores, custos. |
| **Fase 3+** | Modelos físicos detalhados (pressão, gravidade), drenagem com terreno real, manutenção preventiva, resiliência. |
| **Fase 5** | Consumo individual, prioridades de atendimento, saúde pública. |

## 13. Questões Pendentes

1. **Área sem rede pública:** poço/fossa/gerador? Definir por pacote regional.

2. **Infraestrutura subterrânea:** redes independentes ou galerias compartilhadas?

3. **Prioridade de atendimento:** igualitário ou prioridade para hospitais/escolas? (Política de alocação).

4. **Resiliência:** redundância e reservas são Fase 3+ ou Fase 3?

5. **Drenagem e terreno:** o modelo de escoamento superficial entra na Fase 3 ou Fase 3+?

## 14. Resumo em Uma Frase

**O sistema de infraestrutura do Urbanworks não é uma barra de cobertura. É uma rede física com topologia, capacidade, condição, governança e qualidade. O jogador decide quando investir, como expandir e como manter, e a cidade responde.**
