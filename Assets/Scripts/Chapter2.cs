using UnityEngine;

/// <summary>Capitulo 2: Floresta do Atalho.</summary>
public class ForestEnemy : Enemy
{
    public int Drop = 6;
    public float AggroRange = 16f;
    protected override void Die()
    {
        SagaProgress.AddFragments(Drop);
        SagaFeedback.Toast("+" + Drop + " Fragmentos", 1.6f);
        base.Die();
        Destroy(gameObject, 0.1f);
    }
    protected override void Update()
    {
        VillainController p = VillainController.Instance;
        if (p != null && Vector3.Distance(transform.position, p.transform.position) > AggroRange)
            return;
        base.Update();
    }
}

public class GuardianObjective : MonoBehaviour
{
    bool done;
    void Start()
    {
        SagaStory.SetObjective("Siga a trilha e derrote o Guardiao do Atalho",
            new Vector3(0f, 0f, 40f));
    }
    public void GuardianDown()
    {
        if (done) return;
        done = true;
        GameObject gate = GameObject.Find("PortaoGalhos");
        if (gate != null) Destroy(gate);
        SagaStory.SetObjective("Saia pela clareira ao norte", new Vector3(0f, 0f, 74f));
        SagaStory.Play(null,
            SagaStory.L(SagaStory.Speaker.Narrador,
                "O Guardiao caiu! O atalho era meu, Vilao! Meu!"),
            SagaStory.L(SagaStory.Speaker.Vilao,
                "Era. Agora e a minha estrada. Clareira ao norte, la vou eu."));
    }
    void Update()
    {
        VillainController p = VillainController.Instance;
        if (done && p != null && p.transform.position.z > 72f)
        {
            done = false;
            SagaProgress.AddFragments(60);
            bool up = SagaProgress.RegisterChapterClear(2);
            SagaStory.ClearObjective();
            SagaFeedback.Toast("Capitulo 2 concluido! +60 Fragmentos.", 4f);
            SagaScript.ChapterOutro(2, SagaProgress.UnlockedLevel, up,
                () => SagaMode.Load(0));
        }
    }
}

public class Guardian : ForestEnemy
{
    bool summoned;
    protected override void Update()
    {
        if (!summoned && Health < MaxHealth * 0.5f && IsAlive)
        {
            summoned = true;
            SagaFeedback.Toast("Guardiao: \"Lobos! A floresta defende o atalho!\"", 3f);
            Chapter2.SpawnWolf(transform.position + new Vector3(-6f, 0f, 4f));
            Chapter2.SpawnWolf(transform.position + new Vector3(6f, 0f, 4f));
            MoveSpeed *= 1.25f;
        }
        base.Update();
    }
    protected override void Die()
    {
        GuardianObjective obj = FindObjectOfType<GuardianObjective>();
        if (obj != null) obj.GuardianDown();
        base.Die();
    }
}

public static class Chapter2
{
    static GameObject Prim(PrimitiveType t, string n, Vector3 pos, Vector3 scale,
        Color c, SagaTextures.Kind? tex = null, float tiling = 1f, bool collider = true)
    {
        GameObject go = GameObject.CreatePrimitive(t);
        go.name = n; go.transform.position = pos; go.transform.localScale = scale;
        if (tex.HasValue) SagaTextures.Apply(go, tex.Value, c, tiling);
        else go.GetComponent<Renderer>().material = SimpleVFX.OpaqueMat(c);
        if (!collider) Object.Destroy(go.GetComponent<Collider>());
        return go;
    }

    static GameObject Part(GameObject root, PrimitiveType t, string n, Vector3 local,
        Vector3 scale, Color c)
    {
        GameObject go = Prim(t, n, root.transform.position + local, scale, c, null, 1f, false);
        go.transform.SetParent(root.transform, true);
        return go;
    }

