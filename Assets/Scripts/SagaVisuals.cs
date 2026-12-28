using UnityEngine;

/// <summary>
/// Direcao visual "conto 3D polido": ceu azul vivo, luz quente,
/// neblina suave, props Blender e coletaveis brilhantes.
/// </summary>
public static class SagaVisuals
{
    public static readonly Color Sky = new Color(0.42f, 0.78f, 0.98f);
    public static readonly Color Fog = new Color(0.78f, 0.9f, 0.98f);
    public static readonly Color Sun = new Color(1f, 0.94f, 0.8f);

    public static void ApplyDaylight(float fogStart = 38f, float fogEnd = 95f)
    {
        Camera cam = Camera.main != null ? Camera.main : Object.FindObjectOfType<Camera>();
        if (cam != null) { cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Sky; }
        RenderSettings.fog = true;
        RenderSettings.fogColor = Fog;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = fogStart;
        RenderSettings.fogEndDistance = fogEnd;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.62f, 0.8f, 1f);
        RenderSettings.ambientEquatorColor = new Color(0.95f, 0.9f, 0.78f);
        RenderSettings.ambientGroundColor = new Color(0.45f, 0.68f, 0.42f);
        RenderSettings.ambientIntensity = 0.72f;
        Light sun = Object.FindObjectOfType<Light>();
        if (sun != null && sun.type == LightType.Directional)
        {
            sun.color = Sun;
            sun.intensity = 1.12f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.72f;
            sun.transform.rotation = Quaternion.Euler(52f, -38f, 0f);
        }
        QualitySettings.shadowDistance = 85f;
        QualitySettings.shadowResolution = ShadowResolution.High;
    }

    static Color Hex(string h)
    {
        return new Color(
            int.Parse(h.Substring(1, 2), System.Globalization.NumberStyles.HexNumber) / 255f,
            int.Parse(h.Substring(3, 2), System.Globalization.NumberStyles.HexNumber) / 255f,
            int.Parse(h.Substring(5, 2), System.Globalization.NumberStyles.HexNumber) / 255f);
    }

    /// <summary>Paletas por capitulo (material do Gemini).</summary>
    public static void ApplyChapterPalette(int mode)
    {
        Color sky, fog, sun, ambSky, ambEq, ambGround;
        float sunI, fogDensity;
        Vector3 sunRot;
        switch (mode)
        {
            case 1: // Vila
                sky = Hex("#87CEEB"); fog = Hex("#FFE8C2"); sun = Hex("#FFF2CC"); sunI = 1.25f;
                ambSky = Hex("#87CEEB"); ambEq = Hex("#FFD39B"); ambGround = Hex("#4A6B41");
                fogDensity = 0.008f; sunRot = new Vector3(42f, -35f, 0f); break;
            case 2: // Floresta
                sky = Hex("#74C69D"); fog = Hex("#74C69D"); sun = Hex("#D8F3DC"); sunI = 1.1f;
                ambSky = Hex("#95D5B2"); ambEq = Hex("#B7E4C7"); ambGround = Hex("#1B4332");
                fogDensity = 0.015f; sunRot = new Vector3(48f, -30f, 0f); break;
            case 3: // Torneio
                sky = Hex("#ADE8F4"); fog = Hex("#ADE8F4"); sun = Color.white; sunI = 1.35f;
                ambSky = Hex("#CAF0F8"); ambEq = Hex("#FFF3D6"); ambGround = Hex("#C9A86A");
                fogDensity = 0.005f; sunRot = new Vector3(55f, -25f, 0f); break;
            case 4: // Biblioteca
                sky = Hex("#22223B"); fog = Hex("#22223B"); sun = Hex("#FFD166"); sunI = 0.95f;
                ambSky = Hex("#4A4E69"); ambEq = Hex("#9A8C98"); ambGround = Hex("#3A2A2A");
                fogDensity = 0.018f; sunRot = new Vector3(40f, -40f, 0f); break;
            case 5: // Castelo
                sky = Hex("#5A189A"); fog = Hex("#7B2CC9"); sun = Hex("#FFC8A2"); sunI = 1.2f;
                ambSky = Hex("#9D4EDD"); ambEq = Hex("#E0AAFF"); ambGround = Hex("#3C2A5F");
                fogDensity = 0.012f; sunRot = new Vector3(38f, -45f, 0f); break;
            default: // Arena/duelo
                ApplyDaylight(36f, 88f); return;
        }
        Camera cam = Camera.main != null ? Camera.main : Object.FindObjectOfType<Camera>();
        if (cam != null) { cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = sky; }
        RenderSettings.fog = true;
        RenderSettings.fogColor = fog;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = fogDensity;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = ambSky;
        RenderSettings.ambientEquatorColor = ambEq;
        RenderSettings.ambientGroundColor = ambGround;
        RenderSettings.ambientIntensity = 0.72f;
        Light sunL = Object.FindObjectOfType<Light>();
        if (sunL != null && sunL.type == LightType.Directional)
        {
            sunL.color = sun; sunL.intensity = sunI;
            sunL.shadows = LightShadows.Soft; sunL.shadowStrength = 0.72f;
            sunL.transform.rotation = Quaternion.Euler(sunRot);
        }
        QualitySettings.shadowDistance = 85f;
        QualitySettings.shadowResolution = ShadowResolution.High;
        if (mode == 2) Fireflies();
        AmbientDust(mode);
    }

    /// <summary>Vagalumes da floresta (particulas com noise).</summary>
    static void Fireflies()
    {
        var go = new GameObject("Vagalumes");
        go.transform.position = new Vector3(0f, 2f, 8f);
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 4f; main.startSpeed = 0.35f;
        main.startSize = 0.14f; main.maxParticles = 90;
        main.startColor = new Color(0.75f, 1f, 0.45f, 0.9f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = ps.emission; emission.rateOverTime = 14f;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(36f, 3.5f, 44f);
        var noise = ps.noise;
        noise.enabled = true; noise.strength = 0.7f; noise.frequency = 0.35f;
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.material = SimpleVFX.ParticleMat(new Color(0.75f, 1f, 0.45f, 0.9f));
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    /// <summary>Poeira dourada ambiente (polen/paginas) em todos os capitulos.</summary>
    static void AmbientDust(int mode)
    {
        var go = new GameObject("PoeiraAmbiente");
        go.transform.position = new Vector3(0f, 3f, 0f);
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 6f; main.startSpeed = 0.22f;
        main.startSize = 0.09f; main.maxParticles = 120;
        main.startColor = mode >= 4
            ? new Color(1f, 0.82f, 0.45f, 0.75f)
            : new Color(1f, 0.95f, 0.8f, 0.6f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = ps.emission; emission.rateOverTime = 10f;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(44f, 6f, 52f);
        var noise = ps.noise;
        noise.enabled = true; noise.strength = 0.45f; noise.frequency = 0.22f;
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.material = SimpleVFX.ParticleMat(main.startColor.color);
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    public static GameObject Prop(string name, Vector3 pos, float rotY = 0f, float scale = 1f)
    {
        GameObject prefab = Resources.Load<GameObject>("Models/" + name);
        if (prefab == null) return null;
        GameObject go = Object.Instantiate(prefab);
        go.name = name;
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(0f, rotY, 0f);
        go.transform.localScale = new Vector3(scale, scale, scale);
        SagaTextures.ConvertToToon(go);
        return go;
    }

    public static void ScatterVillageProps()
    {
        Vector3[] trees = { new Vector3(-7f,0f,18f), new Vector3(7f,0f,18f),
            new Vector3(-18f,0f,6f), new Vector3(18f,0f,6f),
            new Vector3(-6f,0f,-20f), new Vector3(6f,0f,-20f),
            new Vector3(-20f,0f,-16f), new Vector3(20f,0f,-16f),
            new Vector3(-24f,0f,22f), new Vector3(24f,0f,22f) };
        for (int i = 0; i < trees.Length; i++)
            Prop("ArvoreFofa", trees[i], i * 37f, 1.05f + (i % 3) * 0.22f);

        Vector3[] flowers = { new Vector3(-4f,0f,-18f), new Vector3(4f,0f,-10f),
            new Vector3(-8f,0f,8f), new Vector3(8f,0f,8f), new Vector3(-5f,0f,16f),
            new Vector3(5f,0f,16f), new Vector3(-14f,0f,-6f), new Vector3(14f,0f,-6f),
            new Vector3(-3f,0f,26f), new Vector3(3f,0f,26f) };
        foreach (Vector3 p in flowers) Prop("Flores", p, p.x * 13f, 1.25f);

        Vector3[] shrooms = { new Vector3(-9f,0f,-16f), new Vector3(9f,0f,-18f),
            new Vector3(-16f,0f,14f), new Vector3(16f,0f,14f), new Vector3(-7f,0f,24f) };
        foreach (Vector3 p in shrooms) Prop("Cogumelo", p, p.z * 9f, 0.9f);

        Vector3[] lanterns = { new Vector3(-3.4f,0f,-20f), new Vector3(3.4f,0f,-20f),
            new Vector3(-3.4f,0f,-4f), new Vector3(3.4f,0f,-4f),
            new Vector3(-6f,0f,12f), new Vector3(6f,0f,12f),
            new Vector3(-3.4f,0f,27f), new Vector3(3.4f,0f,27f) };
        foreach (Vector3 p in lanterns)
        {
            Prop("Lanterna", p, 0f, 0.95f);
            var lgo = new GameObject("LuzLanterna");
            lgo.transform.position = p + Vector3.up * 2.95f;
            Light l = lgo.AddComponent<Light>();
            l.type = LightType.Point; l.color = new Color(1f, 0.76f, 0.42f);
            l.intensity = 0.75f; l.range = 7.5f;
        }

        for (int i = 0; i < 7; i++)
        {
            float a = i * Mathf.PI * 2f / 7f + 0.5f;
            Prop("NuvemFofa", new Vector3(Mathf.Cos(a) * 34f, 13f + (i % 3) * 2.2f,
                Mathf.Sin(a) * 34f), i * 24f, 1.7f + (i % 2) * 0.5f);
        }
        GameObject rainbow = Prop("ArcoIris", new Vector3(0f, 0.2f, 31.5f), 0f, 1.55f);
        if (rainbow != null) rainbow.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        // Tufos de grama (scatter, material ChatGPT): cones achatados.
        var rng = new System.Random(99);
        for (int i = 0; i < 90; i++)
        {
            float x = (float)(rng.NextDouble() * 52 - 26);
            float z = (float)(rng.NextDouble() * 52 - 26);
            if (Mathf.Abs(x) < 3.2f) continue;              // fora da estrada
            if (Vector2.Distance(new Vector2(x, z), new Vector2(0f, 6f)) < 8.5f) continue; // praca
            GameObject tuft = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            tuft.name = "TufoGrama";
            Object.Destroy(tuft.GetComponent<Collider>());
            float sc = 0.35f + (float)rng.NextDouble() * 0.4f;
            tuft.transform.position = new Vector3(x, sc * 0.32f, z);
            tuft.transform.localScale = new Vector3(sc, sc * 0.65f, sc);
            tuft.GetComponent<Renderer>().material = SagaTextures.MaterialFor(
                SagaTextures.Kind.Leaf, new Color(0.75f, 1.05f, 0.7f), 1f);
        }

        // Coletaveis: Fragmentos de Tinta espalhados (5 por visita).
        Vector3[] gems = { new Vector3(-8f,1.1f,-14f), new Vector3(8f,1.1f,-14f),
            new Vector3(-14f,1.1f,10f), new Vector3(14f,1.1f,10f),
            new Vector3(0f,1.3f,20f) };
        foreach (Vector3 p in gems)
        {
            GameObject g = Prop("Fragmento", p, 0f, 0.85f);
            if (g != null) g.AddComponent<InkPickup>();
        }
    }

    public static void ScatterArenaProps()
    {
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.PI * 2f / 6f + 0.35f;
            Prop("NuvemFofa", new Vector3(Mathf.Cos(a) * 29f, 11f + (i % 3) * 2f,
                Mathf.Sin(a) * 29f), i * 31f, 1.55f);
            Prop("ArvoreFofa", new Vector3(Mathf.Cos(a + 0.4f) * 18.5f, 0f,
                Mathf.Sin(a + 0.4f) * 18.5f), i * 43f, 1.15f);
        }
        Vector3[] flowers = { new Vector3(-9f,0f,-9f), new Vector3(9f,0f,-9f),
            new Vector3(-9f,0f,9f), new Vector3(9f,0f,9f) };
        foreach (Vector3 p in flowers) Prop("Flores", p, p.x * 7f, 1.3f);
        Prop("Cogumelo", new Vector3(-11f, 0f, 6f), 20f, 1f);
        Prop("Cogumelo", new Vector3(11f, 0f, -6f), 140f, 0.85f);
    }
}

/// <summary>Coletavel girando/flutuando: +5 Fragmentos ao encostar.</summary>
public class InkPickup : MonoBehaviour
{
    Vector3 basePos;
    void Start() { basePos = transform.position; }
    void Update()
    {
        transform.position = basePos + Vector3.up * Mathf.Sin(Time.time * 2.4f) * 0.18f;
        transform.Rotate(0f, 95f * Time.deltaTime, 0f);
        VillainController p = VillainController.Instance;
        if (p != null && Vector3.Distance(transform.position, p.transform.position + Vector3.up) < 1.7f)
        {
            SagaProgress.AddFragments(5);
            SagaFeedback.Toast("+5 Fragmentos de Tinta!", 1.8f);
            SagaAudio.Ui();
            Destroy(gameObject);
        }
    }
}

/// <summary>Squash & stretch elastico (mola) no corpo do Vilao.</summary>
public class SagaSquash : MonoBehaviour
{
    Transform visual;
    float y = 1f, vel, lastSpeed;
    CharacterController cc;
    void Start()
    {
        visual = transform.Find("Body");
        cc = GetComponent<CharacterController>();
    }
    public void Impulse(float force) { vel += force; }
    void Update()
    {
        if (visual == null) return;
        if (cc != null)
        {
            float speed = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
            if (speed > 1f && lastSpeed <= 1f) Impulse(2.2f);
            if (speed <= 1f && lastSpeed > 1f) Impulse(-2.6f);
            lastSpeed = speed;
        }
        float dt = Mathf.Min(Time.deltaTime, 0.02f);
        vel += ((1f - y) * 300f - vel * 18f) * dt;
        y += vel * dt;
        y = Mathf.Clamp(y, 0.72f, 1.28f);
        float xz = 1f / Mathf.Sqrt(Mathf.Max(y, 0.3f));
        visual.localScale = new Vector3(xz, y, xz);
    }
}

/// <summary>Pos storybook: bloom real (bright-pass + blur) +
/// contraste/saturacao/vinheta. Threshold alto: so emissivos acendem.
/// OnGUI (HUD) desenha depois, nao e borrado.</summary>
public class SagaPost : MonoBehaviour
{
    Material mat;
    void Start()
    {
        Shader s = Shader.Find("Hidden/SagaPost");
        if (s == null) s = Resources.Load<Shader>("Shaders/SagaPost");
        if (s != null)
        {
            mat = new Material(s);
            mat.SetFloat("_Threshold", 0.82f);
            mat.SetFloat("_BloomIntensity", 0.55f);
        }
        Camera cam = GetComponent<Camera>();
        if (cam != null) cam.depthTextureMode |= DepthTextureMode.Depth;
    }
    void OnRenderImage(RenderTexture src, RenderTexture dst)
    {
        if (mat == null) { Graphics.Blit(src, dst); return; }
        int w = Mathf.Max(2, src.width / 4);
        int h = Mathf.Max(2, src.height / 4);
        RenderTexture bright = RenderTexture.GetTemporary(w, h, 0, src.format);
        RenderTexture blurA = RenderTexture.GetTemporary(w, h, 0, src.format);
        RenderTexture blurB = RenderTexture.GetTemporary(w, h, 0, src.format);
        Graphics.Blit(src, bright, mat, 0);
        mat.SetVector("_BlurDir", new Vector4(1f, 0f, 0f, 0f));
        Graphics.Blit(bright, blurA, mat, 1);
        mat.SetVector("_BlurDir", new Vector4(0f, 1f, 0f, 0f));
        Graphics.Blit(blurA, blurB, mat, 1);
        mat.SetTexture("_BloomTex", blurB);
        Graphics.Blit(src, dst, mat, 2);
        RenderTexture.ReleaseTemporary(bright);
        RenderTexture.ReleaseTemporary(blurA);
        RenderTexture.ReleaseTemporary(blurB);
    }
}
