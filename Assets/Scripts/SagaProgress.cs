using UnityEngine;

/// <summary>
/// Progressao do duelo: contador de vitorias/mortes, nivel do Heroi
/// (sobe a cada derrota dele) e habitos do jogador que ele aprende.
/// Persiste entre sessoes com PlayerPrefs.
/// </summary>
public static class SagaProgress
{
    public static int Wins { get; private set; }
    public static int Deaths { get; private set; }
    /// <summary>Maior nivel ja alcancado (desbloqueado).</summary>
    /// <summary>Capitulos concluidos (o Heroi observa e aprende).</summary>
    public static int ChapterClears { get; private set; }
    public static int UnlockedLevel
    {
        get
        {
            int lv = 1 + Wins + ChapterClears;
            return lv > 10 ? 10 : lv;
        }
    }
    /// <summary>Nivel escolhido no menu (pode retroceder).</summary>
    public static int SelectedLevel { get; private set; }
    /// <summary>Nivel que o Heroi usa no duelo atual.</summary>
    public static int HeroLevel
    {
        get
        {
            Load();
            int sel = SelectedLevel;
            if (sel < 1) sel = UnlockedLevel;
            if (sel > UnlockedLevel) sel = UnlockedLevel;
            return sel;
        }
    }
    public static void SetSelectedLevel(int level)
    {
        Load();
        if (level < 1) level = 1;
        if (level > UnlockedLevel) level = UnlockedLevel;
        SelectedLevel = level;
        PlayerPrefs.SetInt("saga_selected_level", level);
        PlayerPrefs.Save();
    }

    // Habitos do jogador (o Heroi aprende com eles).
    public static int ComboHits { get; private set; }
    public static int HeavyHits { get; private set; }
    public static int AuraUses { get; private set; }
    public static int BuffUses { get; private set; }
    public static int UltUses { get; private set; }
    public static int HealPunishes { get; private set; }

    public static float BestTime { get; private set; }
    public static int Fragments { get; private set; }
    public static int ComboChain { get; private set; }
    public static int BestCombo { get; private set; }
    static float comboTimer;
    public static float FightStart;
    public static float FightDamageDealt;
    public static float FightDamageTaken;
    static bool loaded;

    public static void Load()
    {
        if (loaded) return;
        loaded = true;
        Wins = PlayerPrefs.GetInt("saga_wins", 0);
        Deaths = PlayerPrefs.GetInt("saga_deaths", 0);
        ComboHits = PlayerPrefs.GetInt("saga_combo", 0);
        HeavyHits = PlayerPrefs.GetInt("saga_heavy", 0);
        AuraUses = PlayerPrefs.GetInt("saga_aura", 0);
        BuffUses = PlayerPrefs.GetInt("saga_buff", 0);
        UltUses = PlayerPrefs.GetInt("saga_ult", 0);
        HealPunishes = PlayerPrefs.GetInt("saga_healpunish", 0);
        BestTime = PlayerPrefs.GetFloat("saga_besttime", 0f);
        Fragments = PlayerPrefs.GetInt("saga_fragments", 0);
        BestCombo = PlayerPrefs.GetInt("saga_bestcombo", 0);
        SelectedLevel = PlayerPrefs.GetInt("saga_selected_level", 0);
        ChapterClears = PlayerPrefs.GetInt("saga_chapter_clears", 0);
    }

    static void Save()
    {
        PlayerPrefs.SetInt("saga_wins", Wins);
        PlayerPrefs.SetInt("saga_deaths", Deaths);
        PlayerPrefs.SetInt("saga_combo", ComboHits);
        PlayerPrefs.SetInt("saga_heavy", HeavyHits);
        PlayerPrefs.SetInt("saga_aura", AuraUses);
        PlayerPrefs.SetInt("saga_buff", BuffUses);
        PlayerPrefs.SetInt("saga_ult", UltUses);
        PlayerPrefs.SetInt("saga_healpunish", HealPunishes);
        PlayerPrefs.SetFloat("saga_besttime", BestTime);
        PlayerPrefs.SetInt("saga_fragments", Fragments);
        PlayerPrefs.SetInt("saga_bestcombo", BestCombo);
        PlayerPrefs.SetInt("saga_chapter_clears", ChapterClears);
        PlayerPrefs.Save();
    }

    public static void RegisterWin()
    {
        Load(); Wins++;
        Fragments += HeroLevel >= 10 ? 80 : 20 + (HeroLevel - 1) * 5;
        float t = Time.time - FightStart;
        if (FightStart > 0f && (BestTime <= 0f || t < BestTime)) BestTime = t;
        Save();
    }
    public static void RegisterDeath() { Load(); Deaths++; Save(); }

    /// <summary>
    /// Primeira conclusao de um capitulo: o Heroi assistiu e aprendeu
    /// (sobe de nivel). Retorna true se o nivel desbloqueado subiu.
    /// </summary>
    public static bool RegisterChapterClear(int mode)
    {
        Load();
        string key = "saga_chapter_done_" + mode;
        if (PlayerPrefs.GetInt(key, 0) == 1) return false;
        int before = UnlockedLevel;
        PlayerPrefs.SetInt(key, 1);
        ChapterClears++;
        Save();
        return UnlockedLevel > before;
    }
    public static void NoteCombo() { Load(); ComboHits++; Save(); }
    public static void NoteHeavy() { Load(); HeavyHits++; Save(); }
    public static void NoteAura() { Load(); AuraUses++; Save(); }
    public static void NoteBuff() { Load(); BuffUses++; Save(); }
    public static void NoteUlt() { Load(); UltUses++; Save(); }
    public static void NoteHealPunish() { Load(); HealPunishes++; Save(); }

    public static void NoteComboHit()
    {
        ComboChain++;
        comboTimer = 2.2f;
        if (ComboChain > BestCombo) { BestCombo = ComboChain; Save(); }
    }
    public static void BreakCombo() { ComboChain = 0; }
    public static void TickCombo(float dt)
    {
        if (ComboChain > 0)
        {
            comboTimer -= dt;
            if (comboTimer <= 0f) ComboChain = 0;
        }
    }
    public static void AddFragments(int amount)
    {
        Load(); Fragments += amount; Save();
    }

    public static bool SpendFragments(int cost)
    {
        Load();
        if (Fragments < cost) return false;
        Fragments -= cost; Save(); return true;
    }

    public static string HeroTitle(int level)
    {
        string[] titles = {
            "Heroi Convicto", "Heroi Machucado", "Heroi Cuidadoso",
            "Heroi Observador", "Heroi Teimoso", "Heroi Calejado",
            "Heroi Estrategista", "Heroi Quase Destemido",
            "Heroi Rebelde do Narrador", "Autor do Proprio Final" };
        int idx = level - 1; if (idx < 0) idx = 0; if (idx >= titles.Length) idx = titles.Length - 1;
        return titles[idx];
    }
}
