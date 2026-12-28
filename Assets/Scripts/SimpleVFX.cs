using UnityEngine;

/// <summary>Efeitos procedurais simples (discos, cones de golpe, numeros de dano).</summary>
public static class SimpleVFX
{
    class VfxLife : MonoBehaviour
    {
        public float Duration = 0.3f;
        public float Grow = 0f;
        public Vector3 Rise = Vector3.zero;
        float age;
        Material mat;
        Color baseColor;
        Vector3 startScale;

        void Start()
        {
            startScale = transform.localScale;
            Renderer r = GetComponent<Renderer>();
            if (r != null) { mat = r.material; baseColor = mat.color; }
        }

        void Update()
        {
            age += Time.deltaTime;
            float t = Mathf.Clamp01(age / Duration);
            if (Grow != 0f) transform.localScale = startScale * (1f + Grow * t);
            transform.position += Rise * Time.deltaTime;
            if (mat != null)
            {
                Color c = baseColor; c.a = baseColor.a * (1f - t);
                mat.color = c;
            }
            if (age >= Duration) Destroy(gameObject);
        }
    }

    public static Material ParticleMat(Color color)
    {
        Shader s = Shader.Find("Particles/Standard Unlit");
        if (s == null) s = Shader.Find("Sprites/Default");
        var m = new Material(s);
        m.color = color;
        return m;
    }

    static Material TransparentMat(Color color)
    {
        Shader s = Shader.Find("Sprites/Default");
        if (s == null) s = Shader.Find("Standard");
        var m = new Material(s);
        m.color = color;
        return m;
    }

