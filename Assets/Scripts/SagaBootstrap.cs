using UnityEngine;

/// <summary>
/// Monta a arena de teste do Marco 0 ao apertar Play: Arena, Vilao
/// (Body + SwordPivot), camera isometrica, luz, HUD e inimigos.
/// Assim a cena nao depende de montagem manual no Editor.
/// Se ja existir um objeto "Vilao" na cena, nao faz nada.
/// </summary>
public class SagaBootstrap : MonoBehaviour
{
    void Awake()
    {
        if (GameObject.Find("Vilao") != null) return;
        bool chapter = SagaMode.IsChapter;
        if (SagaMode.Current == 4) Chapter45.BuildLibrary();
        else if (SagaMode.Current == 5) Chapter45.BuildCastle();
        else if (SagaMode.Current == 3) Chapter3.BuildTournament();
        else if (SagaMode.Current == 2) Chapter2.BuildForest();
        else if (chapter) Chapter1.BuildVillage(); else BuildArena();
        GameObject vilao = BuildVillain();
        if (chapter)
        {
            vilao.transform.position = SagaMode.Current == 2
                ? new Vector3(0f, 0.05f, 0f)
                : SagaMode.Current == 3 ? new Vector3(0f, 0.05f, -7f)
                : SagaMode.Current >= 4 ? new Vector3(0f, 0.05f, -16f)
                : new Vector3(0f, 0.05f, -24f);
            if (SagaMode.Current >= 4)
            {
                var obj = gameObject.AddComponent<Chapter45Objective>();
                obj.Mode = SagaMode.Current;
            }
            else if (SagaMode.Current == 3) gameObject.AddComponent<TournamentObjective>();
            else if (SagaMode.Current == 2) gameObject.AddComponent<GuardianObjective>();
            else gameObject.AddComponent<ChapterObjective>();
        }
        else BuildHero();
        vilao.AddComponent<SagaSquash>();
        // Fill suave no Vilao: costas legiveis contra grama clara.
        {
            var fillGo = new GameObject("VilaoFill");
            fillGo.transform.SetParent(vilao.transform, false);
            fillGo.transform.localPosition = new Vector3(0f, 3.2f, -2.2f);
            var fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Point;
            fill.color = new Color(0.85f, 0.7f, 1f);
            fill.intensity = 0.55f;
            fill.range = 6f;
            foreach (Renderer r in vilao.GetComponentsInChildren<Renderer>())
                if (r.sharedMaterial != null && r.sharedMaterial.HasProperty("_RimStrength"))
                    r.sharedMaterial.SetFloat("_RimStrength", 0.55f);
        }
        SagaTextures.AddOutline(vilao, new Color(0.13f, 0.07f, 0.19f), 0.022f);
        GameObject heroGo = GameObject.Find("Heroi");
        if (heroGo != null)
            SagaTextures.AddOutline(heroGo, new Color(0.06f, 0.12f, 0.21f), 0.018f);
        BuildCameraAndLight(vilao.transform);
        if (Camera.main != null && Camera.main.GetComponent<SagaPost>() == null) Camera.main.gameObject.AddComponent<SagaPost>();
        SagaVisuals.ApplyChapterPalette(SagaMode.Current);
        if (chapter) SagaGameplay.SpawnChapterExtras(SagaMode.Current);
        if (SagaMode.Current == 1) SagaVisuals.ScatterVillageProps(); else if (!chapter) SagaVisuals.ScatterArenaProps();
        gameObject.AddComponent<SagaFeedback>();
        gameObject.AddComponent<DustMotes>();
        gameObject.AddComponent<SagaAudio>();
        gameObject.AddComponent<DamageNumbers>();
        gameObject.AddComponent<SagaFlow>();
        gameObject.AddComponent<SagaStory>();
        SagaSkins.Init(vilao);
        if (!chapter) { ApplyArenaEvolution(); BuildLockIndicator(); }
        SagaProgress.Load();
        gameObject.AddComponent<TestHUD>();
        // Narrativa: prologo na primeira vez; intro de capitulo na
        // entrada; no duelo, o retorno do Heroi anuncia a habilidade.
        if (SagaMode.IsChapter)
            SagaScript.ChapterIntro(SagaMode.Current, null);
        else if (PlayerPrefs.GetInt("saga_story_prologo", 0) == 0 && SagaFlow.Playing)
            SagaScript.Prologue(null);
    }

    /// <summary>Arena evolui com o nivel do Heroi (Gemini): ceu/neblina/luz.</summary>
    public static void ApplyArenaEvolution()
    {
        SagaProgress.Load();
        int lv = SagaProgress.HeroLevel;
        Color sky, fog;
        float ambient;
        if (lv <= 2)      { sky = new Color(0.66f, 0.85f, 0.92f); fog = new Color(0.96f, 0.9f, 0.8f); ambient = 1f; }
        else if (lv <= 4) { sky = new Color(0.96f, 0.78f, 0.61f); fog = new Color(0.91f, 0.84f, 0.77f); ambient = 0.92f; }
        else if (lv <= 6) { sky = new Color(0.29f, 0.2f, 0.4f);   fog = new Color(0.18f, 0.14f, 0.28f); ambient = 0.8f; }
        else if (lv <= 8) { sky = new Color(0.12f, 0.11f, 0.23f); fog = new Color(0.18f, 0.14f, 0.28f); ambient = 0.68f; }
        else if (lv == 9) { sky = new Color(0.17f, 0.06f, 0.18f); fog = new Color(0.1f, 0.05f, 0.14f); ambient = 0.58f; }
        else              { sky = new Color(0.04f, 0.02f, 0.07f); fog = new Color(0.1f, 0.05f, 0.14f); ambient = 0.5f; }
        if (Camera.main != null) Camera.main.backgroundColor = sky;
        RenderSettings.fog = true;
        RenderSettings.fogColor = fog;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.008f + lv * 0.0009f;
        RenderSettings.ambientLight = new Color(ambient, ambient, ambient * 1.02f);
    }

