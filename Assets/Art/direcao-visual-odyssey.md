# Saga: Vilão — Direção visual "conto colorido polido"

> Inspiração: a *filosofia* de Mario Odyssey/Galaxy — 3D colorido, agradável,
> legível e polido — aplicada a um vilão monstro roxo que reescreve um livro
> de conto, com duelo e vila. **Sem copiar assets, personagens, ícones, sons
> ou layouts da Nintendo.** O que se empresta é método: cor como identidade de
> zona, silhueta legível em 1 segundo, luz consistente colando formas
> diferentes, e contraste quente/frio guiando o olho.
>
> Alvo técnico: Unity 2022.3, **Built-in Render Pipeline**, shader Standard,
> texturas procedurais já existentes (`SagaTextures.cs`), props do Blender.
> Este documento é só direção de arte — nenhum valor aqui exige pacote novo.

---

## 1. Princípios (o que faz parecer "polido" e não "primitiva colorida")

1. **Uma cor dominante por zona.** Vila = verde-água + céu azul + telhados
   quentes. Arena = pergaminho + tinta/roxo. O jogador sabe onde está pela
   cor ambiente, sem minimapa. A cor de destaque (roxo do Vilão, dourado do
   Herói) nunca é a cor dominante do cenário — ela *fura* o cenário.
2. **Regra 60-30-10.** ~60% cor base da zona (grama/céu ou pergaminho),
   ~30% cor de apoio (madeira, pedra, telhado), ~10% acento saturado
   (roxo, dourado, vermelho de perigo). Se tudo é saturado, nada é destaque.
3. **Nada de cinza puro nem preto puro.** Todo neutro é tingido: pedra é
   azul-acinzentada, sombra é roxo-azulada, "preto" é tinta `#2B1B3D`.
   É isso que separa cartoon agradável de cena lavada.
4. **Sombra colorida, nunca buraco preto.** Sombra recebe luz ambiente
   azul/roxa (ver §3). Se a sombra está preta, o ambient está fraco.
5. **Formas arredondadas e grossas.** Bevel em tudo que o Blender exportar,
   cantos de telhado/cerca/caixa nunca 90° vivos. Proporção "fofa": portas
   largas, telhado maior que a parede, árvore = tronco curto + copa bola.
6. **Silhueta primeiro, detalhe depois.** Vilão = triângulo invertido grande
   (ombros/chifres), Herói = vertical com espada/escudo legíveis, casa =
   retângulo + triângulo de telhado. Teste: screenshot em preto e branco a
   10% do tamanho — ainda dá para identificar quem é quem?
7. **Luz quente de um lado, preenchimento frio do outro.** Sol amarelado
   `#FFF1D6`, ambient céu azul. Esse par quente/frio é 80% do "look".
8. **Legibilidade de gameplay manda na arte.** Telégrafo de ataque, área de
   perigo e item coletável usam as cores reservadas (§2.5) e nada mais no
   cenário pode usar essas cores na mesma saturação.

---

## 2. Paleta (hex)

Âncoras já usadas no projeto (material-duelo.md) são mantidas e expandidas —
não trocar as seis primeiras sem revisar UI/ícones junto.

### 2.1 Núcleo do jogo (identidade)

| Papel | Hex | Uso |
|---|---|---|
| Pergaminho | `#F2E4BF` | chão da arena, páginas, UI clara |
| Tinta | `#2B1B3D` | "preto" do jogo: contornos, texto, sombras profundas |
| Roxo Vilão | `#7B2CC9` | pele/energia do Vilão, Q, corrupção |
| Azul Herói | `#3D8BFF` | Herói, céu de apoio, efeitos do bem |
| Dourado | `#F5C518` | recompensa, Fragmentos, E, detalhes nobres |
| Verde stamina | `#4CE05A` | stamina/positivo (reservado, ver §2.5) |

### 2.2 Vila do Começo Feliz (dia, acolhedora)

