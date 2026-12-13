# Urbanworks — Ocupação Configurável de Lotes (Lot Layout) v2

> **Natureza:** visão de produto e arquitetura de gameplay da **Fase 2**. Registrado em 12/12/2026, durante o passo 6 da Fase 1.
> Este é o "adendo complementar de construção" citado no [Modelo de Produto](../02-modelo-de-produto.md) e no [Plano Estratégico](../00-plano-estrategico.md).
> Referências visuais: [Referências de construção](../referencias/referencias-de-construcao.md).
>
> **Proteção da Fase 1:** nada aqui é implementado agora. O `FrontageValidator`, o índice espacial e os critérios de aceite do passo 6 não mudam. As classes de `LotLayout` só nascem na Fase 2.

## 1. Contexto e motivação

O passo 5 provou que o Urbanworks suporta lotes irregulares (triangulares, em L, estreitos e curvos). Mas um lote vazio com sua área edificável não basta para que os edifícios gerados dentro dele sejam visual e urbanisticamente plausíveis.

O Citystate Metropolis permite subdividir o lote antes de gerar o edifício: em vez de um único prédio preencher toda a área construível, o jogador desenha áreas funcionais internas, como edifícios, estacionamentos, pátios e jardins.

**Diretriz:** o Urbanworks adota a **Ocupação Configurável de Lotes (Lot Layout)**. O jogador atua como um pequeno arquiteto-urbanista e define como o terreno é preenchido.

## 2. Definição arquitetural (Core × apresentação)

O `LotLayout` **não é detalhe de renderização da Unity**. Ele tem geometria, regras de validação e dados espaciais, então pertence ao **Core**. A Unity apresenta e permite a edição visual.

```text
Lot (já existe no Core)
 ├── polygon (o lote legal)
 ├── frontages[] (frentes para rua)
 ├── buildableArea (lote menos recuos)
 └── layout (LotLayout)  <-- Fase 2, no Core
      ├── BuildingFootprint[]
      ├── Courtyard[]
      ├── ParkingArea[]
      └── LandscapeArea[]
```

### 2.1 Componentes
- **`BuildingFootprint`:** polígono onde um edifício procedural é gerado. O gerador lê este polígono, não a área edificável inteira.
- **`Courtyard`:** áreas internas de convivência ou recuos maiores entre edifícios.
- **`ParkingArea`:** superfícies de estacionamento descoberto.
- **`LandscapeArea`:** jardins, praças e vegetação.

### 2.2 Geometria não ortogonal
1. **Contorno com curvas.** O `BuildingFootprint` aceita segmentos retos e **curvos** (Bézier e, se útil, arcos). A representação paramétrica é a original e é preservada para edição. Para operações de polígono (Clipper2, sobreposição, área), a curva é discretizada em segmentos com tolerância definida, como já é feito com as bordas das ruas.
2. **Orientação de fachada própria.** Em lotes com várias frentes, o footprint tem sua referência de fachada (por exemplo, o índice da frente ou um ponto de acesso). O jogador escolhe se o edifício olha para a avenida, para a rua lateral ou para um pátio interno.
3. **Geração procedural não retangular.** A malha 3D acompanha o footprint (paredes diagonais, fachadas curvas). Não é um prisma ortogonal padronizado.

### 2.3 Edição não destrutiva do layout
**Regra de ouro: perder acesso não destrói a ocupação.** Se uma rua for movida e o lote ficar sem acesso, o `LotLayout` e as construções permanecem geometricamente intactos. O lote fica em alerta (operações pausadas, sem crescimento, sem novos moradores), mas nada é demolido ou apagado automaticamente. O jogador corrige o acesso ou aceita as consequências.

> Isso já vale na Fase 1: um lote sem acesso mantém polígono e área edificável, e as frentes perdidas ficam registradas para correção (passo 6).

## 3. Escopo e evolução

**Fase 2 (base): subdivisão e geometria**
- Modelo de dados do `LotLayout` no Core.
- Ferramenta de desenho e subdivisão na Unity.
- Malha 3D que preenche footprints irregulares (paredes diagonais e curvas) de forma estrutural e válida.
- Sugestão automática de ocupação para lotes complexos.

**Detalhes arquitetônicos para polimento posterior**

A antiga indicação de “Fase 2.5” era provisória. A alocação dos refinamentos depende do planejamento oficial. Ver a [proposta do Sistema 03, seção 17](../sistemas/03-lot-layout-e-implantacao.md).
- Varandas, sacadas, marquises e recuos.
- Variações de materiais, texturas e fachadas ricas.
- Interiores visíveis, se aplicável.

Assim o diferencial técnico (prédios não retangulares em lotes irregulares) é provado antes do investimento pesado em arte procedural.

## 4. Relação com os sistemas existentes
- **`FrontageValidator` (passo 6):** continua operando sobre as `frontages[]` do lote inteiro.
- **Edição não destrutiva:** mover uma rua pode deixar o lote sem acesso; o `LotLayout` é preservado e marcado como precisando de intervenção.

## 5. Compatibilidade com a geometria atual (avaliada em 12/12/2026)
- `Polygon2` (vértices) continua sendo a forma discretizada usada pelo Clipper2. Um contorno paramétrico (retas + Bézier) para footprints entra como tipo novo que se discretiza em `Polygon2`, sem mudar o que existe.
- A frente do lote já é um trecho de borda com rua + intervalo paramétrico; a orientação de fachada pode referenciar essas frentes.
- `PolygonClipping` já faz interseção e diferença, que é o necessário para validar footprints dentro da área edificável e sem sobreposição entre si.
- Nenhuma incompatibilidade com o passo 6.