    static GameObject Primitive(PrimitiveType type, string name, Transform parent,
        Vector3 pos, Vector3 scale, Color color,
        SagaTextures.Kind? texture = null, float tiling = 1f)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        if (parent != null) go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        if (texture.HasValue)
            SagaTextures.Apply(go, texture.Value, color, tiling);
        else
            go.GetComponent<Renderer>().material = SimpleVFX.OpaqueMat(color);
        return go;
    }

    void BuildArena()
    {
        // Chao externo infinito de conto: a arena nao flutua no vazio.
        GameObject outer = Primitive(PrimitiveType.Cube, "ChaoExterno", null,
            new Vector3(0f, -0.85f, 0f), new Vector3(180f, 0.6f, 180f),
            new Color(0.92f, 0.86f, 0.68f), SagaTextures.Kind.Paper, 26f);
        Destroy(outer.GetComponent<Collider>());
        // Colinas distantes de papel.
        for (int i = 0; i < 7; i++)
        {
            float a = i * Mathf.PI * 2f / 7f + 0.3f;
            GameObject hill = Primitive(PrimitiveType.Sphere, "Colina" + i, null,
                new Vector3(Mathf.Cos(a) * 52f, -3.5f, Mathf.Sin(a) * 52f),
                new Vector3(30f, 11f, 24f),
                new Color(0.62f, 0.78f, 0.58f), SagaTextures.Kind.Leaf, 6f);
            Destroy(hill.GetComponent<Collider>());
        }
        // Chao da arena (topo em y=0). Nome exato "Arena": o especial
        // muda a cor deste objeto durante a transformacao.
        Primitive(PrimitiveType.Cube, "Arena", null,
            new Vector3(0f, -0.25f, 0f), new Vector3(26f, 0.5f, 26f),
            Color.white, SagaTextures.Kind.Grass, 9f);
        // Circulo central de pedra do duelo.
        GameObject centro = Primitive(PrimitiveType.Cylinder, "CentroDuelo", null,
            new Vector3(0f, 0.03f, 0f), new Vector3(9f, 0.06f, 9f),
            Color.white, SagaTextures.Kind.Cobble, 3f);
        Destroy(centro.GetComponent<Collider>());
        GameObject pagina = Primitive(PrimitiveType.Cube, "PaginaCentral", null,
            new Vector3(0f, 0.09f, 0f), new Vector3(5.4f, 0.04f, 7.2f),
            new Color(1.25f, 1.18f, 1.02f), SagaTextures.Kind.Paper, 1f);
        Destroy(pagina.GetComponent<Collider>());

        // Bordas baixas.
        Color border = Color.white;
        Primitive(PrimitiveType.Cube, "BordaN", null, new Vector3(0f, 0.3f, 12.6f), new Vector3(26f, 0.6f, 0.6f), border, SagaTextures.Kind.Wood, 6f);
        Primitive(PrimitiveType.Cube, "BordaS", null, new Vector3(0f, 0.3f, -12.6f), new Vector3(26f, 0.6f, 0.6f), border, SagaTextures.Kind.Wood, 6f);
        Primitive(PrimitiveType.Cube, "BordaL", null, new Vector3(12.6f, 0.3f, 0f), new Vector3(0.6f, 0.6f, 26f), border, SagaTextures.Kind.Wood, 6f);
        Primitive(PrimitiveType.Cube, "BordaO", null, new Vector3(-12.6f, 0.3f, 0f), new Vector3(0.6f, 0.6f, 26f), border, SagaTextures.Kind.Wood, 6f);

        // Obstaculos que importam para posicionamento/cone.
        Color crate = Color.white;
        Primitive(PrimitiveType.Cube, "Caixa1", null, new Vector3(-4f, 0.6f, 3f), new Vector3(1.2f, 1.2f, 1.2f), crate, SagaTextures.Kind.Wood, 1f);
        Primitive(PrimitiveType.Cube, "Caixa2", null, new Vector3(4.5f, 0.6f, -2f), new Vector3(1.2f, 1.2f, 1.2f), crate, SagaTextures.Kind.Wood, 1f);
        Primitive(PrimitiveType.Cylinder, "Pilar1", null, new Vector3(0f, 1f, 6f), new Vector3(1f, 2f, 1f),
            Color.white, SagaTextures.Kind.Stone, 2f);

        // Decoracao cartoon fora da area de luta.
        for (int i = 0; i < 8; i++)
        {
            float angle = i * Mathf.PI * 2f / 8f;
            Vector3 pos = new Vector3(Mathf.Cos(angle) * 16f, 0f, Mathf.Sin(angle) * 16f);
            Primitive(PrimitiveType.Cylinder, "Tronco" + i, null,
                pos + Vector3.up * 0.8f, new Vector3(0.4f, 1.6f, 0.4f),
                new Color(0.75f, 0.6f, 0.45f), SagaTextures.Kind.Wood, 2f);
            Primitive(PrimitiveType.Sphere, "Copa" + i, null,
                pos + Vector3.up * 2.4f, new Vector3(1.9f, 1.9f, 1.9f),
                Color.white, SagaTextures.Kind.Leaf, 2f);
            Primitive(PrimitiveType.Sphere, "Copa2_" + i, null,
                pos + new Vector3(0.7f, 3.1f, 0.3f), new Vector3(1.3f, 1.3f, 1.3f),
                Color.white, SagaTextures.Kind.Leaf, 2f);
        }
        BuildAmbience();
    }

    void BuildAmbience()
    {
        // Tochas nos cantos com luz tremulante.
        Vector3[] corners = {
            new Vector3(-11f, 0f, -11f), new Vector3(11f, 0f, -11f),
            new Vector3(-11f, 0f, 11f), new Vector3(11f, 0f, 11f) };
        for (int i = 0; i < corners.Length; i++)
        {
            Primitive(PrimitiveType.Cylinder, "TochaPoste" + i, null,
                corners[i] + Vector3.up * 1.1f, new Vector3(0.16f, 2.2f, 0.16f),
                new Color(0.6f, 0.45f, 0.3f), SagaTextures.Kind.Wood, 1f);
            GameObject flame = Primitive(PrimitiveType.Sphere, "TochaChama" + i, null,
                corners[i] + Vector3.up * 2.45f, new Vector3(0.34f, 0.55f, 0.34f),
                new Color(1f, 0.62f, 0.2f));
            Destroy(flame.GetComponent<Collider>());
            var lightGo = new GameObject("TochaLuz" + i);
            lightGo.transform.position = corners[i] + Vector3.up * 2.6f;
            Light l = lightGo.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1f, 0.72f, 0.42f);
            l.intensity = 1.15f;
            l.range = 9f;
            TorchFlicker flicker = flame.AddComponent<TorchFlicker>();
            flicker.FlameLight = l;
            flicker.Flame = flame.transform;
        }

        // Estandartes roxo (Vilao) e azul (Heroi) balancando.
        BuildBanner(new Vector3(-8.5f, 0f, -11.6f), new Color(0.45f, 0.2f, 0.75f), "EstandarteVilao");
        BuildBanner(new Vector3(8.5f, 0f, 11.6f), new Color(0.25f, 0.45f, 0.95f), "EstandarteHeroi");

        // Paginas flutuando: o livro esta vivo.
        for (int i = 0; i < 10; i++)
        {
            GameObject page = Primitive(PrimitiveType.Cube, "PaginaVoadora" + i, null,
                Vector3.up * 2.4f, new Vector3(0.55f, 0.03f, 0.75f),
                Color.white, SagaTextures.Kind.Paper, 1f);
            Destroy(page.GetComponent<Collider>());
            FloatingPage fp = page.AddComponent<FloatingPage>();
            fp.Height = 2f + (i % 4) * 0.7f;
            fp.Radius = 7.5f + (i % 3) * 2.2f;
            fp.Speed = (i % 2 == 0 ? 1f : -1f) * (0.08f + i * 0.012f);
        }

        // Flores e pedras espalhadas.
        var rng = new System.Random(42);
        Color[] flowerColors = {
            new Color(1f, 0.55f, 0.7f), new Color(1f, 0.85f, 0.35f),
            new Color(0.8f, 0.6f, 1f), Color.white };
        for (int i = 0; i < 46; i++)
        {
            float fx = (float)(rng.NextDouble() * 23.0 - 11.5);
            float fz = (float)(rng.NextDouble() * 23.0 - 11.5);
            if (Mathf.Abs(fx) < 5f && Mathf.Abs(fz) < 5f) continue;
            GameObject f = Primitive(PrimitiveType.Sphere, "Flor" + i, null,
                new Vector3(fx, 0.16f, fz), new Vector3(0.2f, 0.2f, 0.2f),
                flowerColors[i % flowerColors.Length]);
            Destroy(f.GetComponent<Collider>());
        }
        for (int i = 0; i < 12; i++)
        {
            float rx = (float)(rng.NextDouble() * 24.0 - 12.0);
            float rz = (float)(rng.NextDouble() * 24.0 - 12.0);
            if (Mathf.Abs(rx) < 5.5f && Mathf.Abs(rz) < 5.5f) continue;
            float sc = 0.35f + (float)rng.NextDouble() * 0.55f;
            Primitive(PrimitiveType.Sphere, "Pedra" + i, null,
                new Vector3(rx, sc * 0.32f, rz), new Vector3(sc, sc * 0.65f, sc),
                Color.white, SagaTextures.Kind.Stone, 1f);
        }

        // Nuvens cartoon ao fundo.
        for (int i = 0; i < 6; i++)
        {
            float angle = i * Mathf.PI * 2f / 6f + 0.4f;
            Vector3 pos = new Vector3(Mathf.Cos(angle) * 30f, 11f + (i % 3) * 2f,
                Mathf.Sin(angle) * 30f);
            for (int j = 0; j < 3; j++)
            {
                GameObject cloud = Primitive(PrimitiveType.Sphere, "Nuvem" + i + "_" + j, null,
                    pos + new Vector3(j * 1.7f - 1.7f, j % 2 * 0.5f, 0f),
                    new Vector3(3.2f, 1.5f, 2.2f), new Color(1f, 0.98f, 0.95f));
                Destroy(cloud.GetComponent<Collider>());
            }
        }

        // Casinha de conto de fadas ao fundo (parede, telhado, porta).
        Vector3 house = new Vector3(-19f, 0f, 14f);
        Primitive(PrimitiveType.Cube, "CasaParede", null, house + Vector3.up * 1.6f,
            new Vector3(4.4f, 3.2f, 3.6f), new Color(1f, 0.92f, 0.8f), SagaTextures.Kind.Wood, 2f);
        GameObject roof = Primitive(PrimitiveType.Cube, "CasaTelhado", null,
            house + Vector3.up * 3.9f, new Vector3(5.2f, 0.35f, 4.4f),
            Color.white, SagaTextures.Kind.Roof, 2f);
        roof.transform.localRotation = Quaternion.Euler(0f, 0f, 16f);
        Primitive(PrimitiveType.Cube, "CasaPorta", null,
            house + new Vector3(0f, 1.05f, -1.85f), new Vector3(1f, 2.1f, 0.12f),
            new Color(0.55f, 0.35f, 0.2f), SagaTextures.Kind.Wood, 1f);

        // Letras flutuantes do livro vivo.
        string letters = "SAGAVILAOEHROI";
        for (int i = 0; i < letters.Length; i++)
        {
            float a = i * Mathf.PI * 2f / letters.Length;
            var letterGo = new GameObject("Letra" + i);
            letterGo.transform.position = new Vector3(
                Mathf.Cos(a) * 14.5f, 3.4f + (i % 3) * 0.8f, Mathf.Sin(a) * 14.5f);
            TextMesh tm = letterGo.AddComponent<TextMesh>();
            tm.text = letters[i].ToString();
            tm.fontSize = 64;
            tm.characterSize = 0.14f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.color = i % 2 == 0
                ? new Color(0.55f, 0.32f, 0.9f) : new Color(0.95f, 0.75f, 0.3f);
            letterGo.AddComponent<FloatingLetter>();
        }

        // Pilhas de livros gigantes como cobertura/decoracao.
        BuildBookStack(new Vector3(-10.5f, 0f, 4f), 0.4f);
        BuildBookStack(new Vector3(10.5f, 0f, -5f), -0.3f);
        BuildBookStack(new Vector3(6f, 0f, 11f), 0.9f);

        // Tinteiro e pena gigantes num canto.
        Primitive(PrimitiveType.Cylinder, "Tinteiro", null,
            new Vector3(11f, 0.55f, 10.5f), new Vector3(1.5f, 1.1f, 1.5f),
            new Color(0.16f, 0.12f, 0.3f), SagaTextures.Kind.Metal, 1f);
        GameObject ink = Primitive(PrimitiveType.Cylinder, "TintaTopo", null,
            new Vector3(11f, 1.12f, 10.5f), new Vector3(1.25f, 0.06f, 1.25f),
            new Color(0.45f, 0.2f, 0.85f));
        Destroy(ink.GetComponent<Collider>());
        GameObject quill = Cone("Pena", null,
            new Vector3(11.5f, 1.1f, 10.2f), 0.42f, 2.6f,
            new Color(0.97f, 0.95f, 0.9f));
        quill.transform.localRotation = Quaternion.Euler(24f, 0f, -32f);
        quill.transform.localScale = new Vector3(1f, 1f, 0.35f);

        // Velas flutuantes com luz quente.
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.PI * 2f / 6f + 0.5f;
            Vector3 pos = new Vector3(Mathf.Cos(a) * 13f, 2.6f + (i % 2), Mathf.Sin(a) * 13f);
            GameObject candle = Primitive(PrimitiveType.Cylinder, "Vela" + i, null,
                pos, new Vector3(0.34f, 0.85f, 0.34f),
                new Color(0.98f, 0.93f, 0.82f), SagaTextures.Kind.Fabric, 1f);
            Destroy(candle.GetComponent<Collider>());
            candle.AddComponent<FloatingLetter>();
            GameObject flame = Primitive(PrimitiveType.Sphere, "VelaChama" + i, candle.transform,
                new Vector3(0f, 0.62f, 0f), new Vector3(0.24f, 0.4f, 0.24f),
                new Color(1f, 0.72f, 0.3f));
            Destroy(flame.GetComponent<Collider>());
        }

        // Pocas de tinta borbulhantes nas quinas (Gemini).
        Vector3[] inkCorners = {
            new Vector3(-12.5f, 0f, -12.5f), new Vector3(12.5f, 0f, -12.5f),
            new Vector3(-12.5f, 0f, 12.5f), new Vector3(12.5f, 0f, 12.5f) };
        foreach (Vector3 corner in inkCorners)
        {
            GameObject pool = Primitive(PrimitiveType.Cylinder, "PocaTinta", null,
                corner + Vector3.up * 0.06f, new Vector3(3.4f, 0.08f, 3.4f),
                new Color(0.1f, 0.07f, 0.18f));
            Destroy(pool.GetComponent<Collider>());
            pool.AddComponent<InkPool>();
        }

        // Fitilho/marca-paginas vermelho gigante ondulando.
        for (int i = 0; i < 9; i++)
        {
            GameObject seg = Primitive(PrimitiveType.Cube, "Fitilho" + i, null,
                new Vector3(-15.5f + i * 0.15f, 5.2f - i * 0.55f, -14.5f - i * 0.4f),
                new Vector3(1.1f, 0.7f, 0.06f),
                new Color(0.72f, 0.2f, 0.2f), SagaTextures.Kind.Fabric, 1f);
            Destroy(seg.GetComponent<Collider>());
            BannerWave wave = seg.AddComponent<BannerWave>();
            wave.Phase = i * 0.55f;
        }

        // Arcos de paginas nas entradas da arena.
        BuildPageArch(new Vector3(0f, 0f, -13.4f), 0f);
        BuildPageArch(new Vector3(0f, 0f, 13.4f), 180f);
    }

    void BuildBookStack(Vector3 pos, float yaw)
    {
        Color[] covers = {
            new Color(0.55f, 0.25f, 0.75f), new Color(0.25f, 0.45f, 0.9f),
            new Color(0.85f, 0.35f, 0.3f), new Color(0.3f, 0.65f, 0.45f) };
        float y = 0f;
        for (int i = 0; i < 4; i++)
        {
            float w = 2.5f - i * 0.32f;
            GameObject book = Primitive(PrimitiveType.Cube, "Livro" + i, null,
                pos + Vector3.up * (y + 0.3f), new Vector3(w, 0.6f, w * 0.78f),
                covers[i % covers.Length], SagaTextures.Kind.Fabric, 1f);
            book.transform.localRotation = Quaternion.Euler(0f, yaw * 57f + i * 13f, 0f);
            GameObject pages = Primitive(PrimitiveType.Cube, "LivroPaginas" + i, null,
                pos + Vector3.up * (y + 0.3f), new Vector3(w * 0.94f, 0.46f, w * 0.72f),
                Color.white, SagaTextures.Kind.Paper, 1f);
            pages.transform.localRotation = book.transform.localRotation;
            Destroy(pages.GetComponent<Collider>());
            y += 0.62f;
        }
    }

    void BuildPageArch(Vector3 pos, float yaw)
    {
        var arch = new GameObject("ArcoPaginas");
        arch.transform.position = pos;
        arch.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        for (int i = 0; i < 7; i++)
        {
            float t = i / 6f;
            float a = Mathf.Lerp(-72f, 72f, t) * Mathf.Deg2Rad;
            GameObject page = Primitive(PrimitiveType.Cube, "ArcoPagina" + i, arch.transform,
                new Vector3(Mathf.Sin(a) * 4.6f, Mathf.Cos(a) * 4.6f, 0f),
                new Vector3(1.5f, 2.1f, 0.08f),
                Color.white, SagaTextures.Kind.Paper, 1f);
            page.transform.localRotation = Quaternion.Euler(0f, 0f, -a * Mathf.Rad2Deg);
            Destroy(page.GetComponent<Collider>());
        }
    }

    void BuildLockIndicator()
    {
        GameObject ring = Primitive(PrimitiveType.Cylinder, "LockRing", null,
            Vector3.zero, new Vector3(1.7f, 0.05f, 1.7f),
            new Color(1f, 0.82f, 0.3f, 0.85f));
        Destroy(ring.GetComponent<Collider>());
        ring.GetComponent<Renderer>().material =
            new Material(Shader.Find("Sprites/Default")) { color = new Color(1f, 0.82f, 0.3f, 0.8f) };
        GameObject diamond = Primitive(PrimitiveType.Cube, "LockDiamond", null,
            Vector3.zero, new Vector3(0.3f, 0.3f, 0.3f),
            new Color(1f, 0.82f, 0.3f));
        Destroy(diamond.GetComponent<Collider>());
        LockIndicator indicator = gameObject.AddComponent<LockIndicator>();
        indicator.Ring = ring.transform;
        indicator.Diamond = diamond.transform;
    }

    void BuildBanner(Vector3 pos, Color color, string name)
    {
        Primitive(PrimitiveType.Cylinder, name + "Poste", null,
            pos + Vector3.up * 2.1f, new Vector3(0.14f, 4.2f, 0.14f),
            new Color(0.6f, 0.45f, 0.3f), SagaTextures.Kind.Wood, 1f);
        GameObject cloth = Primitive(PrimitiveType.Cube, name, null,
            pos + Vector3.up * 3.3f, new Vector3(1.25f, 1.9f, 0.06f),
            color, SagaTextures.Kind.Fabric, 1f);
        Destroy(cloth.GetComponent<Collider>());
        cloth.AddComponent<BannerWave>();
        Primitive(PrimitiveType.Sphere, name + "Topo", null,
            pos + Vector3.up * 4.3f, new Vector3(0.3f, 0.3f, 0.3f),
            new Color(1f, 0.82f, 0.35f), SagaTextures.Kind.Metal, 1f);
    }

    static GameObject Cone(string name, Transform parent, Vector3 pos,
        float radius, float height, Color color)
    {
        var go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        var mf = go.AddComponent<MeshFilter>();
        mf.mesh = ConeMesh(radius, height, 12);
        var mr = go.AddComponent<MeshRenderer>();
        mr.material = SimpleVFX.OpaqueMat(color);
        return go;
    }

    static Mesh ConeMesh(float radius, float height, int segments)
    {
        var mesh = new Mesh();
        var verts = new Vector3[segments + 2];
        verts[0] = new Vector3(0f, height, 0f);
        verts[1] = Vector3.zero;
        for (int i = 0; i < segments; i++)
        {
            float a = i * Mathf.PI * 2f / segments;
            verts[i + 2] = new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
        }
        var tris = new int[segments * 6];
        for (int i = 0; i < segments; i++)
        {
            int cur = i + 2;
            int next = (i + 1) % segments + 2;
            tris[i * 6] = 0; tris[i * 6 + 1] = next; tris[i * 6 + 2] = cur;
            tris[i * 6 + 3] = 1; tris[i * 6 + 4] = cur; tris[i * 6 + 5] = next;
        }
        mesh.vertices = verts;
        mesh.triangles = tris;
        mesh.RecalculateNormals();
        return mesh;
    }

    // ---------- Modelagem organica dos personagens ----------
    static Transform Pivot(string name, Transform parent, Vector3 pos)
    {
        var go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        return go.transform;
    }

    // Membro pendurado num pivo (ombro/quadril): capsula descendo + junta.
    static Transform Limb(string name, Transform parent, Vector3 pos,
        float length, float thickness, Color color, SagaTextures.Kind tex)
    {
        Transform pivot = Pivot(name, parent, pos);
        Primitive(PrimitiveType.Capsule, name + "Mesh", pivot,
            new Vector3(0f, -length * 0.5f, 0f),
            new Vector3(thickness, length * 0.62f, thickness),
            color, tex, 1f);
        Primitive(PrimitiveType.Sphere, name + "Joint", pivot,
            Vector3.zero, new Vector3(thickness * 1.15f, thickness * 1.15f, thickness * 1.15f),
            color, tex, 1f);
        return pivot;
    }

    static Mesh BladeMesh(float length, float width, float thickness)
    {
        // Lamina com secao em losango e ponta afiada.
        var mesh = new Mesh();
        float w = width * 0.5f, t = thickness * 0.5f;
        mesh.vertices = new Vector3[]
        {
            new Vector3(-w, 0f, 0f), new Vector3(0f, 0f, t),
            new Vector3(w, 0f, 0f), new Vector3(0f, 0f, -t),
            new Vector3(-w * 0.82f, length * 0.8f, 0f), new Vector3(0f, length * 0.8f, t * 0.8f),
            new Vector3(w * 0.82f, length * 0.8f, 0f), new Vector3(0f, length * 0.8f, -t * 0.8f),
            new Vector3(0f, length, 0f)
        };
        mesh.triangles = new int[]
        {
            0,1,5, 0,5,4, 1,2,6, 1,6,5, 2,3,7, 2,7,6, 3,0,4, 3,4,7,
            4,5,8, 5,6,8, 6,7,8, 7,4,8
        };
        mesh.RecalculateNormals();
        return mesh;
    }

    // Espada modelada: lamina, guarda, cabo e pomo com gema.
    static Transform BuildSword(Transform hand, float bladeLength,
        Color bladeColor, Color guardColor, Color gemColor,
        string modelName = null)
    {
        Transform pivot = Pivot("SwordPivot", hand, Vector3.zero);
        // Modelo do Blender (Assets/Resources/Models) tem prioridade;
        // sem o arquivo, cai para a espada procedural abaixo.
        if (!string.IsNullOrEmpty(modelName))
        {
            var prefab = Resources.Load<GameObject>("Models/" + modelName);
            if (prefab != null)
            {
                GameObject model = Object.Instantiate(prefab, pivot);
                model.name = "Blade";
                model.transform.localPosition = Vector3.zero;
                // FBX do Blender: lamina ao longo de -Z; gira para +Y
                // (convencao do pivot, igual a espada procedural).
                model.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                model.transform.localScale = new Vector3(1f, 1f, 1f);
                SagaTextures.ConvertToToon(model, 0.85f);
                pivot.localRotation = Quaternion.Euler(90f, 0f, 0f);
                return pivot;
            }
        }
        var blade = new GameObject("Blade");
        blade.transform.SetParent(pivot, false);
        blade.transform.localPosition = new Vector3(0f, 0.14f, 0f);
        blade.AddComponent<MeshFilter>().mesh =
            BladeMesh(bladeLength, bladeLength * 0.19f, bladeLength * 0.06f);
        blade.AddComponent<MeshRenderer>().material =
            SagaTextures.MaterialFor(SagaTextures.Kind.Metal, bladeColor, 1f);
        Primitive(PrimitiveType.Cube, "Guard", pivot,
            new Vector3(0f, 0.1f, 0f),
            new Vector3(bladeLength * 0.34f, 0.09f, 0.14f),
            guardColor, SagaTextures.Kind.Metal, 1f);
        Primitive(PrimitiveType.Cylinder, "Grip", pivot,
            new Vector3(0f, -0.08f, 0f), new Vector3(0.11f, 0.3f, 0.11f),
            new Color(0.3f, 0.19f, 0.12f), SagaTextures.Kind.Wood, 1f);
        Primitive(PrimitiveType.Sphere, "PommelGem", pivot,
            new Vector3(0f, -0.3f, 0f), new Vector3(0.17f, 0.17f, 0.17f), gemColor);
        // Espada aponta para frente (+Z) em repouso.
        pivot.localRotation = Quaternion.Euler(90f, 0f, 0f);
        return pivot;
    }

    GameObject BuildVillain()
    {
        // O VILAO MONSTRO: boss de ~3,4 m, bem maior que o Heroi.
        var vilao = new GameObject("Vilao");
        vilao.transform.position = new Vector3(0f, 0.05f, -6f);

        var cc = vilao.AddComponent<CharacterController>();
        cc.height = 3.1f; cc.radius = 0.62f; cc.center = new Vector3(0f, 1.55f, 0f);

        Color skin = new Color(0.48f, 0.26f, 0.78f);       // roxo monstro
        Color skinDark = new Color(0.34f, 0.16f, 0.58f);
        Color belly = new Color(0.82f, 0.68f, 0.95f);
        Color horn = new Color(0.93f, 0.89f, 0.8f);

        Transform body = Pivot("Body", vilao.transform, Vector3.zero);
        Transform hips = Pivot("Hips", body, new Vector3(0f, 1.28f, 0f));

        // Tronco massivo (primeiro renderer: flash de dano/telegrafia).
        Transform torso = Pivot("Torso", hips, new Vector3(0f, 0.15f, 0f));
        Primitive(PrimitiveType.Capsule, "TorsoMesh", torso,
            new Vector3(0f, 0.62f, 0f), new Vector3(1.5f, 1.05f, 1.18f),
            skin, SagaTextures.Kind.Fabric, 2f);
        Primitive(PrimitiveType.Sphere, "Belly", torso,
            new Vector3(0f, 0.42f, 0.34f), new Vector3(1.05f, 1.0f, 0.85f),
            belly, SagaTextures.Kind.Fabric, 2f);
        Primitive(PrimitiveType.Sphere, "ChestL", torso,
            new Vector3(-0.42f, 1.02f, 0.4f), new Vector3(0.72f, 0.62f, 0.55f),
            skinDark, SagaTextures.Kind.Fabric, 2f);
        Primitive(PrimitiveType.Sphere, "ChestR", torso,
            new Vector3(0.42f, 1.02f, 0.4f), new Vector3(0.72f, 0.62f, 0.55f),
            skinDark, SagaTextures.Kind.Fabric, 2f);
        // Espinhos nas costas.
        for (int i = 0; i < 4; i++)
        {
            GameObject spike = Cone("Spike" + i, torso,
                new Vector3(0f, 1.25f - i * 0.34f, -0.52f - i * 0.05f),
                0.15f, 0.48f - i * 0.05f, horn);
            spike.transform.localRotation = Quaternion.Euler(-38f, 0f, 0f);
        }
        // Cinto com fivela de olho.
        Primitive(PrimitiveType.Cylinder, "Cinto", torso,
            new Vector3(0f, 0.05f, 0f), new Vector3(1.32f, 0.24f, 1.1f),
            new Color(0.22f, 0.14f, 0.1f), SagaTextures.Kind.Wood, 1f);
        Primitive(PrimitiveType.Sphere, "Fivela", torso,
            new Vector3(0f, 0.05f, 0.58f), new Vector3(0.34f, 0.3f, 0.16f),
            new Color(1f, 0.8f, 0.3f), SagaTextures.Kind.Metal, 1f);

        // Cabeca monstruosa.
        Transform head = Pivot("Head", torso, new Vector3(0f, 1.62f, 0.05f));
        Primitive(PrimitiveType.Sphere, "HeadMesh", head,
            new Vector3(0f, 0.22f, 0f), new Vector3(1.02f, 0.92f, 0.95f),
            skin, SagaTextures.Kind.Fabric, 2f);
        Primitive(PrimitiveType.Sphere, "Jaw", head,
            new Vector3(0f, -0.08f, 0.28f), new Vector3(0.78f, 0.5f, 0.7f),
            skinDark, SagaTextures.Kind.Fabric, 2f);
        Primitive(PrimitiveType.Sphere, "Snout", head,
            new Vector3(0f, 0.12f, 0.44f), new Vector3(0.55f, 0.42f, 0.5f),
            belly, SagaTextures.Kind.Fabric, 2f);
        // Presas.
        for (int i = 0; i < 2; i++)
        {
            float sx = i == 0 ? -0.24f : 0.24f;
            GameObject fangUp = Cone("FangUp" + i, head,
                new Vector3(sx, -0.02f, 0.58f), 0.075f, 0.3f, horn);
            fangUp.transform.localRotation = Quaternion.Euler(180f, 0f, 0f);
            Cone("FangDown" + i, head,
                new Vector3(sx * 0.6f, -0.3f, 0.55f), 0.06f, 0.24f, horn);
        }
        // Olhos brilhantes + sobrancelha brava.
        Primitive(PrimitiveType.Sphere, "OlhoE", head,
            new Vector3(-0.24f, 0.38f, 0.42f), new Vector3(0.17f, 0.2f, 0.1f),
            new Color(1f, 0.72f, 0.18f));
        Primitive(PrimitiveType.Sphere, "OlhoD", head,
            new Vector3(0.24f, 0.38f, 0.42f), new Vector3(0.17f, 0.2f, 0.1f),
            new Color(1f, 0.72f, 0.18f));
        GameObject browL = Primitive(PrimitiveType.Cube, "BrowL", head,
            new Vector3(-0.26f, 0.58f, 0.44f), new Vector3(0.42f, 0.1f, 0.1f), skinDark);
        browL.transform.localRotation = Quaternion.Euler(0f, 0f, -24f);
        GameObject browR = Primitive(PrimitiveType.Cube, "BrowR", head,
            new Vector3(0.26f, 0.58f, 0.44f), new Vector3(0.42f, 0.1f, 0.1f), skinDark);
        browR.transform.localRotation = Quaternion.Euler(0f, 0f, 24f);
        // Chifres enormes curvados (dois segmentos cada).
        for (int i = 0; i < 2; i++)
        {
            float sx = i == 0 ? -1f : 1f;
            GameObject h1 = Cone("HornBase" + i, head,
                new Vector3(sx * 0.42f, 0.62f, -0.05f), 0.19f, 0.85f, horn);
            h1.transform.localRotation = Quaternion.Euler(-14f, 0f, sx * -38f);
            float tipLen = i == 0 ? 0.65f : 0.34f; // direito lascado (historia!)
            GameObject h2 = Cone("HornTip" + i, head,
                new Vector3(sx * 0.78f, 1.08f, -0.16f), 0.12f, tipLen, horn);
            h2.transform.localRotation = Quaternion.Euler(-30f, 0f, sx * -12f);
            GameObject ear = Cone("Ear" + i, head,
                new Vector3(sx * 0.52f, 0.3f, 0f), 0.13f, 0.5f, skinDark);
            ear.transform.localRotation = Quaternion.Euler(0f, 0f, sx * -78f);
        }
        // Anel dourado no chifre lascado + broche da capa.
        GameObject hornRing = Primitive(PrimitiveType.Cylinder, "HornRing", head,
            new Vector3(0.7f, 0.98f, -0.13f), new Vector3(0.3f, 0.14f, 0.3f),
            new Color(0.83f, 0.63f, 0.22f), SagaTextures.Kind.Metal, 1f);
        hornRing.transform.localRotation = Quaternion.Euler(-20f, 0f, -18f);
        Primitive(PrimitiveType.Sphere, "CapeBrooch", torso,
            new Vector3(0f, 1.28f, 0.52f), new Vector3(0.4f, 0.4f, 0.2f),
            new Color(0.83f, 0.63f, 0.22f), SagaTextures.Kind.Metal, 1f);
        // Luz roxa dos olhos (presenca de boss).
        var eyeLightGo = new GameObject("EyeLight");
        eyeLightGo.transform.SetParent(head, false);
        eyeLightGo.transform.localPosition = new Vector3(0f, 0.4f, 0.7f);
        Light eyeLight = eyeLightGo.AddComponent<Light>();
        eyeLight.type = LightType.Point;
        eyeLight.color = new Color(0.75f, 0.45f, 1f);
        eyeLight.intensity = 0.85f;
        eyeLight.range = 5.5f;

        // Bracos longos de monstro com garras.
        Transform armL = Limb("ArmL", torso, new Vector3(-0.85f, 1.18f, 0f),
            1.25f, 0.52f, skin, SagaTextures.Kind.Fabric);
        Transform armR = Limb("ArmR", torso, new Vector3(0.85f, 1.18f, 0f),
            1.25f, 0.52f, skin, SagaTextures.Kind.Fabric);
        Primitive(PrimitiveType.Sphere, "ShoulderL", torso,
            new Vector3(-0.85f, 1.24f, 0f), new Vector3(0.72f, 0.66f, 0.72f),
            skinDark, SagaTextures.Kind.Fabric, 2f);
        Primitive(PrimitiveType.Sphere, "ShoulderR", torso,
            new Vector3(0.85f, 1.24f, 0f), new Vector3(0.72f, 0.66f, 0.72f),
            skinDark, SagaTextures.Kind.Fabric, 2f);
        // Bracelete de couro e latao no braco esquerdo.
        Primitive(PrimitiveType.Cylinder, "Bracelet", armL,
            new Vector3(0f, -0.95f, 0f), new Vector3(0.62f, 0.34f, 0.62f),
            new Color(0.42f, 0.28f, 0.16f), SagaTextures.Kind.Wood, 1f);
        Transform handL = Pivot("HandL", armL, new Vector3(0f, -1.3f, 0f));
        Transform handR = Pivot("HandR", armR, new Vector3(0f, -1.3f, 0f));
        Primitive(PrimitiveType.Sphere, "HandLMesh", handL, Vector3.zero,
            new Vector3(0.5f, 0.46f, 0.5f), skinDark, SagaTextures.Kind.Fabric, 2f);
        Primitive(PrimitiveType.Sphere, "HandRMesh", handR, Vector3.zero,
            new Vector3(0.5f, 0.46f, 0.5f), skinDark, SagaTextures.Kind.Fabric, 2f);
        for (int i = 0; i < 3; i++)
        {
            float off = (i - 1) * 0.17f;
            GameObject claw = Cone("ClawL" + i, handL,
                new Vector3(off, -0.22f, 0.14f), 0.06f, 0.34f, horn);
            claw.transform.localRotation = Quaternion.Euler(150f, 0f, 0f);
        }
        // Espada gigante na mao direita.
        BuildSword(handR, 2.6f, new Color(1.15f, 1.1f, 1.3f),
            new Color(1f, 0.8f, 0.3f), new Color(0.75f, 0.35f, 1f),
            "EspadaVilao");

        // Pernas grossas com pes de garra.
        Transform legL = Limb("LegL", hips, new Vector3(-0.42f, -0.05f, 0f),
            1.15f, 0.58f, skinDark, SagaTextures.Kind.Fabric);
        Transform legR = Limb("LegR", hips, new Vector3(0.42f, -0.05f, 0f),
            1.15f, 0.58f, skinDark, SagaTextures.Kind.Fabric);
        for (int i = 0; i < 2; i++)
        {
            Transform leg = i == 0 ? legL : legR;
            Primitive(PrimitiveType.Cube, "Foot" + i, leg,
                new Vector3(0f, -1.18f, 0.18f), new Vector3(0.52f, 0.26f, 0.85f),
                skinDark, SagaTextures.Kind.Fabric, 2f);
            for (int c = 0; c < 3; c++)
            {
                GameObject toe = Cone("Toe" + i + "_" + c, leg,
                    new Vector3((c - 1) * 0.18f, -1.24f, 0.58f), 0.07f, 0.34f, horn);
                toe.transform.localRotation = Quaternion.Euler(96f, 0f, 0f);
            }
        }

        // Cauda segmentada com ponta de seta.
        Transform tail = Pivot("Tail", hips, new Vector3(0f, 0.05f, -0.55f));
        for (int i = 0; i < 5; i++)
        {
            float sc = 0.42f - i * 0.065f;
            Primitive(PrimitiveType.Sphere, "TailSeg" + i, tail,
                new Vector3(0f, -0.12f * i + i * i * 0.045f, -0.34f * (i + 1)),
                new Vector3(sc, sc, sc), skin, SagaTextures.Kind.Fabric, 2f);
        }
        GameObject tailTip = Cone("TailTip", tail,
            new Vector3(0f, 0.62f, -1.95f), 0.2f, 0.55f,
            new Color(0.75f, 0.35f, 1f));
        tailTip.transform.localRotation = Quaternion.Euler(-72f, 0f, 0f);

        // Asas de morcego cartoon.
        Transform wingL = BuildWing(torso, -1f, skinDark);
        Transform wingR = BuildWing(torso, 1f, skinDark);

        // Capa rasgada atras.
        Transform cape = Pivot("Cape", torso, new Vector3(0f, 1.3f, -0.52f));
        Primitive(PrimitiveType.Cube, "CapeMesh", cape,
            new Vector3(0f, -0.95f, -0.14f), new Vector3(1.35f, 2.0f, 0.07f),
            new Color(0.3f, 0.12f, 0.5f), SagaTextures.Kind.Fabric, 2f);

        CharacterRig rig = vilao.AddComponent<CharacterRig>();
        rig.Hips = hips; rig.Torso = torso; rig.Head = head;
        rig.ArmL = armL; rig.ArmR = armR; rig.LegL = legL; rig.LegR = legR;
        rig.Tail = tail; rig.WingL = wingL; rig.WingR = wingR; rig.Cape = cape;

        vilao.AddComponent<VillainController>();
        vilao.AddComponent<VillainCombat>();
        vilao.AddComponent<AuraSkill>();
        vilao.AddComponent<BuffSkill>();
        vilao.AddComponent<UltimateSkill>();
        return vilao;
    }

    Transform BuildWing(Transform torso, float side, Color color)
    {
        Transform wing = Pivot(side < 0 ? "WingL" : "WingR", torso,
            new Vector3(side * 0.55f, 1.3f, -0.42f));
        GameObject bone = Primitive(PrimitiveType.Cylinder, "WingBone", wing,
            new Vector3(side * 0.75f, 0.32f, 0f), new Vector3(0.13f, 1.65f, 0.13f),
            color, SagaTextures.Kind.Fabric, 1f);
        bone.transform.localRotation = Quaternion.Euler(0f, 0f, side * 62f);
        GameObject membrane = Primitive(PrimitiveType.Cube, "WingMembrane", wing,
            new Vector3(side * 0.85f, -0.28f, -0.05f),
            new Vector3(1.7f, 1.25f, 0.05f),
            new Color(0.55f, 0.3f, 0.85f, 1f), SagaTextures.Kind.Fabric, 1f);
        membrane.transform.localRotation = Quaternion.Euler(0f, side * -14f, side * 18f);
        Destroy(membrane.GetComponent<Collider>());
        return wing;
    }

    void BuildHero()
    {
        // O Heroi: cavaleiro cartoon de ~1,9 m, bem menor que o monstro.
        var hero = new GameObject("Heroi");
        hero.transform.position = new Vector3(0f, 0f, 6f);
        hero.transform.rotation = Quaternion.LookRotation(Vector3.back);
        hero.transform.localScale = new Vector3(1.14f, 1.14f, 1.14f);

        Color armor = new Color(0.35f, 0.55f, 1f);
        Color armorDark = new Color(0.22f, 0.38f, 0.8f);
        Color skin = new Color(0.98f, 0.85f, 0.7f);
        Color capeColor = new Color(0.12f, 0.45f, 0.95f);

        Transform body = Pivot("Body", hero.transform, Vector3.zero);
        Transform hips = Pivot("Hips", body, new Vector3(0f, 0.88f, 0f));
        Transform torso = Pivot("Torso", hips, new Vector3(0f, 0.08f, 0f));
        Primitive(PrimitiveType.Capsule, "TorsoMesh", torso,
            new Vector3(0f, 0.42f, 0f), new Vector3(0.78f, 0.72f, 0.62f),
            armor, SagaTextures.Kind.Fabric, 2f);
        Primitive(PrimitiveType.Sphere, "ChestPlate", torso,
            new Vector3(0f, 0.52f, 0.16f), new Vector3(0.68f, 0.6f, 0.45f),
            Color.white, SagaTextures.Kind.Metal, 1f);
        Primitive(PrimitiveType.Cylinder, "Cinto", torso,
            new Vector3(0f, 0.02f, 0f), new Vector3(0.72f, 0.15f, 0.6f),
            new Color(0.45f, 0.3f, 0.16f), SagaTextures.Kind.Wood, 1f);
        Primitive(PrimitiveType.Sphere, "Fivela", torso,
            new Vector3(0f, 0.02f, 0.32f), new Vector3(0.2f, 0.18f, 0.1f),
            new Color(1f, 0.82f, 0.35f), SagaTextures.Kind.Metal, 1f);

        Transform head = Pivot("Head", torso, new Vector3(0f, 0.92f, 0f));
        Primitive(PrimitiveType.Sphere, "HeadMesh", head,
            new Vector3(0f, 0.16f, 0f), new Vector3(0.56f, 0.58f, 0.54f),
            skin, SagaTextures.Kind.Skin, 1f);
        Primitive(PrimitiveType.Sphere, "OlhoE", head,
            new Vector3(-0.13f, 0.2f, 0.25f), new Vector3(0.09f, 0.11f, 0.06f), Color.black);
        Primitive(PrimitiveType.Sphere, "OlhoD", head,
            new Vector3(0.13f, 0.2f, 0.25f), new Vector3(0.09f, 0.11f, 0.06f), Color.black);
        Primitive(PrimitiveType.Sphere, "Nariz", head,
            new Vector3(0f, 0.1f, 0.28f), new Vector3(0.1f, 0.1f, 0.1f),
            new Color(0.95f, 0.75f, 0.6f), SagaTextures.Kind.Skin, 1f);
        // Elmo com crista e pluma.
        Primitive(PrimitiveType.Sphere, "Helm", head,
            new Vector3(0f, 0.34f, -0.03f), new Vector3(0.64f, 0.5f, 0.62f),
            Color.white, SagaTextures.Kind.Metal, 1f);
        Primitive(PrimitiveType.Cylinder, "HelmBrim", head,
            new Vector3(0f, 0.3f, 0f), new Vector3(0.68f, 0.09f, 0.66f),
            Color.white, SagaTextures.Kind.Metal, 1f);
        Primitive(PrimitiveType.Cube, "Plume", head,
            new Vector3(0f, 0.62f, -0.12f), new Vector3(0.13f, 0.34f, 0.72f),
            capeColor, SagaTextures.Kind.Fabric, 1f);

        Transform armL = Limb("ArmL", torso, new Vector3(-0.48f, 0.72f, 0f),
            0.72f, 0.3f, armorDark, SagaTextures.Kind.Fabric);
        Transform armR = Limb("ArmR", torso, new Vector3(0.48f, 0.72f, 0f),
            0.72f, 0.3f, armorDark, SagaTextures.Kind.Fabric);
        Primitive(PrimitiveType.Sphere, "PauldronL", torso,
            new Vector3(-0.5f, 0.78f, 0f), new Vector3(0.44f, 0.38f, 0.44f),
            Color.white, SagaTextures.Kind.Metal, 1f);
        Primitive(PrimitiveType.Sphere, "PauldronR", torso,
            new Vector3(0.5f, 0.78f, 0f), new Vector3(0.44f, 0.38f, 0.44f),
            Color.white, SagaTextures.Kind.Metal, 1f);
        Transform handL = Pivot("HandL", armL, new Vector3(0f, -0.76f, 0f));
        Transform handR = Pivot("HandR", armR, new Vector3(0f, -0.76f, 0f));
        Primitive(PrimitiveType.Sphere, "HandLMesh", handL, Vector3.zero,
            new Vector3(0.27f, 0.25f, 0.27f), skin, SagaTextures.Kind.Skin, 1f);
        Primitive(PrimitiveType.Sphere, "HandRMesh", handR, Vector3.zero,
            new Vector3(0.27f, 0.25f, 0.27f), skin, SagaTextures.Kind.Skin, 1f);
        BuildSword(handR, 1.45f, new Color(0.95f, 0.97f, 1f),
            new Color(1f, 0.82f, 0.35f), new Color(0.35f, 0.65f, 1f),
            "EspadaHeroi");

        // Escudo redondo modelado com brasao (visivel ao bloquear).
        Transform shield = Pivot("Shield", handL, new Vector3(-0.08f, -0.05f, 0.22f));
        GameObject shieldPrefab = Resources.Load<GameObject>("Models/EscudoHeroi");
        if (shieldPrefab != null)
        {
            GameObject sm = Object.Instantiate(shieldPrefab, shield);
            sm.name = "ShieldModel";
            sm.transform.localPosition = Vector3.zero;
            sm.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        }
        GameObject shieldDisc = Primitive(PrimitiveType.Cylinder, "ShieldDisc", shield,
            Vector3.zero, new Vector3(0.92f, 0.09f, 0.92f),
            armor, SagaTextures.Kind.Metal, 1f);
        shieldDisc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Primitive(PrimitiveType.Sphere, "ShieldBoss", shield,
            new Vector3(0f, 0f, 0.09f), new Vector3(0.3f, 0.3f, 0.18f),
            new Color(1f, 0.82f, 0.35f), SagaTextures.Kind.Metal, 1f);
        GameObject emblem = Primitive(PrimitiveType.Quad, "ShieldEmblem", shield,
            new Vector3(0f, 0f, 0.06f), new Vector3(0.66f, 0.66f, 1f), Color.white);
        Destroy(emblem.GetComponent<Collider>());
        Renderer er = emblem.GetComponent<Renderer>();
        if (er != null)
        {
            Material em = new Material(Shader.Find("Sprites/Default"));
            em.mainTexture = SagaIcons.Get("brasao-heroi");
            er.material = em;
        }
        if (shieldPrefab != null)
        {
            shieldDisc.SetActive(false);
            Transform bossT = shield.Find("ShieldBoss");
            if (bossT != null) bossT.gameObject.SetActive(false);
            emblem.SetActive(false);
        }
        shield.gameObject.SetActive(false);

        Transform legL = Limb("LegL", hips, new Vector3(-0.22f, -0.02f, 0f),
            0.78f, 0.34f, armorDark, SagaTextures.Kind.Fabric);
        Transform legR = Limb("LegR", hips, new Vector3(0.22f, -0.02f, 0f),
            0.78f, 0.34f, armorDark, SagaTextures.Kind.Fabric);
        Primitive(PrimitiveType.Cube, "BootL", legL,
            new Vector3(0f, -0.82f, 0.1f), new Vector3(0.3f, 0.2f, 0.52f),
            new Color(0.35f, 0.24f, 0.14f), SagaTextures.Kind.Wood, 1f);
        Primitive(PrimitiveType.Cube, "BootR", legR,
            new Vector3(0f, -0.82f, 0.1f), new Vector3(0.3f, 0.2f, 0.52f),
            new Color(0.35f, 0.24f, 0.14f), SagaTextures.Kind.Wood, 1f);

        Transform cape = Pivot("Cape", torso, new Vector3(0f, 0.8f, -0.3f));
        Primitive(PrimitiveType.Cube, "CapeMesh", cape,
            new Vector3(0f, -0.62f, -0.1f), new Vector3(0.78f, 1.3f, 0.06f),
            capeColor, SagaTextures.Kind.Fabric, 2f);

        CharacterRig rig = hero.AddComponent<CharacterRig>();
        rig.Hips = hips; rig.Torso = torso; rig.Head = head;
        rig.ArmL = armL; rig.ArmR = armR; rig.LegL = legL; rig.LegR = legR;
        rig.Cape = cape;

        hero.AddComponent<Hero>();
    }

    void BuildCameraAndLight(Transform target)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }
        cam.backgroundColor = new Color(0.98f, 0.78f, 0.62f); // fim de tarde de conto
        cam.fieldOfView = 42f;
        IsoCameraFollow follow = cam.gameObject.GetComponent<IsoCameraFollow>();
        if (follow == null) follow = cam.gameObject.AddComponent<IsoCameraFollow>();
        follow.Target = target;
        cam.transform.position = target.position + follow.Offset;
        cam.transform.LookAt(target.position + Vector3.up * 0.8f);

        if (FindObjectOfType<Light>() == null)
        {
            var lightGo = new GameObject("Directional Light");
            Light light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.25f;
            light.color = new Color(1f, 0.9f, 0.78f);
            lightGo.transform.rotation = Quaternion.Euler(52f, -35f, 0f);
        }
        RenderSettings.ambientLight = new Color(0.62f, 0.58f, 0.66f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.98f, 0.8f, 0.66f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 34f;
        RenderSettings.fogEndDistance = 78f;
    }
}
