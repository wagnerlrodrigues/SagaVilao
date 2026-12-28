using UnityEngine;

/// <summary>
/// HUD do duelo: barras com "fantasma" de dano, stamina, tinta, icones
/// com recarga visual, postura/estus do Heroi e falas (toast) embaixo.
/// </summary>
public class TestHUD : MonoBehaviour
{
    AuraSkill aura;
    BuffSkill buff;
    UltimateSkill ult;
    Texture2D iconQ, iconE, iconR, brasaoVilao, brasaoHeroi, iconPocao, iconStamina, logo;
    Texture2D iconCaveira, iconNivel;
    float heroGhostFrac = 1f;
    float playerGhostFrac = 1f;

    void Awake()
    {
        iconQ = SagaIcons.Get("icone-q-aura");
        iconE = SagaIcons.Get("icone-e-buff");
        iconR = SagaIcons.Get("icone-r-especial");
        brasaoVilao = SagaIcons.Get("brasao-vilao");
        brasaoHeroi = SagaIcons.Get("brasao-heroi");
        iconPocao = SagaIcons.Get("icone-pocao");
        iconStamina = SagaIcons.Get("icone-stamina");
        logo = SagaIcons.Get("logo-saga-vilao");
        iconCaveira = SagaIcons.Get("caveira-mortes");
        iconNivel = SagaIcons.Get("nivel");
        GameObject vilao = GameObject.Find("Vilao");
        if (vilao != null)
        {
            aura = vilao.GetComponent<AuraSkill>();
            buff = vilao.GetComponent<BuffSkill>();
            ult = vilao.GetComponent<UltimateSkill>();
        }
    }

