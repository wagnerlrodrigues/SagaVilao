using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Narrativa do Saga: Vilao. Caixa de dialogo estilo pagina de livro
/// (nome + retrato + texto com efeito maquina de escrever e voz
/// procedural por personagem), objetivo sempre visivel no HUD e
/// marcador dourado no mundo apontando o destino — o jogador nunca
/// fica sem saber o que fazer.
/// Avancar: Enter / clique / botao A. Pular: Esc / Start (B no pad).
/// Durante o dialogo o jogo congela (timeScale 0).
/// </summary>
public class SagaStory : MonoBehaviour
{
    public enum Speaker { Narrador, Vilao, Heroi, Guarda, Aldeao, Editora, Guardiao, Campeao }

    public struct Line
    {
        public Speaker Who;
        public string Text;
        public Line(Speaker who, string text) { Who = who; Text = text; }
    }

    public static SagaStory Instance { get; private set; }
    public static bool Active { get { return Instance != null && Instance.queue.Count > 0; } }

    readonly Queue<Line> queue = new Queue<Line>();
    float charsShown;
    int lastBlipChar;
    System.Action onDone;
    Texture2D brasaoVilao, brasaoHeroi, logo;

    // ---- Objetivo atual (HUD + marcador no mundo) ----
    public static string ObjectiveText = "";
    public static Vector3 ObjectiveTarget;
    public static bool HasObjectiveTarget;
    GameObject marker;
    GameObject markerRing;

    public static void SetObjective(string text, Vector3 target)
    {
        ObjectiveText = text;
        ObjectiveTarget = target;
        HasObjectiveTarget = true;
    }
    public static void SetObjective(string text)
    {
        ObjectiveText = text;
        HasObjectiveTarget = false;
    }
    public static void ClearObjective()
    {
        ObjectiveText = "";
        HasObjectiveTarget = false;
    }

    void Awake()
    {
        Instance = this;
        brasaoVilao = SagaIcons.Get("brasao-vilao");
        brasaoHeroi = SagaIcons.Get("brasao-heroi");
        logo = SagaIcons.Get("logo-saga-vilao");
        // Marcador: diamante dourado flutuante + anel no chao.
        marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
        marker.name = "MarcadorObjetivo";
        Object.Destroy(marker.GetComponent<Collider>());
        marker.transform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
        marker.GetComponent<Renderer>().material =
            SimpleVFX.OpaqueMat(new Color(1f, 0.82f, 0.25f));
        marker.SetActive(false);
        markerRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        markerRing.name = "MarcadorAnel";
        Object.Destroy(markerRing.GetComponent<Collider>());
        markerRing.transform.localScale = new Vector3(2.6f, 0.06f, 2.6f);
        markerRing.GetComponent<Renderer>().material =
            SimpleVFX.OpaqueMat(new Color(1f, 0.82f, 0.25f));
        markerRing.SetActive(false);
    }

    // ---------------- API de dialogo ----------------
    public static void Play(System.Action done, params Line[] lines)
    {
        if (Instance == null || lines == null || lines.Length == 0)
        {
            if (done != null) done();
            return;
        }
        Instance.onDone = done;
        foreach (Line l in lines) Instance.queue.Enqueue(l);
        Instance.charsShown = 0f;
        Instance.lastBlipChar = 0;
        if (SagaFlow.Playing) Time.timeScale = 0f;
    }

    /// <summary>Toca a sequencia so na primeira vez (persiste).</summary>
    public static void PlayOnce(string key, System.Action done, params Line[] lines)
    {
        if (PlayerPrefs.GetInt("saga_story_" + key, 0) == 1)
        {
            if (done != null) done();
            return;
        }
        PlayerPrefs.SetInt("saga_story_" + key, 1);
        PlayerPrefs.Save();
        Play(done, lines);
    }

    public static Line L(Speaker who, string text) { return new Line(who, text); }

    void Finish()
    {
        queue.Clear();
        if (SagaFlow.Playing) Time.timeScale = 1f;
        System.Action d = onDone;
        onDone = null;
        if (d != null) d();
    }