| Elemento | Base | Sombra/variação | Destaque |
|---|---|---|---|
| Céu (horizonte → topo) | `#BFE9FF` → `#4FA8E8` | — | nuvens `#FFFFFF` |
| Grama | `#58B84C` | `#3E9440` (manchas) | flores `#FFD93D` / `#FF7BAC` |
| Terra/caminho | `#D9A066` | `#B97F4A` | pedrinhas `#EAD9B0` |
| Parede casa (reboco) | `#FFF3D9` | `#F0D9AE` | viga `#8A5A33` |
| Telhado A (vermelho) | `#D94F3D` | `#B23A2C` | cumeeira `#F07B5F` |
| Telhado B (azul) | `#3E7CB1` | `#2F6191` | — |
| Telhado C (roxo, 1 casa só) | `#7B2CC9` | `#5C1F9E` | pista do Vilão na vila |
| Madeira (porta/cerca) | `#A06A3B` | `#7C4F28` | ferragem `#4A4A55` |
| Pedra (poço/muro) | `#9AA7B8` | `#75839A` | musgo `#6FA85C` |
| Copa de árvore | `#3FA34D` | `#2E7D3B` | fruto `#FF5757` |
| Tronco | `#7A4A2B` | `#5E3820` | — |
| Água (poço/fonte) | `#35C4E8` | `#1E93C4` | brilho `#DFF7FF` |
| Janela acesa | `#FFC94D` (emissive) | — | moldura `#8A5A33` |

Regra da vila: telhados alternam A/B, **uma única** casa com telhado roxo
(a do autor/narrador) — vira ponto de referência e foreshadowing.

### 2.3 Arena do duelo (página do livro)

| Elemento | Base | Sombra/variação | Destaque |
|---|---|---|---|
| Chão-página | `#F2E4BF` | `#E3CFA0` (bordas) | linhas de texto `#C9B083` |
| Borda/capa do livro | `#6B3FA0` | `#4E2C78` | filete dourado `#F5C518` |
| Pilar/coluna | `#EDE3CC` | `#CBBFA3` | capitel `#F5C518` |
| Pedra da arena | `#8E9BB5` | `#67748F` | runa `#7B2CC9` (emissive) |
| Tinta derramada | `#2B1B3D` | — | brilho roxo `#9D4DFF` |
| Céu da arena (início) | `#AEE3FF` → `#5FA8E0` | — | páginas voando `#FFF8E7` |
| Céu fase 2 / corrupção | `#5B3A8E` → `#2B1B3D` | — | relâmpago `#C9A7FF` |
| Fog fase 2 | `#4A2C73` | — | — |

### 2.4 Personagens

| | Vilão | Herói |
|---|---|---|
| Pele/armadura | `#7B2CC9` base, `#9D4DFF` luz, `#4E1A86` sombra | armadura `#DCE6F2`, sombra `#9FB3CC` |
| Acento | barriga/focinho `#C9A7FF`, garras `#F2E4BF` | capa/túnica `#3D8BFF`, sombra `#2563C4` |
| Olhos | `#FFD93D` (emissive leve) | `#2B1B3D` |
| Metal | bracelete `#8A5A33`/couro | espada `#E8F1FA`, guarda `#F5C518` |
| Energia | Q `#9D4DFF`, R tinta `#2B1B3D`+`#C9A7FF` | golpe `#7FC4FF`, parry `#FFFFFF`+`#F5C518` |

Contraste garantido: Vilão roxo sobre pergaminho claro; Herói azul/branco
sobre pergaminho e sobre roxo da fase 2. Nunca colocar Vilão sobre fundo
roxo saturado sem contorno de luz (rim/fill, §3.4) atrás dele.

### 2.5 Cores reservadas (gameplay — cenário não usa)

| Significado | Hex | Regra |
|---|---|---|
| Perigo/telégrafo inimigo | `#FF3B30` | só área de dano e aviso |
| Cura/positivo | `#4CE05A` | só stamina/cura/confirmar |
| Recompensa/coletável | `#F5C518` com brilho | Fragmentos, baú, objetivo |
| Objetivo/marcador | `#FF9F1C` | seta/portão norte da vila |
| Interagível | contorno `#FFFFFF` pulsante | nunca cor chapada nova |

