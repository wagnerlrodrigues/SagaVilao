using UnityEngine;

/// <summary>Tocha com luz tremulante.</summary>
public class TorchFlicker : MonoBehaviour
{
    public Light FlameLight;
    public Transform Flame;
    float seed;

    void Awake() { seed = Random.value * 100f; }

    void Update()
    {
        float n = Mathf.Sin((Time.time + seed) * 11f) * 0.5f +
                  Mathf.Sin((Time.time + seed) * 23f) * 0.5f;
        if (FlameLight != null) FlameLight.intensity = 1.15f + n * 0.35f;
        if (Flame != null)
        {
            float s = 1f + n * 0.16f;
            Flame.localScale = new Vector3(0.34f * s, 0.55f * (2f - s), 0.34f * s);
        }
    }
}

/// <summary>Pagina de livro flutuando e girando devagar no ar.</summary>
public class FloatingPage : MonoBehaviour
{
    public float Height = 2.2f;
    public float Radius = 9f;
    public float Speed = 0.12f;
    float angle;
    float seed;

    void Awake()
    {
        seed = Random.value * 100f;
        angle = Random.value * Mathf.PI * 2f;
    }

    void Update()
    {
        angle += Speed * Time.deltaTime;
        float bob = Mathf.Sin(Time.time * 0.9f + seed) * 0.35f;
        transform.position = new Vector3(
            Mathf.Cos(angle) * Radius, Height + bob, Mathf.Sin(angle) * Radius);
        transform.rotation = Quaternion.Euler(
            Mathf.Sin(Time.time * 0.7f + seed) * 28f,
            Time.time * 24f + seed * 10f,
            Mathf.Cos(Time.time * 0.6f + seed) * 22f);
    }
}

/// <summary>Estandarte balancando com o vento da historia.</summary>
public class BannerWave : MonoBehaviour
{
    float seed;
    void Awake() { seed = Random.value * 100f; }
    void Update()
    {
        transform.localRotation = Quaternion.Euler(
            Mathf.Sin(Time.time * 1.6f + seed) * 5f, 0f,
            Mathf.Cos(Time.time * 1.3f + seed) * 3f);
    }
}

/// <summary>Poeira dourada flutuando na arena (particulas ambientes).</summary>
public class DustMotes : MonoBehaviour
{
    float timer;
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = 0.22f;
        Vector3 pos = new Vector3(
            (Random.value - 0.5f) * 22f,
            0.4f + Random.value * 3.2f,
            (Random.value - 0.5f) * 22f);
        SimpleVFX.Burst(pos, new Color(1f, 0.88f, 0.55f), 1);
    }
}
