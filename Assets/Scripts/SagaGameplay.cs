using UnityEngine;

/// <summary>
/// Gameplay novo (roteiro-progressao.md):
/// - Paginas Perdidas: 3 por capitulo, 15 no total, opcionais.
/// - Reescrever palavras na Biblioteca (Cap.4): T / botao 10 do controle,
///   custa 15 de Tinta, efeito real de gameplay.
/// </summary>
public static class SagaPages
{
    public static string Key(int chapter, int index)
    {
        return "saga_page_" + chapter + "_" + index;
    }
    public static bool Collected(int chapter, int index)
    {
        return PlayerPrefs.GetInt(Key(chapter, index), 0) == 1;
    }
    public static int CountInChapter(int chapter)
    {
        int n = 0;
        for (int i = 0; i < 3; i++) if (Collected(chapter, i)) n++;
        return n;
    }
    public static int Total()
    {
        int n = 0;
        for (int c = 1; c <= 5; c++) n += CountInChapter(c);
        return n;
    }

    static readonly Vector3[][] Spots =
    {
        null,
        // Cap.1 vila: atras da casa noroeste, canto das arvores, fundo oeste.
        new[] { new Vector3(-16f, 1.7f, 24.5f), new Vector3(21f, 1.7f, -20f),
                new Vector3(-24f, 1.7f, -24f) },
        // Cap.2 floresta: margem do riacho, fundo oeste, perto da clareira.
        new[] { new Vector3(14f, 1.7f, 30.5f), new Vector3(-20f, 1.7f, 52f),
                new Vector3(18f, 1.7f, 65f) },
        // Cap.3 torneio: arquibancadas (recompensa sair do ringue).
        new[] { new Vector3(13f, 3.0f, 15f), new Vector3(-13f, 3.0f, -11f),
                new Vector3(0f, 3.4f, -16.5f) },
        // Cap.4 biblioteca: topo das estantes laterais e fundo, atras da chefe.
        new[] { new Vector3(-10.5f, 4.9f, -8f), new Vector3(10.5f, 4.9f, 14f),
                new Vector3(-6f, 2.0f, 29f) },
        // Cap.5 castelo: laterais da fachada e atras do ponto de partida.
        new[] { new Vector3(-20f, 2.0f, 29f), new Vector3(20f, 2.0f, 29f),
                new Vector3(0f, 2.0f, -17.5f) },
    };

    public static void SpawnForChapter(int chapter)
    {
        if (chapter < 1 || chapter > 5) return;
        for (int i = 0; i < 3; i++)
        {
            if (Collected(chapter, i)) continue;
            var root = new GameObject("PaginaPerdida_" + chapter + "_" + i);
            root.transform.position = Spots[chapter][i];
            // Folha dourada: caixa fina emissiva + linhas de texto.
            GameObject sheet = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sheet.name = "Folha";
            Object.Destroy(sheet.GetComponent<Collider>());
            sheet.transform.SetParent(root.transform, false);
            sheet.transform.localScale = new Vector3(0.85f, 1.15f, 0.06f);
            var mat = SimpleVFX.OpaqueMat(new Color(1.35f, 1.05f, 0.45f));
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.SetColor("_EmissionColor", new Color(1.5f, 1.05f, 0.35f));
                mat.SetFloat("_EmissionStrength", 1.2f);
            }
            sheet.GetComponent<Renderer>().material = mat;
            for (int line = 0; line < 4; line++)
            {
                GameObject ink = GameObject.CreatePrimitive(PrimitiveType.Cube);
                ink.name = "Linha";
                Object.Destroy(ink.GetComponent<Collider>());
                ink.transform.SetParent(root.transform, false);
                ink.transform.localPosition = new Vector3(0f, 0.34f - line * 0.22f, -0.045f);
                ink.transform.localScale = new Vector3(0.6f - (line % 2) * 0.14f, 0.07f, 0.02f);
                ink.GetComponent<Renderer>().material =
                    SimpleVFX.OpaqueMat(new Color(0.32f, 0.18f, 0.5f));
            }
            var lightGo = new GameObject("Brilho");
            lightGo.transform.SetParent(root.transform, false);
            var li = lightGo.AddComponent<Light>();
            li.type = LightType.Point;
            li.color = new Color(1f, 0.85f, 0.45f);
            li.intensity = 0.7f;
            li.range = 5f;
            var page = root.AddComponent<LostPage>();
            page.Chapter = chapter;
            page.Index = i;
        }
    }
}

