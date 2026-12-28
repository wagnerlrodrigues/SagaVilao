using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Texturas pintadas a mao por codigo (guia visual-claude.md + Gemini):
/// pinceladas elipticas com cerdas, ruido multi-oitava tileavel,
/// detalhes por superficie e normal map derivado da altura.
/// 512px, contraste de pincelada <= 25% para nao virar ruido.
/// Materiais usam o shader Saga/PremiumToon (fallback Standard),
/// _Color continua sendo a cor do material (flash de dano intacto).
/// </summary>
public static class SagaTextures
{
    public enum Kind { Grass, Stone, Wood, Fabric, Metal, Leaf, Skin, Paper, Cobble, Roof }

    static readonly Dictionary<string, Texture2D> Cache = new Dictionary<string, Texture2D>();
    static Shader toonShader;
    const int Size = 512;

    public static Shader ToonShader
    {
        get
        {
            if (toonShader == null)
            {
                toonShader = Shader.Find("Saga/PremiumToon");
                if (toonShader == null)
                {
                    var res = Resources.Load<Shader>("Shaders/PremiumToon");
                    toonShader = res;
                }
                if (toonShader == null) toonShader = Shader.Find("Standard");
            }
            return toonShader;
        }
    }

    public static Material MaterialFor(Kind kind, Color tint, float tiling = 1f)
    {
        var mat = new Material(ToonShader);
        mat.mainTexture = Get(kind);
        mat.color = tint;
        mat.mainTextureScale = new Vector2(tiling, tiling);
        Texture2D normal = GetNormal(kind);
        if (normal != null && mat.HasProperty("_BumpMap"))
        {
            mat.SetTexture("_BumpMap", normal);
            mat.SetFloat("_BumpScale", 0.55f);
        }
        if (mat.HasProperty("_SpecStrength"))
            mat.SetFloat("_SpecStrength", kind == Kind.Metal ? 0.9f : 0.28f);
        if (mat.HasProperty("_Glossiness"))
            mat.SetFloat("_Glossiness", kind == Kind.Metal ? 0.65f : 0.28f);
        if (kind == Kind.Metal && mat.HasProperty("_Metallic"))
            mat.SetFloat("_Metallic", 0.75f);
        return mat;
    }

    public static void Apply(GameObject go, Kind kind, Color tint, float tiling = 1f)
    {
        Renderer r = go.GetComponent<Renderer>();
        if (r != null) r.material = MaterialFor(kind, tint, tiling);
    }

    /// <summary>Converte materiais importados (FBX) para o PremiumToon,
    /// preservando cor, textura e emissivo.</summary>
    public static void ConvertToToon(GameObject root, float spec = 0.3f)
    {
        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
        {
            Material[] mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
            {
                Material old = mats[i];
                if (old == null) continue;
                if (old.shader != null && old.shader.name == "Saga/PremiumToon") continue;
                var m = new Material(ToonShader);
                m.color = old.HasProperty("_Color") ? old.color : Color.white;
                if (old.mainTexture != null) m.mainTexture = old.mainTexture;
                if (old.HasProperty("_EmissionColor"))
                {
                    Color e = old.GetColor("_EmissionColor");
                    if (e.maxColorComponent > 0.01f && m.HasProperty("_EmissionColor"))
                        m.SetColor("_EmissionColor", e);
                }
                if (m.HasProperty("_SpecStrength")) m.SetFloat("_SpecStrength", spec);
                mats[i] = m;
            }
            r.sharedMaterials = mats;
        }
    }