    public static void SpawnWolf(Vector3 pos)
    {
        GameObject root = new GameObject("LoboDeMargem");
        root.transform.position = pos;
        Color fur = new Color(0.42f, 0.4f, 0.62f);
        Part(root, PrimitiveType.Capsule, "Body", new Vector3(0f, 0.62f, 0f),
            new Vector3(0.62f, 0.95f, 0.62f), fur).transform.localRotation =
            Quaternion.Euler(90f, 0f, 0f);
        Part(root, PrimitiveType.Sphere, "Head", new Vector3(0f, 0.82f, 0.72f),
            new Vector3(0.55f, 0.5f, 0.62f), fur);
        Part(root, PrimitiveType.Sphere, "EarL", new Vector3(-0.18f, 1.18f, 0.62f),
            new Vector3(0.2f, 0.36f, 0.2f), fur);
        Part(root, PrimitiveType.Sphere, "EarR", new Vector3(0.18f, 1.18f, 0.62f),
            new Vector3(0.2f, 0.36f, 0.2f), fur);
        Part(root, PrimitiveType.Sphere, "EyeL", new Vector3(-0.14f, 0.9f, 1.0f),
            new Vector3(0.1f, 0.1f, 0.1f), new Color(1f, 0.75f, 0.25f));
        Part(root, PrimitiveType.Sphere, "EyeR", new Vector3(0.14f, 0.9f, 1.0f),
            new Vector3(0.1f, 0.1f, 0.1f), new Color(1f, 0.75f, 0.25f));
        for (int i = 0; i < 4; i++)
            Part(root, PrimitiveType.Cylinder, "Leg" + i,
                new Vector3(i % 2 == 0 ? -0.24f : 0.24f, 0.28f, i < 2 ? 0.42f : -0.42f),
                new Vector3(0.16f, 0.56f, 0.16f), fur);
        var e = root.AddComponent<ForestEnemy>();
        e.MaxHealth = 35f; e.MoveSpeed = 4.2f; e.AttackDamage = 7f;
        e.AttackRange = 1.7f; e.TelegraphTime = 0.35f; e.Bounds = 80f; e.Drop = 6;
    }

    static void SpawnHunter(Vector3 pos)
    {
        GameObject root = new GameObject("CacadorDeRodape");
        root.transform.position = pos;
        Part(root, PrimitiveType.Capsule, "Body", new Vector3(0f, 0.95f, 0f),
            new Vector3(0.62f, 0.95f, 0.62f), new Color(0.3f, 0.62f, 0.38f));
        Part(root, PrimitiveType.Sphere, "Head", new Vector3(0f, 1.78f, 0f),
            new Vector3(0.46f, 0.46f, 0.46f), new Color(0.96f, 0.8f, 0.64f));
        Part(root, PrimitiveType.Cylinder, "Hat", new Vector3(0f, 2.12f, 0f),
            new Vector3(0.62f, 0.55f, 0.62f), new Color(0.22f, 0.5f, 0.3f));
        GameObject bow = Part(root, PrimitiveType.Cube, "Arco", new Vector3(0.48f, 1.15f, 0.25f),
            new Vector3(0.12f, 1.15f, 0.12f), new Color(0.5f, 0.34f, 0.18f));
        var e = root.AddComponent<ForestEnemy>();
        e.MaxHealth = 40f; e.MoveSpeed = 3.4f; e.AttackDamage = 8f;
        e.AttackRange = 2.1f; e.Bounds = 80f; e.Drop = 8; e.AggroRange = 20f;
    }

