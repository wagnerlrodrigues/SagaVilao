# Saga: Vilão — Roteiro de progressão (Capítulos 1–5)

> Documento de design. Não é código: serve para guiar a implementação capítulo a capítulo.
> Última revisão: 2026-12-28.

## Premissa e regras fixas [CONFIRMADO]

- O jogador é o **Vilão monstro** (cartoon, ~3,4 m) que se recusa a morrer no
  final escrito e decide **reescrever o final do livro**.
- O **Herói** é o antagonista recorrente: duelo soulslike 1v1, níveis 1–10,
  com aprendizado de hábitos, medo, postura/guard-break, estus e fases.
  Os capítulos são a campanha que leva ao confronto final; o modo duelo
  continua existindo como treino/revanche fora da campanha.
- O **Narrador** é a voz do livro: tenta manter a história no trilho,
  comenta cada desvio e vira antagonista velado até o Capítulo 5.
- **5 capítulos, 20–35 min cada** (campanha total ≈ 1h40–2h55).
- **Final único**: no Capítulo 5 o Herói é **poupado e convencido** em cena;
  não há ramificação de gameplay nem finais alternativos.
- Morte: volta ao início do encontro atual, **mantendo recompensas** já
  coletadas (Fragmentos, Páginas). Sem punição de moeda.
- Uma dificuldade bem balanceada + opções de acessibilidade.
- Recursos já existentes que os capítulos devem reutilizar, não reinventar:
  combo de 4 golpes, pesado carregável (Ruptura de Tinta), esquiva com
  stamina, lock-on (Tab/F), aura Q, buff E, especial R (consome **Tinta**,
  que enche ao acertar golpes), Rasgo Sombrio (dash ofensivo), parry (G),
  poção de tinta (V), **Fragmentos de Tinta** (moeda), loja de upgrades
  (Resistência/Energia/Essência), skins e conquistas.

### Curva de aprendizado (uma mecânica em destaque por capítulo)

| Cap. | Título | Mecânica em destaque | Função na curva |
|---|---|---|---|
| 1 | Vila do Começo Feliz | Combate básico: combo, pesado, esquiva, lock-on | Tutorial jogável |
| 2 | Floresta do Atalho | Rasgo Sombrio (dash) + atalhos que abrem | Mobilidade e exploração |
| 3 | Torneio dos Campeões | Parry (G) e quebra de postura | Duelos 1v1, leitura de telegraph |
| 4 | Biblioteca das Edições | Especial R (Tinta) + reescrever palavras do cenário | Habilidades e puzzles leves |
| 5 | Castelo do Último Capítulo | Nenhuma nova: tudo combinado | Exame final + duelo com o Herói Nv.10 |

> As mecânicas já existem no duelo; nos capítulos elas são **apresentadas**
> uma de cada vez (toast/tutorial curto no primeiro uso útil), mesmo que o
> jogador veterano já possa usá-las antes. Nada é travado artificialmente.

### Coletáveis padrão (todos os capítulos)

- **Fragmentos de Tinta** — moeda da loja/skins. Drop de inimigos e prêmio
  de fim de capítulo. Meta de campanha: ~600–800 no total, o bastante para
  2–3 upgrades ou 1 skin intermediária sem grind.
- **Páginas Perdidas** — 3 por capítulo (15 no total). Lore opcional: cada
  uma é um trecho de uma versão anterior da história em que o Vilão morria.
  Escondidas fora do caminho principal; nunca exigidas para avançar.
- **Tinteiro** — recarrega 1 carga da poção de tinta (V) ao encostar.
  Posicionado antes de minichefe/chefe e em becos de exploração.
  Não acumula: se a poção estiver cheia, continua no cenário.

### Estrutura padrão de capítulo (20–35 min)

1. **Abertura (1–2 min)** — fala do Narrador situando o que "deveria"
   acontecer; objetivo aparece no HUD.
2. **Trecho de exploração/combate leve (8–12 min)** — inimigos comuns,
   primeira Página Perdida, apresentação da mecânica do capítulo.
3. **Ponto médio (5–8 min)** — encontro mais duro ou puzzle; atalho/checkpoint.
4. **Minichefe ou chefe (3–6 min)** — telegraphs claros, 1–2 fases.
5. **Saída + gancho (1 min)** — recompensa, fala do Narrador reagindo ao
   desvio e plantando o próximo capítulo.

