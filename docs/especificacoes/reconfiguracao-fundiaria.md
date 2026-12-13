# Urbanworks — Reconfiguração fundiária, demolição e realocação urbana

**Status:** diretriz de produto e arquitetura (adendo de 12/12/2026).
**Escopo:** editor de precisão, Fase 2, Fase 3 e Fase 5.
**Princípio central:** lotes e edifícios são entidades urbanas com relações espaciais, jurídicas, econômicas e sociais.
Uma intervenção sobre um lote existente não é tratada automaticamente como simples transformação geométrica.

> **O que já vale no código (editor de precisão):** veja a seção 16 e o [ciclo de vida da construção](ciclo-de-vida-da-construcao.md).

## 1. Objetivo

Definir como o Urbanworks lida com alterações em lotes existentes, especialmente quando há edifícios, atividades
econômicas, moradores, equipamentos públicos ou infraestrutura afetada. O jogador não deve reorganizar uma cidade
desenvolvida como se movesse peças independentes num editor gráfico.

O sistema considera:
- integridade geométrica e topológica;
- regras de parcelamento e zoneamento;
- construções existentes;
- ocupação residencial e comercial;
- propriedade e direitos sobre imóveis, quando simulados;
- desapropriação e aquisição de terrenos;
- demolição e reconstrução;
- realocação de moradores e atividades;
- custos econômicos e fiscais;
- consequências sociais e políticas;
- continuidade de serviços e infraestrutura;
- preservação histórica e ambiental.

Este adendo estabelece a arquitetura conceitual e a evolução por fases; não manda implementar tudo agora.

## 2. Lote, edifício e ocupação são conceitos independentes

**Lote:** unidade territorial ou parcela fundiária, com geometria própria. Pode ter:
- identificador estável;
- polígono e área;
- frentes para vias;
- recuos e área edificável;
- zoneamento e restrições;
- relações com parcelas vizinhas;
- situação cadastral e fundiária, quando implementada.

**Edifício:** construção implantada num local. Pode ter:
- identificador estável;
- footprint;
- altura e pavimentos;
- uso;
- estado de conservação;
- situação de construção ou ocupação;
- relação com o lote ou os lotes que ocupa.

O edifício não é geometricamente inseparável do lote.

**Ocupação:** quem ou o que usa o edifício: famílias, estabelecimentos, trabalhadores, equipamentos públicos, serviços,
atividades econômicas. Haver edifício não significa estar ocupado; haver unidades não significa que todas estejam
ocupadas.

**Regra arquitetural:** não confundir lote, edifício e ocupação numa única entidade.

## 3. O que "mover lote" significa

**3.1 Lote vazio.** Pode ser reposicionado ou redesenhado. O sistema:
1. cria a geometria provisória;
2. recalcula frentes, acessos e área edificável;
3. verifica sobreposições e invasão de vias ou áreas protegidas;
4. aplica as regras de parcelamento;
5. valida e confirma ou cancela.

Edição de um planejamento ainda não executado não gera desapropriação, demolição nem realocação artificiais.

**3.2 Lote com construção.** Numa cidade desenvolvida, alterar um lote ocupado é intervenção urbanística. Pode exigir:
- redesenho fundiário;
- aquisição;
- remembramento ou desmembramento;
- desapropriação, quando aplicável;
- demolição;
- reconstrução;
- realocação.

O sistema não desloca o edifício no mapa só porque o lote mudou.

**3.3 Edifício que continua cabendo.** Caber geometricamente não autoriza a alteração. Ainda há que verificar:
- acesso;
- recuos e afastamentos;
- relação com os limites;
- servidões;
- zoneamento e parcelamento;
- restrições legais.

A validação geométrica é necessária, mas não substitui a urbanística e a jurídica.

## 4. Classificação das intervenções