### 2.6 Saturação e valor (HSV, guia rápido)

- Cenário: saturação **45–75%**, valor **55–95%**. Abaixo de 40% de
  saturação a cena "morre"; acima de 85% em área grande, cansa e briga
  com os personagens.
- Personagens/efeitos: saturação **70–100%** — são eles que saltam.
- Fundo distante (montanhas, nuvens baixas): saturação **25–45%** e valor
  alto — o fog (§3.3) faz esse trabalho; não pintar longe saturado.
- Um acento quente por tela no máximo além do sol (telhado vermelho *ou*
  janela acesa *ou* marcador laranja em destaque).

---

## 3. Iluminação — Unity 2022.3 Built-in

Dois presets (vila/arena) + variante fase 2. Tudo em
`Window > Rendering > Lighting` (Environment) + 1 Directional Light +
no máximo 2–3 Point Lights sem sombra. Sem bake obrigatório: o jogo já roda
realtime; bake é otimização opcional (§3.6).

### 3.1 Sol (Directional Light)

| Propriedade | Vila | Arena | Arena fase 2 |
|---|---|---|---|
| Rotation (X, Y, Z) | `50, -35, 0` | `55, -30, 0` | `45, -30, 0` |
| Color | `#FFF1D6` | `#FFF6E0` | `#C9A7FF` |
| Intensity | `1.15` | `1.10` | `0.85` |
| Shadow Type | Soft Shadows | Soft Shadows | Soft Shadows |
| Shadow Strength | `0.75` | `0.80` | `0.85` |
| Shadow Bias / Normal Bias | `0.05 / 0.4` | `0.05 / 0.4` | idem |
| Near Plane | `0.2` | `0.2` | idem |

- Sol alto e lateral: ilumina rostos, sombra curta e legível no chão
  (importante para julgar distância no duelo).
- **Nunca** Shadow Strength `1.0`: sombra 100% preta quebra o cartoon.
- Se aparecer acne/peter-panning, ajustar Normal Bias antes de mexer no Bias.

### 3.2 Céu e ambient

Opção A (recomendada, zero asset): material **Skybox/Procedural**.

| Propriedade | Vila/Arena | Fase 2 |
|---|---|---|
| Sun | High Quality | High Quality |
| Sun Size | `0.04` | `0.03` |
| Atmosphere Thickness | `1.0` | `1.6` |
| Sky Tint | `#4FA8E8` | `#5B3A8E` |
| Ground Color | `#8FD0A0` (vila) / `#E3CFA0` (arena) | `#2B1B3D` |
| Exposure | `1.15` | `0.85` |

Opção B (controle total da paleta): **Ambient Source = Gradient**
(Trilight) em Lighting > Environment — é a opção que mais "gruda" a paleta
deste documento na cena, porque as três cores são escolhidas a dedo:

| Ambient | Vila | Arena | Fase 2 |
|---|---|---|---|
| Sky Color | `#BFE3FF` | `#CFE8FF` | `#6B4FA3` |
| Equator Color | `#FFE9C9` | `#F2E4BF` | `#4A2C73` |
| Ground Color | `#5E9E57` | `#C9A86A` | `#241536` |
| Intensity Multiplier | `0.9` | `0.85` | `0.7` |

- Usar A **ou** B como fonte do ambient, não as duas brigando. Sugestão:
  skybox Procedural para o fundo + Gradient para o ambient (o fundo continua
  bonito, a luz fica previsível).
- Environment Reflections: Source = Skybox, Intensity `0.6` — só para dar
  vida a metal/água; acima disso o Standard vira espelho lavado.
- Ambient Mode: **Baked** se o céu não muda em runtime; **Realtime** só na
  transição da fase 2 (ou trocar as cores do Gradient por código na virada
  de fase — barato e controlado).

