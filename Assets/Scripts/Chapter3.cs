using UnityEngine;

/// <summary>Capitulo 3: Torneio dos Campeoes (3 duelos + campeao).</summary>
public class TournamentObjective : MonoBehaviour
{
    int round;
    GameObject current;
    static readonly string[] Names =
    {
        "Sir Bloqueio, o Muralha", "Dama Postura, a Elegante",
        "Capitao Parry, o Espelho", "O CAMPEAO INVIC... invicto?"
    };
    void Start()
    {
        SagaStory.SetObjective("Venca os 4 rounds do Torneio dos Campeoes",
            new Vector3(0f, 0f, 10f));
        SpawnRound();
    }
    void SpawnRound()
    {
        if (round >= Names.Length)
        {
            SagaProgress.AddFragments(80);
            bool up = SagaProgress.RegisterChapterClear(3);
            SagaStory.ClearObjective();
            SagaAudio.LaughVilao();
            SagaFeedback.Toast("CAMPEAO DO TORNEIO! +80 Fragmentos.", 5f);
            SagaScript.ChapterOutro(3, SagaProgress.UnlockedLevel, up,
                () => SagaMode.Load(0));
            return;
        }
        SagaFeedback.Toast("Round " + (round + 1) + ": " + Names[round] + "!", 3.2f);
        SagaStory.SetObjective("Round " + (round + 1) + "/4: derrote " + Names[round],
            new Vector3(0f, 0f, 10f));
        current = Chapter3.SpawnChampion(new Vector3(0f, 0f, 10f), round);
        var champ = current.GetComponent<Champion>();
        champ.Objective = this;
    }
    public void ChampionDown()
    {
        round++;
        Invoke("SpawnRound", 1.6f);
    }
}

public class Champion : ForestEnemy
{
    public TournamentObjective Objective;
    protected override void Die()
    {
        if (Objective != null) Objective.ChampionDown();
        base.Die();
    }
}