    static void SpawnGuardian(Vector3 pos)
    {
        GameObject root = new GameObject("GuardiaoDoAtalho");
        root.transform.position = pos;
        Part(root, PrimitiveType.Capsule, "Body", new Vector3(0f, 1.7f, 0f),
            new Vector3(1.55f, 1.8f, 1.55f), new Color(0.55f, 0.38f, 0.22f));
        Part(root, PrimitiveType.Sphere, "Head", new Vector3(0f, 3.35f, 0f),
            new Vector3(0.95f, 0.95f, 0.95f), new Color(0.96f, 0.8f, 0.64f));
        Part(root, PrimitiveType.Cylinder, "Hat", new Vector3(0f, 3.9f, 0f),
            new Vector3(1.5f, 0.28f, 1.5f), new Color(0.35f, 0.65f, 0.35f));
        Part(root, PrimitiveType.Cube, "AxeHandle", new Vector3(1.25f, 1.8f, 0.4f),
            new Vector3(0.18f, 2.8f, 0.18f), new Color(0.45f, 0.3f, 0.16f));
        Part(root, PrimitiveType.Cube, "AxeHead", new Vector3(1.62f, 3.05f, 0.4f),
            new Vector3(0.85f, 0.95f, 0.14f), new Color(0.78f, 0.82f, 0.9f));
        Part(root, PrimitiveType.Sphere, "Beard", new Vector3(0f, 2.95f, 0.38f),
            new Vector3(0.85f, 0.9f, 0.55f), new Color(0.92f, 0.9f, 0.85f));
        var e = root.AddComponent<Guardian>();
        e.MaxHealth = 190f; e.MoveSpeed = 2.7f; e.AttackDamage = 14f;
        e.AttackRange = 2.6f; e.TelegraphTime = 0.65f; e.Bounds = 80f; e.Drop = 30;
        e.AggroRange = 24f;
    }

    static Mesh WaterMesh(float width, float depth, int segX, int segZ)
    {
        var verts = new System.Collections.Generic.List<Vector3>();
        var uvs = new System.Collections.Generic.List<Vector2>();
        var tris = new System.Collections.Generic.List<int>();
        for (int z = 0; z <= segZ; z++)
            for (int x = 0; x <= segX; x++)
            {
                verts.Add(new Vector3(-width / 2f + width * x / segX, 0f,
                    -depth / 2f + depth * z / segZ));
                uvs.Add(new Vector2((float)x / segX, (float)z / segZ));
            }
        for (int z = 0; z < segZ; z++)
            for (int x = 0; x < segX; x++)
            {
                int a = z * (segX + 1) + x, b = a + 1, c = a + segX + 1, d = c + 1;
                tris.Add(a); tris.Add(c); tris.Add(b);
                tris.Add(b); tris.Add(c); tris.Add(d);
            }
        var mesh = new Mesh();
        mesh.SetVertices(verts); mesh.SetUVs(0, uvs); mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        return mesh;
    }