### 3.3 Fog

| Propriedade | Vila | Arena | Fase 2 |
|---|---|---|---|
| Fog | ligado | ligado (leve) | ligado |
| Color | `#BFE9FF` (= horizonte) | `#D8ECFF` | `#4A2C73` |
| Mode | Linear | Linear | Linear |
| Start / End | `35 / 90` | `45 / 110` | `18 / 55` |

- **Cor do fog = cor do horizonte do céu**, sempre. Fog de outra cor cria
  uma faixa visível onde o chão "termina".
- Na vila o fog é profundidade (montanhas azuis ao fundo); na arena é só
  para esconder a borda do livro; na fase 2 ele *fecha* o mundo — o aperto
  visual comunica perigo sem mudar geometria.
- Com fog até 90, a câmera pode ter Far `120` na vila: menos overdraw,
  mesmo visual.

### 3.4 Luzes de apoio (budget rígido)

Built-in Forward: cada luz realtime custa por objeto. Budget por cena:

1. **1 Directional** (sol, com sombra) — a única com sombra.
2. **1 Fill direcional sem sombra**, cor fria `#7FB2E8`, Intensity `0.25`,
   vindo do lado oposto ao sol (Rotation `30, 140, 0`). É o "céu rebatendo"
   que impede o lado escuro dos personagens de ficar morto.
3. **Até 3 Point Lights sem sombra** para pontos de interesse: janela/poço
   na vila (`#FFC94D`, Range `6`, Intensity `0.8`), runas/centro da arena
   (`#9D4DFF`, Range `10`, Intensity `0.6`, pulso lento se já houver
   sistema para isso).
4. Nada de Spot Light decorativo; spot só se virar mecânica (lanterna etc.).

Pixel Light Count (Quality Settings): `4` cobre o budget acima.

### 3.5 Sombras (Quality Settings, nível usado no build)

| Propriedade | Valor | Por quê |
|---|---|---|
| Shadow Distance | `60` (vila) / `45` (arena) | sombra além disso ninguém vê; ganha resolução |
| Shadow Cascades | `2` (4 só se sobrar GPU) | 2 já evita serrilhado perto |
| Shadow Resolution | High | personagens grandes na tela |
| Shadow Projection | Stable Fit | sem "nadar" ao mover a câmera |
| Shadows (geral) | Hard and Soft | soft é o look; hard só em qualidade baixa |

- Personagens e props de gameplay: Cast Shadows **On**, Receive **On**.
- Chão/página: Cast **Off**, Receive **On**.
- Partículas: Cast **Off** sempre.
- Blob shadow (círculo escuro translúcido `#2B1B3D` a 35% sob cada
  personagem) como *reforço* opcional se a sombra real ficar fraca em
  qualidade baixa — no duelo, saber onde o Herói pisa é gameplay.

### 3.6 Cor, câmera e bake (decisões que afetam tudo)

- **Color Space:** conferir em Project Settings > Player. Se o projeto está
  em Gamma e as cores atuais foram aprovadas assim, **não trocar para
  Linear no meio** sem retestar a paleta inteira (tudo clareia/lava).
  Linear é o "correto" para luz física, mas a paleta deste documento foi
  pensada para ser conferida por screenshot no estado atual do projeto.
- **Câmera:** Clear Flags = Skybox; FOV `55–60` no duelo (perto disso o
  Vilão de ~3,4 m impõe sem distorcer), `60` na vila. Near `0.3`, Far
  conforme §3.3.
- **Anti-aliasing:** MSAA `4x` (Quality Settings) — no Built-in Forward é
  barato e é metade do "polido" em aresta de telhado/espada. FXAA de
  pós-processamento, se um dia entrar, borra a textura procedural; preferir
  MSAA.
- **Bake (opcional, depois):** casas/poço/pilares marcados Static +
  Contribute GI, sol em Mixed, Lightmap Resolution `20` para iterar.
  Ganho: bounce de cor da grama nas paredes. Custo: rebake a cada mudança
  de layout. Só vale quando a vila parar de mudar.