    public static void SpawnDisc(Vector3 pos, float radius, Color color, float duration = 0.35f)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = "VFX_Disc";
        Object.Destroy(go.GetComponent<Collider>());
        go.transform.position = pos + Vector3.up * 0.06f;
        go.transform.localScale = new Vector3(radius * 2f, 0.03f, radius * 2f);
        go.GetComponent<Renderer>().material = TransparentMat(color);
        var life = go.AddComponent<VfxLife>();
        life.Duration = duration; life.Grow = 0.15f;
    }

    /// <summary>Leque (cone) no chao mostrando a area do golpe.</summary>
    public static void SpawnCone(Vector3 origin, Vector3 forward, float range, float angleDegrees, Color color, float duration = 0.22f)
    {
        var go = new GameObject("VFX_Cone");
        go.transform.position = origin + Vector3.up * 0.08f;
        Vector3 f = forward; f.y = 0f;
        if (f.sqrMagnitude > 0.001f) go.transform.rotation = Quaternion.LookRotation(f.normalized);

        const int segments = 16;
        var verts = new Vector3[segments + 2];
        var tris = new int[segments * 3];
        verts[0] = Vector3.zero;
        float half = angleDegrees * 0.5f;
        for (int i = 0; i <= segments; i++)
        {
            float a = Mathf.Deg2Rad * Mathf.Lerp(-half, half, (float)i / segments);
            verts[i + 1] = new Vector3(Mathf.Sin(a) * range, 0f, Mathf.Cos(a) * range);
        }
        for (int i = 0; i < segments; i++)
        {
            tris[i * 3] = 0; tris[i * 3 + 1] = i + 2; tris[i * 3 + 2] = i + 1;
        }
        var mesh = new Mesh();
        mesh.vertices = verts; mesh.triangles = tris; mesh.RecalculateNormals();
        go.AddComponent<MeshFilter>().mesh = mesh;
        go.AddComponent<MeshRenderer>().material = TransparentMat(color);
        var life = go.AddComponent<VfxLife>();
        life.Duration = duration;
    }

    /// <summary>Onda de energia: anel que expande a partir do impacto.</summary>
    public static void SpawnRing(Vector3 pos, Color color, float maxRadius = 3f, float duration = 0.45f)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = "VFX_Ring";
        Object.Destroy(go.GetComponent<Collider>());
        go.transform.position = pos + Vector3.up * 0.1f;
        go.transform.localScale = new Vector3(0.4f, 0.05f, 0.4f);
        go.GetComponent<Renderer>().material = TransparentMat(color);
        RingMover mover = go.AddComponent<RingMover>();
        mover.MaxRadius = maxRadius;
        mover.Duration = duration;
        // Nucleo brilhante no centro.
        SpawnDisc(pos, maxRadius * 0.32f,
            new Color(color.r, color.g, color.b, 0.75f), duration * 0.7f);
    }

    /// <summary>Raio elemental quebrado entre dois pontos.</summary>
    public static void Lightning(Vector3 from, Vector3 to, Color color)
    {
        int segments = 6;
        Vector3 prev = from;
        for (int i = 1; i <= segments; i++)
        {
            float t = i / (float)segments;
            Vector3 point = Vector3.Lerp(from, to, t);
            if (i < segments)
                point += new Vector3((Random.value - 0.5f) * 0.55f,
                    (Random.value - 0.5f) * 0.4f, (Random.value - 0.5f) * 0.55f);
            Segment(prev, point, color, 0.055f);
            prev = point;
        }
    }

    static void Segment(Vector3 a, Vector3 b, Color color, float thickness)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "VFX_Bolt";
        Object.Destroy(go.GetComponent<Collider>());
        Vector3 mid = (a + b) * 0.5f;
        go.transform.position = mid;
        Vector3 dir = b - a;
        go.transform.localScale = new Vector3(thickness, thickness, dir.magnitude);
        if (dir.sqrMagnitude > 0.001f)
            go.transform.rotation = Quaternion.LookRotation(dir.normalized);
        go.GetComponent<Renderer>().material = TransparentMat(color);
        var life = go.AddComponent<VfxLife>();
        life.Duration = 0.16f;
    }

    /// <summary>Rastro curto (ponta da espada, aura, buff).</summary>
    public static void TrailPuff(Vector3 pos, Color color, float size = 0.16f)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "VFX_Trail";
        Object.Destroy(go.GetComponent<Collider>());
        go.transform.position = pos;
        go.transform.localScale = new Vector3(size, size, size);
        go.GetComponent<Renderer>().material = TransparentMat(color);
        var life = go.AddComponent<VfxLife>();
        life.Duration = 0.24f;
        life.Grow = 1.6f;
    }

    /// <summary>Explosao de particulas simples (esferinhas com gravidade).</summary>
    public static void Burst(Vector3 pos, Color color, int count = 12)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject p = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            p.name = "VFXParticle";
            Collider c = p.GetComponent<Collider>();
            if (c != null) Object.Destroy(c);
            float size = 0.07f + Random.value * 0.09f;
            p.transform.position = pos;
            p.transform.localScale = new Vector3(size, size, size);
            Renderer r = p.GetComponent<Renderer>();
            if (r != null) r.material = OpaqueMat(color);
            ParticleMover mover = p.AddComponent<ParticleMover>();
            mover.Velocity = new Vector3(
                (Random.value - 0.5f) * 4.4f,
                1.6f + Random.value * 2.8f,
                (Random.value - 0.5f) * 4.4f);
            mover.Life = 0.45f + Random.value * 0.35f;
        }
    }

    public static void SpawnDamageNumber(Vector3 pos, float amount, Color color)
    {
        var go = new GameObject("VFX_Damage");
        go.transform.position = pos + Vector3.up * 1.9f;
        var tm = go.AddComponent<TextMesh>();
        tm.text = Mathf.RoundToInt(amount).ToString();
        tm.fontSize = 48; tm.characterSize = 0.09f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.color = color;
        var life = go.AddComponent<VfxLife>();
        life.Duration = 0.7f; life.Rise = Vector3.up * 1.4f;
        if (Camera.main != null) go.transform.rotation = Camera.main.transform.rotation;
    }

    public static Material OpaqueMat(Color color)
    {
        var m = new Material(SagaTextures.ToonShader);
        m.color = color;
        return m;
    }
}

public class ParticleMover : MonoBehaviour
{
    public Vector3 Velocity;
    public float Life = 0.6f;
    void Update()
    {
        Life -= Time.deltaTime;
        Velocity.y -= 9f * Time.deltaTime;
        transform.position += Velocity * Time.deltaTime;
        if (Life <= 0f) Destroy(gameObject);
    }
}

public class RingMover : MonoBehaviour
{
    public float MaxRadius = 3f;
    public float Duration = 0.45f;
    float age;
    void Update()
    {
        age += Time.deltaTime;
        float t = Mathf.Clamp01(age / Duration);
        float ease = 1f - (1f - t) * (1f - t);
        float r = Mathf.Lerp(0.2f, MaxRadius, ease);
        transform.localScale = new Vector3(r * 2f, 0.05f * (1f - t * 0.6f), r * 2f);
        if (age >= Duration) Destroy(gameObject);
    }
}
