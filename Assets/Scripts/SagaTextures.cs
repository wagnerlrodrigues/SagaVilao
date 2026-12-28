using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Texturas cartoon geradas proceduralmente em tempo de execucao
/// (originais do projeto, sem custo e sem dependencia de arquivos).
/// Fontes gratuitas CC0 pesquisadas para troca futura estao em
/// TEXTURES.md na raiz do projeto (Kenney, ambientCG, Poly Haven).
/// </summary>
public static class SagaTextures
{
    public enum Kind { Grass, Stone, Wood, Fabric, Metal, Leaf, Skin, Paper, Cobble, Roof }

    static readonly Dictionary<string, Texture2D> Cache = new Dictionary<string, Texture2D>();
    const int Size = 256;

    public static Material MaterialFor(Kind kind, Color tint, float tiling = 1f)
    {
        var mat = new Material(Shader.Find("Standard"));
        mat.mainTexture = Get(kind);
        mat.color = tint;
        mat.mainTextureScale = new Vector2(tiling, tiling);
        mat.SetFloat("_Glossiness", kind == Kind.Metal ? 0.65f : 0.28f);
        if (kind == Kind.Metal) mat.SetFloat("_Metallic", 0.75f);
        return mat;
    }

    public static void Apply(GameObject go, Kind kind, Color tint, float tiling = 1f)
    {
        Renderer r = go.GetComponent<Renderer>();
        if (r != null) r.material = MaterialFor(kind, tint, tiling);
    }

    static Texture2D Get(Kind kind)
    {
        string key = kind.ToString();
        Texture2D tex;
        if (Cache.TryGetValue(key, out tex)) return tex;
        tex = new Texture2D(Size, Size, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;
        var rng = new System.Random(1234 + (int)kind * 777);
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
                tex.SetPixel(x, y, Pixel(kind, x, y, rng));
        tex.Apply();
        Cache[key] = tex;
        return tex;
    }

    static float Noise(int x, int y, int seed)
    {
        unchecked
        {
            int h = x * 374761393 + y * 668265263 + seed * 1274126177;
            h = (h ^ (h >> 13)) * 1274126177;
            return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
        }
    }

    static Color Pixel(Kind kind, int x, int y, System.Random rng)
    {
        float n = Noise(x / 4, y / 4, (int)kind);
        float fine = Noise(x, y, (int)kind + 50);
        switch (kind)
        {
            case Kind.Grass:
            {
                float blade = (x + (int)(Noise(x / 8, y / 8, 3) * 10f)) % 7 == 0 ? 0.22f : 0f;
                float v = 0.72f + n * 0.4f + fine * 0.12f + blade;
                return new Color(0.42f * v, 1.02f * v, 0.42f * v);
            }
            case Kind.Stone:
            {
                int cx = (x / 64) % 2 == 0 ? x % 64 : (x + 32) % 64;
                int cy = y % 64;
                float edge = Mathf.Min(Mathf.Min(cx, 64 - cx), Mathf.Min(cy, 64 - cy));
                float v = edge < 4f ? 0.42f : 0.78f + n * 0.3f;
                return new Color(v, v * 0.99f, v * 1.04f);
            }
            case Kind.Wood:
            {
                int plank = y / 64;
                float grain = Mathf.Sin((x + Noise(x / 16, plank, 7) * 22f) * 0.55f) * 0.08f;
                float seam = y % 64 < 3 ? -0.3f : 0f;
                float v = 0.82f + grain + n * 0.18f + seam;
                return new Color(0.98f * v, 0.78f * v, 0.55f * v);
            }
            case Kind.Fabric:
            {
                float weave = ((x / 3) + (y / 3)) % 2 == 0 ? 0.06f : -0.06f;
                float stripe = y % 64 < 8 ? 0.16f : 0f;
                float v = 0.9f + weave + stripe + fine * 0.06f;
                return new Color(v, v, v);
            }
            case Kind.Metal:
            {
                float brush = Noise(x, y / 24, 11) * 0.16f;
                float rivet = (x % 64 < 5 && y % 64 < 5) ? -0.35f : 0f;
                float v = 0.82f + brush + rivet;
                return new Color(v * 0.96f, v * 0.99f, v * 1.06f);
            }
            case Kind.Leaf:
            {
                float blob = Noise(x / 18, y / 18, 13);
                float v = blob > 0.55f ? 1.02f : 0.68f + n * 0.25f;
                return new Color(0.5f * v, 0.92f * v, 0.48f * v);
            }
            case Kind.Paper:
            {
                // Pagina de livro antigo: creme, linhas de texto, margem.
                float line = (y % 18 < 3 && x > 26 && x < 230 &&
                              Noise(x / 22, y / 18, 21) > 0.18f) ? -0.34f : 0f;
                float margin = (x == 20 || x == 21) ? -0.22f : 0f;
                float stain = Noise(x / 42, y / 42, 23) > 0.78f ? -0.1f : 0f;
                float v = 0.97f + fine * 0.04f + line + margin + stain;
                return new Color(v, v * 0.93f, v * 0.78f);
            }
            case Kind.Cobble:
            {
                int cx = x % 52, cy = y % 52;
                float d = Mathf.Abs(cx - 26) + Mathf.Abs(cy - 26);
                float v = d > 24f ? 0.62f : 0.8f + n * 0.22f;
                return new Color(v * 0.94f, v * 0.93f, v * 1.02f);
            }
            case Kind.Roof:
            {
                int row = y / 42;
                float shingle = ((x + row * 26) % 52 < 4 || y % 42 < 4) ? -0.3f : 0f;
                float v = 0.88f + n * 0.2f + shingle;
                return new Color(v, v * 0.72f, v * 0.62f);
            }
            default: // Skin
            {
                float v = 0.96f + fine * 0.05f;
                return new Color(v, v * 0.97f, v * 0.94f);
            }
        }
    }
}
