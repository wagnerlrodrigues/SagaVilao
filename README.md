# Saga: Vilão — Duelo Vilão vs Herói (Marco 0+)

Jogo isométrico cartoon em que o Vilão decide reescrever o final da história.
Este pacote é o **Marco 0** do GDD v1.1, agora como **duelo 1v1**:
só o Vilão contra **um Herói** com skills próprias, numa arena texturizada.

## Como abrir e testar

1. Abra o **Unity Hub** → **Add** → selecione a pasta `SagaVilao`.
   - Versão alvo: **Unity 2022.3 LTS ou superior**. Se o Hub pedir para
     atualizar o projeto para a sua versão, aceite.
2. Abra a cena **`Assets/Scenes/Main.unity`**.
3. Aperte **Play**. A arena, o Vilão, os inimigos, a câmera e o HUD são
   montados automaticamente pelo `SagaBootstrap` — não precisa montar nada
   na mão.
4. Se o Console mostrar erro de Input, confira
   **Project Settings → Player → Active Input Handling = Both**
   (o código usa o Input clássico; decisão do Marco 0 no GDD).
5. Antes de gerar build, adicione o shader **Sprites/Default** em
   **Project Settings → Graphics → Always Included Shaders**
   (os efeitos procedurais usam esse shader).

## Controles

| Entrada | Ação |
|---|---|
| WASD | Mover (relativo à câmera) |
| Mouse | Mirar (o Vilão gira para o mouse) |
| Botão esquerdo | Combo de 4 golpes (cliques rápidos encadeiam) |
| Botão direito | Ataque pesado direto |
| Espaço ou Shift | Esquiva/rolamento com invencibilidade (custa stamina) |
| Q | Aura: dano periódico + lentidão por 5 s (cooldown 12 s) |
| E | Buff: 2x de dano por 10 s (cooldown 20 s) |
| R | Especial: consome 100 de Tinta, canaliza e os ataques viram à distância por 12 s |

A **Tinta** enche acertando golpes (2 por inimigo atingido, 4 no golpe 4 e
no pesado, +6 ao derrotar, +5 ao sofrer dano). Morrer retorna ao início do
encontro com vida cheia e metade da tinta.

## Checklist do primeiro teste (Marco 0)

- [ ] Console sem erros vermelhos ao apertar Play
- [ ] WASD move relativo à câmera; Vilão gira para o mouse
- [ ] LMB encadeia os 4 golpes; clique espaçado reinicia o combo
- [ ] RMB dispara o pesado direto
- [ ] Acerto só dentro do cone e da distância do golpe
- [ ] Q: aura com dano + lentidão por 5 s; cooldown no HUD
- [ ] E: dano dobra por 10 s; multiplicador no HUD
- [ ] R com tinta cheia: canal com arena mudando de cor, meditação e
      estandarte; ataques à distância; tudo restaura ao encerrar
- [ ] R sem tinta: não ativa (disco cinza de feedback)
- [ ] Herói bloqueia (escudo visível), rola/desvia, pula com ataque em
      área, dá investida e se cura estilo soulslike: 3 cargas de poção,
      gole de 1,9 s que pode ser interrompido com golpe pesado
- [ ] Barra de postura do Herói enche ao bloquear; cheia quebra a guarda
- [ ] Abaixo de 50% de vida o Herói fica furioso (fase 2, mais rápido)
- [ ] Esquiva do Vilão atravessa golpes sem dano e gasta stamina
- [ ] Pesado (RMB/golpe 4) no escudo quebra a guarda e atordoa o Herói
- [ ] Derrotar o Herói mostra a vitória; Enter reinicia o duelo
- [ ] Câmera isométrica segue sem tremer; HUD mostra vida, tinta,
      cooldowns e próximo golpe x/4

Anote qualquer erro do Console (print ou texto) e o que sentiu do combate:
é isso que calibra a próxima versão.

## Estrutura

- `Assets/Scripts/VillainController.cs` — movimento, mira, vida, checkpoint
- `Assets/Scripts/VillainCombat.cs` — combo, pesado, Tinta (números do GDD
  no Inspector, lista `Combo`)
- `Assets/Scripts/CombatShapes.cs` — áreas geométricas (cone, círculo,
  retângulo, círculo distante)
- `Assets/Scripts/AuraSkill.cs` / `BuffSkill.cs` / `UltimateSkill.cs` — Q/E/R
- `Assets/Scripts/Hero.cs` — o Herói do duelo: bloquear/parry, rolar,
  pular com impacto, investida, poção
- `Assets/Scripts/Enemy.cs` — base comum de oponente (vida, barra, slow)
- `Assets/Scripts/SagaTextures.cs` — texturas cartoon procedurais
  (fontes CC0 pesquisadas em `TEXTURES.md`)
- `Assets/Scripts/SimpleVFX.cs` — discos, cones de golpe, números de dano
- `Assets/Scripts/IsoCameraFollow.cs` — câmera isométrica
- `Assets/Scripts/TestHUD.cs` — HUD de teste
- `Assets/Scripts/SagaBootstrap.cs` — monta a cena de teste no Play
- `Assets/Scenes/Main.unity` — cena inicial (só o bootstrap)

## Notas honestas

- Os scripts foram **recriados a partir da documentação** do protótipo
  (comportamento, nomes e controles) já incorporando as decisões aprovadas
  do GDD v1.1 (Tinta, checkpoint por encontro, balanceamento inicial
  proposto). Não é cópia linha a linha dos arquivos originais.
- O projeto **ainda não foi executado no Unity** — este é justamente o
  teste do Marco 0. Se algo quebrar, o erro do Console é o ponto de partida.
- Números de dano/alcance/cooldown são os valores **propostos** do GDD,
  para calibrar no playtest, todos editáveis no Inspector.
