using UnityEngine;

/// <summary>
/// R - Especial: consome 100 de Tinta + cooldown. Canaliza (arena muda
/// de cor, meditacao, estandarte) e depois os ataques basicos causam
/// dano a distancia por um tempo. Ao encerrar, tudo e restaurado.
/// </summary>
public class UltimateSkill : MonoBehaviour
{
    public KeyCode Key = KeyCode.R;
    public float TintaCost = 100f;
    public float Cooldown = 30f;
    public float ChannelTime = 1.2f;
    public float RangedDuration = 12f;
    public Color ArenaUltColor = new Color(0.32f, 0.18f, 0.5f);

    public bool IsChanneling { get { return channelTimer > 0f; } }
    public bool IsRangedActive { get { return rangedTimer > 0f; } }
    public float CooldownRemaining { get { return Mathf.Max(0f, cooldownTimer); } }
    public float RangedRemaining { get { return Mathf.Max(0f, rangedTimer); } }

    float channelTimer;
    float rangedTimer;
    float cooldownTimer;
    GameObject banner;
    Renderer arenaRenderer;
    Color arenaBaseColor;
    Transform body;
    Vector3 bodyBaseScale;

    void Awake()
    {
        body = transform.Find("Body");
        if (body != null) bodyBaseScale = body.localScale;
        GameObject arena = GameObject.Find("Arena");
        if (arena != null)
        {
            arenaRenderer = arena.GetComponent<Renderer>();
            if (arenaRenderer != null) arenaBaseColor = arenaRenderer.material.color;
        }
    }

    void Update()
    {
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        if (IsChanneling)
        {
            channelTimer -= Time.deltaTime;
            if (channelTimer <= 0f) BeginRangedMode();
            return;
        }

        if (IsRangedActive)
        {
            rangedTimer -= Time.deltaTime;
            if (rangedTimer <= 0f) EndUltimate();
            return;
        }

        if (Input.GetKeyDown(Key)) TryActivate();
    }

    void TryActivate()
    {
        VillainCombat combat = VillainCombat.Instance;
        if (combat == null || cooldownTimer > 0f) return;
        if (combat.Tinta < TintaCost)
        {
            // Sem tinta suficiente: feedback visual curto.
            SimpleVFX.SpawnDisc(transform.position, 0.8f, new Color(0.5f, 0.5f, 0.5f, 0.6f), 0.3f);
            return;
        }
        SagaProgress.NoteUlt();
        SagaAudio.Ult();
        combat.SetTinta(combat.Tinta - TintaCost);
        cooldownTimer = Cooldown;
        channelTimer = ChannelTime;

        if (VillainController.Instance != null)
            VillainController.Instance.ControlLocked = true;
        if (body != null)
            body.localScale = new Vector3(bodyBaseScale.x, bodyBaseScale.y * 0.68f, bodyBaseScale.z);
        if (arenaRenderer != null)
            arenaRenderer.material.color = ArenaUltColor;
        CreateBanner();
        SimpleVFX.SpawnDisc(transform.position, 2.2f, new Color(0.7f, 0.45f, 1f, 0.7f), ChannelTime);
    }

    void BeginRangedMode()
    {
        rangedTimer = RangedDuration;
        if (VillainController.Instance != null)
            VillainController.Instance.ControlLocked = false;
        if (body != null) body.localScale = bodyBaseScale;
        if (VillainCombat.Instance != null)
            VillainCombat.Instance.RangedMode = true;
        SimpleVFX.SpawnDisc(transform.position, 3f, new Color(0.8f, 0.55f, 1f, 0.8f), 0.6f);
        SimpleVFX.SpawnRing(transform.position, new Color(0.85f, 0.6f, 1f, 0.95f), 5f, 0.7f);
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.PI * 2f / 5f;
            SimpleVFX.Lightning(
                transform.position + new Vector3(Mathf.Cos(a) * 2.6f, 5.5f, Mathf.Sin(a) * 2.6f),
                transform.position + Vector3.up * 2.4f,
                new Color(0.85f, 0.65f, 1f, 0.95f));
        }
        SagaFeedback.Shake(0.28f);
        SagaFeedback.Toast("Narrador: 'Ele esta reescrevendo os proprios golpes! Isso e trapacear!'", 3f);
    }

    void EndUltimate()
    {
        if (VillainCombat.Instance != null)
            VillainCombat.Instance.RangedMode = false;
        if (arenaRenderer != null)
            arenaRenderer.material.color = arenaBaseColor;
        if (banner != null) { Destroy(banner); banner = null; }
    }

    void CreateBanner()
    {
        banner = new GameObject("Estandarte");
        banner.transform.SetParent(transform, false);
        banner.transform.localPosition = new Vector3(0f, 0f, -0.55f);

        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(pole.GetComponent<Collider>());
        pole.transform.SetParent(banner.transform, false);
        pole.transform.localPosition = new Vector3(0f, 1.7f, 0f);
        pole.transform.localScale = new Vector3(0.07f, 1.7f, 0.07f);
        pole.GetComponent<Renderer>().material = SimpleVFX.OpaqueMat(new Color(0.25f, 0.18f, 0.12f));

        GameObject flag = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(flag.GetComponent<Collider>());
        flag.transform.SetParent(banner.transform, false);
        flag.transform.localPosition = new Vector3(0.42f, 2.95f, 0f);
        flag.transform.localScale = new Vector3(0.85f, 0.55f, 0.04f);
        flag.GetComponent<Renderer>().material = SimpleVFX.OpaqueMat(new Color(0.55f, 0.25f, 0.85f));
    }
}
