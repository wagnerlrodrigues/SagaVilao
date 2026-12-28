using UnityEngine;

/// <summary>Capitulos 4 e 5: Biblioteca das Edicoes e Castelo do Ultimo Capitulo.</summary>
public class Chapter45Objective : MonoBehaviour
{
    public int Mode;
    int left;
    bool done;
    void Start()
    {
        left = FindObjectsOfType<ForestEnemy>().Length;
        SagaStory.SetObjective(Mode == 4
            ? "Derrote os Revisores e a Editora-Chefe (" + left + " restantes)"
            : "Derrote a guarda final do castelo (" + left + " restantes)",
            new Vector3(0f, 0f, 16f));
    }
    public void EnemyDown()
    {
        left = left > 0 ? left - 1 : 0;
        if (left > 0)
        {
            SagaFeedback.Toast("Restam " + left + " guardioes.", 2.2f);
            SagaStory.SetObjective("Derrote os guardioes restantes (" + left + ")",
                new Vector3(0f, 0f, 20f));
        }
        else if (!done)
        {
            done = true;
            GameObject gate = GameObject.Find("PortaoFinal");
            if (gate != null) Destroy(gate);
            SagaStory.SetObjective(Mode == 4
                ? "Saia pela porta norte da biblioteca"
                : "Atravesse o portao para a ultima pagina",
                new Vector3(0f, 0f, 34f));
            SagaStory.Play(null,
                SagaStory.L(SagaStory.Speaker.Narrador, Mode == 4
                    ? "A Editora-Chefe caiu! Ninguem revisa mais nada aqui!"
                    : "A guarda final caiu! So resta a ultima pagina..."),
                SagaStory.L(SagaStory.Speaker.Vilao, Mode == 4
                    ? "Porta norte. O castelo me espera."
                    : "E nela, o meu chefao. Vamos ao final."));
        }
    }
    void Update()
    {
        VillainController p = VillainController.Instance;
        if (done && p != null && p.transform.position.z > 34f)
        {
            done = false;
            if (Mode == 4)
            {
                SagaProgress.AddFragments(100);
                bool up4 = SagaProgress.RegisterChapterClear(4);
                SagaStory.ClearObjective();
                SagaFeedback.Toast("Capitulo 4 concluido! +100 Fragmentos.", 4f);
                SagaScript.ChapterOutro(4, SagaProgress.UnlockedLevel, up4,
                    () => SagaMode.Load(5));
            }
            else
            {
                SagaProgress.AddFragments(120);
                bool up5 = SagaProgress.RegisterChapterClear(5);
                SagaProgress.SetSelectedLevel(10);
                SagaStory.ClearObjective();
                SagaFeedback.Toast("Capitulo 5 concluido! +120 Fragmentos.", 4f);
                SagaScript.ChapterOutro(5, SagaProgress.UnlockedLevel, up5,
                    () => SagaMode.Load(0));
            }
        }
    }
}

public class Chapter45Enemy : ForestEnemy
{
    protected override void Die()
    {
        Chapter45Objective obj = FindObjectOfType<Chapter45Objective>();
        if (obj != null) obj.EnemyDown();
        base.Die();
    }
}

