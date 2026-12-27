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
        gameObject.AddComponent<TestHUD>();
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
            Color.white, SagaTextures.Kind.Stone, 3f);
        Destroy(centro.GetComponent<Collider>());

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
        }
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

        // Escudo (visivel ao bloquear).
        Primitive(PrimitiveType.Cube, "Shield", hero.transform,
            new Vector3(-0.45f, 1.15f, 0.55f), new Vector3(0.75f, 1.05f, 0.1f),
            new Color(0.45f, 0.65f, 1f), SagaTextures.Kind.Metal, 1f);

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
        cam.backgroundColor = new Color(0.62f, 0.82f, 0.95f);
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
            light.intensity = 1.15f;
            lightGo.transform.rotation = Quaternion.Euler(52f, -35f, 0f);
        }
        RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.65f);
    }
}