public class LostPage : MonoBehaviour
{
    public int Chapter;
    public int Index;
    Vector3 basePos;
    float phase;

    static readonly string[] Lines =
    {
        "Vilao: \"Uma pagina arrancada. Alguem nao gostou desse final.\"",
        "Narrador: \"Essa edicao foi recolhida. Nao leia.\"",
        "Vilao: \"Aqui eu morria de um jeito diferente. Que colecao.\"",
        "Narrador: \"Voce esta lendo em voz alta, nao esta?\"",
        "Vilao: \"Guardada. O livro inteiro vai ser meu.\""
    };

    void Start()
    {
        basePos = transform.position;
        phase = Random.Range(0f, 6.28f);
    }

    void Update()
    {
        transform.position = basePos +
            Vector3.up * Mathf.Sin(Time.time * 2f + phase) * 0.22f;
        transform.Rotate(0f, 70f * Time.deltaTime, 0f);
        VillainController p = VillainController.Instance;
        if (p == null) return;
        Vector3 d = transform.position - p.transform.position;
        d.y = 0f;
        if (d.magnitude > 2.1f) return;

        PlayerPrefs.SetInt(SagaPages.Key(Chapter, Index), 1);
        PlayerPrefs.Save();
        int inChapter = SagaPages.CountInChapter(Chapter);
        int total = SagaPages.Total();
        SagaAudio.Victory();
        SimpleVFX.Burst(transform.position, new Color(1f, 0.85f, 0.4f), 22);
        SimpleVFX.SpawnRing(transform.position, new Color(1f, 0.8f, 0.35f, 0.9f), 2.6f);
        SagaFeedback.Toast("PAGINA PERDIDA! Capitulo " + Chapter + ": " +
            inChapter + "/3   Total: " + total + "/15   +10 Fragmentos", 3.6f);
        SagaProgress.AddFragments(10);
        if (inChapter == 3 &&
            PlayerPrefs.GetInt("saga_page_bonus_" + Chapter, 0) == 0)
        {
            PlayerPrefs.SetInt("saga_page_bonus_" + Chapter, 1);
            PlayerPrefs.Save();
            SagaProgress.AddFragments(30);
            SagaFeedback.Toast("Todas as paginas do capitulo " + Chapter +
                "! Bonus de +30 Fragmentos.", 4f);
        }
        if (total >= 15)
        {
            // Recompensa final: conquista + skin Autor Dourado liberada.
            if (PlayerPrefs.GetInt("saga_skin3", 0) == 0)
            {
                PlayerPrefs.SetInt("saga_skin3", 1);
                PlayerPrefs.Save();
                SagaFeedback.Toast("Voce leu o livro inteiro! Aparencia " +
                    "Autor Dourado liberada.", 5f);
            }
            SagaAchievements.Unlock(8);
        }
        else if (total % 3 == 1)
        {
            SagaFeedback.Toast(Lines[(total / 3) % Lines.Length], 3.2f);
        }
        Destroy(gameObject);
    }
}

/// <summary>Palavra flutuante reescrevivel da Biblioteca (Cap.4).</summary>
public class RewriteWord : MonoBehaviour
{
    public string Before;
    public string After;
    public int Effect; // 0 bau, 1 estante, 2 barulho, 3 buff
    public GameObject Target;
    public Vector3 TargetOpenPos;
    bool done;
    TextMesh label;
    Vector3 basePos;
    float moveT = -1f;
    Vector3 moveFrom;

    public const float TintaCost = 15f;

    void Start()
    {
        basePos = transform.position;
        var go = new GameObject("Palavra");
        go.transform.SetParent(transform, false);
        label = go.AddComponent<TextMesh>();
        label.text = Before;
        label.fontSize = 96;
        label.characterSize = 0.13f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = new Color(0.45f, 0.25f, 0.85f);
        // Placa de pergaminho atras da palavra.
        GameObject plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plate.name = "Placa";
        Object.Destroy(plate.GetComponent<Collider>());
        plate.transform.SetParent(transform, false);
        plate.transform.localPosition = new Vector3(0f, 0f, 0.12f);
        plate.transform.localScale = new Vector3(4.6f, 1.35f, 0.08f);
        SagaTextures.Apply(plate, SagaTextures.Kind.Paper,
            new Color(1.15f, 1.05f, 0.85f), 1f);
    }