---

## Capítulo 1 — Vila do Começo Feliz [JÁ JOGÁVEL]

**Estado atual:** implementado (`Chapter1.cs`). Vila com casas, praça/poço,
3 guardas, aldeões que fogem do Vilão, portão norte que abre ao derrotar os
guardas; sair pelo portão conclui e dá **+40 Fragmentos**. O roteiro abaixo
descreve esse capítulo como ele é, com acréscimos marcados como [PROPOSTO].

- **Objetivo:** derrotar os 3 guardas e sair pelo portão norte.
  A história escrita dizia que o Vilão seria expulso humilhado; ele sai
  andando, por vontade própria.
- **Inimigos:** 3× Guarda da Vila (HP 55, dano 9, velocidade 3,1, aggro 13 —
  valores atuais). Aldeões não lutam: fogem, reforçando que o monstro é o
  jogador. [PROPOSTO] Um 4º guarda junto ao portão, com escudo (bloqueia o
  primeiro golpe de cada combo), só se o capítulo ficar curto demais no
  playtest — não é necessário para a versão atual.
- **Coletáveis:** +40 Fragmentos ao concluir (atual). [PROPOSTO] 3 Páginas
  Perdidas: atrás do poço, dentro de um quintal cercado e no telhado baixo
  da casa mais ao sul; 1 Tinteiro perto do portão.
- **Mecânica nova:** combate básico — combo (LMB), pesado (RMB), esquiva,
  lock-on. Toasts curtos nos primeiros segundos, sem travar o jogador.
- **Chefe/minichefe:** nenhum formal. O clímax é o terceiro guarda, perto do
  portão, com os aldeões fugindo ao fundo. Capítulo de tutorial não precisa
  de chefe; o Herói ainda não apareceu.
- **Recompensa:** +40 Fragmentos; desbloqueia o Capítulo 2 no menu.
- **Gancho narrativo (Narrador):**
  - Abertura: *"Era uma vez uma vila feliz, onde o Vilão seria expulso antes
    do almoço…"*
  - Ao cair o último guarda (já no jogo): *"Isso não estava escrito!"*
  - Saída: *"O Vilão saiu pelo portão norte. O Herói, claro, foi avisado.
    Heróis sempre são avisados."*

## Capítulo 2 — Floresta do Atalho

A estrada oficial (escrita) é longa e cheia de armadilhas do Narrador.
O Vilão corta pela floresta — um atalho que não existe no livro, e por isso
a floresta "improvisa": árvores com olhos, lobos de margem e um guardião
que o Narrador inventa às pressas.

- **Objetivo:** atravessar a floresta e sair pela clareira norte, abrindo o
  atalho (que vira caminho de volta permanente dentro do capítulo).
- **Inimigos:**
  - **Lobo de Margem** — rápido, fraco, ataca em dupla; morde e recua.
    Ensina a não perseguir um inimigo só.
  - **Caçador de Rodapé** — fica longe, atira flechas de tinta com telegraph
    sonoro; foge se o Vilão chegar perto. Ensina a fechar distância com o
    dash (Rasgo Sombrio).
  - **Árvore Sentinela** — imóvel, muita vida, golpe de galho em arco lento
    e pesado. Ensina a bater e sair; guarda caminhos laterais.
- **Coletáveis:** 3 Páginas Perdidas (toca oca, margem do riacho, atrás da
  Árvore Sentinela opcional); Fragmentos dos inimigos (~60–80 no capítulo);
  2 Tinteiros (meio do capítulo e antes do minichefe).
- **Mecânica nova:** **Rasgo Sombrio (dash ofensivo)** como ferramenta de
  travessia e de fechar distância; e o conceito de **atalho**: uma cerca de
  galhos que só abre pelo lado de lá, encurtando o retorno após a morte.
