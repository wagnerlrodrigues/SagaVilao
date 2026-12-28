using UnityEngine;

/// <summary>Conquistas do confronto (nomes do Claude), persistentes.</summary>
public static class SagaAchievements
{
    static readonly string[] Names = {
        "Primeira Pagina Virada", "Nem um Arranhao", "Mau Momento para Beber",
        "Escudo de Papel", "Final Reescrito", "Capitulo Curto",
        "Transformacao Favorita", "Mais uma Pagina Rasgada", "Li o Livro Inteiro" };

    public static int GuardBreaks { get; private set; }
    static bool loaded;

    static void Load()
    {
        if (loaded) return;
        loaded = true;
        GuardBreaks = PlayerPrefs.GetInt("saga_guardbreaks", 0);
    }

    public static void NoteGuardBreak()
    {
        Load(); GuardBreaks++;
        PlayerPrefs.SetInt("saga_guardbreaks", GuardBreaks);
        PlayerPrefs.Save();
        Check();
    }

    public static int UnlockedCount()
    {
        int n = 0;
        for (int i = 0; i < Names.Length; i++)
            if (PlayerPrefs.GetInt("saga_ach" + i, 0) == 1) n++;
        return n;
    }

    public static void Check()
    {
        Load();
        SagaProgress.Load();
        bool[] done = {
            SagaProgress.Wins >= 1,
            false, // sem dano: marcado em CheckFlawless
            SagaProgress.HealPunishes >= 5,
            GuardBreaks >= 10,
            SagaProgress.Wins >= 10,
            false, // recorde: marcado ao bater
            SagaProgress.UltUses >= 20,
            SagaProgress.Deaths >= 10,
            SagaPages.Total() >= 15 };
        for (int i = 0; i < Names.Length; i++)
            if (done[i]) Unlock(i);
    }

    public static string[] Lines()
    {
        string[] conds = {
            "venca o primeiro duelo", "venca sem tomar dano",
            "interrompa 5 curas do Heroi", "quebre a guarda 10 vezes",
            "venca o Heroi no Nv.10", "bata seu recorde de tempo",
            "use o especial R 20 vezes", "morra 10 vezes",
            "colete as 15 Paginas Perdidas" };
        string[] lines = new string[Names.Length];
        for (int i = 0; i < Names.Length; i++)
            lines[i] = (PlayerPrefs.GetInt("saga_ach" + i, 0) == 1 ? "[X] " : "[ ] ") +
                Names[i] + " - " + conds[i];
        return lines;
    }

    public static void Unlock(int i)
    {
        if (PlayerPrefs.GetInt("saga_ach" + i, 0) == 1) return;
        PlayerPrefs.SetInt("saga_ach" + i, 1);
        PlayerPrefs.Save();
        SagaAudio.Victory();
        SagaFeedback.Toast("CONQUISTA: " + Names[i] + "!", 3.4f);
    }
}