---

## 4. Materiais (shader Standard, Built-in)

Regra geral: **Metallic quase sempre 0** (metal de verdade só espada/
ferragem), **Smoothness baixa** (cartoon é fosco; brilho é tempero, não
base). Smoothness alta + ambient forte = plástico molhado.

| Material | Albedo | Metallic | Smoothness | Emission | Nota |
|---|---|---|---|---|---|
| Grama | textura §5 / `#58B84C` | 0 | 0.05 | — | tiling grande, sem brilho |
| Terra/caminho | `#D9A066` | 0 | 0.05 | — | |
| Reboco parede | `#FFF3D9` | 0 | 0.10 | — | |
| Telha | textura §5 / `#D94F3D` | 0 | 0.25 | — | leve brilho de cerâmica |
| Madeira | textura §5 / `#A06A3B` | 0 | 0.15 | — | |
| Pedra | textura §5 / `#9AA7B8` | 0 | 0.10 | — | |
| Pergaminho/página | textura §5 / `#F2E4BF` | 0 | 0.08 | — | |
| Pele do Vilão | `#7B2CC9` | 0 | 0.35 | `#7B2CC9` × 0.08 | acetinado, não borracha |
| Barriga/focinho | `#C9A7FF` | 0 | 0.30 | — | |
| Armadura Herói | `#DCE6F2` | 0.6 | 0.55 | — | metal pintado, não cromado |
| Espada | `#E8F1FA` | 0.9 | 0.80 | `#7FC4FF` × 0.15 | único "espelho" do jogo |
| Dourado (guarda/moeda) | `#F5C518` | 0.8 | 0.65 | `#F5C518` × 0.10 | |
| Água | `#35C4E8`, alpha 0.85 | 0 | 0.90 | `#1E93C4` × 0.20 | Transparent; sem reflexo real |
| Janela acesa | `#FFC94D` | 0 | 0.2 | `#FFB830` × 1.2 | lê de longe, guia o olho |
| Runa/cristal | `#9D4DFF` | 0 | 0.4 | `#9D4DFF` × 1.5 | glow falso via sprite §7 |
| Tinta (poça/efeito) | `#2B1B3D` | 0 | 0.85 | `#7B2CC9` × 0.25 | tinta molhada brilha |

- **AO falso barato:** escurecer 15–25% a base de paredes, parte de baixo de
  telhados e contato com o chão — via vertex color no Blender ou faixa
  escura na textura. É o que "assenta" o prop no chão sem bake.
- **Contorno:** se um personagem sumir no fundo, primeiro corrigir com fill
  light/rim de cor complementar; outline por shader invertido só se isso
  falhar (custa uma passada e pode serrilhar).
- Um material por cor principal, reutilizado — nada de material novo por
  casa. Variedade vem de 2–3 cores de telhado/parede combinadas.

---

## 5. Texturas procedurais (evoluir o `SagaTextures.cs`, sem trocar a fonte)

O projeto já gera grama/pedra/madeira/tecido/metal/folha/pele por código —
isso é uma vantagem (custo zero, sem licença). Direção para elas ficarem
"Odyssey" e não "ruído":

### 5.1 Regras de desenho

1. **Baixa frequência, formas grandes.** Manchas/blobs arredondados de
   32–128 px numa textura de 512 — nada de grão fino fotográfico. De longe
   a textura vira cor; de perto, vira desenho.
2. **2–3 tons por textura**, todos da paleta §2 (base, sombra −15% valor,
   luz +10%). Sem preto/branco puros dentro da textura.
3. **Borda desenhada:** pedra, tábua e telha ganham contorno 2–4 px na cor
   sombra do material — é o traço de conto de fadas.
4. **Tileável de verdade** (wrap nas bordas) e tiling no material pensado
   por escala do mundo: grama repete a cada ~4 m, pedra a cada ~2 m,
   página **não** repete (UV única do chão da arena).