    /// <summary>Outline inverted-hull suave nos renderers do objeto.</summary>
    public static void AddOutline(GameObject root, Color color, float width = 0.02f)
    {
        Shader s = Shader.Find("Saga/Outline");
        if (s == null) s = Resources.Load<Shader>("Shaders/SagaOutline");
        if (s == null) return;
        foreach (MeshFilter mf in root.GetComponentsInChildren<MeshFilter>(true))
        {
            if (mf.sharedMesh == null) continue;
            if (mf.gameObject.name.EndsWith("_Outline")) continue;
            var go = new GameObject(mf.gameObject.name + "_Outline");
            go.transform.SetParent(mf.transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
            var mr = go.AddComponent<MeshRenderer>();
            var m = new Material(s);
            m.SetColor("_OutlineColor", color);
            m.SetFloat("_OutlineWidth", width);
            mr.material = m;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }
    }

    // ---------- geracao ----------

    static Texture2D Get(Kind kind)
    {
        string key = kind.ToString();
        Texture2D tex;
        if (Cache.TryGetValue(key, out tex)) return tex;
        float[] height;
        Color[] px = Generate(kind, out height);
        tex = new Texture2D(Size, Size, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;
        tex.anisoLevel = 4;
        tex.SetPixels(px);
        tex.Apply();
        Cache[key] = tex;
        Cache[key + "_h"] = HeightTexture(height);
        return tex;
    }

    static Texture2D HeightTexture(float[] h)
    {
        var t = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        var px = new Color[Size * Size];
        for (int i = 0; i < px.Length; i++) px[i] = new Color(h[i], h[i], h[i], 1f);
        t.SetPixels(px); t.Apply();
        return t;
    }

    static Texture2D GetNormal(Kind kind)
    {
        string key = kind + "_n";
        Texture2D tex;
        if (Cache.TryGetValue(key, out tex)) return tex;
        Get(kind);
        Texture2D hTex = Cache[kind + "_h"];
        Color[] h = hTex.GetPixels();
        var px = new Color[Size * Size];
        float strength = 2.2f;
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                float l = h[y * Size + ((x - 1 + Size) % Size)].r;
                float r = h[y * Size + ((x + 1) % Size)].r;
                float d = h[((y - 1 + Size) % Size) * Size + x].r;
                float u = h[((y + 1) % Size) * Size + x].r;
                Vector3 n = new Vector3((l - r) * strength, (d - u) * strength, 1f).normalized;
                px[y * Size + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
            }
        tex = new Texture2D(Size, Size, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;
        tex.SetPixels(px);
        tex.Apply();
        Cache[key] = tex;
        return tex;
    }

    // Ruido de valor tileavel multi-oitava.
    static float Hash(int x, int y, int seed)
    {
        unchecked
        {
            int h = x * 374761393 + y * 668265263 + seed * 1274126177;
            h = (h ^ (h >> 13)) * 1274126177;
            return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
        }
    }

    static float ValueNoise(float x, float y, int period, int seed)
    {
        int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y);
        float xf = x - xi, yf = y - yi;
        float u = xf * xf * (3f - 2f * xf);
        float v = yf * yf * (3f - 2f * yf);
        int x0 = ((xi % period) + period) % period;
        int x1 = (x0 + 1) % period;
        int y0 = ((yi % period) + period) % period;
        int y1 = (y0 + 1) % period;
        float a = Hash(x0, y0, seed), b = Hash(x1, y0, seed);
        float c = Hash(x0, y1, seed), d = Hash(x1, y1, seed);
        return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
    }

    static float Fbm(float x, float y, int seed)
    {
        float sum = 0f, amp = 0.5f;
        int period = 4;
        for (int o = 0; o < 4; o++)
        {
            sum += amp * ValueNoise(x * period / Size, y * period / Size, period, seed + o * 31);
            period *= 2;
            amp *= 0.5f;
        }
        return sum / 0.9375f;
    }

    // Pinceladas elipticas tileaveis (tabela do guia do Claude).
    static void BrushStrokes(Color[] px, float[] height, System.Random rng,
        float angleDeg, float spread, int len0, int len1, int wid0, int wid1,
        int count, Color[] palette, float alpha = 0.5f)
    {
        for (int s = 0; s < count; s++)
        {
            int cx = rng.Next(Size), cy = rng.Next(Size);
            float a = (angleDeg + ((float)rng.NextDouble() * 2f - 1f) * spread) * Mathf.Deg2Rad;
            float cos = Mathf.Cos(a), sin = Mathf.Sin(a);
            float comp = rng.Next(len0, len1) * 0.5f;
            float larg = rng.Next(wid0, wid1) * 0.5f;
            Color col = palette[rng.Next(palette.Length)];
            float jitter = 0.92f + (float)rng.NextDouble() * 0.16f;
            col = new Color(col.r * jitter, col.g * jitter, col.b * jitter);
            int raio = Mathf.CeilToInt(Mathf.Max(comp, larg));
            for (int y = -raio; y <= raio; y++)
                for (int x = -raio; x <= raio; x++)
                {
                    float u = (x * cos + y * sin) / comp;
                    float v = (-x * sin + y * cos) / larg;
                    float d = u * u + v * v;
                    if (d >= 1f) continue;
                    float cerda = 0.6f + 0.4f * ValueNoise(v * 3f + s, u, 8, s);
                    int i = ((cy + y + Size) % Size) * Size + ((cx + x + Size) % Size);
                    float w = (1f - d * d) * alpha * cerda;
                    px[i] = Color.Lerp(px[i], col, w);
                    height[i] += w * 0.25f;
                }
        }
    }

    static Color Hex(string h)
    {
        return new Color(
            int.Parse(h.Substring(1, 2), System.Globalization.NumberStyles.HexNumber) / 255f,
            int.Parse(h.Substring(3, 2), System.Globalization.NumberStyles.HexNumber) / 255f,
            int.Parse(h.Substring(5, 2), System.Globalization.NumberStyles.HexNumber) / 255f);
    }

    static Color[] Generate(Kind kind, out float[] height)
    {
        var px = new Color[Size * Size];
        height = new float[Size * Size];
        var rng = new System.Random(1234 + (int)kind * 777);
        int seed = (int)kind * 101 + 7;

        Color baseCol;
        switch (kind)
        {
            case Kind.Grass: baseCol = Hex("#57A83E"); break;
            case Kind.Leaf: baseCol = Hex("#4E9E4A"); break;
            case Kind.Wood: baseCol = Hex("#B5713F"); break;
            case Kind.Stone: baseCol = Hex("#A7A3BC"); break;
            case Kind.Cobble: baseCol = Hex("#9D98B4"); break;
            case Kind.Roof: baseCol = Hex("#E4523B"); break;
            case Kind.Paper: baseCol = Hex("#F2DFAE"); break;
            case Kind.Metal: baseCol = Hex("#C9CEDC"); break;
            case Kind.Fabric: baseCol = Hex("#EDE6F5"); break;
            default: baseCol = Hex("#FFC9A0"); break;
        }
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                float n = Fbm(x, y, seed);
                float v = 0.9f + n * 0.2f;
                px[y * Size + x] = new Color(baseCol.r * v, baseCol.g * v, baseCol.b * v, 1f);
                height[y * Size + x] = n * 0.5f;
            }

        switch (kind)
        {
            case Kind.Grass:
                BrushStrokes(px, height, rng, 90, 25, 24, 56, 6, 12, 2000,
                    new[] { Hex("#8FD45A"), Hex("#57A83E"), Hex("#2F7A55"), Hex("#6FBF45") }, 0.38f);
                // Pontos de flor.
                BrushStrokes(px, height, rng, 0, 180, 6, 10, 6, 10, 90,
                    new[] { Hex("#FF8FB5"), Hex("#FFF4D6"), Hex("#FFC531") }, 0.9f);
                break;
            case Kind.Leaf:
                BrushStrokes(px, height, rng, 60, 60, 30, 70, 16, 34, 900,
                    new[] { Hex("#B8E356"), Hex("#5FAE4E"), Hex("#2F7A55") }, 0.5f);
                break;
            case Kind.Wood:
            {
                // Tabuas horizontais com veios e nos.
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        int plank = y / 128;
                        float grain = Mathf.Sin((x * 0.35f + Fbm(x, plank * 128, seed) * 26f)) * 0.07f;
                        float seam = y % 128 < 5 ? -0.32f : 0f;
                        float v = 1f + grain + seam;
                        Color c = px[y * Size + x];
                        px[y * Size + x] = new Color(c.r * v, c.g * v, c.b * v, 1f);
                        if (seam < 0f) height[y * Size + x] -= 0.4f;
                    }
                BrushStrokes(px, height, rng, 0, 4, 120, 240, 6, 14, 500,
                    new[] { Hex("#E0A066"), Hex("#B5713F"), Hex("#8A4F35") }, 0.4f);
                for (int k = 0; k < 5; k++) // nos elipticos
                {
                    int cx = rng.Next(Size), cy = rng.Next(Size);
                    for (int y = -16; y <= 16; y++)
                        for (int x = -26; x <= 26; x++)
                        {
                            float d = (x * x) / 676f + (y * y) / 256f;
                            if (d >= 1f) continue;
                            float ring = Mathf.Sin(d * 22f) * 0.16f - 0.18f;
                            int i = ((cy + y + Size) % Size) * Size + ((cx + x + Size) % Size);
                            Color c = px[i];
                            px[i] = new Color(c.r * (1f + ring), c.g * (1f + ring), c.b * (1f + ring), 1f);
                        }
                }
                break;
            }
            case Kind.Stone:
            case Kind.Cobble:
            {
                int cell = kind == Kind.Stone ? 128 : 86;
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        int row = y / cell;
                        int cx = (x + (row % 2) * cell / 2) % cell;
                        int cy = y % cell;
                        float edge = Mathf.Min(Mathf.Min(cx, cell - cx), Mathf.Min(cy, cell - cy));
                        float bevel = Mathf.Clamp01(edge / 14f);
                        float v = 0.62f + bevel * 0.45f;
                        // Luz no canto superior, desgaste.
                        v += (1f - (float)cy / cell) * 0.08f;
                        Color c = px[y * Size + x];
                        px[y * Size + x] = new Color(c.r * v, c.g * v, c.b * (v + 0.04f), 1f);
                        height[y * Size + x] = bevel * 0.8f;
                    }
                BrushStrokes(px, height, rng, 0, 180, 40, 80, 28, 56, 500,
                    new[] { Hex("#D9D4E3"), Hex("#A7A3BC"), Hex("#8B87A8") }, 0.35f);
                break;
            }
            case Kind.Roof:
            {
                int rowH = 86;
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        int row = y / rowH;
                        int cx = (x + row * 43) % 86;
                        float edge = Mathf.Min(cx, 86 - cx);
                        float v = 0.78f + Mathf.Clamp01(edge / 10f) * 0.3f;
                        if (y % rowH > rowH - 12) v *= 0.68f; // sombra da fileira
                        Color c = px[y * Size + x];
                        px[y * Size + x] = new Color(c.r * v, c.g * v, c.b * v, 1f);
                        height[y * Size + x] = (float)(y % rowH) / rowH;
                    }
                BrushStrokes(px, height, rng, 0, 10, 60, 120, 16, 28, 600,
                    new[] { Hex("#FF8A5B"), Hex("#E4523B"), Hex("#C23B47") }, 0.4f);
                break;
            }
            case Kind.Paper:
            {
                BrushStrokes(px, height, rng, 0, 180, 60, 160, 40, 80, 250,
                    new[] { Hex("#FFF4D6"), Hex("#F2DFAE"), Hex("#E4C98F") }, 0.35f);
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        float line = (y % 36 < 5 && x > 52 && x < 460 &&
                            ValueNoise(x / 44f, y / 36f, 16, 21) > 0.16f) ? -0.3f : 0f;
                        float margin = (x == 40 || x == 41) ? -0.2f : 0f;
                        float v = 1f + line + margin;
                        Color c = px[y * Size + x];
                        px[y * Size + x] = new Color(c.r * v, c.g * v, c.b * v, 1f);
                    }
                break;
            }
            case Kind.Metal:
                BrushStrokes(px, height, rng, 0, 3, 160, 320, 4, 8, 700,
                    new[] { Hex("#E8ECF5"), Hex("#C9CEDC"), Hex("#9AA3BC") }, 0.35f);
                break;
            case Kind.Fabric:
            {
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        float weave = ((x / 4) + (y / 4)) % 2 == 0 ? 0.05f : -0.05f;
                        float stripe = y % 128 < 16 ? 0.1f : 0f;
                        float v = 1f + weave + stripe;
                        Color c = px[y * Size + x];
                        px[y * Size + x] = new Color(c.r * v, c.g * v, c.b * v, 1f);
                        height[y * Size + x] = 0.5f + weave;
                    }
                BrushStrokes(px, height, rng, 45, 20, 40, 90, 10, 20, 350,
                    new[] { Hex("#FFFFFF"), Hex("#EDE6F5"), Hex("#D9D4E3") }, 0.3f);
                break;
            }
            default: // Skin
                BrushStrokes(px, height, rng, 0, 180, 20, 48, 16, 32, 500,
                    new[] { Hex("#FFD9B5"), Hex("#FFC9A0"), Hex("#F0AC7E") }, 0.3f);
                break;
        }
        for (int i = 0; i < px.Length; i++) px[i].a = 1f;
        return px;
    }
}