    bool PlayerNear()
    {
        VillainController p = VillainController.Instance;
        if (p == null) return false;
        Vector3 d = transform.position - p.transform.position;
        d.y = 0f;
        return d.magnitude < 3.4f;
    }

    void Update()
    {
        transform.position = basePos +
            Vector3.up * Mathf.Sin(Time.time * 1.6f) * 0.12f;
        if (Camera.main != null)
            transform.rotation = Camera.main.transform.rotation;
        if (moveT >= 0f && Target != null)
        {
            moveT += Time.deltaTime / 1.4f;
            Target.transform.position = Vector3.Lerp(moveFrom, TargetOpenPos,
                Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(moveT)));
            if (moveT >= 1f) moveT = -1f;
        }
        if (done || !PlayerNear() || !SagaInput.InteractDown) return;
        VillainCombat combat = VillainCombat.Instance;
        if (combat == null) return;
        if (combat.Tinta < TintaCost)
        {
            SagaFeedback.Toast("Tinta insuficiente para reescrever (" +
                Mathf.FloorToInt(combat.Tinta) + "/" + TintaCost +
                "). Acerte golpes para encher.", 2.8f);
            SagaAudio.Block();
            return;
        }
        combat.SetTinta(combat.Tinta - TintaCost);
        done = true;
        label.text = After;
        label.color = new Color(0.85f, 0.2f, 0.75f);
        SagaAudio.Ult();
        SimpleVFX.Burst(transform.position, new Color(0.7f, 0.35f, 1f), 26);
        SimpleVFX.SpawnRing(transform.position, new Color(0.7f, 0.35f, 1f, 0.9f), 3.2f);
        ApplyEffect();
    }

    void ApplyEffect()
    {
        switch (Effect)
        {
            case 0: // FECHADO -> ABERTO: bau abre com fragmentos.
                SagaStory.Play(null,
                    SagaStory.L(SagaStory.Speaker.Narrador,
                        "O bau estava FECHADO! Estava escrito FECHADO!"),
                    SagaStory.L(SagaStory.Speaker.Vilao,
                        "Estava. Reescrevi: ABERTO. Obrigado pelos fragmentos."));
                if (Target != null)
                {
                    moveFrom = Target.transform.position;
                    moveT = 0f;
                }
                for (int i = 0; i < 3; i++)
                {
                    GameObject g = SagaVisuals.Prop("Fragmento",
                        transform.position + new Vector3(-1.6f + i * 1.6f, -0.6f, 1.8f),
                        0f, 0.9f);
                    if (g != null) g.AddComponent<InkPickup>();
                }
                break;
            case 1: // PESADO -> LEVE: estante desliza e libera a alcova.
                SagaStory.Play(null,
                    SagaStory.L(SagaStory.Speaker.Narrador,
                        "Essa estante pesa toneladas! Ninguem move ela!"),
                    SagaStory.L(SagaStory.Speaker.Vilao,
                        "Pesava. Agora a palavra e LEVE. Com licenca."));
                if (Target != null)
                {
                    moveFrom = Target.transform.position;
                    moveT = 0f;
                }
                break;
            case 2: // SILENCIO -> BARULHO: Revisores distraidos.
                SagaStory.Play(null,
                    SagaStory.L(SagaStory.Speaker.Narrador,
                        "SILENCIO na biblioteca! E a regra numero um!"),
                    SagaStory.L(SagaStory.Speaker.Vilao,
                        "Regra reescrita: BARULHO. Revisores, olhem pra ca!"));
                foreach (Enemy e in Enemy.All)
                    if (e != null && e.IsAlive) e.ApplySlow(0.12f, 6f);
                SimpleVFX.SpawnRing(transform.position,
                    new Color(1f, 0.75f, 0.3f, 0.9f), 14f, 0.9f);
                SagaFeedback.Toast("Os Revisores estao distraidos por 6s!", 3f);
                break;
            default: // FRACO -> FORTE: buff de dano temporario.
                SagaStory.Play(null,
                    SagaStory.L(SagaStory.Speaker.Narrador,
                        "Voce e o vilao FRACO dessa historia! Sempre foi!"),
                    SagaStory.L(SagaStory.Speaker.Vilao,
                        "Era. Agora leia de novo: FORTE."));
                VillainCombat combat = VillainCombat.Instance;
                if (combat != null)
                {
                    combat.DamageMultiplier = 2f;
                    var timer = gameObject.AddComponent<RewriteBuffTimer>();
                    timer.Combat = combat;
                }
                SagaFeedback.Toast("Dano x2 por 12 segundos!", 3f);
                break;
        }
    }

    void OnGUI()
    {
        if (done || !PlayerNear() || !SagaFlow.Playing) return;
        VillainCombat combat = VillainCombat.Instance;
        string tinta = combat == null ? "" :
            " (" + Mathf.FloorToInt(combat.Tinta) + "/" + TintaCost + " de Tinta)";
        string prompt = "[T] Reescrever \"" + Before + "\" -> \"" + After + "\"" + tinta;
        var style = new GUIStyle(GUI.skin.label)
        {
            fontSize = 20,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        float w = 620f;
        Color old = GUI.color;
        GUI.color = new Color(0.08f, 0.05f, 0.14f, 0.82f);
        GUI.DrawTexture(new Rect((Screen.width - w) / 2f, Screen.height - 150f, w, 42f),
            Texture2D.whiteTexture);
        GUI.color = new Color(1f, 0.9f, 0.6f);
        GUI.Label(new Rect((Screen.width - w) / 2f, Screen.height - 144f, w, 34f),
            prompt, style);
        GUI.color = old;
    }
}