5. Resolução **512×512** (256 para props pequenos), sRGB ligado no albedo,
   Aniso Level `4–8` no chão (câmera rasante borra sem isso), compressão
   padrão do Unity. Normal map procedural: **não** — cartoon vive de cor e
   luz; normal map barato só suja.

### 5.2 Receitas por superfície

| Textura | Receita |
|---|---|
| Grama | base `#58B84C`, manchas elípticas `#3E9440`/`#6FC75E`, 2% de pontinhos `#FFD93D`/`#FFFFFF` (flor) só na vila |
| Caminho de terra | base `#D9A066`, pedrinhas ovais `#EAD9B0` com sombra `#B97F4A`, borda irregular para fundir na grama |
| Telha | fileiras de semicírculos sobrepostos, base do telhado, sombra embaixo de cada fileira, variação de tom por telha (±8%) |
| Tábua/porta | faixas verticais `#A06A3B`/`#96622F`, veio = 2–3 linhas onduladas `#7C4F28`, prego = ponto `#4A4A55` |
| Pedra/muro | blocos arredondados desencontrados `#9AA7B8`, junta `#75839A` grossa, musgo `#6FA85C` só na base |
| Reboco | quase liso `#FFF3D9`, manchas suaves `#F0D9AE`, nada de rachadura realista |
| Página (arena) | pergaminho `#F2E4BF`, vinheta de borda `#E3CFA0`, linhas de "texto" = tracinhos `#C9B083` irregulares, 1 ilustração simples (lua/estrela) num canto, mancha de tinta roxa perto do centro |
| Tecido/capa | cor base + faixa de borda na cor de acento; sem padrão fino |
| Céu (se um dia for textura) | gradiente vertical `#BFE9FF`→`#4FA8E8` + nuvens = grupos de círculos brancos com base achatada e sombra `#D6EEFF` |

---

## 6. Props do Blender — prioridades

Ordem = impacto visual por hora de trabalho. Reaproveitar `casa_vila.py` e
`espada_vilao.py` já existentes. Padrão para todos: **bevel 0.02–0.05 m**
em arestas visíveis, pivot na base (y=0 no chão), escala real em metros,
FBX com Apply Transform, um material por cor da paleta (sem textura no
Blender — a cor/textura é do Unity), nome `prop_nome_v1`.

### P0 — mudam a cara da cena (fazer primeiro)

| Prop | Por quê | Orçamento |
|---|---|---|
| Casa modular (parede+telhado+porta+janela em peças separadas) | 8 casas iguais viram vila variada trocando cor de telhado/porta e espelhando | ≤ 1.500 tris/casa |
| Árvore bola (tronco curto + 2–3 esferas de copa achatadas) | silhueta de conto; espalhar 10–15 muda tudo | ≤ 600 tris |
| Poço com telhadinho e balde | ponto focal da praça, já é referência da vila | ≤ 800 tris |
| Cerca de madeira (trecho reto + canto + portão) | delimita caminho sem muro cinza | ≤ 300 tris/trecho |
| Lampião/poste com vidro emissive | justifica Point Light, guia à noite/fase 2 | ≤ 400 tris |
| Pilar da arena com capitel dourado | enquadra o duelo, escala do Vilão | ≤ 600 tris |

### P1 — vida e leitura

Caixas e barris arredondados · placa de madeira com seta (objetivo) ·
flores/tufos de grama em cruz de planos (alpha) · pedras redondas ·
arbusto bola · pontezinha ou degraus de pedra · estandarte roxo do Vilão
(tecido, balanço por código se já houver) · livro gigante aberto como
portal/entrada da arena · cristais de tinta roxos (emissive).

### P2 — tempero (só depois do P0/P1 no lugar)

Chaminé com fumaça (partícula §7) · varal com roupas coloridas · carroça ·
bicicleta encostada · gato de pedra no telhado · cogumelos grandes
(atenção: cogumelo vermelho/branco é assinatura alheia — usar roxo/azul) ·
montanhas de fundo em cones arredondados azulados (fog faz o resto) ·
nuvens 3D achatadas flutuando devagar.