    void OnGUI()
    {
        if (SagaFlow.State != SagaFlow.FlowState.Playing)
        {
            DrawOverlay();
            return; // menu limpo: sem HUD do duelo por cima
        }
        VillainController player = VillainController.Instance;
        VillainCombat combat = VillainCombat.Instance;
        if (player == null || combat == null) return;

        // ---------- Painel do Vilao (canto superior esquerdo) ----------
        Panel(new Rect(10, 10, 452, 178));
        if (logo != null) GUI.DrawTexture(new Rect(14, 14, 52, 52), logo);
        GUI.Label(new Rect(74, 16, 380, 22), "SAGA: VILAO  -  reescreva o final");
        GUI.Label(new Rect(74, 38, 380, 22),
            "WASD mover | Mouse mirar | LMB combo | RMB pesado | Espaco esquiva");

        float pFrac = player.Health / player.MaxHealth;
        playerGhostFrac = Mathf.MoveTowards(playerGhostFrac, pFrac, 0.25f * Time.deltaTime);
        if (pFrac > playerGhostFrac) playerGhostFrac = pFrac;
        DrawBar(new Rect(20, 72, 280, 18), pFrac, playerGhostFrac,
            new Color(0.88f, 0.28f, 0.38f),
            "Vida " + Mathf.CeilToInt(player.Health) + "/" + Mathf.CeilToInt(player.MaxHealth));
        if (iconStamina != null) GUI.DrawTexture(new Rect(302, 88, 22, 22), iconStamina);
        DrawBar(new Rect(20, 94, 280, 12), player.Stamina / player.MaxStamina, 0f,
            new Color(0.35f, 0.9f, 0.45f), "");
        DrawBar(new Rect(20, 110, 280, 14), combat.Tinta / combat.MaxTinta, 0f,
            new Color(0.62f, 0.38f, 1f),
            "Tinta " + Mathf.FloorToInt(combat.Tinta) + "/" + Mathf.CeilToInt(combat.MaxTinta));

        DrawSkillIcon(new Rect(312, 70, 44, 44), iconQ, "Q",
            aura == null ? 0f : aura.CooldownRemaining / Mathf.Max(0.01f, aura.Cooldown),
            aura != null && aura.IsActive);
        DrawSkillIcon(new Rect(362, 70, 44, 44), iconE, "E",
            buff == null ? 0f : buff.CooldownRemaining / Mathf.Max(0.01f, buff.Cooldown),
            buff != null && buff.IsActive);
        DrawSkillIcon(new Rect(412, 70, 44, 44), iconR, "R",
            ult == null ? 0f : ult.CooldownRemaining / Mathf.Max(0.01f, ult.Cooldown),
            ult != null && (ult.IsRangedActive || ult.IsChanneling));

        GUI.Label(new Rect(20, 132, 432, 22),
            "Combo: golpe " + (combat.NextComboIndex + 1) + "/4    Dano x" +
            combat.DamageMultiplier.ToString("0.0") +
            (combat.RangedMode ? "    ATAQUE A DISTANCIA!" : "") +
            (player.IsDodging ? "    ESQUIVA!" : ""));
        if (iconCaveira != null) GUI.DrawTexture(new Rect(392, 118, 30, 30), iconCaveira);
        if (iconNivel != null) GUI.DrawTexture(new Rect(424, 118, 30, 30), iconNivel);
        if (SagaProgress.ComboChain >= 3)
        {
            var comboStyle = new GUIStyle(GUI.skin.label)
            { fontSize = 30, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleRight };
            GUI.Label(new Rect(Screen.width - 330, 120, 300, 42),
                SagaProgress.ComboChain + " HITS!" +
                (SagaProgress.ComboChain >= 12 ? " DOMINACAO!" :
                 SagaProgress.ComboChain >= 8 ? " IMPARAVEL!" :
                 SagaProgress.ComboChain >= 5 ? " EXCELENTE!" : " BOM!"), comboStyle);
        }
        GUI.Label(new Rect(20, 154, 432, 22),
            "Q aura   E buff 2x   R especial   T reescrever   Paginas: " +
            SagaPages.Total() + "/15   Vitorias: " +
            SagaProgress.Wins + "   Mortes: " + SagaProgress.Deaths +
            (SagaProgress.BestTime > 0f
                ? "   Recorde: " + SagaProgress.BestTime.ToString("0") + "s" : ""));

        // ---------- Barra do Heroi (chefao, topo central) ----------
        Hero hero = Hero.Instance;
        if (hero != null)
        {
            float w = Mathf.Min(640f, Screen.width - 220f);
            float x = (Screen.width - w) / 2f;
            float bossY = Screen.height - 148f;
            if (brasaoHeroi != null) GUI.DrawTexture(new Rect(x - 58f, bossY - 10f, 52f, 52f), brasaoHeroi);
            float hFrac = hero.Health / hero.MaxHealth;
            heroGhostFrac = Mathf.MoveTowards(heroGhostFrac, hFrac, 0.18f * Time.deltaTime);
            if (hFrac > heroGhostFrac) heroGhostFrac = hFrac;
            string estus = "";
            DrawBar(new Rect(x, bossY, w, 26f), hFrac, heroGhostFrac,
                hero.Phase2 ? new Color(0.95f, 0.4f, 0.35f) : new Color(0.32f, 0.58f, 1f),
                hero.Defeated ? "HEROI DERROTADO" :
                SagaProgress.HeroTitle(hero.Level).ToUpper() + "  Nv." + hero.Level +
                (hero.Phase2 ? " FURIOSO" : "") + "   " +
                Mathf.CeilToInt(hero.Health) + "/" + Mathf.CeilToInt(hero.MaxHealth) +
                "   " + estus);
            if (iconPocao != null)
                for (int i = 0; i < hero.EstusMax; i++)
                {
                    Color oldC = GUI.color;
                    GUI.color = i < hero.EstusCharges ? Color.white : new Color(0.35f, 0.35f, 0.35f, 0.6f);
                    GUI.DrawTexture(new Rect(x + w + 8f + i * 34f, bossY - 4f, 32f, 32f), iconPocao);
                    GUI.color = oldC;
                }
            DrawBar(new Rect(x, bossY + 29f, w, 9f), hero.Posture / hero.PostureMax, 0f,
                new Color(1f, 0.78f, 0.25f), "");
            GUI.Label(new Rect(x, bossY + 39f, w, 20f),
                hero.Defeated ? "" : "Postura (bloqueios enchem; cheia = guarda quebrada)");
            if (hero.Defeated)
            {
                Panel(new Rect(Screen.width / 2f - 260f, Screen.height / 2f - 80f, 520f, 170f));
                GUI.Label(new Rect(Screen.width / 2f - 240f, Screen.height / 2f - 48f, 480f, 40f),
                    "VITORIA DO VILAO! O final foi reescrito.");
                GUI.Label(new Rect(Screen.width / 2f - 240f, Screen.height / 2f - 8f, 480f, 30f),
                    "Tempo: " + (Time.time - SagaProgress.FightStart).ToString("0") +
                    "s   Dano causado: " + SagaProgress.FightDamageDealt.ToString("0") +
                    "   Dano recebido: " + SagaProgress.FightDamageTaken.ToString("0") +
                    "   Fragmentos: " + SagaProgress.Fragments);
                GUI.Label(new Rect(Screen.width / 2f - 230, Screen.height / 2f + 52, 460, 24),
                    "Aperte Enter/A para duelar de novo.");
            }
        }

        // ---------- Falas ----------
        if (Time.time < SagaFeedback.ToastUntil && SagaFeedback.ToastText.Length > 0)
        {
            float tw = Mathf.Min(760f, Screen.width - 80f);
            Panel(new Rect((Screen.width - tw) / 2f, Screen.height - 84f, tw, 52f));
            GUI.Label(new Rect((Screen.width - tw) / 2f + 16f, Screen.height - 70f, tw - 32f, 40f),
                SagaFeedback.ToastText);
        }
    }

