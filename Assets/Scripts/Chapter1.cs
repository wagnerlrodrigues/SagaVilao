using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Modo de jogo: 0 = duelo na arena, 1 = Capitulo 1 (vila).</summary>
public static class SagaMode
{
    public static int Current
    {
        get { return PlayerPrefs.GetInt("saga_mode", 0); }
        set { PlayerPrefs.SetInt("saga_mode", value); PlayerPrefs.Save(); }
    }
    public static bool IsChapter { get { return Current == 1; } }
    public static void Load(int mode)
    {
        Current = mode;
        PlayerPrefs.SetInt("saga_autostart", 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

/// <summary>Guarda da vila: persegue de perto, nao renasce.</summary>
public class Guard : Enemy
{
    public float AggroRange = 13f;
    protected override void Die()
    {
        base.Die();
        ChapterObjective.GuardDown();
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

/// <summary>Aldeao: foge do Vilao gritando (toast ocasional).</summary>
public class Villager : MonoBehaviour
{
    float screamTimer;
    static readonly string[] Screams =
    {
        "Aldeao: \"O VILAO! Ele saiu do livro!\"",
        "Aldeao: \"Chamem o Heroi! Chamem o Heroi!\"",
        "Aldeao: \"Isso nao estava no capitulo um!\"",
        "Aldeao: \"Minha floreira! Naooo!\""
    };
    void Update()
    {
        VillainController p = VillainController.Instance;
        if (p == null) return;
        Vector3 away = transform.position - p.transform.position;
        away.y = 0f;
        float dist = away.magnitude;
        screamTimer -= Time.deltaTime;
        if (dist < 9f && dist > 0.01f)
        {
            transform.position += away.normalized * 3.4f * Time.deltaTime;
            transform.rotation = Quaternion.LookRotation(away.normalized);
            transform.position = new Vector3(
                Mathf.Clamp(transform.position.x, -27f, 27f), 0f,
                Mathf.Clamp(transform.position.z, -27f, 27f));
            if (screamTimer <= 0f)
            {
                screamTimer = 7f + Random.Range(0f, 6f);
                SagaFeedback.Toast(Screams[Random.Range(0, Screams.Length)], 2.2f);
            }
        }
    }
}

/// <summary>Objetivo do Capitulo 1: derrotar os guardas e sair pelo portao.</summary>
public class ChapterObjective : MonoBehaviour
{
    public static int GuardsLeft;
    static bool gateOpen;
    void Start()
    {
        GuardsLeft = FindObjectsOfType<Guard>().Length;
        gateOpen = false;
        SagaFeedback.Toast("Capitulo 1: Vila do Comeco Feliz. Derrote os guardas!", 4f);
    }
    public static void GuardDown()
    {
        GuardsLeft = GuardsLeft > 0 ? GuardsLeft - 1 : 0;
        if (GuardsLeft > 0)
            SagaFeedback.Toast("Guarda derrotado! Restam " + GuardsLeft + ".", 2.6f);
        else
        {
            gateOpen = true;
            SagaFeedback.Toast("Narrador: \"Isso nao estava escrito!\" O portao norte abriu: saia da vila!", 4.5f);
            GameObject gate = GameObject.Find("PortaoNorte");
            if (gate != null) Destroy(gate);
        }
    }
    void Update()
    {
        VillainController p = VillainController.Instance;
        if (p == null) return;
        if (gateOpen && p.transform.position.z > 29f)
        {
            gateOpen = false;
            SagaProgress.AddFragments(40);
            SagaFeedback.Toast("Capitulo 1 concluido! +40 Fragmentos. O Heroi vem ai...", 4f);
            SagaMode.Load(0);
        }
    }
}

/// <summary>Constroi a Vila do Comeco Feliz (Capitulo 1).</summary>
public static class Chapter1
{
    static GameObject Prim(PrimitiveType t, string n, Vector3 pos, Vector3 scale,
        Color c, SagaTextures.Kind? tex = null, float tiling = 1f, bool collider = true)
    {
        GameObject go = GameObject.CreatePrimitive(t);
        go.name = n;
        go.transform.position = pos;
        go.transform.localScale = scale;
        if (tex.HasValue) SagaTextures.Apply(go, tex.Value, c, tiling);
        else go.GetComponent<Renderer>().material = SimpleVFX.OpaqueMat(c);
        if (!collider) Object.Destroy(go.GetComponent<Collider>());
        return go;
    }

    static void House(Vector3 pos, float rotY, float scale, Color roofTint)
    {
        GameObject prefab = Resources.Load<GameObject>("Models/CasaVila");
        if (prefab != null)
        {
            GameObject h = Object.Instantiate(prefab);
            h.name = "Casa";
            h.transform.position = pos;
            h.transform.rotation = Quaternion.Euler(0f, rotY, 0f);
            h.transform.localScale = new Vector3(scale, scale, scale);
            foreach (Renderer r in h.GetComponentsInChildren<Renderer>())
                if (r.gameObject.name == "Telhado") r.material.color = roofTint;
            var col = h.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 1.5f, 0f);
            col.size = new Vector3(4.2f, 3f, 3.4f);
        }
        else
        {
            Prim(PrimitiveType.Cube, "Casa", pos + Vector3.up * 1.5f,
                new Vector3(4f, 3f, 3f), new Color(0.96f, 0.89f, 0.72f));
        }
    }

    static void Tree(Vector3 pos, float s)
    {
        Prim(PrimitiveType.Cylinder, "Tronco", pos + Vector3.up * 0.9f * s,
            new Vector3(0.45f * s, 1.8f * s, 0.45f * s), Color.white, SagaTextures.Kind.Wood, 1f);
        Prim(PrimitiveType.Sphere, "Copa", pos + Vector3.up * 2.6f * s,
            new Vector3(2.2f * s, 2.4f * s, 2.2f * s), new Color(0.35f, 0.72f, 0.38f),
            SagaTextures.Kind.Leaf, 2f, false);
    }

    static void Person(Vector3 pos, Color shirt, bool guard)
    {
        GameObject root = new GameObject(guard ? "Guarda" : "Aldeao");
        root.transform.position = pos;
        GameObject body = Prim(PrimitiveType.Capsule, "Body", pos + Vector3.up * 0.95f,
            new Vector3(0.62f, 0.95f, 0.62f), shirt, SagaTextures.Kind.Fabric, 1f, false);
        body.transform.SetParent(root.transform, true);
        GameObject head = Prim(PrimitiveType.Sphere, "Head", pos + Vector3.up * 1.78f,
            new Vector3(0.46f, 0.46f, 0.46f), new Color(0.96f, 0.8f, 0.64f),
            SagaTextures.Kind.Skin, 1f, false);
        head.transform.SetParent(root.transform, true);
        if (guard)
        {
            GameObject helm = Prim(PrimitiveType.Sphere, "Helm", pos + Vector3.up * 1.92f,
                new Vector3(0.54f, 0.4f, 0.54f), new Color(0.75f, 0.78f, 0.85f),
                SagaTextures.Kind.Metal, 1f, false);
            helm.transform.SetParent(root.transform, true);
            GameObject spear = Prim(PrimitiveType.Cylinder, "Lanca",
                pos + new Vector3(0.45f, 1.2f, 0.2f), new Vector3(0.07f, 2.4f, 0.07f),
                new Color(0.5f, 0.35f, 0.2f), SagaTextures.Kind.Wood, 1f, false);
            spear.transform.SetParent(root.transform, true);
            var g = root.AddComponent<Guard>();
            g.MaxHealth = 55f; g.MoveSpeed = 3.1f; g.AttackDamage = 9f;
            g.AttackRange = 1.9f; g.Bounds = 28f;
        }
        else root.AddComponent<Villager>();
    }

    public static void BuildVillage()
    {
        // Chao da vila + praca de pedra + estrada de pagina.
        Prim(PrimitiveType.Cube, "Arena", new Vector3(0f, -0.25f, 0f),
            new Vector3(62f, 0.5f, 62f), Color.white, SagaTextures.Kind.Grass, 18f);
        Prim(PrimitiveType.Cylinder, "Praca", new Vector3(0f, 0.03f, 6f),
            new Vector3(15f, 0.06f, 15f), Color.white, SagaTextures.Kind.Cobble, 5f, false);
        Prim(PrimitiveType.Cube, "Estrada", new Vector3(0f, 0.04f, -8f),
            new Vector3(4.6f, 0.05f, 44f), new Color(1.2f, 1.12f, 0.95f),
            SagaTextures.Kind.Paper, 4f, false);

        // Casas ao redor da praca e da estrada.
        Color[] roofs = { new Color(0.9f,0.35f,0.28f), new Color(0.35f,0.55f,0.95f),
            new Color(0.45f,0.8f,0.45f), new Color(0.95f,0.65f,0.3f),
            new Color(0.75f,0.45f,0.9f), new Color(0.9f,0.35f,0.28f) };
        Vector3[] spots = {
            new Vector3(-11f,0f,12f), new Vector3(11f,0f,12f),
            new Vector3(-12f,0f,0f),  new Vector3(12f,0f,0f),
            new Vector3(-10f,0f,-13f),new Vector3(10f,0f,-13f),
            new Vector3(-16f,0f,20f), new Vector3(16f,0f,20f) };
        float[] rots = { 150f, 210f, 90f, 270f, 60f, 300f, 180f, 180f };
        for (int i = 0; i < spots.Length; i++)
            House(spots[i], rots[i], 1.15f + (i % 3) * 0.18f, roofs[i % roofs.Length]);

        // Poco central da praca.
        Prim(PrimitiveType.Cylinder, "Poco", new Vector3(0f, 0.55f, 6f),
            new Vector3(2.4f, 1.1f, 2.4f), Color.white, SagaTextures.Kind.Stone, 2f);
        Prim(PrimitiveType.Cube, "PocoTelhado", new Vector3(0f, 2.7f, 6f),
            new Vector3(3f, 0.18f, 2.2f), new Color(0.78f, 0.25f, 0.18f));
        Prim(PrimitiveType.Cylinder, "PocoPosteL", new Vector3(-1.25f, 1.5f, 6f),
            new Vector3(0.16f, 3f, 0.16f), Color.white, SagaTextures.Kind.Wood, 1f, false);
        Prim(PrimitiveType.Cylinder, "PocoPosteR", new Vector3(1.25f, 1.5f, 6f),
            new Vector3(0.16f, 3f, 0.16f), Color.white, SagaTextures.Kind.Wood, 1f, false);

        // Arvores, caixas, barris.
        Vector3[] trees = { new Vector3(-7f,0f,18f), new Vector3(7f,0f,18f),
            new Vector3(-18f,0f,6f), new Vector3(18f,0f,6f),
            new Vector3(-6f,0f,-20f), new Vector3(6f,0f,-20f),
            new Vector3(-20f,0f,-16f), new Vector3(20f,0f,-16f) };
        for (int i = 0; i < trees.Length; i++) Tree(trees[i], 1f + (i % 3) * 0.25f);
        Prim(PrimitiveType.Cube, "Caixa", new Vector3(-4f, 0.6f, 10f),
            new Vector3(1.2f, 1.2f, 1.2f), Color.white, SagaTextures.Kind.Wood, 1f);
        Prim(PrimitiveType.Cylinder, "Barril", new Vector3(4.5f, 0.55f, 11f),
            new Vector3(0.95f, 1.1f, 0.95f), Color.white, SagaTextures.Kind.Wood, 1f);

        // Cerca ao redor + portao norte (abre ao derrotar os guardas).
        Color fence = Color.white;
        Prim(PrimitiveType.Cube, "CercaS", new Vector3(0f, 0.7f, -30f),
            new Vector3(62f, 1.4f, 0.5f), fence, SagaTextures.Kind.Wood, 16f);
        Prim(PrimitiveType.Cube, "CercaL", new Vector3(30f, 0.7f, 0f),
            new Vector3(0.5f, 1.4f, 62f), fence, SagaTextures.Kind.Wood, 16f);
        Prim(PrimitiveType.Cube, "CercaO", new Vector3(-30f, 0.7f, 0f),
            new Vector3(0.5f, 1.4f, 62f), fence, SagaTextures.Kind.Wood, 16f);
        Prim(PrimitiveType.Cube, "CercaNL", new Vector3(-17f, 0.7f, 30f),
            new Vector3(26f, 1.4f, 0.5f), fence, SagaTextures.Kind.Wood, 8f);
        Prim(PrimitiveType.Cube, "CercaNR", new Vector3(17f, 0.7f, 30f),
            new Vector3(26f, 1.4f, 0.5f), fence, SagaTextures.Kind.Wood, 8f);
        Prim(PrimitiveType.Cube, "PortaoNorte", new Vector3(0f, 1.1f, 30f),
            new Vector3(8f, 2.2f, 0.6f), new Color(0.55f, 0.38f, 0.22f),
            SagaTextures.Kind.Wood, 3f);
        // Placa da vila.
        Prim(PrimitiveType.Cube, "Placa", new Vector3(3.4f, 1.5f, -24f),
            new Vector3(3.2f, 1.1f, 0.18f), new Color(0.98f, 0.92f, 0.75f),
            SagaTextures.Kind.Paper, 1f, false);

        // Guardas e aldeoes.
        Person(new Vector3(-3f, 0f, 14f), new Color(0.3f, 0.45f, 0.9f), true);
        Person(new Vector3(3f, 0f, 14f), new Color(0.3f, 0.45f, 0.9f), true);
        Person(new Vector3(0f, 0f, 24f), new Color(0.25f, 0.35f, 0.8f), true);
        Person(new Vector3(-5f, 0f, 8f), new Color(0.9f, 0.6f, 0.3f), false);
        Person(new Vector3(5.5f, 0f, 4f), new Color(0.5f, 0.85f, 0.5f), false);
        Person(new Vector3(-2f, 0f, -6f), new Color(0.9f, 0.5f, 0.7f), false);
        Person(new Vector3(3f, 0f, -14f), new Color(0.6f, 0.6f, 0.95f), false);
    }
}