- **Minichefe:** **Guardião do Atalho** — um lenhador gigante de papelão e
  tinta, criado pelo Narrador no improviso ("E então surgiu um guardião!
  Ele sempre esteve ali!"). Machado em arcos lentos, fase 2 abaixo de 50%
  de vida: chama 2 Lobos de Margem (uma única vez) e acelera.
- **Recompensa:** +60 Fragmentos ao sair; desbloqueia o Capítulo 3;
  conquista sugerida: "Fora do Roteiro" (concluir sem usar a estrada).
- **Gancho narrativo (Narrador):**
  - Abertura: *"O Vilão seguiria pela estrada principal, como todos os
    vilões respeitáveis…"* (o jogador vê a estrada bloqueada por uma placa
    "ESTRADA PRINCIPAL — EM REVISÃO" e a trilha da floresta ao lado)
  - Meio: *"A floresta era densa e cheia de perigos. Perigos que eu estou
    inventando agora, mas perigos mesmo assim."*
  - Saída: *"Ele chegou à cidade antes do Herói. Antes! O torneio nem tinha
    começado. …O torneio. É isso. O torneio vai resolver."*

> **Especificação implementável deste capítulo:** ver seção própria no fim
> deste documento.

## Capítulo 3 — Torneio dos Campeões

O Narrador inscreve o Vilão num torneio "para ser derrotado com honra,
diante de testemunhas". A plateia de papel torce contra — até começar a
torcer a favor, o que irrita o Narrador mais que qualquer derrota.

- **Objetivo:** vencer 3 duelos classificatórios e a final do torneio.
  Entre lutas, corredor de bastidores explorável (Páginas, Tinteiro, loja).
- **Inimigos (duelistas, um por vez, arena fechada):**
  - **Escudeiro de Bronze** — bloqueia quase tudo; só abre após parry ou
    quebra de postura. É o tutorial de parry disfarçado de luta.
  - **Duelista Veloz** — dash e golpes rápidos, pouca vida; pune ganância
    (combo longo) com contra-ataque.
  - **Brutamontes da Feira** — lento, dano alto, golpe de área ao cair de
    joelhos (telegraph longo). Ensina paciência.
- **Coletáveis:** 3 Páginas Perdidas nos bastidores (arquibancada, vestiário,
  atrás do troféu); Fragmentos por vitória (~25 por duelo); Tinteiro
  recarrega entre lutas (bastidores), nunca dentro da arena.
- **Mecânica nova:** **parry (G)** e **postura**: barra de postura dos
  duelistas visível; quebrá-la abre janela de dano crítico. Reaproveita o
  sistema de postura já existente no Herói.
- **Chefe:** **Campeão Invicto** — mistura os três estilos (escudo, dash,
  golpe de área) em 2 fases; na fase 2 a plateia passa a gritar pelo Vilão
  e o Campeão fica mais agressivo (vergonha). O Herói assiste da tribuna e
  **não** intervém: está estudando o Vilão (justifica o aprendizado de
  hábitos do duelo).
- **Recompensa:** +80 Fragmentos + troféu (item de lore no menu); desbloqueia
  o Capítulo 4; conquista sugerida: "Queridinho da Plateia".
- **Gancho narrativo (Narrador):**
  - Abertura: *"E o Vilão seria derrotado no torneio, como manda a tradição
    desde a primeira edição."*
  - Após o 2º duelo: *"A plateia estava… aplaudindo? Isso é um erro de
    impressão. Continuem vaiando, por favor."*
  - Saída: *"Campeão. O Vilão. Campeão. Preciso consultar as edições
    anteriores. Deve haver um precedente. Deve haver uma regra."*

## Capítulo 4 — Biblioteca das Edições

Todas as versões anteriores do livro estão aqui — e em todas o Vilão morre.
O Narrador procura uma regra que o obrigue a perder; o Vilão procura a
página onde o final é decidido. As "edições" vazam para o cenário:
inimigos são versões antigas de si mesmos.

- **Objetivo:** atravessar 3 alas da biblioteca e alcançar a Sala do Índice,
  onde fica a chave do castelo (a "Chave do Último Capítulo").
- **Inimigos:**
  - **Guarda da 1ª Edição** — o guarda do Cap. 1, mas desenhado "errado"
    (proporções antigas), mais lento e mais forte. Nostalgia com dano.
  - **Lobo Revisado** — lobo do Cap. 2 que agora desvia do primeiro golpe.
  - **Revisor** — inimigo de suporte: fica atrás e "corrige" os aliados
    (cura pequena / remove lentidão da aura Q). Prioridade de alvo.
  - **Página Viva** — enxame fraco que gruda e reduz stamina; morre fácil
    com a aura Q. Ensina controle de grupo.