    void Panel(Rect rect)
    {
        Color old = GUI.color;
        GUI.color = new Color(0.08f, 0.05f, 0.14f, 0.78f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = new Color(0.72f, 0.5f, 1f, 0.9f);
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, 2f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(rect.x, rect.y + rect.height - 2f, rect.width, 2f), Texture2D.whiteTexture);
        GUI.color = old;
    }

    void DrawSkillIcon(Rect rect, Texture2D icon, string key, float cooldownFrac, bool active)
    {
        if (icon != null) GUI.DrawTexture(rect, icon);
        Color old = GUI.color;
        if (cooldownFrac > 0.01f)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.72f);
            float h = rect.height * Mathf.Clamp01(cooldownFrac);
            GUI.DrawTexture(new Rect(rect.x, rect.y + rect.height - h, rect.width, h),
                Texture2D.whiteTexture);
        }
        if (active)
        {
            GUI.color = new Color(1f, 0.85f, 0.3f, 0.95f);
            GUI.DrawTexture(new Rect(rect.x - 2f, rect.y - 2f, rect.width + 4f, 3f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x - 2f, rect.y + rect.height - 1f, rect.width + 4f, 3f), Texture2D.whiteTexture);
        }
        GUI.color = Color.white;
        GUI.Label(new Rect(rect.x + 3f, rect.y + rect.height - 20f, 24f, 20f), key);
        GUI.color = old;
    }

    void DrawBar(Rect rect, float frac, float ghostFrac, Color color, string label)
    {
        frac = Mathf.Clamp01(frac);
        Color old = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.65f);
        GUI.DrawTexture(new Rect(rect.x - 2f, rect.y - 2f, rect.width + 4f, rect.height + 4f),
            Texture2D.whiteTexture);
        if (ghostFrac > frac)
        {
            GUI.color = new Color(1f, 0.95f, 0.85f, 0.85f);
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width * Mathf.Clamp01(ghostFrac), rect.height),
                Texture2D.whiteTexture);
        }
        GUI.color = color;
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width * frac, rect.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
        if (label.Length > 0)
            GUI.Label(new Rect(rect.x + 8f, rect.y + 1f, rect.width, rect.height), label);
        GUI.color = old;
    }

    // ---------- Menu principal / pausa ----------
    public static int MenuIndex;
    public static bool ShowAchievements;
    public static bool ShowHelp;
    public static bool ShowShop;
    public static bool ShowRecord;
    public static bool ShowEnding;

    void DrawOverlay()
    {
        Color old = GUI.color;
        GUI.color = new Color(0.1f, 0.06f, 0.2f, 0.72f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = old;
        float cx = Screen.width / 2f;
        var big = new GUIStyle(GUI.skin.label)
        { fontSize = 46, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        var mid = new GUIStyle(GUI.skin.label)
        { fontSize = 19, alignment = TextAnchor.MiddleCenter };
        var small = new GUIStyle(GUI.skin.label)
        { fontSize = 16, alignment = TextAnchor.MiddleCenter };
        var btn = new GUIStyle(GUI.skin.button)
        { fontSize = 19, fontStyle = FontStyle.Bold };
        var btnSel = new GUIStyle(btn);
        btnSel.normal.textColor = new Color(1f, 0.85f, 0.35f);

        float y = 36f;
        if (logo != null) GUI.DrawTexture(new Rect(cx - 55, y, 110, 110), logo);
        y += 118f;
        GUI.Label(new Rect(cx - 400, y, 800, 54),
            SagaFlow.State == SagaFlow.FlowState.Title ? "SAGA: VILAO" : "PAUSADO", big);
        y += 56f;
        GUI.Label(new Rect(cx - 400, y, 800, 28),
            "O livro que o Heroi nunca quis ler. Hoje, a tinta e sua.", mid);
        y += 38f;
        GUI.Label(new Rect(cx - 460, y, 920, 26),
            "Vitorias: " + SagaProgress.Wins + "   Mortes: " + SagaProgress.Deaths +
            "   Fragmentos: " + SagaProgress.Fragments +
            "   Conquistas: " + SagaAchievements.UnlockedCount() + "/9" +
            "   Paginas Perdidas: " + SagaPages.Total() + "/15" +
            "   Maior combo: " + SagaProgress.BestCombo +
            (SagaProgress.BestTime > 0f
                ? "   Recorde: " + SagaProgress.BestTime.ToString("0") + "s" : ""), small);
        y += 42f;

        if (ShowEnding)
        {
            GUI.Label(new Rect(cx - 460, y, 920, 34),
                "O Heroi caiu no nivel maximo. O livro se fecha...", mid); y += 44f;
            GUI.Label(new Rect(cx - 460, y, 920, 30),
                "Heroi: 'Voce venceu... mas se eu nao sou mais o heroi, quem sou eu?'", small); y += 52f;
            string[] endings = {
                "1  REESCREVER - ele volta como personagem novo",
                "2  APAGAR - ele some da historia",
                "3  LIBERTAR - ele deixa de ser obrigado a ser o protagonista" };
            foreach (string e in endings)
            {
                GUI.Label(new Rect(cx - 460, y, 920, 30), e, mid);
                y += 40f;
            }
            y += 8f;
            GUI.Label(new Rect(cx - 460, y, 920, 26),
                "Pressione 1, 2 ou 3 para escrever a ultima pagina", small);
            return;
        }
        if (ShowShop)
        {
            GUI.Label(new Rect(cx - 400, y, 800, 30),
                "LOJA - Fragmentos: " + SagaProgress.Fragments, mid); y += 42f;
            string[] lines = SagaUpgrades.Lines();
            for (int i = 0; i < lines.Length; i++)
            {
                if (GUI.Button(new Rect(cx - 330, y, 660, 46), lines[i], btn))
                    SagaUpgrades.Buy(i);
                y += 56f;
            }
            y += 8f;
            if (GUI.Button(new Rect(cx - 160, y, 320, 44), "Voltar (Esc)", btn))
            { ShowShop = false; SagaAudio.Ui(); }
            return;
        }
        if (ShowRecord)
        {
            GUI.Label(new Rect(cx - 400, y, 800, 30),
                "REGISTRO - o que o Heroi aprendeu de voce", mid); y += 42f;
            string[] rec = {
                "Combo: " + SagaProgress.ComboHits + " acertos",
                "Golpe pesado: " + SagaProgress.HeavyHits + " acertos",
                "Aura Q: " + SagaProgress.AuraUses + " usos",
                "Buff E: " + SagaProgress.BuffUses + " usos",
                "Especial R: " + SagaProgress.UltUses + " usos",
                "Curas interrompidas: " + SagaProgress.HealPunishes,
                "Guardas quebradas: " + SagaAchievements.GuardBreaks };
            foreach (string line in rec)
            {
                GUI.Label(new Rect(cx - 400, y, 800, 26), line, small);
                y += 30f;
            }
            y += 8f;
            if (GUI.Button(new Rect(cx - 160, y, 320, 44), "Voltar (Esc)", btn))
            { ShowRecord = false; SagaAudio.Ui(); }
            return;
        }
        if (ShowAchievements)
        {
            GUI.Label(new Rect(cx - 400, y, 800, 30), "CONQUISTAS", mid); y += 36f;
            foreach (string line in SagaAchievements.Lines())
            {
                GUI.Label(new Rect(cx - 400, y, 800, 24), line, small);
                y += 26f;
            }
            y += 10f;
            if (GUI.Button(new Rect(cx - 160, y, 320, 44), "Voltar (Esc)", btn))
            { ShowAchievements = false; SagaAudio.Ui(); }
            return;
        }
        if (ShowHelp)
        {
            GUI.Label(new Rect(cx - 400, y, 800, 30), "COMO JOGAR", mid); y += 40f;
            string[] help = {
                "WASD mover    Mouse mirar    Tab/F trava a mira no Heroi",
                "LMB combo    RMB pesado (SEGURE p/ Ruptura de Tinta carregada)",
                "C dash ofensivo (Rasgo Sombrio)    G/botao do meio parry do Vilao",
                "Espaco/Shift esquiva com i-frames    V pocao de tinta (+35%)",
                "Q Aura de Tinta    E Buff 2x    R Especial (100 de tinta)",
                "T reescreve palavras na Biblioteca (custa 15 de tinta)",
                "Paginas Perdidas douradas: 3 por capitulo, 15 no total.",
                "Venca para o Heroi subir de nivel: ele aprende e tem medo.",
                "No menu, retroceda o nivel para treinar ou farmar Fragmentos.",
                "Controle: analogico mover, X combo, Y pesado, A esquiva, B pocao,",
                "LB aura, RB buff, RT especial, R3 mira, Start pausa, botao 10 reescreve." };
            foreach (string line in help)
            {
                GUI.Label(new Rect(cx - 460, y, 920, 26), line, small);
                y += 30f;
            }
            y += 10f;
            if (GUI.Button(new Rect(cx - 160, y, 320, 44), "Voltar (Esc)", btn))
            { ShowHelp = false; SagaAudio.Ui(); }
            return;
        }

        string[] items = {
            SagaFlow.State == SagaFlow.FlowState.Title ? "JOGAR (duelo)" : "CONTINUAR",
            "Capitulo 1: Vila do Comeco Feliz",
            "Capitulo 2: Floresta do Atalho",
            "Capitulo 3: Torneio dos Campeoes",
            "Capitulo 4: Biblioteca das Edicoes",
            "Capitulo 5: Castelo do Ultimo Capitulo",
            "Heroi:  < Nv." + SagaProgress.HeroLevel + " " +
                SagaProgress.HeroTitle(SagaProgress.HeroLevel) + " >" +
                "  (max " + SagaProgress.UnlockedLevel + ")",
            "Aparencia:  <  " + SagaSkins.Names[SagaSkins.Selected] + "  >",
            "Conquistas (" + SagaAchievements.UnlockedCount() + "/9)",
            "Loja de melhorias",
            "Registro do confronto",
            "Como jogar" };
        for (int i = 0; i < items.Length; i++)
        {
            bool sel = MenuIndex == i;
            if (GUI.Button(new Rect(cx - 330, y, 660, 34),
                    (sel ? "> " : "") + items[i], sel ? btnSel : btn))
            {
                MenuIndex = i;
                ActivateMenuItem(i);
            }
            y += 40f;
        }
        y += 4f;
        GUI.Label(new Rect(cx - 460, y, 920, 24),
            SagaInput.PadConnected
                ? "Controle conectado! D-pad/analogico navegar, A confirmar, B voltar"
                : "Setas/W-S navegar    A/D ajustar    Enter confirmar    (conecte um controle!)", small);
        y += 26f;
        GUI.Label(new Rect(cx - 460, y, 920, 24),
            "Aparencias: 2 Capitulo em Chamas 60   3 Pagina Congelada 120   4 Autor Dourado 250 Fragmentos", small);
    }

    public static void ActivateMenuItem(int i)
    {
        SagaAudio.Ui();
        if (i == 0)
        {
            if (SagaMode.IsChapter) SagaMode.Load(0);
            else SagaFlow.StartDuel();
        }
        else if (i == 1) SagaMode.Load(1);
        else if (i == 2) SagaMode.Load(2);
        else if (i == 3) SagaMode.Load(3);
        else if (i == 4) SagaMode.Load(4);
        else if (i == 5) SagaMode.Load(5);
        else if (i == 8) ShowAchievements = true;
        else if (i == 9) ShowShop = true;
        else if (i == 10) ShowRecord = true;
        else if (i == 11) ShowHelp = true;
    }

    public static void AdjustMenuItem(int dir)
    {
        if (MenuIndex == 6)
        {
            SagaProgress.SetSelectedLevel(SagaProgress.HeroLevel + dir);
            SagaBootstrap.ApplyArenaEvolution();
            SagaAudio.Ui();
        }
        else if (MenuIndex == 7)
        {
            int next = SagaSkins.Selected + dir;
            if (next < 0) next = 3;
            if (next > 3) next = 0;
            if (SagaSkins.Owned(next)) { SagaSkins.Apply(next); SagaAudio.Ui(); }
            else SagaFeedback.Toast(SagaSkins.Names[next] + " custa " +
                SagaSkins.Costs[next] + " Fragmentos (tecla " + (next + 1) +
                " para comprar)", 2.4f);
        }
    }

}
