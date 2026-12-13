# Legado Godot — material de referência

Material recuperado da base Godot antes de ela ser descartada (13/12/2026). **Só referência:** nada aqui é compilado
nem deve ser copiado como código para `Assets/`. A arquitetura Unity tem regras próprias.

| Pasta | Conteúdo | Uso |
|---|---|---|
| `visual/RoadGizmos.cs.txt` | Gizmos do editor viário: halos concêntricos, núcleo luminoso, feixes verticais com fade, alças, guias tracejadas e cores de estado | Referência da identidade visual dos controles viários |
| `visual/glass.gdshader.txt` | Vidro quente da HUD: amostras em espiral (≈ 14 px), tinta `rgba(38,29,22,.64)`, ≈ 36% da cena, brilho de borda | Referência do painel translúcido |
| `visual/Tokens.cs.txt` | Tokens de cor e medida da HUD (acento `#38BDF8`, âmbar, coral, alvos de 44 px) | Referência de paleta |
| `icones/` e `icones/vias/` | Ícones SVG da HUD e os 13 pictogramas de via (24 × 24, traço 1,75) | Fonte vetorial para novos ícones |
| `cenas/*.json` | 15 cenas de teste no formato de save antigo (cruzamento agudo, sobreposição recusada, lote de esquina…) | Casos de geometria para reproduzir como checks na nova base; o formato não é o UWR1 |
