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
    public float Phase;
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

/// <summary>Indicador de mira travada: anel no chao + losango sobre o Heroi.</summary>
public class LockIndicator : MonoBehaviour
{
    public Transform Ring;
    public Transform Diamond;
    void Update()
    {
        bool show = VillainController.Instance != null &&
                    VillainController.Instance.LockOn &&
                    Hero.Instance != null && !Hero.Instance.Defeated;
        if (Ring != null) Ring.gameObject.SetActive(show);
        if (Diamond != null) Diamond.gameObject.SetActive(show);
        if (!show) return;
        Vector3 hp = Hero.Instance.transform.position;
        bool breaking = Hero.Instance.Posture > Hero.Instance.PostureMax * 0.72f;
        Color state = breaking ? new Color(1f, 0.32f, 0.32f, 0.9f)
                               : new Color(1f, 0.82f, 0.3f, 0.8f);
        if (Ring != null) Ring.GetComponent<Renderer>().material.color = state;
        if (Diamond != null) Diamond.GetComponent<Renderer>().material.color =
            new Color(state.r, state.g, state.b);
        if (Ring != null)
        {
            Ring.position = hp + Vector3.up * 0.08f;
            float pulse = 1f + Mathf.Sin(Time.time * 5f) * 0.08f;
            Ring.localScale = new Vector3(1.7f * pulse, 0.05f, 1.7f * pulse);
            Ring.rotation = Quaternion.Euler(0f, Time.time * 70f, 0f);
        }
        if (Diamond != null)
        {
            Diamond.position = hp + Vector3.up * (2.85f + Mathf.Sin(Time.time * 3.4f) * 0.14f);
            Diamond.rotation = Quaternion.Euler(0f, Time.time * 160f, 45f);
        }
    }
}

/// <summary>Letra flutuante do livro vivo.</summary>
public class FloatingLetter : MonoBehaviour
{
    float seed;
    Vector3 basePos;
    void Awake() { seed = Random.value * 100f; basePos = transform.position; }
    void Update()
    {
        transform.position = basePos + Vector3.up * Mathf.Sin(Time.time * 0.8f + seed) * 0.4f;
        transform.rotation = Quaternion.Euler(0f, Time.time * 26f + seed * 8f, 0f);
    }
}

/// <summary>Poca de tinta borbulhante (ideia do Gemini).</summary>
public class InkPool : MonoBehaviour
{
    float seed;
    float bubbleTimer;
    void Awake() { seed = Random.value * 10f; }
    void Update()
    {
        float pulse = 1f + Mathf.Sin(Time.time * 1.6f + seed) * 0.05f;
        transform.localScale = new Vector3(3.4f * pulse, 0.08f, 3.4f * pulse);
        bubbleTimer -= Time.deltaTime;
        if (bubbleTimer <= 0f)
        {
            bubbleTimer = 0.5f + Random.value * 0.8f;
            Vector3 p = transform.position + new Vector3(
                (Random.value - 0.5f) * 2.2f, 0.15f, (Random.value - 0.5f) * 2.2f);
            SimpleVFX.Burst(p, new Color(0.62f, 0.3f, 0.9f), 3);
        }
    }
}