## 6. Regra de variação da sugestão automática (Fase 2)

*(Adendo de 12/12/2026. Requisito de design para a Fase 2; nada disto é código no passo 9.)*

A seção 2 diz **o que** o `LotLayout` contém e **como** a geometria é representada. Falta a regra de variação da
sugestão automática. Se a sugestão devolver sempre o mesmo footprint para o mesmo arquétipo (por exemplo, sempre um
retângulo de 12 × 10 m para a casa isolada), quem aceitar a sugestão em 10 lotes seguidos termina com 10 casas
idênticas. A cidade fica uniforme, e a promessa de variedade arquitetônica morre na primeira hora de jogo.

**Princípio:** a variação não é "caos controlado", é **diversidade plausível**. A cidade deve parecer construída por
pessoas diferentes, ao longo do tempo, com restrições diferentes. Quem aceita a sugestão em 10 lotes deve pensar "cada
um é diferente, mas todos parecem casas americanas de bairro", e não "o jogo sorteou um footprint para cada um". Se a
sugestão for uniforme, o jogador desiste dela e faz tudo à mão; se for variada e plausível, confia no jogo.

### 6.1 Forma do lote (geometria)

A sugestão respeita a forma da área edificável:

| Forma do lote | Footprint sugerido |
|---|---|
| Retangular | Footprint reto, alinhado à frente |
| Em L (côncavo) | Footprint em L, ou dois footprints menores + `Courtyard` no canto |
| Triangular | Dois footprints retangulares + `Courtyard` triangular, ou footprint único com uma parede diagonal |
| Curvo (frente na curva) | Footprint com fachada curva acompanhando a rua |
| Estreito e longo | Footprint alongado, profundo, com `LandscapeArea` nos fundos |

**Regra:** o footprint sugerido não pode ignorar a geometria do lote. Um footprint retangular sugerido para um lote
triangular é um erro.

### 6.2 Orientação da rua (fachada)

A fachada do footprint fica voltada para a frente do lote (`frontage`):
- **lote de esquina** (duas frentes): duas fachadas, ou a escolha de uma principal (a de maior `[t0, t1]` ou a da rua
  mais larga);
- **lote de uma frente:** orientado para essa frente;
- **frente curva:** o footprint acompanha a curva (parede frontal curva ou fachada segmentada em ângulos).

**Regra:** o footprint sugerido nunca fica de costas para a rua.

### 6.3 Contexto urbano (uso e arquétipo)

| Arquétipo | Footprint sugerido |
|---|---|
| Single-Family Detached | Recuo frontal, quintal, garagem lateral |
| Mid-Rise Apartment | Compacto, recuo frontal menor; no fundo, se houver frente comercial |
| Mixed-Use Mid-Rise | Cobre mais da frente, térreo comercial contínuo, residencial acima |
| Industrial / Warehouse | Grande, retangular, com pátio de carga |

**Regra:** arquétipos diferentes não recebem o mesmo footprint. Uma casa isolada e um prédio de média altura não podem
ter a mesma projeção.

### 6.4 Aleatoriedade controlada (seed)

Dois lotes com o mesmo arquétipo, a mesma forma e a mesma orientação podem gerar footprints **diferentes**, dentro de
uma faixa plausível, a partir da **seed** da cidade:
- **dimensão:** 12 × 10 m, 10 × 12 m, 14 × 9 m (dentro do que o lote permite);
- **recuo:** 3, 4 ou 5 m (dentro do limite das regras de lote e da zona);
- **pátio:** com ou sem `Courtyard` interno.

**Regra:** a variação usa a seed determinística do `CityState`. O mesmo save, reaberto, gera os mesmos footprints;
cidades com seeds diferentes geram variações diferentes.

> **Nota técnica (passo 9):** o `CityState` ainda não tem seed. Ela entra com a sugestão de lotes (Fase 2) ou com a
> simulação (Fase 3), a que vier primeiro, e vai para o save. Os limites da variação vêm das regras de lote e das zonas
> do pacote regional (`zoning.json`: pavimentos, taxa de ocupação, recuos por zona).

### 6.5 O que não fazer

- **Variar só a malha 3D.** Janelas e cores diferentes não resolvem footprints idênticos: o footprint varia primeiro.
- **Virar caos.** Um lote residencial não vira footprint de 100 × 100 m; as regras de lote e o zoneamento limitam.
- **Usar aleatoriedade não determinística.** Nada de `Random` sem seed; a seed da cidade é a fonte.
- **Ignorar a edição manual.** Se o jogador ajustou o footprint, a sugestão automática não o sobrescreve (seção 2.3).

### 6.6 Critério de aceite (Fase 2)

- **Dez lotes retangulares idênticos** (12 × 10 m), mesmo arquétipo de casa isolada, mesma orientação, sugestão
  aceita em todos: **10 footprints diferentes** (na dimensão, no recuo ou no pátio), não 10 cópias.
- **Lote triangular:** o footprint respeita a geometria triangular, sem retângulo vazando do lote.
- **Lote de esquina** com duas frentes: duas fachadas, ou a escolha justificada de uma fachada principal.
- **Determinismo:** a mesma cena com a mesma seed gera os mesmos footprints; outra seed gera footprints diferentes.
- **Snapshot SVG:** as 10 casas da primeira cena aparecem com footprints diferentes.

**Pergunta para a Fase 2:** quantas regras o algoritmo precisa para produzir variação plausível? A resposta vem do
playtest, não agora.
