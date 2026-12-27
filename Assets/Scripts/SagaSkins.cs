using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Aparencias do Vilao desbloqueaveis com Fragmentos de Tinta (teclas 1-4
/// na tela de titulo/pausa). Recolore os materiais guardando as cores
/// originais e trocando o matiz (paletas do Gemini).
/// </summary>
public static class SagaSkins
{
    public static readonly string[] Names =
        { "Tinta Eterna", "Capitulo em Chamas", "Pagina Congelada", "Autor Dourado" };
    public static readonly int[] Costs = { 0, 60, 120, 250 };
    static readonly float[] Hues = { -1f, 0.05f, 0.55f, 0.12f }; // -1 = original

    public static int Selected { get; private set; }
    static List<Renderer> renderers;
    static List<Color> originals;

    public static bool Owned(int i)
    {
        return i == 0 || PlayerPrefs.GetInt("saga_skin" + i, 0) == 1;
    }

    public static void Init(GameObject villain)
    {
        Selected = PlayerPrefs.GetInt("saga_skin_sel", 0);
        if (!Owned(Selected)) Selected = 0;
        renderers = new List<Renderer>();
        originals = new List<Color>();
        foreach (Renderer r in villain.GetComponentsInChildren<Renderer>())
        {
            if (r.material == null) continue;
            renderers.Add(r);
            originals.Add(r.material.color);
        }
        Apply(Selected);
    }

    public static void Apply(int i)
    {
        if (renderers == null) return;
        Selected = i;
        PlayerPrefs.SetInt("saga_skin_sel", i);
        PlayerPrefs.Save();
        float hue = Hues[i];
        for (int k = 0; k < renderers.Count; k++)
        {
            if (renderers[k] == null) continue;
            Color c = originals[k];
            if (hue >= 0f)
            {
                float h, s, v;
                Color.RGBToHSV(c, out h, out s, out v);
                // Mantem claros/escuros; troca o matiz dos coloridos.
                if (s > 0.18f) c = Color.HSVToRGB(hue, Mathf.Clamp01(s * 1.05f), v);
            }
            renderers[k].material.color = c;
        }
    }

    /// <summary>Teclas 1-4: seleciona ou compra a aparencia.</summary>
    public static void HandleKeys()
    {
        KeyCode[] keys = { KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4 };
        for (int i = 0; i < 4; i++)
        {
            if (!Input.GetKeyDown(keys[i])) continue;
            if (Owned(i))
            {
                Apply(i);
                SagaAudio.Ui();
                SagaFeedback.Toast("Aparencia: " + Names[i], 2f);
            }
            else if (SagaProgress.SpendFragments(Costs[i]))
            {
                PlayerPrefs.SetInt("saga_skin" + i, 1);
                PlayerPrefs.Save();
                Apply(i);
                SagaAudio.Victory();
                SagaFeedback.Toast("Desbloqueado: " + Names[i] + "!", 2.6f);
            }
            else
            {
                SagaFeedback.Toast(Names[i] + " custa " + Costs[i] +
                    " Fragmentos (voce tem " + SagaProgress.Fragments + ")", 2.6f);
            }
        }
    }
}
