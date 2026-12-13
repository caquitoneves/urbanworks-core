# ADR 0005 — Validade geométrica separada de viabilidade viária

> **Aplicação na Unity · 13/12/2026.** Consulte o [ADR 0006](0006-unity.md). O registro abaixo conserva a motivação e as decisões originais. Exemplos técnicos e evidências da base anterior têm valor histórico.

**Situação:** aceita (12/12/2026, decisão D-06 da [revisão integrada](../referencias/revisao-integrada-dos-sistemas.md))

## Contexto

O [Plano Estratégico, seção 5.1](../00-plano-estrategico.md), registra o ângulo mínimo de cruzamento de 10° como valor provisório. No Core, `NetworkRules` mantém `MinCrossingAngleDegrees = 10`. `ConnectCommands` e a divisão de ruas no cruzamento recusam ângulos menores, e `JunctionOutline` usa o valor ao calcular a extensão das bordas.

O [Sistema 04, §20.3](../sistemas/04-mobilidade-e-transporte.md), pediu um ADR antes da Fase 2 para esclarecer se os 10° servem só à integridade geométrica ou também à viabilidade viária. O estudo de [mobilidade e trânsito](../referencias/mobilidade-e-transito.md) recomenda calibrar ângulo, raio e espaçamento por perfil e região.

## Problema

Duas perguntas diferentes estavam respondidas pelo mesmo número:

- **Validade geométrica:** a interseção produz geometria consistente, sem polígonos degenerados, bordas que não se separam ou topologia quebrada?
- **Viabilidade viária:** o cruzamento tem condições adequadas de visibilidade, segurança, movimentos e operação para veículos, pedestres e bicicletas?

Um cruzamento pode ser geometricamente válido e ser uma solução viária ruim. Usar um único ângulo universal para as duas perguntas mistura integridade do motor com regra de engenharia que depende de perfil e de região.

## Decisão

1. **As duas validações são separadas.**
   - A **validade geométrica** pertence ao Core viário e é verificada pelas propriedades reais da geometria: contorno do cruzamento fechado, bordas que se separam, ausência de polígonos degenerados e de sobreposição além do cruzamento, comprimento mínimo restante entre cruzamentos.
   - A **viabilidade viária** pertence à Engenharia Viária, em coordenação com o Sistema 04. Ela considera ângulo, raio, largura, velocidade de projeto e movimentos permitidos. Seus limites vêm dos perfis de via e das regras regionais, nunca de constantes universais do Core.
2. **Os 10° não são invariante universal de geometria.** O valor permanece **provisório** como proteção do motor até que verificações baseadas nas propriedades da geometria sejam validadas por cenas e testes específicos de cruzamentos agudos.
3. **Nenhuma alteração de código nesta decisão.** A constante e os comandos atuais continuam como estão. A substituição da proteção angular por verificações de propriedades, quando ocorrer, será uma mudança de código própria, com testes, e não altera o comportamento aprovado do Passo 11 sem nova validação.
4. **Viabilidade não bloqueia em silêncio.** Quando houver critérios de viabilidade, a prévia explica o motivo (aviso ou recusa, conforme a regra do perfil ou do pacote), separadamente das falhas geométricas.

## Alternativas consideradas

| Alternativa | Por que não foi escolhida |
|---|---|
| Manter 10° como regra geométrica universal e definitiva | Confunde integridade do motor com engenharia viária e impede calibração por perfil e região |
| Tratar 10° como critério de viabilidade viária | Um ângulo isolado não decide viabilidade; raio, largura, velocidade e movimentos também importam |
| Remover o limite já | Retiraria a proteção do motor antes de existirem verificações de propriedades testadas |

## Consequências

- O [Sistema 04, §20.3](../sistemas/04-mobilidade-e-transporte.md), e a sua questão 11 ficam encerrados por este ADR.
- O [Plano Estratégico, seção 5.1](../00-plano-estrategico.md), registra a distinção na tabela de regras de rua válida.
- A Fase 2 inclui cenas de teste de cruzamentos agudos para validar as verificações geométricas antes de qualquer mudança na constante.
- Critérios de viabilidade entram nos perfis de via e nos pacotes regionais quando a Engenharia Viária e o Sistema 04 os especificarem. Nenhum valor numérico é fixado aqui.