**Anti-props:** nada de cano verde, bloco com "?", moeda girando com estrela,
chapéu vermelho, cogumelo vermelho de bolinhas — referência é método, não
figurino.

---

## 7. Partículas (Shuriken, sem pacote)

Regras: sprite macio (círculo com gradiente radial, gerável por código como
as texturas), cor da paleta, **poucas e grandes** em vez de muitas e
pequenas, Cast Shadow off, e teto de ~300 partículas vivas por efeito.

| Efeito | Forma | Taxa / vida | Tamanho | Cor → fim |
|---|---|---|---|---|
| Poeira de passo/pouso | esfera achatada no chão | burst 8–12 / 0,5 s | 0,3→0,8 m | `#EAD9B0` 40% → transparente |
| Folhas/pétalas na vila | caixa fina ao redor da câmera | 6/s / 4 s | 0,08–0,15 m | `#6FC75E`/`#FF7BAC`, rotação lenta |
| Fagulha dourada (Fragmento) | ponto subindo em espiral | 20/s / 0,8 s | 0,05–0,12 m | `#F5C518` → `#FFF3C4`, additive |
| Tinta do Vilão (Q/R) | cone na direção do golpe | burst 40 / 0,6 s | 0,15→0,5 m | `#7B2CC9` → `#2B1B3D`, alpha |
| Impacto/parry | anel + faíscas | burst 16 / 0,35 s | 0,05–0,2 m | `#FFFFFF`+`#F5C518`, additive |
| Fumaça de chaminé | cone subindo | 4/s / 3 s | 0,4→1,6 m | `#FFFFFF` 35% → transparente |
| Páginas voando (arena) | caixa larga, órbita lenta | 10 total / loop | 0,4–0,7 m | `#FFF8E7`, alpha, rotação |
| Corrupção fase 2 | esfera ao redor da arena | 15/s / 2,5 s | 0,1–0,3 m | `#9D4DFF` subindo, additive |
| Cura/estus | cilindro subindo no personagem | 25/s / 1 s | 0,06–0,14 m | `#4CE05A` → `#D8FFD8`, additive |
| Confete de vitória | caixa acima da arena | burst 120 / 2,5 s | 0,08–0,16 m | paleta §2.1 inteira |

- Material de partícula: `Particles/Standard Unlit` — Additive para brilho
  (dourado, parry, cura), Alpha Blend para fumaça/poeira/tinta.
- Color over Lifetime sempre terminando em alpha 0; Size over Lifetime
  crescendo (fumaça/poeira) ou encolhendo (faísca). Sem isso, partícula
  "estoura" no fim da vida e denuncia o truque.
- Telégrafo de perigo **não** é partícula: é decalque/mesh achatado no chão
  `#FF3B30` a 45% com borda sólida — leitura instantânea.

---

## 8. Pós-processamento viável sem pacotes

O Built-in 2022.3 não traz bloom/tonemapping de fábrica (o Post Processing
Stack é pacote à parte). Sem instalar nada, o "pós" é feito na cena:

**Nível 0 — zero código, fazer já**
1. MSAA 4x + Aniso 4–8 (§3.6) — nitidez de aresta e chão.
2. Fog + céu + ambient bem casados (§3) — é o color grade do jogo.
3. **Glow falso:** sprite radial additive atrás de cristal/janela/Fragmento
   (escala 2–3× o objeto, alpha 25–40%). Substitui 90% do bloom percebido.
4. **Vinheta falsa:** imagem UI de tela cheia com gradiente radial
   transparente → `#2B1B3D` a 18% nas bordas, Raycast Target desligado.
   Foco no centro sem escurecer o jogo.
5. Flash de dano/cura: overlay UI de cor reservada a 12–20% por 0,15 s.
6. FOV kick curto (55→60→55) no R e na virada de fase — impacto sem shader.

