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
        RenderSettings.ambientIntensity = 1.05f;
        Light sun = Object.FindObjectOfType<Light>();
        if (sun != null && sun.type == LightType.Directional)
        {
            sun.color = Sun;
            sun.intensity = 1.35f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.72f;
            sun.transform.rotation = Quaternion.Euler(52f, -38f, 0f);
        }
        QualitySettings.shadowDistance = 85f;
        QualitySettings.shadowResolution = ShadowResolution.High;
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
