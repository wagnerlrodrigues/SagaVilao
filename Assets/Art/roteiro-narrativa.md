# Roteiro de narrativa — Saga: Vilão (2026-12-28)

Conceito central (Wagner): **o Vilão é o chefão dos heróis**. Cada
herói derrotado volta mais esperto, com habilidade nova anunciada em
cena. O jogador nunca fica sem saber o que fazer: objetivo sempre no
HUD + diamante dourado no mundo apontando o destino.

## Sistema (SagaStory.cs + SagaScript.cs)
- Caixa de diálogo página de pergaminho: nome colorido, brasão,
  texto máquina de escrever com voz procedural por personagem.
- Avançar Enter/clique/A; pular Esc/Start/B. Jogo congela no diálogo.
- Sequências "uma vez" persistem (PlayerPrefs saga_story_*).
- Objetivo: SagaStory.SetObjective(texto, alvo) — HUD topo direito
  com distância + marcador 3D pulsante no destino.

## Vozes procedurais (SagaAudio, estilo Animal Crossing/Banjo)
Sílabas sintetizadas com formantes de vogal, sem arquivos — voz
estilizada, não dublagem real. Narrador grave pomposo (95Hz), Vilão
grave rouco (72Hz), Herói jovem agudo (185Hz), Guarda (130Hz),
Aldeão assustado (220Hz), Editora firme (165Hz), Guardião cavernoso
(82Hz), Campeão teatral (150Hz). Efeitos: grunhido do Vilão/Herói ao
apanhar e golpear, risada do Vilão ao vencer, grito de aldeão
fugindo, queda de guarda, provocação do Herói.

## Arco dramático
Herói começa crente no roteiro, a cada retorno questiona mais o
Narrador ("por que eu sempre volto? quem me escreve de volta?"),
até o Nv.10: "sem Narrador, sem roteiro, só nós" — ligando ao final
existente (poupado/convencido, escolha Reescrever/Apagar/Libertar).

## Habilidades do Herói por nível (anunciadas no retorno)
Nv.2 Esquiva Perfeita (novo) · Nv.3 Contra-Ataque pós-bloqueio ·
Nv.4 Combo Duplo (novo) · Nv.5 Parry Aprimorado · Nv.6 Investida
Dupla + 3ª poção · Nv.7 Fúria Sem Final · Nv.8 Cura Fingida ·
Nv.9 Invocação de Página, projétil teleguiado (novo) · Nv.10 O
FINAL FELIZ. Aprendizado de hábitos e medo já existentes seguem.

## Capítulos alimentam o retorno
Primeira conclusão de cada capítulo: o Herói assistiu e aprendeu —
sobe de nível desbloqueado (SagaProgress.RegisterChapterClear) e o
outro do capítulo anuncia a habilidade nova. Derrotar o Herói no
duelo idem, com diálogo de derrota + promessa de retorno.

## Gatilhos escritos
Prólogo (Narrador vs Vilão vs Herói), intro de cada capítulo 1–5,
objetivo cumprido (portão/clareira/porta com fala do Narrador),
outro de cada capítulo com gancho, primeiro duelo, retorno a cada
nível novo, derrota do Herói por nível (dúvida crescente), derrota
do Vilão (página rasgada). Falas completas em SagaScript.cs.