    void Update()
    {
        // Marcador do objetivo pulsa e gira sobre o destino.
        bool show = HasObjectiveTarget && SagaFlow.Playing;
        if (marker != null)
        {
            marker.SetActive(show);
            markerRing.SetActive(show);
            if (show)
            {
                float bob = Mathf.Sin(Time.unscaledTime * 3.2f) * 0.35f;
                marker.transform.position = ObjectiveTarget + Vector3.up * (3.1f + bob);
                marker.transform.rotation = Quaternion.Euler(45f, Time.unscaledTime * 90f, 45f);
                markerRing.transform.position = ObjectiveTarget + Vector3.up * 0.08f;
                float s = 2.6f + Mathf.Sin(Time.unscaledTime * 3.2f) * 0.35f;
                markerRing.transform.localScale = new Vector3(s, 0.06f, s);
            }
        }

        if (!Active) return;
        Line cur = queue.Peek();
        // Maquina de escrever + voz procedural acompanhando.
        if (charsShown < cur.Text.Length)
        {
            charsShown += Time.unscaledDeltaTime * 46f;
            int shown = Mathf.Min(cur.Text.Length, (int)charsShown);
            if (shown >= lastBlipChar + 3 && shown < cur.Text.Length &&
                cur.Text[shown] != ' ')
            {
                lastBlipChar = shown;
                SagaAudio.VoiceBlip((int)cur.Who);
            }
        }
        bool advance = SagaInput.ConfirmDown || Input.GetMouseButtonDown(0);
        bool skip = Input.GetKeyDown(KeyCode.Escape) ||
                    Input.GetKeyDown(KeyCode.JoystickButton7) ||
                    Input.GetKeyDown(KeyCode.JoystickButton1);
        if (skip) { Finish(); return; }
        if (advance)
        {
            if (charsShown < cur.Text.Length)
            {
                charsShown = cur.Text.Length; // primeiro toque completa a fala
            }
            else
            {
                queue.Dequeue();
                charsShown = 0f;
                lastBlipChar = 0;
                SagaAudio.Ui();
                if (queue.Count == 0) Finish();
            }
        }
    }

    static string SpeakerName(Speaker s)
    {
        switch (s)
        {
            case Speaker.Narrador: return "NARRADOR";
            case Speaker.Vilao: return "VILAO";
            case Speaker.Heroi: return "HEROI";
            case Speaker.Guarda: return "GUARDA";
            case Speaker.Aldeao: return "ALDEAO";
            case Speaker.Editora: return "EDITORA-CHEFE";
            case Speaker.Guardiao: return "GUARDIAO DO ATALHO";
            case Speaker.Campeao: return "CAMPEAO";
            default: return "?";
        }
    }

    static Color SpeakerColor(Speaker s)
    {
        switch (s)
        {
            case Speaker.Narrador: return new Color(0.45f, 0.32f, 0.16f);
            case Speaker.Vilao: return new Color(0.48f, 0.16f, 0.78f);
            case Speaker.Heroi: return new Color(0.16f, 0.42f, 0.9f);
            case Speaker.Guarda: return new Color(0.25f, 0.38f, 0.72f);
            case Speaker.Aldeao: return new Color(0.72f, 0.45f, 0.18f);
            case Speaker.Editora: return new Color(0.72f, 0.16f, 0.3f);
            case Speaker.Guardiao: return new Color(0.16f, 0.55f, 0.38f);
            case Speaker.Campeao: return new Color(0.85f, 0.62f, 0.12f);
            default: return Color.black;
        }
    }

