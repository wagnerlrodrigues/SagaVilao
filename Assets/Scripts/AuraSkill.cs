using UnityEngine;

/// <summary>Q - Aura: dano periodico + lentidao ao redor por 5s.</summary>
public class AuraSkill : MonoBehaviour
{
    public KeyCode Key = KeyCode.Q;
    public float Duration = 5f;
    public float Cooldown = 12f;
    public float Radius = 3.2f;
    public float DamagePerTick = 4f;
    public float TickInterval = 0.5f;
    public float SlowFactor = 0.5f;

    public bool IsActive { get { return activeTimer > 0f; } }
    public float CooldownRemaining { get { return Mathf.Max(0f, cooldownTimer); } }
    public float ActiveRemaining { get { return Mathf.Max(0f, activeTimer); } }

    float activeTimer;
    float cooldownTimer;
    float tickTimer;
    GameObject auraVisual;

    void Update()
    {
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        bool locked = VillainController.Instance != null && VillainController.Instance.ControlLocked;
        if (!locked && !IsActive && cooldownTimer <= 0f && Input.GetKeyDown(Key))
            Activate();

        if (!IsActive) return;
        activeTimer -= Time.deltaTime;
        tickTimer -= Time.deltaTime;

        if (auraVisual != null)
            auraVisual.transform.position = transform.position + Vector3.up * 0.07f;
        // Chamas roxas elementais ao redor do monstro.
        float ang = Random.value * Mathf.PI * 2f;
        Vector3 flamePos = transform.position + new Vector3(
            Mathf.Cos(ang) * Radius * 0.8f, 0.35f, Mathf.Sin(ang) * Radius * 0.8f);
        SimpleVFX.TrailPuff(flamePos, new Color(0.72f, 0.4f, 1f, 0.85f), 0.34f);

        if (tickTimer <= 0f)
        {
            tickTimer = TickInterval;
            foreach (Enemy e in CombatShapes.EnemiesInCircle(transform.position, Radius))
            {
                e.ApplySlow(SlowFactor, TickInterval + 0.15f);
                e.TakeDamage(DamagePerTick, e.transform.position - transform.position, 0.5f);
            }
        }

        if (activeTimer <= 0f && auraVisual != null)
        {
            Destroy(auraVisual);
            auraVisual = null;
        }
    }

    void Activate()
    {
        SagaProgress.NoteAura();
        activeTimer = Duration;
        cooldownTimer = Cooldown;
        tickTimer = 0f;
        auraVisual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        auraVisual.name = "AuraVisual";
        Destroy(auraVisual.GetComponent<Collider>());
        auraVisual.transform.localScale = new Vector3(Radius * 2f, 0.04f, Radius * 2f);
        var mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = new Color(0.6f, 0.35f, 1f, 0.35f);
        auraVisual.GetComponent<Renderer>().material = mat;
    }
}
