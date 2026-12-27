using UnityEngine;

/// <summary>HUD de teste (OnGUI): vida, tinta, cooldowns Q/E/R, combo.</summary>
public class TestHUD : MonoBehaviour
{
    AuraSkill aura;
    BuffSkill buff;
    UltimateSkill ult;
    Texture2D iconQ, iconE, iconR, brasaoVilao, brasaoHeroi;

    void Awake()
    {
        iconQ = SagaIcons.Get("icone-q-aura");
        iconE = SagaIcons.Get("icone-e-buff");
        iconR = SagaIcons.Get("icone-r-especial");
        brasaoVilao = SagaIcons.Get("brasao-vilao");
        brasaoHeroi = SagaIcons.Get("brasao-heroi");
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
        VillainController player = VillainController.Instance;
        VillainCombat combat = VillainCombat.Instance;
        if (player == null || combat == null) return;

        GUI.Box(new Rect(10, 10, 430, 150), "Saga: Vilao - Duelo Vilao vs Heroi");
        GUI.Label(new Rect(20, 35, 410, 22),
            "WASD mover | Mouse mirar | LMB combo | RMB pesado | Q aura | E buff 2x | R especial");

        DrawBar(new Rect(20, 60, 260, 18), player.Health / player.MaxHealth,
            new Color(0.85f, 0.25f, 0.35f),
            "Vida " + Mathf.CeilToInt(player.Health) + "/" + Mathf.CeilToInt(player.MaxHealth));
        DrawBar(new Rect(20, 84, 260, 18), combat.Tinta / combat.MaxTinta,
            new Color(0.6f, 0.35f, 1f),
            "Tinta " + Mathf.FloorToInt(combat.Tinta) + "/" + Mathf.CeilToInt(combat.MaxTinta));

        string q = aura == null ? "-" : aura.IsActive ? "ATIVA " + aura.ActiveRemaining.ToString("0.0") + "s"
            : aura.CooldownRemaining > 0f ? aura.CooldownRemaining.ToString("0.0") + "s" : "pronta";
        string e = buff == null ? "-" : buff.IsActive ? "ATIVA " + buff.ActiveRemaining.ToString("0.0") + "s"
            : buff.CooldownRemaining > 0f ? buff.CooldownRemaining.ToString("0.0") + "s" : "pronta";
        string r = ult == null ? "-" : ult.IsChanneling ? "CANALIZANDO"
            : ult.IsRangedActive ? "A DISTANCIA " + ult.RangedRemaining.ToString("0.0") + "s"
            : ult.CooldownRemaining > 0f ? ult.CooldownRemaining.ToString("0.0") + "s"
            : combat.Tinta >= ult.TintaCost ? "pronta" : "sem tinta";

        if (brasaoVilao != null) GUI.DrawTexture(new Rect(372, 34, 56, 56), brasaoVilao);
        if (iconQ != null) GUI.DrawTexture(new Rect(292, 60, 40, 40), iconQ);
        if (iconE != null) GUI.DrawTexture(new Rect(338, 60, 40, 40), iconE);
        if (iconR != null) GUI.DrawTexture(new Rect(384, 60, 40, 40), iconR);
        GUI.Label(new Rect(20, 108, 410, 22),
            "Q aura: " + q + "   E buff: " + e + "   R especial: " + r);
        // Barra do Heroi (chefao do duelo) no topo central.
        Hero hero = Hero.Instance;
        if (hero != null)
        {
            float w = Mathf.Min(560f, Screen.width - 40f);
            if (brasaoHeroi != null)
                GUI.DrawTexture(new Rect((Screen.width - w) / 2f - 52f, 2f, 48f, 48f), brasaoHeroi);
            DrawBar(new Rect((Screen.width - w) / 2f, 14f, w, 24f),
                hero.Health / hero.MaxHealth, new Color(0.3f, 0.55f, 1f),
                hero.Defeated ? "HEROI DERROTADO" :
                "HEROI  " + Mathf.CeilToInt(hero.Health) + "/" + Mathf.CeilToInt(hero.MaxHealth) +
                "   [" + hero.CurrentState + "]");
            if (hero.Defeated)
            {
                GUI.Label(new Rect(Screen.width / 2f - 220f, Screen.height / 2f - 40f, 440f, 40f),
                    "VITORIA DO VILAO! O final foi reescrito.");
                GUI.Label(new Rect(Screen.width / 2f - 220f, Screen.height / 2f, 440f, 30f),
                    "Aperte Enter para duelar de novo.");
            }
        }

        GUI.Label(new Rect(20, 130, 410, 22),
            "Proximo golpe: " + (combat.NextComboIndex + 1) + "/4   Dano x" +
            combat.DamageMultiplier.ToString("0.0") +
            (combat.RangedMode ? "   ATAQUE A DISTANCIA ATIVO" : ""));
    }

    void DrawBar(Rect rect, float frac, Color color, string label)
    {
        frac = Mathf.Clamp01(frac);
        Color old = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.55f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = color;
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width * frac, rect.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(rect.x + 6, rect.y, rect.width, rect.height), label);
        GUI.color = old;
    }
}