    void OnGUI()
    {
        if (!SagaFlow.Playing) return;

        // ---- Objetivo sempre visivel (topo direito) ----
        if (ObjectiveText.Length > 0 && !Active)
        {
            float ow = 430f;
            Rect or = new Rect(Screen.width - ow - 14f, 12f, ow, 58f);
            Color old = GUI.color;
            GUI.color = new Color(0.1f, 0.06f, 0.18f, 0.82f);
            GUI.DrawTexture(or, Texture2D.whiteTexture);
            GUI.color = new Color(1f, 0.82f, 0.25f, 0.95f);
            GUI.DrawTexture(new Rect(or.x, or.y, ow, 3f), Texture2D.whiteTexture);
            GUI.color = Color.white;
            var title = new GUIStyle(GUI.skin.label)
            { fontSize = 14, fontStyle = FontStyle.Bold };
            title.normal.textColor = new Color(1f, 0.85f, 0.4f);
            GUI.Label(new Rect(or.x + 14f, or.y + 5f, ow - 28f, 20f), "OBJETIVO", title);
            var body = new GUIStyle(GUI.skin.label)
            { fontSize = 17, fontStyle = FontStyle.Bold, wordWrap = true };
            string extra = "";
            VillainController p = VillainController.Instance;
            if (HasObjectiveTarget && p != null)
            {
                float d = Vector3.Distance(p.transform.position, ObjectiveTarget);
                extra = "  (" + Mathf.RoundToInt(d) + "m - siga o diamante dourado)";
            }
            GUI.Label(new Rect(or.x + 14f, or.y + 24f, ow - 28f, 32f),
                ObjectiveText + extra, body);
            GUI.color = old;
        }

        if (!Active) return;
        Line cur = queue.Peek();
        float w = Mathf.Min(920f, Screen.width - 60f);
        float h = 168f;
        Rect box = new Rect((Screen.width - w) / 2f, Screen.height - h - 26f, w, h);
        Color oldC = GUI.color;
        // Pagina de pergaminho com borda roxa de tinta.
        GUI.color = new Color(0.16f, 0.08f, 0.28f, 0.96f);
        GUI.DrawTexture(new Rect(box.x - 5f, box.y - 5f, w + 10f, h + 10f),
            Texture2D.whiteTexture);
        GUI.color = new Color(0.98f, 0.93f, 0.8f, 0.98f);
        GUI.DrawTexture(box, Texture2D.whiteTexture);
        GUI.color = oldC;

        // Retrato / brasao.
        Texture2D portrait = cur.Who == Speaker.Vilao ? brasaoVilao
            : cur.Who == Speaker.Heroi ? brasaoHeroi : logo;
        if (portrait != null)
            GUI.DrawTexture(new Rect(box.x + 18f, box.y + 20f, 104f, 104f), portrait);
        else
        {
            GUI.color = SpeakerColor(cur.Who);
            GUI.DrawTexture(new Rect(box.x + 18f, box.y + 20f, 104f, 104f),
                Texture2D.whiteTexture);
            GUI.color = oldC;
        }

        var nameStyle = new GUIStyle(GUI.skin.label)
        { fontSize = 21, fontStyle = FontStyle.Bold };
        nameStyle.normal.textColor = SpeakerColor(cur.Who);
        GUI.Label(new Rect(box.x + 142f, box.y + 14f, w - 170f, 30f),
            SpeakerName(cur.Who), nameStyle);

        var textStyle = new GUIStyle(GUI.skin.label)
        { fontSize = 23, wordWrap = true };
        textStyle.normal.textColor = new Color(0.16f, 0.1f, 0.2f);
        int shown = Mathf.Min(cur.Text.Length, (int)charsShown);
        GUI.Label(new Rect(box.x + 142f, box.y + 50f, w - 172f, 92f),
            cur.Text.Substring(0, shown), textStyle);

        var hint = new GUIStyle(GUI.skin.label)
        { fontSize = 15, alignment = TextAnchor.MiddleRight };
        hint.normal.textColor = new Color(0.45f, 0.35f, 0.55f);
        GUI.Label(new Rect(box.x + w - 430f, box.y + h - 32f, 404f, 24f),
            shown >= cur.Text.Length
                ? "Enter / clique / A: continuar    Esc: pular"
                : "Enter: completar a fala    Esc: pular", hint);
    }
}
