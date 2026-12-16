# Errata do relatório 03: suposição de chão em altura zero

> **Documento corrigido:** [03-investigacao-arquitetural.md](03-investigacao-arquitetural.md). O 03 **não foi editado**; esta errata o acompanha.
> **Correção de referência:** [04-matriz-dependencias-e-decisoes.md](04-matriz-dependencias-e-decisoes.md), §1, item 2, e §5.2–§5.3.
> **Data:** 16/12/2026.

## O que o 03 afirmou

- §1, item 6, e §3.1: "o código assume chão em altura zero em pontos de conexão". `RoadConnections.cs` e `AlignmentGuides.cs` "só conectam ou guiam onde a altura é 0".
- §6.4 e §14: "remover a suposição de chão = 0 em conexões e guias", tratada como dívida ampla de conexão.

## O que está correto (verificado no código pelo 04)

| Comportamento | Local | Natureza |
|---|---|---|
| A **identidade de conexão já é 3D**: ponto em planta + cota de projeto | `Sketchbook.cs:97` (`NearestEndpoint` compara a cota), `:138` (`ConnectionId` exige a mesma elevação) | correto; não é suposição de chão = 0 |
| O **cruzamento em cotas diferentes é recusado de propósito** ("Desnível sem estrutura validada", `GradeConflict`) | `RoadConnections.cs:86–90` | correto; falta a estrutura que tornaria o desnível válido |
| **Suposição de chão = 0** no encaixe e nas guias da interação | `RoadConnections.cs:22` (`SnapToRoad` usa a cota 0), `:44` (`FindAxis` ignora eixos fora da cota 0); `AlignmentGuides.cs:63` | dívida real, localizada na interação |
| **Suposição de chão = 0** nas rotatórias | `Sketchbook.cs:133`; `Roundabout.cs:96` (greide deve ser 0) | restrição de escopo atual |

## Consequência

- A dívida é **menor e mais localizada** do que o 03 sugeriu: encaixe, guias e rotatórias, e não a topologia de conexão.
- A dependência concreta permanece: estruturas e conexões não coplanares exigem a semântica de terreno natural × greide de projeto × conexão (proposta no 05 §3) antes de serem implementadas.
- As citações de linha do 03 (`RoadConnections.cs:44,86,111`) passam a ser lidas conforme a tabela acima: a linha 86 é a recusa intencional de desnível e a linha 111 compara cotas de projeto.

## Terminologia

Onde o 03 diz "contêiner v2", leia-se **`UWS1` versão 2** (decisão 2.1 do responsável, registrada no 05 §1).