public static class Chapter45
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
    static void Enemy(Vector3 pos, Color robe, float hp, float dmg, float speed, int drop, float scale = 1f)
    {
        GameObject root = new GameObject("Guardiao");
        root.transform.position = pos;
        Part(root, PrimitiveType.Capsule, "Body", new Vector3(0f, 1.0f * scale, 0f),
            new Vector3(0.75f * scale, 1.05f * scale, 0.75f * scale), robe);
        Part(root, PrimitiveType.Sphere, "Head", new Vector3(0f, 2.0f * scale, 0f),
            new Vector3(0.52f * scale, 0.52f * scale, 0.52f * scale),
            new Color(0.96f, 0.8f, 0.64f));
        Part(root, PrimitiveType.Cylinder, "Hat", new Vector3(0f, 2.3f * scale, 0f),
            new Vector3(0.72f * scale, 0.34f * scale, 0.72f * scale), robe);
        Part(root, PrimitiveType.Cube, "Book", new Vector3(0.55f * scale, 1.15f * scale, 0.35f),
            new Vector3(0.55f, 0.75f, 0.16f), new Color(0.98f, 0.94f, 0.82f));
        var e = root.AddComponent<Chapter45Enemy>();
        e.MaxHealth = hp; e.AttackDamage = dmg; e.MoveSpeed = speed;
        e.AttackRange = 2.1f; e.Bounds = 60f; e.Drop = drop; e.AggroRange = 22f;
    }
    static void Shelf(Vector3 pos, float rotY)
    {
        GameObject root = new GameObject("Estante");
        root.transform.position = pos;
        root.transform.rotation = Quaternion.Euler(0f, rotY, 0f);
        Color[] covers = { new Color(0.9f,0.4f,0.45f), new Color(0.4f,0.65f,0.98f),
            new Color(0.5f,0.9f,0.55f), new Color(0.98f,0.8f,0.35f),
            new Color(0.75f,0.5f,0.98f), new Color(0.98f,0.65f,0.4f) };
        GameObject frame = Prim(PrimitiveType.Cube, "Moldura", pos + Vector3.up * 2.2f,
            new Vector3(5.2f, 4.4f, 0.8f), Color.white, SagaTextures.Kind.Wood, 2f);
        frame.transform.SetParent(root.transform, true);
        frame.transform.localRotation = Quaternion.identity;
        for (int row = 0; row < 3; row++)
            for (int i = 0; i < 8; i++)
            {
                Vector3 local = new Vector3(i * 0.58f - 2.03f, 1.05f + row * 1.25f, 0.48f);
                GameObject book = Prim(PrimitiveType.Cube, "Livro",
                    pos + root.transform.TransformVector(local),
                    new Vector3(0.42f, 0.95f, 0.18f), covers[(i + row) % covers.Length],
                    SagaTextures.Kind.Fabric, 1f, false);
                book.transform.SetParent(root.transform, true);
                book.transform.localRotation = Quaternion.identity;
            }
    }
    static void Tower(Vector3 pos, Color roof)
    {
        Prim(PrimitiveType.Cylinder, "Torre", pos + Vector3.up * 4.5f,
            new Vector3(4.6f, 9f, 4.6f), Color.white, SagaTextures.Kind.Stone, 3f);
        GameObject cone = Prim(PrimitiveType.Cylinder, "TelhadoTorre", pos + Vector3.up * 10.2f,
            new Vector3(0.4f, 2.6f, 0.4f), roof);
        cone.transform.localScale = new Vector3(5.6f, 2.6f, 5.6f);
        // cone via esfera achatada como cupula cartoon
        Prim(PrimitiveType.Sphere, "Cupula", pos + Vector3.up * 9.6f,
            new Vector3(5.4f, 3.4f, 5.4f), roof, SagaTextures.Kind.Fabric, 2f, false);
        Prim(PrimitiveType.Cube, "JanelaTorre", pos + new Vector3(0f, 6.5f, -2.32f),
            new Vector3(0.9f, 1.4f, 0.15f), new Color(1f, 0.85f, 0.45f), null, 1f, false);
    }

    public static void BuildLibrary()
    {
        Prim(PrimitiveType.Cube, "Arena", new Vector3(0f, -0.25f, 8f),
            new Vector3(48f, 0.5f, 64f), new Color(0.82f, 0.68f, 0.9f),
            SagaTextures.Kind.Paper, 12f);
        Prim(PrimitiveType.Cube, "Tapete", new Vector3(0f, 0.04f, 8f),
            new Vector3(6f, 0.05f, 58f), new Color(0.62f, 0.35f, 0.9f),
            SagaTextures.Kind.Fabric, 6f, false);
        for (int i = 0; i < 5; i++)
        {
            Shelf(new Vector3(-13f, 0f, -8f + i * 11f), 90f);
            Shelf(new Vector3(13f, 0f, -8f + i * 11f), -90f);
        }
        for (int i = 0; i < 6; i++)
        {
            SagaVisuals.Prop("Lanterna", new Vector3(i % 2 == 0 ? -5.5f : 5.5f, 0f, -12f + i * 9f), 0f, 1f);
            SagaVisuals.Prop("NuvemFofa", new Vector3((i % 2 == 0 ? -1 : 1) * 20f, 13f + i, i * 9f), i * 19f, 1.6f);
        }
        Prim(PrimitiveType.Cube, "PortaoFinal", new Vector3(0f, 1.6f, 32f),
            new Vector3(9f, 3.2f, 0.8f), new Color(0.45f, 0.28f, 0.65f),
            SagaTextures.Kind.Wood, 3f);
        Prim(PrimitiveType.Cube, "ParedeN", new Vector3(0f, 2f, 38f),
            new Vector3(48f, 4f, 1f), Color.white, SagaTextures.Kind.Stone, 8f);
        Prim(PrimitiveType.Cube, "ParedeS", new Vector3(0f, 2f, -20f),
            new Vector3(48f, 4f, 1f), Color.white, SagaTextures.Kind.Stone, 8f);
        Enemy(new Vector3(-5f, 0f, 2f), new Color(0.45f, 0.35f, 0.85f), 70f, 10f, 3.4f, 12);
        Enemy(new Vector3(5f, 0f, 8f), new Color(0.45f, 0.35f, 0.85f), 70f, 10f, 3.4f, 12);
        Enemy(new Vector3(-4f, 0f, 16f), new Color(0.35f, 0.55f, 0.9f), 85f, 12f, 3.6f, 16);
        Enemy(new Vector3(4f, 0f, 20f), new Color(0.35f, 0.55f, 0.9f), 85f, 12f, 3.6f, 16);
        Enemy(new Vector3(0f, 0f, 27f), new Color(0.85f, 0.3f, 0.55f), 240f, 16f, 3.0f, 45, 1.5f);
        Vector3[] gems = { new Vector3(-8f,1.1f,-6f), new Vector3(8f,1.1f,12f), new Vector3(0f,1.2f,23f) };
        foreach (Vector3 p in gems)
        {
            GameObject g = SagaVisuals.Prop("Fragmento", p, 0f, 0.9f);
            if (g != null) g.AddComponent<InkPickup>();
        }
    }

    public static void BuildCastle()
    {
        Prim(PrimitiveType.Cube, "Arena", new Vector3(0f, -0.25f, 8f),
            new Vector3(52f, 0.5f, 64f), Color.white, SagaTextures.Kind.Grass, 16f);
        Prim(PrimitiveType.Cube, "EstradaCastelo", new Vector3(0f, 0.04f, 8f),
            new Vector3(7f, 0.05f, 58f), Color.white, SagaTextures.Kind.Cobble, 8f, false);
        // Fachada do castelo
        Prim(PrimitiveType.Cube, "Castelo", new Vector3(0f, 5f, 40f),
            new Vector3(30f, 10f, 5f), new Color(0.94f, 0.9f, 0.98f),
            SagaTextures.Kind.Stone, 6f);
        Tower(new Vector3(-16f, 0f, 38f), new Color(0.55f, 0.35f, 0.95f));
        Tower(new Vector3(16f, 0f, 38f), new Color(0.4f, 0.6f, 0.98f));
        Tower(new Vector3(0f, 0f, 43f), new Color(0.95f, 0.5f, 0.65f));
        // Janelas douradas acesas na fachada (acendem no bloom).
        for (int i = -2; i <= 2; i++)
        {
            if (i == 0) continue;
            GameObject win = Prim(PrimitiveType.Cube, "JanelaCastelo",
                new Vector3(i * 5.5f, 6.5f, 37.4f), new Vector3(1.4f, 2.2f, 0.2f),
                new Color(1.6f, 1.15f, 0.4f), null, 1f, false);
            var wm = win.GetComponent<Renderer>().sharedMaterial;
            if (wm.HasProperty("_EmissionColor"))
            {
                wm.SetColor("_EmissionColor", new Color(1.8f, 1.25f, 0.45f));
                wm.SetFloat("_EmissionStrength", 1.6f);
            }
        }
        Prim(PrimitiveType.Cube, "PortaoFinal", new Vector3(0f, 2.2f, 32f),
            new Vector3(8f, 4.4f, 0.9f), new Color(0.4f, 0.26f, 0.55f),
            SagaTextures.Kind.Wood, 3f);
        GameObject rainbow = SagaVisuals.Prop("ArcoIris", new Vector3(0f, 0.2f, 33f), 0f, 2.1f);
        if (rainbow != null) rainbow.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        for (int i = 0; i < 8; i++)
        {
            float z = -14f + i * 6.5f;
            SagaVisuals.Prop("ArvoreFofa", new Vector3(-11f, 0f, z), i * 31f, 1.25f);
            SagaVisuals.Prop("ArvoreFofa", new Vector3(11f, 0f, z), i * 47f, 1.25f);
            SagaVisuals.Prop("Lanterna", new Vector3(i % 2 == 0 ? -4.8f : 4.8f, 0f, z), 0f, 1f);
            SagaVisuals.Prop("Flores", new Vector3(i % 2 == 0 ? 6.5f : -6.5f, 0f, z + 2f), i * 13f, 1.3f);
            SagaVisuals.Prop("NuvemFofa", new Vector3((i % 2 == 0 ? -1 : 1) * 30f, 18f + (i % 3) * 2f, z), i * 17f, 1.8f);
        }
        Prim(PrimitiveType.Cube, "ParedeS", new Vector3(0f, 2f, -20f),
            new Vector3(52f, 4f, 1f), Color.white, SagaTextures.Kind.Stone, 8f);
        Enemy(new Vector3(-5f, 0f, 0f), new Color(0.3f, 0.45f, 0.95f), 95f, 13f, 3.7f, 18, 1.1f);
        Enemy(new Vector3(5f, 0f, 6f), new Color(0.3f, 0.45f, 0.95f), 95f, 13f, 3.7f, 18, 1.1f);
        Enemy(new Vector3(-4f, 0f, 14f), new Color(0.55f, 0.35f, 0.9f), 115f, 15f, 3.9f, 24, 1.2f);
        Enemy(new Vector3(4f, 0f, 20f), new Color(0.55f, 0.35f, 0.9f), 115f, 15f, 3.9f, 24, 1.2f);
        Enemy(new Vector3(0f, 0f, 27f), new Color(0.95f, 0.72f, 0.25f), 280f, 18f, 3.2f, 60, 1.65f);
        Vector3[] gems = { new Vector3(-8f,1.1f,-8f), new Vector3(8f,1.1f,10f), new Vector3(0f,1.2f,23f) };
        foreach (Vector3 p in gems)
        {
            GameObject g = SagaVisuals.Prop("Fragmento", p, 0f, 0.9f);
            if (g != null) g.AddComponent<InkPickup>();
        }
    }
}