public static class Chapter3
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

    public static GameObject SpawnChampion(Vector3 pos, int round)
    {
        Color[] armor = { new Color(0.35f,0.55f,0.95f), new Color(0.95f,0.5f,0.7f),
            new Color(0.4f,0.85f,0.6f), new Color(0.98f,0.78f,0.25f) };
        float s = round == 3 ? 1.45f : 1.08f + round * 0.1f;
        GameObject root = new GameObject("Campeao" + round);
        root.transform.position = pos;
        Part(root, PrimitiveType.Capsule, "Body", new Vector3(0f, 1.05f * s, 0f),
            new Vector3(0.78f * s, 1.05f * s, 0.78f * s), armor[round]);
        Part(root, PrimitiveType.Sphere, "Head", new Vector3(0f, 2.0f * s, 0f),
            new Vector3(0.54f * s, 0.54f * s, 0.54f * s), new Color(0.96f, 0.8f, 0.64f));
        Part(root, PrimitiveType.Cylinder, "Helm", new Vector3(0f, 2.22f * s, 0f),
            new Vector3(0.64f * s, 0.42f * s, 0.64f * s), new Color(0.82f, 0.85f, 0.92f));
        Part(root, PrimitiveType.Cube, "Plume", new Vector3(0f, 2.55f * s, -0.1f),
            new Vector3(0.16f, 0.55f * s, 0.7f * s), armor[round]);
        Part(root, PrimitiveType.Cylinder, "Shield", new Vector3(-0.72f * s, 1.15f * s, 0.35f),
            new Vector3(0.95f * s, 0.14f, 0.95f * s), armor[round])
            .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Part(root, PrimitiveType.Cube, "Sword", new Vector3(0.72f * s, 1.35f * s, 0.45f),
            new Vector3(0.13f, 1.7f * s, 0.13f), new Color(0.88f, 0.92f, 1f));
        var e = root.AddComponent<Champion>();
        e.MaxHealth = 85f + round * 45f;
        e.MoveSpeed = 3.2f + round * 0.35f;
        e.AttackDamage = 10f + round * 3f;
        e.AttackRange = 2.1f;
        e.TelegraphTime = 0.55f - round * 0.06f;
        e.Bounds = 15f; e.Drop = 15 + round * 10; e.AggroRange = 40f;
        return root;
    }

    public static void BuildTournament()
    {
        Prim(PrimitiveType.Cube, "Arena", new Vector3(0f, -0.25f, 0f),
            new Vector3(40f, 0.5f, 40f), Color.white, SagaTextures.Kind.Grass, 14f);
        Prim(PrimitiveType.Cylinder, "Ringue", new Vector3(0f, 0.05f, 2f),
            new Vector3(19f, 0.1f, 19f), new Color(0.93f, 0.8f, 0.56f),
            SagaTextures.Kind.Cobble, 5f, false);
        Prim(PrimitiveType.Cylinder, "RingueBorda", new Vector3(0f, 0.03f, 2f),
            new Vector3(21f, 0.06f, 21f), new Color(0.55f, 0.32f, 0.9f), null, 1f, false);

        // Arquibancadas coloridas com plateia (bolinhas).
        Color[] crowd = { new Color(0.98f,0.55f,0.65f), new Color(0.45f,0.75f,0.98f),
            new Color(0.98f,0.85f,0.4f), new Color(0.55f,0.9f,0.6f),
            new Color(0.8f,0.6f,0.98f), new Color(0.98f,0.7f,0.45f) };
        var rng = new System.Random(11);
        for (int side = 0; side < 4; side++)
        {
            float a = side * Mathf.PI / 2f;
            Vector3 dir = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            Vector3 right = new Vector3(dir.z, 0f, -dir.x);
            for (int row = 0; row < 3; row++)
            {
                Vector3 center = dir * (16.5f + row * 1.7f) + Vector3.up * (0.7f + row * 0.85f);
                GameObject bench = Prim(PrimitiveType.Cube, "Arquibancada", center,
                    new Vector3(24f, 0.7f, 1.7f), Color.white, SagaTextures.Kind.Wood, 6f);
                bench.transform.rotation = Quaternion.Euler(0f, a * Mathf.Rad2Deg, 0f);
                for (int i = 0; i < 13; i++)
                {
                    Vector3 p = center + right * (i * 1.75f - 10.5f) + Vector3.up * 0.72f;
                    Prim(PrimitiveType.Sphere, "Torcedor", p,
                        new Vector3(0.52f, 0.62f, 0.52f),
                        crowd[(i + row + side) % crowd.Length], null, 1f, false);
                    Prim(PrimitiveType.Sphere, "TorcedorCabeca", p + Vector3.up * 0.48f,
                        new Vector3(0.36f, 0.36f, 0.36f),
                        new Color(0.96f, 0.8f, 0.64f), null, 1f, false);
                }
            }
        }
        // Bandeiras, lanternas, flores, nuvens, arco-iris.
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI * 2f / 8f;
            Vector3 p = new Vector3(Mathf.Cos(a) * 13.5f, 0f, 2f + Mathf.Sin(a) * 13.5f);
            SagaVisuals.Prop("Lanterna", p, 0f, 1f);
            SagaVisuals.Prop("Flores", p * 0.82f + new Vector3(0f, 0f, 0.4f), i * 21f, 1.25f);
            SagaVisuals.Prop("NuvemFofa", new Vector3(Mathf.Cos(a) * 30f, 13f + (i % 3) * 2f,
                Mathf.Sin(a) * 30f), i * 27f, 1.7f);
        }
        // Mastros com bandeiras coloridas ao redor do ringue.
        Color[] bannerCols = { new Color(0.9f,0.25f,0.3f), new Color(0.25f,0.55f,0.95f),
            new Color(0.98f,0.8f,0.25f), new Color(0.55f,0.3f,0.9f) };
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI * 2f / 8f + 0.39f;
            Vector3 bp = new Vector3(Mathf.Cos(a) * 12.2f, 0f, 2f + Mathf.Sin(a) * 12.2f);
            Prim(PrimitiveType.Cylinder, "Mastro", bp + Vector3.up * 2.6f,
                new Vector3(0.16f, 5.2f, 0.16f), new Color(0.55f, 0.38f, 0.22f), null, 1f, false);
            GameObject flag = Prim(PrimitiveType.Cube, "Bandeira",
                bp + Vector3.up * 4.7f, new Vector3(1.7f, 1.0f, 0.08f),
                bannerCols[i % bannerCols.Length], SagaTextures.Kind.Fabric, 1f, false);
            flag.transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
            flag.AddComponent<BannerWave>();
        }
        GameObject rainbow = SagaVisuals.Prop("ArcoIris", new Vector3(0f, 0.2f, 19f), 0f, 1.9f);
        if (rainbow != null) rainbow.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        // Trofeu no pedestal
        Prim(PrimitiveType.Cylinder, "Pedestal", new Vector3(7f, 0.7f, 12f),
            new Vector3(1.3f, 1.4f, 1.3f), Color.white, SagaTextures.Kind.Stone, 1f);
        GameObject trophy = SagaVisuals.Prop("Fragmento", new Vector3(7f, 2.1f, 12f), 0f, 1.1f);
        if (trophy != null) trophy.AddComponent<InkPickup>();
    }
}