    public static void BuildForest()
    {
        Prim(PrimitiveType.Cube, "Arena", new Vector3(0f, -0.25f, 36f),
            new Vector3(56f, 0.5f, 92f), Color.white, SagaTextures.Kind.Grass, 22f);
        Prim(PrimitiveType.Cube, "Trilha", new Vector3(0f, 0.04f, 36f),
            new Vector3(4.8f, 0.05f, 88f), new Color(1.15f, 1.02f, 0.8f),
            SagaTextures.Kind.Paper, 8f, false);
        // Riacho estilizado: plano subdividido + shader Saga/Water
        // (ondas no vertice, espuma de borda via depth).
        {
            var water = new GameObject("Riacho");
            water.transform.position = new Vector3(0f, 0.14f, 34f);
            var mf = water.AddComponent<MeshFilter>();
            mf.sharedMesh = WaterMesh(52f, 3.6f, 52, 6);
            var mr = water.AddComponent<MeshRenderer>();
            Shader ws = Shader.Find("Saga/Water");
            if (ws == null) ws = Resources.Load<Shader>("Shaders/SagaWater");
            mr.sharedMaterial = ws != null ? new Material(ws)
                : SimpleVFX.OpaqueMat(new Color(0.4f, 0.78f, 0.98f));
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        var rng = new System.Random(7);
        for (int i = 0; i < 64; i++)
        {
            float z = -6f + i * 1.35f;
            float side = i % 2 == 0 ? -1f : 1f;
            float x = side * (8f + (float)rng.NextDouble() * 17f);
            SagaVisuals.Prop("ArvoreFofa", new Vector3(x, 0f, z), i * 29f,
                1.15f + (i % 4) * 0.28f);
            if (i % 3 == 0)
                SagaVisuals.Prop("Flores", new Vector3(side * (4.5f + (float)rng.NextDouble() * 5f), 0f, z + 1f), i * 17f, 1.25f);
            if (i % 5 == 0)
                SagaVisuals.Prop("Cogumelo", new Vector3(-side * (5.5f + (float)rng.NextDouble() * 6f), 0f, z), i * 41f, 0.95f);
            if (i % 8 == 0)
                SagaVisuals.Prop("Lanterna", new Vector3(side * 3.6f, 0f, z), 0f, 0.95f);
        }
        for (int i = 0; i < 8; i++)
            SagaVisuals.Prop("NuvemFofa", new Vector3((i % 2 == 0 ? -1 : 1) * (16f + i * 2f),
                14f + (i % 3) * 2f, i * 11f), i * 23f, 1.8f);

        // Cercas laterais de troncos (limites)
        Prim(PrimitiveType.Cube, "LimiteO", new Vector3(-27f, 1f, 36f),
            new Vector3(1f, 2f, 92f), Color.white, SagaTextures.Kind.Wood, 20f);
        Prim(PrimitiveType.Cube, "LimiteL", new Vector3(27f, 1f, 36f),
            new Vector3(1f, 2f, 92f), Color.white, SagaTextures.Kind.Wood, 20f);
        Prim(PrimitiveType.Cube, "LimiteS", new Vector3(0f, 1f, -8f),
            new Vector3(56f, 2f, 1f), Color.white, SagaTextures.Kind.Wood, 14f);
        Prim(PrimitiveType.Cube, "PortaoGalhos", new Vector3(0f, 1.4f, 70f),
            new Vector3(10f, 2.8f, 0.8f), new Color(0.45f, 0.62f, 0.35f),
            SagaTextures.Kind.Wood, 4f);
        Prim(PrimitiveType.Cube, "LimiteN", new Vector3(0f, 1f, 80f),
            new Vector3(56f, 2f, 1f), Color.white, SagaTextures.Kind.Wood, 14f);
        GameObject rainbow = SagaVisuals.Prop("ArcoIris", new Vector3(0f, 0.2f, 71f), 0f, 1.7f);
        if (rainbow != null) rainbow.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        // Placa
        Prim(PrimitiveType.Cube, "PlacaFloresta", new Vector3(3.6f, 1.5f, 2f),
            new Vector3(3.4f, 1.1f, 0.18f), new Color(0.98f, 0.92f, 0.75f),
            SagaTextures.Kind.Paper, 1f, false);

        SpawnWolf(new Vector3(-6f, 0f, 10f));
        SpawnWolf(new Vector3(7f, 0f, 14f));
        SpawnWolf(new Vector3(-3f, 0f, 24f));
        SpawnWolf(new Vector3(3f, 0f, 24f));
        SpawnHunter(new Vector3(-11f, 0f, 39f));
        SpawnHunter(new Vector3(11f, 0f, 41f));
        SpawnWolf(new Vector3(0f, 0f, 46f));
        SpawnGuardian(new Vector3(0f, 0f, 60f));

        Vector3[] gems = { new Vector3(-8f,1.1f,18f), new Vector3(9f,1.1f,30f),
            new Vector3(-12f,1.1f,48f), new Vector3(12f,1.1f,52f), new Vector3(0f,1.2f,66f) };
        foreach (Vector3 p in gems)
        {
            GameObject g = SagaVisuals.Prop("Fragmento", p, 0f, 0.85f);
            if (g != null) g.AddComponent<InkPickup>();
        }
    }
}
