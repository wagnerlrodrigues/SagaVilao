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
        BuildArena();
        GameObject vilao = BuildVillain();
        BuildHero();
        BuildCameraAndLight(vilao.transform);
        gameObject.AddComponent<SagaFeedback>();
        gameObject.AddComponent<DustMotes>();
        gameObject.AddComponent<TestHUD>();
        SagaFeedback.Toast("Narrador: \"E entao o Heroi venceu e viveram felizes... Ei, vilao, larga esse livro!\"", 4.5f);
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
            Color.white, SagaTextures.Kind.Paper, 1f);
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

    GameObject BuildVillain()
    {
        var vilao = new GameObject("Vilao");
        vilao.transform.position = new Vector3(0f, 0.05f, -6f);

        var cc = vilao.AddComponent<CharacterController>();
        cc.height = 1.8f; cc.radius = 0.4f; cc.center = new Vector3(0f, 0.9f, 0f);

        // Corpo roxo de vilao cartoon + cabeca + chapeu.
        Primitive(PrimitiveType.Capsule, "Body", vilao.transform,
            new Vector3(0f, 0.95f, 0f), new Vector3(0.85f, 0.95f, 0.85f),
            new Color(0.55f, 0.3f, 0.85f), SagaTextures.Kind.Fabric, 2f);
        Primitive(PrimitiveType.Sphere, "Head", vilao.transform,
            new Vector3(0f, 2.0f, 0f), new Vector3(0.62f, 0.62f, 0.62f),
            new Color(0.98f, 0.85f, 0.7f), SagaTextures.Kind.Skin, 1f);
        GameObject hat = Primitive(PrimitiveType.Cylinder, "Hat", vilao.transform,
            new Vector3(0f, 2.42f, 0f), new Vector3(0.55f, 0.35f, 0.55f),
            new Color(0.3f, 0.2f, 0.45f), SagaTextures.Kind.Fabric, 1f);
        hat.transform.localRotation = Quaternion.Euler(0f, 0f, 8f);
        // Chifres de vilao, olhos, cinto e botas.
        GameObject hornL = Cone("ChifreE", vilao.transform,
            new Vector3(-0.3f, 2.28f, 0f), 0.13f, 0.5f, new Color(0.92f, 0.88f, 0.8f));
        hornL.transform.localRotation = Quaternion.Euler(0f, 0f, 24f);
        GameObject hornR = Cone("ChifreD", vilao.transform,
            new Vector3(0.3f, 2.28f, 0f), 0.13f, 0.5f, new Color(0.92f, 0.88f, 0.8f));
        hornR.transform.localRotation = Quaternion.Euler(0f, 0f, -24f);
        Primitive(PrimitiveType.Sphere, "OlhoE", vilao.transform,
            new Vector3(-0.14f, 2.05f, 0.28f), new Vector3(0.09f, 0.11f, 0.06f), Color.black);
        Primitive(PrimitiveType.Sphere, "OlhoD", vilao.transform,
            new Vector3(0.14f, 2.05f, 0.28f), new Vector3(0.09f, 0.11f, 0.06f), Color.black);
        Primitive(PrimitiveType.Cylinder, "Cinto", vilao.transform,
            new Vector3(0f, 0.78f, 0f), new Vector3(0.88f, 0.16f, 0.88f),
            new Color(0.25f, 0.16f, 0.1f), SagaTextures.Kind.Wood, 1f);
        Primitive(PrimitiveType.Cube, "BotaE", vilao.transform,
            new Vector3(-0.22f, 0.12f, 0.08f), new Vector3(0.26f, 0.24f, 0.44f),
            new Color(0.2f, 0.13f, 0.28f), SagaTextures.Kind.Fabric, 1f);
        Primitive(PrimitiveType.Cube, "BotaD", vilao.transform,
            new Vector3(0.22f, 0.12f, 0.08f), new Vector3(0.26f, 0.24f, 0.44f),
            new Color(0.2f, 0.13f, 0.28f), SagaTextures.Kind.Fabric, 1f);
        // Capa simples atras.
        Primitive(PrimitiveType.Cube, "Cape", vilao.transform,
            new Vector3(0f, 1.05f, -0.42f), new Vector3(0.8f, 1.5f, 0.08f),
            new Color(0.4f, 0.15f, 0.6f), SagaTextures.Kind.Fabric, 2f);

        // Espada no pivo (animada pelo VillainCombat).
        var pivot = new GameObject("SwordPivot");
        pivot.transform.SetParent(vilao.transform, false);
        pivot.transform.localPosition = new Vector3(0.55f, 1.25f, 0.15f);
        Primitive(PrimitiveType.Cube, "Sword", pivot.transform,
            new Vector3(0f, 0f, 0.75f), new Vector3(0.09f, 0.16f, 1.5f),
            Color.white, SagaTextures.Kind.Metal, 1f);
        Primitive(PrimitiveType.Cube, "Guard", pivot.transform,
            new Vector3(0f, 0f, 0.05f), new Vector3(0.42f, 0.09f, 0.09f),
            new Color(1f, 0.8f, 0.35f), SagaTextures.Kind.Metal, 1f);

        vilao.AddComponent<VillainController>();
        vilao.AddComponent<VillainCombat>();
        vilao.AddComponent<AuraSkill>();
        vilao.AddComponent<BuffSkill>();
        vilao.AddComponent<UltimateSkill>();
        return vilao;
    }

    void BuildHero()
    {
        // Duelo: um unico oponente, o Heroi.
        var hero = new GameObject("Heroi");
        hero.transform.position = new Vector3(0f, 0f, 6f);
        hero.transform.rotation = Quaternion.LookRotation(Vector3.back);

        Primitive(PrimitiveType.Capsule, "Body", hero.transform,
            new Vector3(0f, 0.95f, 0f), new Vector3(0.85f, 0.95f, 0.85f),
            new Color(0.35f, 0.55f, 1f), SagaTextures.Kind.Fabric, 2f);
        Primitive(PrimitiveType.Sphere, "Head", hero.transform,
            new Vector3(0f, 2.0f, 0f), new Vector3(0.62f, 0.62f, 0.62f),
            new Color(0.98f, 0.85f, 0.7f), SagaTextures.Kind.Skin, 1f);
        Primitive(PrimitiveType.Cylinder, "Helm", hero.transform,
            new Vector3(0f, 2.34f, 0f), new Vector3(0.66f, 0.28f, 0.66f),
            Color.white, SagaTextures.Kind.Metal, 1f);
        Primitive(PrimitiveType.Cube, "Cape", hero.transform,
            new Vector3(0f, 1.05f, -0.42f), new Vector3(0.8f, 1.5f, 0.08f),
            new Color(0.9f, 0.25f, 0.3f), SagaTextures.Kind.Fabric, 2f);
        // Pluma do elmo.
        Primitive(PrimitiveType.Cube, "Plume", hero.transform,
            new Vector3(0f, 2.62f, -0.1f), new Vector3(0.12f, 0.35f, 0.7f),
            new Color(0.9f, 0.25f, 0.3f), SagaTextures.Kind.Fabric, 1f);

        var pivot = new GameObject("SwordPivot");
        pivot.transform.SetParent(hero.transform, false);
        pivot.transform.localPosition = new Vector3(0.55f, 1.25f, 0.15f);
        Primitive(PrimitiveType.Cube, "Sword", pivot.transform,
            new Vector3(0f, 0f, 0.75f), new Vector3(0.09f, 0.16f, 1.5f),
            Color.white, SagaTextures.Kind.Metal, 1f);
        Primitive(PrimitiveType.Cube, "Guard", pivot.transform,
            new Vector3(0f, 0f, 0.05f), new Vector3(0.42f, 0.09f, 0.09f),
            new Color(1f, 0.8f, 0.35f), SagaTextures.Kind.Metal, 1f);

        Primitive(PrimitiveType.Sphere, "OlhoE", hero.transform,
            new Vector3(-0.14f, 2.05f, 0.28f), new Vector3(0.09f, 0.11f, 0.06f), Color.black);
        Primitive(PrimitiveType.Sphere, "OlhoD", hero.transform,
            new Vector3(0.14f, 2.05f, 0.28f), new Vector3(0.09f, 0.11f, 0.06f), Color.black);
        Primitive(PrimitiveType.Cylinder, "Cinto", hero.transform,
            new Vector3(0f, 0.78f, 0f), new Vector3(0.88f, 0.16f, 0.88f),
            new Color(0.45f, 0.3f, 0.16f), SagaTextures.Kind.Wood, 1f);
        Primitive(PrimitiveType.Cube, "BotaE", hero.transform,
            new Vector3(-0.22f, 0.12f, 0.08f), new Vector3(0.26f, 0.24f, 0.44f),
            new Color(0.35f, 0.24f, 0.14f), SagaTextures.Kind.Fabric, 1f);
        Primitive(PrimitiveType.Cube, "BotaD", hero.transform,
            new Vector3(0.22f, 0.12f, 0.08f), new Vector3(0.26f, 0.24f, 0.44f),
            new Color(0.35f, 0.24f, 0.14f), SagaTextures.Kind.Fabric, 1f);
        // Escudo (visivel ao bloquear).
        Primitive(PrimitiveType.Cube, "Shield", hero.transform,
            new Vector3(-0.45f, 1.15f, 0.55f), new Vector3(0.75f, 1.05f, 0.1f),
            new Color(0.45f, 0.65f, 1f), SagaTextures.Kind.Metal, 1f);
        // Brasao do Heroi estampado no escudo.
        GameObject emblem = Primitive(PrimitiveType.Quad, "ShieldEmblem", hero.transform,
            new Vector3(-0.45f, 1.15f, 0.615f), new Vector3(0.62f, 0.62f, 1f), Color.white);
        Destroy(emblem.GetComponent<Collider>());
        Renderer er = emblem.GetComponent<Renderer>();
        if (er != null)
        {
            Material em = new Material(Shader.Find("Sprites/Default"));
            em.mainTexture = SagaIcons.Get("brasao-heroi");
            er.material = em;
        }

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