| Operação | Significado |
|---|---|
| Ajuste geométrico | Alteração de limites sem necessariamente mudar a situação fundiária |
| Desmembramento | Divisão de uma parcela em parcelas menores |
| Remembramento | União de parcelas adjacentes |
| Reparcelamento | Reorganização de limites e configuração das parcelas |
| Aquisição de terreno | Obtenção de propriedade ou direitos sobre uma parcela |
| Desapropriação | Aquisição compulsória conforme a legislação aplicável |
| Demolição | Remoção de uma construção |
| Reconstrução | Implantação de uma nova construção |
| Realocação | Transferência de moradores, atividades ou serviços |
| Reurbanização | Transformação coordenada de uma área urbana |

Essas operações não são equivalentes e podem exigir condições e etapas diferentes.

## 5. Cenários que o sistema precisa reconhecer

1. **Lote vazio:** permitir a edição e validar área, frente, acessos, sobreposições e zoneamento. Sem custos sociais
   nem demolição inexistente.
2. **Edifício desocupado:** identificar a construção afetada. Em desmembramento, remembramento ou reparcelamento, preservar a construção se ela permanecer integralmente compatível com uma parcela sucessora; se não permanecer, exigir solução explícita (alterar a operação, demolir quando permitido ou cancelar) (decisão D-01; [Sistema 01, seção 4.2](../sistemas/01-ciclo-de-vida-das-construcoes.md)). Mover o lote inteiro continua exigindo confirmação de demolição (Editor de precisão). Aplicar custos quando houver economia. Ninguém é realocado.
3. **Residencial ocupado (futuro):** identificar a população afetada e as necessidades de realocação, considerando:
   - disponibilidade habitacional;
   - indenização, assistência e mudança;
   - permanência temporária;
   - resistência e impactos políticos;
   - efeito sobre a composição social.

   Os moradores não desaparecem.
4. **Comercial ou industrial ocupado:** considerar:
   - interrupção das atividades;
   - transferência ou encerramento;
   - empregos;
   - arrecadação;
   - imóveis alternativos;
   - custos;
   - consumidores e fornecedores.
5. **Uso misto:** moradores, estabelecimentos, trabalhadores e serviços são tratados separadamente.
6. **Equipamento público** (escola, hospital, posto de saúde, delegacia, bombeiros, biblioteca, creche, assistência):
   identificar a população atendida, as alternativas e sua capacidade, e a continuidade do serviço.
7. **Patrimônio protegido:** pode haver:
   - proibição de demolição;
   - autorização especial;
   - limites de volumetria;
   - preservação de fachada;
   - restrição no entorno.
8. **Infraestrutura e servidões** (água, esgoto, drenagem, energia, telecomunicações, faixas de passagem, acessos
   compartilhados): a alteração pode exigir preservação, desvio, readequação, autorização ou investimento.