- **Coletáveis:** 3 Páginas Perdidas (são literalmente páginas arrancadas
  das edições antigas — aqui o lore fecha: em cada uma, um final em que o
  Vilão morria de um jeito diferente); Fragmentos (~80–100); 2 Tinteiros.
- **Mecânica nova:** **reescrever palavras do cenário** usando Tinta (o
  mesmo recurso do especial R): placas/páginas gigantes com uma palavra
  destacada — ex.: "PONTE **QUEBRADA**" → gastar Tinta para virar
  "PONTE **INTEIRA**"; "PORTA **TRANCADA**" → "**ABERTA**". Um puzzle por
  ala, sempre com a solução visível e sem custo punitivo (Tinta enche
  batendo nos inimigos da sala). É o tema do jogo virando mecânica.
- **Chefe:** **Editora-Chefe** — apaga temporariamente uma habilidade do
  jogador por vez (ícone riscado no HUD: "cortado na edição"), invoca
  Páginas Vivas e atira carimbos de "REJEITADO" (área marcada no chão).
  Fase 2: apaga duas habilidades, mas fica vulnerável após cada "corte".
  Derrotá-la não a mata: ela concede, carimbando "APROVADO COM RESSALVAS".
- **Recompensa:** +100 Fragmentos + Chave do Último Capítulo; desbloqueia o
  Capítulo 5; conquista sugerida: "Aprovado com Ressalvas".
- **Gancho narrativo (Narrador):**
  - Abertura: *"Na biblioteca, o Vilão encontraria a prova de que vilões
    sempre perdem. Estava em todas as edições."*
  - Meio (ao ler uma Página Perdida): *"Essa edição foi recolhida. Não
    leia. …Você está lendo em voz alta, não está?"*
  - Saída: *"Ele pegou a chave. A chave do castelo. Do último capítulo.
    Muito bem. Se é o último capítulo que ele quer, é o último capítulo
    que ele terá. E o Herói já está lá dentro."*

## Capítulo 5 — Castelo do Último Capítulo

O castelo onde o final acontece. O Narrador para de fingir neutralidade:
reescreve o cenário em tempo real contra o jogador (corredores mudam,
inimigos "sempre estiveram ali"). No salão final, o Herói espera — Nv.10,
com tudo que aprendeu dos hábitos do jogador.

- **Objetivo:** atravessar o castelo, chegar ao Salão do Final e enfrentar
  o Herói. Não matar: **vencer e poupar** (ver chefe).
- **Inimigos:** elite de todos os capítulos combinados (Guarda de Elite com
  escudo, Caçador de Rodapé em sacadas, Revisor atrás de Brutamontes,
  Páginas Vivas em enxame). Nenhum inimigo novo: o capítulo testa o que já
  foi ensinado, em combinações.
- **Coletáveis:** últimas 3 Páginas Perdidas (a 15ª é a página do final
  original, com a morte do Vilão descrita — coletar todas desbloqueia a
  conquista "Li o Livro Inteiro"); Fragmentos (~100); Tinteiro antes do
  salão final e um escondido no caminho opcional.
