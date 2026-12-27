using UnityEngine;

/// <summary>Melhorias leves permanentes compradas com Fragmentos.</summary>
public static class SagaUpgrades
{
    public static int Vida { get { return PlayerPrefs.GetInt("saga_up_vida", 0); } }
    public static int Energia { get { return PlayerPrefs.GetInt("saga_up_energia", 0); } }
    public static int Essencia { get { return PlayerPrefs.GetInt("saga_up_essencia", 0); } }

    public static string[] Lines()
    {
        return new[]
        {
            "Resistencia Nv." + Vida + "/3  (+10 de vida cada)  - 40 Fragmentos",
            "Energia Nv." + Energia + "/3  (+12 de stamina cada)  - 40 Fragmentos",
            "Essencia Nv." + Essencia + "/2  (+1 pocao cada)  - 70 Fragmentos" };
    }

    public static void Buy(int i)
    {
        string[] keys = { "saga_up_vida", "saga_up_energia", "saga_up_essencia" };
        int[] max = { 3, 3, 2 };
        int[] cost = { 40, 40, 70 };
        int cur = PlayerPrefs.GetInt(keys[i], 0);
        if (cur >= max[i]) { SagaFeedback.Toast("Melhoria no maximo.", 2f); return; }
        if (!SagaProgress.SpendFragments(cost[i]))
        {
            SagaFeedback.Toast("Fragmentos insuficientes: " +
                SagaProgress.Fragments + "/" + cost[i], 2.4f);
            return;
        }
        PlayerPrefs.SetInt(keys[i], cur + 1);
        PlayerPrefs.Save();
        SagaAudio.Victory();
        SagaFeedback.Toast("Melhoria comprada! Vale ja no proximo duelo.", 2.6f);
        if (VillainController.Instance != null)
            VillainController.Instance.ApplyUpgrades();
    }
}
