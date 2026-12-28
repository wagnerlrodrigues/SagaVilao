# Saga: Vilão

> Você é o chefão dos heróis. Reescreva o final.

Jogo de ação cartoon isométrico em Unity (2022.3, C#): num livro de
contos onde o herói sempre vence no último capítulo, o Vilão decide
reescrever a história. Derrote o Herói e ele volta — mais esperto, com
habilidades novas, aprendendo os seus hábitos.

## O jogo

- **Duelo soulslike** Vilão vs Herói (níveis 1–10): combo de 4 golpes,
  pesado carregado, esquiva, dash ofensivo, parry, aura/buff/especial,
  postura e quebra de guarda; o Herói bloqueia, rola, cura estilo
  estus (e finge que vai curar), sente medo e aprende seus hábitos.
- **5 capítulos**: Vila do Começo Feliz, Floresta do Atalho, Torneio
  dos Campeões, Biblioteca das Edições, Castelo do Último Capítulo —
  com narrativa, diálogos, vozes procedurais e objetivo sempre visível.
- **Reescrever palavras** na Biblioteca (FECHADO → ABERTO...) e
  **15 Páginas Perdidas** colecionáveis.
- Skins, loja de melhorias, conquistas, registro do confronto e
  escolha de final após o nível 10.
- Visual cartoon com shader toon próprio (`Saga/PremiumToon`), outline,
  bloom, água com espuma, texturas pintadas proceduralmente e props
  modelados via Blender (script Python/bpy). Música, sons e vozes são
  100% procedurais — sem assets de terceiros.

## Como jogar

Abra o projeto no Unity Hub (2022.3 LTS+), abra `Assets/Scenes/Main.unity`
e aperte Play. O jogo se monta sozinho via `SagaBootstrap` (não é preciso
configurar a cena). Active Input Handling precisa estar em **Both**.

Build Windows: `File → Build Settings → Build`, ou batchmode com
`-buildWindows64Player`.

## Controles

| Ação | Teclado/mouse | Controle |
|---|---|---|
| Mover | WASD | Analógico esquerdo |
| Mirar | Mouse | Mira travada / direção do movimento |
| Combo | Botão esquerdo | X/Quadrado |
| Pesado (segure = carregado) | Botão direito | Y/Triângulo |
| Esquiva | Espaço/Shift | A/X |
| Dash ofensivo | C | LT |
| Parry | G / botão do meio | — |
| Aura / Buff / Especial | Q / E / R | LB / RB / RT |
| Poção | V | B/Círculo |
| Reescrever palavra (Cap. 4) | T | Botão 10 |
| Mira travada | Tab/F | R3 |
| Pausa | Esc/P | Start |

## Estrutura

- `Assets/Scripts/` — gameplay, narrativa (`SagaStory`/`SagaScript`),
  áudio e vozes procedurais (`SagaAudio`), texturas (`SagaTextures`)
- `Assets/Resources/Models/` — FBX gerados no Blender; fontes `.blend`
  e prévias em `ModelsSource/`
- `Assets/Art/` — direção de arte, roteiro de progressão e narrativa
  (`roteiro-*.md`, `visual-*.md`, `material-duelo.md`)
- `Assets/Editor/SagaShot.cs` — captura de tela em batchmode para o
  fluxo modelar → print → ajustar → build

## Estado

Jogável de ponta a ponta: duelo + 5 capítulos + final. Desenvolvido por
Wagner Rodrigues com apoio de assistentes de IA (Mestre/Muse, ChatGPT,
Claude e Gemini) em código, arte procedural, modelagem via script e
roteiro.

*O livro que o Herói nunca quis ler. Hoje, a tinta é sua.*