- **Mecânica nova:** nenhuma. Novidade é o **Narrador como hazard**: em 2–3
  trechos ele anuncia uma mudança e ela acontece (ponte some, grade cai
  separando o jogador de um Tinteiro, inimigos surgem com a frase "e então
  surgiram guardas!"). Sempre telegrafado pela fala, nunca injusto.
- **Chefe final:** **O Herói (Nv.10)** — o duelo soulslike completo já
  implementado (hábitos, medo, fases, estus, golpe assinatura "O Final
  Feliz"), em arena de salão de castelo. Ao zerar a vida dele, **não há
  golpe final**: entra a cena única aprovada — o Vilão poupa o Herói e o
  convence de que os dois foram escritos um contra o outro; o Herói abaixa
  a espada. O Narrador tenta narrar a morte do Vilão por cima da cena e a
  voz falha: a página seguinte está em branco.
- **Recompensa:** +150 Fragmentos, conquista de conclusão da campanha e
  desbloqueio do **duelo livre Nv.10 permanente** no menu (revanche sem
  precisar rejogar o capítulo). Créditos sobre páginas em branco sendo
  escritas pelos dois.
- **Gancho narrativo (Narrador):**
  - Abertura: *"Último capítulo. O Vilão entraria no castelo e não sairia.
    Está escrito. Está escrito desde sempre."*
  - Antes do salão: *"Herói, você sabe o que fazer. Você sempre soube.
    Não escute ele. Vilões mentem. Está no capítulo dois."*
  - Final (voz falhando): *"E então o Vilão… o Vilão… eu não… essa parte
    não está… — A página seguinte está em branco. Quem escreve agora?"*

### Resumo de recompensas da campanha

| Cap. | Fragmentos (fim + drops aprox.) | Páginas | Desbloqueia |
|---|---|---|---|
| 1 | 40 + drops | 3 | Cap. 2 |
| 2 | 60 + ~70 | 3 | Cap. 3, conquista "Fora do Roteiro" |
| 3 | 80 + ~75 | 3 | Cap. 4, troféu, conquista "Queridinho da Plateia" |
| 4 | 100 + ~90 | 3 | Cap. 5, Chave do Último Capítulo |
| 5 | 150 + ~100 | 3 | Duelo livre Nv.10, créditos |

Total aproximado: **~765 Fragmentos** numa campanha completa sem farm —
suficiente para upgrades significativos ou uma skin de 250, sem obrigar
grind no duelo. Ajustar após playtest de tempo real por capítulo.

---

# Especificação implementável — Capítulo 2: Floresta do Atalho

> Objetivo desta seção: um programador consegue implementar o capítulo sem
> tomar decisões de design. Segue o padrão do Capítulo 1 (`Chapter1.cs`):
> construção procedural por primitivas em runtime, inimigos como subclasses
> de `Enemy`, objetivo via toasts (`SagaFeedback.Toast`) e recompensa via
> `SagaProgress.AddFragments`. **Não** exige assets externos.

## 1. Integração com o que já existe

- Novo arquivo sugerido: `Assets/Scripts/Chapter2.cs`, espelhando a estrutura
  de `Chapter1.cs` (classe estática `Chapter2.BuildForest()`, classes de
  inimigo e de objetivo no mesmo arquivo).
- `SagaMode.Current == 2` passa a significar Capítulo 2 (hoje `IsChapter`
  só reconhece `1`; generalizar para `Current >= 1` e despachar a construção
  por capítulo no bootstrap — decisão de implementação, manter o duelo como
  modo `0`).
- Menu: entrada "Capítulo 2 — Floresta do Atalho", liberada após concluir o
  Cap. 1 (persistir flag em `SagaProgress`/PlayerPrefs, mesmo padrão dos
  Fragmentos). Para testes, liberar também se o Cap. 1 já foi concluído
  antes desta flag existir (ex.: Fragmentos ≥ 40 não é prova — preferir
  simplesmente deixar o capítulo acessível no menu durante o desenvolvimento
  e travar só na versão de campanha).
- Morte: respawn no checkpoint ativo (ver §5), mantendo Fragmentos/Páginas
  coletados e inimigos já derrotados **na zona atual** derrotados; zonas
  anteriores não renascem. (Regra confirmada: manter recompensas.)
- HUD/objetivo: mesmo sistema de toast do Cap. 1. Sem UI nova.

## 2. Mapa

Planta retangular orientada no eixo **+Z = norte** (mesma convenção do
Cap. 1, portão em z ≈ +30). Área jogável aproximada: **x ∈ [-22, 22],
z ∈ [-6, 78]**, cercada por árvores densas (colisores) nas bordas.
Chão: plano com textura procedural de grama/página esverdeada
(`SagaTextures`), trilha de terra desenhada do sul ao norte com desvios.

```
                 N (+Z)
   ┌──────────────────────────────┐  z=78
   │  E. CLAREIRA DE SAÍDA        │  saída norte (trigger), +60 Frag
   │  [Portão de Galhos]          │  z≈68
   │  D. ARENA DO GUARDIÃO        │  minichefe, círculo r≈11, z 46–68
   │     Tinteiro (antes)         │
   ├──── cerca de galhos ─────────┤  z≈44  ← ATALHO (abre pelo lado D)
   │  C. MATA FECHADA             │  2 Caçadores + 1 Árvore Sentinela
   │     riacho raso (decorativo) │  z 28–44, Página 2 na margem leste
   │  B. ENCRUZILHADA             │  placa estrada/atalho; 2 Lobos
   │     estrada bloqueada (oeste)│  z 14–28, Página 1 na toca (leste)
   │  A. ENTRADA DA FLORESTA      │  spawn (0,0,0); tutorial dash
   │     2 Lobos (introdução)     │  z -6–14
   └──────────────────────────────┘
                 S (spawn)
```

### Zonas e conteúdo

| Zona | z aprox. | Conteúdo | Função |
|---|---|---|---|
| A. Entrada | -6 a 14 | Spawn em (0, 0, 0); 2 Lobos de Margem separados (um em (-6, 8), outro em (7, 12)); placa de madeira "FLORESTA DO ATALHO" | Introduzir o Lobo e o dash (toast) |
| B. Encruzilhada | 14 a 28 | Placa dupla: "ESTRADA PRINCIPAL →" (oeste, bloqueada por barricada de tábuas com placa "EM REVISÃO") e "ATALHO ↑"; 2 Lobos juntos em (0, 22); toca oca em (16, 20) com **Página Perdida 1** | Piada narrativa + primeiro combate em dupla |
| C. Mata Fechada | 28 a 44 | Riacho raso atravessando em z≈34 (sem dano, sem lentidão — só visual/som); 2 Caçadores de Rodapé em plataformas baixas (-12, 38) e (12, 40); 1 Árvore Sentinela em (0, 40) guardando a passagem; **Página Perdida 2** na margem leste do riacho (18, 33); **Tinteiro 1** em (-16, 30) | Ensinar a fechar distância; alvo prioritário |
| Atalho | z≈44, x≈14 | Cerca de galhos ligando C→D pelo lado leste; **só abre pelo lado D** (interagir encostando nela vindo do norte); depois de aberta, passagem permanente nos dois sentidos | Encurta retorno pós-morte |
| D. Arena do Guardião | 46 a 68 | Círculo de árvores r≈11 centrado em (0, 57); **Tinteiro 2** em (0, 47) antes de entrar; entrada sul fecha com galhos ao iniciar o minichefe (reabre ao vencer ou ao morrer); **Página Perdida 3** atrás de Árvore Sentinela opcional em (-18, 52), fora da arena, acessível antes da luta | Minichefe |
| E. Clareira de Saída | 68 a 78 | Portão de Galhos em z≈70 (abre ao derrotar o Guardião); trigger de saída em (0, 74), raio 3 | Conclusão do capítulo |

### Construção visual (procedural, sem assets novos)

- Árvores: cilindro (tronco marrom) + 2–3 esferas achatadas (copa verde em
  2 tons alternados), escala variada 0,8–1,4. Bordas: fileira densa com
  colisor; interior: árvores esparsas com colisor, nunca bloqueando a
  trilha principal (largura livre ≥ 4 unidades).
- Props reaproveitando o vocabulário do Cap. 1/duelo: placas de madeira
  (caixa fina + poste), barricada de tábuas, pedras (esferas achatadas
  cinzentas), cogumelos (cilindro + esfera vermelha) como enfeite,
  vagalumes/páginas flutuantes do sistema de ambiente existente.
- Iluminação/clima: céu de fim de tarde esverdeado, névoa leve (mais densa
  que a vila), sem mudança de fase climática no capítulo.
- Todos os props sólidos com colisor simples (Box/Capsule); chão plano
  único. Nada de terreno com altura: o jogo é isométrico e o Cap. 1 é plano.

## 3. Inimigos (valores iniciais — ajustar em playtest)

Referência: Guarda do Cap. 1 = HP 55, dano 9, velocidade 3,1. Vilão = 100 HP.

| Inimigo | HP | Dano | Veloc. | Aggro | Comportamento |
|---|---|---|---|---|---|
| Lobo de Margem | 35 | 7 | 4,2 | 12 | Circula o jogador a ~3 un. por 0,6–1,2 s, avança e morde (alcance 1,6, telegraph 0,35 s), recua 2 un. após morder. Em dupla, alternam o avanço (nunca os dois no mesmo frame: cooldown compartilhado de 0,8 s entre mordidas do grupo) |
| Caçador de Rodapé | 40 | 8 (flecha) | 3,4 | 18 | Mantém distância 9–12 un.; atira a cada 2,4 s com telegraph sonoro + mira visível 0,6 s; flecha é projétil reto de tinta (velocidade 14 un/s, destruída ao acertar chão/parede/jogador); se o jogador chegar a < 4 un., foge até recuperar distância. Sem ataque corpo a corpo |
| Árvore Sentinela | 90 | 12 | 0 (imóvel) | 7 | Golpe de galho em arco de 120° à frente (alcance 3,2, telegraph 0,8 s com o galho levantando, cooldown 2,2 s). Imune a knockback. Não persegue: é um obstáculo vivo |
| **Guardião do Atalho** (minichefe) | 190 | 14 | 2,7 | arena | Ver §4 |

- Todos subclasses de `Enemy` (como `Guard`), sem respawn dentro do capítulo
  (`RespawnTime` desativado/ignorado no modo capítulo).
- Drops: Lobo 6 Fragmentos, Caçador 8, Árvore Sentinela 12, Guardião 30
  (além dos 60 da saída). Total de drops ≈ 6×4 + 8×2 + 12×2 + 30 = **94**;
  somado à saída, ~154 no capítulo — acima da meta da tabela de recompensas
  se o jogador matar tudo; se ficar generoso demais no playtest, cortar
  primeiro o drop do Guardião para 15.
- Páginas Perdidas: pickup por proximidade (raio 1,8), toast com o título da
  página, contador persistente por capítulo (ex.: "Página Perdida 2/3").

## 4. Minichefe — Guardião do Atalho

- **Visual:** lenhador gigante (~3 m, um pouco menor que o Vilão) de papelão
  e tinta: corpo de caixa arredondada xadrez vermelho, barba de páginas,
  machado grande modelado por primitivas (cabo cilindro + lâmina caixa
  achatada). Nome e barra de vida no padrão do Herói (barra inferior).
- **Gatilho:** jogador cruza z=50 dentro da arena → galhos fecham a entrada
  sul, toast do Narrador: *"E então surgiu um guardião! Ele sempre esteve
  ali! Desde sempre! Não questionem!"*, barra de vida aparece.
- **Movimentos (fase 1, HP > 50%):**
  1. **Machadada em arco** — alcance 3,4, arco 140°, telegraph 0,7 s
     (machado sobe), dano 14, cooldown 1,8 s.
  2. **Machadada vertical** — se o jogador estiver a > 5 un. por mais de
     3 s: avança 4 un. e bate no chão, onda de área raio 2,6, dano 12,
     telegraph 0,9 s (sombra/marcador no chão). Pune ficar longe curando.
  3. Anda em direção ao jogador a 2,7 un/s entre ataques; vira devagar
     (120°/s) — ficar atrás dele é a estratégia ensinada.
- **Fase 2 (HP ≤ 50%, uma vez):** ruge (toast: *"O guardião chamou os lobos
  da floresta!"*), invoca **2 Lobos de Margem** nas bordas da arena,
  velocidade sobe para 3,1 e cooldown da machadada cai para 1,4 s.
  Os lobos não renascem se mortos.
- **Derrota do jogador:** respawn no checkpoint da zona D (entrada da
  arena, (0, 47), junto ao Tinteiro 2), Guardião com vida cheia, lobos da
  fase 2 removidos, galhos da entrada reabertos. Fragmentos/Páginas mantidos.
- **Vitória:** animação simples de cair/desmanchar em páginas, +30
  Fragmentos, galhos da entrada e **Portão de Galhos (z≈70) abrem**,
  toast do Narrador da saída (ver roteiro do Cap. 2), objetivo atualiza
  para "Saia pela clareira norte".

## 5. Objetivo, checkpoints e fluxo de estados

Estados do capítulo (máquina simples, um `enum` ou flags no objetivo):

1. `Entrar` — spawn, toast de abertura do Narrador + objetivo
   "Atravesse a Floresta do Atalho". Toast de tutorial do dash ao ver o
   primeiro Lobo: "Rasgo Sombrio (C): avance cortando — feche a distância!"
   (mostrar a tecla conforme o dispositivo, padrão do HUD existente).
2. `Atravessar` — livre exploração; ao cruzar z=28 (zona C), checkpoint
   atualiza para (0, 29) e toast do Narrador do meio do capítulo.
3. `Guardiao` — gatilho da arena (§4). Checkpoint = (0, 47) ao cruzar z=46.
4. `Sair` — Guardião derrotado, portão aberto; trigger em (0, 74) conclui:
   +60 Fragmentos, flag de conclusão do Cap. 2, desbloqueia Cap. 3,
   toast final e retorno ao menu (mesmo fluxo de conclusão do Cap. 1).

- **Checkpoints:** entrada (0, 0), zona C (0, 29), arena (0, 47). Só avançam,
  nunca retrocedem. Morte = respawn no checkpoint ativo com vida e poção
  recarregadas; inimigos da zona do checkpoint já derrotados continuam
  derrotados (exceto o Guardião, que reseta se a morte foi na arena).
- **Atalho:** cerca em (14, 44) — interagir pelo lado norte (zona D) a abre
  permanentemente (some com animação de galhos caindo + toast discreto
  "Atalho aberto!"). Pelo lado sul, apenas bloqueia, com placa
  "só abre pelo outro lado — como todos os atalhos".
- **Sem soft-lock:** nenhum objetivo exige Página Perdida, matar inimigos
  opcionais (Árvore da Página 3) ou usar o atalho. Se o jogador fugir dos
  Lobos/Caçadores sem matar, o capítulo continua jogável; só o Guardião é
  obrigatório (é ele quem abre o portão).

## 6. Falas (toasts) — texto final

| Momento | Fala |
|---|---|
| Abertura | Narrador: *"O Vilão seguiria pela estrada principal, como todos os vilões respeitáveis…"* |
| Encruzilhada (z≈16) | Narrador: *"A estrada está em revisão! A floresta não! A floresta é… atalho. Ninguém usa atalho em história séria."* |
| Zona C (z≈28) | Narrador: *"A floresta era densa e cheia de perigos. Perigos que eu estou inventando agora, mas perigos mesmo assim."* |
| Arena | Narrador: *"E então surgiu um guardião! Ele sempre esteve ali! Desde sempre! Não questionem!"* |
| Fase 2 do Guardião | Narrador: *"O guardião chamou os lobos da floresta! Ele pode fazer isso! Está no… regulamento!"* |
| Guardião derrotado | Narrador: *"Ele chegou à cidade antes do Herói. Antes! O torneio nem tinha começado. …O torneio. É isso. O torneio vai resolver."* |
| Saída | Capítulo 2 concluído! +60 Fragmentos. |

## 7. Critérios de aceite (teste manual no Unity)

- [ ] Capítulo inicia pelo menu, spawn correto, objetivo e fala de abertura.
- [ ] Lobos atacam em dupla sem sincronizar mordidas; Caçadores mantêm
      distância e fogem de perto; Árvore Sentinela não se move nem sofre
      knockback.
- [ ] Atalho só abre pelo lado norte e permanece aberto após morte.
- [ ] Arena fecha ao entrar, reabre ao vencer/morrer; fase 2 invoca lobos
      uma única vez.
- [ ] Morrer em cada zona respawna no checkpoint certo, mantendo
      Fragmentos e Páginas, sem duplicar drops de inimigos já mortos.
- [ ] Portão norte só abre após o Guardião; trigger de saída dá +60
      Fragmentos uma única vez e desbloqueia o Capítulo 3.
- [ ] 3 Páginas Perdidas coletáveis, contador correto, nenhuma exigida.
- [ ] Tempo de uma run completa (sem coletar tudo): 20–35 min; run rápida
      ignorando opcionais: ≥ 12 min (se ficar abaixo, aumentar HP do
      Guardião ou adicionar 1 Lobo na zona C — não alongar o mapa).
- [ ] Performance: árvores/props procedurais sem queda perceptível de FPS
      em relação ao Cap. 1 (reaproveitar materiais, evitar luzes novas).

## 8. Fora de escopo desta implementação

- Estrada principal jogável (é só piada visual), NPCs com diálogo,
  minimapa, novos sistemas de HUD, assets externos, mudanças no duelo/Herói.
- Balanceamento fino dos Capítulos 3–5 (este documento só dá o roteiro;
  cada um ganha especificação própria quando for a vez dele).
