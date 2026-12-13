# Integração entre editor viário e HUD · Unity

Complemento do [plano operacional](../plano-operacional-de-desenvolvimento.md). A [especificação do HUD](../especificacoes/interface-e-hud.md) descreve o comportamento desejado. A [engenharia viária](../03-engenharia-viaria.md) define a validade da proposta.

## Um fluxo de informação

1. O cliente distingue interação com a interface de um gesto no mundo. Projeta o cursor, escolhe o alvo visual e envia a intenção em coordenadas locais.
2. A aplicação abre uma proposta sobre a revisão vigente. Para cada gesto conserva o alvo, o estado inicial e os dados regionais utilizados.
3. O domínio calcula traçado, contornos, conflitos, conexões e consequências nos lotes. Uma alteração local deve invalidar apenas a região dependente.
4. O cliente mostra uma prévia com comprimento, ângulo, raio e inclinação quando calculáveis. Uma área de conflito permanece localizável ao mudar o zoom.
5. Confirmar revalida a revisão e aplica o conjunto inteiro. Cancelar descarta a proposta. Falha ou revisão divergente deve explicar o impedimento. A operação posterior recebe as alterações confirmadas.
6. Uma obra aprovada pode aguardar execução. O Sistema 05 determina sua condição administrativa. O Sistema 04 consome apenas a disponibilidade efetiva.

## Perfis e catálogo

Ler o [catálogo regional](../../packs/usa/roads.json) como dados versionados. A família declarada organiza os filtros. Alterar a largura não reclassifica uma via. Exibir largura, distribuição das faixas, sentido, passeios, canteiro, ciclovia e estacionamento conforme os elementos disponíveis. O catálogo deve aceitar perfis assimétricos e transições. Dimensões experimentais precisam ser identificadas.

## Pendências de decisão

- Restrições de interseções em nível em vias expressas.
- Unidades exibidas no pacote USA. Os cálculos permanecem em metros.
- Calibração dos perfis, classificação funcional, acesso por vielas e prioridade de espaços compartilhados.
- Validação do arranjo dos controles no [roteiro de interação](../especificacoes/interface-e-hud.md) e escolha de tecnologia de interface.

Os critérios de passagem ficam no [plano operacional](../plano-operacional-de-desenvolvimento.md).