**Nível 1 — um shader curto, se um dia quiserem (não é pacote)**
Um `OnRenderImage` com material próprio daria: saturação +8%, contraste
suave, vinheta de verdade e flash cromático no parry. Só vale depois do
Nível 0 conferido por screenshot; e exige cuidado com UI (aplicar na
câmera do mundo, não na de UI).

**Não fazer:** HDR ligado sem tonemapping (estoura branco), câmera com
efeitos do Standard Assets antigo (não vem no 2022.3), saturação global
acima de +15% (a paleta já nasce saturada; empurrar mais quebra §2.6).

---

## 9. Checklist aplicável — arena + vila

Aplicar nesta ordem; screenshot antes/depois de cada bloco, mesma câmera.

### Bloco A — Luz (30 min, maior impacto)
- [ ] Sol com valores §3.1; Shadow Strength ≤ 0,8
- [ ] Skybox Procedural §3.2 + Ambient Gradient §3.2 (não os dois brigando)
- [ ] Fog ligado, cor = horizonte, Linear com Start/End §3.3
- [ ] Fill frio sem sombra (§3.4); Point Lights ≤ 3, nenhuma com sombra
- [ ] Quality: MSAA 4x, Shadow Distance/Cascades §3.5, Pixel Lights 4
- [ ] Screenshot: sombra é azul/roxa (não preta)? céu e fog sem emenda?

### Bloco B — Cor e material
- [ ] Nenhum material com Metallic > 0 fora de espada/armadura/dourado
- [ ] Smoothness conferida contra a tabela §4 (nada "molhado" sem motivo)
- [ ] Cinzas puros substituídos por neutros tingidos (§1.3)
- [ ] Cores reservadas §2.5 só em gameplay
- [ ] Vila: telhados A/B alternados + 1 roxo; arena: pergaminho domina

### Bloco C — Textura e prop
- [ ] Texturas em 2–3 tons da paleta, formas grandes, contorno desenhado (§5)
- [ ] Aniso 4–8 no chão; tiling por escala de mundo conferido de perto/longe
- [ ] Props P0 no lugar com bevel e pivot na base (§6)
- [ ] AO falso na base de parede/telhado/poço (§4)
- [ ] Teste silhueta: screenshot 10% em P&B — Vilão, Herói, casa legíveis?

### Bloco D — Efeito e polimento
- [ ] Partículas §7 com fade-out de cor e tamanho; teto por efeito ok
- [ ] Glow falso em cristal/janela/Fragmento; vinheta UI a 18% (§8)
- [ ] Telégrafo `#FF3B30` legível sobre pergaminho **e** sobre fase 2
- [ ] Fase 2: céu/fog/ambient trocam juntos (§3, coluna fase 2)
- [ ] FPS conferido na cena mais cheia (vila com partículas) no PC alvo

### Critério de "pronto" visual
Um screenshot qualquer, sem HUD, parece capa de conto infantil 3D: céu azul
limpo, uma cor dominante por zona, Vilão roxo saltando do fundo, sombra
colorida, nenhuma aresta serrilhada chamando atenção, nenhum cinza morto.
Se um elemento chama mais atenção que o Vilão/Herói sem ser objetivo ou
perigo, ele está saturado/claro demais — baixar um degrau.

---

## Fontes consultadas

- Cor como emoção/identidade de zona em Odyssey (Imagineering aplicado):
  https://www.gamedeveloper.com/production/what-mario-learned-from-mickey-mouse---part-1-introduction-colour
- Paleta por reino e harmonia de cor em Odyssey:
  https://www.patreon.com/suppermariobroth/posts/supper-mario-46-59886335
- Skybox/ambient/fog no Built-in (Unity 2022.3):
  https://vrcreators.net/docs/unity3d/lighting-basics-and-skybox
- Manual Unity — skyboxes e ambient:
  https://docs.unity.cn/2019.3/Documentation/Manual/skyboxes-using.html
- Manual Unity — janela Lighting:
  https://docs.Unity3d.com/2019.3/Documentation/Manual/lighting-window.html
