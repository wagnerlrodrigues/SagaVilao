# Texturas do Saga: Vilão

## O que está no jogo agora

Texturas cartoon **geradas proceduralmente** pelo script
`Assets/Scripts/SagaTextures.cs` (grama, pedra, madeira, tecido, metal,
folha e pele), aplicadas em arena, bordas, caixas, pilar, árvores, Vilão
e Herói. São originais do projeto: custo zero, sem arquivo externo e sem
risco de licença. O visual combina com o estilo cartoon isométrico.

## Fontes gratuitas pesquisadas (CC0) para evoluir depois

Pesquisa feita em 27/12/2026. CC0 = domínio público: uso comercial
permitido, sem obrigação de crédito (creditar é gentileza).

- **Kenney** — packs de assets de jogo em CC0, incluindo o
  *Retro Fantasy Kit* (texturas cartoon de pedra, tábuas, telhado, cerca,
  árvore): https://kenney.nl/assets/retro-fantasy-kit
  É a fonte mais alinhada ao visual cartoon do jogo; ideal para trocar
  as primitivas por modelos de verdade depois.
- **ambientCG** — biblioteca enorme de materiais PBR CC0 (ex.: *Grass 005*
  para grama, madeiras, pedras, tecidos): https://ambientcg.com
  Visual mais realista; usar com cautela para não quebrar o cartoon.
- **Poly Haven** — texturas/HDRIs/modelos CC0 de alta qualidade:
  https://polyhaven.com
  Também realista; bom para céu/HDRI e materiais pontuais.

## Como trocar depois

1. Baixe o pack (ex.: Retro Fantasy Kit do Kenney) e coloque os PNGs em
   `Assets/Textures/`.
2. No `SagaBootstrap`, troque `SagaTextures.Apply(...)` por um material
   com a textura importada, ou estenda `SagaTextures` para carregar de
   `Resources`.
3. Guarde o arquivo de licença do pack junto do projeto.