public class RewriteBuffTimer : MonoBehaviour
{
    public VillainCombat Combat;
    float left = 12f;
    void Update()
    {
        left -= Time.deltaTime;
        if (left <= 0f)
        {
            if (Combat != null && Combat.DamageMultiplier > 1.5f)
                Combat.DamageMultiplier = 1f;
            Destroy(this);
        }
    }
}

public static class SagaGameplay
{
    /// <summary>Chamado pelo bootstrap apos construir o capitulo.</summary>
    public static void SpawnChapterExtras(int chapter)
    {
        SagaPages.SpawnForChapter(chapter);
        if (chapter != 4) return;

        // Bau fechado na alcova leste (FECHADO -> ABERTO).
        GameObject chest = Box("BauFechado", new Vector3(9f, 0.55f, -2f),
            new Vector3(1.7f, 1.1f, 1.1f), SagaTextures.Kind.Wood,
            new Color(0.75f, 0.55f, 0.35f));
        GameObject lid = Box("BauTampa", new Vector3(9f, 1.25f, -2f),
            new Vector3(1.8f, 0.35f, 1.2f), SagaTextures.Kind.Wood,
            new Color(0.55f, 0.38f, 0.22f));
        Word("FECHADO", "ABERTO", 0, new Vector3(8f, 2.4f, -2f),
            lid, new Vector3(9f, 2.1f, -2.9f));

        // Estante pesada bloqueando a alcova oeste (PESADO -> LEVE).
        GameObject shelf = Box("EstantePesada", new Vector3(-9f, 2.1f, 10f),
            new Vector3(1.0f, 4.2f, 5.4f), SagaTextures.Kind.Wood, Color.white);
        Word("PESADO", "LEVE", 1, new Vector3(-7.2f, 2.4f, 10f),
            shelf, new Vector3(-9f, 2.1f, 16.5f));

        Word("SILENCIO", "BARULHO", 2, new Vector3(7.5f, 2.4f, 18f), null, Vector3.zero);
        Word("FRACO", "FORTE", 3, new Vector3(-7.5f, 2.4f, 24f), null, Vector3.zero);
    }

    static GameObject Box(string name, Vector3 pos, Vector3 scale,
        SagaTextures.Kind tex, Color tint)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = scale;
        SagaTextures.Apply(go, tex, tint, 1.5f);
        return go;
    }

    static void Word(string before, string after, int effect, Vector3 pos,
        GameObject target, Vector3 openPos)
    {
        var go = new GameObject("Palavra_" + before);
        go.transform.position = pos;
        var w = go.AddComponent<RewriteWord>();
        w.Before = before;
        w.After = after;
        w.Effect = effect;
        w.Target = target;
        w.TargetOpenPos = openPos;
    }
}
