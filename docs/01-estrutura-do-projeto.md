# Estrutura do Urbanworks · Unity

A raiz do repositório é o projeto Unity. Abra a pasta que contém `Assets`, `Packages` e `ProjectSettings`. Consulte o [guia de abertura](../README.md).

## Dependências permitidas

| Camada | Código existente | Responsabilidade |
|---|---|---|
| Domínio | [Alignment.cs](../Assets/Urbanworks/Domain/Alignment.cs) | Coordenadas em metros, eixo, tangentes e bordas. C# sem UnityEngine. |
| Aplicação | [Sketchbook.cs](../Assets/Urbanworks/Application/Sketchbook.cs) | Identidade da rede, propostas, histórico e [persistência UWR1](../Assets/Urbanworks/Application/NetworkSnapshot.cs). Depende do domínio. |
| Cliente | [SketchView.cs](../Assets/Urbanworks/Client/SketchView.cs) e [StripBuffers.cs](../Assets/Urbanworks/Client/StripBuffers.cs) | Mouse, câmera, leitura do catálogo, prévia e malha. [Instrumentos](../Assets/Urbanworks/Client/SurveyOverlay.cs), [material procedural](../Assets/Urbanworks/Client/Landscape.shader) e [HUD de infraestrutura](../Assets/Urbanworks/Client/InfrastructureHud.cs). Depende de aplicação e domínio. |
| Editor | [Workspace.cs](../Assets/Urbanworks/Editor/Workspace.cs) | Cria ou abre a cena pelo menu Urbanworks. A inicialização visual ocorre em Play. |
| Ferramentas | [Urbanworks.Model.csproj](../Tools/Urbanworks.Model/Urbanworks.Model.csproj) | Compila os mesmos fontes de domínio e aplicação fora da Unity para net10.0 e netstandard2.1. |

Os arquivos de definição de assembly separam as três primeiras camadas. O nome **Core** nas especificações designa o conjunto de regras e estado independente do cliente. Identificadores de tipos nas propostas ilustram contratos futuros. A presença de um nome no texto não comprova a existência de uma classe.

## Dados e limites

O [catálogo de vias](../packs/usa/roads.json) oferece 17 perfis experimentais. O cliente lê identificação, nome, largura e elementos para representar a seção em faixas. A composição por faixas ainda precisa ser interpretada no domínio. O pacote ativo é USA. Os demais dados regionais ficam reservados às respectivas expansões.

O plano local usa X e Z em precisão dupla. Y é a altura na apresentação. A conversão para vetores de precisão simples ocorre no cliente. A origem geográfica e a amostragem de relevo continuam pendentes.

## Evolução

Para cada capacidade nova, localizar primeiro a autoridade na [matriz de dados](referencias/matriz-de-propriedade-de-dados.md). Colocar invariantes e cálculos no domínio, transações na aplicação e interação no cliente. A simulação deve avançar em passos fixos, independente de câmera e FPS. Dados persistidos não devem depender de cenas, malhas, componentes ou IDs da Unity.

A [sequência de entregas](plano-operacional-de-desenvolvimento.md) orienta a implementação. A [matriz de integração](referencias/matriz-de-integracao.md) orienta os contratos. Criar módulos quando houver um caso de uso real.