9. **Área ambiental ou de risco** (inundável, margem de curso d'água, encosta, preservação, solo contaminado):
   restrições conforme as regras regionais.
10. **Vários titulares** (condomínio, arrendamento, servidão, passagem): podem exigir negociação. Não presumir que o
    município pode alterar qualquer propriedade privada.

## 6. Detecção e análise automática

1. **Geométrica:**
   - lotes e edifícios atingidos;
   - vias e cruzamentos;
   - infraestrutura;
   - áreas públicas e ambientais;
   - parcelas adjacentes;
   - acessos e servidões.
2. **Fundiária e urbanística:**
   - zoneamento;
   - área mínima e máxima;
   - frente;
   - profundidade;
   - recuos e afastamentos;
   - taxa de ocupação;
   - coeficiente de aproveitamento;
   - altura;
   - permeabilidade;
   - parcelamento;
   - restrições especiais;
   - acesso viário.

   O sistema distingue regra inexistente, não aplicável e violada.
3. **Ocupação:**
   - edifícios ocupados ou vazios;
   - unidades;
   - estabelecimentos;
   - equipamentos;
   - população;
   - serviços interrompidos.
4. **Consequências:** um relatório com:
   - área e parcelas atingidas;
   - edifícios preservados e demolidos;
   - unidades e estabelecimentos afetados;
   - população deslocada;
   - serviços comprometidos;
   - infraestrutura;
   - custos;
   - restrições;
   - riscos políticos e sociais.

   Estimativas agregadas não são apresentadas como valores exatos.
5. **Alternativas:**
   - preservar edifícios;
   - reduzir a área da intervenção;
   - ajustar limites;
   - executar em etapas;
   - desapropriar só parte;
   - criar acesso alternativo;
   - realocar temporariamente;
   - construir antes a habitação substituta;
   - mudar o traçado da via.

   Cada alternativa tem vantagens, custos e consequências próprias.

## 7. Realocação e negociação com moradores

A realocação é um sistema próprio, não um efeito colateral da demolição.

**Soluções possíveis:**
- indenização;
- aquisição negociada;
- outra moradia;
- moradia temporária;
- habitação substituta;
- unidades disponíveis;
- realocação no mesmo bairro ou em outra região;
- assistência à mudança.

**A aceitação depende de:**
- valor e adequação da indenização;
- qualidade da alternativa;
- distância do trabalho, de escolas e de serviços;
- vínculos comunitários;
- condição econômica;
- confiança no governo;
- participação;
- promessas cumpridas.

Dinheiro não vira aceitação automática.

**Consequências possíveis:**
- perda de vínculos;
- deslocamentos mais longos;
- custo de vida;
- mudança socioeconômica;
- perda de acesso a serviços;
- conflitos;
- gentrificação;
- segregação;
- ou melhoria habitacional real.

O resultado depende das condições da intervenção.

**Sem alternativa habitacional,** a intervenção não tem solução completa. O jogador pode adiar, construir unidades
substitutas, reduzir os imóveis afetados, procurar outras áreas ou negociar. Ninguém é removido sem destino.

## 8. Consequências políticas e institucionais

Tecnicamente válida não quer dizer politicamente viável.

**Entram na avaliação:**
- aprovação popular;
- conselho;
- legitimidade;
- grupos afetados;
- regiões beneficiadas e prejudicadas;
- compromissos;
- histórico;
- transparência;
- procedimentos;
- resistência organizada.

**Acontecimentos possíveis:**
- audiências;
- mobilização;
- protestos;
- ações judiciais;
- pressão econômica;
- oposição;
- apoio de associações;
- negociação.

A oposição tem motivos identificáveis. Uma intervenção não é aprovada só porque o jogador tem dinheiro ou autoridade.

## 9. Ciclo de uma intervenção urbana

1. Proposta.
2. Diagnóstico.
3. Alternativas.
4. Planejamento.
5. Viabilidade.
6. Negociação.
7. Aprovação.
8. Preparação.
9. Execução.
10. Pós-intervenção.

A complexidade acompanha o que é afetado: ajustar o limite de um lote vazio não exige audiência pública; uma
reurbanização com remoção de moradores pode exigir o processo inteiro.

## 10. Planejamento, aprovação e execução

- **Planejamento:** experimentar geometrias e ver impactos preliminares. Edifícios e moradores ficam como estão, e
  nada definitivo é aplicado.
- **Aprovação:** procedimentos, recursos e condições; registro das consequências políticas; autorização ou rejeição.
- **Execução:** aquisição, realocação, demolição ou preservação, infraestrutura, lotes e construções novas.

**Preview geométrico não é transformação definitiva da cidade.**

## 11. Evolução por fases

**Editor de precisão — editor de precisão assistida:**
- seleção;
- prévia;
- sobreposições e invasão de vias;
- frentes e área edificável recalculadas;
- edifícios afetados identificados, com aviso e autorização explícita de demolição;
- confirmação ou cancelamento;
- desfazer atômico.

Não entram: convencimento, desapropriação, indenização, realocação, custos, aprovação política, famílias.

**Fase 2 — editor urbano e Lot Layout:**
- desmembramento, remembramento e reparcelamento;
- sugestão de moldes;
- desmembrar, remembrar ou reparcelar preserva as construções que permaneçam integralmente compatíveis com uma parcela sucessora e exige solução explícita (alterar, demolir quando permitido ou cancelar) para as incompatíveis, com execução atômica e desfazer integral (decisão D-01; [Sistema 01, seção 4](../sistemas/01-ciclo-de-vida-das-construcoes.md));
- análise de área edificável;
- ferramentas de planejamento de intervenções.

As sugestões são opcionais.

**Fase 3 — economia e governança:**
- custos agregados de aquisição, demolição e infraestrutura;
- impacto fiscal e no emprego;
- aprovação popular e conselho;
- legitimidade, procedimentos e resistência;
- impactos agregados por grupo e região.

Sem famílias individuais, e sem fingir precisão inexistente.

**Fase 5 — sociedade por morador:**
- famílias e ocupação efetiva;
- situação socioeconômica e necessidades habitacionais;
- realocação individual, com adequação da alternativa, indenização e assistência;
- vínculos, emprego e deslocamento;
- gentrificação e segregação;
- efeitos duradouros.

## 12. Regras regionais e variação jurídica

Cada pacote regional pode fornecer, aos poucos:
- parcelamento;
- zoneamento;
- recuos;
- altura e densidade;
- uso do solo;
- proteção ambiental e patrimonial;
- procedimentos de aprovação;
- regras de aquisição e desapropriação;
- compensação e realocação.

O Core interpreta regras genéricas e não traz legislação de país nenhum. Não se inventam regras jurídicas universais
para preencher lacunas. Sem uma regra, o sistema distingue:
- conhecida e cumprida;
- conhecida e violada;
- não aplicável;
- não disponível no pacote;
- análise inconclusiva.

## 13. Princípios de design

1. Moradores nunca desaparecem silenciosamente.
2. Edifícios não são deslocados para resolver incompatibilidades geométricas.
3. Lotes ocupados não são objetos livremente arrastáveis.
4. Planejar não é executar.
5. Geometricamente válido pode ser jurídica ou politicamente inviável.
6. Dinheiro não garante aceitação nem aprovação.
7. A realocação considera a qualidade e o local da alternativa.
8. Serviços essenciais têm continuidade considerada.
9. O jogador conhece os impactos antes de confirmar.
10. O sistema apresenta alternativas, não só bloqueia.
11. As consequências são proporcionais à escala.
12. Toda decisão relevante tem histórico e auditoria.
13. Não fingir precisão jurídica, econômica ou demográfica inexistente.
14. O jogador tem agência e assume as consequências.

## 14. Critérios de aceite conceituais

- Uma parcela vazia é editada sem demolições inexistentes.
- Uma parcela construída não desloca o edifício.
- Uma alteração que afete uma construção identifica a incompatibilidade.
- Uma intervenção planejada não modifica a cidade antes da hora.
- A execução pode considerar aquisição, demolição e reconstrução.
- Moradores e atividades não desaparecem.
- Equipamentos públicos e infraestrutura afetados são reconhecidos.
- As consequências políticas e sociais entram nas fases certas.
- Os pacotes regionais fornecem regras sem contaminar o Core.
- A complexidade é proporcional ao que é afetado.

## 15. Decisão

**O jogador desenha a cidade que deseja construir; o Urbanworks simula o que é necessário para transformar a cidade
que já existe na cidade planejada.**

## 16. Como está no código (editor de precisão)

- **Lote vazio:** move, redesenha por vértice ou por aresta, e encaixa na calçada (a frente acompanha a curva). Tudo
  validado: sobreposição, invasão de rua, frente mínima, área edificável.
- **Mover lote construído:** sempre demole a construção, com confirmação explícita, numa operação só. O prédio nunca
  acompanha o lote. Detalhes em [Ciclo de vida da construção](ciclo-de-vida-da-construcao.md).
- **Vértice ou aresta de lote construído:** se a área edificável muda, exige confirmar a demolição (operação única,
  desfazer recupera o prédio); se não muda (diferença menor que 0,01 m²), o prédio fica.
- **Prévia transacional:** o comando roda numa cópia do estado durante o arraste (verde aceito, vermelho recusado, aviso
  do que seria demolido); nada muda antes de soltar. Recusa não muda nada. Desfazer
  restaura tudo (comandos do histórico).
